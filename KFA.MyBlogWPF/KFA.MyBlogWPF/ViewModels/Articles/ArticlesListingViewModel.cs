using KFA.MyBlogWPF.Configuration;
using KFA.MyBlogWPF.Models;
using KFA.MyBlogWPF.Services;
using KFA.MyBlogWPF.Stores;
using KFA.MyBlogWPF.ViewModels.Tags;
using KFA.MyBlogWPF.ViewModels.Users;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace KFA.MyBlogWPF.ViewModels.Articles
{
    public class ArticlesListingViewModel : ViewModelBase
    {
        private readonly IApiClient _apiClient;
        private readonly ApiSettings _apiSettings;
        private readonly AppSettings _appSettings;
        private readonly FeatureFlags _featureFlags;
        private readonly ModalNavigationStore _modalNavigationStore;
        private readonly SelectedArticleStore _selectedArticleStore;
        private readonly ArticlesStore _articleStore;
        private readonly IArticleService _articleService;
        private readonly IUserService _userService;
        private readonly ITagService _tagService;
        
        private List<Comment> _allComments;

        private ObservableCollection<ArticlesListingItemViewModel> _articlesListingItemViewModels;
        public IEnumerable<ArticlesListingItemViewModel> ArticlesListingItemViewModels => _articlesListingItemViewModels;

        private ArticlesListingItemViewModel _selectedArticleListingItemViewModel;

        public ArticlesListingItemViewModel SelectedArticleListingItemViewModel
        {
            get
            {
                return _selectedArticleListingItemViewModel;
            }
            set
            {
                _selectedArticleListingItemViewModel = value;
                OnPropertyChanged(nameof(SelectedArticleListingItemViewModel));

                _selectedArticleStore.SelectedArticle = _selectedArticleListingItemViewModel?.Article;
            }
        }
        public ArticlesListingViewModel(
            IApiClient apiClient,
            ApiSettings apiSettings,
            AppSettings appSettings,
            FeatureFlags featureFlags,
            ModalNavigationStore modalNavigationStore, 
            SelectedArticleStore selectedArticleStore, 
            ArticlesStore articleStore,
            IArticleService articleService,
            IUserService userService,
            ITagService tagService)
        {
            _apiClient = apiClient;
            _apiSettings = apiSettings;
            _appSettings = appSettings;
            _featureFlags = featureFlags;
            _modalNavigationStore = modalNavigationStore;
            _selectedArticleStore = selectedArticleStore;
            _articleStore = articleStore;
            _articleService = articleService;
            _userService = userService;
            _tagService = tagService;

            _articlesListingItemViewModels = new ObservableCollection<ArticlesListingItemViewModel>();

            _articleStore.ArticleAdded += OnArticleAddedAsync;
            _articleStore.ArticleUpdated += OnArticleUpdatedAsync;
            _articleStore.ArticleDeleted += OnArticleDeletedAsync;

            ReloadAllArticlesAsync();
        }

        private async Task ReloadAllArticlesAsync()
        {
            try
            {
                //List<Tag> _allTags = await _tagService.GetAllTagAsync();
                var articles = await _articleService.GetAllArticlesAsync();
                
                var users = new List<User>();
                try
                {
                    users = await _userService.GetAllUsersAsync();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"❌ Ошибка получения пользователей при перезагрузке статей: {ex.Message}");
                    ErrorMessage = "Не удалось обновить список пользователей";
                }

                _articlesListingItemViewModels.Clear();
                if (articles != null)
                {
                    foreach (var article in articles)
                    {
                        article.User = users.Where(x => x.Id == article.UserId).FirstOrDefault();
                        _articlesListingItemViewModels.Add(
                            new ArticlesListingItemViewModel(article, _modalNavigationStore, 
                                                            _articleStore, _apiClient, _articleService, _tagService));
                    }
                    Debug.WriteLine($"🔄 Загружено {articles?.Count ?? 0} статей");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Ошибка перезагрузки статуй: {ex.Message}");
                // Можно показать ошибку пользователю
                ErrorMessage = "Не удалось обновить список статей";
            }
        }

        protected override void Dispose()
        {
            _articleStore.ArticleAdded -= OnArticleAddedAsync;
            _articleStore.ArticleUpdated -= OnArticleUpdatedAsync;
            _articleStore.ArticleDeleted -= OnArticleDeletedAsync;

            base.Dispose();
        }

        private async Task OnArticleDeletedAsync(int Id)
        {
            ArticlesListingItemViewModel articleViewModel =
                _articlesListingItemViewModels.FirstOrDefault(x => x.Article.Id == Id);
            if (articleViewModel != null)
            {
                _articlesListingItemViewModels.Remove(articleViewModel);
            }
        }

        private async Task OnArticleUpdatedAsync(Article article)
        {
            //ArticlesListingItemViewModel articleViewModel =
            //    _articlesListingItemViewModels.FirstOrDefault(x => x.Article.Id == article.Id);
            //if(articleViewModel != null)
            //{
            //    articleViewModel.Update(article);
            //}
            foreach (var itemViewModel in ArticlesListingItemViewModels)
            {
                if (itemViewModel.Article.Id == article.Id)
                {
                    itemViewModel.Article = article;
                    itemViewModel.Article.Tags = article.Tags;
                    break;
                }
            }
        }

        private async Task OnArticleAddedAsync(Article article)
        {
            /*ArticlesListingItemViewModel articleViewModel =
                 new ArticlesListingItemViewModel(article, _allTags, _modalNavigationStore, _articleStore);*/
            ReloadAllArticlesAsync();
        }
    }
}
