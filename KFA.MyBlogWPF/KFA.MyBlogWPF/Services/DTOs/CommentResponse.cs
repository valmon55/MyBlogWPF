using KFA.MyBlogWPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KFA.MyBlogWPF.Services.DTOs
{
    public class CommentResponse
    {
        public int Id { get; set; }
        public string CommentText { get; set; }
        public string CommentDate { get; set; }
        public int ArticleId { get; set; }
        public string UserId { get; set; }
        public User User { get; set; }
    }
}
