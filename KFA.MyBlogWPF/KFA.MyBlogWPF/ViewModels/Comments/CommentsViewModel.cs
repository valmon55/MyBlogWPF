using KFA.MyBlogWPF.Configuration;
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
    public class CommentsViewModel : ViewModelBase
    {
        public CommentsListingViewModel CommentsListingViewModel { get; }
        public ICommand AddComment { get; }
        public CommentsViewModel(IApiClient apiClient,
                                ApiSettings apiSettings,
                                AppSettings appSettings, 
                                SelectedArticleStore selectedArticleStore,
                                ModalNavigationStore modalNavigationStore,
                                CommentsStore commentsStore,
                                ICommentService commentService,
                                IUserService userService)
        {
            CommentsListingViewModel = 
                new CommentsListingViewModel(
                    selectedArticleStore.SelectedArticle, 
                    modalNavigationStore, 
                    commentsStore,
                    commentService,
                    apiClient,
                    apiSettings, 
                    appSettings,
                    userService);
            //AddComment = new OpenAddCommentCommand(articleId, modalNavigationStore, commentsStore);
        }


    }
}
