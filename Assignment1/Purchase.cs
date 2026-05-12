using System.Globalization;

namespace Assignment1
{
    public class Purchase
    {
        private Recording recording;
        private DateTime time;
        private int amount;
        private double price;

        public Purchase(Recording recording, double price, int amount, DateTime time)
        {
            this.recording = recording;
            this.price = price;
            this.amount = amount;
            this.time = time;
        }

        public DateTime GetPurchaseDay()
        {
            return new DateTime(time.Year, time.Month, time.Day, 0, 0, 0);
        }

        public Recording GetRecording()
        {
            return recording;
        }

        public string GetTime()
        {
            return time.ToString("dddd", CultureInfo.InvariantCulture);
        }

        public int GetAmount()
        {
            return amount;
        }

        public double GetPrice()
        {
            return price;
        }

        public double GetTotal()
        {
            return amount * price;
        }

        public string GetTitle()
        {
            return recording.GetTitle();
        }

        public string GetComposer()
        {
            return recording.GetComposer();
        }
    }
}
