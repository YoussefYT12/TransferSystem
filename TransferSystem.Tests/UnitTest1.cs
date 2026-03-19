using Microsoft.Extensions.Logging.Abstractions;
using TransferSystem.Application.Command;
using TransferSystem.Application.Dto;
using TransferSystem.Application.Handler;
using TransferSystem.Infrastructure;


namespace TransferSystem.Tests
{
    public class UnitTest1
    {
        [Fact]
        public async Task Handle_ConcurrentRequests_ShouldNotDoubleInsert()
        {
            // 1. Arrange
            var repo = new InMemoryTransferRepository();
            var handler = new CreateTransferHandler(repo,NullLogger<CreateTransferHandler>.Instance);

            var eventId = "unique-event-id-100";
            var command = new CreateTransferCommand
            {
                Events = new List<TransferEventDto>
                {
                    new TransferEventDto
                    {
                        EventId = eventId,
                        Amount = 150.5m,
                        Status = "approved",
                        StationId = "S1",
                        CreatedAt = DateTime.UtcNow
                    }

                }

            };

            // 2. Act
            var tasks = Enumerable.Range(0, 10)
                .Select(_ => handler.Handle(command, CancellationToken.None));

            var results = await Task.WhenAll(tasks);

            // 3. Assert
            var allEvents = await repo.GetByStationIdAsync("S1");

            Assert.Single(allEvents);

            var totalInserted = results.Sum(r => r.Inserted);
            Assert.Equal(1, totalInserted);

            var totalDuplicates = results.Sum(r => r.Duplicates);
            Assert.Equal(9, totalDuplicates);
        }
}   }

