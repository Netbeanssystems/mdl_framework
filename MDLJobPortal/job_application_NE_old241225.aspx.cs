using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.IO;
using ServiceProvider;
using System.Linq;
using System.Web;
using System.Globalization;
using System.Data.SqlClient;
using System.Collections.Generic;

public partial class MDLJobPortal2016_job_application_NE : JobPortalUserSession
{
    DataTable dt;
    string User_id = "0";
    jobportal objdal = new jobportal();
    biztbl_state obj_state = new biztbl_state();
    biztbl_degree obj_degree = new biztbl_degree();
    biztbl_specialization obj_spec = new biztbl_specialization();
    biztbl_job_apply obj_jobapply = new biztbl_job_apply();
    biztbl_post_job obj_postjob = new biztbl_post_job();
    biztbl_test_center obj_test_center = new biztbl_test_center();
    IJob_Admin objJob = new Job_Admin();
    IValidate val = new Validate();
    DataTable ds = new DataTable();
    IJob_User obj_JobUser = new Job_User();

    int count1 = 0;
    int count2 = 0;
    int count3 = 0;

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
            ISFormCompleted();
			AddAriaRolesToValidators(Page); //Added for IAAP
            if (!IsPostBack)
            {
				if(Session["reg_id"].ToString() == objdal.Decode(Request.QueryString["reg_id"].ToString())){
					if (Request.QueryString["reg_id"] != null)
					{
						string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
						Session["reg_id"] = reg_id;
						Session["Job_id"] = objdal.Decode(Request.QueryString["id"]);
						AddAriaRolesToValidators(Page); //Added for IAAP
						bindTabs();
						bindJobTitle();
						bindStates();
						bindpStates();
						BindCaste();
						bindPGdegree();
						bindUGdegree();
						bindJobPostData();
						bindstate_domicile();
						bindBasicInfo();
						bindDynamicFields();
						Lodadata();
						CheckIfAgeRelaxed();
						
					}
				}
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
	
	
	private void AddAriaRolesToValidators(Control parent)
	{
        foreach (Control ctrl in parent.Controls)
        {
            // Cast to BaseValidator (ALL validators inherit from this)
            var validator = ctrl as BaseValidator;
            if (validator != null)
            {
                validator.Attributes["role"] = "alert";
            }

            if (ctrl.HasControls())
                AddAriaRolesToValidators(ctrl);
        }
	}


    protected void bindTabs()
    {
        try
        {
            string job_id = objdal.Decode(Request.QueryString["id"].ToString());
            string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
            string strStage = objdal.ExecScal("SELECT Stage FROM [dbo_mdl].[tbl_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
            int Stage = Convert.ToInt32(strStage);

            if (Stage > 0)
            {
                ancEQ.HRef = "Educational_details_NE.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
                liEQ.Attributes["class"] = "completed";
            }
            if (Stage > 1)
            {
                ancWE.HRef = "Educational_details_NE.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "&sts=W";
                liWE.Attributes["class"] = "completed";
            }
            if (Stage > 2)
            {
                ancDUP.HRef = "Photograph_SignatureNE.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
                liancDUP.Attributes["class"] = "completed";
            }

            if (Stage > 3)
            {
                ancParentI.HRef = "Parent_JobInfo_NE.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
                liParentI.Attributes["class"] = "completed";
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void bindJobTitle()
    {
        try
        {
            if (Request.QueryString["id"] != null)
            {
                int Job_id = Convert.ToInt32(objdal.Decode(Request.QueryString["id"]));
                string JobName = objdal.ExecScal("SELECT Job_title FROM [dbo_mdl].[tbl_post_job] WHERE Id=" + Job_id + " ");
                lblJobName.Text = JobName.ToString();
            }
            else
            {
                Response.Redirect("logout.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void bindStates()
    {
        try
        {
            DataSet dsState = objdal.ExecDataSet("SELECT State_id, State_Name FROM dbo.tbl_mst_State WHERE Country_id=1 AND State_del_sts='N' AND State_status='APP' ORDER BY State_Name");
            if (dsState.Tables[0].Rows.Count > 0)
            {
                ddl_State.Items.Clear();
                ddl_State.Items.Add(new ListItem("select", "0"));
                foreach (DataRow dr in dsState.Tables[0].Rows)
                {
                    ddl_State.Items.Add(new ListItem(dr["State_Name"].ToString(), dr["State_id"].ToString()));
                }
                //ddl_pState.Items.Clear();
                //ddl_pState.Items.Add(new ListItem("select", "0"));
                //foreach (DataRow dr in dsState.Tables[0].Rows)
                //{
                //    ddl_pState.Items.Add(new ListItem(dr["State_Name"].ToString(), dr["State_id"].ToString()));
                //}
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void bindpStates()
    {
        try
        {
            DataSet dsState = objdal.ExecDataSet("SELECT State_id, State_Name FROM dbo.tbl_mst_State WHERE Country_id=1 AND State_del_sts='N' AND State_status='APP' ORDER BY State_Name");
            if (dsState.Tables[0].Rows.Count > 0)
            {
                //ddl_State.Items.Clear();
                //ddl_State.Items.Add(new ListItem("select", "0"));
                //foreach (DataRow dr in dsState.Tables[0].Rows)
                //{
                //    ddl_State.Items.Add(new ListItem(dr["State_Name"].ToString(), dr["State_id"].ToString()));
                //}
                ddl_pState.Items.Clear();
                ddl_pState.Items.Add(new ListItem("select", "0"));
                foreach (DataRow dr in dsState.Tables[0].Rows)
                {
                    ddl_pState.Items.Add(new ListItem(dr["State_Name"].ToString(), dr["State_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


    private void BindCaste()
    {
        try
        {
            DataSet dsCaste = obj_JobUser.GetCaste();
            if (dsCaste.Tables[0].Rows.Count > 0)
            {
                ddlCaste.Items.Clear();
                ddlCaste.Items.Add(new ListItem("Select", "Select"));
                foreach (DataRow dr in dsCaste.Tables[0].Rows)
                {
                    ddlCaste.Items.Add(new ListItem(dr["Caste_name"].ToString(), dr["Caste_ID"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            lbl_message.Text = ex.Message;
        }
    }
    private void bindDynamicFields()
    {
        try
        {
            DataSet ds = obj_JobUser.GetDynamicFieldsByJobId(objdal.Decode(Request.QueryString["id"].ToString()));
            if (ds.Tables[0].Rows.Count > 0)
            {
                divExtraField.Visible = true;
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Dynamic_English"].ToString()))
                {
                    lblExtraField1.Text = ds.Tables[0].Rows[0]["Dynamic_English"].ToString() + " / " + ds.Tables[0].Rows[0]["Dynamic_Hindi"].ToString() + "<span class=\"star\">*</span>";
                    lblExtraField1.Visible = true;
                    txtExtraField1.Visible = true;
                }
            }
            if (ds.Tables[0].Rows.Count > 1)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[1]["Dynamic_English"].ToString()))
                {
                    lblExtraField2.Text = ds.Tables[0].Rows[1]["Dynamic_English"].ToString() + " / " + ds.Tables[0].Rows[1]["Dynamic_Hindi"].ToString() + "<span class=\"star\">*</span>";
                    lblExtraField2.Visible = true;
                    txtExtraField2.Visible = true;
                }
            }
            if (ds.Tables[0].Rows.Count > 2)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[2]["Dynamic_English"].ToString()))
                {
                    lblExtraField3.Text = ds.Tables[0].Rows[2]["Dynamic_English"].ToString() + " / " + ds.Tables[0].Rows[2]["Dynamic_Hindi"].ToString() + "<span class=\"star\">*</span>";
                    lblExtraField3.Visible = true;
                    txtExtraField3.Visible = true;
                }
            }
            if (ds.Tables[0].Rows.Count > 3)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[3]["Dynamic_English"].ToString()))
                {
                    lblExtraField4.Text = ds.Tables[0].Rows[3]["Dynamic_English"].ToString() + " / " + ds.Tables[0].Rows[3]["Dynamic_Hindi"].ToString() + "<span class=\"star\">*</span>";
                    lblExtraField4.Visible = true;
                    txtExtraField4.Visible = true;
                }
            }
            if (ds.Tables[0].Rows.Count > 4)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[4]["Dynamic_English"].ToString()))
                {
                    lblExtraField5.Text = ds.Tables[0].Rows[4]["Dynamic_English"].ToString() + " / " + ds.Tables[0].Rows[4]["Dynamic_Hindi"].ToString() + "<span class=\"star\">*</span>";
                    lblExtraField5.Visible = true;
                    txtExtraField5.Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void Lodadata()
    {
        //try
        //{

        //ddl_Test_Centre.Items.Add(new ListItem("hSS", "11"));
        string ID = objdal.Decode(Request.QueryString["id"].ToString());
            DataSet ds = obj_JobUser.GetjobpostdatabyId(ID);
            if (ds.Tables[0].Rows.Count > 0)
            {

                //
                hfExclusivePwd.Value = ds.Tables[0].Rows[0]["ExclusivePwd"].ToString();
                HFExclusivePwdCategary.Value = ds.Tables[0].Rows[0]["ExclusivePwdCategary"].ToString();

                if (ds.Tables[0].Rows[0]["ExclusivePwd"].ToString() == "Y")
                {
                    lblExclusivePwd.Visible = true;
                    lblExclusivePwd.Text = "Job is only For Physical Disable " + ds.Tables[0].Rows[0]["ExclusivePwdCategary"].ToString() + " Categary Candiadte.";
                }
                else
                {
                    lblExclusivePwd.Visible = false;
                }
                //

                Session["Last_job_date"] = ds.Tables[0].Rows[0]["Last_date_apply"].ToString();
                Session["Details"] = ds.Tables[0];
                hf_age_on.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["Age_limit_on"].ToString()).ToString();
                hf_age_max1.Value = ds.Tables[0].Rows[0]["Post_age_max"].ToString();
                hf_age_min1.Value = ds.Tables[0].Rows[0]["Post_age_min"].ToString();

                hf_upperAgeAfterRelax.Value = ds.Tables[0].Rows[0]["UpperAgeAfterRelaxation"].ToString();

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Advertisement_no"].ToString()))
                {
                    fio_lbl_advt_no.Text = ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                   // added by rohit 24022023
                    Session["ads"] = ds.Tables[0].Rows[0]["Advertisement_no"].ToString();

                    //lbl_adv_no.Text = ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Job_title"].ToString()))
                {
                    fio_lbl_job_title.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                    //lbl_job_title.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Job_description"].ToString()))
                {
                    fio_lbl_Job_desc.Text = ds.Tables[0].Rows[0]["Job_description"].ToString();
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Age_limit_on"].ToString()))
                {
                    DateTime age_limit_date = Convert.ToDateTime(ds.Tables[0].Rows[0]["Age_limit_on"].ToString());
                    age_limit_date = age_limit_date.Date;
                    fio_lbl_age_limit.Text = age_limit_date.ToLongDateString();
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Gate_reg"].ToString()))
                {
                    string Gate_reg = ds.Tables[0].Rows[0]["Gate_reg"].ToString();
                    if (Gate_reg == "Y")
                    {
                        rbtn_DrivingLicense.SelectedValue = "Y";
                        rbtn_DrivingLicense.Enabled = false;
                        ddlDrivingLicense.Visible = true;
                        txt_DrivingLicenseNumber.Visible = true;
                        lblDrivingLicenseNumber.Visible = true;
                        td_gateReg.Visible = false;
                        lbl_Gate_reg.Visible = false;
                        txtGatereg.Visible = false;
                        RequiredFieldValidator11.Enabled = false;
                    }
                    else
                    {
                        td_gateReg.Visible = false;
                        lbl_Gate_reg.Visible = false;
                        txtGatereg.Visible = false;
                        RequiredFieldValidator11.Enabled = false;
                    }
                }
                else {
                    td_gateReg.Visible = false;
                    lbl_Gate_reg.Visible = false;
                    txtGatereg.Visible = false;
                    RequiredFieldValidator11.Enabled = false;
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Post_age_min"].ToString()))
                {
                    fio_lbl_age_min.Text = ds.Tables[0].Rows[0]["Post_age_min"].ToString();
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Post_age_max"].ToString()))
                {
                    fio_lbl_age_max.Text = ds.Tables[0].Rows[0]["Post_age_max"].ToString();
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Total_post"].ToString()))
                {
                    fio_lbl_total_post.Text = ds.Tables[0].Rows[0]["Total_post"].ToString();
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["post_only_for"].ToString()))
                {
                    string[] fio_get_post_id;
                    string fio_get_post = "";
                    fio_get_post_id = (ds.Tables[0].Rows[0]["post_only_for"].ToString()).Split(',');
                    foreach (string s in fio_get_post_id)
                    {
                        fio_get_post = fio_get_post + s + ", ";
                    }
                    fio_lbl_categories.Text = fio_get_post.Trim(' ').Trim(',').ToUpper();
                }
                else
                {
                    string fio_all_post = "";
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["General_post"].ToString()))
                    {
                        fio_all_post = fio_all_post + "general" + ", ";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Sc_post"].ToString()))
                    {
                        fio_all_post = fio_all_post + "sc" + ", ";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Obc_post"].ToString()))
                    {
                        fio_all_post = fio_all_post + "obc" + ", ";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Mdl_post"].ToString()))
                    {
                        fio_all_post = fio_all_post + "mdl" + ", ";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["St_post"].ToString()))
                    {
                        fio_all_post = fio_all_post + "st" + ", ";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Ex_serviceman_post"].ToString()))
                    {
                        fio_all_post = fio_all_post + "Ex-serviceman" + ", ";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Physical_disability_post"].ToString()))
                    {
                        fio_all_post = fio_all_post + "Physical_disabled" + ", ";
                    }
                    fio_lbl_categories.Text = fio_all_post.Trim(' ').Trim(',').ToUpper();
                }
                //Driving Lincence

                if (ds.Tables[0].Rows[0]["DrivingLicenceType"].ToString() == "HMV")
                {
                    ddlDrivingLicense.Items.Remove(ddlDrivingLicense.Items.FindByValue("LMV"));
                }
                else if (ds.Tables[0].Rows[0]["DrivingLicenceType"].ToString() == "LMV")
                {
                    ddlDrivingLicense.Items.Remove(ddlDrivingLicense.Items.FindByValue("HMV"));
                }
            //

          

            //test Centre
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["test_center_ids"].ToString()))
                {
                    DataSet ds_TestCentre = obj_JobUser.Get_Job_test_center(ds.Tables[0].Rows[0]["test_center_ids"].ToString());
                    ddl_Test_Centre.Items.Add(new ListItem("Select", "0"));
                    if (ds_TestCentre.Tables[0].Rows.Count > 0)
                    {
                        foreach (DataRow dr in ds_TestCentre.Tables[0].Rows)
                        {
                            ddl_Test_Centre.Items.Add(new ListItem(dr["city_name"].ToString(), dr["Id"].ToString()));
                            //ddl_Test_Centre.Items.Add(new ListItem("hSS", "11"));
                        }

                        BindTestCentre();
                    }
                    else
                    {
                        tr_Test_Center.Visible = false;
                    }

                }
                else
                {

                }
                

            }

        //}
        //catch (Exception ex)
        //{
        //    showError(ex.ToString());
        //}
    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            // Response.Write(lbl_age_relaxation.Text);
            Session["Flag"] = "0";
            string str = "";
            lbl_message.Text = "";
            string strrrr = (Session["Job_id"].ToString());
            int c = Insert_data();
            if (c == 0)
                return;
            string ref_no = Session["ref_no"].ToString();
            string Job_id = objdal.Decode(Session["Job_id"].ToString()).ToString();
            if (Session["success_id"] == null || Session["success_id"].ToString() == "" || Session["success_id"].ToString() == "0")
            {
                string result = objdal.ExecScal("select COUNT(*) from dbo_mdl.tbl_job_apply where Job_apply_id='" + ref_no + "'");
                if (!result.Equals("0"))
                {
                    ref_no = "MDL" + Job_id + CreateRandomCode(8, Job_id);
                    Session["ref_no"] = ref_no;
                }
                obj_jobapply.Inserttbl_job_apply_submit();
                if (obj_jobapply.Success == 1)
                {
                    Session["Flag"] = "1";
                    Session["success_id"] = obj_jobapply.Success1.ToString();
                    string success1 = obj_jobapply.Success1.ToString();
                    str = objdal.ExecScal("select Job_response from dbo_mdl.tbl_post_job where Id='" + Job_id.ToString() + "'");
                    int count = Convert.ToInt32(str);
                    count++;
                    obj_postjob.Id = Job_id.ToString();
                    obj_postjob.Job_response = count.ToString();
                    obj_postjob.Updatetbl_post_job_Respones();
                    lbl_message.ForeColor = Color.Green;
                    lbl_message.Text = "Insert Successfully!!";
                    //generate_mail(ref_no);
                    //validate_mail(ref_no);
                    ClearControl(this);
                    Session["Advid"] = null;
                    Session["App_id"] = null;
                    Session["Details"] = null;
                    Session["Email"] = null;
                    Session["Flag"] = null;
                    Session["full_name"] = null;
                    Session["Job_id"] = null;
                    Session["Id_status"] = null;
                    Session["isupdate"] = null;
                    Session["Job_id"] = null;
                    Session["Jobtitle"] = null;
                    Session["Last_job_date"] = null;
                    Session["lbl_amount"] = null;
                    Session["photo"] = null;
                    Session["photo_sign"] = null;
                    Session["ref_no"] = null;
                    Session["str_age"] = null;
                    Session["str_lbl_age_relaxation"] = null;
                    Session["success_id"] = null;

                    Response.Redirect("AfterRegistrationPage.aspx?ref=" + objdal.Encode(ref_no), false);
                    return;
                }
                else if (obj_jobapply.Success == 2)
                {
                    lbl_message.Text = "Email Id already exist for this job";
                }
            }
            else
            {
                int Apply_id = Convert.ToInt32(Session["success_id"]);
                obj_jobapply.Id = Apply_id;
                obj_jobapply.Updatetbl_job_apply();
                if (obj_jobapply.Success == 1)
                {
                    Session["Flag"] = "1";
                    Session["success_id"] = obj_jobapply.Success1.ToString();
                    string success1 = obj_jobapply.Success1.ToString();
                    str = objdal.ExecScal("select Job_response from dbo_mdl.tbl_post_job where Id='" + Job_id.ToString() + "'");
                    int count = Convert.ToInt32(str);
                    count++;
                    obj_postjob.Id = Job_id.ToString();
                    obj_postjob.Job_response = count.ToString();
                    obj_postjob.Updatetbl_post_job_Respones();
                    lbl_message.ForeColor = Color.Green;
                    lbl_message.Text = "Insert Successfully!!";
                    //generate_mail(ref_no);
                    //validate_mail(ref_no);
                    ClearControl(this);
                    Response.Redirect("AfterRegistrationPage.aspx?ref=" + objdal.Encode(ref_no), false);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private int Insert_data()
    {
        try
        {
            //  Response.Write(lbl_age_relaxation.Text);
            lbl_age.Text = hf_age.Value.ToString();
            string ref_no = "";
            string id = objdal.Decode(Session["Job_id"].ToString()).ToString();

            #region Previous Applied Post details
            if (ddlpostapplied.SelectedValue == "Yes")
            {
                obj_jobapply.Prev_job_apply_id = txt_prev_advt_ref_no.Text;
                obj_jobapply.Prev_job_title = txt_prev_job_title.Text;
            }
            else
            {
                obj_jobapply.Prev_job_apply_id = "";
                obj_jobapply.Prev_job_title = "";
            }
            #endregion


            #region Agevalidation

            int years = -1, months = -1, days = -1;
            string[] tempdate = txtdob.Text.Split('/');
            string date = "";
            if (tempdate.Length == 3)
            {
                string dd = tempdate[0];
                string mm = tempdate[1];
                string yy = tempdate[2];
                yy = yy.Substring(0, 4);
                date = mm + "/" + dd + "/" + yy;
            }

            DateTime birthDate = Convert.ToDateTime(date);
            DateTime age_limit_on = Convert.ToDateTime(hf_age_on.Value);
            if (birthDate >= DateTime.Today)
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Invalid Date of birth');", true);
                return 0;
            }
            TimeSpanToDate(age_limit_on, birthDate, out years, out months, out days);
            lbl_age1.Text = years.ToString();




            #region Relacation

            #region Select
            ds = (DataTable)Session["Details"];
            int max_age = Convert.ToInt32(ds.Rows[0]["Post_age_max"].ToString());
            int min_age = Convert.ToInt32(ds.Rows[0]["Post_age_min"].ToString());
            if (ddlCategory.SelectedValue == "Select")
            {
                // details.Visible = false;

            }
            #endregion

            if (Convert.ToDateTime(objdal.DateConvert(txtdob.Text)).Day != age_limit_on.Day && Convert.ToDateTime(objdal.DateConvert(txtdob.Text)).Month != age_limit_on.Month)
            {
                //max_age = max_age - 1;
            }

            #region Ex_serviceman
            int Ex_serviceman_age_relaxation = Convert.ToInt32(ds.Rows[0]["Ex_serviceman_age_relaxation"].ToString());
            if (chkExServiceman.Checked == true)
            {
                int txt_Ex_serviceman = Convert.ToInt32(txtexserviceman.Text);
                Ex_serviceman_age_relaxation = Ex_serviceman_age_relaxation + txt_Ex_serviceman;
                years = years - Ex_serviceman_age_relaxation;
                //Changing below if condition in oreder to check max age criteria for updated age relaxation procedure.
                // Added by Umang patel in order to resolve issue no. 'a'
                //if (!(years <= max_age))

                if (years <= min_age)
                {
                    lbl_message.Text = "Your age is less than minimum criteria age";
                    return 0;
                }

                if (!(years < max_age || (years == max_age && ((months == 0 && days <= 0) && (months <= 0 && days == 0)))))
                {
                    lbl_message.Text = "Your age is more than maximum criteria age";
                    return 0;
                }

            }
            else
            {
                txtexserviceman.Text = "0";
            }


            #endregion


            #region MDl Employee

            int Mdl_age_relaxation = Convert.ToInt32(ds.Rows[0]["Mdl_age_relaxation"].ToString());
            if (chkMDL.Checked == true)
            {
                years = years - Mdl_age_relaxation;
                //Changing below if condition in oreder to check max age criteria for updated age relaxation procedure.
                // Added by Umang patel in order to resolve issue no. 'a'                //if (!(years <= max_age))

                if (years <= min_age)
                {
                    lbl_message.Text = "Your age is less than minimum criteria age";
                    return 0;
                }

                if (!(years < max_age || (years == max_age && ((months == 0 && days <= 0) && (months <= 0 && days == 0)))))
                {
                    lbl_message.Text = "Your age is more than maximum criteria age";
                    return 0;
                }

            }

            #endregion

            #region General
            if (ddlCategory.SelectedValue == "General")
            {
                int General_age_relaxation = Convert.ToInt32(ds.Rows[0]["General_age_relaxation"].ToString());
                years = years - General_age_relaxation;
                //if (chkHH.Checked == true || chkOH.Checked == true || chkVH.Checked == true)
                //{
                //    int Physical_disability_age_relaxation = Convert.ToInt32(ds.Rows[0]["Physical_disability_age_relaxation"].ToString());
                //    years = years - Physical_disability_age_relaxation;
                //}
                //Changing below if condition in oreder to check max age criteria for updated age relaxation procedure.
                // Added by Umang patel in order to resolve issue no. 'a'                //if (!(years <= max_age))

                if (years <= min_age)
                {
                    lbl_message.Text = "Your age is less than minimum criteria age";
                    return 0;
                }
                if (!(years < max_age || (years == max_age && ((months == 0 && days <= 0) && (months <= 0 && days == 0)))))
                {
                    lbl_message.Text = "Your age is more than maximum criteria age";
                    return 0;
                }
            }
            #endregion

            #region OBC
            if (ddlCategory.SelectedValue == "OBC")
            {
                int Obc_age_relaxation = Convert.ToInt32(ds.Rows[0]["Obc_age_relaxation"].ToString());
                years = years - Obc_age_relaxation;
                //if (chkHH.Checked == true || chkOH.Checked == true || chkVH.Checked == true)
                //{
                //    int Physical_disability_age_relaxation = Convert.ToInt32(ds.Rows[0]["Physical_disability_age_relaxation"].ToString());
                //    years = years - Physical_disability_age_relaxation;
                //}
                //Changing below if condition in oreder to check max age criteria for updated age relaxation procedure.
                // Added by Umang patel in order to resolve issue no. 'a'
                //if (!(years <= max_age))

                if (years <= min_age)
                {
                    lbl_message.Text = "Your age is less than minimum criteria age";
                    return 0;
                }
                if (!(years < max_age || (years == max_age && ((months == 0 && days <= 0) && (months <= 0 && days == 0)))))
                {
                    lbl_message.Text = "Your age is more than maximum criteria age";
                    return 0;
                }
            }
            #endregion

            #region SC
            if (ddlCategory.SelectedValue == "SC")
            {
                int Sc_age_relaxation = Convert.ToInt32(ds.Rows[0]["Sc_age_relaxation"].ToString());
                years = years - Sc_age_relaxation;
                //if (chkHH.Checked == true || chkOH.Checked == true || chkVH.Checked == true)
                //{
                //    int Physical_disability_age_relaxation = Convert.ToInt32(ds.Rows[0]["Physical_disability_age_relaxation"].ToString());
                //    years = years - Physical_disability_age_relaxation;
                //}
                //Changing below if condition in oreder to check max age criteria for updated age relaxation procedure.
                // Added by Umang patel in order to resolve issue no. 'a'
                //if (!(years <= max_age))

                if (years <= min_age)
                {
                    lbl_message.Text = "Your age is less than minimum criteria age";
                    return 0;
                }
                if (!(years < max_age || (years == max_age && ((months == 0 && days <= 0) && (months <= 0 && days == 0)))))
                {
                    lbl_message.Text = "Your age is more than maximum criteria age";
                    return 0;
                }
            }
            #endregion

            #region SC
            if (ddlCategory.SelectedValue == "ST")
            {
                int St_age_relaxation = Convert.ToInt32(ds.Rows[0]["St_age_relaxation"].ToString());
                years = years - St_age_relaxation;
                //if (chkHH.Checked == true || chkOH.Checked == true || chkVH.Checked == true)
                //{
                //    int Physical_disability_age_relaxation = Convert.ToInt32(ds.Rows[0]["Physical_disability_age_relaxation"].ToString());
                //    years = years - Physical_disability_age_relaxation;
                //}
                //Changing below if condition in oreder to check max age criteria for updated age relaxation procedure.
                // Added by Umang patel in order to resolve issue no. 'a'
                //if (!(years <= max_age))

                if (years <= min_age)
                {
                    lbl_message.Text = "Your age is less than minimum criteria age";
                    return 0;
                }
                if (!(years < max_age || (years == max_age && ((months == 0 && days <= 0) && (months <= 0 && days == 0)))))
                {
                    lbl_message.Text = "Your age is more than maximum criteria age";
                    return 0;
                }
            }
            #endregion


            #endregion


            #endregion

            //Added new region validate_percentage for validating percentage.
            //Added by Umang Patel on 02/07/2013 to resolve issue no. 'O' 

            #region Basic Information


            #region Candidate Full Name

            string full_name = "";

            obj_jobapply.Candidate_salutation = lblSalutation.Text.ToString();


            if (txtFirstName.Text == "")
            {
                full_name = "";
            }
            else
            {
                full_name = txtFirstName.Text.ToString();
            }

            if (txtMiddleName.Text == "")
            {
                full_name += " " + "";
            }
            else
            {
                full_name += " " + txtMiddleName.Text.ToString();
            }
            if (txtLastName.Text == "")
            {
                full_name += " " + "";
            }
            else
            {
                full_name += " " + txtLastName.Text.ToString();
            }
            Session["full_name"] = full_name.ToString();
            obj_jobapply.Candidate_full_name = full_name.ToString();

            # endregion

            #region Father Full Name

            string father_full_name = "";

            if (ddlfatherSalutation.SelectedValue == "Select")
            {
                obj_jobapply.Father_salutation = "";
            }
            else
            {
                obj_jobapply.Father_salutation = ddlfatherSalutation.SelectedValue.ToString();
            }


            if (txtFfirstName.Text == "")
            {
                father_full_name = "";
            }
            else
            {
                father_full_name = txtFfirstName.Text.ToString();
            }

            if (txtFmiddleName.Text == "")
            {
                father_full_name += " " + "";
            }
            else
            {
                father_full_name += " " + txtFmiddleName.Text.ToString();
            }
            if (txtFlastname.Text == "")
            {
                father_full_name += " " + "";
            }
            else
            {
                father_full_name += " " + txtFlastname.Text.ToString();
            }
            obj_jobapply.Father_full_name = father_full_name.ToString();



            if (rbtnListGender.SelectedValue == "Male")
            {
                obj_jobapply.Candidate_gender = "M";
            }
            if (rbtnListGender.SelectedValue == "Female")
            {
                obj_jobapply.Candidate_gender = "F";
            }

            if (ddlmaritaialStatus.SelectedValue == "Select")
            {
                obj_jobapply.Candidate_marital_status = "";
            }
            else
            {
                obj_jobapply.Candidate_marital_status = ddlmaritaialStatus.SelectedValue.ToString();
            }

            # endregion

            #region Husband Full Name

            string Husband_full_name = "";

            if (ddlHusbandSatutaion.SelectedValue == "Select")
            {
                obj_jobapply.Husband_salutation = "";
            }
            else
            {
                obj_jobapply.Husband_salutation = ddlHusbandSatutaion.SelectedValue.ToString();
            }

            if (txtHfirstName.Text == "")
            {
                Husband_full_name = "";
            }
            else
            {
                Husband_full_name = txtHfirstName.Text.ToString();
            }

            if (txtHmName.Text == "")
            {
                Husband_full_name += " " + "";
            }
            else
            {
                Husband_full_name += " " + txtHmName.Text.ToString();
            }

            if (txtHlastNmae.Text == "")
            {
                Husband_full_name += " " + "";
            }
            else
            {
                Husband_full_name += " " + txtHlastNmae.Text.ToString();
            }
            if (ddlmaritaialStatus.SelectedValue == "Married" && rbtnListGender.SelectedValue == "Female")
            {
                obj_jobapply.Candidate_husband_Name = Husband_full_name.ToString();
            }
            else
            {
                obj_jobapply.Candidate_husband_Name = "";
            }

            if (ddl_states.SelectedValue == "Select")
            {
                obj_jobapply.State_of_domicile = "";
            }
            else
            {
                obj_jobapply.State_of_domicile = ddl_states.SelectedValue.ToString();
            }

            if (lbl_nationality.Text == "")
            {
                obj_jobapply.Candidate_nationality = "";
            }
            else
            {
                obj_jobapply.Candidate_nationality = lbl_nationality.Text.ToString();
            }

            if (txtEmployementExchangeNo.Text == "")
            {
                obj_jobapply.Employment_exchane_no = "";
            }
            else
            {
                obj_jobapply.Employment_exchane_no = txtEmployementExchangeNo.Text.ToString();
            }



            #endregion



            #region GATE Score of year 2013 or 2014
            if (txtGatereg.Text == "")
            {
                obj_jobapply.Gate_reg_no = "";
            }
            else
            {
                obj_jobapply.Gate_reg_no = txtGatereg.Text.ToString();
            }



            #endregion

            #region Age Relaxation
            string dob_date = txtdob.Text;

            obj_jobapply.Candidate_DOB = objdal.DateConvert(dob_date);
            if (ddlReligion.SelectedValue == "Select")
            {
                obj_jobapply.Candidate_religion = "";
            }
            else if (ddlReligion.SelectedValue == "Others")
            {
                string religion = txtOtherReligion.Text.ToString();
                obj_jobapply.Candidate_religion = ddlReligion.SelectedValue + "," + txtOtherReligion.Text.ToString();
            }
            else
            {
                obj_jobapply.Candidate_religion = ddlReligion.SelectedValue.ToString();
            }

            obj_jobapply.Age_as_on = hf_age.Value.ToString();
            lbl_age.Text = hf_age.Value.ToString();
            obj_jobapply.Candidate_category = ddlCategory.SelectedValue.ToString();

            if (chkExServiceman.Checked == true)
            {
                obj_jobapply.Ex_serviceman = "Y";
            }
            else
            {
                obj_jobapply.Ex_serviceman = "N";
            }

            if (chkMDL.Checked == true)
            {
                obj_jobapply.Employee_of_mdl = "Y";
            }
            else
            {
                obj_jobapply.Employee_of_mdl = "N";
            }

            if (!string.IsNullOrEmpty(hf_age_relaxation.Value.ToString()))
            {
                obj_jobapply.Age_relaxation_sought = hf_age_relaxation.Value.ToString();
            }
            else
            {
                obj_jobapply.Age_relaxation_sought = "";

            }

            if (txtexserviceman.Text == "")
            {
                obj_jobapply.Exserviceman_exprience = DBNull.Value;
            }
            else
            {
                obj_jobapply.Exserviceman_exprience = txtexserviceman.Text.ToString();
            }

            if (txtexserviceman.Text == "")
            {
                obj_jobapply.MDL_empid = DBNull.Value;
            }
            else
            {
                obj_jobapply.MDL_empid = txtmdlempid.Text.ToString();
            }

            #endregion

            #endregion
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return 1;
    }
    public void showError(string error)
    {
        //Response.Write(error.ToString());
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
                string s_path = Server.MapPath("writereaddata/");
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
    protected void ddlReligion_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string age = hf_age.Value;
            lbl_age.Text = age;
            if (ddlReligion.SelectedValue == "Others")
            {
                txtOtherReligion.Visible = true;
            }
            else
            {
                txtOtherReligion.Visible = false;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddlpostapplied_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlpostapplied.SelectedValue == "Yes")
            {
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

    protected void chkVH_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            ddlCategory_SelectedIndexChanged(sender, e);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void chkOH_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            ddlCategory_SelectedIndexChanged(sender, e);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void Category_relaxation()
    {
        try
        {
            DataSet ds = obj_JobUser.GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"].ToString()));
            string[] get_post_id;
            get_post_id = (ds.Tables[0].Rows[0]["post_only_for"].ToString()).Split(',');

            if (ddlCategory.SelectedValue == "Select")
            {
                lbl_rex.Text = "0";
            }

            #region general
            if (ddlCategory.SelectedValue == "General")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "general")
                    {
                        if (ds.Tables[0].Rows[0]["General_fees"].ToString() == null || ds.Tables[0].Rows[0]["General_fees"].ToString() == "" || ds.Tables[0].Rows[0]["General_fees"].ToString() == "0")
                        {

                        }
                        else
                        {
                            if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH" || ddl_disabilityType.SelectedItem.Text == "IA" || ddl_disabilityType.SelectedItem.Text == "MD")
                            {

                            }
                            else
                            {

                            }
                        }
                    }
                }

                if (rbtnphysicalDetails.SelectedValue.ToString() == "No")
                {
                    lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["General_age_relaxation"].ToString();
                }
                else
                {
                    if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH" || ddl_disabilityType.SelectedItem.Text == "IA" || ddl_disabilityType.SelectedItem.Text == "MD")
                    {
                        lbl_rex.Text = hf_rex.Value = (10 + Convert.ToInt32(ds.Tables[0].Rows[0]["General_age_relaxation"])).ToString();
                    }
                    else
                    {
                        lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["General_age_relaxation"].ToString();
                    }
                }
            }
            #endregion

            #region OBC
            if (ddlCategory.SelectedValue == "OBC")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "obc")
                    {
                        if (ds.Tables[0].Rows[0]["Obc_fees"].ToString() == null || ds.Tables[0].Rows[0]["Obc_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Obc_fees"].ToString() == "0")
                        {
                            //    details.Visible = false;
                        }
                        else
                        {
                            //  details.Visible = true;
                            if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH" || ddl_disabilityType.SelectedItem.Text == "IA" || ddl_disabilityType.SelectedItem.Text == "MD")
                            {
                                //    lbl_amount.Text = "0";
                                Session["lbl_amount"] = "0";
                            }
                            else
                            {
                                //  lbl_amount.Text = ds.Tables[0].Rows[0]["Obc_fees"].ToString();
                                Session["lbl_amount"] = ds.Tables[0].Rows[0]["Obc_fees"].ToString();
                            }
                        }
                    }

                }
                if (rbtnphysicalDetails.SelectedValue.ToString() == "No")
                {
                    lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["Obc_age_relaxation"].ToString();
                }
                else
                {

                    if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH" || ddl_disabilityType.SelectedItem.Text == "IA" || ddl_disabilityType.SelectedItem.Text == "MD")
                    {
                        lbl_rex.Text = hf_rex.Value = (10 + Convert.ToInt32(ds.Tables[0].Rows[0]["Obc_age_relaxation"])).ToString();
                    }
                    else
                    {
                        lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["Obc_age_relaxation"].ToString();
                    }
                }

            }
            #endregion

            #region SC
            if (ddlCategory.SelectedValue == "SC")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "sc")
                    {
                        if (ds.Tables[0].Rows[0]["Sc_fees"].ToString() == null || ds.Tables[0].Rows[0]["Sc_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Sc_fees"].ToString() == "0")
                        {
                            //   details.Visible = false;
                        }
                        else
                        {
                            // details.Visible = true;
                            //lbl_amount.Text = ds.Tables[0].Rows[0]["Sc_fees"].ToString();
                            Session["lbl_amount"] = ds.Tables[0].Rows[0]["Sc_fees"].ToString();
                        }
                    }

                }

                if (rbtnphysicalDetails.SelectedValue.ToString() == "No")
                {
                    lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["Sc_age_relaxation"].ToString();
                }
                else
                {

                    if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH" || ddl_disabilityType.SelectedItem.Text == "IA" || ddl_disabilityType.SelectedItem.Text == "MD")
                    {
                        lbl_rex.Text = hf_rex.Value = (10 + Convert.ToInt32(ds.Tables[0].Rows[0]["Sc_age_relaxation"])).ToString();
                    }
                    else
                    {
                        lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["Sc_age_relaxation"].ToString();
                    }
                }
                //else
                //{
                //    ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('No Seat for SC');", true);
                //    ddlCategory.SelectedIndex = 0;
                //    details.Visible = false;
                //}
            }
            #endregion

            #region ST
            if (ddlCategory.SelectedValue == "ST")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "st")
                    {
                        if (ds.Tables[0].Rows[0]["St_fees"].ToString() == null || ds.Tables[0].Rows[0]["St_fees"].ToString() == "" || ds.Tables[0].Rows[0]["St_fees"].ToString() == "0")
                        {
                            //details.Visible = false;
                        }
                        else
                        {
                            Session["lbl_amount"] = ds.Tables[0].Rows[0]["St_fees"].ToString();
                        }
                    }

                }
                if (rbtnphysicalDetails.SelectedValue.ToString() == "No")
                {
                    lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["St_age_relaxation"].ToString();
                }
                else
                {
                    if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH" || ddl_disabilityType.SelectedItem.Text == "IA" || ddl_disabilityType.SelectedItem.Text == "MD")
                    {
                        lbl_rex.Text = hf_rex.Value = (10 + Convert.ToInt32(ds.Tables[0].Rows[0]["St_age_relaxation"])).ToString();
                    }
                    else
                    {
                        lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["St_age_relaxation"].ToString();
                    }
                }

            }
            #endregion


            #region EWS Category

            if (ddlCategory.SelectedValue == "EWS")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "ews")
                    {
                        if (ds.Tables[0].Rows[0]["EWS_Category_fees"].ToString() == null || ds.Tables[0].Rows[0]["EWS_Category_fees"].ToString() == "" || ds.Tables[0].Rows[0]["EWS_Category_fees"].ToString() == "0")
                        {
                            //details.Visible = false;
                        }
                        else
                        {
                            Session["lbl_amount"] = ds.Tables[0].Rows[0]["EWS_Category_fees"].ToString();
                        }
                    }

                }
                if (rbtnphysicalDetails.SelectedValue.ToString() == "No")
                {
                    lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["EWS_Category_age_relaxation"].ToString();
                }
                else
                {
                    if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH" || ddl_disabilityType.SelectedItem.Text == "IA" || ddl_disabilityType.SelectedItem.Text == "MD")
                    {
                        lbl_rex.Text = hf_rex.Value = (10 + Convert.ToInt32(ds.Tables[0].Rows[0]["EWS_Category_age_relaxation"])).ToString();
                    }
                    else
                    {
                        lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["EWS_Category_age_relaxation"].ToString();
                    }
                }

            }

            #endregion

            #region Exserviceman

            if (chkExServiceman.Checked == true)
            {
                if (ddlCategory.SelectedValue == "General" || ddlCategory.SelectedValue == "OBC" || ddlCategory.SelectedValue == "SC" || ddlCategory.SelectedValue == "ST" || ddlCategory.SelectedValue == "EWS")
                {
                    lbl_rex.Text = hf_rex.Value = (Convert.ToInt32(hf_rex.Value) + Convert.ToInt32(txtexserviceman.Text) + 3).ToString();
                }
            }

            #endregion

            #region MDL Empolyee
            if (chkMDL.Checked == true)
            {
                if (ddlCategory.SelectedValue == "General" || ddlCategory.SelectedValue == "OBC" || ddlCategory.SelectedValue == "SC" || ddlCategory.SelectedValue == "ST" || ddlCategory.SelectedValue == "EWS")
                {
                    lbl_rex.Text = hf_rex.Value = (Convert.ToInt32(hf_rex.Value) + Convert.ToInt32(ds.Tables[0].Rows[0]["MDL_age_relaxation"])).ToString();
                }
            }
            #endregion

            #region MDL Apprentice
            if (rbtnApprentice.SelectedValue == "Y")
            {
                lbl_rex.Text = hf_rex.Value = (Convert.ToInt32(hf_rex.Value) + Convert.ToInt32(txt_Apprentice.Text)).ToString();
				//int rexValue = string.IsNullOrEmpty(hf_rex.Value) ? 0 : Convert.ToInt32(hf_rex.Value);
				//int apprenticeValue = string.IsNullOrEmpty(txt_Apprentice.Text) ? 0 : Convert.ToInt32(txt_Apprentice.Text);

				//// Calculate the new value
				//int total = rexValue + apprenticeValue;

				//// Set the calculated value back to the label and hidden field
				//lbl_rex.Text = hf_rex.Value = total.ToString();
            }
            #endregion

         


            #region age_rex_update
            if (ddlCategory.SelectedValue != "Select")
            {
				if(rbtn_Shipbuilding.SelectedValue != "Y" && chkMDL.Checked != true){
					string dob = txtdob.Text;
					string age_on = hf_age_on.Value;
					int max = Convert.ToInt32(hf_age_max1.Value) + Convert.ToInt32(lbl_rex.Text);
					int min = Convert.ToInt32(hf_age_min1.Value);
					int upperAgeAfterRelax = Convert.ToInt32(hf_upperAgeAfterRelax.Value);
					string a = GetRelax(dob, age_on, max, min, upperAgeAfterRelax);
					if (a == "NO")
					{
						lbl_age_category.Text = "Eligible";
						//lbl_age_category.Text = a + ", Dob " + dob;
						lbl_age_category.Visible = true;
						btnSubmit.Visible = true;
					}
					else
					{
						lbl_age_category.Text = "Age Limit exceeds.<br>You are not eligible for this Job Post.";
						//lbl_age_category.Text = a + "Dob " + dob;
						btnSubmit.Visible = false;
					}
				}
            }
            else
            {
                lbl_age_category.Text = "";
            }
            #endregion
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void Category_Jobs()
    {
        try
        {
            DataSet ds = obj_JobUser.GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"].ToString()));
            string[] get_post_id;
            string get_post_chk = "";
            if (ddlCategory.SelectedValue != "Select")
            {
                get_post_chk = ddlCategory.SelectedValue.ToLower();
               // get_post_chk = "Y";

                if (ds.Tables[0].Rows.Count > 0)
                {
                    get_post_id = (ds.Tables[0].Rows[0]["post_only_for"].ToString()).Split(',');
                    for (int i = 0; i < get_post_id.Length; i++)
                    {
                        if (get_post_id[i] == get_post_chk)
                        {
                            count3++;
                        }
                    }
                }

                if (count3 == 0)
                {
                    lbl_age_category.Visible = false;
                    lbl_job_post_for.Text = "Job does not fall under this category";
                    btnSubmit.Visible = false;
                    ddlCategory.Visible = false;
                

                }
                else
                {
                    lbl_job_post_for.Text = "";
                    //btnSubmit.Visible = true;
                   // ddlCategory.Visible = true;
                }
                count3 = 0;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlCategory.SelectedItem.Text == "SC")
            { hideOET.Visible = true; }
            else if (ddlCategory.SelectedItem.Text == "General")
            { hideOET.Visible = false; }
            else if (ddlCategory.SelectedItem.Text == "OBC")
            { hideOET.Visible = false; }
            else if (ddlCategory.SelectedItem.Text == "ST")
            { hideOET.Visible = true; }
            else if (ddlCategory.SelectedItem.Text == "EWS")
            { hideOET.Visible = false; }

            string age = hf_age.Value;
            lbl_age.Text = age;
            Category_relaxation();
            Category_Jobs();
			
			if (rbtn_Shipbuilding.SelectedValue == "Y" && chkMDL.Checked)
			{

			}
			else {
				checkAgerelaxation();
			}
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void chkHH_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            ddlCategory_SelectedIndexChanged(sender, e);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void chkExServiceman_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            rbtn_ex_ServicemenType.ClearSelection();
            if (chkExServiceman.Checked == true)
            {
                txtexserviceman.Visible = true;
                lbl_ex_years.Visible = true;
                ex_ServicemenType.Visible = true;
                ddlCategory_SelectedIndexChanged(sender, e);
            }
            else
            {
                txtexserviceman.Visible = false;
                lbl_ex_years.Visible = false;
                ex_ServicemenType.Visible = false;
                ex_Servicemen_last_year_service.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void chkMDL_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            txtmdlempid.Visible = chkMDL.Checked;
            lblmdlempid.Visible = chkMDL.Checked;
            reqmdlempid.Visible = chkMDL.Checked;
            reqmdlempid.Enabled = chkMDL.Checked;


            ddlCategory_SelectedIndexChanged(sender, e);

            if (chkMDL.Checked)
			{
				tr_action.Visible = true;
				if (rbtn_Shipbuilding.SelectedValue == "Y")
				{

					btnSubmit.Visible = true;
					tr_lbl_age_relaxation.Visible = false;
					tr_Eligible.Visible = false;

				}
				else {
					tr_lbl_age_relaxation.Visible = true;
					checkAgerelaxation();
				}
			}
			else
			{
				tr_action.Visible = false;
				tr_lbl_age_relaxation.Visible = false;
				checkAgerelaxation();
			}


        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void rbtnListGender_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string age = hf_age.Value;
            lbl_age.Text = age;
            if (rbtnListGender.SelectedValue == "Female")
            {
                if (ddlmaritaialStatus.SelectedValue == "Married")
                {
                    Husband_details.Visible = true;
                }
                else
                {
                    Husband_details.Visible = false;
                }
            }
            else
            {
                Husband_details.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddlmaritaialStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string age = hf_age.Value;
            lbl_age.Text = age;
            if (ddlmaritaialStatus.SelectedValue == "Married")
            {
                if (rbtnListGender.SelectedValue == "Female")
                {
                    Husband_details.Visible = true;
                }
                else
                {
                    Husband_details.Visible = false;
                }
            }
            else
            {
                Husband_details.Visible = false;
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    [System.Web.Services.WebMethod]
    public static string GetAge(string args, string age_on)
    {
        try
        {
            int years = -1, months = -1, days = -1;
            string[] tempdate = args.Split('/');
            string date = "";
            if (tempdate.Length == 3)
            {
                string dd = tempdate[0];
                string mm = tempdate[1];
                string yy = tempdate[2];
                yy = yy.Substring(0, 4);
                date = mm + "/" + dd + "/" + yy;
            }
            string[] tempdate1 = age_on.Split('/');
            string age_on1 = "";
            if (tempdate.Length == 3)
            {
                string dd = tempdate1[0];
                string mm = tempdate1[1];
                string yy = tempdate1[2];
                yy = yy.Substring(0, 4);
                age_on1 = dd + "/" + mm + "/" + yy;
            }
            string msg = "Invalid date of birth";
            DateTime birthDate = Convert.ToDateTime(date);
            DateTime age_cal_on = Convert.ToDateTime(age_on1);
            if (birthDate >= DateTime.Today)
            {

                return msg;
            }
            TimeSpanToDate(age_cal_on, birthDate, out years, out months, out days);
            msg = "Age on " + age_cal_on.ToString("dd/MMM/yyyy") + " is " + years.ToString() + " Years " + months.ToString() + " Months " + days.ToString() + " Days ";

            return msg;
        }
        catch (Exception ex)
        {
            return "";
        }
    }

    public static void TimeSpanToDate(DateTime d1, DateTime d2, out int years, out int months, out int days)
    {
        if (d1 < d2)
        {
            DateTime d3 = d2;
            d2 = d1;
            d1 = d3;
        }

        // compute difference in total months
        months = 12 * (d1.Year - d2.Year) + (d1.Month - d2.Month);

        // based upon the 'days',
        // adjust months & compute actual days difference
        if (d1.Day < d2.Day)
        {
            months--;
            days = DateTime.DaysInMonth(d2.Year, d2.Month) - d2.Day + d1.Day;
        }
        else
        {
            days = d1.Day - d2.Day;
        }
        // compute years & actual months
        years = months / 12;
        months -= years * 12;
    }

    private void ClearControl(Control control)//-------------------Clear form fields--------------------
    {
        try
        {
            var textbox = control as TextBox;
            if (textbox != null)
                textbox.Text = string.Empty;
            var dropDownList = control as DropDownList;
            if (dropDownList != null)
                dropDownList.SelectedIndex = 0;
            foreach (Control childControl in control.Controls)
            {
                ClearControl(childControl);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    [System.Web.Services.WebMethod]
    public static string GetRelax(string args, string age_on, int max, int min, int upperAgeAfterRelax)
    {
        try
        {
            int years = -1, months = -1, days = -1;
            string dd = "";
            string mm = "";

            string yy = "";
            string[] tempdate = args.Split('/');
            string date = "";
            if (tempdate.Length == 3)
            {
               dd = tempdate[0];
               mm = tempdate[1];
               yy = tempdate[2];
               yy = yy.Substring(0, 4);
               date = mm + "/" + dd + "/" + yy;
            }

            string msg = "0";
            DateTime birthDate = Convert.ToDateTime(date);
            DateTime age_cal_on = Convert.ToDateTime(age_on);

            // dd = Convert.ToDateTime(args).ToString("dd");
            // mm = Convert.ToDateTime(args).ToString("MM");
            // yy = Convert.ToDateTime(args).ToString("yyyy");

            if (birthDate >= DateTime.Today)
            {
                return msg;
            }

            TimeSpanToDate(age_cal_on, birthDate, out years, out months, out days);

            if (years < min)
            {
                msg = "Minimum age criteria not fulfilled.";
                return msg;
            }

            if (years > upperAgeAfterRelax)
            {
                msg = "Minimum age criteria not fulfilled.";
                return msg;
            }


            if (years < max || (years == max && ((months == 0 && days <= 0) && (months <= 0 && days == 0))))
            {
                msg = "NO";
            }
            else
            {
                string dd1 = "";
                string mm1 = "";
                //string[] tempdate1 = age_on.Split('/');
                if (age_on != "")
                {
                    mm1 = Convert.ToDateTime(age_on).ToString("MM");
                    dd1 = Convert.ToDateTime(age_on).ToString("dd");
                    //mm1 = tempdate1[0];
                    //dd1 = tempdate1[1];
                    if (Convert.ToInt32(dd) == Convert.ToInt32(dd1) && Convert.ToInt32(mm) == Convert.ToInt32(mm1))
                    {
                        msg = Convert.ToString((years - max == 0) ? "" : Convert.ToString((years - max == 1) ? "1 Year " : Convert.ToString(years - max) + " Years "));
                        msg = Convert.ToString((months == 0) ? msg : Convert.ToString((months == 1) ? msg + "1 Month " : msg + Convert.ToString(months) + " Months "));
                        msg = Convert.ToString((days == 0) ? msg : Convert.ToString((days == 1) ? msg + "1 Day " : msg + Convert.ToString(days) + " Days "));
                    }
                    else
                    {
                        msg = Convert.ToString((years - max == 0) ? "" : Convert.ToString((years - max == 1) ? "1 Year " : Convert.ToString(years - max) + " Years "));
                        msg = Convert.ToString((months == 0) ? msg : Convert.ToString((months == 1) ? msg + "1 Month " : msg + Convert.ToString(months) + " Months "));
                        msg = Convert.ToString((days == 0) ? msg : Convert.ToString((days == 1) ? msg + "1 Day " : msg + Convert.ToString(days) + " Days "));
                    }
                }
            }

            return msg;
        }
        catch (Exception ex)
        {
            return ex.ToString();
        }
    }

    public string CreateRandomCode(int codeCount, string id)
    {
        string randomCode = System.Text.RegularExpressions.Regex.Replace(Guid.NewGuid().ToString(), "[^0-9a-zA-Z]+", "");
        if (randomCode.Length < codeCount)
        {
            randomCode = CreateRandomCode(codeCount, id);
        }
        else
        {
            randomCode = randomCode.Substring(0, codeCount);
        }
        string result = objdal.ExecScal("select COUNT(*) from dbo_mdl.tbl_job_apply where Job_apply_id='MDL" + id + randomCode + "'");
        if (!result.Equals("0"))
        {
            randomCode = CreateRandomCode(codeCount, id);
        }
        return randomCode;
    }

    protected void btn_preview_Click(object sender, EventArgs e)
    {
        try
        {
            lbl_message.Text = "";
            int c = Insert_data();
            if (c == 0)
                return;
            if (Session["success_id"] == null || Session["success_id"].ToString() == "" || Session["success_id"].ToString() == "0")
            {
                string ref_no = Session["ref_no"].ToString();
                string Job_id = objdal.Decode(Session["Job_id"].ToString()).ToString();
                string result = objdal.ExecScal("select COUNT(*) from dbo_mdl.tbl_job_apply where Job_apply_id='" + ref_no + "'");
                if (!result.Equals("0"))
                {
                    ref_no = "MDL" + Job_id + CreateRandomCode(8, Job_id);
                    Session["ref_no"] = ref_no;
                }
                obj_jobapply.Inserttbl_job_apply();
                if (obj_jobapply.Success == 1 || Session["isupdate"].ToString() == "1")
                {
                    string success1 = "";
                    if (Session["isupdate"].ToString() == "1")
                    {
                        Session["success_id"] = Session["Id_status"].ToString();
                        success1 = Session["Id_status"].ToString();
                    }
                    else
                    {
                        Session["success_id"] = obj_jobapply.Success1.ToString();
                        success1 = obj_jobapply.Success1.ToString();

                    }
                    Response.Redirect("preview.aspx?id=" + success1.ToString() + " ", "_blank", "menubar = 0, scrollbars = 1, width = 900, height = 600, top = 10");
                }
                else if (obj_jobapply.Success == 2)
                {
                    lbl_message.ForeColor = Color.Maroon;
                    lbl_message.Text = "Email Id already exist for this job";
                }
            }
            else
            {
                int Apply_id = Convert.ToInt32(Session["success_id"]);
                obj_jobapply.Id = Apply_id;
                obj_jobapply.Updatetbl_job_apply_preview();
                if (obj_jobapply.Success == 1)
                {
                    Response.Redirect("preview.aspx?id=" + Session["success_id"].ToString() + " ", "_blank", "menubar = 0, scrollbars = 1, width = 900, height = 600, top = 10");
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private string getfile_sign(FileUpload Filecontrol)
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
                string sign = "Sign";
                string fname = dt.ToString().Replace("/", "");
                fname = fname.ToString().Replace(":", "");
                fname = fname.ToString().Replace(" ", "");
                file = sign + fname + filename + extenssion;
                //Storing the uploaded file in tour folder in the project on the server
                string s_path = Server.MapPath("writereaddata/");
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

    protected string total_exp_day(DateTime fdate, DateTime tdate, int total)
    {
        DateTime dTFrom, dTo;
        int NoofDays = 0;
        string sFrom = fdate.ToString();
        string sTo = tdate.ToString();
        if (DateTime.TryParse(sFrom, out dTFrom) && DateTime.TryParse(sTo, out dTo))
        {
            TimeSpan ts = dTo.Subtract(dTFrom);
            NoofDays = ts.Days;
        }
        total = total == 0 ? 0 + NoofDays : total + NoofDays;
        return total.ToString();
    }

    protected string check_exp(int total)
    {
        string a = "";
        string b = "";
        string c = "";
        int NoofDays = total;
        if (NoofDays >= 366)
        {
            a = Convert.ToString(Math.Floor(Convert.ToDouble(NoofDays / 365)));
            NoofDays = (NoofDays % 365);
        }

        if (total > 31 && NoofDays < 366)
        {
            b = Convert.ToString(Math.Floor(Convert.ToDouble(NoofDays / 30.4375)));
            NoofDays = Convert.ToInt32(NoofDays % 30.4375);


        }
        if (NoofDays < 31)
        {
            c = Convert.ToString(NoofDays);
        }

        string total_exp = a + "," + b + "," + c;

        return total_exp.ToString();

    }

    protected void btn_update_Click(object sender, EventArgs e)
    {
        try
        {
            string str_job_apply_id = Session["App_id"].ToString();
            obj_jobapply.Job_apply_id = str_job_apply_id;
            obj_jobapply.Id = Convert.ToInt32(Session["Job_id"]);
            obj_jobapply.Job_id = Convert.ToInt32(Session["jobid"]);
            int c = Insert_data();
            if (c == 0)
                return;
            obj_jobapply.Updatetbl_job_apply_by_Job_apply_id();
            lbl_message.Text = "Updated Successfully";
            //validate_mail(str_job_apply_id);
            ClearControl(this);
            Response.Redirect("AfterRegistrationPage.aspx?ref=" + objdal.Encode(str_job_apply_id), false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }


    }

    protected void rbtnphysicalDetails_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtnphysicalDetails.SelectedValue.ToString() == "Yes")
        {
            BindPhysicalDisabilityPercentage();
            PhysicalDetail.Visible = true;
            tr_scribe.Visible = true;
        }
        else
        {
            tr_scribe.Visible = false;
            PhysicalDetail.Visible = false;
            ddl_Percentage_disability.ClearSelection();
            ddl_disabilityType.ClearSelection();
        }
    }

    protected void rbtn_ex_ServicemenType_SelectedIndexChanged(object sender, EventArgs e)
    {
        txt_date_last_year_service.Text = string.Empty;

        if (rbtn_ex_ServicemenType.SelectedValue.ToString() == "Last Year Of Service")
        {
            ex_Servicemen_last_year_service.Visible = true;
        }
        else
        {
            ex_Servicemen_last_year_service.Visible = false;
        }
    }

    private void bindstate_domicile()
    {
        DataSet ds = objJob.Get_Approved_States();
        ddl_states.Items.Add(new ListItem("Select", "0"));
        foreach (DataRow dr in ds.Tables[0].Rows)
        {
            ddl_states.Items.Add(new ListItem(dr["state_name"].ToString(), dr["ID"].ToString()));
        }
    }

    private void bindBasicInfo()
    {
        string reg_id = Session["reg_id"].ToString();
        #region
        DataSet ds = obj_JobUser.GetUserData(reg_id);
        if (ds.Tables[0].Rows.Count > 0)
        {

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Is_work_in_shipbuilding_industry"].ToString()))
            {
                rbtn_Shipbuilding.SelectedValue = ds.Tables[0].Rows[0]["Is_work_in_shipbuilding_industry"].ToString();
                if (ds.Tables[0].Rows[0]["Is_work_in_shipbuilding_industry"].ToString().Trim()=="Y")
                {
                    tr_MDL_Employee.Visible = true;
                }
                else
                {
                    tr_MDL_Employee.Visible = false;
                }
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Apprentice_Start_Date"].ToString()))
            {
                txtAppStartDuration.Text = ds.Tables[0].Rows[0]["Apprentice_Start_Date"].ToString();
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Apprentice_End_Date"].ToString()))
            {
                txtAppEndDuration.Text = ds.Tables[0].Rows[0]["Apprentice_End_Date"].ToString();
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Apprentice_Duration"].ToString()))
            {
                txt_Apprentice.Text = ds.Tables[0].Rows[0]["Apprentice_Duration"].ToString();
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Driving_License_Number"].ToString()))
            {
                txt_DrivingLicenseNumber.Text = ds.Tables[0].Rows[0]["Driving_License_Number"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["salutation"].ToString()))
            {
                lblSalutation.Text = ds.Tables[0].Rows[0]["salutation"].ToString();
                // ddlSalutation.Items.FindByValue(ds.Tables[0].Rows[0]["salutation"].ToString()).Selected = true;
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["gender"].ToString()))
            {
                //rbtnListGender.Enabled = false;
                rbtnListGender.SelectedValue = ds.Tables[0].Rows[0]["gender"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["first_name"].ToString()))
            {
                txtFirstName.Text = ds.Tables[0].Rows[0]["first_name"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["middle_name"].ToString()))
            {
                txtMiddleName.Text = ds.Tables[0].Rows[0]["middle_name"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["last_name"].ToString()))
            {
                txtLastName.Text = ds.Tables[0].Rows[0]["last_name"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["date_of_birth"].ToString()))
            {
                
               txtdob.Text = ds.Tables[0].Rows[0]["date_of_birth"].ToString();
                 //txtdob.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["date_of_birth"]).ToString("yyyy-MM-dd");
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["primary_email"].ToString()))
            {
                txt_emailid.Text = ds.Tables[0].Rows[0]["primary_email"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["alternate_email"].ToString()))
            {
                txt_alternate_emailid.Text = ds.Tables[0].Rows[0]["alternate_email"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["mobile_no"].ToString()))
            {
                txt_mobile_no.Text = ds.Tables[0].Rows[0]["mobile_no"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["alternate_mobile_no"].ToString()))
            {
                txt_alternate_mobile_no.Text = ds.Tables[0].Rows[0]["alternate_mobile_no"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Father_salutation"].ToString()))
            {
                ddlfatherSalutation.Items.FindByText(ds.Tables[0].Rows[0]["Father_salutation"].ToString()).Selected = true;
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Father_First_Name"].ToString()))
            {
                txtFfirstName.Text = ds.Tables[0].Rows[0]["Father_First_Name"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Father_Middle_Name"].ToString()))
            {
                txtFmiddleName.Text = ds.Tables[0].Rows[0]["Father_Middle_Name"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Father_Last_Name"].ToString()))
            {
                txtFlastname.Text = ds.Tables[0].Rows[0]["Father_Last_Name"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["IsApplied"].ToString()))
            {
                ddlpostapplied.Items.FindByText(ds.Tables[0].Rows[0]["IsApplied"].ToString()).Selected = true;
            }
            if (ddlpostapplied.SelectedValue == "Yes")
            {
                Panel1.Visible = true;
            }
            else
            {
                Panel1.Visible = false;
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Adv_Ref_No"].ToString()))
            {
                txt_prev_advt_ref_no.Text = ds.Tables[0].Rows[0]["Adv_Ref_No"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Post_Applied_for"].ToString()))
            {
                txt_prev_job_title.Text = ds.Tables[0].Rows[0]["Post_Applied_for"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["gender"].ToString()))
            {
                rbtnListGender.Items.FindByText(ds.Tables[0].Rows[0]["gender"].ToString()).Selected = true;
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Marital_Status"].ToString()))
            {
                ddlmaritaialStatus.Items.FindByText(ds.Tables[0].Rows[0]["Marital_Status"].ToString()).Selected = true;
                if (rbtnListGender.SelectedValue == "Female")
                {
                    if (ddlmaritaialStatus.SelectedValue == "Married")
                    {
                        Husband_details.Visible = true;
                    }
                    else
                    {
                        Husband_details.Visible = false;
                    }
                }
                else
                {
                    Husband_details.Visible = false;
                }
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Husband_Salutation"].ToString()))
            {
                ddlHusbandSatutaion.Items.FindByText(ds.Tables[0].Rows[0]["Husband_Salutation"].ToString()).Selected = true;
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ex_Service_DateOfRetirement"].ToString()))
            {
                // txt_date_last_year_service.Text = ds.Tables[0].Rows[0]["ex_Service_DateOfRetirement"].ToString();

                string[] date = ds.Tables[0].Rows[0]["ex_Service_DateOfRetirement"].ToString().Split('/');
                if (date[2].ToString() == "1900")
                {
                    txt_date_last_year_service.Text = "";
                }
                else
                {
                    txt_date_last_year_service.Text = ds.Tables[0].Rows[0]["ex_Service_DateOfRetirement"].ToString();
                }
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Husband_First_Name"].ToString()))
            {
                txtHfirstName.Text = ds.Tables[0].Rows[0]["Husband_First_Name"].ToString();
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Husband_Middle_Name"].ToString()))
            {
                txtHmName.Text = ds.Tables[0].Rows[0]["Husband_Middle_Name"].ToString();
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Husband_Last_Name"].ToString()))
            {
                txtHlastNmae.Text = ds.Tables[0].Rows[0]["Husband_Last_Name"].ToString();
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["State_of_Domicile"].ToString()))
            {
                ddl_states.Items.FindByText(ds.Tables[0].Rows[0]["State_of_Domicile"].ToString()).Selected = true;
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Emp_Exchange_No"].ToString()))
            {
                txtEmployementExchangeNo.Text = ds.Tables[0].Rows[0]["Emp_Exchange_No"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ESIC_No_NE"].ToString()))
            {
                txtESIC.Text = ds.Tables[0].Rows[0]["ESIC_No_NE"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["OtherReligion"].ToString()))
            {
                txtOtherReligion.Text = ds.Tables[0].Rows[0]["OtherReligion"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Caste_NE"].ToString()))
            {
                ddlCaste.Items.FindByValue(ds.Tables[0].Rows[0]["Caste_NE"].ToString()).Selected = true;
            }

            //if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Category"].ToString()))
            //{
            //    ddlCategory.Items.FindByText(ds.Tables[0].Rows[0]["Category"].ToString()).Selected = true;
            //}

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Religion"].ToString()))
            {
                ddlReligion.Items.FindByText(ds.Tables[0].Rows[0]["Religion"].ToString()).Selected = true;
            }


            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Person_With_Disability"].ToString()))
            {
                if (ds.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y")
                {
                    BindPhysicalDisabilityPercentage();
                    rbtnphysicalDetails.Items.FindByText("Yes").Selected = true;
                    PhysicalDetail.Visible = true;
                    tr_scribe.Visible = true;

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Scribe_sts"].ToString()))
                    {
                        rbtn_Scribe.SelectedValue = ds.Tables[0].Rows[0]["Scribe_sts"].ToString().Trim();
                    }
                }
                else
                {
                    tr_scribe.Visible = false;
                    rbtnphysicalDetails.Items.FindByText("No").Selected = true;
                    PhysicalDetail.Visible = false;

                    ddl_disabilityType.ClearSelection();
                    ddl_Percentage_disability.Items.Clear();
                    //ddl_disabilityType.Items.FindByText("Select").Selected = true;
                }
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Disability_Type"].ToString()))
            {
                ddl_disabilityType.Items.FindByText(ds.Tables[0].Rows[0]["Disability_Type"].ToString()).Selected = true;
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Disability_Percentage"].ToString()))
            {
                ddl_Percentage_disability.Items.Clear();
                ddl_Percentage_disability.Items.Add(new ListItem("Select", "0"));

                for (int i = 0; i < 100; i++)
                {
                    ddl_Percentage_disability.Items.Add(new ListItem((i + 1).ToString(), (i + 1).ToString()));
                }

                ddl_Percentage_disability.Items.FindByText(ds.Tables[0].Rows[0]["Disability_Percentage"].ToString()).Selected = true;
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["GATE_Reg_No"].ToString()))
            {
                txtGatereg.Text = ds.Tables[0].Rows[0]["GATE_Reg_No"].ToString();
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ex_Servicemen"].ToString()))
            {
                if (ds.Tables[0].Rows[0]["ex_Servicemen"].ToString() == "Y")
                {
                    chkExServiceman.Checked = true;
                    txtexserviceman.Visible = true;
                    lbl_ex_years.Visible = true;
                    ex_ServicemenType.Visible = true;
                    ex_Servicemen_last_year_service.Visible = true;
                }
                else
                {
                    chkExServiceman.Checked = false;
                    txtexserviceman.Visible = false;
                    lbl_ex_years.Visible = false;
                    ex_ServicemenType.Visible = false;
                    ex_Servicemen_last_year_service.Visible = false;
                }
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ex_Servicemen_Years"].ToString()))
            {
                txtexserviceman.Text = ds.Tables[0].Rows[0]["ex_Servicemen_Years"].ToString();
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ex_Servicemen_Status"].ToString()))
            {
                rbtn_ex_ServicemenType.Items.FindByText(ds.Tables[0].Rows[0]["ex_Servicemen_Status"].ToString()).Selected = true;

                if (ds.Tables[0].Rows[0]["ex_Servicemen_Status"].ToString() == "Last Year Of Service")
                {
                    ex_Servicemen_last_year_service.Visible = true;
                }
                else
                {
                    ex_Servicemen_last_year_service.Visible = false;
                }
            }
            //string date_last_year_service = objdal.DateConvert(txt_date_last_year_service.Text);

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ex_Service_DateOfRetirement"].ToString()))
            {
                // txt_date_last_year_service.Text = ds.Tables[0].Rows[0]["ex_Service_DateOfRetirement"].ToString();

                string[] date = ds.Tables[0].Rows[0]["ex_Service_DateOfRetirement"].ToString().Split('/');
                if (date[2].ToString() == "1900")
                {
                    txt_date_last_year_service.Text = "";
                }
                else
                {
                    txt_date_last_year_service.Text = ds.Tables[0].Rows[0]["ex_Service_DateOfRetirement"].ToString();
                }
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Is_MDL_Employee"].ToString()))
            {
                if (ds.Tables[0].Rows[0]["Is_MDL_Employee"].ToString() == "Y")
                {
                    chkMDL.Checked = true;
                    lblmdlempid.Visible = true;
                    txtmdlempid.Visible = true;
                   
                    tr_action.Visible = true;

                    if (ds.Tables[0].Rows[0]["Is_disciplinary"].ToString() == "Y")
                    {
                        rbtn_disciplianry.Items.FindByValue("Y").Selected = true;
                        txt_disciplianryDetail.Text = ds.Tables[0].Rows[0]["Disciplinary_Detail"].ToString();
                        tr_disciplianryDetail.Visible = true;
                    }
                    else
                    {
                        rbtn_disciplianry.Items.FindByValue("N").Selected = true;
                        txt_disciplianryDetail.Text = string.Empty;
                        tr_disciplianryDetail.Visible = false;

                    }


                }
                else
                {
                    chkMDL.Checked = false;
                    lblmdlempid.Visible = false;
                    txtmdlempid.Visible = false;
                   
                    tr_action.Visible = false;

                }
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["MDL_Employee_No"].ToString()))
            {
                txtmdlempid.Text = ds.Tables[0].Rows[0]["MDL_Employee_No"].ToString();
            }

            if (ds.Tables[0].Rows[0]["is_Driving_Lincense"].ToString() == "Y")
            {
                tr_driving_Lincence_Details.Visible = true;
                rbtn_DrivingLicense.SelectedValue = "Y";
                ddlDrivingLicense.Items.FindByValue(ds.Tables[0].Rows[0]["Driving_License"].ToString()).Selected = true;
                ddlDrivingLicense.Visible = true;

                lblDrivingLicenseNumber.Visible = true;
                txt_DrivingLicenseNumber.Visible = true;
            }
            else if (ds.Tables[0].Rows[0]["is_Driving_Lincense"].ToString() == "N")
            {
                tr_driving_Lincence_Details.Visible = false;
                rbtn_DrivingLicense.SelectedValue = "N";
                ddlDrivingLicense.Visible = false;
                lbldrivingType.Visible = false;
                lblDrivingLicenseNumber.Visible = false;
                txt_DrivingLicenseNumber.Visible = false;
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Is_MDL_Apprentice"].ToString()))
            {
                rbtnApprentice.SelectedValue = ds.Tables[0].Rows[0]["Is_MDL_Apprentice"].ToString();

                if (ds.Tables[0].Rows[0]["Is_MDL_Apprentice"].ToString() == "Y")
                {
                    txt_Apprentice.Visible = true;
                    txtAppEndDuration.Visible = true;
                    txtAppStartDuration.Visible = true;
                }
                else
                {
                    txt_Apprentice.Visible = false;
                    txtAppEndDuration.Visible = false;
                    txtAppStartDuration.Visible = false;
                }
            }
            else
            {
                txt_Apprentice.Visible = false;
                txtAppEndDuration.Visible = false;
                txtAppStartDuration.Visible = false;
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Line1"].ToString()))
            {
                txt_line1.Text = ds.Tables[0].Rows[0]["Line1"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Line2"].ToString()))
            {
                txt_line2.Text = ds.Tables[0].Rows[0]["Line2"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Line3"].ToString()))
            {
                txt_line3.Text = ds.Tables[0].Rows[0]["Line3"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["State"].ToString()))
            {
                //txt_state.Text = ds.Tables[0].Rows[0]["State"].ToString();
                ddl_State.Items.FindByText(ds.Tables[0].Rows[0]["State"].ToString()).Selected = true;
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["City"].ToString()))
            {
                string id = ddl_State.SelectedValue.ToString();
                DataSet dsCity = objdal.ExecDataSet("SELECT City_id, City_Name FROM dbo.tbl_mst_City WHERE State_id=" + id + " AND City_del_sts='N' AND City_status='APP' ORDER BY City_Name");
                if (dsCity.Tables[0].Rows.Count > 0)
                {
                    ddl_City.Items.Clear();
                    ddl_City.Items.Add(new ListItem("Select", "0"));
                    foreach (DataRow dr in dsCity.Tables[0].Rows)
                    {
                        ddl_City.Items.Add(new ListItem(dr["City_Name"].ToString(), dr["City_id"].ToString()));
                    }

                    //akash
                    ddl_pCity.Items.Clear();
                    ddl_pCity.Items.Add(new ListItem("Select", "0"));
                    foreach (DataRow dr in dsCity.Tables[0].Rows)
                    {
                        ddl_pCity.Items.Add(new ListItem(dr["City_Name"].ToString(), dr["City_id"].ToString()));
                    }
                }
                //if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["City"].ToString())) {
                //    ddl_City.Items.FindByText(ds.Tables[0].Rows[0]["City"].ToString()).Selected = true;
                //}

                //if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["City"].ToString()))
                //{
                //    ddl_pCity.Items.FindByText(ds.Tables[0].Rows[0]["City"].ToString()).Selected = true;
                //}


            //    ddl_City.Items.FindByText("Panvel").Selected = true;
           //     ddl_pCity.Items.FindByText("Panvel").Selected = true;
                //txt_city.Text = ds.Tables[0].Rows[0]["City"].ToString();
            }
            else
            {
                string id = ddl_State.SelectedValue.ToString();
                DataSet dsCity = objdal.ExecDataSet("SELECT City_id, City_Name FROM dbo.tbl_mst_City WHERE State_id=" + id + " AND City_del_sts='N' AND City_status='APP' ORDER BY City_Name");
                if (dsCity.Tables[0].Rows.Count > 0)
                {
                    ddl_City.Items.Clear();
                    ddl_City.Items.Add(new ListItem("Select", "0"));
                    foreach (DataRow dr in dsCity.Tables[0].Rows)
                    {
                        ddl_City.Items.Add(new ListItem(dr["City_Name"].ToString(), dr["City_id"].ToString()));
                    }
                }
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Pin_Code"].ToString()))
            {
                txt_pin_code.Text = ds.Tables[0].Rows[0]["Pin_Code"].ToString();
            }


            //added by rohit
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["pLine1"].ToString()))
            {
                txt_pline1.Text = ds.Tables[0].Rows[0]["pLine1"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["pLine2"].ToString()))
            {
                txt_pline2.Text = ds.Tables[0].Rows[0]["pLine2"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["pLine3"].ToString()))
            {
                txt_pline3.Text = ds.Tables[0].Rows[0]["pLine3"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["pState"].ToString()))
            {
                //txt_state.Text = ds.Tables[0].Rows[0]["State"].ToString();
                ddl_pState.Items.FindByText(ds.Tables[0].Rows[0]["pState"].ToString()).Selected = true;
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["pCity"].ToString()))
            {
                string id = ddl_pState.SelectedValue.ToString();
                DataSet dsCity = objdal.ExecDataSet("SELECT City_id, City_Name FROM dbo.tbl_mst_City WHERE State_id=" + id + " AND City_del_sts='N' AND City_status='APP' ORDER BY City_Name");
                if (dsCity.Tables[0].Rows.Count > 0)
                {
                    ddl_City.Items.Clear();
                    ddl_City.Items.Add(new ListItem("Select", "0"));
                    foreach (DataRow dr in dsCity.Tables[0].Rows)
                    {
                        ddl_City.Items.Add(new ListItem(dr["City_Name"].ToString(), dr["City_id"].ToString()));
                    }

                    //akash
                    ddl_pCity.Items.Clear();
                    ddl_pCity.Items.Add(new ListItem("Select", "0"));
                    foreach (DataRow dr in dsCity.Tables[0].Rows)
                    {
                        ddl_pCity.Items.Add(new ListItem(dr["City_Name"].ToString(), dr["City_id"].ToString()));
                    }
                }
                if (ds.Tables[0].Rows[0]["City"].ToString() != "") {
                    ddl_City.Items.FindByText(ds.Tables[0].Rows[0]["City"].ToString()).Selected = true;
                }
                if (ds.Tables[0].Rows[0]["City"].ToString() != "") {
                    ddl_pCity.Items.FindByText(ds.Tables[0].Rows[0]["City"].ToString()).Selected = true;
                }
                //
                //
                //txt_city.Text = ds.Tables[0].Rows[0]["City"].ToString();
            }
            else
            {
                string id = ddl_State.SelectedValue.ToString();
                DataSet dsCity = objdal.ExecDataSet("SELECT City_id, City_Name FROM dbo.tbl_mst_City WHERE State_id=" + id + " AND City_del_sts='N' AND City_status='APP' ORDER BY City_Name");
                if (dsCity.Tables[0].Rows.Count > 0)
                {
                    ddl_City.Items.Clear();
                    ddl_City.Items.Add(new ListItem("Select", "0"));
                    foreach (DataRow dr in dsCity.Tables[0].Rows)
                    {
                        ddl_pCity.Items.Add(new ListItem(dr["City_Name"].ToString(), dr["City_id"].ToString()));
                    }
                }
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["pPin_Code"].ToString()))
            {
                txt_pin_pcode.Text = ds.Tables[0].Rows[0]["pPin_Code"].ToString();
            }
            //added by rohit
        }

        #endregion

        #region
        string job_id = objdal.Decode(Request.QueryString["id"].ToString());
        DataSet ds_ExtraField = objdal.ExecDataSet("SELECT * FROM [dbo_mdl].[tbl_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
        if (ds_ExtraField.Tables[0].Rows.Count > 0)
        {

            if (!string.IsNullOrEmpty(ds_ExtraField.Tables[0].Rows[0]["Category"].ToString()))
            {
                ddlCategory.Items.FindByText(ds_ExtraField.Tables[0].Rows[0]["Category"].ToString()).Selected = true;
            }
            if (!string.IsNullOrEmpty(ds_ExtraField.Tables[0].Rows[0]["ExtraField1"].ToString()))
            {
                txtExtraField1.Text = ds_ExtraField.Tables[0].Rows[0]["ExtraField1"].ToString();
            }
            if (!string.IsNullOrEmpty(ds_ExtraField.Tables[0].Rows[0]["ExtraField2"].ToString()))
            {
                txtExtraField2.Text = ds_ExtraField.Tables[0].Rows[0]["ExtraField2"].ToString();
            }
            if (!string.IsNullOrEmpty(ds_ExtraField.Tables[0].Rows[0]["ExtraField3"].ToString()))
            {
                txtExtraField3.Text = ds_ExtraField.Tables[0].Rows[0]["ExtraField3"].ToString();
            }
            if (!string.IsNullOrEmpty(ds_ExtraField.Tables[0].Rows[0]["ExtraField4"].ToString()))
            {
                txtExtraField4.Text = ds_ExtraField.Tables[0].Rows[0]["ExtraField4"].ToString();
            }
            if (!string.IsNullOrEmpty(ds_ExtraField.Tables[0].Rows[0]["ExtraField5"].ToString()))
            {
                txtExtraField5.Text = ds_ExtraField.Tables[0].Rows[0]["ExtraField5"].ToString();
            }
        }
        #endregion

    }

    private void bindJobPostData()
    {
        string ID = objdal.Decode(Request.QueryString["id"].ToString());

        DataSet ds = obj_JobUser.GetjobpostdatabyId(ID);
        if (ds.Tables[0].Rows.Count > 0)
        {
            fio_lbl_advt_no.Text = ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
            fio_lbl_job_title.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
            fio_lbl_Job_desc.Text = ds.Tables[0].Rows[0]["Job_description"].ToString();

            fio_lbl_total_post.Text = ds.Tables[0].Rows[0]["Total_post"].ToString();
            fio_lbl_age_limit.Text = ds.Tables[0].Rows[0]["Age_limit_on"].ToString();

            fio_lbl_age_min.Text = ds.Tables[0].Rows[0]["Post_age_min"].ToString();

            fio_lbl_age_max.Text = ds.Tables[0].Rows[0]["Post_age_max"].ToString();

            //for category
            int General_post = Convert.ToInt32(ds.Tables[0].Rows[0]["General_post"].ToString());
            int Obc_post = Convert.ToInt32(ds.Tables[0].Rows[0]["Obc_post"].ToString());
            int Sc_post = Convert.ToInt32(ds.Tables[0].Rows[0]["Sc_post"].ToString());
            int St_post = Convert.ToInt32(ds.Tables[0].Rows[0]["St_post"].ToString());

            if (General_post != 0 && Obc_post != 0 && Sc_post != 0 && St_post != 0)
            {
                fio_lbl_categories.Text = "General,OBC,ST,SC";
            }

            else if (General_post == 0 && Obc_post == 0 && Sc_post == 0 && St_post != 0)
            {
                fio_lbl_categories.Text = "SC";
            }

            else if (General_post != 0 && Obc_post == 0 && Sc_post == 0 && St_post == 0)
            {
                fio_lbl_categories.Text = "General";
            }
            else if (General_post == 0 && Obc_post != 0 && Sc_post == 0 && St_post == 0)
            {
                fio_lbl_categories.Text = "OBC";
            }
            else if (General_post == 0 && Obc_post == 0 && Sc_post == 0 && St_post != 0)
            {
                fio_lbl_categories.Text = "ST";
            }


            else if (General_post != 0 && Obc_post != 0 && Sc_post != 0 && St_post == 0)
            {
                fio_lbl_categories.Text = "General,OBC,SC";
            }
            else if (General_post == 0 && Obc_post != 0 && Sc_post != 0 && St_post != 0)
            {
                fio_lbl_categories.Text = "OBC,ST,SC";

            }
            else if (General_post != 0 && Obc_post != 0 && Sc_post != 0 && St_post != 0)
            {
                fio_lbl_categories.Text = "General,OBC,SC";
            }
            else if (General_post != 0 && Obc_post == 0 && Sc_post != 0 && St_post != 0)
            {
                fio_lbl_categories.Text = "General,SC,ST";
            }
            else if (General_post != 0 && Obc_post != 0 && Sc_post == 0 && St_post != 0)
            {
                fio_lbl_categories.Text = "General,OBC,ST";
            }

            else if (General_post != 0 && Obc_post != 0 && Sc_post == 0 && St_post == 0)
            {
                fio_lbl_categories.Text = "General,OBC";
            }


            else if (General_post == 0 && Obc_post != 0 && Sc_post == 0 && St_post != 0)
            {
                fio_lbl_categories.Text = "OBC,ST";
            }

            else if (General_post == 0 && Obc_post == 0 && Sc_post != 0 && St_post != 0)
            {
                fio_lbl_categories.Text = "ST,SC";
            }


            else if (General_post != 0 && Obc_post == 0 && Sc_post == 0 && St_post != 0)
            {
                fio_lbl_categories.Text = "General,ST,";
            }

            else if (General_post != 0 && Obc_post == 0 && Sc_post != 0 && St_post != 0)
            {
                fio_lbl_categories.Text = "General,SC";
            }


            else if (General_post == 0 && Obc_post != 0 && Sc_post == 0 && St_post != 0)
            {
                fio_lbl_categories.Text = "OBC,ST";
            }
            //DataSet ds1 = obj_JobUser.Gettbl_post_jobByID(objdal.Decode(Request.QueryString["id"].ToString()));

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Degree_ids"].ToString()))
            {
                DataSet dsDegree = obj_JobUser.Get_Degree_ids(ds.Tables[0].Rows[0]["Degree_ids"].ToString());
                string str = "";
                if (dsDegree.Tables[0].Rows.Count > 0)
                {

                    for (int i = 0; i < dsDegree.Tables[0].Rows.Count; i++)
                    {
                        str += dsDegree.Tables[0].Rows[i]["Degree_name"].ToString() + ",";
                    }
                    str = str.TrimEnd(',');
                    fio_lbl_degree.Text = str;
                }
            }
            else
            {
                string Mandatary_Education = "";
                if (ds.Tables[0].Rows[0]["isSSC"].ToString() == "Y")
                {
                    Mandatary_Education += "SSC ,";
                }
                if (ds.Tables[0].Rows[0]["isHSC"].ToString() == "Y")
                {
                    Mandatary_Education += "HSC ,";
                }
                if (ds.Tables[0].Rows[0]["isGraduation"].ToString() == "Y")
                {
                    Mandatary_Education += "Graduation ,";
                }
                if (ds.Tables[0].Rows[0]["isApprentice"].ToString() == "Y")
                {
                    Mandatary_Education += "Apprentice ,";
                }
                if (ds.Tables[0].Rows[0]["is_ITI"].ToString() == "Y")
                {
                    Mandatary_Education += "ITI ,";
                }
                if (ds.Tables[0].Rows[0]["isDiploma"].ToString() == "Y")
                {
                    Mandatary_Education += "Diploma ,";
                }

                Mandatary_Education = Mandatary_Education.TrimEnd(',');
                lbl_Mandatary_Education.Text = Mandatary_Education;
                lbl_Mandatary_Education.Visible = true;
            }
        }
    }

    protected void txtdob_TextChanged(object sender, EventArgs e)
    {
        string dob = txtdob.Text.ToString();
        string[] dob1 = dob.Split('/');

        for (int i = 0; i < dob1.Length; i++)
        {
            dob1[i].ToString();
        }
        //  string date_of_birth = Convert.ToInt32(dob1[2].ToString()) + "," + Convert.ToInt32(dob1[1].ToString()) + "," + Convert.ToInt32(dob1[0].ToString());
        DateTime birthday = new DateTime(1980, 12, 18);
        // DateTime birthday = new DateTime(date_of_birth);

        DateTime today = DateTime.Today;
        int age = today.Year - birthday.Year;
        if (birthday > today.AddYears(-age)) age--;
    }

    protected void btnSubmit_Click1(object sender, EventArgs e)
    {
        object[] insertdata = new object[77];

        CheckExclusiveEligibility();
        if (hfPhysicalDisable.Value.ToString() == "")
        {
            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Post is only for Physical Disable " + HFExclusivePwdCategary.Value.ToString() + " Categary Candidate');", true);
            return;
        }


        if (txt_emailid.Text.Trim() == txt_alternate_emailid.Text.Trim())
        {
            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Alternate Email Id must be different than primary Email Id');", true);
            return;
        }
        if (txt_mobile_no.Text.Trim() == txt_alternate_mobile_no.Text.Trim())
        {
            ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Alternate Mobile No must be different than primary Mobile No');", true);
            return;
        }
        
        insertdata[0] = ddlpostapplied.SelectedItem.Text.ToString();

        insertdata[1] = val.OnlyValid(txt_prev_advt_ref_no.Text.ToString());
        insertdata[2] = val.OnlyValid(txt_prev_job_title.Text.ToString());
        insertdata[3] = val.OnlyValid(lblSalutation.Text.ToString());
        insertdata[4] = val.OnlyValid(txtFirstName.Text.ToString());
        insertdata[5] = val.OnlyValid(txtMiddleName.Text.ToString());
        insertdata[6] = val.OnlyValid(txtLastName.Text.ToString());
        insertdata[7] = val.OnlyValid(ddlfatherSalutation.SelectedItem.Text.ToString());
        insertdata[8] = val.OnlyValid(txtFfirstName.Text.ToString());
        insertdata[9] = val.OnlyValid(txtFmiddleName.Text.ToString());
        insertdata[10] = val.OnlyValid(txtFlastname.Text.ToString());
        insertdata[11] = (rbtnListGender.SelectedItem.Text.ToString());
        insertdata[12] = ddlmaritaialStatus.SelectedItem.Text.ToString();
        insertdata[13] = ddlHusbandSatutaion.SelectedItem.Text.ToString();
        insertdata[14] = val.OnlyValid(txtHfirstName.Text.ToString());
        insertdata[15] = val.OnlyValid(txtHmName.Text.ToString());
        insertdata[16] = val.OnlyValid(txtHlastNmae.Text.ToString());
        insertdata[17] = txt_emailid.Text.ToString();
        insertdata[18] = txt_alternate_emailid.Text.ToString();
        insertdata[19] = txt_mobile_no.Text.ToString();
        insertdata[20] = txt_alternate_mobile_no.Text.ToString();
        insertdata[21] = val.OnlyValid(lbl_nationality.Text.ToString());
        insertdata[22] = ddl_states.SelectedItem.Text.ToString();
        insertdata[23] = val.OnlyValid(txtEmployementExchangeNo.Text.ToString());
        insertdata[24] = val.OnlyValid(txtGatereg.Text.ToString());
        insertdata[25] = val.OnlyValid(txtESIC.Text.ToString());
        insertdata[26] = val.OnlyValid(objdal.DateConvert(txtdob.Text.ToString()));
        insertdata[27] = val.OnlyValid(ddlReligion.SelectedItem.Text.ToString());
        insertdata[28] = val.OnlyValid(txtOtherReligion.Text.ToString());
        if (ddlCaste.SelectedIndex > 0)
        {
            insertdata[29] = ddlCaste.SelectedValue.ToString();
        }
        else
        {
            insertdata[29] = DBNull.Value;
        }
        insertdata[30] = ddlCategory.SelectedItem.Text.ToString();
        if (rbtnphysicalDetails.SelectedItem.Text.ToString() == "Yes")
        {
            insertdata[31] = "Y";
        }
        else
        {
            insertdata[31] = "N";
        }
        if (rbtnphysicalDetails.SelectedItem.Text.ToString() == "Yes")
        {
            if (ddl_disabilityType.SelectedItem.Text.ToString() != "Select")
            {
                insertdata[32] = ddl_disabilityType.SelectedItem.Text.ToString();
            }
            else
            {
                insertdata[32] = DBNull.Value;
            }
        }
        else
        {
            insertdata[32] = DBNull.Value;
        }
        if (ddl_Percentage_disability.SelectedIndex > 0)
        {
            insertdata[33] = ddl_Percentage_disability.SelectedItem.Text.ToString();
        }
        else
        {
            insertdata[33] = DBNull.Value;
        }
        if (chkExServiceman.Checked == true)
        {
            insertdata[34] = 'Y';
        }
        else
        {
            insertdata[34] = 'N';
        }
        insertdata[35] = val.OnlyValid(txtexserviceman.Text.ToString());
        if (rbtn_ex_ServicemenType.SelectedIndex >= 0)
        {
            insertdata[36] = rbtn_ex_ServicemenType.SelectedItem.Text.ToString();
        }
        else
        {
            insertdata[36] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txt_date_last_year_service.Text))
        {
            insertdata[37] = val.OnlyValid(Convert.ToDateTime(objdal.DateConvert(txt_date_last_year_service.Text)).ToString());
        }
        else
        {
            insertdata[37] = DBNull.Value;
        }
        if (chkMDL.Checked == true)
        {
            insertdata[38] = 'Y';
        }
        else
        {
            insertdata[38] = 'N';
        }
        insertdata[39] = val.OnlyValid(txtmdlempid.Text.ToString());
        insertdata[40] = ddlDrivingLicense.SelectedValue.ToString();
        insertdata[41] = rbtnApprentice.SelectedValue.ToString();
        insertdata[42] = val.OnlyValid(txt_line1.Text.ToString());
        insertdata[43] = val.OnlyValid(txt_line2.Text.ToString());
        insertdata[44] = val.OnlyValid(txt_line3.Text.ToString());
        if (ddl_City.SelectedIndex != 0 && !string.IsNullOrEmpty(ddl_City.SelectedValue.ToString()))
        {
            insertdata[45] = ddl_City.SelectedItem.Text.ToString(); //txt_city.Text.ToString();
        }
        else
        {
            insertdata[45] = "";
        }
        if (ddl_State.SelectedIndex != 0)
        {
            insertdata[46] = ddl_State.SelectedItem.Text.ToString().Trim(); //txt_state.Text.ToString();
        }
        else
        {
            insertdata[46] = "";
        }
        insertdata[47] = val.OnlyValid(txt_pin_code.Text.ToString());
        insertdata[48] = "";
        insertdata[49] = val.OnlyValid(IpAddress());
        insertdata[50] = val.OnlyValid(objdal.Decode(Request.QueryString["reg_id"].ToString()));
        insertdata[51] = val.OnlyValid(objdal.Decode(Request.QueryString["id"]));

        if (!string.IsNullOrEmpty(txtExtraField1.Text.ToString()))
        {
            insertdata[52] = val.OnlyValid(txtExtraField1.Text.ToString());
        }
        else
        {
            insertdata[52] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtExtraField2.Text.ToString()))
        {
            insertdata[53] = val.OnlyValid(txtExtraField2.Text.ToString());
        }
        else
        {
            insertdata[53] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtExtraField3.Text.ToString()))
        {
            insertdata[54] = val.OnlyValid(txtExtraField3.Text.ToString());
        }
        else
        {
            insertdata[54] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtExtraField4.Text.ToString()))
        {
            insertdata[55] = val.OnlyValid(txtExtraField4.Text.ToString());
        }
        else
        {
            insertdata[55] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(txtExtraField5.Text.ToString()))
        {
            insertdata[56] = val.OnlyValid(txtExtraField5.Text.ToString());
        }
        else
        {
            insertdata[56] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(lbl_age_relaxation.Text.ToString()))
        {
            insertdata[57] = val.OnlyValid(lbl_age_relaxation.Text.ToString());
        }
        else
        {
            insertdata[57] = DBNull.Value;
        }
        if (!string.IsNullOrEmpty(lbl_age.Text.ToString()))
        {
            insertdata[58] = val.OnlyValid(lbl_age.Text.ToString());
        }
        else
        {
            insertdata[58] = DBNull.Value;
        }

        insertdata[59] = val.OnlyValid(rbtn_DrivingLicense.SelectedValue.ToString());

        if (rbtn_DrivingLicense.SelectedValue.ToString() == "Y")
        {
            insertdata[60] = val.OnlyValid(txt_DrivingLicenseNumber.Text.ToString());
        }
        else
        {
            insertdata[60] = DBNull.Value;
        }
        if (ddl_Test_Centre.SelectedValue.ToString() != "0")
        {
            insertdata[61] = val.OnlyValid(ddl_Test_Centre.SelectedValue.ToString());
        }
        else
        {
            insertdata[61] = DBNull.Value;
        }

        insertdata[62] = "";
        //
        if (rbtn_disciplianry.SelectedIndex > -1)
        {
            if (rbtn_disciplianry.SelectedItem.Value.ToString() == "Y")
            {
                insertdata[63] = "Y";
                insertdata[64] = val.OnlyValid(txt_disciplianryDetail.Text.ToString());
            }
            else
            {
                insertdata[63] = "N";
                insertdata[64] = string.Empty;
            }
        }
        else
        {
            insertdata[63] = "N";
            insertdata[64] = string.Empty;
        }
        //

        if (!string.IsNullOrEmpty(txtAppStartDuration.Text.ToString()))
        {
            insertdata[65] = val.OnlyValid(objdal.DateConvert(txtAppStartDuration.Text.ToString()));
        }
        else
        {
            insertdata[65] = DBNull.Value;
        }


        if (!string.IsNullOrEmpty(txtAppEndDuration.Text.ToString()))
        {
            insertdata[66] = val.OnlyValid(objdal.DateConvert(txtAppEndDuration.Text.ToString()));
        }
        else
        {
            insertdata[66] = DBNull.Value;
        }

        insertdata[67] = val.OnlyValid(txt_Apprentice.Text.ToString());

        insertdata[68] = val.OnlyValid(rbtn_Shipbuilding.SelectedValue.ToString());


        if (rbtnphysicalDetails.SelectedValue.ToString() == "Yes")
        {
            insertdata[69] = val.OnlyValid(rbtn_Scribe.SelectedValue.ToString());
        }
        else
        {
            insertdata[69] ="N";
        }

        insertdata[70] = val.OnlyValid(ddlOET.SelectedItem.Text.ToString());

        //added by rohit 22-02-2023
        insertdata[71] = val.OnlyValid(txt_pline1.Text.ToString());
        insertdata[72] = val.OnlyValid(txt_pline2.Text.ToString());
        insertdata[73] = val.OnlyValid(txt_pline3.Text.ToString());
        if (ddl_pCity.SelectedIndex != 0 && !string.IsNullOrEmpty(ddl_City.SelectedValue.ToString()))
        {
            insertdata[74] = ddl_pCity.SelectedItem.Text.ToString(); //txt_city.Text.ToString();
        }
        else
        {
            insertdata[74] = "";
        }
        if (ddl_pState.SelectedIndex != 0)
        {
            insertdata[75] = ddl_pState.SelectedItem.Text.ToString().Trim(); //txt_state.Text.ToString();
        }
        else
        {
            insertdata[75] = "";
        }
        insertdata[76] = val.OnlyValid(txt_pin_pcode.Text.ToString());
        //added by rohit 22-02-2023




        string str = obj_JobUser.Update_Personal_Information_Non_Executive(insertdata);

        if (str == "1")
        {
            string job_id = objdal.Decode(Request.QueryString["id"].ToString());
            string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
            string strStage = objdal.ExecScal("SELECT Stage FROM [dbo_mdl].[tbl_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
            int Stage = Convert.ToInt32(strStage);

            if (Stage > 1)
            {
            }
            else
            {
                int StageUpdate = objdal.ExecNonQuery("UPDATE [dbo_mdl].[tbl_Job_Applicants] SET Stage=1 WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
            }

            Response.Redirect("Educational_details_NE.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
        }

    }

    protected void ddl_disabilityType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ddlCategory_SelectedIndexChanged(sender, e);
            CheckExclusiveEligibility();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    public void bindUGdegree()
    {
        try
        {
            //Commenting below line as due to new pop up window, we are storing Job_id in Session rather the in Query String
            //Added by Umang Patel in order to resolve issue (Q)
            //string jobid = objdal.Decode(Session["Job_id"].ToString()).ToString());
            string jobid = objdal.Decode(Request.QueryString["id"].ToString());
            obj_postjob.Id = jobid.ToString();
            obj_postjob.Searchtbl_post_jobByID();
            if (obj_postjob.Dstbl_post_job.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(obj_postjob.Dstbl_post_job.Tables[0].Rows[0]["Degree_ids"].ToString()))
                {
                    string[] degreeids = obj_postjob.Dstbl_post_job.Tables[0].Rows[0]["Degree_ids"].ToString().Split(',');
                    ddlUGDegree.Items.Add(new ListItem("Select", "0"));
                    for (int i = 0; i < degreeids.Length; i++)
                    {
                        obj_degree.Id = degreeids[i].ToString();
                        obj_degree.Searchtbl_degreeByID();
                        dt = obj_degree.Dstbl_degree.Tables[0];
                        dt.DefaultView.RowFilter = "Degree_type='U'and Degree_sts='APP'";
                        ddlUGDegree.DataSource = dt.DefaultView;
                        if (dt.Rows[0]["Degree_type"].ToString() == "U" && dt.Rows[0]["Degree_sts"].ToString() == "APP")
                        {
                            ddlUGDegree.Items.Add(new ListItem(dt.Rows[0]["Degree_name"].ToString(), dt.Rows[0]["Id"].ToString()));
                        }
                    }

                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void bindPGdegree()
    {
        try
        {
            //Commenting below line as due to new pop up window, we are storing Job_id in Session rather the in Query String
            //Added by Umang Patel in order to resolve issue (Q)
            //string jobid = objdal.Decode(Session["Job_id"].ToString()).ToString());
            string jobid = objdal.Decode(Request.QueryString["id"].ToString());
            obj_postjob.Id = jobid.ToString();
            obj_postjob.Searchtbl_post_jobByID();
            if (obj_postjob.Dstbl_post_job.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(obj_postjob.Dstbl_post_job.Tables[0].Rows[0]["Degree_ids"].ToString()))
                {
                    string[] degreeids = obj_postjob.Dstbl_post_job.Tables[0].Rows[0]["Degree_ids"].ToString().Split(',');
                    ddlPGDegree.Items.Add(new ListItem("Select", "0"));
                    for (int i = 0; i < degreeids.Length; i++)
                    {
                        obj_degree.Id = degreeids[i].ToString();
                        obj_degree.Searchtbl_degreeByID();
                        dt = obj_degree.Dstbl_degree.Tables[0];
                        dt.DefaultView.RowFilter = "Degree_type='P' and Degree_sts='APP'";
                        ddlPGDegree.DataSource = dt.DefaultView;
                        if (dt.Rows[0]["Degree_type"].ToString() == "P" && dt.Rows[0]["Degree_sts"].ToString() == "APP")
                        {
                            ddlPGDegree.Items.Add(new ListItem(dt.Rows[0]["Degree_name"].ToString(), dt.Rows[0]["Id"].ToString()));
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
	
	// added by roshan
	
	private DataSet GetAgeRelxation()
	{
		var Reg_Id = objdal.Decode(Request.QueryString["reg_id"]).ToString();
		var Job_Id = objdal.Decode(Request.QueryString["id"]).ToString();

		Dictionary<string, string> mylist = new Dictionary<string, string>();
		mylist.Add("@Reg_ID", Reg_Id.ToString());
		mylist.Add("@Job_ID", Job_Id.ToString());
		DataSet dsRelaxation = objdal.ExcuteDataSetProcwithParam(mylist, "SP_GETRELAXATIONDATA");

		if(dsRelaxation.Tables[0].Rows.Count > 0){
			lbl_age_relaxation.Text = dsRelaxation.Tables[0].Rows[0]["Age_relaxation_sought"].ToString();
		}
		
		ViewState["CurrentTable_MDL_Employee1"] = dsRelaxation;
		return dsRelaxation;
	}

	static (int years, int months, int days) ParseDateInterval(string interval)
	{
		string[] parts = interval.ToUpper().Split(new[] { " YEARS ", " MONTHS ", " DAYS" }, StringSplitOptions.RemoveEmptyEntries);
		int years = int.Parse(parts[0]);
		int months = int.Parse(parts[1]);
		int days = int.Parse(parts[2]);

		return (years, months, days);
	}

	static string AddDateIntervals(string interval1, string interval2)
	{
		var span1 = ParseDateInterval(interval1);
		var span2 = ParseDateInterval(interval2);

		int totalYears = span1.years + span2.years;
		int totalMonths = span1.months + span2.months;
		int totalDays = span1.days + span2.days;

		// Normalize the days and months if they exceed their limits
		if (totalDays >= 30)
		{
			totalMonths += totalDays / 30;
			totalDays = totalDays % 30;
		}

		if (totalMonths >= 12)
		{
			totalYears += totalMonths / 12;
			totalMonths = totalMonths % 12;
		}

		return $"{totalYears} Years {totalMonths} Months {totalDays} Days";
	}

	static (int years, int months, int days) CalculateAge(DateTime birthDate, DateTime currentDate)
	{
		int years = currentDate.Year - birthDate.Year;
		int months = currentDate.Month - birthDate.Month;
		int days = currentDate.Day - birthDate.Day;

		// Adjust if current date is before the birth date's month/day
		if (days < 0)
		{
			months--;
			days += DateTime.DaysInMonth(currentDate.Year, (currentDate.Month == 1 ? 12 : currentDate.Month - 1));
		}

		if (months < 0)
		{
			years--;
			months += 12;
		}

		return (years, months, days);
	}

	private string NumbertoYMD(int number)
	{
		return $"{number} Years 0 Months 0 Days";
	}

	static string SubtractDateIntervals(string interval1, string interval2)
	{
		var span1 = ParseDateInterval(interval1);
		var span2 = ParseDateInterval(interval2);

		int totalYears = span1.years - span2.years;
		int totalMonths = span1.months - span2.months;
		int totalDays = span1.days - span2.days;

		// Normalize the days and months if they are negative
		if (totalDays < 0)
		{
			totalMonths -= 1;
			totalDays += 30;  // Assuming 30 days per month for simplicity
		}

		if (totalMonths < 0)
		{
			totalYears -= 1;
			totalMonths += 12;
		}

		// Ensure that the result is not negative
		if (totalYears < 0 || (totalYears == 0 && totalMonths < 0) || (totalYears == 0 && totalMonths == 0 && totalDays < 0))
		{
			return "Invalid interval: result is negative.";
		}

		return $"{totalYears} Years {totalMonths} Months {totalDays} Days";
	}

	static int ConvertIntervalToTotalDays(string interval)
	{
		var span = ParseDateInterval(interval);

		// Convert the interval to total days (approximation: 1 year = 365 days, 1 month = 30 days)
		int totalDays = span.years * 365 + span.months * 30 + span.days;

		return totalDays;
	}

	private void checkAgerelaxation() {
		DataSet dsRelaxation = null;
		if (ViewState["CurrentTable_MDL_Employee1"] != null)
		{
			dsRelaxation = (DataSet)ViewState["CurrentTable_MDL_Employee1"];
		}
		else
		{
			dsRelaxation = GetAgeRelxation();
		}
		if (dsRelaxation.Tables[0].Rows.Count > 0){
			DateTime UserDOB = Convert.ToDateTime(dsRelaxation.Tables[0].Rows[0]["date_of_birth"].ToString());
			var Post_age_max = dsRelaxation.Tables[0].Rows[0]["Post_age_max"].ToString();
			var Post_age_min = dsRelaxation.Tables[0].Rows[0]["Post_age_min"].ToString();
			var Age_limit_on = dsRelaxation.Tables[0].Rows[0]["Age_limit_on"].ToString();
			DateTime DateNow = DateTime.Now;

			var age = CalculateAge(UserDOB, Convert.ToDateTime(Age_limit_on));

			var userage = $"{age.years} Years {age.months} Months {age.days} Days";


			if (age.years <= Convert.ToInt32(dsRelaxation.Tables[0].Rows[0]["Post_age_max"]))
			//if (false)
			{
			}
			else
			{
				var category = dsRelaxation.Tables[0].Rows[0]["Category"].ToString();
				var Person_With_Disability = dsRelaxation.Tables[0].Rows[0]["Person_With_Disability"].ToString();
				var Physical_disability_age_relaxation = dsRelaxation.Tables[0].Rows[0]["Physical_disability_age_relaxation"].ToString();
				var Total_MDL_Duration = dsRelaxation.Tables[0].Rows[0]["Total_MDL_Duration"].ToString();
				var Apprentice_Duration = dsRelaxation.Tables[0].Rows[0]["Apprentice_Duration"].ToString();
				var Sc_age_relaxation = dsRelaxation.Tables[0].Rows[0]["Sc_age_relaxation"].ToString();
				var St_age_relaxation = dsRelaxation.Tables[0].Rows[0]["St_age_relaxation"].ToString();
				var Obc_age_relaxation = dsRelaxation.Tables[0].Rows[0]["Obc_age_relaxation"].ToString();
				var UpperAgeAfterRelaxation = dsRelaxation.Tables[0].Rows[0]["UpperAgeAfterRelaxation"].ToString();

				int totalAgeRelaxation = 0;
				if (category == "General")
				{
				}
				else if (category == "OBC")
					totalAgeRelaxation += Convert.ToInt32(Obc_age_relaxation);
				else if (category == "ST")
					totalAgeRelaxation += Convert.ToInt32(St_age_relaxation);
				else if (category == "SC")
					totalAgeRelaxation += Convert.ToInt32(Sc_age_relaxation);
				else if (category == "EWS")
					totalAgeRelaxation += 1;

				if (Person_With_Disability == "Y")
					totalAgeRelaxation += Convert.ToInt32(Physical_disability_age_relaxation);


				//lbl_age_relaxation.Text = AddDateIntervals(NumbertoYMD(totalAgeRelaxation), txt_Apprentice.Text);

				//var userfinalage = SubtractDateIntervals(userage, ParseDateIntervalV2(lbl_age_relaxation.Text));
				var userfinalage = SubtractDateIntervals(userage, ParseDateIntervalV2(txt_Apprentice.Text));
				if (ConvertIntervalToTotalDays(userfinalage) > ConvertIntervalToTotalDays(NumbertoYMD(Convert.ToInt32(Post_age_max))))
				{
					btnSubmit.Visible = false;
					tr_Eligible.Visible = true;
					tr_lbl_age_relaxation.Visible = false;
					//lbl_age_relaxation.Text = AddDateIntervals(NumbertoYMD(totalAgeRelaxation), txt_Apprentice.Text);
					Eligible11.Text = "Not Eligible";
					Eligible11.ForeColor = Color.Red;
				}
				else
				{
					btnSubmit.Visible = true;
					tr_lbl_age_relaxation.Visible = true;
					tr_Eligible.Visible = true;
					Eligible11.Text = "Eligible";
					lbl_age_relaxation.Text = GetRelaxOnPage(UserDOB.ToString(), Age_limit_on, Convert.ToInt32(Post_age_max), Convert.ToInt32(Post_age_min));
					Eligible11.ForeColor = Color.Green;
				}
			}
		}
	}

	static string ParseDateIntervalV2(string interval)
	{
		// Initialize default values
		int years = 0;
		int months = 0;
		int days = 0;

		// Convert the input to uppercase to handle case insensitivity
		interval = interval.ToUpper().Trim();

		// Define the patterns to search for in the interval string
		string yearsPattern = " YEARS";
		string monthsPattern = " MONTHS";
		string daysPattern = " DAYS";

		// Check and extract years
		if (interval.Contains(yearsPattern))
		{
			int indexOfYears = interval.IndexOf(yearsPattern);
			string yearsPart = interval.Substring(0, indexOfYears).Trim();
			if (int.TryParse(yearsPart, out int parsedYears))
			{
				years = parsedYears;
			}
			interval = interval.Substring(indexOfYears + yearsPattern.Length).Trim();
		}

		// Check and extract months
		if (interval.Contains(monthsPattern))
		{
			int indexOfMonths = interval.IndexOf(monthsPattern);
			string monthsPart = interval.Substring(0, indexOfMonths).Trim();
			if (int.TryParse(monthsPart, out int parsedMonths))
			{
				months = parsedMonths;
			}
			interval = interval.Substring(indexOfMonths + monthsPattern.Length).Trim();
		}

		// Check and extract days
		if (interval.Contains(daysPattern))
		{
			int indexOfDays = interval.IndexOf(daysPattern);
			string daysPart = interval.Substring(0, indexOfDays).Trim();
			if (int.TryParse(daysPart, out int parsedDays))
			{
				days = parsedDays;
			}
		}

		return $"{years} Years {months} Months {days} Days";
	}
	
	// added by roshan end

    public void CheckIfAgeRelaxed()
    {
        try
        {
            if (!string.IsNullOrEmpty(txtdob.Text))
            {
                lbl_age.Text = GetAgeOnPage(txtdob.Text.ToString(), hf_age_on.Value.ToString());
                if (!string.IsNullOrEmpty(lbl_age.Text.ToString()))
                {
                    hf_age.Value = lbl_age.Text;
                }
				
				if (rbtn_Shipbuilding.SelectedValue == "Y" && chkMDL.Checked)
				{

				}
				else
				{
					checkAgerelaxation();
				}



				//lbl_age_relaxation.Text = GetRelaxOnPage(txtdob.Text.ToString(), hf_age_on.Value.ToString(), Convert.ToInt32(hf_age_max1.Value.ToString()), Convert.ToInt32(hf_age_min1.Value.ToString()));
            }
            if (ddlCategory.SelectedValue != "Select")
            {
                Category_relaxation();
                Category_Jobs();
                //MdlEmployee_Jobs();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public string GetAgeOnPage(string args, string age_on)
    {
        try
        {
            int years = -1, months = -1, days = -1;
            string[] tempdate = args.Split('/');
            string date = "";
            if (tempdate.Length == 3)
            {
                string dd = tempdate[0];
                string mm = tempdate[1];
                string yy = tempdate[2];
                yy = yy.Substring(0, 4);
                date = mm + "/" + dd + "/" + yy;
            }
            string[] tempdate1 = age_on.Split('/');
            string age_on1 = "";
            if (tempdate.Length == 3)
            {
                string dd = tempdate1[0];
                string mm = tempdate1[1];
                string yy = tempdate1[2];
                yy = yy.Substring(0, 4);
                age_on1 = dd + "/" + mm + "/" + yy;
            }
            string msg = "Invalid date of birth";
            DateTime birthDate = Convert.ToDateTime(date);
            DateTime age_cal_on = Convert.ToDateTime(age_on1);
            if (birthDate >= DateTime.Today)
            {

                return msg;
            }
            TimeSpanToDate(age_cal_on, birthDate, out years, out months, out days);
            msg = " on " + age_cal_on.ToString("dd/MMM/yyyy") + " is " + years.ToString() + " Years " + months.ToString() + " Months " + days.ToString() + " Days ";

            return msg;
        }
        catch (Exception ex)
        {
            return "";
        }
    }

    public string GetRelaxOnPage(string args, string age_on, int max, int min)
    {
        try
        {
            int years = -1, months = -1, days = -1;
            string dd = "";
            string mm = "";

            string yy = "";
            //string[] tempdate = args.Split('/');
            //string date = "";
            //if (tempdate.Length == 3)
            //{
            //    dd = tempdate[0];
            //    mm = tempdate[1];
            //    yy = tempdate[2];
            //    yy = yy.Substring(0, 4);
            //    date = mm + "/" + dd + "/" + yy;
            //}
            string msg = "0";
            DateTime birthDate = Convert.ToDateTime(args);
            DateTime age_cal_on = Convert.ToDateTime(age_on);

            dd = Convert.ToDateTime(args).ToString("dd");
            mm = Convert.ToDateTime(args).ToString("MM");
            yy = Convert.ToDateTime(args).ToString("yyyy");

            if (birthDate >= DateTime.Today)
            {
                return msg;
            }

            TimeSpanToDate(age_cal_on, birthDate, out years, out months, out days);
            //Changing below if condition in oreder to check max age criteria for updated age relaxation procedure.
            // Added by Umang patel in order to resolve issue no. 'a'
            //if (years<=max)       
            if (years < min)
            {
                msg = "Minimum age criteria not fulfilled.";
                return msg;
            }

            if (years < max || (years == max && ((months == 0 && days <= 0) && (months <= 0 && days == 0))))
            {
                msg = "NO";
            }
            else
            {
                string dd1 = "";
                string mm1 = "";
                //string[] tempdate1 = age_on.Split('/');
                if (age_on != "")
                {
                    mm1 = Convert.ToDateTime(age_on).ToString("MM");
                    dd1 = Convert.ToDateTime(age_on).ToString("dd");
                    //mm1 = tempdate1[0];
                    //dd1 = tempdate1[1];
                    if (Convert.ToInt32(dd) == Convert.ToInt32(dd1) && Convert.ToInt32(mm) == Convert.ToInt32(mm1))
                    {
                        //Added following code in order to get 'Day' or 'Days' accordingly
                        //added by Umang patel to resolve issue no. 'a'((years - max + 1 == 1))
                        msg = Convert.ToString((years - max == 0) ? "" : Convert.ToString((years - max == 1) ? "1 Year " : Convert.ToString(years - max) + " Years "));
                        msg = Convert.ToString((months == 0) ? msg : Convert.ToString((months == 1) ? msg + "1 Month " : msg + Convert.ToString(months) + " Months "));
                        msg = Convert.ToString((days == 0) ? msg : Convert.ToString((days == 1) ? msg + "1 Day " : msg + Convert.ToString(days) + " Days "));
                    }
                    else
                    {
                        //Added following code in order to get 'Day' or 'Days' accordingly
                        //added by Umang patel to resolve issue no. 'a'
                        msg = Convert.ToString((years - max == 0) ? "" : Convert.ToString((years - max == 1) ? "1 Year " : Convert.ToString(years - max) + " Years "));
                        msg = Convert.ToString((months == 0) ? msg : Convert.ToString((months == 1) ? msg + "1 Month " : msg + Convert.ToString(months) + " Months "));
                        msg = Convert.ToString((days == 0) ? msg : Convert.ToString((days == 1) ? msg + "1 Day " : msg + Convert.ToString(days) + " Days "));
                    }
                }
            }

            return msg;
        }
        catch (Exception ex)
        {
            return ex.Message.ToString();
        }
    }

    protected void ddl_State_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ddl_State.Focus();
            string id = ddl_State.SelectedValue.ToString();
            DataSet dsCity = objdal.ExecDataSet("SELECT City_id, City_Name FROM dbo.tbl_mst_City WHERE State_id=" + id + " AND City_del_sts='N' AND City_status='APP' ORDER BY City_Name");
            if (dsCity.Tables[0].Rows.Count > 0)
            {
                ddl_City.Items.Clear();
                ddl_City.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dsCity.Tables[0].Rows)
                {
                    ddl_City.Items.Add(new ListItem(dr["City_Name"].ToString(), dr["City_id"].ToString()));
                }
            }
            else
            {
                ddl_City.Items.Clear();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void ISFormCompleted()
    {
        try
        {
            if (Request.QueryString["reg_id"] != null && Request.QueryString["id"] != null)
            {
                object[] insertdata = new object[5];
                insertdata[0] = objdal.Decode(Request.QueryString["reg_id"].ToString());
                insertdata[1] = objdal.Decode(Request.QueryString["id"]);
                DataSet ds_jobApply = obj_JobUser.GetUserData_by_Regid_AND_JobId(insertdata);
                if (ds_jobApply.Tables[0].Rows.Count > 0)
                {
                    string IsCompleted = ds_jobApply.Tables[0].Rows[0]["IsCompleted"].ToString();
                    if (IsCompleted == "C" || IsCompleted == "P")
                    {
                        Response.Redirect("logout.aspx", false);
                        return;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void CheckExclusiveEligibility()
    {
        try
        {

            if (hfExclusivePwd.Value == "Y")
            {
                string Disability_Type = ddl_disabilityType.SelectedValue.ToString();
                string ExclusivePwdCategary = HFExclusivePwdCategary.Value.ToString();
                var listDisability_Type = Disability_Type.ToString().Split(',');
                var listExclusivePwdCategary = ExclusivePwdCategary.ToString().Split(',');
                var IsPhysicalDisable = listExclusivePwdCategary.Intersect(listDisability_Type);

                string PhysicalDisable = "";

                foreach (string s in IsPhysicalDisable)
                {
                    PhysicalDisable += s + ",";
                }

                PhysicalDisable = PhysicalDisable.TrimEnd(',');
                hfPhysicalDisable.Value = PhysicalDisable;

                if (PhysicalDisable == "")
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Post is only for Physical Disable " + ExclusivePwdCategary + " Categary Candidate');", true);
                    return;
                }
            }
            else
            {
                hfPhysicalDisable.Value = "NA";
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


    protected void rbtn_DrivingLicense_SelectedIndexChanged(object sender, EventArgs e)
    {
        txt_DrivingLicenseNumber.Text = string.Empty;
        if (rbtn_DrivingLicense.SelectedValue.ToString() == "Y")
        {
            tr_driving_Lincence_Details.Visible = true;
            lbldrivingType.Visible = true;
            ddlDrivingLicense.Visible = true;
            lblDrivingLicenseNumber.Visible = true;
            txt_DrivingLicenseNumber.Visible = true;
        }
        else
        {
            tr_driving_Lincence_Details.Visible = false;
            ddlDrivingLicense.ClearSelection();
            ddlDrivingLicense.Visible = false;
            lbldrivingType.Visible = false;
            lblDrivingLicenseNumber.Visible = false;
            txt_DrivingLicenseNumber.Visible = false;

        }
    }

    protected void rbtnApprentice_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txt_Apprentice.Text = string.Empty;
            txtAppStartDuration.Text = string.Empty;
            txtAppEndDuration.Text = string.Empty;

            if (rbtnApprentice.SelectedItem.Value == "Y")
            {
                txt_Apprentice.Visible = true;
                txtAppStartDuration.Visible = true;
                txtAppEndDuration.Visible = true;
                txt_Apprentice_TextChanged(sender, e);
            }
            else
            {
                txt_Apprentice.Visible = false;
                txtAppStartDuration.Visible = false;
                txtAppEndDuration.Visible = false;
                txt_Apprentice.Text = "0";
                txt_Apprentice_TextChanged(sender, e);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


    protected void txtStartDuration_TextChanged(object sender, EventArgs e)
    {
        try
        {
            //DateTime dt1 = Convert.ToDateTime(txtAppStartDuration.Text);
            //DateTime dt2 = Convert.ToDateTime(txtAppEndDuration.Text);
            //TimeSpan ts = dt2.Subtract(dt1);

            if (!string.IsNullOrEmpty(txtAppStartDuration.Text.ToString()) && !string.IsNullOrEmpty(txtAppEndDuration.Text.ToString()))
            {
                //var startdate = DateTime.ParseExact(txtAppStartDuration.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
				//var enddate = DateTime.ParseExact(txtAppEndDuration.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
				//var res = (enddate - startdate).TotalDays;

				//var totalYears = Math.Truncate(res / 365);
				//txt_Apprentice.Text = totalYears.ToString();

				var startdate = DateTime.ParseExact(txtAppStartDuration.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
				var enddate = DateTime.ParseExact(txtAppEndDuration.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);

				// Calculate the difference in years, months, and days
				var diff = enddate - startdate;
				int years = (int)(diff.TotalDays / 365);
				int remainingDays = (int)(diff.TotalDays % 365);
				int months = remainingDays / 30;
				int days = remainingDays % 30;

				// Format the output as "X years Y months Z days"
				// txt_Apprentice.Text = $"{years} year{(years > 1 ? "s" : "")} {months} month{(months > 1 ? "s" : "")} {days} day{(days > 1 ? "s" : "")}";
				//txt_Apprentice.Text = String.Format("{0} Year{1} {2} Month{3} {4} Day{5}", years, (years != 1 ? "s" : ""), months, (months != 1 ? "s" : ""), days, (days != 1 ? "s" : ""));
				txt_Apprentice.Text = String.Format("{0} Years {1} Months {2} Days", years, months, days);
            }
            else if (!string.IsNullOrEmpty(txtAppStartDuration.Text.ToString()) && string.IsNullOrEmpty(txtAppEndDuration.Text.ToString()))
            {
                txt_Apprentice.Text = "0";
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Please Enter Start date and End Date.');", true);
                return;
            }

            ddlCategory_SelectedIndexChanged(sender, e);
            CheckExclusiveEligibility();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void txtEndDuration_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(txtAppStartDuration.Text.ToString()) && !string.IsNullOrEmpty(txtAppEndDuration.Text.ToString()))
            {
                //var startdate = DateTime.ParseExact(txtAppStartDuration.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
				//var enddate = DateTime.ParseExact(txtAppEndDuration.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
				//var res = (enddate - startdate).TotalDays;

				//var totalYears = Math.Truncate(res / 365);
				//txt_Apprentice.Text = totalYears.ToString();

				var startdate = DateTime.ParseExact(txtAppStartDuration.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
				var enddate = DateTime.ParseExact(txtAppEndDuration.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);

				// Calculate the difference between the two dates
				var difference = enddate - startdate;

				// Create a DateTime to represent the duration, starting from the base date of "01/01/0001"
				var duration = new DateTime(difference.Ticks);

				// Extract the number of years, months, and days from the duration
				int years = duration.Year - 1;  // Subtract 1 since the base year is 1, not 0
				int months = duration.Month - 1; // Subtract 1 for the same reason
				int days = duration.Day - 1;     // Subtract 1 for the same reason

				// Display the result as "X years Y months Z days"
				//  txt_Apprentice.Text = $"{years} year{(years != 1 ? "s" : "")} {months} month{(months != 1 ? "s" : "")} {days} day{(days != 1 ? "s" : "")}";
				txt_Apprentice.Text = String.Format("{0} Years {1} Months {2} Days", years, months, days);

				//var totalMonths = Math.Truncate((totalDays % 365) / 30);

            }
            else if (string.IsNullOrEmpty(txtAppStartDuration.Text.ToString()) && !string.IsNullOrEmpty(txtAppEndDuration.Text.ToString()))
            {
                txt_Apprentice.Text = "0";
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Please Enter Start date and End Date.');", true);
                return;
            }

            ddlCategory_SelectedIndexChanged(sender, e);
            CheckExclusiveEligibility();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }



    protected void txt_Apprentice_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlCategory_SelectedIndexChanged(sender, e);
            CheckExclusiveEligibility();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindTestCentre()
    {
        DataSet ds_Test_Centre = objdal.ExecDataSet(" SELECT Test_centerId, Id ,reg_Id ,Job_reg_No FROM dbo_mdl.tbl_Job_Applicants WHERE Id='" + objdal.Decode(Request.QueryString["id"]) + "' and reg_Id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "'");
        if (ds_Test_Centre.Tables[0].Rows.Count > 0)
        {
            ddl_Test_Centre.Items.FindByValue(ds_Test_Centre.Tables[0].Rows[0]["Test_centerId"].ToString()).Selected = true;
        }
    }

    //Mdl Employee Detail

    //

    public string RemoveSpecialChars(string str)
    {
        // Create  a string array and add the special characters you want to remove
        string[] chars = new string[] { ",", ".", "/", "!", "@", "#", "$", "%", "^", "*", "'", "\"", ";", "_", "(", ")", ":", "|", "[", "]" };
        //Iterate the number of times based on the String array length.
        for (int i = 0; i < chars.Length; i++)
        {
            if (str.Contains(chars[i]))
            {
                str = str.Replace(chars[i], "");
            }
        }
        return str;
    }


    //
    protected void rbtn_disciplianry_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtn_disciplianry.SelectedValue.ToString() == "Y")
        {
            //txt_disciplianryDetail.Visible = true;
            tr_disciplianryDetail.Visible = true;
        }
        else
        {
            //txt_disciplianryDetail.Visible = false;
            tr_disciplianryDetail.Visible = false;

        }
    }
    //

    private void BindPhysicalDisabilityPercentage()
    {
        ddl_disabilityType.ClearSelection();
        ddl_Percentage_disability.Items.Clear();
        ddl_Percentage_disability.Items.Add(new ListItem("Select", "0"));
        for (int i = 0; i < 100; i++)
        {
            ddl_Percentage_disability.Items.Add(new ListItem((i + 1).ToString(), (i + 1).ToString()));
        }
    }


    protected void rbtn_Shipbuilding_SelectedIndexChanged(object sender, EventArgs e)
    {

        MdlEmployee_Jobs();
      
        chkMDL.Checked = false;
        if (rbtn_Shipbuilding.SelectedItem.Value=="Y")
		{
			tr_MDL_Employee.Visible = true;
			tr_lbl_age_relaxation.Visible = true;
			checkAgerelaxation();
		}
		else
		{
			tr_MDL_Employee.Visible = false;
			tr_lbl_age_relaxation.Visible = true;
			checkAgerelaxation();
		}
    }


    public void MdlEmployee_Jobs()
    {
        string constring = ConfigurationManager.ConnectionStrings["mdlcconnect"].ConnectionString;
        using (SqlConnection con = new SqlConnection(constring))

        {
            con.Open();
            //   string query = "Update dbo_mdl.tbl_App_Shipment SET Order_id=@TransactionNumber,Remitance_Date=@TransactionDate, Payment_Mode=@Payment_Mode, amount=@amount , ispaid=@ispaid where Reg_id=@Reg_id and Job_id=@jobid";
            // SqlCommand cmd = new SqlCommand(query, con);
            SqlCommand cmd = new SqlCommand("usp_getjobpostdatabyId1", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Job_id", Session["Job_id"]);
            SqlDataAdapter Adp = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            Adp.Fill(dt);
            con.Close();
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["Is_MDL_Exp_required"].ToString() == "Y")
                {
                    if (rbtn_Shipbuilding.SelectedValue == "N")
                    {
                        lbl_job_post_for.Visible = true;
                        lbl_age_category.Visible = false;
                        lbl_job_post_for.Text = "Job does not fall under this category";
                        btnSubmit.Visible = false;
                        ddlCategory.Visible = false;
                    }
                    else
                    {
                        lbl_job_post_for.Visible = false;
                        lbl_age_category.Visible = true;
                        lbl_age_category.Text = "Eligible";
                        btnSubmit.Visible = true;
                        ddlCategory.Visible = true;



                    }

                }
                else
                {
                    lbl_job_post_for.Text = "";
                }


            }

        }
    }


    //added by rohit 22-02-2023
    protected void ddl_pState_SelectedIndexChanged(object sender, EventArgs e)
    {

        bindcity();

    }

    public void bindcity()
    {
        try
        {
            ddl_pState.Focus();
            string id = ddl_pState.SelectedValue.ToString();
            DataSet dspCity = objdal.ExecDataSet("SELECT City_id, City_Name FROM dbo.tbl_mst_City WHERE State_id=" + id + " AND City_del_sts='N' AND City_status='APP' ORDER BY City_Name");
            if (dspCity.Tables[0].Rows.Count > 0)
            {
                ddl_pCity.Items.Clear();
                ddl_pCity.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dspCity.Tables[0].Rows)
                {
                    ddl_pCity.Items.Add(new ListItem(dr["City_Name"].ToString(), dr["City_id"].ToString()));
                }
            }
            else
            {
                ddl_pCity.Items.Clear();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    //added by rohit 22-02-2023


   

    protected void addrssCheck_CheckedChanged(object sender, EventArgs e)
    {
        if(addrssCheck.Checked == true)
        {
            txt_pline1.Text = txt_line1.Text.ToString();
            txt_pline2.Text = txt_line2.Text.ToString();
            txt_pline3.Text = txt_line3.Text.ToString();
            ddl_pState.SelectedValue = ddl_State.SelectedValue;
            bindcity();
            ddl_pCity.SelectedValue = ddl_City.SelectedValue;
            txt_pin_pcode.Text = txt_pin_code.Text.ToString();
        }
        else
        {
            txt_pline1.Text = "";
            txt_pline2.Text = "";
            txt_pline3.Text = "";
            ddl_pState.SelectedValue = "0";
            ddl_pCity.SelectedValue = "0";
            txt_pin_pcode.Text = "";

        }


    }
}