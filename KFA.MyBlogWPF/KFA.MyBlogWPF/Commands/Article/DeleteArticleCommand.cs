using KFA.MyBlogWPF.Stores;
using KFA.MyBlogWPF.ViewModels.Articles;
using Model = KFA.MyBlogWPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KFA.MyBlogWPF.Services;
using KFA.MyBlogWPF.Models;
using KFA.MyBlogWPF.ViewModels.Tags;
using System.Diagnostics;

namespace KFA.MyBlogWPF.Commands.Article
{
    public class DeleteArticleCommand : AsyncCommandBase
    {
        private readonly ArticlesListingItemViewModel _articlesListingItemViewModel;
        private readonly ArticlesStore _articleStore;
        private readonly IApiClient _apiClient;
        private readonly IArticleService _articleService;

        public DeleteArticleCommand(
            ArticlesListingItemViewModel articlesListingItemViewModel, 
            ArticlesStore articleStore, 
            IApiClient apiClient, 
            IArticleService articleService)
        {
            _articlesListingItemViewModel = articlesListingItemViewModel;
            _articleStore = articleStore;
            _apiClient = apiClient;
            _articleService = articleService;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            _articlesListingItemViewModel.ErrorMessage = null;
            _articlesListingItemViewModel.IsDeleting = true;
            Model.Article article = _articlesListingItemViewModel.Article;
            try
            {
                var success = await _articleService.DeleteArticleAsync(article);
                if (!success)
                {
                    _articlesListingItemViewModel.ErrorMessage = "Не удалось удалить статью на сервере";
                }
            }
            catch (Exception ex)
            {
                _articlesListingItemViewModel.ErrorMessage = $"Failed to delete article {article.Title}";
                Debug.WriteLine($"❌ Исключение при удалении: {ex.Message}");
            }
            finally
            {
                _articlesListingItemViewModel.IsDeleting = false;
            }
        }
    }
}
