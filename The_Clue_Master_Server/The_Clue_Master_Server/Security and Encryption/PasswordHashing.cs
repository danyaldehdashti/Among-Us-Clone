using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace The_Clue_Master_Server
{
    class PasswordHashing
    {
        public static string HashSaltPassword(string rawPassword)
        {
            byte[] salt;
            new RNGCryptoServiceProvider().GetBytes(salt = new byte[16]);

            var pkdf2 = new Rfc2898DeriveBytes(rawPassword, salt, 10000);

            byte[] hash = pkdf2.GetBytes(20);

            byte[] hashBytes = new byte[36];

            Array.Copy(salt, 0, hashBytes, 0, 16);
            Array.Copy(hash, 0, hashBytes, 16, 20);

            string savedPasswordHash = Convert.ToBase64String(hashBytes);


            return savedPasswordHash;
        }

        public static bool CheckPassword(string storedPassword, string enteredPassword)
        {
            //Grab The Salt from the storedPassword
            byte[] hashBytes = Convert.FromBase64String(storedPassword);

            //Get The salt from the stored password
            byte[] salt = new byte[16];
            Array.Copy(hashBytes, 0, salt, 0, 16);


            var pkdf2 = new Rfc2898DeriveBytes(enteredPassword, salt, 10000);

            byte[] hash = pkdf2.GetBytes(20);

            //Comparing the two passwords
            bool flag = true;
            for (int i = 0; i < 20; i++)
            {
                if (hashBytes[i + 16] != hash[i])
                {
                    flag = false;
                }
            }
            if (flag)
            {
                return true;
            }

            return false;
        }
    }
}
