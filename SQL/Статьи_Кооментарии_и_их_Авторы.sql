SELECT TOP (1000) 
	a.Title
	,a.Content
	, ua.Last_Name + ' ' + ua.First_Name Author
		,c.Id
      ,[CommentDate]
      ,[Comment_Text]
      ,[ArticleId]	 
	  , uc.Last_Name + ' ' + uc.First_Name CommentAuthor
  FROM [MyBlog].[dbo].[Comments] c
  inner join dbo.Articles a
  on a.Id = c.Id
  inner join dbo.AspNetUsers ua
  on a.UserId = ua.Id
  inner join dbo.AspNetUsers uc
  on c.UserId = uc.Id
