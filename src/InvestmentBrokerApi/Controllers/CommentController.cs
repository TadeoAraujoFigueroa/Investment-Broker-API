using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Dtos;
using api.Extensions;
using api.Interfaces;
using api.Mappers;
using api.Models;
using InvestmentBrokerApi.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/comment")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentRepository _repo;
        private readonly IStockRepository _stockRepo;
        private readonly ICommentService _commentService;
        private readonly UserManager<AppUser> _userManager;

        public CommentController(ICommentRepository repo, 
        IStockRepository stockRepo, UserManager<AppUser> userManager, ICommentService commentService)
        {
            _repo = repo;
            _stockRepo = stockRepo;
            _userManager = userManager;
            _commentService = commentService;
        }

        [HttpGet]
        public async Task<ActionResult<List<CommentDto>>> GetAll()
        {
            var comments = await _repo.GetAllAsync();
            var commentDtos = comments.Select(c => c.ToDto());
            return Ok(commentDtos);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<ActionResult<CommentDto>> GetComment(int id)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var comment = await _repo.GetCommentByIdAsync(id);
            if (comment == null)
            {
                return NotFound();
            }
            return Ok(comment.ToDto());
        }

        [HttpPost]
        [Authorize]
        [Route("{symbol}")]
        public async Task<ActionResult<CommentDto>> CreateComment(string symbol, CreateCommentDto commentDto)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
    
            var stock = await _stockRepo.GetBySymbolAsync(symbol);

            if(stock == null)
            {
                return BadRequest($"Stock with symbol {symbol} not found.");
            }

            var comment = commentDto.ToModel(stock.Id);
            
            var userName = User.GetUsername();
            var user = await _userManager.FindByNameAsync(userName);

            if(user == null)
            {
                return NotFound("User not found.");
            }

            comment.AppUserId = user.Id;


            await _repo.AddCommentAsync(comment);

            return CreatedAtAction(nameof(GetComment), new { id = comment.Id }, comment.ToDto());
        }

        [HttpPut]
        [Authorize]
        [Route("{id:int}")]
        public async Task<ActionResult<CommentDto>> UpdateComment([FromRoute] int id, [FromBody] UpdateCommentDto commentDto)
        
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userName = User.GetUsername();
            var user = await _userManager.FindByNameAsync(userName);

            if(user == null)
            {
                return NotFound("User not found.");
            }

            if(!await _commentService.IsCommentOwnerAsync(user.Id, id))
            {
                return Forbid();
            }

  
            var existingComment = await _repo.UpdateCommentAsync(id, commentDto.ToModelUpdate(id));

            if (existingComment == null)
            {
                return NotFound("Comment not found");
            }

            return Ok(existingComment.ToDto());
        }

        [HttpDelete]
        [Authorize]
        [Route("{id:int}")]
        public async Task<ActionResult> DeleteComment([FromRoute] int id)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userName = User.GetUsername();
            var user = await _userManager.FindByNameAsync(userName);

            if(user == null)
            {
                return NotFound("User not found.");
            }

            if(!await _commentService.IsCommentOwnerAsync(user.Id, id))
            {
                return Forbid();
            }


            var existingComment = await _repo.DeleteAsync(id);
            if (existingComment == null)
            {
                return NotFound("Comment not found");
            }
            return NoContent();
        }
    }
}