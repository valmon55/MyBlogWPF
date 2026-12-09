using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace KFA.MyBlogWPF.Services.DTOs
{
    public class AddCommentRequest
    {
        [JsonPropertyName("comment")]
        public string Comment { get; set; }
        [JsonPropertyName("articleId")]
        public int ArticleId { get; set; }

    }
}
