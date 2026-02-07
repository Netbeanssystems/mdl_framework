<%@ WebHandler Language="C#" Class="image_generater" %>

using System;
using System.Web;
using System.Web.SessionState;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

public class image_generater : IHttpHandler, IReadOnlySessionState // Read Only Session for faster rendering
{
    public bool IsReusable { get { return false; } }

    private void CreateImage(string checkCode, HttpContext context)
    {
        Bitmap image = new Bitmap(Convert.ToInt32(Math.Ceiling((decimal)(checkCode.Length * 14))) + 25, 34);
        Graphics g = Graphics.FromImage(image);

        try
        {
            Random random = new Random();
            g.Clear(Color.White);

            Font font = new Font("Comic Sans MS", 17, FontStyle.Bold);
            LinearGradientBrush brush = new LinearGradientBrush(new Rectangle(0, 0, image.Width, image.Height), Color.Green, Color.Red, 90.0f, true);

            g.DrawString(checkCode, font, brush, 2, 2);

            MemoryStream ms = new MemoryStream();
            image.Save(ms, ImageFormat.Gif);
            context.Response.ClearContent();
            context.Response.ContentType = "image/Gif";
            context.Response.BinaryWrite(ms.ToArray());
        }
        finally
        {
            g.Dispose();
            image.Dispose();
        }
    }

    public static string CreateRandomCapta()
    {
        string allowedChars = "abcdefghijkmnopstuvwxyz!@#$%&*[]ABCDLMNPQRSYZ0123456789";
        char[] chars = new char[6];
        Random rd = new Random();

        for (int i = 0; i < 6; i++)
        {
            chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
        }

        return new string(chars);
    }

    // Modified By Ankit For Arithmatic captcha on image src
    public void ProcessRequest(HttpContext context)
    {
        var random = new Random();
        var list = new System.Collections.Generic.List<string> { "+", "-", "*" };
        int index = random.Next(list.Count);
        var character = list[index];

        Random ran = new Random();

        int first = ran.Next(11, 99);
        int second = ran.Next(11, 99);

        if (index == 0)
        {
            context.Session["CheckCode"] = first + second;
        }
        if (index == 1)
        {
            if (first < second)
            {
                first = second + 5;
                context.Session["CheckCode"] = first - second;
            }
            else
            {
                context.Session["CheckCode"] = first - second;
            }
        }
        if (index == 2)
        {
            context.Session["CheckCode"] = first * second;
        }

        string checkCode = first + " " + character + " " + second;
        CreateImage(checkCode, context);
    }
}