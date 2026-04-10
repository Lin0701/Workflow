namespace WebConsole.Extends
{
    public static class DateTimeToDay
    {
        public static String ToDay(int minutes)
        {
            int day = Convert.ToInt32(minutes) / 60 / 8;
            int hour = (Convert.ToInt32(minutes) - (Convert.ToInt32(day) * 60 * 8)) / 60;
            int min = Convert.ToInt32(minutes) - (Convert.ToInt32(day) * 60 * 8) - (Convert.ToInt32(hour) * 60);

            string returnText = "";
            returnText += $"{day}天";
            if (hour > 0) returnText += $"{hour}小時";
            if (min > 0) returnText += $"{min}分鐘";


            return returnText;
        }

        public static int GetDay(int minutes)
        {
            int day = Convert.ToInt32(minutes) / 60 / 8;
            return day;
        }
        public static int GetHour(int minutes)
        {
            int day = Convert.ToInt32(minutes) / 60 / 8;
            int hour = (Convert.ToInt32(minutes) - (Convert.ToInt32(day) * 60 * 8)) / 60;
            return hour;
        }
        public static int GetMin(int minutes)
        {
            int day = Convert.ToInt32(minutes) / 60 / 8;
            int hour = (Convert.ToInt32(minutes) - (Convert.ToInt32(day) * 60 * 8)) / 60;
            int min = Convert.ToInt32(minutes) - (Convert.ToInt32(day) * 60 * 8) - (Convert.ToInt32(hour) * 60);
            return min;
        }

        public static int GetTotleMin(int day, int hour, int min)
        {
            return (Convert.ToInt32(day) * 8 * 60) + (Convert.ToInt32(hour) * 60) + Convert.ToInt32(min);
        }

        public static string GetShortDateTime(this DateTime datetime)
        {
            return datetime.ToString("yyyy/MM/dd HH:mm");
        }
    }
}
