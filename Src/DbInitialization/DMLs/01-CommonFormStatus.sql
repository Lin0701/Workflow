INSERT [dbo].[OriginalReviewStatus] ([Id], [ReviewType], [Name], [IsReview], [TeamPlus], [Email]) 
VALUES 
(1, 2, N'表單建立', 1, 0, 1),
(2, 2, N'表單待送審', 1, 0, 1),
(999, 2, N'表單取消', 0, 0, 1),
(1000, 2, N'表單結案', 1, 0, 1),
(1100, 2, N'表單退回', 0, 0, 1),
(1200, 2, N'表單撤銷', 0, 0, 1)