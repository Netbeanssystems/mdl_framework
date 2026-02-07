using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using ServiceProvider;
using System.Net;
using System.Configuration;

public partial class MDLJobPortal_control_SendRemainder : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();
    IJob_User objuser = new Job_User();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["User_id"] == null)
            {
                Response.Redirect("logout.aspx", false);
            }
            if (!IsPostBack)
            {
                BindData();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    private void BindData()
    {
        try
        {
            DataSet dsJobList = objAdmin.GetJobListByIsExecutive(rbtnCatgory.SelectedValue.ToString());
            if (dsJobList.Tables[0].Rows.Count > 0)
            {
                ddlJobList.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dsJobList.Tables[0].Rows)
                {
                    ddlJobList.Items.Add(new ListItem(dr["Job_title"].ToString(), dr["Id"].ToString()));
                }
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
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {

            DataSet ds = objAdmin.GetApplicantFeesDetails(bind_Grid_search());
            if (ds.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    string body = "";
                    string candidate_name = "";
                    string Person_With_Disability = ds.Tables[0].Rows[i]["Person_With_Disability"].ToString();
                    string ISPaymentApplicable = Category_relaxationUser(ds.Tables[0].Rows[i]["Id"].ToString(), ds.Tables[0].Rows[i]["reg_Id"].ToString());

                    if (Person_With_Disability == "Y" || ISPaymentApplicable == "N")
                    {
                        DataSet dsEmailData = objAdmin.GetemailFormatByID(8);
                        if (dsEmailData.Tables[0].Rows.Count > 0)
                        {
                            body = WebUtility.HtmlDecode(dsEmailData.Tables[0].Rows[0]["Email_body"].ToString());
                        }
                    }
                    else
                    {
                        DataSet dsEmailData = objAdmin.GetemailFormatByID(7);
                        if (dsEmailData.Tables[0].Rows.Count > 0)
                        {
                            body = WebUtility.HtmlDecode(dsEmailData.Tables[0].Rows[0]["Email_body"].ToString());
                        }
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["first_name"].ToString()))
                    {
                        candidate_name = ds.Tables[0].Rows[i]["salutation"].ToString() + " " + ds.Tables[0].Rows[i]["first_name"].ToString() + " " + ds.Tables[0].Rows[i]["middle_name"].ToString() + " " + ds.Tables[0].Rows[i]["last_name"].ToString();
                    }

                    body = body.Replace("@USERNAMECOMESHERE@", candidate_name);
                    body = body.Replace("@JOBTITLE@", ds.Tables[0].Rows[i]["Job_title"].ToString());
                    body = body.Replace("@ADVERTISEMENTNO@", ds.Tables[0].Rows[i]["Advertisement_no"].ToString());
                    body = body.Replace("@LASTDATEAPPLY@", ds.Tables[0].Rows[i]["Last_date_apply2"].ToString());

                    string to = ds.Tables[0].Rows[i]["primary_email"].ToString().Trim();
                    string strfrm = ConfigurationManager.AppSettings["from"].ToString();
                    string subject = "Online Application submission status for the post of " + ds.Tables[0].Rows[i]["Job_title"].ToString() + " in MDL";
                    string strcc = "";
                    objdal.sendMail(to, strfrm, body, subject, strcc);
                }

                lblMessage.Text = "Remainder mail sent successfully ";
                lblMessage.Visible = true;
            }
            else
            {
                lblMessage.Text = "No Record found ";
                lblMessage.Visible = true;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void checkMemberSession()
    {
        try
        {
            if (Session["User_id"] == null)
            {
                Response.Redirect("logout.aspx", false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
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

    protected void rbtnCatgory_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BindData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public string bind_Grid_search()
    {
        string where = " Where ";
        try
        {
            where += " dbo_mdl.tbl_post_job.Id=" + ddlJobList.SelectedValue.ToString() + " and tbl_Job_Applicants.Status = 'APP' and tbl_Job_Applicants.Del_Sts = 'N' and ";
            where += " tbl_Job_Applicants.IsAccepted='N' and tbl_Job_Applicants.IsCompleted !='C' ";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }


    #region IS Payment Applicable
    public string Category_relaxationUser(string JobID, string reg_id)
    {
        string FeesAmount = "N";
        try
        {
            DataSet ds = objuser.GetjobpostdatabyId(JobID);
            DataSet ds_User = objuser.GetUserInfo_byRegId(reg_id);
            string[] get_post_id;
            get_post_id = (ds.Tables[0].Rows[0]["post_only_for"].ToString()).Split(',');


            #region general
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "general")
                    {
                        if (ds.Tables[0].Rows[0]["General_fees"].ToString() == null || ds.Tables[0].Rows[0]["General_fees"].ToString() == "" || ds.Tables[0].Rows[0]["General_fees"].ToString() == "0")
                        {
                            FeesAmount = "N";
                        }
                        else
                        {
                            if (ds_User.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y" && (ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "HH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "OH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "VH"))
                            {
                                FeesAmount = "N";
                            }
                            else
                            {
                                FeesAmount = ds.Tables[0].Rows[0]["General_fees"].ToString();
                            }
                        }
                    }
                }
            }
            #endregion

            #region OBC
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "obc")
                    {
                        if (ds.Tables[0].Rows[0]["Obc_fees"].ToString() == null || ds.Tables[0].Rows[0]["Obc_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Obc_fees"].ToString() == "0")
                        {
                            FeesAmount = "N";
                        }
                        else
                        {
                            if (ds_User.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y" && (ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "HH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "OH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "VH"))
                            {
                                FeesAmount = "N";
                            }
                            else
                            {
                                FeesAmount = ds.Tables[0].Rows[0]["Obc_fees"].ToString();
                            }
                        }
                    }

                }
            }
            #endregion

            #region SC
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "sc")
                    {
                        if (ds.Tables[0].Rows[0]["Sc_fees"].ToString() == null || ds.Tables[0].Rows[0]["Sc_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Sc_fees"].ToString() == "0")
                        {
                            FeesAmount = "N";
                        }
                        else
                        {
                            FeesAmount = ds.Tables[0].Rows[0]["Sc_fees"].ToString();
                        }
                    }

                }
            }
            #endregion

            #region ST
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "st")
                    {
                        if (ds.Tables[0].Rows[0]["St_fees"].ToString() == null || ds.Tables[0].Rows[0]["St_fees"].ToString() == "" || ds.Tables[0].Rows[0]["St_fees"].ToString() == "0")
                        {
                            FeesAmount = "N";
                        }
                        else
                        {
                            FeesAmount = ds.Tables[0].Rows[0]["St_fees"].ToString();
                        }
                    }

                }
            }
            #endregion

            #region Exserviceman

            if (ds_User.Tables[0].Rows[0]["ex_Servicemen"].ToString() == "Y")
            {
                if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
                {

                    for (int i = 0; i < get_post_id.Length; i++)
                    {
                        if (get_post_id[i] == "Ex-serviceman")
                        {
                            if (ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString() == null || ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString() == "0")
                            {
                                FeesAmount = "N";
                            }
                            else
                            {
                                FeesAmount = ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString();
                            }
                        }
                    }
                }
            }

            #endregion

            #region MDL Empolyee

            if (ds_User.Tables[0].Rows[0]["Is_MDL_Employee"].ToString() == "Y")
            {
                if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
                {

                    for (int i = 0; i < get_post_id.Length; i++)
                    {
                        if (get_post_id[i] == "mdl")
                        {
                            if (ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == null || ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == "0")
                            {
                                FeesAmount = "N";
                            }
                            else
                            {
                                FeesAmount = ds.Tables[0].Rows[0]["Mdl_fees"].ToString();
                            }
                        }
                    }
                }
            }
            #endregion

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FeesAmount;
    }
    #endregion
}