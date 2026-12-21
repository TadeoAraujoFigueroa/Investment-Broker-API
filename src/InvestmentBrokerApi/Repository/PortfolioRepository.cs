using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Interfaces;
using api.Models;
using InvestmentBrokerApi.Dtos.Portfolio;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class PortfolioRepository : IPortfolioRepository
    {
        private readonly ApplicationDBContext _context;
        public PortfolioRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Portfolio> AddStockToPortfolioAsync(Portfolio portfolio)
        {
            await _context.Portfolios.AddAsync(portfolio);
            await _context.SaveChangesAsync();
            return portfolio;
        }

        public async Task<Portfolio?> DeletePortfolio(Portfolio portfolio)
        {
    
            if(portfolio == null)
            {
                return null;
            }

            _context.Portfolios.Remove(portfolio);
            await _context.SaveChangesAsync();

            return portfolio;
        }

        public async Task<List<PortfolioDto>> GetUserPortfolioAsync(AppUser appUser)
        {
            return await _context.Portfolios
                .Where(u => u.AppUserId == appUser.Id)
                .Select(p => new PortfolioDto
                {
                    StockSymbol = p.Stock!.Symbol,
                    AppUserId = p.AppUserId
                })
                .ToListAsync();
                
        }

        public async Task<Portfolio?> PortfolioExistsAsync(AppUser user, string symbol)
        {
            return await _context.Portfolios.FirstOrDefaultAsync(p => p.AppUserId == user.Id &&
            p.Stock!.Symbol.ToLower() == symbol.ToLower());
        }

        public async Task<bool> UserHasStockAsync(AppUser user, string symbol)
        {
            return await _context.Portfolios.AnyAsync(p => p.AppUserId == user.Id &&
            p.Stock!.Symbol.ToLower() == symbol.ToLower());
        }
    }

    
}