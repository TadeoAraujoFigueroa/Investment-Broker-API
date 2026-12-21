using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Interfaces;
using InvestmentBrokerApi.Interfaces;

namespace InvestmentBrokerApi.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        public CommentService(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }
        public async Task<bool> IsCommentOwnerAsync(string userId, int commentId)
        {
            var comment = await _commentRepository.GetCommentByIdAsync(commentId);
            
            if (comment == null)
            {
                return false;
            }
            return comment.AppUserId == userId;
        }
    }


}