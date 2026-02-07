using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.IO;
using ServiceProvider;

public partial class MDLJobPortal2016_control_NE_Job_Preview : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    biztbl_degree obj_degree = new biztbl_degree();
    biztbl_specialization obj_spec = new biztbl_specialization();
    biztbl_pay_scale obj_payscale = new biztbl_pay_scale();
    biztbl_grade obj_grade = new biztbl_grade();
    biztbl_post_job obj_jobpost = new biztbl_post_job();
    biztbl_Job_Audit_Trail obj_jobaudit = new biztbl_Job_Audit_Trail();
    biztbl_test_center obj_test_center = new biztbl_test_center();
    IJob_Admin objJob = new Job_Admin();
    string resume = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");

            if (Session["User_id"] == null)
            {
                Response.Redirect("login.aspx", false);
            }
            if (!IsPostBack)
            {
                if (Session["User_id"] == null)
                {
                    Response.Redirect("login.aspx", false);
                }
                else
                {
                    BindData();
                    BindDataDynamic();
                    laodDocumentlist();
                    loaddata();
                    loadDivisions();
                    loadTestCenter();
                    Get_grade();
                    Get_pay_scale();
                    //
                    BindApprentice_Trade();

                    ddl_pay_scale.Items.Insert(0, new ListItem("Select", "0"));
                    ddl_grade.Items.Insert(0, new ListItem("Select", "0"));
                    txt_last_date_apply.Attributes.Add("ReadOnly", "ReadOnly");
                    txt_job_post_date.Attributes.Add("ReadOnly", "ReadOnly");
                    txt_date_interview.Attributes.Add("ReadOnly", "ReadOnly");
                    txt_age_limit_on.Attributes.Add("ReadOnly", "ReadOnly");
                    if (Request.QueryString["id"] != null)
                    {
                        string id = objdal.Decode(Request.QueryString["id"]);
                        string pagename = objdal.Decode(Request.QueryString["pagetitle"]);
                        if (pagename == "JobStatistics")
                        {
                            hf_chk.Value = pagename;
                            ChangeControlStatus(false);
                            FileUpload1.Enabled = false;
                            btn_Submit.Visible = false;
                            lbl_msg.ForeColor = Color.Maroon;
                            lbl_msg.Text = "For infrormation Only".ToUpper();
                            lbl_msg.Font.Bold = true;
                            lbl_msg.Visible = true;
                            showdata(id);
                        }
                        else if (pagename == "jobpostlist")
                        {
                            showdata(id);
                        }
                        else
                        {
                            showdata(id);
                        }
                    }

                    BindGridviewCheck();
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void laodDocumentlist()
    {
        try
        {
            DataSet ds = objJob.GetApprovedDocuments();
            gvDocuments.DataSource = ds;
            gvDocuments.DataBind();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void loadDivisions()
    {
        try
        {
            DataSet ds = objJob.GetDivisions();
            gvDivision.DataSource = ds;
            gvDivision.DataBind();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void loadTestCenter()
    {
        try
        {
            obj_test_center.Searchtbl_test_center();
            if (obj_test_center.Dstbl_test_center.Tables[0].Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                dt = obj_test_center.Dstbl_test_center.Tables[0];
                dt.DefaultView.RowFilter = "city_sts='APP'";
                gv_test_center.DataSource = dt.DefaultView;
                gv_test_center.DataBind();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void Get_grade()
    {
        try
        {
            obj_grade.Searchtbl_grade_add_job();
            if (obj_grade.Dstbl_grade.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in obj_grade.Dstbl_grade.Tables[0].Rows)
                {
                    ddl_grade.Items.Add(new ListItem(dr["Grade_name"].ToString(), dr["Id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void Get_pay_scale()
    {
        try
        {
            if (ddl_grade.SelectedValue != "")
            {
                obj_payscale.Grade_id = ddl_grade.SelectedValue;
                obj_payscale.Searchtbl_pay_scaleByID();
                if (obj_payscale.Dstbl_pay_scale.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in obj_payscale.Dstbl_pay_scale.Tables[0].Rows)
                    {
                        ddl_pay_scale.Items.Add(new ListItem(dr["Pay_scale"].ToString(), dr["Id"].ToString()));
                    }
                }
            }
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
            obj_degree.Searchtbl_degree_loadgrid();
            if (obj_degree.Dstbl_degree.Tables[0].Rows.Count > 0)
            {
                DataTable dt = new DataTable();
                dt = obj_degree.Dstbl_degree.Tables[0];
                dt.DefaultView.RowFilter = "Degree_sts='APP'";
                gv_job.DataSource = dt.DefaultView;
                gv_job.DataBind();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void gv_job_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowIndex < 0)
                return;
            Label lbl_degree_id = (Label)e.Row.FindControl("lbl_degree_id");
            CheckBoxList chklist_spec = (CheckBoxList)e.Row.FindControl("chklist_spec");
            CheckBox chkbox = (CheckBox)e.Row.FindControl("chk_degree");
            obj_spec.Degree_id = lbl_degree_id.Text;
            obj_spec.Searchtbl_specializationByID_degree();
            DataTable dt = new DataTable();
            dt = obj_spec.Dstbl_specialization.Tables[0];
            dt.DefaultView.RowFilter = "Specialization_sts='APP'";
            chklist_spec.DataSource = dt.DefaultView;
            chklist_spec.DataTextField = "Specialization_name";
            chklist_spec.DataValueField = "Id";
            chklist_spec.DataBind();

            //DropDownList ddlMode = (DropDownList)e.Row.FindControl("ddlMode");
            //if (ddlMode != null)
            //{
            //    ddlMode.Items.Add(new ListItem("Select", "0"));
            //    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            //    {
            //        ddlMode.Items.Add(new ListItem(ds.Tables[0].Rows[i]["Mode"].ToString(), ds.Tables[0].Rows[i]["Id"].ToString()));
            //    }
            //}

            DataSet ds = objJob.GetEducationMode();
            CheckBoxList chklist_Mode = (CheckBoxList)e.Row.FindControl("chklist_Mode");
            chklist_Mode.DataSource = ds;
            chklist_Mode.DataTextField = "Mode";
            chklist_Mode.DataValueField = "Id";
            chklist_Mode.DataBind();

            DataSet dsGetMode = objJob.GetModeByDegreeAndJobId(objdal.Decode(Request.QueryString["id"]).ToString(), lbl_degree_id.Text.ToString());

            string chklist = dsGetMode.Tables[0].Rows[0]["mode"].ToString();
            string[] chklistids = chklist.Split(',');
            for (int i = 0; i < chklistids.Length; i++)
            {
                foreach (ListItem li in chklist_Mode.Items)
                {
                    if (li.Value == chklistids[i].ToString())
                    {
                        li.Selected = true;
                    }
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

    private void ClearControl(Control control)
    {
        try
        {
            var textbox = control as TextBox;
            if (textbox != null)
                textbox.Text = string.Empty;

            foreach (Control childControl in control.Controls)
            {
                ClearControl(childControl);
            }
            foreach (GridViewRow gr in gv_job.Rows)
            {

                CheckBox chk = (CheckBox)gr.FindControl("chk_degree");
                chk.Checked = false;
                CheckBoxList chklist = (CheckBoxList)gr.FindControl("chklist_spec");
                chklist.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                string user_id = Session["User_id"].ToString();
                string job_id = objdal.Decode(Request.QueryString["id"]);

                obj_jobaudit.Job_id = job_id;
                obj_jobaudit.User_id = user_id;
                obj_jobaudit.Action = "Post Job";
                obj_jobaudit.Inserttbl_Job_Audit_Trail();

                lbl_msg.ForeColor = Color.Green;
                lbl_msg.Text = "Job Posted Successfully";
                //btnEdit.Visible = false;
                //btn_Submit.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void chk_degree_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkDegree = (CheckBox)sender;
        if (chkDegree.Checked)
        {
            GridViewRow gr = (GridViewRow)((CheckBox)sender).Parent.Parent;
            CheckBoxList chklist_spec = (CheckBoxList)gv_job.Rows[gr.RowIndex].FindControl("chklist_spec");
            chklist_spec.Visible = true;
            GridViewRow gr1 = (GridViewRow)((CheckBox)sender).Parent.Parent;
            Label txt_per = (Label)gv_job.Rows[gr.RowIndex].FindControl("txt_percentage_min");
            txt_per.Visible = true;

            Label txt_degree_duration = (Label)gv_job.Rows[gr.RowIndex].FindControl("txt_degree_duration");
            CheckBoxList chklist_Mode = (CheckBoxList)gv_job.Rows[gr.RowIndex].FindControl("chklist_Mode");
            CheckBox chkExp = (CheckBox)gv_job.Rows[gr.RowIndex].FindControl("chkExp");

            chkExp.Visible = true;
            chklist_Mode.Visible = true;
            txt_degree_duration.Visible = true;

        }
        else
        {
            GridViewRow gr = (GridViewRow)((CheckBox)sender).Parent.Parent;
            CheckBoxList chklist_spec = (CheckBoxList)gv_job.Rows[gr.RowIndex].FindControl("chklist_spec");
            chklist_spec.Visible = false;
            GridViewRow gr1 = (GridViewRow)((CheckBox)sender).Parent.Parent;
            Label txt_per = (Label)gv_job.Rows[gr.RowIndex].FindControl("txt_percentage_min");
            txt_per.Visible = false;

            Label txt_degree_duration = (Label)gv_job.Rows[gr.RowIndex].FindControl("txt_degree_duration");
            CheckBoxList chklist_Mode = (CheckBoxList)gv_job.Rows[gr.RowIndex].FindControl("chklist_Mode");
            CheckBox chkExp = (CheckBox)gv_job.Rows[gr.RowIndex].FindControl("chkExp");

            chkExp.Visible = false;
            chklist_Mode.Visible = false;
            txt_degree_duration.Visible = false;

        }
    }

    private string getfile(FileUpload Filecontrol)
    {
        try
        {
            string file = "";
            string fpath = "";
            file = Filecontrol.PostedFile.FileName;
            //Response.Write("<br>file==>" + file.ToString());
            file = Path.GetFileName(file);
            if (!file.Equals(""))
            {
                string filename = Path.GetFileNameWithoutExtension(file);
                string extenssion = Path.GetExtension(file);
                //to prefix the file name with the current date and time...
                DateTime dt = DateTime.Now;
                string fname = dt.ToString().Replace("/", "");
                fname = fname.ToString().Replace(":", "");
                fname = fname.ToString().Replace(" ", "");
                file = fname + filename + extenssion;
                //Storing the uploaded file in tour folder in the project on the server
                string s_path = Server.MapPath("~/writereaddata/");
                fpath = s_path + file;
                //Save file with new file name
                Filecontrol.PostedFile.SaveAs(fpath);
            }
            return file;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return "";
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

    protected void chkduration_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (chkduration.Checked == true)
            {
                txt_duration.Visible = true;
                lbl_duration.Visible = true;
            }
            else
            {
                txt_duration.Visible = false;
                lbl_duration.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void showdata(string id)
    {
        try
        {
            obj_jobpost.Id = id.ToString();
            obj_jobpost.Searchtbl_post_jobByID();
            if (obj_jobpost.Dstbl_post_job.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Is_MDL_Exp_required"].ToString()))
                {
                    if (obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Is_MDL_Exp_required"].ToString() == "Y")
                    {
                        chk_Is_MDL_Exp_required.Checked = true;
                    }
                    else
                    {
                        chk_Is_MDL_Exp_required.Checked = false;
                    }
                }
                else
                {
                    chk_Is_MDL_Exp_required.Checked = false;
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_post_date"].ToString()))
                {
                    txt_job_post_date.Text = Convert.ToDateTime(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_post_date"].ToString()).ToString("dd/MM/yyyy");
                    txt_job_post_date_time.Text = Convert.ToDateTime(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_post_date"].ToString()).ToString("HH:mm");
                }
                else
                {
                    txt_job_post_date.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Last_date_apply"].ToString()))
                {
                    txt_last_date_apply.Text = Convert.ToDateTime(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Last_date_apply"].ToString()).ToString("dd/MM/yyyy");
                    txt_last_date_apply_time.Text = Convert.ToDateTime(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Last_date_apply"].ToString()).ToString("HH:mm");
                }
                else
                {
                    txt_last_date_apply.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Date_of_interview"].ToString()))
                {
                    txt_date_interview.Text = Convert.ToDateTime(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Date_of_interview"].ToString()).ToString("dd/MM/yyyy");
                }
                else
                {
                    txt_date_interview.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Experience_to_be_reckoned_as_on"].ToString()))
                {
                    txtExperience_Reckoned.Text = Convert.ToDateTime(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Experience_to_be_reckoned_as_on"].ToString()).ToString("dd/MM/yyyy");
                }
                else
                {
                    txtExperience_Reckoned.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["UpperAgeAfterRelaxation"].ToString()))
                {
                    txtUpperAgelimit.Text = objdal.DateConvert(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["UpperAgeAfterRelaxation"].ToString()).ToString();
                }
                else
                {
                    txtUpperAgelimit.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Advertisement_no"].ToString()))
                {
                    txt_advertisement_no.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Advertisement_no"].ToString();
                }
                else
                {
                    txt_advertisement_no.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_title"].ToString()))
                {
                    txt_job_title.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_title"].ToString();
                }
                else
                {
                    txt_job_title.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_title_Hindi"].ToString()))
                {
                    txt_job_titleHindi.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_title_Hindi"].ToString();
                }
                else
                {
                    txt_job_titleHindi.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_overview"].ToString()))
                {
                    txt_job_overview.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_overview"].ToString();
                }
                else
                {
                    txt_job_overview.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Age_limit_on"].ToString()))
                {
                    txt_age_limit_on.Text = Convert.ToDateTime(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Age_limit_on"].ToString()).ToString("dd/MM/yyyy");
                }
                else
                {
                    txt_age_limit_on.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Post_age_min"].ToString()))
                {
                    txt_age_min.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Post_age_min"].ToString();
                }
                else
                {
                    txt_age_min.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Post_age_max"].ToString()))
                {
                    txt_age_on.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Post_age_max"].ToString();
                }
                else
                {
                    txt_age_on.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Total_post"].ToString()))
                {
                    txt_total_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Total_post"].ToString();
                }
                else
                {
                    txt_total_post.Text = "";
                }

                //
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ExclusivePwd"].ToString()))
                {
                    if (obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ExclusivePwd"].ToString() == "Y")
                    {
                        chkExclusivePwd.Checked = true;
                        trExclusivelyPwdCategary.Visible = true;
                        if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ExclusivePwdCategary"].ToString()))
                        {

                            string chklist = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ExclusivePwdCategary"].ToString();
                            string[] ExclusivelyPwdCategary = chklist.Split(',');
                            for (int i = 0; i < ExclusivelyPwdCategary.Length; i++)
                            {
                                foreach (ListItem li in chklistExclusivelyPwdCategary.Items)
                                {
                                    if (li.Value == ExclusivelyPwdCategary[i].ToString())
                                    {
                                        li.Selected = true;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        trchkPWd.Visible = false;
                        chkExclusivePwd.Checked = false;
                        trExclusivelyPwdCategary.Visible = false;
                    }

                }
                else
                {
                    trchkPWd.Visible = false;
                    chkExclusivePwd.Checked = false;
                    trExclusivelyPwdCategary.Visible = false;
                }

                //

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["General_post"].ToString()))
                {
                    txt_general_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["General_post"].ToString();
                }
                else
                {
                    txt_general_post.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["General_age_relaxation"].ToString()))
                {
                    txt_general_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["General_age_relaxation"].ToString();
                }
                else
                {
                    txt_general_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["General_fees"].ToString()))
                {
                    txt_general_fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["General_fees"].ToString();
                }
                else
                {
                    txt_general_fees.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Sc_post"].ToString()))
                {
                    txt_sc_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Sc_post"].ToString();
                }
                else
                {
                    txt_sc_post.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Sc_age_relaxation"].ToString()))
                {
                    txt_sc_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Sc_age_relaxation"].ToString();
                }
                else
                {
                    txt_sc_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Sc_fees"].ToString()))
                {
                    txt_sc_fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Sc_fees"].ToString();
                }
                else
                {
                    txt_sc_fees.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Obc_post"].ToString()))
                {
                    txt_obc_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Obc_post"].ToString();
                }
                else
                {
                    txt_obc_post.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Obc_age_relaxation"].ToString()))
                {
                    txt_obc_relaxation.Text = objdal.DateConvert(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Obc_age_relaxation"].ToString());
                }
                else
                {
                    txt_obc_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Obc_fees"].ToString()))
                {
                    txt_obc_fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Obc_fees"].ToString();
                }
                else
                {
                    txt_obc_fees.Text = "";
                }



                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Mdl_post"].ToString()))
                {
                    txt_mdl_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Mdl_post"].ToString();
                }
                else
                {
                    txt_mdl_post.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Mdl_age_relaxation"].ToString()))
                {
                    txt_mdl_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Mdl_age_relaxation"].ToString();
                }
                else
                {
                    txt_mdl_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Mdl_fees"].ToString()))
                {
                    txt_mdl_fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Mdl_fees"].ToString();
                }
                else
                {
                    txt_mdl_fees.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["St_post"].ToString()))
                {
                    txt_st_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["St_post"].ToString();
                }
                else
                {
                    txt_st_post.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["St_age_relaxation"].ToString()))
                {
                    txt_st_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["St_age_relaxation"].ToString();
                }
                else
                {
                    txt_st_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["St_fees"].ToString()))
                {
                    txt_st_fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["St_fees"].ToString();
                }
                else
                {
                    txt_st_fees.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_serviceman_post"].ToString()))
                {
                    txt_Exserviceman_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_serviceman_post"].ToString();
                }
                else
                {
                    txt_Exserviceman_post.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_serviceman_age_relaxation"].ToString()))
                {
                    txt_Exserviceman_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_serviceman_age_relaxation"].ToString();
                }
                else
                {
                    txt_Exserviceman_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString()))
                {
                    txt_Exserviceman_fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString();
                }
                else
                {
                    txt_Exserviceman_fees.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Physical_disability_post"].ToString()))
                {
                    txt_phy_dis_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Physical_disability_post"].ToString();
                }
                else
                {
                    txt_phy_dis_post.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Physical_disability_age_relaxation"].ToString()))
                {
                    txt_phy_dis_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Physical_disability_age_relaxation"].ToString();
                }
                else
                {
                    txt_phy_dis_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Physical_disability_fees"].ToString()))
                {
                    txt_phy_dis_fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Physical_disability_fees"].ToString();
                }
                else
                {
                    txt_phy_dis_fees.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Vh_post"].ToString()))
                {
                    txt_vh.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Vh_post"].ToString();
                }
                else
                {
                    txt_vh.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Hh_post"].ToString()))
                {
                    txt_hh.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Hh_post"].ToString();
                }
                else
                {
                    txt_hh.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Oh_post"].ToString()))
                {
                    txt_oh.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Oh_post"].ToString();
                }
                else
                {
                    txt_oh.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Post_other_information"].ToString()))
                {
                    txt_post_other_info.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Post_other_information"].ToString();
                }
                else
                {
                    txt_post_other_info.Text = "";
                }


                //
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Apprentice_Post"].ToString()))
                {
                    txt_Ex_MDL_Apprentice_Post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Apprentice_Post"].ToString();
                }
                else
                {
                    txt_Ex_MDL_Apprentice_Post.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Apprentice_Age_Relax"].ToString()))
                {
                    txt_Ex_MDL_Apprentice_Age_Relax.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Apprentice_Age_Relax"].ToString();
                }
                else
                {
                    txt_Ex_MDL_Apprentice_Age_Relax.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Apprentice_Fees"].ToString()))
                {
                    txt_Ex_MDL_Apprentice_Fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Apprentice_Fees"].ToString();
                }
                else
                {
                    txt_Ex_MDL_Apprentice_Fees.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Employee_Post"].ToString()))
                {
                    txt_Ex_MDL_Employee_Post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Employee_Post"].ToString();
                }
                else
                {
                    txt_Ex_MDL_Employee_Post.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Employee_Age_Relax"].ToString()))
                {
                    txt_Ex_MDL_Employee_Age_Relax.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Employee_Age_Relax"].ToString();
                }
                else
                {
                    txt_Ex_MDL_Employee_Age_Relax.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Employee_Fees"].ToString()))
                {
                    txt_Ex_MDL_Employee_Fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Ex_MDL_Employee_Fees"].ToString();
                }
                else
                {
                    txt_Ex_MDL_Employee_Fees.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["EWS_category_post"].ToString()))
                {
                    txt_EWS_category_post.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["EWS_category_post"].ToString();
                }
                else
                {
                    txt_EWS_category_post.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["EWS_Category_age_relaxation"].ToString()))
                {
                    txt_EWS_category_Age_Relax.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["EWS_Category_age_relaxation"].ToString();
                }
                else
                {
                    txt_EWS_category_Age_Relax.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["EWS_Category_fees"].ToString()))
                {
                    txt_EWS_category_Age_Fees.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["EWS_Category_fees"].ToString();
                }
                else
                {
                    txt_EWS_category_Age_Fees.Text = "";
                }


                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Vh_age_relaxation"].ToString()))
                {
                    txt_vh_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Vh_age_relaxation"].ToString();
                }
                else
                {
                    txt_vh_relaxation.Text = "";
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Hh_age_relaxation"].ToString()))
                {
                    txt_hh_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Hh_age_relaxation"].ToString();
                }
                else
                {
                    txt_hh_relaxation.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Oh_age_relaxation"].ToString()))
                {
                    txt_oh_relaxation.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Oh_age_relaxation"].ToString();
                }
                else
                {
                    txt_oh_relaxation.Text = "";
                }
                //

                #region Job instructions

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["JobInstructions"].ToString()))
                {
                    txtJobInstructions.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["JobInstructions"].ToString();
                }
                else
                {
                    txtJobInstructions.Text = "";
                }

                #endregion


                #region documents

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Document_Ids"].ToString()))
                {
                    string document_id = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Document_Ids"].ToString();
                    string[] document = document_id.Split(',');
                    for (int index = 0; index < gvDocuments.Rows.Count; index++)
                    {
                        CheckBox selectchk = (CheckBox)gvDocuments.Rows[index].FindControl("selectchk");
                        Label lbl_document_Id = (Label)gvDocuments.Rows[index].FindControl("lbl_document_Id");
                        for (int i = 0; i < document.Length; i++)
                        {
                            if (lbl_document_Id.Text.ToString() == document[i].ToString())
                            {
                                selectchk.Checked = true;
                            }
                        }
                    }
                }

                #endregion




                #region get_post_job_only_for
                string get_post_only = "";
                string[] get_post_id;
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["post_only_for"].ToString()))
                {

                    get_post_only = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["post_only_for"].ToString();
                    get_post_id = get_post_only.Split(',');
                    foreach (string s in get_post_id)
                    {
                        if (s.ToString() == "general")
                        {
                            chk_general.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "sc")
                        {
                            chk_sc.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "obc")
                        {
                            chk_obc.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "mdl")
                        {
                            chk_mdl.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "st")
                        {
                            chk_st.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "Ex-serviceman")
                        {
                            chk_ex_sm.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "vh")
                        {
                            chk_vh.Checked = true;
                            chk_pd.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "hh")
                        {
                            chk_hh.Checked = true;
                            chk_pd.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "oh")
                        {
                            chk_oh.Checked = true;
                            chk_pd.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "pd")
                        {
                            chk_pd.Checked = true;
                            continue;
                        }

                        else if (s.ToString() == "Ex_MDL_Employee")
                        {
                            chk_Ex_MDL_Employee.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "Ex_MDL_Apprentice")
                        {
                            chk_Ex_MDL_Apprentice.Checked = true;
                            continue;
                        }
                        else if (s.ToString() == "ews")
                        {
                            chk_EWS_category.Checked = true;
                            continue;
                        }
                    }

                }




                #endregion

                #region Degree
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Degree_ids"].ToString()))
                {

                    string chkid = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Degree_ids"].ToString();
                    string[] chk = chkid.Split(',');
                    for (int i = 0; i < chk.Length; i++)
                    {
                        foreach (GridViewRow dr in gv_job.Rows)
                        {
                            CheckBoxList chklist_spec = (CheckBoxList)dr.FindControl("chklist_spec");

                            CheckBox chkbox = (CheckBox)dr.FindControl("chk_degree");
                            Label lbl_degree_id = (Label)dr.FindControl("lbl_degree_id");
                            Label txt_degree_duration = (Label)dr.FindControl("txt_degree_duration");
                            CheckBoxList chklist_Mode = (CheckBoxList)dr.FindControl("chklist_Mode");
                            CheckBox chkExp = (CheckBox)dr.FindControl("chkExp");
                            CheckBox chkAdditionalDoc = (CheckBox)dr.FindControl("chkAdditionalDoc");
                            Label lblAdditionalDoc = (Label)dr.FindControl("lblAdditionalDoc");

                            if (lbl_degree_id.Text.ToString() == chk[i])
                            {
                                string chklist = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Specialization_ids"].ToString();
                                string[] chklistids = chklist.Split(',');
                                chkbox.Checked = true;
                                chklist_spec.Visible = true;

                                chkExp.Visible = true;
                                chklist_Mode.Visible = true;
                                txt_degree_duration.Visible = true;
                                chkAdditionalDoc.Visible = true;
                                lblAdditionalDoc.Visible = true;
                            }
                        }
                    }
                }


                #endregion

                #region Test Center
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Test_center_ids"].ToString()))
                {

                    string chkid = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Test_center_ids"].ToString();
                    string[] chk = chkid.Split(',');
                    for (int i = 0; i < chk.Length; i++)
                    {
                        foreach (GridViewRow dr in gv_test_center.Rows)
                        {
                            CheckBox chkbox = (CheckBox)dr.FindControl("chk_test_center");
                            Label lbl_degree_id = (Label)dr.FindControl("lbl_test_center_id");

                            if (lbl_degree_id.Text.ToString() == chk[i])
                            {
                                chkbox.Checked = true;
                            }
                        }
                    }
                }

                #endregion

                #region specialization

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Specialization_ids"].ToString()))
                {
                    foreach (GridViewRow dr in gv_job.Rows)
                    {
                        CheckBoxList chklist_spec = (CheckBoxList)dr.FindControl("chklist_spec");
                        string chklist = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Specialization_ids"].ToString();
                        string[] chklistids = chklist.Split(',');
                        for (int i = 0; i < chklistids.Length; i++)
                        {
                            foreach (ListItem li in chklist_spec.Items)
                            {
                                if (li.Value == chklistids[i].ToString())
                                {
                                    li.Selected = true;
                                }
                            }
                        }
                    }
                }
                #endregion

                #region percentage

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Percentage_min"].ToString()))
                {
                    string chkid = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Degree_ids"].ToString();
                    string txtid = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Percentage_min"].ToString();

                    string[] chk = chkid.Split(',');
                    string[] txt = txtid.Split(',');
                    for (int i = 0; i < chk.Length; i++)
                    {
                        foreach (GridViewRow dr in gv_job.Rows)
                        {
                            CheckBox chkbox = (CheckBox)dr.FindControl("chk_degree");
                            Label txtper = (Label)dr.FindControl("txt_percentage_min");
                            Label lbl_degree_id = (Label)dr.FindControl("lbl_degree_id");

                            if (lbl_degree_id.Text.ToString() == chk[i])
                            {
                                txtper.Text = txt[i];
                                txtper.Visible = true;
                            }
                        }
                    }
                }
                #endregion

                #region degree
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Course_Mode"].ToString()))
                {
                    string chkid = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Degree_ids"].ToString();
                    string Mode_id = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Course_Mode"].ToString();

                    string[] chk = chkid.Split(',');
                    string[] mode = Mode_id.Split(',');

                    for (int i = 0; i < chk.Length; i++)
                    {
                        foreach (GridViewRow gr in gv_job.Rows)
                        {
                            CheckBox chkbox = (CheckBox)gr.FindControl("chk_degree");
                            Label lbl_degree_id = (Label)gr.FindControl("lbl_degree_id");
                            CheckBoxList chklist_spec = (CheckBoxList)gr.FindControl("chklist_spec");
                            Label txt_degree_duration = (Label)gr.FindControl("txt_degree_duration");
                            CheckBoxList chklist_Mode = (CheckBoxList)gr.FindControl("chklist_Mode");

                            if (lbl_degree_id.Text.ToString() == chk[i])
                            {
                                string chklist = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Specialization_ids"].ToString();
                                string[] chklistids = chklist.Split(',');
                                chkbox.Checked = true;
                                chklist_spec.Visible = true;
                                chklist_Mode.Visible = true;
                                txt_degree_duration.Visible = true;
                            }
                        }
                    }

                }
                #endregion



                #region Divisions

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["division_NoOfposts"].ToString()))
                {
                    string divisionsplit = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["division_NoOfposts"].ToString();
                    string[] div = divisionsplit.Split(',');
                    for (int index = 0; index < gvDivision.Rows.Count; index++)
                    {
                        Label txtDivisionPosts = (Label)gvDivision.Rows[index].FindControl("txtDivisionPosts");
                        txtDivisionPosts.Text = div[index];
                    }
                }
                #endregion


                #region ExperienceToBeReckonedFrom
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ExpReckonedFrom"].ToString()))
                {
                    string ExpReckonedFrom = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ExpReckonedFrom"].ToString();
                    string[] expReck = ExpReckonedFrom.Split(',');
                    for (int index = 0; index < gv_job.Rows.Count; index++)
                    {
                        Label lbl_degree_id = (Label)gv_job.Rows[index].FindControl("lbl_degree_id");
                        CheckBox chkExp = (CheckBox)gv_job.Rows[index].FindControl("chkExp");

                        for (int j = 0; j < expReck.Length; j++)
                        {
                            if (lbl_degree_id.Text.ToString() == expReck[j].ToString())
                            {
                                chkExp.Checked = true;
                            }
                        }
                    }
                }
                #endregion

                #region AdditionalDocument
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["AdditionalDocDegree"].ToString()))
                {
                    string AdditionalDocument = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["AdditionalDocDegree"].ToString();
                    string[] AdditionalDoc = AdditionalDocument.Split(',');
                    for (int index = 0; index < gv_job.Rows.Count; index++)
                    {
                        Label lbl_degree_id = (Label)gv_job.Rows[index].FindControl("lbl_degree_id");
                        CheckBox chkAdditionalDoc = (CheckBox)gv_job.Rows[index].FindControl("chkAdditionalDoc");

                        for (int j = 0; j < AdditionalDoc.Length; j++)
                        {
                            if (lbl_degree_id.Text.ToString() == AdditionalDoc[j].ToString())
                            {
                                chkAdditionalDoc.Checked = true;
                            }
                        }
                    }
                }
                #endregion


                #region Grade

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Grade_id"].ToString()))
                {
                    ddl_grade.SelectedValue = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Grade_id"].ToString();
                }
                else
                {
                    ddl_grade.SelectedValue = "0";
                }

                #endregion

                #region Payscale

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Pay_scale_id"].ToString()))
                {
                    obj_payscale.Grade_id = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Grade_id"].ToString();
                    obj_payscale.Searchtbl_pay_scaleByID();
                    if (obj_payscale.Dstbl_pay_scale.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in obj_payscale.Dstbl_pay_scale.Tables[0].Rows)
                        {
                            ddl_pay_scale.Items.Add(new ListItem(dr["Pay_scale"].ToString(), dr["Id"].ToString()));
                        }
                    }
                }
                else
                {
                    ddl_pay_scale.SelectedValue = "0";
                }

                #endregion

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Experience_min"].ToString()))
                {
                    txt_experience_min.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Experience_min"].ToString();
                }
                else
                {
                    txt_experience_min.Text = "";
                }


                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Experience_max"].ToString()))
                {
                    if (obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Experience_max"].ToString() != "0")
                    {
                        txt_exprience_max.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Experience_max"].ToString();

                    }
                    else
                    {
                        lblmaxnexp.Visible = false;
                        txt_exprience_max.Text = "";
                    }
                }
                else
                {
                    lblmaxnexp.Visible = false;
                    txt_exprience_max.Text = "";
                }


                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Educational_other_information"].ToString()))
                {
                    txt_edu_other_info.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Educational_other_information"].ToString();
                }
                else
                {
                    txt_edu_other_info.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Grade_id"].ToString()))
                {
                    ddl_grade.SelectedValue = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Grade_id"].ToString();
                }
                else
                {
                    ddl_grade.SelectedValue = "";
                }


                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_description"].ToString()))
                {
                    txt_job_description.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_description"].ToString();
                }
                else
                {
                    txt_job_description.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Pay_scale_id"].ToString()))
                {
                    ddl_pay_scale.SelectedValue = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Pay_scale_id"].ToString();
                }
                else
                {
                    ddl_pay_scale.SelectedValue = "";
                }


                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Contract_job"].ToString()))
                {
                    string Contract_job = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Contract_job"].ToString();
                    if (Contract_job == "Y")
                    {
                        chkduration.Checked = true;
                        txt_duration.Visible = true;
                        lbl_duration.Visible = true;
                        txt_duration.Text = Contract_job = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Contract_duration"].ToString();
                        trContract.Visible = true;
                    }
                    else
                    {
                        chkduration.Checked = false;
                        lbl_duration.Visible = false;
                        txt_duration.Visible = true;
                        txt_duration.Text = "";
                        trContract.Visible = false;

                    }
                }
                else
                {
                    chkduration.Checked = false;
                    lbl_duration.Visible = false;
                    txt_duration.Visible = true;
                    txt_duration.Text = "";
                    trContract.Visible = false;

                }


                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Gate_reg"].ToString()))
                {
                    string Gate_reg = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Gate_reg"].ToString();
                    if (Gate_reg == "Y")
                    {
                        chk_Gate_reg.Checked = true;
                        if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["DrivingLicenceType"].ToString()))
                        {
                            rbtnDrivingType.Items.FindByValue(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["DrivingLicenceType"].ToString()).Selected = true;
                            tr_DrivingType.Style.Add("display", "inline");
                        }
                    }
                    else
                    {
                        chk_Gate_reg.Checked = false;
                        tr_DrivingType.Style.Add("display", "none");
                    }
                }
                else
                {
                    chk_Gate_reg.Checked = false;
                    tr_DrivingType.Style.Add("display", "none");
                }

                #region New code mandatory education
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isSSC"].ToString()))
                {
                    string isSSC = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isSSC"].ToString();
                    if (isSSC == "Y")
                    {
                        chk_isSSC.Checked = true;
                    }
                    else
                    {
                        chk_isSSC.Checked = false;
                    }
                }
                else
                {
                    chk_isSSC.Checked = false;
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isHSC"].ToString()))
                {
                    string isHSC = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isHSC"].ToString();
                    if (isHSC == "Y")
                    {
                        chk_isHSC.Checked = true;
                    }
                    else
                    {
                        chk_isHSC.Checked = false;
                    }
                }
                else
                {
                    chk_isHSC.Checked = false;
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isGraduation"].ToString()))
                {
                    string isGraduation = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isGraduation"].ToString();
                    if (isGraduation == "Y")
                    {
                        chk_isGraduation.Checked = true;
                    }
                    else
                    {
                        chk_isGraduation.Checked = false;
                    }
                }
                else
                {
                    chk_isGraduation.Checked = false;
                }

                //added by sagar
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isPostGraduation"].ToString()))
                {
                    string isPostGraduation = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isPostGraduation"].ToString();
                    if (isPostGraduation == "Y")
                    {
                        chk_isPostGraduation.Checked = true;
                    }
                    else
                    {
                        chk_isPostGraduation.Checked = false;
                    }
                }
                else
                {
                    chk_isPostGraduation.Checked = false;
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isDiploma"].ToString()))
                {
                    string isDiploma = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isDiploma"].ToString();
                    if (isDiploma == "Y")
                    {
                        chk_isDiploma.Checked = true;
                    }
                    else
                    {
                        chk_isDiploma.Checked = false;
                    }
                }
                else
                {
                    chk_isDiploma.Checked = false;
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isApprentice"].ToString()))
                {
                    string isDiploma = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["isApprentice"].ToString();
                    if (isDiploma == "Y")
                    {
                        chk_Apprentice.Checked = true;
                    }
                    else
                    {
                        chk_Apprentice.Checked = false;
                    }
                }
                else
                {
                    chk_Apprentice.Checked = false;
                }


                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["is_ITI"].ToString()))
                {
                    string isDiploma = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["is_ITI"].ToString();
                    if (isDiploma == "Y")
                    {
                        chk_ITI.Checked = true;
                    }
                    else
                    {
                        chk_ITI.Checked = false;
                    }
                }
                else
                {
                    chk_ITI.Checked = false;
                }
                //
                //if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["is_NAC"].ToString()))
                //{
                //    string is_NAC = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["is_NAC"].ToString();
                //    if (is_NAC == "Y")
                //    {
                //        chk_NAC.Checked = true;
                //    }
                //    else
                //    {
                //        chk_NAC.Checked = false;
                //    }
                //}
                //else
                //{
                //    chk_NAC.Checked = false;
                //}

                //end by sagar
                #endregion


                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_requirement"].ToString()))
                {
                    txt_job_requirement.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_requirement"].ToString();
                }
                else
                {
                    txt_job_requirement.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_other_information"].ToString()))
                {
                    txt_job_other_info.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Job_other_information"].ToString();
                }
                else
                {
                    txt_job_other_info.Text = "";
                }

                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Upload_file_name"].ToString()))
                {
                    // lbtn_remove.Visible = true;
                    lbl_uploadname.Visible = true;
                    lbl_uploadname.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Upload_file_name"].ToString();
                }
                else
                {
                    lbl_uploadname.Text = "";
                }


                //
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["SSC_minper"].ToString()))
                {
                    txt_SSC_minper.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["SSC_minper"].ToString();
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["HSC_minper"].ToString()))
                {
                    txt_HSC_minper.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["HSC_minper"].ToString();
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Graduation_minper"].ToString()))
                {
                    txt_Graduation_minper.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Graduation_minper"].ToString();
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Diploma_minper"].ToString()))
                {
                    txt_Diploma_minper.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Diploma_minper"].ToString();
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Apprentice_minper"].ToString()))
                {
                    txt_Apprentice_minper.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["Apprentice_minper"].ToString();
                }
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ITI_minper"].ToString()))
                {
                    txt_ITI_minper.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ITI_minper"].ToString();
                }
                //if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["NAC_minper"].ToString()))
                //{
                //    txt_NAC_minper.Text = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["NAC_minper"].ToString();
                //}
                //
                if (!string.IsNullOrEmpty(obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ApprenticeSpecialisedTradeIds"].ToString()))
                {
                    string[] ApprenticeSpecialisedTradeIds = obj_jobpost.Dstbl_post_job.Tables[0].Rows[0]["ApprenticeSpecialisedTradeIds"].ToString().Split(',');
                    for (int i = 0; i < ApprenticeSpecialisedTradeIds.Length; i++)
                    {
                        foreach (ListItem li in chklist_ApprenticeSpecialisedTrade.Items)
                        {
                            if (li.Value == ApprenticeSpecialisedTradeIds[i].ToString())
                            {
                                li.Selected = true;
                            }
                        }
                    }
                }
                //
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void lbtn_remove_Click(object sender, EventArgs e)
    {
        try
        {
            lbl_uploadname.Text = "";
            lbtn_remove.Visible = false;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddl_grade_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ddl_pay_scale.Items.Clear();
            ddl_pay_scale.Items.Insert(0, new ListItem("Select", "0"));
            if (IsPostBack)
            {
                Get_pay_scale();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void chk_vh_CheckedChanged(object sender, EventArgs e)
    {
        if (chk_vh.Checked)
        {
            chk_pd.Checked = true;
        }
        else
        {
            chk_pd.Checked = false;
        }
    }

    protected void chk_hh_CheckedChanged(object sender, EventArgs e)
    {
        if (chk_hh.Checked)
        {
            chk_pd.Checked = true;
        }
        else
        {
            chk_pd.Checked = false;
        }
    }

    protected void chk_oh_CheckedChanged(object sender, EventArgs e)
    {
        if (chk_oh.Checked)
        {
            chk_pd.Checked = true;
        }
        else
        {
            chk_pd.Checked = false;
        }
    }

    private void ChangeControlStatus(bool status)
    {

        foreach (Control c in Page.Controls)
            foreach (Control ctrl in c.Controls)

                if (ctrl is TextBox)

                    ((TextBox)ctrl).Enabled = status;

                else if (ctrl is Button)

                    ((Button)ctrl).Enabled = status;

                else if (ctrl is RadioButton)

                    ((RadioButton)ctrl).Enabled = status;

                else if (ctrl is ImageButton)

                    ((ImageButton)ctrl).Enabled = status;

                else if (ctrl is CheckBox)

                    ((CheckBox)ctrl).Enabled = status;

                else if (ctrl is DropDownList)

                    ((DropDownList)ctrl).Enabled = status;

                else if (ctrl is HyperLink)

                    ((HyperLink)ctrl).Enabled = status;

    }

    private void ClearControls()
    {
        foreach (Control c in Page.Controls)
        {
            foreach (Control ctrl in c.Controls)
            {
                if (ctrl is TextBox)
                {
                    ((TextBox)ctrl).Text = string.Empty;
                }
            }
        }
    }

    protected void btn_Edit_Click(object sender, EventArgs e)
    {
        string pagetitle = "jobpostlist";
        Response.Redirect("NE-Job-Post.aspx?id=" + Request.QueryString["id"].ToString() + "&pagetitle=" + objdal.Encode(pagetitle.ToString()), false);
    }

    protected void imgbtndelete_Click(object sender, EventArgs e)
    {
        try
        {
            int id = Convert.ToInt32(((ImageButton)sender).CommandArgument.ToString());
            string msg = objJob.Delete_DocumentInternal(id);
            if (msg == "1")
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
            DataSet ds = new DataSet();

            ds = objJob.GetNotificationData(Convert.ToInt32(objdal.Decode(Request.QueryString["id"])));

            //if (ds.Tables[0].Rows.Count > 0)
            //{
            //    ddlCategory.Items.FindByValue(ds.Tables[0].Rows[0]["Category_id"].ToString()).Selected = true;
            //    txtTenderNo.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Tender_No"].ToString());
            //    txtTenderMoreInfo.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["TenderNumberMoreInfo"].ToString());
            //    txtWorkDescription.Value = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Work_Description"].ToString());
            //    txtTenderDateTime.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Tender_Date"].ToString()).ToString("dd/MM/yyyy");
            //    txt_Closing_date.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["TenderClosingDate"].ToString()).ToString("dd/MM/yyyy");
            //    txtTenderFee.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Tender_Fee"].ToString());
            //    txtEMD.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["EMD"].ToString());
            //    txtTenderClosingTime.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["TenderClosingTime"].ToString());

            //    txtLinkName.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["LinkName"].ToString());
            //    txtLinkURL.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["LinkURL"].ToString());

            //    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["UpdatedTenderClosingDate"].ToString()))
            //    {
            //        txtUpdatedClosingDate.Value = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["UpdatedTenderClosingDate"].ToString());
            //    }

            //    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Updated_Work_Description"].ToString()))
            //    {
            //        txtUpdatedWordDescription.Value = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Updated_Work_Description"].ToString());
            //    }

            //}
            if (ds.Tables[0].Rows.Count > 0)
            {
                GvBindDocuments.Visible = true;
                GvBindDocuments.DataSource = ds.Tables[0];
                GvBindDocuments.DataBind();
                lblGvBindDocumentsPreview.Visible = true;
            }
            else
            {
                GvBindDocuments.Visible = false;
                lblGvBindDocumentsPreview.Visible = false;

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindDataDynamic()
    {
        try
        {
            DataSet ds = new DataSet();

            ds = objJob.GetNotificationDataDynamic(Convert.ToInt32(objdal.Decode(Request.QueryString["id"])));

            if (ds.Tables[0].Rows.Count > 0)
            {
                gvDynamicFields.Visible = true;
                gvDynamicFields.DataSource = ds.Tables[0];
                gvDynamicFields.DataBind();
                lblgvDynamicFieldsPreview.Visible = true;
            }
            else
            {
                gvDynamicFields.Visible = false;
                lblgvDynamicFieldsPreview.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnSaveNpostlater_Click(object sender, EventArgs e)
    {
        try
        {
            string success = objJob.SaveAndLater_tbl_post_job_ById(objdal.Decode(Request.QueryString["id"].ToString()));
            if (success == "1")
            {
                string user_id = Session["User_id"].ToString();
                string job_id = objdal.Decode(Request.QueryString["id"]);

                obj_jobaudit.Job_id = job_id;
                obj_jobaudit.User_id = user_id;
                obj_jobaudit.Action = "Saved Job";
                obj_jobaudit.Inserttbl_Job_Audit_Trail();

                lbl_msg.ForeColor = Color.Green;
                lbl_msg.Text = "Job  Saved Successfully";
            }
            else
            {
                lbl_msg.ForeColor = Color.Green;
                lbl_msg.Text = "Job Not Saved Successfully";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindGridviewCheck()
    {
        try
        {
            int count = 0;
            int row = gv_job.Rows.Count;
            foreach (GridViewRow rw in gv_job.Rows)
            {
                CheckBox tx = (CheckBox)rw.FindControl("chk_degree");

                if (tx.Checked == false)
                {
                    rw.Visible = false;
                    count += 1;
                }
                else
                {
                    rw.Visible = true;
                }
            }
            if (count == row)
            {
                trDegree.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindApprentice_Trade()
    {
        try
        {
            string where = " Where  Del_sts='N' AND Status='APP' ";
            DataSet ds = objJob.Get_Apprentice_Trade_WhereClause(where);

            chklist_ApprenticeSpecialisedTrade.DataSource = ds.Tables[0].DefaultView;
            chklist_ApprenticeSpecialisedTrade.DataTextField = "Apprentice_TradeName";
            chklist_ApprenticeSpecialisedTrade.DataValueField = "Trade_Id";
            chklist_ApprenticeSpecialisedTrade.DataBind();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
}