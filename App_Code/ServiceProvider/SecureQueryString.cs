using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for SecureQueryString
/// </summary>
public static class SecureQueryString
{
    private static int encodeMax = 10;
    public const string _PrimaryId = "pkid";

    public static string PrimaryId
    {
        get
        {
            string Temp = "";
            if (HttpContext.Current.Request.QueryString[_PrimaryId] != null)
            {
                Temp = HttpContext.Current.Request.QueryString[_PrimaryId].ToString().Trim();
                if (IsQueryStringSecure(Temp))
                    return Decode(Temp).Replace("'", "''");
                else
                {
                    HttpContext.Current.Response.Redirect("../Error.aspx", false);
                }
            }
            return "";
        }
    }

    #region Check Query String Sql Attack
    public static bool IsQueryStringSecure(string querystring)
    {
        string TextVal;
        TextVal = querystring;
        bool IsSecure = true;
        string[] strDirtyQueryString = { "xp_", ";","'","alert", "--", "<", ">", "<>", "script", "iframe", "/*", "*/", "@@", "@", "<script>", "char", "nchar", "varchar", "nvarchar", "alter", "begin", "cast", "create", "cursor", "edit", "declare", "delete", "drop", "exec", "execute", "fetch", "insert", "kill", "open", "select", "sys", "sysobjects", "syscolumns", "table", "update" };

        foreach (string item in strDirtyQueryString)
        {
            if (TextVal.IndexOf(item) != -1)
            {
                IsSecure = false;
            }
        }
        return IsSecure;
    }


    public static bool IsQueryStringSecure2(string querystring)
    {
        string TextVal;
        TextVal = querystring;
        bool IsSecure = true;
        string[] strDirtyQueryString = { "xp_", ";", "'", "alert", "--", "<", ">", "<>", "script", "iframe", "/*", "*/", "<script>", "char", "nchar", "varchar", "nvarchar", "alter", "begin", "cast", "create", "cursor", "edit", "declare", "delete", "drop", "exec", "execute", "fetch", "insert", "kill", "open", "select", "sys", "sysobjects", "syscolumns", "table", "update" };

        foreach (string item in strDirtyQueryString)
        {
            if (TextVal.IndexOf(item) != -1)
            {
                IsSecure = false;
            }
        }
        return IsSecure;
    }

    public static bool IsStringSecure3(string querystring)
    {
        string TextVal;
        TextVal = querystring;
        bool IsSecure = true;
        string[] strDirtyQueryString = { "table", "xp_", "src", "prompt", "alert", "script", "/*", "*/", "<script>", "char", "nchar", "varchar", "nvarchar", "alter", "begin", "cast", "create", "cursor", "declare", "delete", "drop", "exec", "execute", "fetch", "insert", "kill", "open", "select", "sys", "sysobjects", "syscolumns", "update" };

        foreach (string item in strDirtyQueryString)
        {
            if (TextVal.IndexOf(item) != -1)
            {
                IsSecure = false;
            }
        }
        return IsSecure;
    }

    public static bool IsQueryStringSecure4_Template(string querystring)
    {
        string TextVal;
        TextVal = querystring;
        bool IsSecure = true;
        string[] strDirtyQueryString = { "img", "image", "xp_", "src", "prompt", "alert", "script", "iframe", "/*", "*/", "<script>", "char", "nchar", "varchar", "nvarchar", "alter", "begin", "cast", "create", "cursor", "edit", "declare", "delete", "drop", "exec", "execute", "fetch", "insert", "kill", "open", "sys", "sysobjects", "syscolumns" };
        foreach (string item in strDirtyQueryString)
        {
            if (TextVal.IndexOf(item) != -1)
            {
                IsSecure = false;
            }
        }
        return IsSecure;
    }
    #endregion

    #region encode decode funcation for query string
    public static string Encode(string text)
    {
        string SifreEncoded = "";
        string strchar;
        int charvalue1;
        text = text.Trim();
        text = Microsoft.VisualBasic.Strings.StrReverse(text);
        text = text + Microsoft.VisualBasic.Strings.Space(encodeMax - text.Length);
        for (int i = 0; i < encodeMax; i++)
        {
            charvalue1 = Microsoft.VisualBasic.Strings.Asc(text.Substring(i, 1));
            charvalue1 = charvalue1 * (i + 1) + (i + 1) % 2;
            strchar = Microsoft.VisualBasic.Strings.Space(4 - charvalue1.ToString().Length) + charvalue1.ToString();
            strchar = strchar.Replace(" ", "0");
            SifreEncoded = SifreEncoded + strchar;
            System.Diagnostics.Debug.WriteLine(strchar);
            if ((i + 1) != encodeMax)
            {
                SifreEncoded = SifreEncoded + "-";
            }
        }
        SifreEncoded = "{" + SifreEncoded + "}";
        return SifreEncoded;
    }

    public static string Decode(string TextEncoded)
    {
        string SifreDecoded = "";
        string strchar;
        string charvalue;
        int charvalue1;
        TextEncoded = TextEncoded.Replace("{", " ");
        TextEncoded = TextEncoded.Replace("}", " ");
        TextEncoded = TextEncoded.Trim();

        //string[] arr = Attack();

        //for (int j = 0; j < arr.Length; j++)
        //{
        //    TextEncoded = TextEncoded.Replace(arr[j], "");
        //}

        for (int i = 0; i < encodeMax; i++)
        {
            charvalue = TextEncoded.Substring(((i + 1) - 1) * 5, 4);
            charvalue1 = Convert.ToInt32(charvalue) - (i + 1) % 2;
            charvalue1 = charvalue1 / (i + 1);
            strchar = new string(Microsoft.VisualBasic.Strings.Chr(charvalue1), 1);
            SifreDecoded = SifreDecoded + strchar;
        }
        SifreDecoded = Microsoft.VisualBasic.Strings.StrReverse(SifreDecoded);
        SifreDecoded = SifreDecoded.Trim();
        return SifreDecoded;
    }

    public static string[] Attack()
    {
        string[] strDirtyQueryString = { "xp_", ";", "--", "<", ">", "<>", "script", "iframe", "/*", "*/", "@@", "@", "<script>", "char", "nchar", "varchar", "nvarchar", "alter", "begin", "cast", "create", "cursor", "edit", "declare", "delete", "drop", "exec", "execute", "fetch", "insert", "kill", "open", "select", "sys", "sysobjects", "syscolumns", "table", "update" };
        return strDirtyQueryString;
    }
    #endregion
}