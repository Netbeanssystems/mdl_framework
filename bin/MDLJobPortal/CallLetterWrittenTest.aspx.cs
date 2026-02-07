using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.IO;
using ServiceProvider;
using System.Text;
using System.Web;
using System.Globalization;
using System.Web.UI.HtmlControls;
using System.Linq;

public partial class MDLJobPortal2016_CallLetterWrittenTest : JobPortalUserSession
{
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();
    DataTable ds = new DataTable();
    IJob_User obj_JobUser = new Job_User();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            object[] insertdata = new object[5];
            insertdata[0] = objdal.Decode(Request.QueryString["reg_id"].ToString());
            insertdata[1] = objdal.Decode(Request.QueryString["id"].ToString());
            DataSet ds_Callletter = obj_JobUser.GetUserData_by_Regid_AND_JobId(insertdata);
            if (ds_Callletter.Tables[0].Rows.Count > 0)
            {

                if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Advertisement_no"].ToString().Trim()))
                {
                    lblAdvertisement_no.Text = ds_Callletter.Tables[0].Rows[0]["Advertisement_no"].ToString().Trim();
                }
                if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Job_title"].ToString().Trim()))
                {
                    lbl_job_post.Text = ds_Callletter.Tables[0].Rows[0]["Job_title"].ToString().Trim();
                }
                if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["first_name"].ToString().Trim()))
                {
                    string salutation = ds_Callletter.Tables[0].Rows[0]["salutation"].ToString().Trim();
                    string first_name = ds_Callletter.Tables[0].Rows[0]["first_name"].ToString().Trim();
                    string middle_name = ds_Callletter.Tables[0].Rows[0]["middle_name"].ToString().Trim();
                    string last_name = ds_Callletter.Tables[0].Rows[0]["last_name"].ToString().Trim();
                    string Candidate_full_name = salutation + " " + first_name + " " + middle_name + " " + last_name;

                    lbl_Candidate_full_name.Text = lbl_candidate_full_name_1.Text = Candidate_full_name;
                    lbl_Candidate_full_name.Visible = true;

                }
                else
                {
                    lbl_Candidate_full_name.Text = "NA";

                }
                if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Line1"].ToString().Trim()))
                {
                    string city = ds_Callletter.Tables[0].Rows[0]["city"].ToString();
                    string Line1 = ds_Callletter.Tables[0].Rows[0]["Line1"].ToString();
                    string Line2 = ds_Callletter.Tables[0].Rows[0]["Line2"].ToString();
                    string Line3 = ds_Callletter.Tables[0].Rows[0]["Line3"].ToString();
                    string State = ds_Callletter.Tables[0].Rows[0]["State"].ToString();
                    string Pin_Code = ds_Callletter.Tables[0].Rows[0]["Pin_Code"].ToString();
                    lblCandidateAddress1.Text = Line1;
                    lblCandidateAddress2.Text = Line2;
                    if (!string.IsNullOrEmpty(Line3.ToString()))
                    {
                        lblCandidateAddress3.Text = Line3;
                        lblCandidateAddress4.Text = city + " " + State + " " + Pin_Code;
                    }
                    else
                    {
                        lblCandidateAddress3.Text = city + " " + State + " " + Pin_Code;
                    }
                   
                }
                else
                {
                    lblCandidateAddress1.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Category"].ToString().Trim()))
                {
                    lbl_category_1.Text = ds_Callletter.Tables[0].Rows[0]["Category"].ToString().Trim();
                }
                else
                {
                    lbl_category_1.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["wt_time"].ToString().Trim()))
                {
                    lbl_reporting_time_1.Text = ds_Callletter.Tables[0].Rows[0]["wt_time"].ToString().Trim();
                }
                else
                {
                    lbl_reporting_time_1.Text = "NA";
                }
                //added
                if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["login_id"].ToString().Trim()))
                {
                    lbl_loginid_1.Text = ds_Callletter.Tables[0].Rows[0]["login_id"].ToString().Trim();
                }
                else
                {
                    lbl_loginid_1.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["password"].ToString().Trim()))
                {
                    lbl_password_1.Text = ds_Callletter.Tables[0].Rows[0]["password"].ToString().Trim();
                }
                else
                {
                    lbl_password_1.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Job_reg_No"].ToString().Trim()))
                {
                    lblJob_reg_No.Text = ds_Callletter.Tables[0].Rows[0]["Job_reg_No"].ToString().Trim();
                }
                else
                {
                    lblJob_reg_No.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["roll_no"].ToString().Trim()))
                {
                    lbl_roll_no_1.Text = lbl_roll_no.Text = ds_Callletter.Tables[0].Rows[0]["roll_no"].ToString().Trim();
                }
                else
                {
                    lbl_roll_no_1.Text = lbl_roll_no.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["wt_street1"].ToString().Trim()))
                {

                    //lbl_venue_code.Text = ds_Callletter.Tables[0].Rows[0]["wt_venue"].ToString();
                    lbl_venue_code.Text = "NA";
                    string EXAMINATIONAddress = "";
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["wt_City"].ToString().Trim()))
                    {
                        EXAMINATIONAddress += ds_Callletter.Tables[0].Rows[0]["wt_City"].ToString() + ",";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["wt_venue"].ToString().Trim()))
                    {
                        EXAMINATIONAddress += ds_Callletter.Tables[0].Rows[0]["wt_venue"].ToString() + ",<br/>";
                    }

                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["wt_street1"].ToString().Trim()))
                    {
                        EXAMINATIONAddress += ds_Callletter.Tables[0].Rows[0]["wt_street1"].ToString() + ", <br/>";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["wt_street2"].ToString().Trim()))
                    {
                        EXAMINATIONAddress += ds_Callletter.Tables[0].Rows[0]["wt_street2"].ToString() + ",";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["wt_street3"].ToString().Trim()))
                    {
                        EXAMINATIONAddress += ds_Callletter.Tables[0].Rows[0]["wt_street3"].ToString() + ",<br/>";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["wt_street4"].ToString().Trim()))
                    {
                        EXAMINATIONAddress += ds_Callletter.Tables[0].Rows[0]["wt_street4"].ToString() + ",";
                    }

                    EXAMINATIONAddress = EXAMINATIONAddress.TrimEnd(',');
                    lblEXAMINATIONAddress.Text = EXAMINATIONAddress;
                }
                if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["wt_date"].ToString().Trim()))
                {
                    lbl_dt_call.Text = ds_Callletter.Tables[0].Rows[0]["wt_date"].ToString().Trim();
                    lbl_date_written_test_1.Text = lbl_CallLetterDate.Text=ds_Callletter.Tables[0].Rows[0]["wt_date"].ToString().Trim();
                    //lbl_CallLetterDate.Text = DateTime.Today.ToString("dd-MM-yyyy");
                }
                if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Advertisement_no"].ToString().Trim()))
                {
                    lbl_advt_no_1.Text = lbl_advt_no.Text = ds_Callletter.Tables[0].Rows[0]["Advertisement_no"].ToString();
                }
                if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["salutation"].ToString().Trim()))
                {
                    lbl_advt_no_1.Text = lbl_advt_no.Text = ds_Callletter.Tables[0].Rows[0]["salutation"].ToString();
                }
                //
                if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["photo_name"].ToString().Trim()))
                {
                    string path = Server.MapPath("~/MDLJobPortal/writereaddata/Photo/") + ds_Callletter.Tables[0].Rows[0]["photo_name"].ToString();
                    if (File.Exists(path))
                    {
                        img_Photo.Src = "~/MDLJobPortal/writereaddata/Photo/" + ds_Callletter.Tables[0].Rows[0]["photo_name"].ToString();
                    }
                    else
                    {
                        img_Photo.Src = "~/MDLJobPortal/writereaddata/Photo/no_photo_icon_big.gif";
                    }
                }
                else
                {
                    img_Photo.Src = "~/MDLJobPortal/writereaddata/Photo/no_photo_icon_big.gif";
                }
                //
            }

        }
    }
}