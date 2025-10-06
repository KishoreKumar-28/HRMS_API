using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Event
{
    public interface IEventGreetingRepository
    {
        Task AddAsync(EventGreeting entity, CancellationToken ct = default);
        Task<List<EventGreeting>> GetSentGreetingsAsync(int senderId, Guid companyId, CancellationToken ct = default);
        Task<List<EventGreeting>> GetReceivedGreetingsAsync(int recipientId, Guid companyId, CancellationToken ct = default);
    }
}
