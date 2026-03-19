using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using TransferSystem.Application.Dtos;
using TransferSystem.Application.Repository;
using TransferSystem.Application.Queries;

namespace TransferSystem.Application.Handlers
{
    public class GetStationSummaryHandler : IRequestHandler<GetStationSummaryQuery, StationSummary>
    {

        private readonly ITransferEventRepository _repo;

        public GetStationSummaryHandler(ITransferEventRepository repo)
        {
            _repo = repo;
        }



        public async Task<StationSummary> Handle(GetStationSummaryQuery request, CancellationToken cancellationToken)
        {

            var events = await _repo.GetByStationIdAsync(request.StationId);

            return new StationSummary
            {
                StationId = request.StationId,
                EventsCount = events.Count,
                TotalApprovedAmount = events
               .Where(x => x.Status == "approved")
               .Sum(x => x.Amount)
            };


        }
    }
}
