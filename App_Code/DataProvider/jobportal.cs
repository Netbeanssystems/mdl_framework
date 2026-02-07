using System;
using System.Data.SqlClient;
using System.Data;
using System.Web.Mail;
using System.Web;
using System.IO;
using System.Web.UI.WebControls;
using System.Security.Cryptography;
using System.Configuration;
using System.Collections.Generic;

/// <summary>
/// Summary description for jobportal
/// </summary>

namespace Com.MDL.Services
{
    public class jobportal
    {
        private static int encodeMax = 50;
        MailService _mailservice = new MailService();
        string strcon = ConfigurationManager.ConnectionStrings["mdlcconnect"].ToString();
        SqlConnection con;
        //static string databaseOwner = ConfigurationManager.ConnectionStrings["db_MDLConnectionString"].ToString();
        public static string databaseOwner = ConfigurationManager.AppSettings["databaseOwnerJobPortal"].ToString();

        private static string msuccess;


        public jobportal()
        {
            //
            // TODO: Add constructor logic here
            //
        }


        public void ConClose()
        {
            // Check connectionstate it is open or close
            if (con.State == ConnectionState.Open)
            {
                // call function Close to close the database connection
                con.Close();
            }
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



        public string CreateRandomtext(int passwordLength)
        {
            string allowedChars = "abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ0123456789@#";
            char[] chars = new char[passwordLength];
            Random rd = new Random();

            for (int i = 0; i < passwordLength; i++)
            {
                chars[i] = allowedChars[rd.Next(0, allowedChars.Length)];
            }

            return new string(chars);
        }

        #endregion

        public void ConOpen()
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

        public string DateConvert(string date)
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

        public string DateToString(string sdate)
        {
            string st = String.Format("{0:dd MMM yyyy HH:mm tt}", Convert.ToDateTime(sdate.ToString()));
            return st;
        }

        public string ToUpp(string txttoupp)
        {
            string tu = txttoupp.ToString();
            if (txttoupp.ToString() != "")
            {

                tu = tu[0].ToString().ToUpper() + tu.Substring(1);
                return tu;
            }
            else
            {
                return tu;
            }
        }

        public void ExecQuery(string s_query)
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

        public void ExportToExcel(string filename, DataTable dts)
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

        public int ExecNonQuery(string s_query)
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

        public string ExecScal(string s_query)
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

        public DataSet ExecDataSet(string s_query)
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

        public SqlDataReader ExecDataReader(string s_query)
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

        public SqlDataReader ExecSpReader(string par_argmt, string par_name, string sp_name)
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

        public void Con_Dispose()
        {
            ConClose();
            con = new SqlConnection(strcon);
            con.Dispose();
        }

        public object DelDirectory(string dirPath)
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

        public void getFileSaveName(ref string strFile, ref string strSerPath, string FolderName)
        {
            strSerPath = strSerPath + "/" + FolderName + "/";
            string datetime = System.DateTime.Now.ToString().Trim();
            datetime = datetime.Replace('/', '_');
            datetime = datetime.Replace(' ', '_');
            datetime = datetime.Replace(':', '_');
            strFile = datetime + strFile;
        }

        public int AddEditData(string strProcName, string[,] inParam)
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

        public SqlDataReader getSqlReader(string strProcName, string[,] inParam)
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

        public static void ErrorLog(string strError, string strPage)
        {
            //string strWrite = "Error Name:" + strError + "<br/> Stack Trace: " + strPage + "<br/> Date : " + System.DateTime.Now.ToString();

            //biztbl_els_errorlog objerrorlog = new biztbl_els_errorlog();
            //objerrorlog.Description = strWrite;
            //objerrorlog.Inserttbl_els_errorlog();
            //if (objerrorlog.Success == 1)
            //{
            //}
        }

        public DataSet getDataSet_grp(string strProcName, string[,] inParam, string tname)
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

        public DataSet getDataSet(string strProcName, string[,] inParam)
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

        public DataSet getDataSet(string strProcName)
        {

            // Call function  ConOpen for Open the Database Connection
            ConOpen();
            //Create SqlCommand Object and Pass StoreProcedureName and Connection Object
            SqlCommand cmd = new SqlCommand(strProcName, con);
            //Specify That Command Type StoreProcedure
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            //Call Execute Reader Function and Return DataReader Object
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;

        }


        public static void writeLog(string strError, string strPage, string strPath)
        {
            string strWrite = strError + " PageName : " + strPage + " Date : " + System.DateTime.Now.ToString();

            StreamWriter sr = File.AppendText(strPath);

            sr.WriteLine(strWrite);
            sr.WriteLine("=======================================================================================");
            sr.Close();

        }

        public void fillDropdown(System.Web.UI.WebControls.DropDownList ddl, string query)
        {
            SqlDataReader dr = ExecDataReader(query);
            if (dr.HasRows)
            {
                ListItem li = new ListItem("All", "All");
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
        }

        public void fillDropdown_select(System.Web.UI.WebControls.DropDownList ddl, string query)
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

        public void ForcePageRefresh(System.Web.UI.Page page)
        {
            // Preventing a Document From Being Cached
            page.Response.AppendHeader("Expires", "0");
        }

        public SqlCommand Stud_Proc_Execute(string sproc_name)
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

        public string Stud_Proc_Execute_rdmno(string sproc_name)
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

        public void fillListBox(System.Web.UI.WebControls.ListBox ddl, string query)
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

        public void Del()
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


        public void sendMail(string strTo, string strFrom, string strBody, string strSub, string strCc)
        {
            try
            {
                //string from = ConfigurationManager.AppSettings["from"].ToString();
                //string smtpserver = ConfigurationManager.AppSettings["smtpserver"].ToString();
                //string smtpserverport = ConfigurationManager.AppSettings["smtpserverport"].ToString();
                //string sendusername = ConfigurationManager.AppSettings["sendusername"].ToString();
                //string sendpassword = ConfigurationManager.AppSettings["sendpassword"].ToString();
                //string CC = ConfigurationManager.AppSettings["CC"].ToString();
                //string BCC = ConfigurationManager.AppSettings["BCC"].ToString();
                //string Add = ConfigurationManager.AppSettings["Add"].ToString();
                //string sendusing = ConfigurationManager.AppSettings["sendusing"].ToString();

                MailMessage msg = new MailMessage();
                msg.From = @"\MAZAGON DOCK SHIPBUILDERS LIMITED\ <" + strFrom + ">";
                msg.Cc = ConfigurationManager.AppSettings["CC"].ToString();
                msg.To = strTo;
                msg.Bcc = ConfigurationManager.AppSettings["BCC"].ToString();

                msg.BodyFormat = System.Web.Mail.MailFormat.Html;
                msg.Subject = strSub;
                msg.Body = strBody;
                SmtpMail.SmtpServer = "relay.hamaracloud.com";
                //SmtpMail.SmtpServer = "164.100.14.95";
                SmtpMail.Send(msg);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //
        public void sendMail_Online(string strTo, string strFrom, string strBody, string strSub, string strCc)
        {
            try
            {
                _mailservice.SendEmail(strTo, strSub, strBody);

                // MailMessage msg = new MailMessage();
                // msg.From = @"\MAZAGON DOCK SHIPBUILDERS LIMITED\ <" + strFrom + ">";
                // msg.Cc = strCc;
                // msg.To = strTo;
                // // msg.To = "akashprajapatig220@gmail.com";
                // msg.BodyFormat = System.Web.Mail.MailFormat.Html;
                // msg.Subject = strSub;
                // msg.Body = strBody;
                // SmtpMail.SmtpServer = "relay.hamaracloud.com";
                // //SmtpMail.Port = 25;
                // SmtpMail.Send(msg);

                //System.Net.Mail.MailMessage mail = new System.Net.Mail.MailMessage();
                //mail.From = new System.Net.Mail.MailAddress(strFrom);
                //mail.To.Add(new System.Net.Mail.MailAddress(strTo));
                //mail.CC.Add(new System.Net.Mail.MailAddress(strCc));
                //mail.IsBodyHtml = true;
                //mail.Subject = strSub;
                //mail.Body = strBody;
                //System.Net.Mail.SmtpClient smtp = new System.Net.Mail.SmtpClient();
                //smtp.Host = "relay.hamaracloud.com";
                //smtp.Port = 25;
                //smtp.Send(mail);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //
        //
        public void sendMail_Apprentice(string strTo, string strFrom, string strBody, string strSub, string strCc)
        {
            try
            {
                _mailservice.SendEmail(strTo, strSub, strBody);
                // MailMessage msg = new MailMessage();
                // msg.From = @"\MDLATS\ <" + strFrom + ">";
                // msg.Cc = strCc;
                // msg.To = strTo;
                // msg.BodyFormat = System.Web.Mail.MailFormat.Html;
                // msg.Subject = strSub;
                // msg.Body = strBody;
                // SmtpMail.SmtpServer = "relay.hamaracloud.com";
                // SmtpMail.Send(msg);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //


        public void sendMailAttch(string strTo, string strFrom, string strBody, string strSub, string strCc, string attch)
        {
            //MailMessage msg = new MailMessage();
            //msg.From = strFrom;
            //msg.Cc = strCc;
            //msg.Bcc = ConfigurationManager.AppSettings["BCC"].ToString();
            //msg.To = strTo;
            //msg.BodyFormat = System.Web.Mail.MailFormat.Html;
            //msg.Subject = strSub;
            //if (attch != "")
            //{
            //    MailAttachment mailatt = new MailAttachment(attch);
            //    msg.Attachments.Add(mailatt);
            //}
            //msg.Body = strBody;
            //SmtpMail.Send(msg);


            try
            {
                string from = ConfigurationManager.AppSettings["from"].ToString();
                string smtpserver = ConfigurationManager.AppSettings["smtpserver"].ToString();
                string smtpserverport = ConfigurationManager.AppSettings["smtpserverport"].ToString();
                string sendusername = ConfigurationManager.AppSettings["sendusername"].ToString();
                string sendpassword = ConfigurationManager.AppSettings["sendpassword"].ToString();
                string CC = ConfigurationManager.AppSettings["CC"].ToString();
                string BCC = ConfigurationManager.AppSettings["BCC"].ToString();
                string Add = ConfigurationManager.AppSettings["Add"].ToString();
                string sendusing = ConfigurationManager.AppSettings["sendusing"].ToString();
                MailMessage myMail = new MailMessage();
                myMail.Fields.Add
                    ("http://schemas.microsoft.com/cdo/configuration/smtpserver",
                                 smtpserver);
                myMail.Fields.Add
                    ("http://schemas.microsoft.com/cdo/configuration/smtpserverport",
                                  smtpserverport);
                myMail.Fields.Add
                    ("http://schemas.microsoft.com/cdo/configuration/sendusing",
                                  sendusing);
                myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/smtpauthenticate", Add);
                //Use 0 for anonymous
                myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/sendusername",
                    sendusername);
                myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/sendpassword",
                    sendpassword);
                myMail.Fields.Add
                ("http://schemas.microsoft.com/cdo/configuration/smtpusessl",
                     "true");

                //MailMessage myMail = new MailMessage();.From = strFrom;
                myMail.Cc = CC;
                myMail.Bcc = BCC;
                myMail.To = strTo;
                myMail.From = @"\Mazagon Dock Limited\ <" + from + ">";
                myMail.BodyFormat = System.Web.Mail.MailFormat.Html;
                myMail.Subject = strSub;
                myMail.Body = strBody;

                if (attch != "")
                {
                    string[] attach = attch.Split(',');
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


        #region EncryptData()
        /// <summary>
        /// Method :: EncryptData
        /// To encrypt Password
        /// </summary>
        /// <param name="strKey">Key</param>
        /// <param name="strData">Password</param>
        /// <returns></returns>
        ///

        public string Encode(string text)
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

        #endregion

        public string Decode(string TextEncoded)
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




        //public string Encode(string text)
        //{
        //    string SifreEncoded = "";
        //    string strchar;
        //    int charvalue1;
        //    text = text.Trim();
        //    text = Microsoft.VisualBasic.Strings.StrReverse(text);
        //    text = text + Microsoft.VisualBasic.Strings.Space(Math.Max(encodeMax - text.Length, 0));
        //    for (int i = 0; i < Math.Max(encodeMax, text.Length); i++)
        //    {
        //        charvalue1 = Microsoft.VisualBasic.Strings.Asc(text.Substring(i, 1));
        //        charvalue1 = charvalue1 * (i + 1) + (i + 1) % 2;
        //        strchar = Microsoft.VisualBasic.Strings.Space(4 - charvalue1.ToString().Length) + charvalue1.ToString();
        //        strchar = strchar.Replace(" ", "0");
        //        SifreEncoded = SifreEncoded + strchar;
        //        System.Diagnostics.Debug.WriteLine(strchar);
        //        if ((i + 1) != text.Length)
        //        {
        //            SifreEncoded = SifreEncoded + "-";
        //        }
        //    }
        //    SifreEncoded = "{" + SifreEncoded + "}";
        //    return SifreEncoded;
        //}



        //public string Decode(string TextEncoded)
        //{
        //    string SifreDecoded = "";
        //    string strchar;
        //    string charvalue;
        //    int charvalue1;
        //    TextEncoded = TextEncoded.Replace("{", " ");
        //    TextEncoded = TextEncoded.Replace("}", " ");
        //    TextEncoded = TextEncoded.Trim();
        //    string[] txtarr = TextEncoded.Split('-');
        //    for (int i = 0; i < txtarr.Length; i++)
        //    {
        //        charvalue = TextEncoded.Substring(((i + 1) - 1) * 5, 4);
        //        charvalue1 = Convert.ToInt32(charvalue) - (i + 1) % 2;
        //        charvalue1 = charvalue1 / (i + 1);
        //        strchar = new string(Microsoft.VisualBasic.Strings.Chr(charvalue1), 1);
        //        SifreDecoded = SifreDecoded + strchar;
        //    }
        //    SifreDecoded = Microsoft.VisualBasic.Strings.StrReverse(SifreDecoded);
        //    SifreDecoded = SifreDecoded.Trim();
        //    return SifreDecoded;
        //}

        //********************************************************************************************
        //FunctionName    : Sanitize_text
        //InputParameter  : Text
        //returnValue     : string
        //Description     : Function Call for removing Sql Injection
        //AddedBy         : Umang                      AddedOn   : 20/09/2013
        //UpdatedBy       :                            UpdatedOn :
        //Reason          :
        //*******************************************************************************************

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

        //********************************************************************************************
        //FunctionName    : Write_data
        //InputParameter  : Plain Text
        //returnValue     : Encoded Text
        //Description     : Function Call for Encoding plain text
        //AddedBy         : Umang                      AddedOn   : 25/09/2013
        //UpdatedBy       :                            UpdatedOn :
        //Reason          :
        //*******************************************************************************************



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



        //********************************************************************************************
        //FunctionName    : Read_data
        //InputParameter  : Encoded Text
        //returnValue     : Plain Text
        //Description     : Function Call for decoding encoded text
        //AddedBy         : Umang                      AddedOn   : 25/09/2013
        //UpdatedBy       :                            UpdatedOn :
        //Reason          :
        //*******************************************************************************************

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


        public string ExcuteNonQueryProcwithParam(Dictionary<string, string> paramlist, string ProcName)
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

        public string ExcuteNonQueryProcwithParam2(Dictionary<string, string> paramlist, string ProcName)
        {
            ConOpen();
            SqlCommand cmd = new SqlCommand(ProcName, con);
            cmd.CommandType = CommandType.StoredProcedure;
            foreach (KeyValuePair<string, string> kvp in paramlist)
            {
                cmd.Parameters.AddWithValue(kvp.Key, kvp.Value);
            }

            SqlDataAdapter adp = new SqlDataAdapter(cmd);

            DataSet ds = new DataSet();
            adp.Fill(ds);

            string str = ds.Tables[0].Rows[0]["result"].ToString();
            //string str = cmd.Parameters["result"].Value.ToString();
            return str;
        }

        public string ExcuteScalerProcwithParam(Dictionary<string, string> paramlist, string ProcName)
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

        public DataSet ExcuteDataSetProcwithParam(Dictionary<string, string> paramlist, string ProcName)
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

        public DataSet ExcuteDataSetProcwithParam2(Dictionary<string, string> paramlist, string ProcName)
        {
            ConOpen();
            SqlCommand cmd = new SqlCommand(ProcName, con);
            cmd.CommandTimeout = 200;
            cmd.CommandType = CommandType.StoredProcedure;
            foreach (KeyValuePair<string, string> kvp in paramlist)
            {
                cmd.Parameters.AddWithValue(kvp.Key, kvp.Value);
            }
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            // Create DataSet Object
            DataSet ds = new DataSet();

            //DataAdapter Object Fill DataSet
            da.Fill(ds);
            //string str = ds.Tables[0].Rows[0]["AttemptCount"].ToString();
            //msuccess = str.ToString();
            // Call Function ConClose for Close the Database Connection
            ConClose();

            //Return DataSet
            return ds;
        }

        public DataSet ExcuteDataSetProcwithParam_paging(Dictionary<string, string> paramlist, string ProcName)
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

        public string ExcuteNonQueryProcwithParamForTable(Dictionary<string, object> paramlist, string ProcName)
        {
            ConOpen();
            SqlCommand cmd = new SqlCommand(databaseOwner + "." + ProcName, con);
            cmd.CommandType = CommandType.StoredProcedure;
            foreach (KeyValuePair<string, object> kvp in paramlist)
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

        public void sendMail_Employee(string strTo, string strFrom, string strBody, string strSub, string strCc)
        {
            try
            {

                MailMessage msg = new MailMessage();
                msg.From = @"\MDL - eConnect\ <" + strFrom + ">";
                //msg.Cc = strCc;
                //msg.To = strTo;
                msg.To = "akankit1672@gmail.com";
                msg.BodyFormat = System.Web.Mail.MailFormat.Html;
                msg.Subject = strSub;
                msg.Body = strBody;
                SmtpMail.SmtpServer = "relay.hamaracloud.com";
                SmtpMail.Send(msg);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }


}
