using KFA.MyBlogWPF.Stores;
using KFA.MyBlogWPF.ViewModels.Comments;
using Model = KFA.MyBlogWPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KFA.MyBlogWPF.Services;
using KFA.MyBlogWPF.Models;
using KFA.MyBlogWPF.ViewModels.Articles;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace KFA.MyBlogWPF.Commands.Comment
{
    public class EditCommentCommand : AsyncCommandBase
    {
        private readonly EditCommentViewModel _editCommentViewModel;
        private readonly ModalNavigationStore _modalNavigationStore;
        private readonly CommentsStore _commentsStore;
        private readonly IApiClient _apiClient;
        private readonly ICommentService _commentService;

        public EditCommentCommand(
            EditCommentViewModel editCommentViewModel, 
            ModalNavigationStore modalNavigationStore, 
            CommentsStore commentsStore, 
            IApiClient apiClient, 
            ICommentService commentService)
        {
            _editCommentViewModel = editCommentViewModel;
            _modalNavigationStore = modalNavigationStore;
            _commentsStore = commentsStore;
            _apiClient = apiClient;
            _commentService = commentService;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            try
            {
                CommentDetailsFormViewModel formViewModel = _editCommentViewModel.CommentDetailsFormViewModel;
                Model.Comment comment = new Model.Comment()
                {
                    Id = _editCommentViewModel.CommentId,
                    ArticleId = _editCommentViewModel.ArticleId,
                    Comment_Text = formViewModel.CommentText,
                    CommentDate = DateTime.Now
                };
                if (string.IsNullOrEmpty(comment.Comment_Text))
                {
                    _editCommentViewModel.ErrorMessage = "Комментарий не должен быть пустыми!";
                    return;
                }

                _editCommentViewModel.ErrorMessage = null;
                _editCommentViewModel.IsLoading = true;

                var success = await _commentService.UpdateCommentAsync(comment);
                if (!success)
                {
                    _editCommentViewModel.ErrorMessage = "Не удалось обновить комментарий на сервере";
                }

                await _commentsStore.Update(comment);
            }
            catch (ValidationException ex)
            {
                Debug.WriteLine($"❌ Ошибка валидации при обновлении комментария: {ex.Message}");
                _editCommentViewModel.ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Исключение при обновлении комментария: {ex.Message}");
                _editCommentViewModel.ErrorMessage = $"❌ Исключение при обновлении комментария: {ex.Message}";
            }
            finally
            {
                _editCommentViewModel.IsLoading = false;
                _modalNavigationStore.Close();
            }
        }
    }
}
