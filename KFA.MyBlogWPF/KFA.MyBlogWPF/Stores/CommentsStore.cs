using KFA.MyBlogWPF.Commands.Comment;
using KFA.MyBlogWPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace KFA.MyBlogWPF.Stores
{
    public class CommentsStore
    {
        public event Func<Comment, Task> CommentAdded;
        public event Func<Comment, Task> CommentUpdated;
        public event Func<int, Task> CommentDeleted;
        public async Task Add(Comment comment)
        {
            CommentAdded?.Invoke(comment);
        }
        public async Task Update(Comment comment)
        {
            CommentUpdated?.Invoke(comment);
        }

        public async Task Delete(int id)
        {
            CommentDeleted?.Invoke(id);
        }
    }
}
