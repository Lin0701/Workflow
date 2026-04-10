using System.Drawing.Imaging;
using System.Drawing;

// 測試資料
string unit = "地勤服務處";
string title = "資深專員";
string name = "曾柏釗";
var signTime = DateTime.Now;

// 輸出簽名圖片
string base64Image = GenerateSignature(unit, title, name, signTime);

string GenerateSignature(string unit, string title, string name, DateTime signTime)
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
    var unitFont = new Font("Arial", 12, FontStyle.Bold);
    var titleFont = new Font("Arial", 12, FontStyle.Bold);
    var nameFont = new Font("Arial", 16, FontStyle.Bold);

    using Brush redBrush = new SolidBrush(Color.Red);
    using Font timeFont = new Font("Arial", 12, FontStyle.Regular);
    using Brush blackBrush = new SolidBrush(Color.Black);

    // 繪製紅框
    Rectangle redRectangle = new Rectangle(10, 10, width - 20, height - 50); // 留空間給時間
    graphics.DrawRectangle(redPen, redRectangle);

    // 繪製左上角（單位）
    graphics.DrawString(unit, unitFont, redBrush, 15, 15);

    // 繪製左下角（職稱）
    graphics.DrawString(title, titleFont, redBrush, 15, redRectangle.Bottom - 23);

    // 繪製右側（名字）
    SizeF nameSize = graphics.MeasureString(name, nameFont);
    graphics.DrawString(name, nameFont, redBrush, redRectangle.Right - nameSize.Width, redRectangle.Top + (redRectangle.Height - nameSize.Height) / 2);

    // 繪製底部時間（簽核時間）
    string timeText = signTime.ToString("yyyy/MM/dd HH:mm:ss");
    SizeF timeSize = graphics.MeasureString(timeText, timeFont);
    graphics.DrawString(timeText, timeFont, blackBrush, (width - timeSize.Width) / 2, height - timeSize.Height - 10);

    using var memoryStream = new MemoryStream();
    bitmap.Save(memoryStream, ImageFormat.Png);
    byte[] imageBytes = memoryStream.ToArray();
    return Convert.ToBase64String(imageBytes);
}