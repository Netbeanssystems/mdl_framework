using System;
using System.Data;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;
using System.Text;
using System.IO;
using System.Net.Mail;
using System.Collections;
using System.Web;
using System.Globalization;
using System.Threading;
using MdlVendor;
/// <summary>
/// Summary description for CommonModel
/// </summary>
public static class CommonModel
{

    public static string IPAddress
    {
        get
        {
            return HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"].ToString();
        }
    }


    public static void SessionLive()
    {
        //if (HttpContext.Current.Session[""] != null)
        //{
        //    Response.Redirect("Login.aspx", false);
        //}
    }

    public struct Numbers
    {
        public static Int16 GetInt16(string val)
        {
            if (string.IsNullOrEmpty(val) || CommonModel.Validate.IsNumber(val) == false)
            {
                val = "0";
            }
            return Convert.ToInt16(val);
        }

        public static Int32 GetInt32(string val)
        {
            if (string.IsNullOrEmpty(val) || CommonModel.Validate.IsNumber(val) == false)
            {
                val = "0";
            }

            if (val == "admin") val = "-111";

            return Convert.ToInt32(val);
        }

        public static Decimal GetDecimal(string val)
        {
            if (string.IsNullOrEmpty(val) || CommonModel.Validate.IsNumber(val) == false)
            {
                val = "0";
            }


            return Convert.ToDecimal(val);

        }

        public static Double GetDouble(string val)
        {
            if (string.IsNullOrEmpty(val) || CommonModel.Validate.IsNumber(val) == false)
            {
                val = "0";
            }
            return Convert.ToDouble(val);

        }
    }


    public struct Times
    {
        public struct TimeFormats
        {
            public const string hh_mm_ss_AM_PM = "hh:mm:ss tt";
            public const string hh_mm_AM_PM = "hh:mm tt";
        }

        public static DateTime GetCurrentTime(string strTimeFormat)
        {
            return Convert.ToDateTime(DateTime.Now.ToString("" + strTimeFormat + "", System.Globalization.DateTimeFormatInfo.InvariantInfo));
        }

        public static DateTime GetCurrentTime()
        {
            return GetCurrentTime(TimeFormats.hh_mm_ss_AM_PM);
        }
    }

    public struct Dates
    {

        public static string _dateFormat = "dd-Mon-yyyy";

        public static string _dateFormatAjax = "dd-MMM-yyyy";

        public static string _dateFormatAjaxMMddyyyy = "MM/dd/yyyy";

        public static DateTime GetDate(string val)
        {

            if (string.IsNullOrEmpty(val))
            {
                val = "1-JAN-1900";
            }


            return Convert.ToDateTime(val.ToString());
        }

        public static string GetDateString(string val)
        {

            if (string.IsNullOrEmpty(val))
            {
                return "";
            }

            DateTime temp = Convert.ToDateTime(val);

            if (temp.Year <= 1910)
            {
                return "";
            }

            return Convert.ToDateTime(val.ToString()).ToString(_dateFormat);

        }

        public static string GetDateWithFormat(string val)
        {

            if (string.IsNullOrEmpty(val))
            {
                return "";
            }

            DateTime temp = Convert.ToDateTime(val);

            if (temp.Year <= 1910)
            {
                return "";
            }

            return Convert.ToDateTime(val.ToString()).ToString(_dateFormat);

        }

        public static DateTime LastDayOfMonth(DateTime dt)
        {
            //Select the first day of the month by using the DateTime class
            dt = new DateTime(dt.Year, dt.Month, 1);
            //Add one month to our adjusted DateTime
            dt = dt.AddMonths(1);
            //Subtract one day from our adjusted DateTime
            dt = dt.AddDays(-1);
            //Return the DateTime, now set to the last day of the month
            return dt;

        }

        public static DateTime LastDayOfMonth()
        {
            DateTime dt = DateTime.Now;
            //Select the first day of the month by using the DateTime class
            dt = new DateTime(dt.Year, dt.Month, 1);
            //Add one month to our adjusted DateTime
            dt = dt.AddMonths(1);
            //Subtract one day from our adjusted DateTime
            dt = dt.AddDays(-1);
            //Return the DateTime, now set to the last day of the month
            return dt;

        }

        public static DateTime FirstDayOfMonth()
        {
            DateTime firstDayOfCurrentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            return firstDayOfCurrentMonth;
        }

        public static DateTime FirstDayOfMonth(DateTime dt)
        {
            DateTime firstDayOfCurrentMonth = new DateTime(dt.Year, dt.Month, 1);

            return firstDayOfCurrentMonth;
        }

        public static DateTime FirstDayWeek()
        {
            CultureInfo info = Thread.CurrentThread.CurrentCulture;
            DayOfWeek firstday = info.DateTimeFormat.FirstDayOfWeek;
            DayOfWeek today = info.Calendar.GetDayOfWeek(DateTime.Now);

            int diff = today - firstday;
            DateTime firstDate = DateTime.Now.AddDays(-diff);

            DateTime LastweekDate = firstDate.AddDays(6);

            return firstDate;
        }

        public static DateTime LastDayWeek()
        {
            CultureInfo info = Thread.CurrentThread.CurrentCulture;
            DayOfWeek firstday = info.DateTimeFormat.FirstDayOfWeek;
            DayOfWeek today = info.Calendar.GetDayOfWeek(DateTime.Now);

            int diff = today - firstday;
            DateTime firstDate = DateTime.Now.AddDays(-diff);

            DateTime LastweekDate = firstDate.AddDays(6);

            return LastweekDate;
        }

        public static string DateConvert(string date)
        {
            string[] tempdate = date.Split('/');
            if (tempdate.Length == 3)
            {
                // string dd="";
                /////if ( tempdate[0] < "10")
                //{
                //    dd ="0";
                //}
                string dd = tempdate[0];
                string mm = tempdate[1];
                string yy = tempdate[2];
                yy = yy.Substring(0, 4);
                if (mm + "/" + dd + "/" + yy == "1/1/1900")
                {
                    return string.Empty;
                }
                else
                {
                    return mm + "/" + dd + "/" + yy;
                }
            }
            else
            {
                return date;
            }
        }

        public static string DateConvert_to_ddmmyyyy(string date)
        {
            string[] tempdate = date.Split('/');
            if (tempdate.Length == 3)
            {
                string dd = tempdate[0];
                string mm = tempdate[1];
                string yy = tempdate[2];
                yy = yy.Substring(0, 4);
                return dd + "/" + mm + "/" + yy;
            }
            else
            {
                return date;
            }
        }
    }
    /// <summary>
    /// gett paging info
    /// </summary>
    /// <author>
    ///
    /// </author>
    public static string GetPagerInfo(Int32 intTotalCount, Int32 intCurrentPage, Int32 intPageCount, Int32 intPageSize)
    {

        string strPagerInfo = string.Empty;
        string strPagerFrom = string.Empty;
        string strPagerTo = string.Empty;

        if (intPageCount - 1 == intCurrentPage && intPageSize < intTotalCount)
        {
            strPagerFrom = Convert.ToString((intPageSize * intCurrentPage) + 1);
            strPagerTo = Convert.ToString(intTotalCount);
        }

        else
        {
            if (intPageCount - 1 == intCurrentPage)
            {
                strPagerFrom = Convert.ToString((intPageSize * intCurrentPage) + 1);
                strPagerTo = Convert.ToString(intTotalCount);
            }
            else
            {
                strPagerFrom = Convert.ToString((intPageSize * intCurrentPage) + 1);
                strPagerTo = Convert.ToString(((intCurrentPage + 1) * intPageSize));
            }
        }

        return strPagerFrom + " - " + strPagerTo + " of " + intTotalCount.ToString();

    }
    public struct Strings
    {
        public static string GetSqlFormattedString(string strIds)
        {
            return "'" + strIds.Replace(",", "','") + "'";
        }

        public static string RemoveSqlInjection(string strString)
        {
            return strString.Replace("'", "^").Trim();   //Commented by Parag - generate error .Replace("'", "").Replace(";", "").Replace(":", "").Replace("\\", "").Replace("*", "").Replace("#", "").Replace(",", "").Replace("\"", "").Trim().Replace("/", "")
        }

        public static string RemoveFirstChar(string strIds)
        {
            if (strIds.Trim() != "")
            {


                strIds = strIds.Substring(1, strIds.Length - 1);
            }

            return strIds;
        }

        //add by chetan ghodke
        //21 Feb 2012
        public static string RemoveLastChar(string strIds)
        {
            if (strIds.Trim() != "")
            {
                strIds = strIds.Remove(strIds.Length - 1, 1);
            }

            return strIds;
        }

        public static string RemoveFirstChar(string strIds, string separator)
        {
            if (strIds.Trim() != "")
            {

                if (strIds.Substring(0, 1) == separator)
                {
                    strIds = strIds.Substring(1, strIds.Length - 1);
                }
            }

            return strIds;
        }

        public static string Left(string param, int length)
        {
            //we start at 0 since we want to get the characters starting from the
            //left and with the specified lenght and assign it to a variable
            string result = param.Substring(0, length);
            //return the result of the operation
            return result;
        }

        public static string Right(string param, int length)
        {
            //start at the index based on the lenght of the sting minus
            //the specified lenght and assign it a variable
            string result = param.Substring(param.Length - length, length);
            //return the result of the operation
            return result;
        }

        public static string Mid(string param, int startIndex)
        {
            //start at the specified index and return all characters after it
            //and assign it to a variable
            string result = param.Substring(startIndex);
            //return the result of the operation
            return result;
        }

        public static string Mid(string param, int startIndex, int length)
        {
            //start at the specified index in the string ang get N number of
            //characters depending on the lenght and assign it to a variable
            string result = param.Substring(startIndex, length);
            //return the result of the operation
            return result;
        }

        public static int Asc(string String)
        {
            if (String.IsNullOrEmpty(String))
            {
                // TODO: Localization
                throw new ArgumentException("String cannot be null or empty");
            }
            char character = String[0];
            return CommonModel.Strings.Asc(character);
        }

        public static int Asc(char String)
        {
            int asciiValue;
            int num2 = Convert.ToInt32(String);
            if (num2 < 0x80)
            {
                return num2;
            }
            try
            {
                byte[] buffer;
                int num3;
                Encoding encoding = System.Text.Encoding.Default;
                char[] chArray2 = new char[] { String };
                char[] chArray1 = chArray2;
                if (encoding.IsSingleByte)
                {
                    buffer = new byte[1];
                    num3 = encoding.GetBytes(chArray1, 0, 1, buffer, 0);
                    return buffer[0];
                }
                buffer = new byte[2];
                num3 = encoding.GetBytes(chArray1, 0, 1, buffer, 0);
                if (num3 == 1)
                {
                    return buffer[0];
                }
                if (BitConverter.IsLittleEndian)
                {
                    byte num4 = buffer[0];
                    buffer[0] = buffer[1];
                    buffer[1] = num4;
                }
                asciiValue = BitConverter.ToInt16(buffer, 0);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return asciiValue;
        }

        /// <summary>
        /// Receives string and returns the string with its letters reversed.
        /// </summary>
        public static string ReverseString(string s)
        {
            char[] arr = s.ToCharArray();
            Array.Reverse(arr);
            return new string(arr);
        }

        public static bool FindString(string strSource, string findString, char deleminator)
        {
            if (strSource.Trim() == "") return false;
            if (findString.Trim() == "") return false;

            string[] arr = strSource.Split(deleminator);

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr.GetValue(i).ToString().Trim().ToLower() == findString.Trim().ToLower())
                {
                    return true;
                }

            }

            return false;
        }

        public static string StringUnion(string strSource, string findString, char deleminator)
        {

            string strfindStringTemp = string.Empty;
            string strSourceTemp = string.Empty;
            bool flag = false;

            if (strSource.Trim() == "" && findString.Trim() == "") return "";
            else if (strSource.Trim() == "" && findString.Trim() != "") return findString;
            else if (strSource.Trim() != "" && findString.Trim() == "") return strSource;
            else if (strSource.Trim() == findString.Trim()) return strSource;

            if (findString.Trim() == "") return "";

            string[] arr = strSource.Split(deleminator);
            string[] arrFind = findString.Split(deleminator);

            for (int j = 0; j < arrFind.Length; j++)
            {
                strfindStringTemp = arrFind.GetValue(j).ToString().Trim().ToLower();

                for (int i = 0; i < arr.Length; i++)
                {
                    strSourceTemp = arr.GetValue(i).ToString().Trim().ToLower();
                    if (strSourceTemp == strfindStringTemp)
                    {
                        flag = true;
                        break;
                    }
                }

                if (!flag)
                {
                    strSource = strSource + deleminator + strfindStringTemp;
                    flag = false;
                }

            }

            return strSource;
        }

        public static string HtmlEncode(string txtval)
        {
            return System.Web.HttpUtility.HtmlEncode(txtval.ToString());
            //return System.Web.HttpUtility.HtmlEncode(txtval.ToString().Replace("'", "''"));
        }

        public static string HtmlDecode(string txtval)
        {
            return System.Web.HttpUtility.HtmlDecode(txtval.ToString());
            //return System.Web.HttpUtility.HtmlDecode(txtval.ToString().Replace("'", "''"));
        }
    }

    public struct Validate
    {

        public static bool IsNumeric(object value)
        {
            try
            {
                double d = System.Double.Parse(value.ToString(), System.Globalization.NumberStyles.Any);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        // Function to test for Positive Integers. 
        public static bool IsNaturalNumber(String strNumber)
        {
            Regex objNotNaturalPattern = new Regex("[^0-9]");
            Regex objNaturalPattern = new Regex("0*[1-9][0-9]*");
            return !objNotNaturalPattern.IsMatch(strNumber) &&
                objNaturalPattern.IsMatch(strNumber);
        }

        // Function to test for Positive Integers with zero inclusive 
        public static bool IsWholeNumber(String strNumber)
        {
            Regex objNotWholePattern = new Regex("[^0-9]");
            return !objNotWholePattern.IsMatch(strNumber);
        }

        // Function to Test for Integers both Positive & Negative 
        public static bool IsInteger(String strNumber)
        {
            Regex objNotIntPattern = new Regex("[^0-9-]");
            Regex objIntPattern = new Regex("^-[0-9]+$|^[0-9]+$");
            return !objNotIntPattern.IsMatch(strNumber) && objIntPattern.IsMatch(strNumber);
        }

        // Function to Test for Positive Number both Integer & Real 
        public static bool IsPositiveNumber(String strNumber)
        {
            Regex objNotPositivePattern = new Regex("[^0-9.]");
            Regex objPositivePattern = new Regex("^[.][0-9]+$|[0-9]*[.]*[0-9]+$");
            Regex objTwoDotPattern = new Regex("[0-9]*[.][0-9]*[.][0-9]*");
            return !objNotPositivePattern.IsMatch(strNumber) &&
                objPositivePattern.IsMatch(strNumber) &&
                !objTwoDotPattern.IsMatch(strNumber);
        }

        // Function to test whether the string is valid number or not
        public static bool IsNumber(String strNumber)
        {
            Regex objNotNumberPattern = new Regex("[^0-9.-]");
            Regex objTwoDotPattern = new Regex("[0-9]*[.][0-9]*[.][0-9]*");
            Regex objTwoMinusPattern = new Regex("[0-9]*[-][0-9]*[-][0-9]*");
            String strValidRealPattern = "^([-]|[.]|[-.]|[0-9])[0-9]*[.]*[0-9]+$";
            String strValidIntegerPattern = "^([-]|[0-9])[0-9]*$";
            Regex objNumberPattern = new Regex("(" + strValidRealPattern + ")|(" + strValidIntegerPattern + ")");
            return !objNotNumberPattern.IsMatch(strNumber) &&
                !objTwoDotPattern.IsMatch(strNumber) &&
                !objTwoMinusPattern.IsMatch(strNumber) &&
                objNumberPattern.IsMatch(strNumber);
        }

        // Function To test for Alphabets. 
        public static bool IsAlpha(String strToCheck)
        {
            Regex objAlphaPattern = new Regex("[^a-zA-Z]");
            return !objAlphaPattern.IsMatch(strToCheck);
        }

        // Function to Check for AlphaNumeric.
        public static bool IsAlphaNumeric(String strToCheck)
        {
            Regex objAlphaNumericPattern = new Regex("[^a-zA-Z0-9]");
            return !objAlphaNumericPattern.IsMatch(strToCheck);
        }

    }

    public struct Methods
    {

        public static decimal GetColumnTotal(DataTable table, string strColumnName)
        {
            return CommonModel.Numbers.GetDecimal(table.Compute("SUM(" + strColumnName + ")", string.Empty).ToString());
        }

        public static string GetInsertUpdateXML(DataTable table)
        {
            string strInsert = string.Empty;
            DataSet ds = new DataSet();
            if (table.Rows.Count != 0)
            {
                ds.Tables.Add(table);
                foreach (DataColumn coiumn in ds.Tables[0].Columns)
                {
                    coiumn.ColumnMapping = MappingType.Attribute;
                }
                strInsert = ds.GetXml();
            }
            return strInsert;
        }

        public static string GetFCKEditorText(string strEditorText)
        {
            return strEditorText.Replace("<p>&nbsp;</p>", "").Replace("<p>", "").Replace("<P>", "").Replace("</p>", "").Replace("</P>", "");
        }

        public static string GetControlValueAsyn(string strControlId)
        {
            try
            {

                string returnValue = "";

                strControlId = strControlId.Replace("_", "$");

                if (HttpContext.Current.Request.Form[strControlId] != null)
                {
                    string temp = HttpContext.Current.Request.Form[strControlId].ToString().Trim();

                    if (temp.ToLower() != "--select--" && temp != "" && temp.ToLower() != "--all--")
                        returnValue = HttpContext.Current.Request.Form[strControlId].ToString();
                }

                return returnValue;
            }
            finally { }
        }

        public static ArrayList GetArrayListFromTable(DataTable table, string strColumnName)
        {
            ArrayList arrList = new ArrayList();

            if (table != null && table.Rows.Count > 0)
            {
                foreach (DataRow row in table.Rows)
                {
                    if (Convert.ToString(row[strColumnName]).Trim() != "" && Convert.ToString(row[strColumnName]).Trim() != "0")
                    {
                        if (!arrList.Contains(Convert.ToString(row[strColumnName]).Trim()))
                        {
                            arrList.Add(Convert.ToString(row[strColumnName]));
                        }
                    }
                }
            }



            return arrList;
        }

        public static string GetStringFromTable(DataTable table, string strColumnName)
        {
            string strCategoryString = string.Empty;

            if (table != null && table.Rows.Count > 0)
            {
                foreach (DataRow row in table.Rows)
                {
                    if (Convert.ToString(row[strColumnName]).Trim() != "" && Convert.ToString(row[strColumnName]).Trim() != "0")

                        if (!CommonModel.Strings.FindString(strCategoryString, Convert.ToString(row[strColumnName]), ','))
                            strCategoryString += "," + Convert.ToString(row[strColumnName]);
                }
            }

            strCategoryString = CommonModel.Strings.RemoveFirstChar(strCategoryString);

            return strCategoryString;
        }

        public static string GetStringFromTable(DataTable table, string strColumnName, string deliminator)
        {
            string strCategoryString = string.Empty;

            if (table != null && table.Rows.Count > 0)
            {
                foreach (DataRow row in table.Rows)
                {
                    if (Convert.ToString(row[strColumnName]).Trim() != "" && Convert.ToString(row[strColumnName]).Trim() != "0")

                        if (!CommonModel.Strings.FindString(strCategoryString, Convert.ToString(row[strColumnName]), Convert.ToChar(deliminator)))
                            strCategoryString += deliminator + Convert.ToString(row[strColumnName]);
                }
            }

            strCategoryString = CommonModel.Strings.RemoveFirstChar(strCategoryString);

            return strCategoryString;
        }

        public static void SaveImage(string strPath, FileUpload ctl)
        {
            if (ctl.HasFile == false) return;
            string serverPath = HttpContext.Current.Server.MapPath("~/");
            string strFullPath = serverPath + strPath;

            if (strPath.Trim() != "")
            {
                if (System.IO.File.Exists(strFullPath))
                {
                    DeleteImage(strPath);// delete file if exitst already
                }


                ctl.SaveAs(strFullPath);//save file
            }
        }

        public static string SaveFile(FileUpload Filecontrol, string strPath, string FileSize)
        {
            string file = "";
            string fpath = "";
            try
            {

                file = Filecontrol.PostedFile.FileName;
                file = Path.GetFileName(file);
                if (!file.Equals(""))
                {
                    if (Filecontrol.PostedFile.ContentLength < Convert.ToInt32(FileSize))
                    {
                        string FileExtensionAllow = ConfigurationManager.AppSettings["FileExtensionAllow"].ToString();
                        string filename = Path.GetFileNameWithoutExtension(file);
                        string extenssion = Path.GetExtension(file);
                        extenssion = extenssion.Trim('.');
                        if (FileExtensionAllow.Contains(extenssion))
                        {
                            DateTime dt = DateTime.Now;
                            string fname = dt.ToString().Replace("/", "");
                            fname = fname.ToString().Replace(":", "");
                            fname = fname.ToString().Replace(" ", "");
                            file = fname + filename + "." + extenssion;
                            //Storing the uploaded file in tour folder in the project on the server
                            string s_path = HttpContext.Current.Server.MapPath("~/");
                            string strFullPath = s_path + strPath;
                            fpath = strFullPath + file;
                            //Save file with new file name
                            Filecontrol.PostedFile.SaveAs(fpath);
                        }
                        //to prefix the file name with the current date and time...                       
                    }
                    else
                    {
                        return "2";
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return file;
        }

        public static string CustomeUploadFile(FileUpload Filecontrol, string strPath, string FileSize, string strFileExtensionAllow)
        {
            string file = "";
            string fpath = "";
            try
            {

                file = Filecontrol.PostedFile.FileName;
                file = Path.GetFileName(file);
                if (!file.Equals(""))
                {
                    if (Filecontrol.PostedFile.ContentLength < Convert.ToInt32(FileSize))
                    {
                        string FileExtensionAllow = strFileExtensionAllow;
                        string filename = Path.GetFileNameWithoutExtension(file);
                        string extenssion = Path.GetExtension(file);
                        extenssion = extenssion.Trim('.');
                        if (strFileExtensionAllow.Contains(extenssion))
                        {
                            DateTime dt = DateTime.Now;
                            string fname = dt.ToString().Replace("/", "");
                            fname = fname.ToString().Replace(":", "");
                            fname = fname.ToString().Replace(" ", "");
                            //to prefix the file name with the current date and time...                       
                            file = fname + filename + "." + extenssion;
                            //Storing the uploaded file in tour folder in the project on the server
                            string s_path = HttpContext.Current.Server.MapPath("~/");
                            string strFullPath = s_path + strPath;
                            fpath = strFullPath + file;
                            //Save file with new file name
                            Filecontrol.PostedFile.SaveAs(fpath);
                        }
                        else
                        {
                            return "InvalidFile";
                        }
                    }
                    else
                    {
                        return "InvalidFileSize";
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return file;
        }

        public static void DeleteImage(string strPath)
        {
            if (strPath == "") return;
            string serverPath = HttpContext.Current.Server.MapPath("~/");

            string strFullPath = serverPath + strPath;

            if (System.IO.File.Exists(strFullPath))
            {
                //If its readonly set it back to normal
                //Need to "AND" it as it can also be archive, hidden etc 
                if ((File.GetAttributes(strFullPath) & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                {
                    File.SetAttributes(strFullPath, FileAttributes.Normal);
                }

                //Delete the file                
                System.IO.File.Delete(strFullPath);
            }
        }

        public static DataTable CreateDataTable(string[] l_strColumns)
        {
            DataTable l_dt;
            using (l_dt = new DataTable())
            {
                foreach (string l_strColumn in l_strColumns)
                {
                    l_dt.Columns.Add(new DataColumn(l_strColumn));
                }
            }
            return l_dt;
        }

        public static string ParseDataTableToString(DataTable l_dtToParse, string[] l_strColumnSeq, string l_strRowSeperator, string l_strColSeperator)
        {
            string l_strDtToString = string.Empty;
            foreach (DataRow l_dr in l_dtToParse.Rows)
            {
                string l_strCol = string.Empty;
                foreach (string l_strColumn in l_strColumnSeq)
                {
                    if (l_strCol.Length > 0) { l_strCol += l_strColSeperator; }
                    l_strCol += l_dr[l_strColumn].ToString();
                }
                if (l_strDtToString.Length > 0) { l_strDtToString += l_strRowSeperator; }
                l_strDtToString += l_strCol;
            }
            return l_strDtToString;
        }

        public static DataTable ParseStringToDataTable(string l_strToDt, string[] l_strColumnSeq, string l_strRowSeperator, string l_strColSeperator)
        {
            DataTable m_Dt = CreateDataTable(l_strColumnSeq);
            string[] l_strRows = l_strToDt.Split(l_strRowSeperator.ToCharArray());
            foreach (string l_row in l_strRows)
            {
                string[] l_strCols = l_row.Split(l_strColSeperator.ToCharArray());
                if (l_strCols.Length == m_Dt.Columns.Count)
                {
                    DataRow l_dr = m_Dt.NewRow();
                    for (int l_i = 0; l_i < l_strColumnSeq.Length; l_i++)
                    {
                        l_dr[l_strColumnSeq[l_i]] = l_strCols[l_i];
                    }
                    m_Dt.Rows.Add(l_dr);
                }
            }
            return m_Dt;
        }

        public static bool SendEMail(string toList, string subject, string body)
        {
            // check for email existance
            if (toList.Trim() == "")
            {
                return false;
            }

            int intAllow = CommonModel.Numbers.GetInt32(ConfigurationManager.AppSettings["AllOWSMSEMAIL"].ToString());
            //int intAllow = CommonModel.Numbers.GetInt32(AppLogic.GetParam(AppLogic.ConfigParam.AllowEmail));
            if (intAllow != 1)
            {
                return false;
            }


            MailMessage message = new MailMessage();

            string msg = string.Empty;
            string newLoginPassword = string.Empty;
            try
            {

                int port = Convert.ToInt32(ConfigurationManager.AppSettings["SMTPPort"].ToString());
                int timeout = Convert.ToInt32(ConfigurationManager.AppSettings["TimeOut"].ToString());
                string host = ConfigurationManager.AppSettings["SMTPHost"].ToString().Trim();
                string FromLoginId = ConfigurationManager.AppSettings["LoginId"].ToString().Trim();
                string PWD = ConfigurationManager.AppSettings["PWD"].ToString().Trim();

                System.Net.NetworkCredential loginInfo = new System.Net.NetworkCredential(FromLoginId, PWD);

                MailAddress fromAddress = new MailAddress(FromLoginId);
                message.From = fromAddress;

                message.To.Add(toList);


                message.Subject = subject;
                message.IsBodyHtml = true;

                message.Body = body;

                message.Priority = MailPriority.High;

                SmtpClient smtpClient = new SmtpClient(host, port);
                smtpClient.EnableSsl = true;
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = loginInfo;
                smtpClient.Send(message);
                smtpClient.Timeout = timeout;

                return true;
            }
            catch (Exception ex)
            {
                msg = ex.Message;
                return false;
            }

        }

        public static void SendEmailErrorDetails(string pBody)//,//System.Web.Mail.MailFormat pFormat,//string pAttachmentPath
        {
            try
            {
                System.Web.Mail.MailMessage myMail = new System.Web.Mail.MailMessage();

                myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/smtpserver",
                "smtp.gmail.com");
                myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/smtpserverport",
                "465");
                myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/sendusing",
                "2");
                myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/smtpauthenticate", "1");
                //Use 0 for anonymous
                myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/sendusername",
                Convert.ToString(ConfigurationManager.AppSettings["LoginId"]));
                myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/sendpassword", Convert.ToString(ConfigurationManager.AppSettings["PWD"])); //Password also
                myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/smtpusessl",
                "true");
                myMail.From = "Dahikala:Error<" + Convert.ToString(ConfigurationManager.AppSettings["LoginId"]) + ">";
                myMail.To = Convert.ToString(ConfigurationManager.AppSettings["DeveloperEmail"]);
                myMail.Subject = "subject " + DateTime.Now.ToString();
                myMail.BodyFormat = System.Web.Mail.MailFormat.Html;
                myMail.Body = pBody;

                //if (pAttachmentPath.Trim() != "")
                //{
                // MailAttachment MyAttachment =
                // new MailAttachment(pAttachmentPath);
                // myMail.Attachments.Add(MyAttachment);
                // myMail.Priority = System.Web.Mail.MailPriority.High;
                //}

                System.Web.Mail.SmtpMail.SmtpServer = "smtp.gmail.com:465";
                System.Web.Mail.SmtpMail.Send(myMail);
            }
            catch (Exception ex)
            {
                //SendEmailErrorDetails(Convert.ToString(ex));
            }
        }

        public static void MakeReadOnly(ControlCollection Controls)
        {
            foreach (Control cntrl in Controls)
            {
                if (cntrl.HasControls())
                {
                    MakeReadOnly(cntrl.Controls);
                }
                if (cntrl.GetType() == typeof(TextBox))
                {
                    ((TextBox)cntrl).ReadOnly = true;
                    ((TextBox)cntrl).CssClass = "readonly";
                }
                else if (cntrl.GetType() == typeof(DropDownList))
                {
                    ((DropDownList)cntrl).Enabled = false;
                    ((DropDownList)cntrl).CssClass = "readonly";
                }
                else if (cntrl.GetType() == typeof(Button))
                {
                    ((Button)cntrl).Enabled = false;
                    ((Button)cntrl).CssClass = "btn";
                }
                else if (cntrl.GetType() == typeof(CheckBox))
                {
                    ((CheckBox)cntrl).Enabled = false;
                    ((CheckBox)cntrl).CssClass = "";
                }
                else if (cntrl.GetType() == typeof(GridView))
                {
                    //((GridView)cntrl).Enabled = false;
                    //((GridView)cntrl).CssClass = "";
                }
                else if (cntrl.GetType() == typeof(ListBox))
                {
                    ((ListBox)cntrl).Enabled = false;
                    ((ListBox)cntrl).CssClass = "";
                }
                else if (cntrl.GetType() == typeof(CheckBox))
                {
                    ((CheckBox)cntrl).Enabled = false;
                    ((CheckBox)cntrl).CssClass = "";
                }
                else if (cntrl.GetType() == typeof(RadioButton))
                {
                    ((RadioButton)cntrl).Enabled = false;
                    ((RadioButton)cntrl).CssClass = "";
                }
                else if (cntrl.GetType() == typeof(RadioButtonList))
                {
                    ((RadioButtonList)cntrl).Enabled = false;
                    ((RadioButtonList)cntrl).CssClass = "";
                }
                else if (cntrl.GetType() == typeof(HyperLink))
                {
                    ((HyperLink)cntrl).Enabled = false;
                    //((RadioButtonList)cntrl).CssClass = "";
                }
            }
        }

        public static void MakeReadOnlyExceptHyperlink(ControlCollection Controls)
        {
            foreach (Control cntrl in Controls)
            {
                if (cntrl.HasControls())
                {
                    MakeReadOnly(cntrl.Controls);
                }
                if (cntrl.GetType() == typeof(TextBox))
                {
                    ((TextBox)cntrl).ReadOnly = true;
                    ((TextBox)cntrl).CssClass = "readonly";
                }
                else if (cntrl.GetType() == typeof(DropDownList))
                {
                    ((DropDownList)cntrl).Enabled = false;
                    ((DropDownList)cntrl).CssClass = "readonly";
                }
                else if (cntrl.GetType() == typeof(Button))
                {
                    ((Button)cntrl).Enabled = false;
                    ((Button)cntrl).CssClass = "btn";
                }
                else if (cntrl.GetType() == typeof(CheckBox))
                {
                    ((CheckBox)cntrl).Enabled = false;
                    ((CheckBox)cntrl).CssClass = "";
                }
                else if (cntrl.GetType() == typeof(GridView))
                {
                    //((GridView)cntrl).Enabled = false;
                    //((GridView)cntrl).CssClass = "";
                }
                else if (cntrl.GetType() == typeof(ListBox))
                {
                    ((ListBox)cntrl).Enabled = false;
                    ((ListBox)cntrl).CssClass = "";
                }
                else if (cntrl.GetType() == typeof(CheckBox))
                {
                    ((CheckBox)cntrl).Enabled = false;
                    ((CheckBox)cntrl).CssClass = "";
                }
                else if (cntrl.GetType() == typeof(RadioButton))
                {
                    ((RadioButton)cntrl).Enabled = false;
                    ((RadioButton)cntrl).CssClass = "";
                }
                else if (cntrl.GetType() == typeof(RadioButtonList))
                {
                    ((RadioButtonList)cntrl).Enabled = false;
                    ((RadioButtonList)cntrl).CssClass = "";
                }
            }
        }

        public static string getExtention(string FileName)
        {
            if (FileName.Trim() == "")
            {
                return "";
            }

            string[] element = FileName.Split('.');
            int len = element.Length;
            return element[len - 1];
        }

        public static string DataTable2HTMLTable(System.Data.DataTable dt)
        {
            StringBuilder sbTop = new StringBuilder();
            sbTop.Append("<table>");
            string bottom = "</table></body></html>";
            StringBuilder sb = new StringBuilder();
            //Header
            sb.Append("<tr>");
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sb.Append("<td>" + dt.Columns[i].ColumnName + "</td>");
            }
            sb.Append("</tr>");

            //Items
            for (int x = 0; x < dt.Rows.Count; x++)
            {
                sb.Append("<tr>");
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    sb.Append("<td>" + dt.Rows[x][i] + "</td>");
                }
                sb.Append("</tr>");
            }

            string sTable = sbTop.ToString() + sb.ToString() + bottom;
            return sTable;
        }

        public static string CreateRandomPassword(int length)
        {

            // Get the GUID
            string guidResult = System.Guid.NewGuid().ToString();
            // Remove the hyphens
            guidResult = guidResult.Replace("-", string.Empty);
            // Make sure length is valid
            if (length <= 0 || length > guidResult.Length)
                throw new ArgumentException("Length must be between 1 and " + guidResult.Length);
            // Return the first length bytes
            return guidResult.Substring(0, length).Replace("o", "Q").Replace("0", "Q").Replace("O", "Q").ToLower();
        }
    }
}