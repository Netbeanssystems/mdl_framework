using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Configuration;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Web.UI.WebControls;
using DataProvider;

public partial class OnlinePortal_Control_Last_Month_Salary_Add : System.Web.UI.Page
{
    IOnline_AdminLogin objAdmin = new Online_AdminLogin();
    jobportal objdal = new jobportal();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

            if (!IsPostBack)
            {

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
    public string IpAddress()
    {
        string strIpAddress;
        strIpAddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        if (strIpAddress == null)
        {
            strIpAddress = Request.ServerVariables["REMOTE_ADDR"];

        }
        return strIpAddress;
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }
    protected void btn_upload_Click(object sender, EventArgs e)
    {
        try
        {
            HttpFileCollection fileCollection = Request.Files;
            for (int i = 0; i < fileCollection.Count; i++)
            {
                HttpPostedFile uploadfile = fileCollection[i];
                string fileName = Path.GetFileName(uploadfile.FileName);
                if (uploadfile.ContentLength > 0)
                {
                    if (fileName.ToLower().Contains(".pdf"))
                    {
                        string employeeID = fileName.ToLower().Replace(".pdf", "");
                        string pathString = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["Last_Month_Salary"].ToString()) + fileName;
                        string CheckIfExist = "  SELECT * FROM [dbo_mdl].[tbl_Online_Last_Month_Salary_File_Details] where Employee_id='" + employeeID + "' ";
                        DataSet result = DAL.ExecDataSet(CheckIfExist);

                        if (result.Tables[0].Rows.Count > 0)
                        {
                            File.Delete(pathString);
                            string s_queryDelete = " Delete from [dbo_mdl].[tbl_Online_Last_Month_Salary_File_Details] where Employee_id='" + employeeID + "' ";
                            DAL.ExecNonQuery(s_queryDelete);
                        }

                        string s_query = " insert into [dbo_mdl].[tbl_Online_Last_Month_Salary_File_Details](Employee_id,Salary_File_Name,Added_Ip) values ('" + employeeID + "', '" + fileName + "', '" + IpAddress() + "') ";
                        DAL.ExecNonQuery(s_query);
                        uploadfile.SaveAs(pathString);
                    }

                }
            }
            string strmsg = "File Saved Successfully";
            lblmsg1.ForeColor = System.Drawing.Color.Green;
            lblmsg1.Text = strmsg;
            lblmsg1.Visible = true;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

}