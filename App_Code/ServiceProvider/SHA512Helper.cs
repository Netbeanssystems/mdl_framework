using AjaxControlToolkit.HTMLEditor.ToolbarButton;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

/// <summary>
/// Summary description for SHA512Helper
/// </summary>
public class SHA512Helper: ISHA512Helper
{
    public string GethashString(string str, byte[] salt)
    {
        // Generate a random salt
        //byte[] salt = GenerateSalt();

        // Combine the password and salt
        byte[] passwordAndSaltBytes = Encoding.UTF8.GetBytes(str).Concat(salt).ToArray();

        // Compute the SHA512 hash of the password and salt
        byte[] hashBytes = ComputeSha512Hash(passwordAndSaltBytes);

        return Convert.ToBase64String(hashBytes);
    }


    public byte[] GenerateSalt()
    {
        // Generate a random salt
        byte[] salt = new byte[32];
        using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
        {
            rng.GetBytes(salt);
        }
        return salt;
    }

    public byte[] ComputeSha512Hash(byte[] inputBytes)
    {
        using (SHA512 sha512 = SHA512.Create())
        {
            return sha512.ComputeHash(inputBytes);
        }
    }
    public string sha512hash(string inputs)
    {
        string newimput = inputs;
        // Create a new instance of the MD5CryptoServiceProvider object.
        SHA512CryptoServiceProvider sh512Hasher = new SHA512CryptoServiceProvider();

        // Convert the input string to a byte array and compute the hash.
        byte[] data = sh512Hasher.ComputeHash(Encoding.Default.GetBytes(newimput));

        // Create a new Stringbuilder to collect the bytes
        // and create a string.
        StringBuilder sBuilder = new StringBuilder();

        // Loop through each byte of the hashed data 
        // and format each one as a hexadecimal string.
        int i;
        for (i = 0; i <= data.Length - 1; i++)
            sBuilder.Append(data[i].ToString("x2"));

        // Return the hexadecimal string.
        return sBuilder.ToString();



    }
    public int RandomNumber(int MaxNumber, int MinNumber = 0)
    {

        // initialize random number generator
        Random r = new Random(System.DateTime.Now.Millisecond);

        // if passed incorrect arguments, swap them
        // can also throw exception or return 0

        if (MinNumber > MaxNumber)
        {
            int t = MinNumber;
            MinNumber = MaxNumber;
            MaxNumber = t;
        }
        return r.Next(MinNumber, MaxNumber);
    }

}