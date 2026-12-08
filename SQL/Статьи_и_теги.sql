SELECT TOP (1000) a.Id
      ,[Title]
      ,[ArticleDate]
      ,[Content]
      ,[UserId]
	  ,t.Tag_Name
  FROM [MyBlog].[dbo].[Articles] a
	inner join 	dbo.ArticleTag at
	on a.Id = at.ArticlesId
  inner join dbo.Tags t
  on at.TagsId = t.Id