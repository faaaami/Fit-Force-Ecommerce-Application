using SupplementStore.Application.DTOs.ContactForm;
using SupplementStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Application.Interfaces.Services
{
    public interface IContactService
    {
        Task CreateAsync(CreateContactMessageRequest request);
        Task<List<ContactMessage>> GetAllMessagesAsync();

    }
}
