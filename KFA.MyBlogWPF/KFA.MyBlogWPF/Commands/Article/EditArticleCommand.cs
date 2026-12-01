using KFA.MyBlogWPF.Stores;
using KFA.MyBlogWPF.ViewModels.Articles;
using Model = KFA.MyBlogWPF.Models;
using KFA.MyBlogWPF.ViewModels.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KFA.MyBlogWPF.Services;
using KFA.MyBlogWPF.Models;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace KFA.MyBlogWPF.Commands.Article
{
    public class EditArticleCommand : AsyncCommandBase
    {
        private readonly EditArticleViewModel _editArticleViewModel;
        private readonly ModalNavigationStore _modalNavigationStore;
        private readonly ArticlesStore _articlesStore;
        private readonly IApiClient _apiClient;
        private readonly IArticleService _articleService;

        public EditArticleCommand(
            EditArticleViewModel editArticleViewModel,
            ModalNavigationStore modalNavigationStore,
            ArticlesStore articlesStore,
            IApiClient apiClient,
            IArticleService articleService)
        {
            _editArticleViewModel = editArticleViewModel;
            _modalNavigationStore = modalNavigationStore;
            _articlesStore = articlesStore;
            _apiClient = apiClient;
            _articleService = articleService;
        }
        public event EventHandler CanExecuteChanged;
        public bool CanExecute(object parameter)
        {
            return _editArticleViewModel.ArticleDetailsFormViewModel.CanSubmit;
        }
        public override async Task ExecuteAsync(object parameter)
        {
            try
            {
                ArticleDetailsFormViewModel formViewModel = _editArticleViewModel.ArticleDetailsFormViewModel;

                Model.Article article = new Model.Article()
                {
                    Id = _editArticleViewModel.ArticleId,                
                    ArticleDate = formViewModel.ArticleDate,
                    Title = formViewModel.Title,
                    Content = formViewModel.Content,
                    UserId = formViewModel.AuthorId,
                    Tags = formViewModel.GetSelectedTags(),
                };
                // Send API request to Edit Article

                if (string.IsNullOrEmpty(article.Title) || string.IsNullOrEmpty(article.Content))
                {
                    _editArticleViewModel.ErrorMessage = "Заголовок или содержимое статьи не должны быть пустыми!";
                    return;
                }

                _editArticleViewModel.ErrorMessage = null;
                _editArticleViewModel.IsLoading = true;

                var success = await _articleService.UpdateArticleAsync(article);
                if (!success)
                {
                    _editArticleViewModel.ErrorMessage = "Не удалось обновить статью на сервере";
                }

                await _articlesStore.Update(article);
            }
            catch (ValidationException ex)
            {
                Debug.WriteLine($"❌ Ошибка валидации при обновлении статьи: {ex.Message}");
                _editArticleViewModel.ErrorMessage = ex.Message;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Исключение при обновлении статьи: {ex.Message}");
                _editArticleViewModel.ErrorMessage = $"❌ Исключение при обновлении статьи: {ex.Message}";
            }
            finally
            {
                _editArticleViewModel.IsLoading = false;
                _modalNavigationStore.Close();
            }
        }
    }
}
