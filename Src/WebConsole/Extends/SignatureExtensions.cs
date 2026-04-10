using System.Drawing;
using System.Drawing.Imaging;

namespace WebConsole.Extends
{
    public static class SignatureExtensions
    {
        public static byte[] GenerateSignature(string? position, string? department, string? name, string? signDate)
        {
            // 設定圖片大小
            int width = 200;
            int height = 100;

            // 建立 Bitmap 和 Graphics 物件
            using Bitmap bitmap = new Bitmap(width, height);
            using Graphics graphics = Graphics.FromImage(bitmap);

            // 清空背景為白色
            graphics.Clear(Color.White);

            // 設定紅色畫筆和字體
            using Pen redPen = new Pen(Color.Red, 2);

            var departmentFont = new Font("Arial", 12, FontStyle.Bold);
            var positionFont = new Font("Arial", 12, FontStyle.Bold);
            var managerFont = new Font("Arial", 14, FontStyle.Bold);
            var nameFont = new Font("Arial", 16, FontStyle.Bold);

            using Brush redBrush = new SolidBrush(Color.Red);
            using Font timeFont = new Font("Arial", 12, FontStyle.Regular);
            using Brush blackBrush = new SolidBrush(Color.Black);

            // 繪製紅框
            Rectangle redRectangle = new Rectangle(10, 10, width - 20, height - 50); // 留空間給時間
            graphics.DrawRectangle(redPen, redRectangle);

            if (department == "總辦公室")
            {
                SizeF positionSize = graphics.MeasureString(position, managerFont);
                graphics.DrawString(position, managerFont, redBrush, 15, redRectangle.Top + (redRectangle.Height - positionSize.Height) / 2);
            }
            else
            {
                // 繪製左上角（單位）
                graphics.DrawString(department, departmentFont, redBrush, 15, 15);

                // 繪製左下角（職稱）
                graphics.DrawString(position, positionFont, redBrush, 15, redRectangle.Bottom - 23);
            }

            // 繪製右側（名字）
            SizeF nameSize = graphics.MeasureString(name, nameFont);
            graphics.DrawString(name, nameFont, redBrush, redRectangle.Right - nameSize.Width, redRectangle.Top + (redRectangle.Height - nameSize.Height) / 2);

            // 繪製底部時間（簽核時間）
            SizeF timeSize = graphics.MeasureString(signDate, timeFont);
            graphics.DrawString(signDate, timeFont, blackBrush, (width - timeSize.Width) / 2, height - timeSize.Height - 10);

            using var memoryStream = new MemoryStream();
            bitmap.Save(memoryStream, ImageFormat.Png);

            return memoryStream.ToArray();
        }
    }
}
