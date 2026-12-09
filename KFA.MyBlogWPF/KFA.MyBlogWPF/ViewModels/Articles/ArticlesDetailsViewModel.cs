using KFA.MyBlogWPF.Commands.Comment;
using KFA.MyBlogWPF.Configuration;
using KFA.MyBlogWPF.Models;
using KFA.MyBlogWPF.Services;
using KFA.MyBlogWPF.Stores;
using KFA.MyBlogWPF.ViewModels.Comments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Linq;

namespace KFA.MyBlogWPF.ViewModels.Articles
{
    public class ArticlesDetailsViewModel : ViewModelBase
    {
        private readonly SelectedArticleStore _selectedArticleStore;
        private readonly IApiClient _apiClient;
        private readonly ApiSettings _apiSettings;
        private readonly AppSettings _appSettings;
        private readonly ModalNavigationStore _modalNavigationStore;
        private readonly CommentsStore _commentsStore;
        private readonly ICommentService _commentService;
        private readonly IUserService _userService;
        private Article SelectedArticle => _selectedArticleStore.SelectedArticle;
        public bool HasSelectedArticle => SelectedArticle != null;
        public string Title => SelectedArticle?.Title;
        public string Content => SelectedArticle?.Content;
        public string ArticleDate => SelectedArticle?.ArticleDate.ToShortDateString();
        public string AuthorId => SelectedArticle?.UserId;
        public User Author => SelectedArticle?.User;
        public string ShortName => SelectedArticle?.User.Last_Name + " " + SelectedArticle?.User.First_Name;
        public IEnumerable<Tag> Tags => SelectedArticle?.Tags;
        public IEnumerable<Comment> Comments => SelectedArticle?.Comments;

        private CommentsListingViewModel _commentsListingViewModel;
        public CommentsListingViewModel CommentsListingViewModel
        {
            get { return _commentsListingViewModel; }
            set
            {
                _commentsListingViewModel = value;
                OnPropertyChanged(nameof(CommentsListingViewModel));
            }
        }
        private ICommand _addCommentButton;
        public ICommand AddCommentCommand {
            get { return _addCommentButton; }
            private set
            {
                _addCommentButton = value;
                OnPropertyChanged(nameof(AddCommentCommand));
            }     
        }
        public ArticlesDetailsViewModel(SelectedArticleStore selectedArticleStore,
                                        ModalNavigationStore modalNavigationStore,
                                        CommentsStore commentsStore,
                                        ICommentService commentService,
                                        IApiClient apiClient,
                                        ApiSettings apiSettings,
                                        AppSettings appSettings,
                                        IUserService userService)
        {
            _selectedArticleStore = selectedArticleStore;
            _apiClient = apiClient;
            _apiSettings = apiSettings;
            _appSettings = appSettings;
            _modalNavigationStore = modalNavigationStore;
            _commentsStore = commentsStore;
            _commentService = commentService;
            //_commentsListingViewModel = new CommentsListingViewModel(SelectedArticle.Id, modalNavigationStore, commentsStore);

            _selectedArticleStore.SelectedArticleChanged += SelectedArticleStore_SelectedArticleChanged;

            _commentsStore.CommentAdded += OnCommentAdded;
            _commentsStore.CommentUpdated += OnCommentUpdated;
            _commentsStore.CommentDeleted += OnCommentDeleted;

            AddCommentCommand = new OpenAddCommentCommand(modalNavigationStore, commentsStore, null, apiClient, commentService);
            _userService = userService;
        }

        private async Task OnCommentDeleted(int Id)
        {
            CommentsListingViewModel?.DeleteComment(Id);
        }

        private async Task OnCommentUpdated(Comment comment)
        {
            if (SelectedArticle != null && comment.ArticleId == SelectedArticle.Id)
            {
                CommentsListingViewModel?.UpdateComment(comment);
            }
        }

        private async Task OnCommentAdded(Comment comment)
        {
            if (SelectedArticle != null  && comment.ArticleId ==SelectedArticle.Id)
            {
                CommentsListingViewModel?.AddComment(comment);
            }
        }

        protected override void Dispose()
        {
            _selectedArticleStore.SelectedArticleChanged -= SelectedArticleStore_SelectedArticleChanged;
            _commentsStore.CommentAdded -= OnCommentAdded;
            _commentsStore.CommentUpdated -= OnCommentUpdated;
            _commentsStore.CommentDeleted -= OnCommentDeleted;
            base.Dispose();
        }
        private void SelectedArticleStore_SelectedArticleChanged()
        {
            OnPropertyChanged(nameof(HasSelectedArticle));
            OnPropertyChanged(nameof(Title));
            OnPropertyChanged(nameof(Content));
            OnPropertyChanged(nameof(ArticleDate));
            OnPropertyChanged(nameof(AuthorId));
            OnPropertyChanged(nameof(Author));
            OnPropertyChanged(nameof(Tags));
            OnPropertyChanged(nameof(Comments));
            if (SelectedArticle != null)
            {
                AddCommentCommand = new OpenAddCommentCommand(_modalNavigationStore, _commentsStore, SelectedArticle.Id, _apiClient, _commentService);
                LoadCommentsForArticle(SelectedArticle);
            }
            else
            {
                AddCommentCommand = new OpenAddCommentCommand(_modalNavigationStore, _commentsStore, null, _apiClient, _commentService);
                CommentsListingViewModel = null;
            }
        }
        public async Task LoadCommentsForArticle(Article article)
        {
            CommentsListingViewModel = new CommentsListingViewModel(article, _modalNavigationStore, 
                                                                    _commentsStore, _commentService,
                                                                    _apiClient, _apiSettings, _appSettings,
                                                                    _userService);
            await CommentsListingViewModel.ReloadAllArticleCommentsAsync(article);
        }
    }
}
