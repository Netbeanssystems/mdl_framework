using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

public static class SecureUploadHelper
{
    public static string SaveFile(
        HttpPostedFile file,
        string savePath,
        string[] allowedExtensions,
        int maxSizeKB
    )
    {
        if (file == null || file.ContentLength == 0)
            throw new Exception("No file uploaded");

        string ext = Path.GetExtension(file.FileName).ToLower();

        // 1️⃣ Extension allow-list
        if (!allowedExtensions.Contains(ext))
            throw new Exception("Invalid file type");

        // ❌ Block double extensions and special chars
        string originalName = file.FileName;

        if (originalName.Count(c => c == '.') > 1)
        {
            throw new Exception("Invalid file name.");
        }

        if (originalName.Contains(";") || originalName.Contains("%"))
        {
            throw new Exception("Invalid file name.");
        }


        // 2️⃣ Size check
        if (file.ContentLength > maxSizeKB * 1024)
            throw new Exception("File size exceeded");

        // 3️⃣ Magic-byte validation
        if (!IsValidFile(file.InputStream, ext))
            throw new Exception("Invalid or corrupted file");

        // 4️⃣ SAFE filename (KEY XSS FIX)
        string safeFileName = Guid.NewGuid().ToString("N") + ext;

        // 5️⃣ Save
        string fullPath = Path.Combine(savePath, safeFileName);

        file.SaveAs(fullPath);

        // 🔥 PDF script validation (AFTER saving)
        if (ext == ".pdf")
        {
            if (ContainsPdfJavaScript(fullPath))
            {
                File.Delete(fullPath);
                throw new Exception("Malicious PDF detected (JavaScript not allowed)");
            }
        }

        return safeFileName;
    }

    // 🔒 File signature validation
    private static bool IsValidFile(Stream stream, string extension)
    {
        byte[] header = new byte[8];
        stream.Read(header, 0, header.Length);
        stream.Position = 0;

        // PDF
        if (extension == ".pdf")
            return Encoding.ASCII.GetString(header.Take(5).ToArray()) == "%PDF-";

        // JPG
        if (extension == ".jpg" || extension == ".jpeg")
            return header[0] == 0xFF && header[1] == 0xD8;

        // PNG
        if (extension == ".png")
            return header[0] == 0x89 && header[1] == 0x50;

        // XLS / XLSX (basic check)
        if (extension == ".xls" || extension == ".xlsx")
            return true;

        return false;
    }

    private static bool ContainsPdfJavaScript(string filePath)
    {
        string content = File.ReadAllText(filePath);

        // common malicious PDF keywords
        string[] dangerousKeywords =
        {
        "/JavaScript",
        "/JS",
        "/OpenAction",
        "/AA",
        "/Launch",
        "/SubmitForm",
        "/GoToR"
    };

        return dangerousKeywords.Any(k =>
            content.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0
        );
    }

    public static string SaveImage(
    HttpPostedFile file,
    string savePath,
    int maxSizeKB
)
    {
        if (file == null || file.ContentLength == 0)
            throw new Exception("No file uploaded");

        string ext = Path.GetExtension(file.FileName).ToLower();

        string[] allowed =
        {
        ".jpg", ".jpeg", ".png", ".bmp"
    };

        if (!allowed.Contains(ext))
            throw new Exception("Only JPG, JPEG, PNG, BMP files are allowed");

        // Size check
        if (file.ContentLength > maxSizeKB * 1024)
            throw new Exception("File size exceeds limit");

        // Magic byte validation
        if (!IsValidFile(file.InputStream, ext))
            throw new Exception("Invalid or corrupted image file");

        // Safe filename
        string safeName = Guid.NewGuid().ToString("N") + ext;
        string fullPath = Path.Combine(savePath, safeName);

        file.SaveAs(fullPath);

        return safeName;
    }

}