using System;
using System.Data.SqlClient;
using System.Data;
using System.Web.Mail;
using System.Web;
using System.IO;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Collections.Generic;
using System.Threading;
using System.Globalization;
using System.Security.Cryptography;

/// <summary>
/// Summary description for DAL
/// </summary>
namespace DataProvider
{
    public class DAL
    {
        MailService _mailservice = new MailService();
        public DAL()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        private static int encodeMax = 10;
        static string strcon = ConfigurationManager.ConnectionStrings["db_MDLConnectionString"].ToString();
        //static string databaseOwner = ConfigurationManager.ConnectionStrings["databaseOwnermdl"].ToString();
        // static string strcon = ConfigurationManager.ConnectionStrings["MDLVendorconnect"].ToString();
        static string databaseOwner = ConfigurationManager.AppSettings["databaseOwnermdl"].ToString();
        public static SqlConnection con = new SqlConnection();

        private static string msuccess;
        public static string Success
        {
            get
            {
                return msuccess;
            }
            set
            {
                msuccess = value;
            }
        }

        public static void ConClose()
        {
            // Check connectionstate it is open or close
            if (con.State == ConnectionState.Open)
            {
                // call function Close to close the database connection
                con.Close();
            }
        }

        public static void ConOpen()
        {
            // Creatye object of Connection class and pass connection string (strcon)
            con = new SqlConnection(strcon);
            // Check connectionstate it is open or close
            if (con.State == ConnectionState.Closed)
            {
                // call function Open to Open the database connection
                con.Open();
            }
        }

        public static string ExcuteNonQueryProcwithParam(Dictionary<string, string> paramlist, string ProcName)
        {
            ConOpen();
            SqlCommand cmd = new SqlCommand(databaseOwner + "." + ProcName, con);
            cmd.CommandType = CommandType.StoredProcedure;
            foreach (KeyValuePair<string, string> kvp in paramlist)
            {
                cmd.Parameters.AddWithValue(kvp.Key, kvp.Value);
            }
            SqlParameter parameter = new SqlParameter();
            parameter.ParameterName = "@msg";
            parameter.SqlDbType = SqlDbType.VarChar;
            parameter.Size = 255;
            parameter.Direction = ParameterDirection.Output;
            parameter.Value = "";
            // Add the parameter to the Parameters collection.
            cmd.Parameters.Add(parameter);
            cmd.ExecuteNonQuery();
            string str = cmd.Parameters["@msg"].Value.ToString();
            return str;
        }

        public static string ExcuteScalerProcwithParam(Dictionary<string, string> paramlist, string ProcName)
        {
            ConOpen();
            SqlCommand cmd = new SqlCommand(databaseOwner + "." + ProcName, con);
            cmd.CommandType = CommandType.StoredProcedure;
            foreach (KeyValuePair<string, string> kvp in paramlist)
            {
                cmd.Parameters.AddWithValue(kvp.Key, kvp.Value);
            }
            string str = cmd.ExecuteScalar().ToString();
            return str;
        }

        public static DataSet ExcuteDataSetProcwithParam(Dictionary<string, string> paramlist, string ProcName)
        {
            ConOpen();
            SqlCommand cmd = new SqlCommand(databaseOwner + "." + ProcName, con);
            cmd.CommandTimeout = 200;
            cmd.CommandType = CommandType.StoredProcedure;
            foreach (KeyValuePair<string, string> kvp in paramlist)
            {
                cmd.Parameters.AddWithValue(kvp.Key, kvp.Value);
            }
            SqlParameter parameter = new SqlParameter();
            parameter.ParameterName = "@msg";
            parameter.SqlDbType = SqlDbType.VarChar;
            parameter.Size = 255;
            parameter.Direction = ParameterDirection.Output;
            parameter.Value = "";
            cmd.Parameters.Add(parameter);
            // Call function  ConOpen for Open the Database Connection


            // Create Object DataAdapter Class and pass(sqlquerry,connection)
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            // Create DataSet Object
            DataSet ds = new DataSet();

            //DataAdapter Object Fill DataSet
            da.Fill(ds);
            string str = cmd.Parameters["@msg"].Value.ToString();
            msuccess = str.ToString();
            // Call Function ConClose for Close the Database Connection
            ConClose();

            //Return DataSet
            return ds;
        }

        public static DataSet ExcuteDataSetProcwithParam_paging(Dictionary<string, string> paramlist, string ProcName)
        {
            ConOpen();
            SqlCommand cmd = new SqlCommand(databaseOwner + "." + ProcName, con);
            cmd.CommandType = CommandType.StoredProcedure;
            foreach (KeyValuePair<string, string> kvp in paramlist)
            {
                cmd.Parameters.AddWithValue(kvp.Key, kvp.Value);
            }
            SqlParameter parameter = new SqlParameter();
            parameter.ParameterName = "@RecordCount";
            parameter.SqlDbType = SqlDbType.Int;
            //parameter.Size = 255;
            parameter.Direction = ParameterDirection.Output;
            parameter.Value = "";
            cmd.Parameters.Add(parameter);
            // Call function  ConOpen for Open the Database Connection


            // Create Object DataAdapter Class and pass(sqlquerry,connection)
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            // Create DataSet Object
            DataSet ds = new DataSet();

            //DataAdapter Object Fill DataSet
            da.Fill(ds);
            string str = cmd.Parameters["@RecordCount"].Value.ToString();
            msuccess = str.ToString();
            // Call Function ConClose for Close the Database Connection
            ConClose();

            //Return DataSet
            return ds;
        }

        public static void ExecQuery(string s_query)
        {

            // Call function  ConOpen for Open the Database Connection

            ConOpen();

            // Create Object Of SqlCommand and pass Query (s_query) and Connection Object (con)

            SqlCommand cmd = new SqlCommand(s_query, con);

            // call Function ExecuteNonQuery for perform add.edit or delete operation on database

            cmd.ExecuteNonQuery();

            // Call Function ConClose for Close the Database Connection

            ConClose();
        }

        public static void ExportToExcel(string filename, DataTable dts)
        {

            DataTable dt = dts;
            string attachment = "attachment; filename=" + filename + "";
            HttpContext.Current.Response.ClearContent();

            HttpContext.Current.Response.AddHeader("content-disposition", attachment);

            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";

            string tab = "";

            foreach (DataColumn dc in dt.Columns)
            {
                HttpContext.Current.Response.Write(tab + dc.ColumnName);
                tab = "\t";
            }
            HttpContext.Current.Response.Write("\n");
            int i;
            foreach (DataRow dr in dt.Rows)
            {
                tab = "";
                for (i = 0; i < dt.Columns.Count; i++)
                {
                    HttpContext.Current.Response.Write(tab + dr[i].ToString());
                    tab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
            }
            HttpContext.Current.Response.End();

        }


        public static int ExecNonQuery(string s_query)
        {

            // Call function  ConOpen for Open the Database Connection

            ConOpen();

            // Create Object Of SqlCommand and pass Query (s_query) and Connection Object (con)
            SqlCommand cmd = new SqlCommand(s_query, con);

            // call Function ExecuteNonQuery for perform add.edit or delete operation on database

            int intEffectedRows = cmd.ExecuteNonQuery();

            // Call Function ConClose for Close the Database Connection

            ConClose();

            // Return Integer Value (Number of rows effected in database)

            return intEffectedRows;
        }

        public static string ExecScal(string s_query)
        {

            // Call function  ConOpen for Open the Database Connection

            ConOpen();

            // Create Object Of SqlCommand and pass Query (s_query) and Connection Object (con)
            SqlCommand cmd = new SqlCommand(s_query, con);

            // call Function ExecuteSclar for getting Data Of First Column of First Row
            string str = cmd.ExecuteScalar().ToString();

            // Call Function ConClose for Close the Database Connection
            ConClose();

            // Return String Value
            return str;
        }

        public static DataSet ExecDataSet(string s_query)
        {
            // Call function  ConOpen for Open the Database Connection
            ConOpen();

            // Create Object DataAdapter Class and pass(sqlquerry,connection)
            SqlDataAdapter da = new SqlDataAdapter(s_query, con);

            // Create DataSet Object
            DataSet ds = new DataSet();

            //DataAdapter Object Fill DataSet
            da.Fill(ds);

            // Call Function ConClose for Close the Database Connection
            ConClose();

            //Return DataSet
            return ds;
        }

        public static SqlDataReader ExecDataReader(string s_query)
        {
            // Call function  ConOpen for Open the Database Connection
            ConOpen();

            // Create Object of DataReader Class
            SqlDataReader dr;

            // Create Object Of SqlCommand and pass Query (s_query) and Connection Object (con)
            SqlCommand cmd = new SqlCommand(s_query, con);

            //Call ExecuteReader Function with Command Object and Return DataReader Class Object
            dr = cmd.ExecuteReader();

            //Return DataReader Class Object

            return dr;

        }

        public static SqlDataReader ExecSpReader(string par_argmt, string par_name, string sp_name)
        {
            // Call function  ConOpen for Open the Database Connection
            ConOpen();

            // Create Object of DataReader Class
            SqlDataReader dr;

            // Create Object Of SqlCommand and pass Query (s_query) and Connection Object (con)
            SqlCommand cmd = new SqlCommand(sp_name, con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@" + par_name, par_argmt);

            //Call ExecuteReader Function with Command Object and Return DataReader Class Object
            dr = cmd.ExecuteReader();

            //Return DataReader Class Object
            return dr;
        }

        public static void Con_Dispose()
        {
            ConClose();
            con = new SqlConnection(strcon);
            con.Dispose();
        }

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

        //********************************************************************************************
        //FunctionName    : Decode
        //InputParameter  : TextEncoded
        //returnValue     : string
        //Description     : Function Call When User Want to decode encoded data
        //AddedBy         : Jayant                      AddedOn   : 23/12/2010
        //UpdatedBy       :                            UpdatedOn :
        //Reason          :
        //*******************************************************************************************

        public static string Decode(string TextEncoded)
        {
            string SifreDecoded = "";
            string strchar;
            string charvalue;
            int charvalue1;
            TextEncoded = TextEncoded.Replace("{", " ");
            TextEncoded = TextEncoded.Replace("}", " ");
            TextEncoded = TextEncoded.Trim();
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


        public object Sanitize_text(object dirty_text)
        {

            object Sanitized_text = DBNull.Value;
            if (dirty_text == DBNull.Value)
            {
                Sanitized_text = DBNull.Value;
            }
            else
            {
                dirty_text = dirty_text.ToString().Replace("OR '1' = '1", "");
                dirty_text = dirty_text.ToString().Replace("a' or 1=1 or 'a'='a", "");
                dirty_text = dirty_text.ToString().Replace("a\" or \"a\"=\"a", "");
                dirty_text = dirty_text.ToString().Replace("1' or '1'='1", "");
                dirty_text = dirty_text.ToString().Replace("a' -", "");
                dirty_text = dirty_text.ToString().Replace("1 or 1=1", "");
                dirty_text = dirty_text.ToString().Replace("A\" or \"1\"=\"1\" or \"a\"=\"a", "");
                dirty_text = dirty_text.ToString().Replace("\"$ipconfig", "");
                dirty_text = dirty_text.ToString().Replace("&ping localhost", "");
                Sanitized_text = dirty_text;
            }
            return Sanitized_text;
        }


        public string Write_data(string str)
        {
            char[] arr = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
            int iLen, i;
            string sAsc, sTemp;

            str = str.ToLower();
            iLen = str.Length;
            sTemp = "";
            int ival = 0;

            for (i = 0; i < iLen; i++)
            {
                string sub = str.Substring(i, 1);
                sAsc = ((int)Convert.ToChar(sub)).ToString();

                switch (sAsc.Length)
                {
                    case 0:
                        sAsc = "000";
                        break;
                    case 1:
                        sAsc = "00" + sAsc;
                        break;
                    case 2:
                        sAsc = "0" + sAsc;
                        break;
                    default:
                        sAsc = sAsc;
                        break;
                }
                decimal d = (i / 3);
                ival = ival + Convert.ToInt32(Math.Round(d, 0));


                if (ival > 25 || ival < 0)
                {
                    ival = 0;
                }

                if (ival < 10)
                {
                    sTemp = sTemp + sAsc + arr[ival + 2];
                }
                else
                {
                    sTemp = sTemp + sAsc;
                }



            }
            Console.WriteLine(sTemp);
            return sTemp;

        }

        public string Read_data(string str)
        {
            char[] arr = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };



            for (int i = 0; i < 25; i++)
            {
                str = str.Replace(arr[i].ToString(), "");
            }


            int iLen; string sTemp = "";

            iLen = Convert.ToInt32(str.Length);


            for (int i = 0; i < iLen; i = i + 3)
            {
                string sub = str.Substring(i, 3);
                sTemp = sTemp + ((char)Convert.ToInt32(sub)).ToString();
            }

            Console.WriteLine(sTemp);
            return sTemp;
        }


        //********************************************************************************************
        //FunctionName    : DelDirectory
        //InputParameter  : dirPath
        //returnValue     : string
        //Description     : Function Call When User Want to delete
        //AddedBy         : Jayant                      AddedOn   : 23/12/2010
        //UpdatedBy       :                            UpdatedOn :
        //Reason          :
        //*******************************************************************************************

        public static object DelDirectory(string dirPath)
        {
            if (!(Directory.Exists(dirPath)))
            {
                return false;
            }
            string[] fileEntries = Directory.GetFiles(dirPath);
            foreach (string fileName in fileEntries)
            {
                File.Delete(fileName);
            }
            string[] subdirectoryEntries = Directory.GetDirectories(dirPath);
            foreach (string subdirectory in subdirectoryEntries)
            {
                DelDirectory(subdirectory);
            }
            Directory.Delete(dirPath);
            return true;
        }


        //********************************************************************************************
        //FunctionName    : getFileSaveName
        //InputParameter  : FileName,ServerPath,FolderName
        //returnValue     : none
        //Description     : Function Call When User Want to Upload the File
        //					( from mm/dd/yy to dd/mm/yy or from dd/mm/yy to mm.dd.yy ) and return it in string format
        //AddedBy         : Jayant                      AddedOn   : 23/12/2010
        //UpdatedBy       :                            UpdatedOn :
        //Reason          :
        //*******************************************************************************************

        public static void getFileSaveName(ref string strFile, ref string strSerPath, string FolderName)
        {
            strSerPath = strSerPath + "/" + FolderName + "/";
            string datetime = System.DateTime.Now.ToString().Trim();
            datetime = datetime.Replace('/', '_');
            datetime = datetime.Replace(' ', '_');
            datetime = datetime.Replace(':', '_');
            strFile = datetime + strFile;
        }

        public static int AddEditData(string strProcName, string[,] inParam)
        {
            // Call function  ConOpen for Open the Database Connection
            ConOpen();
            //Create SqlCommand Object and Pass StoreProcedureName and Connection Object
            SqlCommand cmd = new SqlCommand(strProcName, con);
            //Specify That Command Type StoreProcedure
            cmd.CommandType = CommandType.StoredProcedure;
            //Add Parameter from string Array
            for (int i = 0; i <= inParam.GetUpperBound(0); i++)
            {
                //Create ParameterObject
                SqlParameter sp = new SqlParameter();
                //Add Parameter Name
                sp.ParameterName = inParam[i, 0];
                //Add SqlDataType for Parameter
                if (inParam[i, 1].Equals("Int"))
                {
                    sp.SqlDbType = SqlDbType.Int;
                }
                if (inParam[i, 1].Equals("Char"))
                {
                    sp.SqlDbType = SqlDbType.Char;
                }
                if (inParam[i, 1].Equals("VarChar"))
                {
                    sp.SqlDbType = SqlDbType.VarChar;
                }
                if (inParam[i, 1].Equals("Text"))
                {
                    sp.SqlDbType = SqlDbType.Text;
                }
                if (inParam[i, 1].Equals("DateTime"))
                {
                    sp.SqlDbType = SqlDbType.DateTime;
                }
                //Assign Value to Parameter Object
                sp.Value = inParam[i, 2];
                //Parameter Add SqlCommmand Object
                cmd.Parameters.Add(sp);
            }
            //Execute Command against DataBase Return No of Affected Row
            int row = cmd.ExecuteNonQuery();
            // Call function  ConClose for Close the Database Connection
            ConClose();
            //Return No of Affected Row If SqlCommand Execute against DataBase Successfully
            return row;
        }

        public static SqlDataReader getSqlReader(string strProcName, string[,] inParam)
        {

            // Call function  ConOpen for Open the Database Connection
            ConOpen();
            //Create SqlCommand Object and Pass StoreProcedureName and Connection Object
            SqlCommand cmd = new SqlCommand(strProcName, con);
            //Specify That Command Type StoreProcedure
            cmd.CommandType = CommandType.StoredProcedure;
            //Add Parameter from string Array

            for (int i = 0; i <= inParam.GetUpperBound(0); i++)
            {

                //Create ParameterObject
                SqlParameter sp = new SqlParameter();
                //Add Parameter Name
                sp.ParameterName = inParam[i, 0];
                //Add SqlDataType for Parameter
                if (inParam[i, 1].Equals("Int"))
                {
                    sp.SqlDbType = SqlDbType.Int;
                }
                if (inParam[i, 1].Equals("Char"))
                {
                    sp.SqlDbType = SqlDbType.Char;
                }
                if (inParam[i, 1].Equals("VarChar"))
                {
                    sp.SqlDbType = SqlDbType.VarChar;
                }
                if (inParam[i, 1].Equals("Text"))
                {
                    sp.SqlDbType = SqlDbType.Text;
                }
                if (inParam[i, 1].Equals("DateTime"))
                {
                    sp.SqlDbType = SqlDbType.DateTime;
                }
                //Assign Value to Parameter Object
                sp.Value = inParam[i, 2];
                //Parameter Add SqlCommmand Object
                cmd.Parameters.Add(sp);
            }
            //Call Execute Reader Function and Return DataReader Object
            return cmd.ExecuteReader();

        }
        //********************************************************************************************
        //FunctionName    : ErrorLog
        //InputParameter  : error_string
        //returnValue     : none
        //Description     : Function Call When User want Add error log Operation On Database
        //AddedBy         : Jayant      AddedOn  : 22/02/2011
        //UpdatedBy       :                            UpdatedOn :
        //Reason          :
        //*******************************************************************************************


        public static DataSet getDataSet_grp(string strProcName, string[,] inParam, string tname)
        {

            // Call function  ConOpen for Open the Database Connection
            ConOpen();
            //Create SqlCommand Object and Pass StoreProcedureName and Connection Object
            SqlCommand cmd = new SqlCommand(strProcName, con);
            //Specify That Command Type StoreProcedure
            cmd.CommandType = CommandType.StoredProcedure;
            //Add Parameter from string Array

            for (int i = 0; i <= inParam.GetUpperBound(0); i++)
            {

                //Create ParameterObject
                SqlParameter sp = new SqlParameter();
                //Add Parameter Name
                sp.ParameterName = inParam[i, 0];
                //Add SqlDataType for Parameter
                if (inParam[i, 1].Equals("Int"))
                {
                    sp.SqlDbType = SqlDbType.Int;
                }
                if (inParam[i, 1].Equals("Char"))
                {
                    sp.SqlDbType = SqlDbType.Char;
                }
                if (inParam[i, 1].Equals("VarChar"))
                {
                    sp.SqlDbType = SqlDbType.VarChar;
                }
                if (inParam[i, 1].Equals("Text"))
                {
                    sp.SqlDbType = SqlDbType.Text;
                }
                if (inParam[i, 1].Equals("DateTime"))
                {
                    sp.SqlDbType = SqlDbType.DateTime;
                }
                //Assign Value to Parameter Object
                sp.Value = inParam[i, 2];
                //Parameter Add SqlCommmand Object
                cmd.Parameters.Add(sp);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //Call Execute Reader Function and Return DataReader Object
            DataSet ds = new DataSet();
            da.Fill(ds, tname);


            return ds;

        }

        //********************************************************************************************
        //FunctionName    : getDataSet
        //InputParameter  : string strProcName
        //returnValue     : DataSet
        //Description     : Function Call When User Want Records in Dataset Object
        //AddedBy         : Jayant                   AddedOn   : 23/12/2010
        //UpdatedBy       :                         UpdatedOn :
        //Reason          :
        //*******************************************************************************************



        public static DataSet getDataSet(string strProcName, string[,] inParam)
        {

            // Call function  ConOpen for Open the Database Connection
            ConOpen();
            //Create SqlCommand Object and Pass StoreProcedureName and Connection Object
            SqlCommand cmd = new SqlCommand(strProcName, con);
            //Specify That Command Type StoreProcedure
            cmd.CommandType = CommandType.StoredProcedure;
            //Add Parameter from string Array

            for (int i = 0; i <= inParam.GetUpperBound(0); i++)
            {

                //Create ParameterObject
                SqlParameter sp = new SqlParameter();
                //Add Parameter Name
                sp.ParameterName = inParam[i, 0];
                //Add SqlDataType for Parameter
                if (inParam[i, 1].Equals("Int"))
                {
                    sp.SqlDbType = SqlDbType.Int;
                }
                if (inParam[i, 1].Equals("Char"))
                {
                    sp.SqlDbType = SqlDbType.Char;
                }
                if (inParam[i, 1].Equals("VarChar"))
                {
                    sp.SqlDbType = SqlDbType.VarChar;
                }
                if (inParam[i, 1].Equals("Text"))
                {
                    sp.SqlDbType = SqlDbType.Text;
                }
                if (inParam[i, 1].Equals("DateTime"))
                {
                    sp.SqlDbType = SqlDbType.DateTime;
                }
                //Assign Value to Parameter Object
                sp.Value = inParam[i, 2];
                //Parameter Add SqlCommmand Object
                cmd.Parameters.Add(sp);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //Call Execute Reader Function and Return DataReader Object
            DataSet ds = new DataSet();
            da.Fill(ds);


            return ds;

        }

        public static DataSet getDataSet(string strProcName)
        {

            // Call function  ConOpen for Open the Database Connection
            ConOpen();
            //Create SqlCommand Object and Pass StoreProcedureName and Connection Object
            SqlCommand cmd = new SqlCommand(databaseOwner + "." + strProcName, con);
            //Specify That Command Type StoreProcedure
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //Call Execute Reader Function and Return DataReader Object
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;

        }

        public static void Del()
        {
            ConClose();
            con.Dispose();
        }


        public static DataTable SelectTopDataRow(DataTable dt, int count)
        {
            DataTable dtn = dt.Clone();
            for (int i = 0; i < count; i++)
            {
                dtn.ImportRow(dt.Rows[i]);
            }

            return dtn;
        }


        public static void SendEmail12(string strTo, string strFrom, string strBody, string strSub, string strCc)
        {
            MailMessage msg = new MailMessage();
            msg.From = strFrom;
            msg.Cc = strCc;
            msg.To = strTo;
            msg.BodyFormat = System.Web.Mail.MailFormat.Html;
            msg.Subject = strSub;
            msg.Body = strBody;
            SmtpMail.Send(msg);
        }


        public static void SendMail12(string strFrom, string strToEmailId, string strCCEmailIds, string strSubject, string strMailMessage)
        {
            bool isSent = false;
            MailMessage myMail = new MailMessage();

            string smtpVar = "smtp.gmail.com";
            try
            {
                System.Net.Mail.MailMessage emlMessage = new System.Net.Mail.MailMessage();
                //emlMessage.From = new System.Net.Mail.MailAddress(strFrom.ToString());
                emlMessage.From = new System.Net.Mail.MailAddress("xyz@gmail.com", strFrom.ToString());
                emlMessage.To.Add(strToEmailId);
                if (!string.IsNullOrEmpty(strCCEmailIds.ToString()))
                {
                    emlMessage.CC.Add(strCCEmailIds);
                }

                emlMessage.Subject = HttpContext.Current.Server.HtmlEncode(strSubject);
                emlMessage.Body = strMailMessage;
                emlMessage.IsBodyHtml = true;
                // emlMessage.Bcc.Add("development@iboxadelaide.com");
                string port = "587";
                // string port = "465";
                System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient(smtpVar, Convert.ToInt32(port));


                string username = "development@iboxadelaide.com";
                string password = "devel123";

                System.Net.NetworkCredential mailAuthentication = new System.Net.NetworkCredential(username, password);
                smtp.UseDefaultCredentials = false;
                string ssl = "Y";
                if (ssl == "Y")
                {
                    smtp.EnableSsl = true;
                }
                else
                {
                    smtp.EnableSsl = false;
                }

                smtp.Credentials = mailAuthentication;
                try
                {
                    smtp.Send(emlMessage);

                }
                catch (Exception ex)
                {
                    throw;

                }
                isSent = true;
            }

            catch
            {
                throw;
            }
        }

        public void sendMail(string strTo, string strFrom, string strBody, string strSub, string strCc)
        {
            _mailservice.SendEmail(strTo, strSub, strBody);
            // MailMessage msg = new MailMessage();
            // msg.From = @"\MAZAGON DOCK SHIPBUILDERS LIMITED\ <" + strFrom + ">";
            // msg.Cc = strCc;
            // msg.To = strTo;
            // msg.Bcc = ConfigurationManager.AppSettings["BCC"].ToString();
            // msg.BodyFormat = System.Web.Mail.MailFormat.Html;
            // msg.Subject = strSub;
            // msg.Body = strBody;
            // SmtpMail.SmtpServer = "relay.hamaracloud.com";
            // SmtpMail.Send(msg);
        }


        public void MailSend(string strTo, string strFrom, string strBody, string strSub, string strCc)
        {

            try
            {
                MailMessage myMail = new MailMessage();
                //string email = ConfigurationManager.AppSettings["sendusername"].ToString();
                //string password = ConfigurationManager.AppSettings["sendpassword"].ToString();
                string bcc = ConfigurationManager.AppSettings["BCC"].ToString();
                myMail.Fields.Add
                   ("http://schemas.microsoft.com/cdo/configuration/smtpserver",
                                 "164.100.10.11");
                myMail.Fields.Add
                    ("http://schemas.microsoft.com/cdo/configuration/smtpserverport",
                                  "25");
                myMail.Fields.Add
                    ("http://schemas.microsoft.com/cdo/configuration/sendusing",
                                  "2");
                myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/smtpauthenticate", "1");
                //Use 0 for anonymous
                myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/sendusername",
                    "mdlmail");
                myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/sendpassword",
                     "OmTatSat2@");
                myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/smtpusessl",
                     "true");
                //myMail.Fields.Add
                //    ("http://schemas.microsoft.com/cdo/configuration/smtpserver",
                //                  "127.0.0.1");
                //myMail.Fields.Add
                //    ("http://schemas.microsoft.com/cdo/configuration/smtpserverport",
                //                  "25");
                //myMail.Fields.Add
                //    ("http://schemas.microsoft.com/cdo/configuration/sendusing",
                //                  "2");
                //myMail.Fields.Add
                //("http://schemas.microsoft.com/cdo/configuration/smtpauthenticate", "1");
                ////Use 0 for anonymous
                ////myMail.Fields.Add
                ////("http://schemas.microsoft.com/cdo/configuration/sendusername",
                ////    email);
                ////myMail.Fields.Add
                ////("http://schemas.microsoft.com/cdo/configuration/sendpassword",
                ////     password);
                //myMail.Fields.Add
                //("http://schemas.microsoft.com/cdo/configuration/smtpusessl",
                //     "true");

                //MailMessage myMail = new MailMessage();.From = strFrom;
                myMail.Cc = strCc;
                myMail.Bcc = bcc;
                myMail.To = strTo;
                //myMail.From = "event@firsttee.co.in";
                myMail.From = @"\MDL job Application\ <umang.i4u@gmail.com>";
                myMail.BodyFormat = System.Web.Mail.MailFormat.Html;
                myMail.Subject = strSub;
                myMail.Body = strBody;
                SmtpMail.Send(myMail);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }



        public void sendMailAttch(string strTo, string strFrom, string strBody, string strSub, string strCc, string attch)
        {
            MailMessage msg = new MailMessage();
            msg.From = strFrom;
            msg.Cc = strCc;
            msg.Bcc = ConfigurationManager.AppSettings["BCC"].ToString();
            msg.To = strTo;
            msg.BodyFormat = System.Web.Mail.MailFormat.Html;
            msg.Subject = strSub;
            if (attch != "")
            {
                MailAttachment mailatt = new MailAttachment(attch);
                msg.Attachments.Add(mailatt);
            }
            msg.Body = strBody;
            SmtpMail.Send(msg);
        }


        public static DataSet ExcuteDataSetProcwithParamForReport(Dictionary<string, string> paramlist, string ProcName)
        {
            ConOpen();
            SqlCommand cmd = new SqlCommand(ProcName, con);
            cmd.CommandTimeout = 200;
            cmd.CommandType = CommandType.StoredProcedure;
            foreach (KeyValuePair<string, string> kvp in paramlist)
            {
                cmd.Parameters.AddWithValue(kvp.Key, kvp.Value);
            }
            SqlParameter parameter = new SqlParameter();
            //parameter.ParameterName = "@msg";
            //parameter.SqlDbType = SqlDbType.VarChar;
            //parameter.Size = 255;
            //parameter.Direction = ParameterDirection.Output;
            //parameter.Value = "";
            //cmd.Parameters.Add(parameter);
            // Call function  ConOpen for Open the Database Connection


            // Create Object DataAdapter Class and pass(sqlquerry,connection)
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            // Create DataSet Object
            DataSet ds = new DataSet();

            //DataAdapter Object Fill DataSet
            da.Fill(ds);
            //string str = cmd.Parameters["@msg"].Value.ToString();
            //msuccess = str.ToString();
            // Call Function ConClose for Close the Database Connection
            ConClose();

            //Return DataSet
            return ds;
        }

        public static void ErrorLog(string strError, string strPage)
        {
            string strWrite = "Error Name:" + strError + "<br/> Stack Trace: " + strPage + "<br/> Date : " + System.DateTime.Now.ToString();
            //ICommon objcommon = new CommonModel();
            //objcommon.InsertErrorLog(strWrite, clsCommon.IPAddress);
        }


        public static void writeLog(string strError, string strPage, string strPath)
        {
            string strWrite = strError + " PageName : " + strPage + " Date : " + System.DateTime.Now.ToString();

            StreamWriter sr = File.AppendText(strPath);

            sr.WriteLine(strWrite);
            sr.WriteLine("=======================================================================================");
            sr.Close();

        }

        public static void fillDropdown(System.Web.UI.WebControls.DropDownList ddl, string query)
        {
            SqlDataReader dr = ExecDataReader(query);
            if (dr.HasRows)
            {
                ListItem li = new ListItem("Select", "0");
                ddl.Items.Insert(0, li);
                while (dr.Read())
                {
                    ListItem ll = new ListItem();
                    ll.Text = dr.GetValue(1).ToString();
                    ll.Value = dr.GetValue(0).ToString();
                    ddl.Items.Add(ll);
                }
            }
            dr.Close();
            ConClose();
        }

        //********************************************************************************************
        //FunctionName    : fillDropdown_select
        //InputParameter  : DropDownList ddl,string query
        //returnValue     :
        //Description     : Function Call to  fill dropdown list as per the query parameter
        //					function return SqlDataReader
        //AddedBy         : Jayant                      AddedOn   : 23/12/2010
        //UpdatedBy       :                            UpdatedOn :
        //Reason          :
        //*******************************************************************************************


        public static void fillDropdown_select(System.Web.UI.WebControls.DropDownList ddl, string query)
        {
            SqlDataReader dr = ExecDataReader(query);
            if (dr.HasRows)
            {
                ListItem li = new ListItem("Select", "Select");
                ddl.Items.Insert(0, li);
                while (dr.Read())
                {
                    ListItem ll = new ListItem();
                    ll.Text = dr.GetValue(1).ToString();
                    //ll.Text = dr["comp_name"].ToString();
                    ll.Value = dr.GetValue(0).ToString();
                    ddl.Items.Add(ll);
                }
            }
            else
            {
                ListItem li = new ListItem("Select", "Select");
                ddl.Items.Insert(0, li);
            }
            dr.Close();
        }

        public static void fillDropdown_WithoutSelect(System.Web.UI.WebControls.DropDownList ddl, string query)
        {
            SqlDataReader dr = ExecDataReader(query);
            if (dr.HasRows)
            {
                while (dr.Read())
                {
                    ListItem ll = new ListItem();
                    ll.Text = dr.GetValue(1).ToString();
                    ll.Value = dr.GetValue(0).ToString();
                    ddl.Items.Add(ll);
                }
            }
            dr.Close();
            ConClose();
        }


        public static void fillDropdown_jobcat(System.Web.UI.WebControls.DropDownList ddl, string query)
        {
            SqlDataReader dr = ExecDataReader(query);
            if (dr.HasRows)
            {
                ListItem li = new ListItem("Select", "Select");
                ddl.Items.Insert(0, li);
                while (dr.Read())
                {
                    ListItem ll = new ListItem();
                    ll.Text = dr.GetValue(1).ToString();
                    //ll.Text = dr["comp_name"].ToString();
                    ll.Value = dr.GetValue(0).ToString();
                    ddl.Items.Add(ll);
                }
            }
            else
            {
                ListItem li = new ListItem("Select", "Select");
                ddl.Items.Insert(0, li);
            }
            dr.Close();
        }


        //********************************************************************************************
        //FunctionName    : ForcePageRefresh
        //InputParameter  : Page page
        //returnValue     :
        //Description     : Function Call to  refresh the page when
        //					function return SqlDataReader
        //AddedBy         : Jayant                      AddedOn   : 23/12/2010
        //UpdatedBy       :                            UpdatedOn :
        //Reason          :
        //*******************************************************************************************
        public static void ForcePageRefresh(System.Web.UI.Page page)
        {
            // Preventing a Document From Being Cached
            page.Response.AppendHeader("Expires", "0");
        }

        public static int GetPageId(string PageName)
        {
            int i = 0;
            string svalue = "0";
            DataSet ds = new DataSet();
            ds = ExecDataSet("select isnull(Page_id,0) from dbo_ssaerp.tbl_Page_Details where Page_filename='" + PageName.ToString() + "'");
            for (i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
            {
                svalue = ds.Tables[0].Rows[i][0].ToString();

            }

            i = Convert.ToInt32(svalue);
            return i;
        }

        public static int GetPageIdWithModule(string PageName, int ModuleId)
        {
            int i = 0;
            string svalue = "0";
            DataSet ds = new DataSet();
            ds = ExecDataSet("select isnull(Page_id,0) from dbo_ssaerp.tbl_Page_Details where Page_filename='" + PageName.ToString() + "' and Page_module_id=" + ModuleId + "");
            for (i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
            {
                svalue = ds.Tables[0].Rows[i][0].ToString();

            }

            i = Convert.ToInt32(svalue);
            return i;
        }

        public static SqlCommand Stud_Proc_Execute(string sproc_name)
        {
            // Call function  ConOpen for Open the Database Connection
            ConOpen();

            // Create Object of DataReader Class
            SqlDataReader dr;

            // Create Object Of SqlCommand and pass Query (s_query) and Connection Object (con)
            SqlCommand storedProcCommand = new SqlCommand(sproc_name, con);

            storedProcCommand.CommandType = CommandType.StoredProcedure;


            //Return Stored Procedure Object
            return storedProcCommand;
        }

        public static DataTable ExecDataTable(string s_query)
        {
            // Call function  ConOpen for Open the Database Connection
            ConOpen();

            // Create Object DataAdapter Class and pass(sqlquerry,connection)
            SqlDataAdapter da = new SqlDataAdapter(s_query, con);

            // Create DataSet Object
            DataTable dt = new DataTable();

            //DataAdapter Object Fill DataSet
            da.Fill(dt);

            // Call Function ConClose for Close the Database Connection
            ConClose();

            //Return DataSet
            return dt;
        }

        public static string Stud_Proc_Execute_rdmno(string sproc_name)
        {
            // Call function  ConOpen for Open the Database Connection
            string rand_n = "";
            ConOpen();

            // Create Object of DataReader Class
            SqlDataReader dr;

            // Create Object Of SqlCommand and pass Query (s_query) and Connection Object (con)
            SqlCommand storedProcCommand = new SqlCommand(sproc_name, con);

            storedProcCommand.CommandType = CommandType.StoredProcedure;

            //SqlParameter RetVal = storedProcCommand.Parameters.Add("RetVal", SqlDbType.Int);

            //RetVal.Direction = ParameterDirection.ReturnValue;

            dr = storedProcCommand.ExecuteReader();
            if (dr.Read())
            {
                rand_n = dr.GetValue(0).ToString();
            }
            dr.Close();
            ConClose();

            return rand_n;
        }

        public static void fillListBox(System.Web.UI.WebControls.ListBox ddl, string query)
        {
            SqlDataReader dr = ExecDataReader(query);
            if (dr.HasRows)
            {
                //ListItem li = new ListItem("Select", "Select");
                //ddl.Items.Insert(0, li);
                while (dr.Read())
                {
                    ListItem ll = new ListItem();
                    ll.Text = dr.GetValue(1).ToString();
                    ll.Value = dr.GetValue(0).ToString();
                    ddl.Items.Add(ll);
                }
            }
            dr.Close();
        }




        public static string Date_Convert(string dt1)
        {
            string strdate = string.Empty;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-GB");
            DateTime dt = Convert.ToDateTime(dt1);
            strdate = dt.Month.ToString() + "/" + dt.Day.ToString() + "/" + dt.Year.ToString();
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            return strdate;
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
                return mm + "/" + dd + "/" + yy;
            }
            else
            {
                return date;
            }
        }

        public static string DateToString(string sdate)
        {
            string st = String.Format("{0:dd MMM yyyy HH:mm tt}", Convert.ToDateTime(sdate.ToString()));
            return st;
        }

        public string DateConcatenate(string date)
        {
            string[] tempdate = date.Split('/');
            if (tempdate.Length == 3)
            {
                string dd = tempdate[0];
                string mm = tempdate[1];
                string yy = tempdate[2];
                if (tempdate[0].Length < 2)
                {
                    dd = "0" + dd;
                }
                if (tempdate[1].Length < 2)
                {
                    mm = "0" + mm;
                }
                yy = yy.Substring(0, 4);
                return dd + "/" + mm + "/" + yy;
            }
            else
            {
                return date;
            }
        }

        public static string ToUpp(string txttoupp)
        {
            string tu = txttoupp.ToString();
            tu = tu[0].ToString().ToUpper() + tu.Substring(1);
            return tu;
        }


        public static string DateConvert_to_ddmmyyyy(string date)
        {
            string[] tempdate = date.Split('/');
            if (tempdate.Length == 3)
            {
                string dd = tempdate[1];
                string mm = tempdate[0];
                string yy = tempdate[2];
                yy = yy.Substring(0, 4);
                return dd + "/" + mm + "/" + yy;
            }
            else
            {
                return date;
            }
        }

        public static string DateConvertmmddyyyy(string date)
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
                return mm + "/" + dd + "/" + yy;
            }
            else
            {
                return date;
            }
        }



        public static bool CheckInjection1(string querystring)
        {
            if (querystring.Length < 150)
            {
                querystring = querystring.ToLower();
                //string[] array_split_item = new string[] { "â€“", ";", "*", "*", "select", "char", "nchar", "varchar", "nvarchar", "alter", "begin", "cast", "create", "cursor", "declare", "drop", "end", "exec", "execute", "fetch", "kill", "open", "sys", "sysobjects", "syscolumns", "table", "xtype", "<script", "</script>", "â€˜" };
                string[] array_split_item = new string[] { "â€“", ";", "*", "*", "select", "@@", "char", "nchar", "varchar", "nvarchar", "alter", "begin", "cast", "create", "cursor", "declare", "drop", "end", "exec", "execute", "fetch", "kill", "open", "sys", "sysobjects", "syscolumns", "table", "xtype", "<script", "</script>", "â€˜" };

                int lowerbound = array_split_item.GetLowerBound(0);
                int uperbound = array_split_item.GetUpperBound(0);

                foreach (char item in querystring)
                {
                    for (int array_counter = lowerbound; array_counter <= uperbound; array_counter++)
                    {
                        bool sts = querystring.Contains(array_split_item[array_counter]);
                        if (sts)
                        {
                            return true;
                        }

                    }
                }
            }
            else
            {
                return true;
            }

            return false;
        }

        public bool CheckInjection(string querystring)
        {
            if (querystring.Length < 150)
            {
                querystring = querystring.ToLower();
                string[] array_split_item = new string[] { "–", ";", "*", "*", "select", "@@", "@", "char", "nchar", "varchar", "nvarchar", "alter", "begin", "cast", "create", "cursor", "declare", "drop", "end", "exec", "execute", "fetch", "kill", "open", "sys", "sysobjects", "syscolumns", "table", "xtype", "<script", "</script>", "‘" };

                int lowerbound = array_split_item.GetLowerBound(0);
                int uperbound = array_split_item.GetUpperBound(0);

                foreach (char item in querystring)
                {
                    for (int array_counter = lowerbound; array_counter <= uperbound; array_counter++)
                    {
                        bool sts = querystring.Contains(array_split_item[array_counter]);
                        if (sts)
                        {
                            return true;
                        }

                    }
                }
            }
            else
            {
                return true;
            }

            return false;
        }



        public static bool IsQueryStringSecure(string querystring)
        {
            string TextVal;
            TextVal = querystring;
            bool IsSecure = true;
            //Build an array of characters that need to be filter.
            //string[] strDirtyQueryString = { "xp_", ";", "--", "<", ">", "script", "iframe", "delete", "drop", "exec" };
            string[] strDirtyQueryString = { "xp_", ";", "--", "<", ">", "<>", "script", "iframe", "/*", "*/", "@@", "@", "<script>", "char", "nchar", "varchar", "nvarchar", "alter", "begin", "cast", "create", "cursor", "edit", "declare", "delete", "drop", "exec", "execute", "fetch", "insert", "kill", "open", "select", "sys", "sysobjects", "syscolumns", "table", "update" };
            //Loop through all items in the array
            foreach (string item in strDirtyQueryString)
            {
                if (TextVal.IndexOf(item) != -1)
                {
                    IsSecure = false;
                }
            }
            return IsSecure;
        }
        public static string FirstWords(string input, int numberWords)
        {
            try
            {
                // Number of words we still want to display.
                int words = numberWords;
                // Loop through entire summary.
                for (int i = 0; i < input.Length; i++)
                {
                    // Increment words on a space.
                    if (input[i] == ' ')
                    {
                        words--;
                    }
                    // If we have no more words to display, return the substring.
                    if (words == 0)
                    {
                        return input.Substring(0, i);
                    }

                }
                if (words > 0)
                {
                    return input;
                }
            }
            catch (Exception)
            {
                // Log the error.
            }
            return string.Empty;
        }

        public static void fillDropdownALL(System.Web.UI.WebControls.DropDownList ddl, string query)
        {
            SqlDataReader dr = ExecDataReader(query);
            if (dr.HasRows)
            {
                ListItem li = new ListItem("All", "0");
                ddl.Items.Insert(0, li);
                while (dr.Read())
                {
                    ListItem ll = new ListItem();
                    ll.Text = dr.GetValue(1).ToString();
                    ll.Value = dr.GetValue(0).ToString();
                    ddl.Items.Add(ll);
                }
            }
            dr.Close();
            ConClose();
        }


        public static string CreateRandomtext(int passwordLength)
        {
            string allowedChars = "abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ0123456789";
            char[] chars = new char[passwordLength];
            Random rd = new Random();

            for (int i = 0; i < passwordLength; i++)
            {
                chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
            }

            return new string(chars);
        }

        #region sha1


        private static byte[] savedKey = null;
        private static byte[] savedIV = null;

        public static byte[] Key
        {
            get { return savedKey; }
            set { savedKey = value; }
        }

        public static byte[] IV
        {
            get { return savedIV; }
            set { savedIV = value; }
        }

        private static void RdGenerateSecretKey(RijndaelManaged rdProvider)
        {
            if (savedKey == null)
            {
                rdProvider.KeySize = 256;
                rdProvider.GenerateKey();
                savedKey = rdProvider.Key;
            }
        }

        private static void RdGenerateSecretInitVector(RijndaelManaged rdProvider)
        {
            if (savedIV == null)
            {
                rdProvider.GenerateIV();
                savedIV = rdProvider.IV;
            }
        }


        #endregion

        public void SendMailWithAttachment(string strTo, string strFrom, string strBody, string strSub, string strCc, string strFileName)
        {

            try
            {
                string smtpserver = "180.92.170.191";
                int smtpserverport = 25;
                string sendusername = "smtp@mx.ikf.co.in";
                string sendpassword = "smtp*4478";

                int Add = 1;
                int sendusing = 2;
                MailMessage myMail = new MailMessage();
                myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/smtpserver", smtpserver);
                myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/smtpserverport", smtpserverport);
                myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/sendusing", sendusing);
                myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/smtpauthenticate", Add);
                myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/sendusername", sendusername);
                myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/sendpassword", sendpassword);
                myMail.Fields.Add("http://schemas.microsoft.com/cdo/configuration/smtpusessl", "false");

                myMail.Cc = strCc;
                myMail.Bcc = "";
                myMail.To = "" + strTo.ToString() + "";
                myMail.From = strFrom;
                myMail.BodyFormat = System.Web.Mail.MailFormat.Html;
                myMail.Subject = "MAZAGON DOCK SHIPBUILDERS LIMITED :: Vigilance Form";
                myMail.Body = strBody.ToString();

                myMail.Cc = strCc;
                //myMail.Bcc = "apps.ikf@gmail.com";
                myMail.To = strTo;
                //myMail.From = @"\Anuroop\ <info@anuroopwiwaha.com>";
                myMail.From = strFrom;
                myMail.BodyFormat = System.Web.Mail.MailFormat.Html;
                myMail.Subject = strSub;
                myMail.Body = strBody;

                if (strFileName != "")
                {
                    string[] attach = strFileName.Split(',');
                    for (int i = 0; i < attach.Length; i++)
                    {
                        if (attach[i].ToString() != "")
                        {
                            MailAttachment mailatt = new MailAttachment(attach[i].ToString());
                            myMail.Attachments.Add(mailatt);
                        }
                    }
                }

                SmtpMail.Send(myMail);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        //added by sagar

        public static DataSet ExcuteDataSetProcwithParam1id(Dictionary<string, int> paramlist, string ProcName)
        {
            ConOpen();
            SqlCommand cmd = new SqlCommand(databaseOwner + "." + ProcName, con);
            cmd.CommandTimeout = 200;
            cmd.CommandType = CommandType.StoredProcedure;
            foreach (KeyValuePair<string, int> kvp in paramlist)
            {
                cmd.Parameters.AddWithValue(kvp.Key, kvp.Value);
            }
            SqlParameter parameter = new SqlParameter();
            parameter.ParameterName = "@msg";
            parameter.SqlDbType = SqlDbType.VarChar;
            parameter.Size = 255;
            parameter.Direction = ParameterDirection.Output;
            parameter.Value = "";
            cmd.Parameters.Add(parameter);
            // Call function  ConOpen for Open the Database Connection


            // Create Object DataAdapter Class and pass(sqlquerry,connection)
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            // Create DataSet Object
            DataSet ds = new DataSet();

            //DataAdapter Object Fill DataSet
            da.Fill(ds);
            string str = cmd.Parameters["@msg"].Value.ToString();
            msuccess = str.ToString();
            // Call Function ConClose for Close the Database Connection
            ConClose();

            //Return DataSet
            return ds;
        }

        //end by sagar



    }

}
