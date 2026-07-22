using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;


public class AesCryptoService
{
    //private static readonly byte[] Key = Encoding.ASCII.GetBytes("MAKV2SPBNI99212".PadRight(32, '0')); // Ensure 32 bytes for 256-bit key
    //private static readonly byte[] IV = Encoding.ASCII.GetBytes("9/\\~V).A,lY&=t2b"); // Ensure 16 bytes for 128-bit IV


    public static string EncryptStringToBytes_Aes(string clearText)
    {
        string key = "MAKV2SPBNI99212";
        try
        {
            byte[] clearBytes = Encoding.UTF8.GetBytes(clearText);

            // Ensure the key is valid size by hashing (example using SHA256)
            byte[] keyBytes = new byte[32]; // AES 256-bit key size
            using (SHA256 sha256 = SHA256.Create())
            {
                keyBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(key));
            }

            using (AesCryptoServiceProvider aesAlg = new AesCryptoServiceProvider())
            {
                aesAlg.Key = keyBytes;
                aesAlg.Mode = CipherMode.CBC; // Use CBC mode for more security
                aesAlg.Padding = PaddingMode.PKCS7;

                // Generate IV (Initialization Vector)
                aesAlg.GenerateIV();
                byte[] ivBytes = aesAlg.IV;

                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, aesAlg.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        // Write IV to the beginning of the output stream
                        msEncrypt.Write(ivBytes, 0, ivBytes.Length);
                        csEncrypt.Write(clearBytes, 0, clearBytes.Length);
                        csEncrypt.FlushFinalBlock();

                        byte[] encryptedBytes = msEncrypt.ToArray();
                        return Convert.ToBase64String(encryptedBytes);
                    }
                }
            }
        }
        catch (CryptographicException ex)
        {
            Console.WriteLine("Encryption failed: " + ex.Message);
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine("An unexpected error occurred: " + ex.Message);
            return null;
        }
    }
    public static string DecryptStringFromBytes_Aes(string encryptedText)
    {
        string key = "MAKV2SPBNI99212";
        encryptedText = encryptedText.Replace(" ", "+");
        try
        {
            byte[] encryptedBytes = Convert.FromBase64String(encryptedText);

            // Ensure the key is valid size by hashing (example using SHA256)
            byte[] keyBytes = new byte[32]; // AES 256-bit key size
            using (SHA256 sha256 = SHA256.Create())
            {
                keyBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(key));
            }

            using (AesCryptoServiceProvider aesAlg = new AesCryptoServiceProvider())
            {
                aesAlg.Key = keyBytes;
                aesAlg.Mode = CipherMode.CBC; // Ensure the same mode as used during encryption
                aesAlg.Padding = PaddingMode.PKCS7;

                // Extract IV from the beginning of the encrypted data
                byte[] ivBytes = new byte[aesAlg.BlockSize / 8];
                Array.Copy(encryptedBytes, 0, ivBytes, 0, ivBytes.Length);
                aesAlg.IV = ivBytes;

                using (MemoryStream msDecrypt = new MemoryStream())
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, aesAlg.CreateDecryptor(), CryptoStreamMode.Write))
                    {
                        csDecrypt.Write(encryptedBytes, ivBytes.Length, encryptedBytes.Length - ivBytes.Length);
                        csDecrypt.FlushFinalBlock();

                        byte[] decryptedBytes = msDecrypt.ToArray();
                        return Encoding.UTF8.GetString(decryptedBytes);
                    }
                }
            }
        }
        catch (CryptographicException ex)
        {
            Console.WriteLine("Decryption failed: " + ex.Message);
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine("An unexpected error occurred: " + ex.Message);
            return null;
        }
    }

}