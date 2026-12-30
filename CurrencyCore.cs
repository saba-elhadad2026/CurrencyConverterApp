using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

namespace CurrencyConverterApp
{
    // 1. Interface (تطبيق مبدأ الواجهات كما هو مطلوب في بند 12)
    public interface ICurrencyConverter
    {
        decimal Convert(decimal amount, string fromCurrency, string toCurrency, string date);
    }

    // 2. Abstract Base Class (تطبيق مبدأ التجريد والوراثة)
    public abstract class FinancialRecord
    {
        private string _date; // Encapsulation
        public string Date
        {
            get { return _date; }
            set { _date = value; }
        }

        public abstract string GetSummary();
    }

    // 3. Derived Class (الوراثة وتعدد الأشكال Polymorphism)
    public class DailyExchangeRates : FinancialRecord
    {
        public string BaseCurrency { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }

        public DailyExchangeRates()
        {
            Rates = new Dictionary<string, decimal>();
        }

        public override string GetSummary()
        {
            return $"Date: {Date} | Base: {BaseCurrency} | Currencies: {Rates.Count}";
        }
    }

    // كلاس مساعد لقراءة هيكل ملف JSON
    public class JsonRateFileModel
    {
        public string date { get; set; }
        public string base_currency { get; set; }
        public Dictionary<string, decimal> rates { get; set; }
    }

    // كلاس لتمثيل الأزواج المفضلة
    public class FavoritePair
    {
        public string FromCurrency { get; set; }
        public string ToCurrency { get; set; }
    }

    // 4. Service Class لإدارة البيانات والتحويل والإحصائيات
    public class CurrencyService : ICurrencyConverter
    {
        // قائمة في الذاكرة لتخزين بيانات الأيام المستوردة
        public static List<DailyExchangeRates> AllDailyRates = new List<DailyExchangeRates>();

        // قائمة في الذاكرة لتخزين الأزواج المفضلة
        public static List<FavoritePair> Favorites = new List<FavoritePair>();

        // أسماء العملات بالعربية والإنجليزية للعرض في الجداول والقوائم
        public static Dictionary<string, string> CurrencyNames = new Dictionary<string, string>
        {
            { "USD", "الدولار الأمريكي (USD)" },
            { "ILS", "الشيكل (ILS)" },
            { "JOD", "الدينار الأردني (JOD)" },
            { "EGP", "الجنيه المصري (EGP)" },
            { "SAR", "الريال السعودي (SAR)" },
            { "AED", "الدرهم الإماراتي (AED)" },
            { "KWD", "الدينار الكويتي (KWD)" },
            { "QAR", "الريال القطري (QAR)" },
            { "BHD", "الدينار البحريني (BHD)" },
            { "OMR", "الريال العماني (OMR)" },
            { "TRY", "الليرة التركية (TRY)" }
        };

        // استيراد ملفات JSON من مجلد Data أو أي مسار يختاره المستخدم
        public void LoadJsonFiles(string[] filePaths)
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();

            foreach (string path in filePaths)
            {
                if (!File.Exists(path)) continue;

                string jsonText = File.ReadAllText(path);
                // استبدال كلمة "base" لأنها كلمة محجوزة في C#
                jsonText = jsonText.Replace("\"base\"", "\"base_currency\"");

                var rawData = serializer.Deserialize<JsonRateFileModel>(jsonText);
                if (rawData != null && rawData.rates != null)
                {
                    // منع تكرار نفس التاريخ
                    AllDailyRates.RemoveAll(r => r.Date == rawData.date);

                    DailyExchangeRates record = new DailyExchangeRates
                    {
                        Date = rawData.date,
                        BaseCurrency = rawData.base_currency ?? "USD",
                        Rates = rawData.rates
                    };

                    AllDailyRates.Add(record);
                }
            }

            // ترتيب البيانات تصاعدياً حسب التاريخ
            AllDailyRates = AllDailyRates.OrderBy(r => r.Date).ToList();
        }

        // تحميل البيانات الافتراضية من مجلد Data تلقائياً
        public void LoadDefaultDataFolder()
        {
            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (Directory.Exists(dataFolder))
            {
                string[] files = Directory.GetFiles(dataFolder, "*.json");
                LoadJsonFiles(files);
            }
        }

        // معادلة التحويل الدقيقة باستخدام decimal
        public decimal Convert(decimal amount, string fromCurrency, string toCurrency, string date)
        {
            var dayRecord = AllDailyRates.FirstOrDefault(r => r.Date == date);
            if (dayRecord == null && AllDailyRates.Count > 0)
                dayRecord = AllDailyRates.Last();

            if (dayRecord == null) return 0m;

            if (!dayRecord.Rates.ContainsKey(fromCurrency) || !dayRecord.Rates.ContainsKey(toCurrency))
                return 0m;

            decimal fromRate = dayRecord.Rates[fromCurrency];
            decimal toRate = dayRecord.Rates[toCurrency];

            if (fromRate == 0m) return 0m;

            // التحويل عبر الدولار كعملة أساس
            decimal amountInUsd = amount / fromRate;
            decimal result = amountInUsd * toRate;

            return Math.Round(result, 4);
        }

        // التحقق من وجود الزوج في المفضلة وإضافته
        public bool AddFavorite(string from, string to)
        {
            if (from == to) return false;
            bool exists = Favorites.Any(f => f.FromCurrency == from && f.ToCurrency == to);
            if (exists) return false;

            Favorites.Add(new FavoritePair { FromCurrency = from, ToCurrency = to });
            return true;
        }
    }
}