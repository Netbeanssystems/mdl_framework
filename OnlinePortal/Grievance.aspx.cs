using Com.MDL.Services;
using DataProvider;
using iTextSharp.text;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OnlinePortal_Grievance : System.Web.UI.Page
{
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    IOnlinePortal_User obj_user = new OnlinePortal_User();
    Validate objvalid = new Validate();
    jobportal objdal = new jobportal();
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Session["reg_id"] != null)
        {
            if (!IsPostBack)
            {
                BindSubjects();
                BindData();
            }
        }
        else
        {
            Response.Redirect("logout.aspx", false);
            return;
        }
    }

    private void BindData()
    {

        DataSet ds = new DataSet();
        ds = obj_user.GetUserData(Session["reg_id"].ToString());
        if (ds.Tables[0].Rows.Count > 0)
        {
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["primary_email"].ToString()))
            {
                txt_emailId.Text = ds.Tables[0].Rows[0]["primary_email"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["mobile_no"].ToString()))
            {
                txt_mobileNo.Text = ds.Tables[0].Rows[0]["mobile_no"].ToString();

            }
        }
    }

    private void BindSubjects()
    {

        DataSet ds = new DataSet();
        ds = obj_user.GetSubjects();
        if (ds.Tables[0].Rows.Count > 0)
        {
            ddl_subject.Items.Add(new System.Web.UI.WebControls.ListItem("Select", "0"));
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                ddl_subject.Items.Add(new System.Web.UI.WebControls.ListItem(dr["Subject_Name"].ToString(), dr["Subject_Id"].ToString()));
            }
        }
    }

    #region Common functions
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
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
    private void cleardata()
    {
        txt_Details.Text = string.Empty;
        //txt_emailId.Text = string.Empty;
        //txt_mobileNo.Text = string.Empty;
        ddl_subject.ClearSelection();
    }
    #endregion

    #region upload Grievance file
    //private string getfile(FileUpload Filecontrol)
    //{
    //    try
    //    {

    //            string file = "";
    //            string fpath = "";
    //            file = Filecontrol.PostedFile.FileName;
    //            file = Path.GetFileName(file);

    //            if (!string.IsNullOrEmpty(Filecontrol.FileName))
    //            {
    //                var extension = objvalid.GetFileExtType(Filecontrol.FileBytes).ToUpper();

    //                var allowedExtensionsStr = "PDF,JPG,JPEG,PNG";

    //                var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

    //                if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //                {
    //                    if (!file.Equals(""))
    //                    {
    //                        string filename = Path.GetFileNameWithoutExtension(file);
    //                        string extenssion = Path.GetExtension(file);
    //                        DateTime dt = DateTime.Now;
    //                        string fname = dt.ToString().Replace("/", "");
    //                        fname = fname.ToString().Replace(":", "");
    //                        fname = fname.ToString().Replace(" ", "");
    //                        file = fname + filename + extenssion;
    //                        string s_path = Server.MapPath("writereaddata/Grievance/");
    //                        fpath = s_path + file;
    //                        Filecontrol.PostedFile.SaveAs(fpath);
    //                        return file;
    //                    }
    //                    else
    //                    {
    //                        return "";
    //                    }
    //                }
    //                else
    //                {
    //                    return "";
    //                }
    //            }
    //            return "";
    //       // }
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //    return "";
    //}

    private string getfile(FileUpload Filecontrol)
    {
        try
        {
            if (Filecontrol == null || !Filecontrol.HasFile)
                return string.Empty;

            string savePath = Server.MapPath("~/writereaddata/Grievance/");

            // Ensure directory exists
            if (!Directory.Exists(savePath))
                Directory.CreateDirectory(savePath);

            // 🔒 CENTRALIZED SECURE UPLOAD
            string savedFileName = SecureUploadHelper.SaveFile(
                Filecontrol.PostedFile,
                savePath,
                new string[] { ".pdf", ".jpg", ".jpeg", ".png" }, // allowed types
                700 // size limit in KB
            );

            return savedFileName;
        }
        catch (Exception ex)
        {
            // Internal logging
            showError(ex.ToString());

            // User-safe alert
            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "UploadError",
                "alert('Invalid or unsafe file. Upload blocked.');",
                true
            );

            return string.Empty;
        }
    }


    #endregion

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        #region sql injection for Input field
        if (SecureQueryString.IsQueryStringSecure(txt_mobileNo.Text.ToString()) == false)
        {
            Response.Redirect("Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        #endregion

        object[] insertdata = new object[7];

        insertdata[0] = Session["reg_id"].ToString();
        insertdata[1] = ddl_subject.SelectedValue.ToString();
        if (!string.IsNullOrEmpty(txt_mobileNo.Text.ToString()))
        {
            insertdata[2] = txt_mobileNo.Text.ToString();
        }
        else
        {
            insertdata[2] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_emailId.Text.ToString()))
        {
            insertdata[3] = txt_emailId.Text.ToString();
        }
        else
        {
            insertdata[3] = DBNull.Value;
        }
        insertdata[4] = txt_Details.Text.ToString();
        if (FileUpload1.HasFile)
        {
            string fileName = FileUpload1.FileName;  //Akash
            string pattern = @".*\..*\..*"; //Akash, This pattern checks for two or more dots in the filename

            if (!System.Text.RegularExpressions.Regex.IsMatch(fileName, pattern)) //Akash
            {
                var extension = objvalid.GetFileExtType(FileUpload1.FileBytes).ToUpper();

                var allowedExtensionsStr = "PDF,JPG,JPEG,PNG";

                var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

                if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
                {
                    if (FileUpload1.PostedFile.ContentLength < 4096001)
                    {
                        string exxt = System.IO.Path.GetExtension(FileUpload1.PostedFile.FileName);
                        if (exxt != "")
                        {
                            insertdata[5] = getfile(FileUpload1);
                        }
                    }
                    else
                    {
                        lbl_msg.ForeColor = Color.Maroon;
                        lbl_msg.Text = "Uploaded file size exceeds";
                        return;
                    }
                }
                else
                {
                    Response.Write("<script>alert('Please Upload a valid file')</script>");
                    //lbl_msg.ForeColor = Color.Maroon;
                    //lbl_msg.Text = "Please Upload a valid file";
                    return;
                }
            }
        }
        else
        {
            insertdata[5] = DBNull.Value;
        }
        insertdata[6] = IpAddress();
        if (Session["reg_id"] != null)
        {
            string succcess = obj_user.Insert_online_Grievance(insertdata);
            if (succcess != "0")
            {
                string id = succcess.ToString();
                lbl_success.Text = "Grievance is added Successfully.";
                cleardata();
                generate_mail(id);
            }
        }
    }

    #region SendMail
    private void generate_mail(string id)
    {
        try
        {
            object[] getdata = new object[3];
            getdata[0] = "(tbl_Online_user_registration.reg_Id = " + Session["reg_id"].ToString() + ") AND (tbl_Online_Grievance.Grievance_Id=" + id.ToString() + ")";
            DataSet ds = obj_user.GetUserDatawithGrievanceformail(getdata);
            if (ds.Tables[0].Rows.Count > 0)
            {
                string FullName = ds.Tables[0].Rows[0]["salutation"].ToString() + " " + ds.Tables[0].Rows[0]["first_name"].ToString() + " " + ds.Tables[0].Rows[0]["middle_name"].ToString() + " " + ds.Tables[0].Rows[0]["last_name"].ToString();

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["user_email_id"].ToString()))
                {
                    string from = ds.Tables[0].Rows[0]["user_email_id"].ToString();
                    string strbody = "";

                    //string cc = ConfigurationManager.AppSettings["CC"].ToString();
                    //string from = ConfigurationManager.AppSettings["from"].ToString();

                    string cc = "";
                    string to = ConfigurationManager.AppSettings["admin_Online_Portal"].ToString();

                    string subject = "Grievance on " + ds.Tables[0].Rows[0]["Subject_Name"].ToString() + " by ex-employee " + FullName.ToString();
                    strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
                    strbody += "<b>Sir/Madam, </b><br /><br />You are requested to resolve my grievance, which is as below: <strong>";
                    //strbody += "<br><br>Following are the Details ";
                    strbody += "<br><br><tr><td>Details:</tr><tr><td>" + ds.Tables[0].Rows[0]["Grievance_Details"].ToString() + "</td></tr>";
                    strbody += "<br><br>Regards, ";
                    strbody += "<tr><td>" + FullName.ToString() + "</td></tr>";
                    strbody += "<tr><td>" + ds.Tables[0].Rows[0]["user_mob_no"].ToString() + "</td></tr></table>";
                    strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong> </font> </td></tr></table>";
                    objdal.sendMail_Online(to, from, strbody, subject, cc);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion
}