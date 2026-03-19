using System;
using System.Collections.Generic;
using System.Text;
using TransferSystem.Domain.Entities;

namespace TransferSystem.Application.Repository
{
    public interface ITransferEventRepository
    {
        Task<bool> TryAddAsync(TransferEvent entity);
        Task<List<TransferEvent>> GetByStationIdAsync(string stationId);
    }
}

