using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace InvestmentBrokerApi.Interfaces
{
    public interface IPortfolioService
    {
        Task<Portfolio?> PortfolioExistsAsync(AppUser user, string symbol);
        Task<Stock?> StockExists(string symbol);

        Task<bool> UserHasStockAsync(AppUser user, string symbol);
    }
       
        
}
        