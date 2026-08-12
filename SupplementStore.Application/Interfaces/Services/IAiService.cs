using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplementStore.Application.Interfaces.Services
{
    public interface IAiService
    {
        Task<string> AskAsync(string question, string? context = null);
    }
}
