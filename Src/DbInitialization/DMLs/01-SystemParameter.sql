INSERT INTO [dbo].[SystemParameter] (
      [Type]
      ,[Value]
      ,[ParentType]
      ,[Description]
      ,[CRDate]
      ,[CRUserId]
      ,[MDDate]
      ,[MDUserId]
      ,[Status])
VALUES
('AndOr', null, null, N'且/或', '2024-01-01', '1', '2024-01-01', '1', '1'),
('AndOr1', '1', 'AndOr', N'且', '2024-01-01', '1', '2024-01-01', '1', '1'),
('AndOr2', '2', 'AndOr', N'或', '2024-01-01', '1', '2024-01-01', '1', '1'),
('ReviewFilter', null, null, N'簽核流程判斷', '2024-01-01', '1', '2024-01-01', '1', '1'),
('ReviewFilter1', '1', 'ReviewFilter', N'大於', '2024-01-01', '1', '2024-01-01', '1', '1'),
('ReviewFilter2', '2', 'ReviewFilter', N'等於', '2024-01-01', '1', '2024-01-01', '1', '1'),
('ReviewFilter3', '3', 'ReviewFilter', N'小於', '2024-01-01', '1', '2024-01-01', '1', '1'),
('ReviewFilter4', '4', 'ReviewFilter', N'大於等於', '2024-01-01', '1', '2024-01-01', '1', '1'),
('ReviewFilter5', '5', 'ReviewFilter', N'小於等於', '2024-01-01', '1', '2024-01-01', '1', '1'),
('ReviewFilter6', '6', 'ReviewFilter', N'不等於', '2024-01-01', '1', '2024-01-01', '1', '1'),
('ReviewType', null, null, N'簽核對象', '2024-01-01', '1', '2024-01-01', '1', '1'),
('ReviewType1', '1', 'ReviewType', N'單位', '2024-01-01', '1', '2024-01-01', '1', '1'),
('ReviewType2', '2', 'ReviewType', N'單位承辦', '2024-01-01', '1', '2024-01-01', '1', '1'),
('ReviewType3', '3', 'ReviewType', N'單位主管', '2024-01-01', '1', '2024-01-01', '1', '1'),
('UploadType', null, null, N'上傳類型', '2024-01-01', '1', '2024-01-01', '1', '1'),
('UploadType1', 'pdf', 'UploadType', N'Pdf', '2024-01-01', '1', '2024-01-01', '1', '1'),
('UploadType2', 'docx', 'UploadType', N'Word', '2024-01-01', '1', '2024-01-01', '1', '1'),
('UploadType3', 'jpg', 'UploadType', N'Jpg', '2024-01-01', '1', '2024-01-01', '1', '1'),
('UploadType4', 'png', 'UploadType', N'Png', '2024-01-01', '1', '2024-01-01', '1', '1'),
('UploadType5', 'xlsx', 'UploadType', N'Excel', '2024-01-01', '1', '2024-01-01', '1', '1')