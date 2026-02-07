using ServiceProvider;
using System.Linq;
using System.Text;

public class Validate : IValidate
{
    public string OnlyValid(string str)
    {
        //string[] schar = { ">", "<", "=", "$", ";", "%", "^", ":", "&", "*", ".", ",", "[", "]", "{", "}", "+", "-", "_" };
        string[] schar = { ">", "<", "=", "$", ";", "%", "^", ":", "&", "*", ",", "[", "]", "{", "}", "+", "-", "_" };
        int i;
        if (str != "")
        {
            for (i = 0; i <= schar.Length - 1; i++)
            {
                str = str.Replace(schar[i], "");
            }
        }
        return str;

    }

    public string ValidNumber(string str)
    {

        string[] schar = { ">", "<", "=", "$", ";", "%", "^", ":", "&", "*", ",", "[", "]", "{", "}", "+", "-", "_", ".", "/", " ", "(", ")", "!" };

        int i;
        if (!string.IsNullOrEmpty(str))
        {

            for (i = 0; i <= schar.Length - 1; i++)
            {
                str = str.Replace(schar[i], "");
            }


            for (i = 0; i < str.Length; i++)
            {
                if (!char.IsDigit(str[i]))
                {
                    str = str.Replace(str[i].ToString(), "");
                    i--;
                }
            }
        }
        return str;
    }

    public string ValidString(string str)
    {
        string[] schar = { "$", "^", "*", "[", "]", "{", "}", "+", "_" };
        //string[] schar = {  "=", ";", "%", ":",  ",", "+",  "_" };
        int i;
        if (str != "")
        {
            for (i = 0; i <= schar.Length - 1; i++)
            {
                str = str.Replace(schar[i], "");
            }
        }
        return str;
    }

    public string GetFileExtType(byte[] bytes)
    {
        var jpeg = new byte[] { 255, 216, 255, 224 }; // jpeg or jpg
        var xlsx = new byte[] { 80, 75, 3, 4 }; // jpeg or jpg
        var xls = new byte[] { 80, 75, 7, 8, 0, 0, 0, 0 }; // jpeg or jpg
        var jpeg2 = new byte[] { 255, 216, 255, 225 }; // jpeg canon
        var png = new byte[] { 137, 80, 78, 71 }; // png
        var tiff = new byte[] { 73, 73, 42 }; // TIFF
        var tiff2 = new byte[] { 77, 77, 42 }; // TIFF
        var officenew = new byte[] { 80, 75, 3, 4, 20 }; // OfficeNew
        var officeold = new byte[] { 208, 207, 17, 224, 161 }; // OfficeOld
        var corrupt = new byte[] { 77, 90, 144 };
        var bmp = Encoding.ASCII.GetBytes("BM"); // BMP
        var gif = Encoding.ASCII.GetBytes("GIF"); // GIF
        var pdf = Encoding.ASCII.GetBytes("%PDF-"); // pdf
        if (jpeg.SequenceEqual(bytes.Take(jpeg.Length)))
            return "jpeg";
        if (xlsx.SequenceEqual(bytes.Take(xlsx.Length)))
            return "xlsx";
        if (xls.SequenceEqual(bytes.Take(xls.Length)))
            return "xls";
        if (jpeg2.SequenceEqual(bytes.Take(jpeg2.Length)))
            return "jpeg2";
        if (png.SequenceEqual(bytes.Take(png.Length)))
            return "png";
        if (bmp.SequenceEqual(bytes.Take(bmp.Length)))
            return "bmp";
        if (gif.SequenceEqual(bytes.Take(gif.Length)))
            return "gif";
        if (tiff.SequenceEqual(bytes.Take(tiff.Length)))
            return "tiff";
        if (tiff2.SequenceEqual(bytes.Take(tiff2.Length)))
            return "tiff2";
        if (pdf.SequenceEqual(bytes.Take(pdf.Length)))
            return "pdf";
        if (corrupt.SequenceEqual(bytes.Take(corrupt.Length)))
            return "corrupt";
        if (officenew.SequenceEqual(bytes.Take(officenew.Length)))
            return "officenew";
        if (officeold.SequenceEqual(bytes.Take(officeold.Length)))
            return "officeold";
        return "unknown";
    }
}
