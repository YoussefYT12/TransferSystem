using System;
using System.Collections.Generic;
using System.Text;

namespace TransferSystem.Application.Dto
{
    public class TransferEventDto
    {
        public string EventId { get; set; }
        public string StationId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
