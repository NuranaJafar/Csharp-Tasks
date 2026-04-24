using System;

namespace TaskZodiac
{
    
    internal class User : Person
    {
        public string Zodiac;

        public void GetRandomFeature()
        {
            Random random = new Random();
            string[] features;

            switch (Zodiac)
            {
                case "Aries": 
                    features = new string[] { "Lider", "Cəsarətli", "Enerjili" };
                    break;
                case "Taurus": 
                    features = new string[] { "Etibarlı", "Səbirli", "Praktik" };
                    break;
                case "Gemini": 
                    features = new string[] { "Ağıllı", "Çoxyönlü", "Girişken" };
                    break;
                case "Cancer": 
                    features = new string[] { "Həssas", "Şəfqətli", "Sadiq" };
                    break;
                case "Leo": 
                    features = new string[] { "Güclü", "Yaradıcı", "Səxavətli" };
                    break;
                case "Virgo": 
                    features = new string[] { "Analitik", "Diqqətli", "Praktik" };
                    break;
                case "Libra": 
                    features = new string[] { "Ədalətli", "Sosial", "Tarazlı" };
                    break;
                case "Scorpio": 
                    features = new string[] { "Ehtiraslı", "Sirli", "Qərarlı" };
                    break;
                case "Sagittarius": 
                    features = new string[] { "Macərapərəst", "Azad ruhlu", "Nikbin" };
                    break;
                case "Capricorn": 
                    features = new string[] { "İntizamlı", "Məsuliyyətli", "Praktik" };
                    break;
                case "Aquarius": 
                    features = new string[] { "Yenilikçi", "Müstəqil", "Humanist" };
                    break;
                case "Pisces": 
                    features = new string[] { "İntuitiv", "Duyğusal", "Sənətkar" };
                    break;
                default:
                    Console.WriteLine("Keçərsiz bürc daxil edilib.");
                    return;
            }
            string randomResult = features[random.Next(features.Length)];

            Console.WriteLine($"Bürcünüz: {Zodiac}");
            Console.WriteLine($"Bürcünüzün xüsusiyyətlərindən biri: {randomResult}");
        }
    }
}