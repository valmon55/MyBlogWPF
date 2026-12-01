using KFA.MyBlogWPF.Stores;
using KFA.MyBlogWPF.ViewModels.Articles;
using Model = KFA.MyBlogWPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KFA.MyBlogWPF.Services;

namespace KFA.MyBlogWPF.Commands.Article
{
    public class OpenEditArticleCommand : AsyncCommandBase
    {
        private readonly ArticlesListingItemViewModel _articlesListingItemViewModel;
        private readonly ModalNavigationStore _modalNavigationStore;
        private readonly ArticlesStore _articlesStore;
        private readonly IApiClient _apiClient;
        private readonly IArticleService _articleService;
        private readonly ITagService _tagService;

        public OpenEditArticleCommand(ArticlesListingItemViewModel articlesListingItemViewModel, 
                                      ModalNavigationStore modalNavigationStore, 
                                      ArticlesStore articlesStore,
                                      IApiClient apiClient,
                                      IArticleService articleService,
                                      ITagService tagService)
        {
            _articlesListingItemViewModel = articlesListingItemViewModel;
            _modalNavigationStore = modalNavigationStore;
            _articlesStore = articlesStore;
            _apiClient = apiClient;
            _articleService = articleService;   
            _tagService = tagService;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            Model.Article article = _articlesListingItemViewModel.Article;
            var _allTags = await _tagService.GetAllTagAsync();
            EditArticleViewModel editArticleViewModel = 
                new EditArticleViewModel(article, _articlesStore, _modalNavigationStore, _apiClient, _articleService, _allTags);
            _modalNavigationStore.CurrentViewModel = editArticleViewModel;
        }
    }
}
