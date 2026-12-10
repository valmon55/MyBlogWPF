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

        public async Task<bool> AddCommentAsync(Comment comment)
        {
            if (string.IsNullOrWhiteSpace(comment.Comment_Text))
                Debug.WriteLine("❌ Комментарий не должен быть пустым");

            const string endpoint = "Comment/AddComment";
            try
            {
                var request = new AddCommentRequest()
                {
                    Comment = comment.Comment_Text,
                    ArticleId = comment.ArticleId
                };

                var response = await _apiClient.PostAsync<AddCommentRequest, CommentResponse>(endpoint, request);
                if (response.IsSuccess)
                {
                    Debug.WriteLine($"✅ Комментарий {request.Comment} успешно добавлен");

                    await _commentsStore.Add(comment);
                    return true;
                }
                Debug.WriteLine($"Ошибка при добавлении комментария {comment.Comment_Text}");
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"❌ Исключение при добавлении комментария: {comment.Comment_Text}");
            }

        }

        public async Task<bool> DeleteCommentAsync(Comment comment)
        {
            try
            {
                var endpoint = $"Comment/Delete?Id={comment.Id}";

                var response = await _apiClient.DeleteAsync(endpoint);
                if (response.IsSuccessStatusCode)
                {
                    Debug.WriteLine($"✅ Комментарий {comment.Comment_Text} удален");
                    await _commentsStore.Delete(comment.Id);
                    return true;
                }
                Debug.WriteLine($"Ошибка при удалении комментария {comment.Comment_Text}");
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"❌ Исключение при удалении комментария: {comment.Comment_Text}");
            }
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

        public async Task<bool> UpdateCommentAsync(Comment comment)
        {
            if (string.IsNullOrEmpty(comment.Comment_Text))
                throw new ArgumentException("Комментарий не должен быть пустым", nameof(comment.Comment_Text));

            const string endpoint = "Comment/Update";
            try
            {
                var request = new EditCommentRequest()
                {
                    Id = comment.Id,
                    Comment = comment.Comment_Text
                };

                Debug.WriteLine($"⏱️ Начало обновления комментария ID={comment.Id}");
                var response = await _apiClient.PostAsync<EditCommentRequest, CommentResponse>(endpoint, request);
                Debug.WriteLine($"⏱️ Завершение обновления. Success={response.IsSuccess}");
                if (response.IsSuccess)
                {
                    Debug.WriteLine($"✅ Комментарий c Id: {request.Id} и текстом: {request.Comment} успешно обновлен");
                    return true;
                }
                Debug.WriteLine($"Ошибка при обновлении комментария: {comment.Comment_Text}");
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"❌ Исключение при обновлении комментария c Id: {comment.Id} и текстом: {comment.Comment_Text}");
            }
        }
    }
}
