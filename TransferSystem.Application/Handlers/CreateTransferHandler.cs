using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using TransferSystem.Application.Command;
using TransferSystem.Application.Repository;
using TransferSystem.Application.Result;
using TransferSystem.Domain.Entities;

namespace TransferSystem.Application.Handler
{
    public class CreateTransferHandler : IRequestHandler<CreateTransferCommand, TransferResult>
    {
        private readonly ITransferEventRepository _repo;
        private readonly ILogger<CreateTransferHandler> _logger;


        public CreateTransferHandler(ITransferEventRepository repo, ILogger<CreateTransferHandler> logger)
        {
            _repo = repo;
            _logger = logger;
        }



        public async Task<TransferResult> Handle(CreateTransferCommand request, 
            CancellationToken cancellationToken)
        {
            int inserted = 0;
            int duplicates = 0;

            foreach (var e in request.Events)
            {
                if (string.IsNullOrEmpty(e.EventId) || e.Amount < 0)
                {
                    duplicates++;
                    continue;
                }

                var entity = new TransferEvent
                {
                    EventId = e.EventId,
                    StationId = e.StationId,
                    Amount = e.Amount,
                    Status = e.Status,
                    CreatedAt = e.CreatedAt
                };

                var added = await _repo.TryAddAsync(entity);

                if (added)
                {
                    inserted++;
                    _logger.LogInformation("Inserted {EventId}", entity.EventId);
                }
                else
                {
                    duplicates++;
                }
            }

            return new TransferResult
            {
                Inserted = inserted,
                Duplicates = duplicates
            };
        }
    }
}
