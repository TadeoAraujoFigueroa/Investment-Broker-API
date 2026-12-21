using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InvestmentBrokerApi.Dtos.Portfolio
{
    public class PortfolioDto
    {
        public string? AppUserId { get; set; }
        public string? StockSymbol { get; set; }
    }
}