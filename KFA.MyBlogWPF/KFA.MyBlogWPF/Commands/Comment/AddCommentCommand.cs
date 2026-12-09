using KFA.MyBlogWPF.Stores;
using KFA.MyBlogWPF.ViewModels;
using KFA.MyBlogWPF.ViewModels.Comments;
using Models = KFA.MyBlogWPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using KFA.MyBlogWPF.Services;
using KFA.MyBlogWPF.ViewModels.Articles;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace KFA.MyBlogWPF.Commands.Comment
{
    public class AddCommentCommand : AsyncCommandBase
    {
        private readonly AddCommentViewModel _addCommentViewModel;
        private readonly ModalNavigationStore _modalNavigationStore;
        private readonly CommentsStore _commentsStore;
        private readonly IApiClient _apiClient;
        private readonly ICommentService _commentService;
        private readonly int _articleId;

        public AddCommentCommand(AddCommentViewModel addCommentViewModel,
                                ModalNavigationStore modalNavigationStore,
                                CommentsStore commentsStore, 
                                int articleId, 
                                IApiClient apiClient, 
                                ICommentService commentService)
        {
            _addCommentViewModel = addCommentViewModel;
            _modalNavigationStore = modalNavigationStore;
            _commentsStore = commentsStore;
            _articleId = articleId;
            _apiClient = apiClient;
            _commentService = commentService;
        }
        public event EventHandler CanExecuteChanged;
        public bool CanExecute(object parameter) => true;
        public override async Task ExecuteAsync(object parameter)
        {
            CommentDetailsFormViewModel formViewModel = _addCommentViewModel.CommentDetailsFormViewModel;
            Models.Comment comment = new Models.Comment()
            {
                Comment_Text = formViewModel.CommentText,
                CommentDate = DateTime.Now,
                ArticleId = _articleId,
            };

            try
            {
                if (string.IsNullOrEmpty(comment.Comment_Text))
                {
                    _addCommentViewModel.ErrorMessage = "Комментарий не может быть пустым";
                    return;
                }

                _addCommentViewModel.ErrorMessage = null;
                _addCommentViewModel.IsLoading = true;

                var success = await _commentService.AddCommentAsync(comment);
                if (!success)
                {
                    _addCommentViewModel.ErrorMessage = "Не удалось добавить комментарий на сервере";
                }

            }
            catch (ValidationException ex)
            {
                Debug.WriteLine($"❌ Ошибка валидации при добавлении комментария: {ex.Message}");
                _addCommentViewModel.ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Исключение при добавлении комментария: {ex.Message}");
                _addCommentViewModel.ErrorMessage = $"❌ Исключение при добавлении комментария: {ex.Message}";
            }
            finally
            {
                _addCommentViewModel.IsLoading = false;
                _modalNavigationStore.Close();
            }
        }
    }
}
