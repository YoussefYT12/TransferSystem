using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TransferSystem.Application.Dtos;

namespace TransferSystem.Application.Queries
{
    public class GetStationSummaryQuery : IRequest<StationSummary>
    {
        public string StationId { get; set; }

    }
}
