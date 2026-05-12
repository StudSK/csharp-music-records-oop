using System.Globalization;

namespace Assignment1
{
    internal class Program
    {
        static List<Recording> LoadRecordings(string path)
        {
            var recordings = new List<Recording>();
            var composersDic = new Dictionary<string, Composer>();
            var piecesDic = new Dictionary<string, Piece>();

            if (!File.Exists(path))
            {
                return recordings;
            }

            foreach (string rawLine in File.ReadLines(path))
            {
                string line = rawLine.Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                string[] parts = SplitCsvLine(line);
                if (parts.Length < 5)
                {
                    continue;
                }

                string code = parts[0].Trim();
                string lastName = parts[1].Trim();
                string firstName = parts[2].Trim();
                string title = parts[3].Trim();
                string catalogue = parts[4].Trim();

                if (string.IsNullOrWhiteSpace(code))
                {
                    continue;
                }

                string composerKey = firstName + "|" + lastName;
                if (!composersDic.TryGetValue(composerKey, out Composer? composerRes))
                {
                    composerRes = new Composer(firstName, lastName);
                    composersDic[composerKey] = composerRes;
                }

                string pieceKey = composerKey + "|" + title + "|" + catalogue;
                if (!piecesDic.TryGetValue(pieceKey, out Piece? pieceRes))
                {
                    pieceRes = new Piece(title, composerRes, catalogue);
                    piecesDic[pieceKey] = pieceRes;
                }

                recordings.Add(new Recording(pieceRes, code));
            }

            return recordings;
        }

        static List<Purchase> LoadPurchases(string path)
        {
            var purchases = new List<Purchase>();

            if (!File.Exists(path))
            {
                return purchases;
            }

            string recordingsPath = GetMatchingRecordingsPath(path);
            List<Recording> recordings = LoadRecordings(recordingsPath);
            var recordingByCode = new Dictionary<string, Recording>();

            foreach (Recording recording in recordings)
            {
                string code = recording.GetCode();
                if (!recordingByCode.ContainsKey(code))
                {
                    recordingByCode[code] = recording;
                }
            }

            foreach (string rawLine in File.ReadLines(path))
            {
                string line = rawLine.Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                string[] parts = SplitCsvLine(line);
                if (parts.Length < 4)
                {
                    continue;
                }

                string code = parts[0].Trim();
                if (!recordingByCode.TryGetValue(code, out Recording? foundRecording))
                {
                    continue;
                }

                bool priceOk = double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double price);
                bool amountOk = int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int amount);
                bool timeOk = DateTime.TryParse(parts[3], CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime time);

                if (!priceOk || !amountOk || !timeOk)
                {
                    continue;
                }

                purchases.Add(new Purchase(foundRecording, price, amount, time));
            }

            return purchases;
        }

        static List<string> GetAllTitles(string path)
        {
            var titleSet = new HashSet<string>();
            var allTitles = new List<string>();
            List<Recording> recordings = LoadRecordings(path);

            foreach (Recording recording in recordings)
            {
                string title = recording.GetTitle();
                if (titleSet.Add(title))
                {
                    allTitles.Add(title);
                }
            }

            return allTitles;
        }

        static string FindMostPopularPiece(string path)
        {
            var totals = new Dictionary<string, int>();
            var purchases = LoadPurchases(path);

            foreach (var purchase in purchases)
            {
                string title = purchase.GetTitle();
                totals[title] = totals.GetValueOrDefault(title) + purchase.GetAmount();
            }

            return GetKeyWithLargestValue(totals);
        }

        static string FindMostPopularComposer(string path)
        {
            var totals = new Dictionary<string, int>();
            var purchases = LoadPurchases(path);

            foreach (var purchase in purchases)
            {
                string composer = purchase.GetComposer();
                totals[composer] = totals.GetValueOrDefault(composer) + purchase.GetAmount();
            }

            return GetKeyWithLargestValue(totals);
        }

        static string GetBestSellDay(string path)
        {
            var totals = new Dictionary<string, int>();
            var purchases = LoadPurchases(path);

            foreach (var purchase in purchases)
            {
                string day = purchase.GetTime();
                totals[day] = totals.GetValueOrDefault(day) + purchase.GetAmount();
            }

            return GetKeyWithLargestValue(totals);
        }

        static double GetAveragePiecePrice(string path, string title)
        {
            double priceSum = 0;
            int amount = 0;
            var purchases = LoadPurchases(path);

            foreach (var purchase in purchases)
            {
                if (purchase.GetTitle() == title)
                {
                    priceSum += purchase.GetPrice() * purchase.GetAmount();
                    amount += purchase.GetAmount();
                }
            }

            if (amount == 0)
            {
                return 0.0;
            }

            return priceSum / amount;
        }

        static void Main(string[] args)
        {
            // Keep Main minimal for coursework submission.
            StructureTest.GetInstance().CheckClasses();
        }

        private static string GetMatchingRecordingsPath(string purchasesPath)
        {
            string directory = Path.GetDirectoryName(purchasesPath) ?? string.Empty;
            string fileName = Path.GetFileName(purchasesPath);
            string recordingsFileName = fileName.Replace("purchases", "recordings", StringComparison.OrdinalIgnoreCase);

            return Path.Combine(directory, recordingsFileName);
        }

        private static string[] SplitCsvLine(string line)
        {
            var values = new List<string>();
            var current = new System.Text.StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }

                    continue;
                }

                if (c == ',' && !inQuotes)
                {
                    values.Add(current.ToString());
                    current.Clear();
                    continue;
                }

                current.Append(c);
            }

            values.Add(current.ToString());
            return values.ToArray();
        }

        private static string GetKeyWithLargestValue(Dictionary<string, int> values)
        {
            string bestKey = string.Empty;
            int bestValue = int.MinValue;

            foreach (KeyValuePair<string, int> pair in values)
            {
                if (pair.Value > bestValue)
                {
                    bestKey = pair.Key;
                    bestValue = pair.Value;
                }
            }

            return bestKey;
        }
    }
}