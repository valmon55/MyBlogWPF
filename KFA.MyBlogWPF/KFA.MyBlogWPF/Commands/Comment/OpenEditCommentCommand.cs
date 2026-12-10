using Model = KFA.MyBlogWPF.Models;
using KFA.MyBlogWPF.Stores;
using KFA.MyBlogWPF.ViewModels.Comments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using KFA.MyBlogWPF.Services;

namespace KFA.MyBlogWPF.Commands.Comment
{
    public class OpenEditCommentCommand : AsyncCommandBase
    {
        private readonly CommentsListingItemViewModel _commentsListingItemViewModel;
        private readonly ModalNavigationStore _modalNavigationStore;
        private readonly CommentsStore _commentsStore;
        private readonly IApiClient _apiClient;
        private readonly ICommentService _commentService;

        public OpenEditCommentCommand(
                CommentsListingItemViewModel commentsListingItemViewModel,
                ModalNavigationStore modalNavigationStore,
                CommentsStore commentsStore,
                IApiClient apiClient,
                ICommentService commentService)
        {
            _commentsListingItemViewModel = commentsListingItemViewModel;
            _modalNavigationStore = modalNavigationStore;
            _commentsStore = commentsStore;
            _apiClient = apiClient;
            _commentService = commentService;
        }

        public override async Task ExecuteAsync(object parameter)
        {
            Model.Comment comment = _commentsListingItemViewModel.Comment;

            EditCommentViewModel editCommentViewModel = 
                new EditCommentViewModel(comment, _modalNavigationStore, _commentsStore, _apiClient, _commentService);
            _modalNavigationStore.CurrentViewModel = editCommentViewModel;
        }
    }
}
