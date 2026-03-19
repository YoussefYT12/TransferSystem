using System;
using System.Collections.Generic;
using System.Text;

namespace TransferSystem.Application.Dtos
{
    public class StationSummary
    {
        public string StationId { get; set; }
        public int EventsCount { get; set; }
        public decimal TotalApprovedAmount { get; set; }
    }
}
