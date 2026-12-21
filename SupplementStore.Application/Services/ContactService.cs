using SupplementStore.Application.DTOs.Realtime;
using SupplementStore.Application.DTOs.ContactForm;
using SupplementStore.Application.Interfaces.Repositories;
using SupplementStore.Application.Interfaces.Services;
using SupplementStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Application.Services
{
    public class ContactService :IContactService
    {
        private readonly IContactRepository _repository;
        private readonly INotificationPublisher _notifier;

        public ContactService(IContactRepository repository, INotificationPublisher notifier)
        {
            _repository = repository;
            _notifier = notifier;
        }


        public async Task CreateAsync(CreateContactMessageRequest request)
        {
            var message = new ContactMessage
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Email = request.Email,
                Subject = request.Subject,
                Message = request.Message,
                CreatedAt = DateTime.UtcNow

            };

            await _repository.AddAsync(message);
            await _repository.SaveChangesAsync();

            await _notifier.ToAdminsAsync(new RealtimeEvent("contact.received", "New message",
                "A customer sent a message through the contact form.", null));
        }
        public async Task<List<ContactMessage>>
    GetAllMessagesAsync()
        {
            return await _repository.GetAllAsync();
        }
    }
}
