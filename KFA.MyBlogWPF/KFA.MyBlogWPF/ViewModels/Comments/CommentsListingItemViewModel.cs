using KFA.MyBlogWPF.Commands.Comment;
using KFA.MyBlogWPF.Models;
using KFA.MyBlogWPF.Services;
using KFA.MyBlogWPF.Stores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace KFA.MyBlogWPF.ViewModels.Comments
{
    public class CommentsListingItemViewModel : ViewModelBase
    {
        public Comment Comment { get; private set; }
        private readonly Article _article;
        private readonly ModalNavigationStore _modalNavigationStore;
        private readonly CommentsStore _commentsStore;
        private readonly IApiClient _apiClient;
        private readonly ICommentService _commentService;

        public CommentsListingItemViewModel(
            Article article,
            Comment comment,
            ModalNavigationStore modalNavigationStore,
            CommentsStore commentsStore,
            ICommentService commentService,
            IApiClient apiClient)
        {
            Comment = comment;
            _article = article;
            _modalNavigationStore = modalNavigationStore;
            _commentsStore = commentsStore;
            _apiClient = apiClient;
            _commentService = commentService;

            EditCommand = new OpenEditCommentCommand(this, modalNavigationStore, commentsStore, apiClient, commentService);
            DeleteCommand = new DeleteCommentCommand(this, commentsStore, apiClient, commentService);
        }
        private bool isDeleting;
        public bool IsDeleting
        {
            get
            {
                return isDeleting;
            }
            set
            {
                isDeleting = value;
                OnPropertyChanged(nameof(IsDeleting));
            }
        }
        private string errorMessage;
        public string ErrorMessage
        {
            get
            {
                return errorMessage;
            }
            set
            {
                errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
            }
        }
        public int Id => Comment.Id;
        public string CommentText => Comment.Comment_Text;
        public string CommentDate => Comment.CommentDate.ToShortDateString();
        public string UserName => Comment?.User == null ? "" : Comment?.User.First_Name + " " +
                                                               Comment?.User.Middle_Name + " " +
                                                               Comment?.User.Last_Name;
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }

        public void Update(Comment comment)
        {
            Comment = comment;
            OnPropertyChanged(nameof(CommentText));
            OnPropertyChanged(nameof(CommentDate));
        }
    }
}
