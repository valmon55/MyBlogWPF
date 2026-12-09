using KFA.MyBlogWPF.Models;
using KFA.MyBlogWPF.Services;
using KFA.MyBlogWPF.Stores;
using KFA.MyBlogWPF.ViewModels.Articles;
using KFA.MyBlogWPF.ViewModels.Comments;
using KFA.MyBlogWPF.ViewModels.Roles;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KFA.MyBlogWPF.Commands.Comment
{
    public class DeleteCommentCommand : AsyncCommandBase
    {
        private readonly CommentsListingItemViewModel _commentsListingItemViewModel;
        private readonly CommentsStore _commentsStore;
        private readonly IApiClient _apiClient;
        private readonly ICommentService _commentService;

        public DeleteCommentCommand(CommentsListingItemViewModel commentsListingItemViewModel,
                CommentsStore commentsStore,
                IApiClient apiClient,
                ICommentService commentService)
        {
            _commentsListingItemViewModel = commentsListingItemViewModel;
            _commentsStore = commentsStore;
            _apiClient = apiClient;
            _commentService = commentService;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            _commentsListingItemViewModel.ErrorMessage = null;
            _commentsListingItemViewModel.IsDeleting = true;
            Models.Comment comment = _commentsListingItemViewModel.Comment;
            try
            {
                var success = await _commentService.DeleteCommentAsync(comment);
                if (!success)
                {
                    _commentsListingItemViewModel.ErrorMessage = "Не удалось удалить комментарий на сервере";
                }
            }
            catch (Exception ex)
            {
                _commentsListingItemViewModel.ErrorMessage = $"Failed to delete comment {comment.Comment_Text}";
                Debug.WriteLine($"❌ Исключение при удалении: {ex.Message}");

            }
            finally
            {
                _commentsListingItemViewModel.IsDeleting = false;
            }

        }
    }
}
