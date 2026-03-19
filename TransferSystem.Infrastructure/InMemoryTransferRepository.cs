using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using TransferSystem.Application.Repository;
using TransferSystem.Domain.Entities;


namespace TransferSystem.Infrastructure
{
    public class InMemoryTransferRepository : ITransferEventRepository
    {

        private readonly ConcurrentDictionary<string, TransferEvent> _store = new();


        public Task<List<TransferEvent>> GetByStationIdAsync(string stationId)
        {
            return Task.FromResult(
             _store.Values.Where(x => x.StationId == stationId).ToList()
            );
        }

        public Task<bool> TryAddAsync(TransferEvent entity)
        {
            return Task.FromResult(_store.TryAdd(entity.EventId, entity));
        }
    }
}
