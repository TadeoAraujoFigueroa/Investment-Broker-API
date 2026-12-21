using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using InvestmentBrokerApi.Dtos.Portfolio;

namespace api.Interfaces
{
    public interface IPortfolioRepository
    {
        Task<List<PortfolioDto>> GetUserPortfolioAsync(AppUser appUser);

        Task<Portfolio> AddStockToPortfolioAsync(Portfolio portfolio);

        Task<Portfolio?> DeletePortfolio(Portfolio portfolio);

        Task<Portfolio?> PortfolioExistsAsync(AppUser user, string symbol);

        Task<bool> UserHasStockAsync(AppUser user, string symbol);

    }
}
        