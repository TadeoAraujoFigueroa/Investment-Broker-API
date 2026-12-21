using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using InvestmentBrokerApi.Dtos.Portfolio;

namespace InvestmentBrokerApi.Mappers
{
    public static class PortfolioMapper
    {
        public static PortfolioDto ToDto(this Portfolio portfolio)
        {
            return new PortfolioDto
            {
                AppUserId = portfolio.AppUserId,
                StockSymbol = portfolio.Stock!.Symbol
            };
        }
    }
}