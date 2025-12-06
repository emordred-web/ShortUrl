using System;
using System.Text;

namespace UrlShortener.Services
{
    public interface IUrlShorteningService
    {
        string GenerateShortCode();
    }

    public class UrlShorteningService : IUrlShorteningService
    {
        private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        private readonly Random _random = new Random();

        public string GenerateShortCode()
        {
            var code = new StringBuilder(6);
            for (int i = 0; i < 6; i++)
            {
                code.Append(Alphabet[_random.Next(Alphabet.Length)]);
            }
            return code.ToString();
        }
    }
}
