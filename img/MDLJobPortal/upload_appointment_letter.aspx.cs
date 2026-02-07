using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using ServiceProvider;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using Com.MDL.Services;


public partial class MDLJobPortal2016_upload_appointment_letter : JobPortalUserSession
{
    jobportal objdal = new jobportal();
    IJob_User obj_JobUser = new Job_User();
    IJob_Admin objJob = new Job_Admin();
    string flagPEME = "";
    string flagPoliceVe = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["Login_id"] != null)
            {

            }
            else
            {
                Response.Redirect("logout.aspx", false);
                return;
            }
            if (Request.QueryString["id"] != null && Request.QueryString["reg_id"] != null)
            {

                string Where = "  Where  ";
                Where += "  (tbl_Job_Applicants.UserSignedAppointment_Letter IS NULL OR tbl_Job_Applicants.UserSignedAppointment_Letter = '') and (tbl_Job_Applicants.UploadDateA_L IS NULL OR tbl_Job_Applicants.UploadDateA_L = '')  ";
                Where += " and tbl_post_job.IsPosted='Y' and tbl_Job_Applicants.Id='" + objdal.Decode(Request.QueryString["id"]) + "'  ";
                Where += " and tbl_Job_Applicants.reg_Id='" + objdal.Decode(Request.QueryString["reg_Id"]) + "'  ";
                DataSet ds = objJob.GetApplicantFeesDetails(Where);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    lblJobTitle.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                }
                else
                {
                    Response.Redirect("Dashboard.aspx", false);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            object[] insertdata = new object[7];
            insertdata[0] = objdal.Decode(Request.QueryString["reg_id"].ToString());
            insertdata[1] = objdal.Decode(Request.QueryString["id"]);
            insertdata[2] = InsertSignedAppointmentLetter();
            if (flagPEME == "true")
            {
                return;
            }
            insertdata[3] = IpAddress();
            insertdata[4] = objdal.DateConvert(txt_Tentative_Joining_Date.Text.ToString());
            string succcess = obj_JobUser.Insert_SignedAppointmentLetter(insertdata);
            if (succcess == "1")
            {
                Response.Redirect("Dashboard.aspx", false);
            }
            else
            {
                lbl_ErrorMsg.Visible = true;
                lbl_ErrorMsg.Text = "Appointment Letter Not Uploaded";
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public string InsertSignedAppointmentLetter()
    {
        string FileName = "";
        try
        {
            if (!string.IsNullOrEmpty(fuSignedAppointmentLetter.FileName))
            {
                string filepath = Server.MapPath("~/MDLJobPortal/writereaddata/Documents/");
                HttpFileCollection UploadFiles = Request.Files;

                for (int i = 0; i < UploadFiles.Count; i++)
                {
                    if (UploadFiles.GetKey(i).Contains("fuSignedAppointmentLetter"))
                    {
                        HttpPostedFile UserPostedFile = UploadFiles[i];
                        string Extension = Path.GetExtension(UserPostedFile.FileName);

                        if (Extension == ".jpg" || Extension == ".jpeg" || Extension == ".JPG" ||
                            Extension == ".JPEG" || Extension == ".PNG" || Extension == ".png" ||
                            Extension == ".BMP" || Extension == ".bmp" ||
                            Extension == ".pdf" || Extension == ".PDF" ||
                            Extension == ".doc" || Extension == ".DOC" ||
                            Extension == ".docx" || Extension == ".DOCX")
                        {
                            if (UserPostedFile.ContentLength >= 0 && UserPostedFile.ContentLength < 700000)
                            {
                                DateTime dt = DateTime.Now;
                                string date = dt.ToString();
                                date = date.ToString().Replace("/", "");
                                date = date.ToString().Replace(":", "");
                                date = date.ToString().Replace(" ", "");
                                FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
                                UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());

                            }
                            else
                            {
                                flagPEME = "true";
                                lbl_ErrorMsg.Visible = true;
                                lbl_ErrorMsg.Text = "Signed Appointment Letter Size Limit Exceeds 700 KB";
                            }
                        }
                        else
                        {
                            flagPEME = "true";
                            lbl_ErrorMsg.Visible = true;
                            lbl_ErrorMsg.Text = "Please select only jpg, jpeg, bmp, png, gif and pdf file.";
                        }

                    }
                }
            }
            else
            {
                FileName = hfPEME.Value;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FileName;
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

    //private void UpdatePEMENotificationStatus()
    //{
    //    try
    //    {
    //        int i = objdal.ExecNonQuery("UPDATE dbo_mdl.tbl_Job_Applicants SET   Joining_Notification='V' WHERE  reg_Id ='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "' AND Id ='" + objdal.Decode(Request.QueryString["id"]) + "'  AND Status = 'APP' AND Del_Sts = 'N'");
    //    }
    //    catch (Exception ex)
    //    {
    //        showError(ex.ToString());
    //    }
    //}
}