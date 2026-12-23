using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace CurrencyConverterApp
{
    // واجهة برمجية: تحدد العمليات الأساسية لخدمة العملات
    public interface ICurrencyService
    {
        decimal Convert(decimal amount, string fromCode, string toCode, ExchangeRateDay day);
        decimal UnitRate(string fromCode, string toCode, ExchangeRateDay day);
    }

    // صنف مجرد: أساس مشترك لخدمات التحويل
    public abstract class ConverterBase
    {
        public abstract decimal Convert(decimal amount, string fromCode, string toCode, ExchangeRateDay day);

        protected void Validate(decimal amount, string fromCode, string toCode, ExchangeRateDay day)
        {
            if (day == null) throw new InvalidOperationException("لا توجد أسعار متاحة.");
            if (amount < 0) throw new ArgumentException("المبلغ لا يمكن أن يكون سالباً.");
            if (!day.Rates.ContainsKey(fromCode) || !day.Rates.ContainsKey(toCode))
                throw new ArgumentException("عملة غير موجودة في أحدث الأسعار.");
        }
    }

    // وراثة وتعدد أشكال: تنفيذ فعلي لعملية التحويل
    public class CurrencyConverterService : ConverterBase, ICurrencyService
    {
        public override decimal Convert(decimal amount, string fromCode, string toCode, ExchangeRateDay day)
        {
            Validate(amount, fromCode, toCode, day);
            return amount * (day.Rates[toCode] / day.Rates[fromCode]);
        }

        public decimal UnitRate(string fromCode, string toCode, ExchangeRateDay day)
        {
            return Convert(1m, fromCode, toCode, day);
        }
    }

    // تغليف: بيانات أسعار يوم واحد
    public class ExchangeRateDay
    {
        public DateTime Date { get; private set; }
        public string BaseCurrency { get; private set; }
        public Dictionary<string, decimal> Rates { get; private set; }

        public ExchangeRateDay(DateTime date, string baseCurrency, Dictionary<string, decimal> rates)
        {
            if (baseCurrency != "USD") throw new ArgumentException("العملة المرجعية يجب أن تكون USD.");
            if (rates == null || !rates.ContainsKey("USD") || rates["USD"] != 1m)
                throw new ArgumentException("يجب توفر الدولار بسعر 1.");
            if (rates.Values.Any(v => v <= 0)) throw new ArgumentException("جميع الأسعار يجب أن تكون موجبة.");

            Date = date.Date;
            BaseCurrency = baseCurrency;
            Rates = new Dictionary<string, decimal>(rates);
        }
    }

    public class CurrencyArchive
    {
        // SortedList: الأرشيف مرتب زمنياً دائماً
        private readonly SortedList<DateTime, ExchangeRateDay> days =
            new SortedList<DateTime, ExchangeRateDay>();

        public IList<DateTime> Dates { get { return days.Keys; } }
        public int Count { get { return days.Count; } }
        public ExchangeRateDay Latest { get { return days.Count == 0 ? null : days.Values[days.Count - 1]; } }

        public void Add(ExchangeRateDay day)
        {
            days[day.Date] = day;
        }

        public ExchangeRateDay GetByDate(DateTime date)
        {
            ExchangeRateDay day;
            return days.TryGetValue(date.Date, out day) ? day : null;
        }

        public List<KeyValuePair<DateTime, decimal>> History(string code, DateTime from, DateTime to)
        {
            return days
                .Where(p => p.Key >= from.Date && p.Key <= to.Date && p.Value.Rates.ContainsKey(code))
                .Select(p => new KeyValuePair<DateTime, decimal>(p.Key, p.Value.Rates[code]))
                .ToList();
        }

        public int ImportFiles(string[] files)
        {
            int imported = 0;
            foreach (string file in files)
            {
                Add(ParseJson(File.ReadAllText(file)));
                imported++;
            }
            return imported;
        }

        public void LoadDefault()
        {
            string[] folders =
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "JsonData"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "JsonData"),
                "JsonData"
            };

            foreach (string folder in folders)
            {
                if (!Directory.Exists(folder)) continue;
                string[] files = Directory.GetFiles(folder, "*.json");
                if (files.Length == 0) continue;
                foreach (string file in files)
                {
                    try { Add(ParseJson(File.ReadAllText(file))); } catch { }
                }
                if (Count > 0) return;
            }

            foreach (ExchangeRateDay day in SampleData()) Add(day);
        }

        public static ExchangeRateDay ParseJson(string json)
        {
            Match dateMatch = Regex.Match(json, "\"date\"\\s*:\\s*\"([^\"]+)\"");
            Match baseMatch = Regex.Match(json, "\"base\"\\s*:\\s*\"([^\"]+)\"");
            if (!dateMatch.Success || !baseMatch.Success)
                throw new FormatException("ملف JSON غير صالح: التاريخ أو العملة المرجعية مفقود.");

            DateTime date;
            if (!DateTime.TryParseExact(dateMatch.Groups[1].Value, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                throw new FormatException("صيغة التاريخ غير صحيحة.");

            Match ratesMatch = Regex.Match(json, "\"rates\"\\s*:\\s*\\{([^}]*)\\}");
            if (!ratesMatch.Success) throw new FormatException("قسم rates مفقود.");

            Dictionary<string, decimal> rates = new Dictionary<string, decimal>();
            foreach (Match m in Regex.Matches(ratesMatch.Groups[1].Value,
                "\"([A-Z]{3})\"\\s*:\\s*([0-9]+(?:\\.[0-9]+)?)"))
            {
                rates[m.Groups[1].Value] =
                    decimal.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
            }

            if (rates.Count == 0) throw new FormatException("لا توجد أسعار في الملف.");
            return new ExchangeRateDay(date, baseMatch.Groups[1].Value, rates);
        }

        private static List<ExchangeRateDay> SampleData()
        {
            Dictionary<string, decimal> day1 = new Dictionary<string, decimal>
            {
                { "USD", 1.0m }, { "ILS", 3.2482m }, { "JOD", 0.7090m },
                { "EGP", 54.3525m }, { "SAR", 3.7500m }, { "AED", 3.6725m },
                { "KWD", 0.3108m }, { "QAR", 3.6400m }, { "BHD", 0.3760m },
                { "OMR", 0.3845m }, { "TRY", 50.8373m }
            };

            decimal[] ils = { 3.2482m, 3.2610m, 3.2904m, 3.2750m, 3.2839m };
            List<ExchangeRateDay> result = new List<ExchangeRateDay>();

            for (int i = 0; i < 5; i++)
            {
                Dictionary<string, decimal> rates = new Dictionary<string, decimal>(day1);
                rates["ILS"] = ils[i];
                if (i > 0)
                {
                    rates["EGP"] = day1["EGP"] + (i * 0.1200m);
                    rates["TRY"] = day1["TRY"] + (i * 0.1500m);
                    rates["JOD"] = day1["JOD"] + (i * 0.0004m);
                }
                result.Add(new ExchangeRateDay(new DateTime(2026, 12, 1 + i), "USD", rates));
            }
            return result;
        }
    }

    public class FavoritesService
    {
        // List + Tuple: أزواج المفضلة المؤقتة داخل الذاكرة فقط
        private readonly List<Tuple<string, string>> pairs = new List<Tuple<string, string>>();
        public IReadOnlyList<Tuple<string, string>> Pairs { get { return pairs; } }

        public bool Add(string fromCode, string toCode)
        {
            if (pairs.Any(p => p.Item1 == fromCode && p.Item2 == toCode)) return false;
            pairs.Add(Tuple.Create(fromCode, toCode));
            return true;
        }

        public void RemoveAt(int index)
        {
            if (index >= 0 && index < pairs.Count) pairs.RemoveAt(index);
        }

        public void Clear() { pairs.Clear(); }
    }

    public static class AppState
    {
        public static CurrencyArchive Archive { get; private set; }
        public static FavoritesService Favorites { get; private set; }
        public static ICurrencyService Converter { get; private set; }

        static AppState()
        {
            Archive = new CurrencyArchive();
            Archive.LoadDefault();
            Favorites = new FavoritesService();
            Converter = new CurrencyConverterService();
        }

        public static string CurrencyName(string code)
        {
            Dictionary<string, string> names = new Dictionary<string, string>
            {
                { "USD", "الدولار الأمريكي" }, { "ILS", "الشيكل" },
                { "JOD", "الدينار الأردني" }, { "EGP", "الجنيه المصري" },
                { "SAR", "الريال السعودي" }, { "AED", "الدرهم الإماراتي" },
                { "KWD", "الدينار الكويتي" }, { "QAR", "الريال القطري" },
                { "BHD", "الدينار البحريني" }, { "OMR", "الريال العماني" },
                { "TRY", "الليرة التركية" }
            };
            string name;
            return names.TryGetValue(code, out name) ? name : code;
        }
    }
}