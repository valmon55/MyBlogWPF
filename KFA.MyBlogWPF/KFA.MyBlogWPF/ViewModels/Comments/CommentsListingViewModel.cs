using KFA.MyBlogWPF.Configuration;
using KFA.MyBlogWPF.Models;
using KFA.MyBlogWPF.Services;
using KFA.MyBlogWPF.Stores;
using KFA.MyBlogWPF.ViewModels.Articles;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace KFA.MyBlogWPF.ViewModels.Comments
{
    public class CommentsListingViewModel : ViewModelBase
    {
        private Article _article;
        private readonly IApiClient _apiClient;
        private readonly ApiSettings _apiSettings;
        private readonly AppSettings _appSettings;
        private readonly ModalNavigationStore _modalNavigationStore;
        private readonly CommentsStore _commentsStore;
        private readonly ICommentService _commentService;
        private readonly IUserService _userService;

        private readonly ObservableCollection<CommentsListingItemViewModel> _commentsListingItemViewModels;
        public IEnumerable<CommentsListingItemViewModel> CommentsListingItemViewModels => _commentsListingItemViewModels;
        public CommentsListingViewModel(
            Article article,
            ModalNavigationStore modalNavigationStore,
            CommentsStore commentsStore,
            ICommentService commentService,
            IApiClient apiClient,
            ApiSettings apiSettings,
            AppSettings appSettings,
            IUserService userService)
        {
            _article = article;

            _apiClient = apiClient;
            _apiSettings = apiSettings;
            _appSettings = appSettings;
            _modalNavigationStore = modalNavigationStore;
            _commentsStore = commentsStore;
            _commentService = commentService;
            ///Пока так
            ///TODO: при интеграции запрашивать список комментариев 
            _commentsListingItemViewModels = new ObservableCollection<CommentsListingItemViewModel>();

            //comments = new ObservableCollection<Comment>();

            _commentsStore.CommentAdded += OnCommentAddedAsync;
            _commentsStore.CommentUpdated += OnCommentUpdated;
            _commentsStore.CommentDeleted += OnCommentDeleted;
            _userService = userService;

            //LoadComments();
        }

        private async Task OnCommentDeleted(int obj)
        {
            throw new NotImplementedException();
        }

        private async Task OnCommentUpdated(Comment comment)
        {
            throw new NotImplementedException();
        }

        private async Task OnCommentAddedAsync(Comment comment)
        {
            await ReloadAllArticleCommentsAsync(_article);
        }

        public async Task ReloadAllArticleCommentsAsync(Article article)
        {
            try
            {
                //List<Tag> _allTags = await _tagService.GetAllTagAsync();
                var comments = await _commentService.GetAllArticleCommentsAsync(article);

                var users = new List<User>();
                try
                {
                    users = await _userService.GetAllUsersAsync();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"❌ Ошибка получения пользователей при перезагрузке комментариев: {ex.Message}");
                    ErrorMessage = "Не удалось обновить список пользователей";
                }

                _commentsListingItemViewModels.Clear();
                if (comments != null)
                {
                    foreach (var comment in comments)
                    {
                        comment.User = users.Where(x => x.Id == comment.UserId).FirstOrDefault();
                        _commentsListingItemViewModels.Add(
                            new CommentsListingItemViewModel(article, comment, _modalNavigationStore,
                                                            _commentsStore, _commentService, _apiClient));
                    }
                    Debug.WriteLine($"🔄 Загружено {comments?.Count ?? 0} комментариев");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Ошибка перезагрузки комментариев: {ex.Message}");
                // Можно показать ошибку пользователю
                ErrorMessage = "Не удалось обновить список комментариев";
            }
        }

        protected override void Dispose()
        {
            _commentsStore.CommentAdded -= OnCommentAddedAsync;
            _commentsStore.CommentUpdated -= OnCommentUpdated;
            _commentsStore.CommentDeleted -= OnCommentDeleted;

            base.Dispose();
        }
        public void DeleteComment(int commentId)
        {
            CommentsListingItemViewModel commentViewModel = 
                _commentsListingItemViewModels.FirstOrDefault(x => x.Id == commentId);
            if (commentViewModel != null)
            {
                _commentsListingItemViewModels.Remove(commentViewModel);
            }
        }

        public void UpdateComment(Comment comment)
        {
            CommentsListingItemViewModel commentViewModel = 
                _commentsListingItemViewModels.FirstOrDefault(x => x.Id == comment.Id);
            if(commentViewModel != null)
            {
                commentViewModel.Update(comment);
            }
        }

        public void AddComment(Comment comment)
        {
            //CommentsListingItemViewModel commentViewModel = new CommentsListingItemViewModel(
            //    _articleId,
            //    comment,
            //    _modalNavigationStore,
            //    _commentsStore
            //    );
            //_commentsListingItemViewModels.Add(commentViewModel);
        }
    }
}
