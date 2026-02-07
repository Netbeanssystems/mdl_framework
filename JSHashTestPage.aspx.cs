using Org.BouncyCastle.Asn1.Pkcs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class JSHashTestPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        txtuser.Text= ComputeSha256Hash("Admin#123");
    }

    static string ComputeSha256Hash(string rawData)
    {
        //// Create a SHA256   
        //using (SHA256 sha256Hash = SHA256.Create())
        //{
        //    // ComputeHash - returns byte array  
        //    byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

        //    // Convert byte array to a string   
        //    StringBuilder builder = new StringBuilder();
        //    for (int i = 0; i < bytes.Length; i++)
        //    {
        //        builder.Append(bytes[i].ToString("x2"));
        //    }
        //    return builder.ToString();
        //}

        var bytes = System.Text.Encoding.UTF8.GetBytes(rawData);
        using (var hash = System.Security.Cryptography.SHA512.Create())
        {
            var hashedInputBytes = hash.ComputeHash(bytes);

            // Convert to text
            // StringBuilder Capacity is 128, because 512 bits / 8 bits in byte * 2 symbols for byte 
            var hashedInputStringBuilder = new System.Text.StringBuilder(128);
            foreach (var b in hashedInputBytes)
                hashedInputStringBuilder.Append(b.ToString("X2"));
            return hashedInputStringBuilder.ToString().ToLower();
        }
    }
}