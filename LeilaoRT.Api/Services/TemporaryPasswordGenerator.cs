using LeilaoRT.Api.Services.Interfaces;
using System.Security.Cryptography;

namespace LeilaoRT.Api.Services
{
    public class TemporaryPasswordGenerator : ITemporaryPasswordGenerator
    {
        private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
        private const string Numbers = "0123456789";
        private const string Special = "!@#$%&*";
        
        public string Generate()
        {
            List<char> password = new List<char>();
            int index = RandomNumberGenerator.GetInt32(Uppercase.Length);
            password.Add(Uppercase[index]);
            index = RandomNumberGenerator.GetInt32(Lowercase.Length);
            password.Add(Lowercase[index]);
            index = RandomNumberGenerator.GetInt32(Numbers.Length);
            password.Add(Numbers[index]);
            index = RandomNumberGenerator.GetInt32(Special.Length);
            password.Add(Special[index]);

            string allCharacters = Uppercase + Lowercase + Numbers + Special;

            while (password.Count < 12)
            {
                index = RandomNumberGenerator.GetInt32(allCharacters.Length);
                password.Add(allCharacters[index]);
            }

            for (int i = password.Count - 1; i > 0; i--)
            {
                int randomIndex = RandomNumberGenerator.GetInt32(i + 1);

                char temp = password[i];
                password[i] = password[randomIndex];
                password[randomIndex] = temp;
            }

            return new string(password.ToArray());
        }
    }    
    
}
