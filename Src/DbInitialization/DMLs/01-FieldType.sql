INSERT [dbo].[FieldType] ([Id], [ParentId], [Sort], [Type], [Name], [HasChildren], [HasOption], [ComponentName], [CRDate], [CRUserId], [MDDate], [MDUserId], [Status]) 
VALUES
(1, null, 0, null,N'一般欄位', 1, 0, null, '2024/01/01', 1, '2024/01/01', 1, 1),
(2, 1, 1, N'String', N'輸入框(String)', 0, 0, N'TIAS_Input_String', '2024/01/01', 1, '2024/01/01', 1, 1),
(3, 1, 2, N'Int', N'輸入框(Int)', 0, 0, N'TIAS_Input_Int', '2024/01/01', 1, '2024/01/01', 1, 1),
(4, 1, 3, N'Decimal', N'輸入框(Decimal)', 0, 0, N'TIAS_Input_Decimal', '2024/01/01', 1, '2024/01/01', 1, 1),
(5, 1, 4, N'DateTime', N'輸入框(Date)', 0, 0, N'TIAS_Input_Date', '2024/01/01', 1, '2024/01/01', 1, 1),
(6, 1, 5, N'String', N'輸入框(文字區域)', 0, 0, N'TIAS_Input_Textarea', '2024/01/01', 1, '2024/01/01', 1, 1),
(7, 1, 6, N'DateTime', N'選擇器(DateTime)', 0, 0, N'TIAS_Picker_DateTi8me', '2024/01/01', 1, '2024/01/01', 1, 1),
(8, 1, 7, N'DateTime', N'選擇器(Date)', 0, 0, N'TIAS_Picker_Date', '2024/01/01', 1, '2024/01/01', 1, 1),
(9, 1, 8, N'DateTime', N'選擇器(Time)', 0, 1, N'TIAS_Picker_Time', '2024/01/01', 1, '2024/01/01', 1, 1),
(10, 1, 9, N'String', N'單選框', 0, 1, N'TIAS_Box_Single', '2024/01/01', 1, '2024/01/01', 1, 1),
(11, 1, 10, N'String', N'多選框', 0, 1, N'TIAS_Box_Muti', '2024/01/01', 1, '2024/01/01', 1, 1),
(12, 1, 11, N'String', N'下拉式選單(單選)', 0, 1, N'TIAS_Selector_Single', '2024/01/01', 1, '2024/01/01', 1, 1),
(13, 1, 12, N'String', N'下拉式選單(多選)', 0, 1, N'TIAS_Selector_Muti', '2024/01/01', 1, '2024/01/01', 1, 1)
