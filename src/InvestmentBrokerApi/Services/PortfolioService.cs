using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Interfaces;
using api.Models;
using InvestmentBrokerApi.Interfaces;

namespace InvestmentBrokerApi.Services
{
    public class PortfolioService : IPortfolioService
    {
        private readonly IStockRepository _stockRepo;
        private readonly IPortfolioRepository _portfolioRepo;
        public PortfolioService(IStockRepository stockRepo, IPortfolioRepository portfolioRepo)
        {
            _stockRepo = stockRepo;
            _portfolioRepo = portfolioRepo;
        }
        public async Task<Portfolio?> PortfolioExistsAsync(AppUser user, string symbol)
        {
            return await _portfolioRepo.PortfolioExistsAsync(user, symbol);
        }

        public async Task<Stock?> StockExists(string symbol)
        {
            return await _stockRepo.GetBySymbolAsync(symbol);
        }

        public async Task<bool> UserHasStockAsync(AppUser user, string symbol)
        {
            return await _portfolioRepo.UserHasStockAsync(user, symbol);
        }
    }
}