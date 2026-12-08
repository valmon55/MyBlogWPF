using KFA.MyBlogWPF.Models;
using KFA.MyBlogWPF.Services.DTOs;
using KFA.MyBlogWPF.Stores;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KFA.MyBlogWPF.Services
{
    public class CommentService : ICommentService
    {
        private readonly IApiClient _apiClient;
        private readonly CommentsStore _commentsStore;

        public CommentService(IApiClient apiClient, CommentsStore commentsStore)
        {
            _apiClient = apiClient;
            _commentsStore = commentsStore;
        }

        public Task<bool> AddCommentAsync(Comment comment)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteCommentAsync(Comment comment)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Comment>> GetAllArticleCommentsAsync(Article article)
        {
            Debug.WriteLine($"⏱️ Запрос всех комментариев статьи");
            var commentsRequest = await _apiClient.GetAsync<List<CommentRequest>>($"Comment/AllArticleComments?articleId={article.Id}");
            Debug.WriteLine($"⏱️ Получено {commentsRequest?.Count ?? 0} комментариев для статьи {article.Title}");
            var comments = commentsRequest.Select(x => new Comment()
            {
                Id = x.Id,
                Article = article,
                ArticleId = article.Id,
                Comment_Text = x.Comment,
                CommentDate = x.CommentDate,
                UserId = x.UserId
            }).ToList();
            return comments;

        }

        public Task<bool> UpdateCommentAsync(Comment comment)
        {
            throw new NotImplementedException();
        }
    }
}
