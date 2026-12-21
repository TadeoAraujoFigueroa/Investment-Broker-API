using System;
using System.Collections.Generic;
using System.Linq;
using api.Extensions;
using api.Interfaces;
using api.Models;
using InvestmentBrokerApi.Interfaces;
using InvestmentBrokerApi.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;


namespace api.Controllers
{
    [Route("api/portfolio")]
    [ApiController]

    public class PortfolioController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IPortfolioService _portfolioService;
        private readonly IPortfolioRepository _portfolioRepo;

        public PortfolioController(UserManager<AppUser> userManager,   
        IPortfolioRepository portfolioRepo, IPortfolioService portfolioService)
        {
            _userManager = userManager;
            _portfolioRepo = portfolioRepo;
            _portfolioService = portfolioService;
        }

        [HttpGet]
        [Authorize]

        public async Task<IActionResult> GetUserPortfolio()
        {
            var userName = User.GetUsername();

            var user =  await _userManager.FindByNameAsync(userName);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var portfolio = await _portfolioRepo.GetUserPortfolioAsync(user);


            return Ok(portfolio);

        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddPortfolio(string symbol)
        {
            var userName = User.GetUsername();

            var user = await _userManager.FindByNameAsync(userName);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var stock = await _portfolioService.StockExists(symbol);

            if (stock == null)
            {
                return NotFound("Stock not found.");
            }

            // Add stock to user's portfolio
            // Implementation for adding stock to portfolio goes here

         
            if(await _portfolioService.UserHasStockAsync(user, symbol))
            {
                return BadRequest("Stock already exists in the portfolio.");
            }

            var portfolio = new Portfolio
            {
                AppUserId = user.Id,
                StockId = stock.Id
            };

            await _portfolioRepo.AddStockToPortfolioAsync(portfolio);

            if(portfolio == null)
            {
                return StatusCode(500,  "Failed to add stock to portfolio.");
            }

            return Ok(portfolio);
        }

        [HttpDelete]
        [Authorize]
        public async Task<IActionResult> DeletePortfolio(string symbol)
        {
            var userName = User.GetUsername();

            var user = await _userManager.FindByNameAsync(userName);

            if (user == null)
            {
                return NotFound("User not found.");
            }

            var portfolioExists = await _portfolioService.PortfolioExistsAsync(user, symbol);

            if(portfolioExists == null)
            {
                return NotFound("Stock not found in the portfolio.");
            }
            var deletedPortfolio = await _portfolioRepo.DeletePortfolio(portfolioExists);


            return Ok(deletedPortfolio!.ToDto());
        }

    }
}