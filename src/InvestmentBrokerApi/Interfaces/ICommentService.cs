using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InvestmentBrokerApi.Interfaces
{
    public interface ICommentService
    {
        Task<bool> IsCommentOwnerAsync(string userId, int commentId);
    }
}