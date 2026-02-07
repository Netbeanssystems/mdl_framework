using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;

public partial class control_reject_remark : JobPortalAdminSession
{
    biztbl_job_apply obj_job_apply = new biztbl_job_apply();
    biztbl_Reject_Remark obj_reject_remark = new biztbl_Reject_Remark();
    biztbl_Candidate_Audit_Trail obj_canaudit = new biztbl_Candidate_Audit_Trail();
    jobportal objdal = new jobportal();
    DataTable dt;

    protected void Page_Load(object sender, EventArgs e)
    {
        //New code start
        if (Session["User_id"] == null)
        {
            Response.Redirect("login.aspx", false);
        }
        //New code end


        if (Request.QueryString["id"] != null)
        {
            if (!IsPostBack)
            {
                loaddata();                
            }
        }
        else
        {
            Response.Redirect("response_details.aspx", false);
        }
    }

    private void Get_remark()
    {
        try
        {
            obj_reject_remark.Searchtbl_reject_remark_add_job();
            ddl_reject_remark.DataSource = obj_reject_remark.Dstbl_reject_remark.Tables[0];
                ddl_reject_remark.DataTextField = "Remark";
                ddl_reject_remark.DataValueField = "Id";
                ddl_reject_remark.DataBind();
                ddl_reject_remark.Items.Insert(0, new ListItem("Select", "0"));
            
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


    private void loaddata()
    {
        try
        {
            string Candidate_full_name = "";
            string Can_DOB = "";
            obj_job_apply.Id = objdal.Decode(Request.QueryString["id"].ToString());
            obj_job_apply.Searchtbl_job_applyByID_wo_date();
            if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["IsReject"].ToString()))
                {
                    if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["IsReject"].ToString() == "Y")
                    {
                        if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Why_reject"].ToString()))
                        {
                            btn_submit.Text = "Accept";
                            ddl_reject_remark.Visible = true;
                            Get_remark();
                            string a = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Why_reject"].ToString();
                            ddl_reject_remark.SelectedValue = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Why_reject"].ToString();

                            //New code start
                            if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Reject_Remark"].ToString()))
                                txt_reject.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Reject_Remark"].ToString();

                            txt_acccept.Text = string.Empty;
                            //New code end
                        }
                    }
                    if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["IsReject"].ToString()))
                    {
                        if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["IsReject"].ToString() == "N")
                        {
                            if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Why_accept"].ToString()))
                            {

                                btn_submit.Text = "Reject";
                                ddl_reject_remark.Visible = true;
                                txt_acccept.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Why_accept"].ToString();

                                //New code
                                txt_reject.Text = string.Empty;
                            }
                        }
                    }
                     
                }
                if (btn_submit.Text.Equals("Accept"))
                {
                    ddl_reject_remark.SelectedValue = ddl_reject_remark.SelectedValue;
                    txt_acccept.ReadOnly = false;
                    //New code
                    txt_reject.ReadOnly = true;
                    ddl_reject_remark.Enabled = false;

                }
                else if (btn_submit.Text.Equals("Reject"))
                {
                    Get_remark();
                    txt_acccept.ReadOnly = true;
                    //New code
                    txt_reject.ReadOnly = false;
                    ddl_reject_remark.Enabled = true;
                }

                if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Candidate_full_name"].ToString()))
                {
                    Candidate_full_name = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Candidate_full_name"].ToString();
                }

                if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Candidatedob"].ToString()))
                {
                    Can_DOB = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Candidatedob"].ToString();
                }
            }
            else
            {
                lbl_message.ForeColor = Color.Maroon;
                lbl_message.Text = "Email validation is not done yet.";
                lbl_message.Visible = true;
            }

            obj_job_apply.Candidate_full_name = Candidate_full_name;
            obj_job_apply.Candidate_DOB = Can_DOB;
            obj_job_apply.Search_tbljobapply_candidate_reapplying();
            if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows.Count > 1)
            {
                dt = obj_job_apply.Dstbl_job_apply.Tables[0];
                gd_search_list.DataSource = dt.DefaultView;
                gd_search_list.DataBind();
                gd_search_list.Visible = true;
                Panel1.Visible = true;
            }
            else
            {
                Panel1.Visible = false;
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
            if (btn_submit.Text.Equals("Reject"))
            {
                //New code start
                if (txt_reject.Text == "")
                {
                    lbl_message.ForeColor = Color.Maroon;
                    lbl_message.Text = "Enter Reject remark.";
                    lbl_message.Visible = true;
                    return;
                }
                //New code end.

                obj_job_apply.Id = objdal.Decode(Request.QueryString["id"].ToString());
                obj_job_apply.IsReject = 'Y';
                obj_job_apply.Why_reject = ddl_reject_remark.SelectedValue.ToString();

                //New code start
                obj_job_apply.Reject_Remark = txt_reject.Text.Trim().ToString();
                //New code end

                obj_job_apply.Updatetbl_job_apply_reject_candidate();
                if (obj_job_apply.Success == 1)
                {
                    //New code start
                    obj_canaudit.Can_id = objdal.Decode(Request.QueryString["id"].ToString());
                    obj_canaudit.User_id = Session["User_id"].ToString();
                    obj_canaudit.Action = "Add Rejection Remark.";
                    obj_canaudit.Inserttbl_Candidate_Audit_Trail();
                    //New code end


                    btn_submit.Text = "Accept";
                    loaddata();
                    lbl_message.Text = "Rejection remark added successfully.";
                    
                }
            }
            else
            {
                if (txt_acccept.Text == "")
                {
                    lbl_message.ForeColor = Color.Maroon;
                    lbl_message.Text = "Enter Acceptance remark.";
                    lbl_message.Visible = true;
                    return;
                }
                obj_job_apply.Id = objdal.Decode(Request.QueryString["id"].ToString());
                obj_job_apply.IsReject = 'N';
                obj_job_apply.Why_accept = txt_acccept.Text.ToString();
                obj_job_apply.Updatetbl_job_apply_Accept_candidate();
                if (obj_job_apply.Success == 1)
                {
                    //New code start
                    obj_canaudit.Can_id = objdal.Decode(Request.QueryString["id"].ToString());
                    obj_canaudit.User_id = Session["User_id"].ToString();
                    obj_canaudit.Action = "Add Acceptance Remark.";
                    obj_canaudit.Inserttbl_Candidate_Audit_Trail();
                    //New code end


                    btn_submit.Text = "Reject";
                    loaddata();
                    lbl_message.Text = "Acceptance remark added successfully.";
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
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }
    protected void gd_search_list_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {

            if (e.CommandName.Equals("View"))
            {
                int id = Convert.ToInt32(e.CommandArgument.ToString());
                Response.Redirect("Application_print.aspx?id=" + objdal.Encode(id.ToString()), "_blank", "menubar = 0, scrollbars = 1 ");

            }            
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

}
