using KFA.MyBlogWPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KFA.MyBlogWPF.Services.DTOs
{
    public class CommentResponce
    {
        public int Id { get; set; }
        public string Comment { get; set; }
        public string CommentDate { get; set; }
        public string UserId { get; set; }
    }
}
