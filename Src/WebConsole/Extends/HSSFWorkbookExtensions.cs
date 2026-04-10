namespace NPOI.HSSF.UserModel
{
    public static class HSSFWorkbookExtensions
    {
        class NpoiMemoryStream : MemoryStream
        {
            public bool AllowClose { get; set; }

            public NpoiMemoryStream()
            {
                AllowClose = true;
            }

            public override void Close()
            {
                if (AllowClose)
                {
                    base.Close();
                }
            }
        }

        public static Stream ToStream(this HSSFWorkbook workbook)
        {
            var ms = new NpoiMemoryStream();
            ms.AllowClose = false;
            workbook.Write(ms);
            ms.Flush();
            ms.Seek(0, SeekOrigin.Begin);
            ms.AllowClose = true;

            return ms;
        }
    }
}
