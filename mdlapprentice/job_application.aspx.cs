using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.IO;
using ServiceProvider;
using System.Linq;
using System.Configuration;

public partial class job_application : ApprenticePortalUserSession
{
    #region Object Initialization

    DataTable dt;
    string User_id = "0";
    jobportal objdal = new jobportal();
    biztbl_state obj_state = new biztbl_state();
    biztbl_job_apply obj_jobapply = new biztbl_job_apply();
    IJob_Admin objJob = new Job_Admin();
    DataTable ds = new DataTable();
    IApp_User objApp = new App_User();

    int count1 = 0;
    int count2 = 0;
    int count3 = 0;

    #endregion

    #region Page Load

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

            if (!IsPostBack)
            {
                if (Request.QueryString["reg_id"] != null)
                {
					if (Session["reg_id"].ToString() == objdal.Decode(Request.QueryString["reg_id"].ToString())){
						Session["reg_id"] = objdal.Decode(Request.QueryString["reg_id"].ToString());
						Session["Job_id"] = objdal.Decode(Request.QueryString["id"]);                    
						bindTabs();
						bindStates();
						bindstate_domicile();
						Lodadata();
						bindBasicInfo();
						bindExamFee();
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

    #endregion

    #region Bind Data

    protected void bindTabs()
    {
        try
        {
            string job_id = objdal.Decode(Request.QueryString["id"].ToString());
            string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
            int strStage = objdal.ExecNonQuery("SELECT Stage FROM [dbo_mdl].[tbl_App_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
            string groupId = objdal.ExecScal("SELECT GroupId FROM [dbo_mdl].[tbl_App_post_job] WHERE Id = " + job_id + " ");
            Session["GroupId"] = groupId.ToString();

            int GroupId = Convert.ToInt32(groupId);
            if (GroupId == 4)
            {
                trNATS.Visible = true;
            }
            else
            {
                trNATS.Visible = false;
            }

            int Stage = Convert.ToInt32(strStage);

            if (Stage > 0)
            {
                ancEQ.HRef = "Educational_details.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
                liEQ.Attributes["class"] = "completed";
            }
            if (Stage > 1)
            {
                ancPaI.HRef = "Parent_JobInfo.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "&sts=W";
                liPaI.Attributes["class"] = "completed";
            }
            if (Stage > 2)
            {
                ancPS.HRef = "Photograph_Signature.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
                liPS.Attributes["class"] = "completed";
            }
            if (Stage > 3)
            {
                ancUD.HRef = "DocumentUpload.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
                liUD.Attributes["class"] = "completed";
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
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void Lodadata()
    {
        try
        {
            string ID = objdal.Decode(Request.QueryString["id"].ToString());
            DataSet ds = objApp.App_GetjobpostdatabyId(ID);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Session["Last_job_date"] = ds.Tables[0].Rows[0]["Last_date_apply"].ToString();
                Session["Details"] = ds.Tables[0];
                hf_age_on.Value = Convert.ToDateTime(ds.Tables[0].Rows[0]["Age_limit_on"].ToString()).ToString("dd/MM/yyyy");
                hf_age_max1.Value = ds.Tables[0].Rows[0]["Post_age_max"].ToString();
                hf_age_min1.Value = ds.Tables[0].Rows[0]["Post_age_min"].ToString();
                string groupD = "";
               groupD = ds.Tables[0].Rows[0]["Id"].ToString();

                hf_upperAgeAfterRelax.Value = ds.Tables[0].Rows[0]["UpperAgeAfterRelaxation"].ToString();

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Advertisement_no"].ToString()))
                {
                    fio_lbl_advt_no.Text = ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                    lbl_adv_no.Text = ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Job_title"].ToString()))
                {
                    lblJobName.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                    fio_lbl_job_title.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                    lbl_job_title.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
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

                //string isVIII = ds.Tables[0].Rows[0]["isVIII"].ToString();
                //string isSSC = ds.Tables[0].Rows[0]["isSSC"].ToString();
                //string is_ITI = ds.Tables[0].Rows[0]["is_ITI"].ToString();


                //if (isVIII == "Y")
                //{
                //    lblQualiRequired.Text = "VIII Std Or Above";
                //}
                //else if (isSSC == "Y")
                //{
                //    lblQualiRequired.Text = "SSC Std Or Above";
                //}
                //else if (is_ITI == "Y")
                //{
                //    lblQualiRequired.Text = "ITI";
                //}
                //else
                //{
                //    lblQualiRequired.Text = "NA";
                //}

                if (ds.Tables[0].Rows[0]["Education_Ids"].ToString() != "")
                {
                    DataSet ds_educ = new DataSet();

                    ds_educ = objApp.App_Get_Education_ids(ds.Tables[0].Rows[0]["Education_Ids"].ToString());
                    string education_name = "";
                    for (int i = 0; i < ds_educ.Tables[0].Rows.Count; i++)
                    {
                        education_name += ds_educ.Tables[0].Rows[i]["Education_name"].ToString() + ", ";
                    }
                    lblQualiRequired.Text = education_name;
                }
                else
                {
                    lblQualiRequired.Text = "NA";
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


                if (groupD == "34")
                {
                    tr_Test_Center.Visible = false;
                }
                else
                {
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["test_center_ids"].ToString()))
                    {
                        DataSet ds_TestCentre = objApp.App_Get_Job_test_center(ds.Tables[0].Rows[0]["test_center_ids"].ToString());
                        ddl_Test_Centre.Items.Add(new ListItem("Select", "0"));
                        if (ds_TestCentre.Tables[0].Rows.Count > 0)
                        {

                            foreach (DataRow dr in ds_TestCentre.Tables[0].Rows)
                            {
                                ddl_Test_Centre.Items.Add(new ListItem(dr["TestCenter_Name"].ToString(), dr["TestCenter_Id"].ToString()));
                            }
                            BindTestCentre();
                        }
                        //email = dt.Rows[0]["Email"].ToString();

                        else
                        {
                            tr_Test_Center.Visible = false;
                        }
                    }
                }

         

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["GroupId"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["GroupId"].ToString() == "5")
                    {
                        td_AFC.Visible = false;
                        td_ex.Visible = true;
                    }
                    else
                    {
                        td_ex.Visible = false;
                        td_AFC.Visible = true;
                    }
                }
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    #region Button Click Events

    protected void btnSubmit_Click1(object sender, EventArgs e)
    {
        try{
			if (rbtnphysicalDetails.SelectedValue.ToString() == "Yes")
			{
				if (ddl_Percentage_disability.SelectedValue.ToString() == "0")
				{
					lblPercentageError.Visible = true;
					ddl_disabilityType.Focus();
					return;
				}
				else
				{
					lblPercentageError.Visible = false;
				}
			}
			else
			{
				PhysicalDetail.Visible = false;
				ddl_Percentage_disability.ClearSelection();
				ddl_disabilityType.ClearSelection();
				lblPercentageError.Visible = false;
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

			object[] insertdata = new object[53];

			insertdata[0] = ddlpostapplied.SelectedItem.Text.ToString();
			insertdata[1] = lblSalutation.Text.ToString();
			insertdata[2] = txtFirstName.Text.ToString();
			insertdata[3] = txtMiddleName.Text.ToString();
			insertdata[4] = txtLastName.Text.ToString();
			insertdata[5] = ddlfatherSalutation.SelectedItem.Text.ToString();
			insertdata[6] = txtFfirstName.Text.ToString();
			insertdata[7] = txtFmiddleName.Text.ToString();
			insertdata[8] = txtFlastname.Text.ToString();
			insertdata[9] = rbtnListGender.SelectedItem.Text.ToString();
			insertdata[10] = ddlmaritaialStatus.SelectedItem.Text.ToString();
			insertdata[11] = txt_emailid.Text.ToString();
			insertdata[12] = txt_alternate_emailid.Text.ToString();
			insertdata[13] = txt_mobile_no.Text.ToString();
			insertdata[14] = txt_alternate_mobile_no.Text.ToString();

			if (ddlHusbandSatutaion.SelectedValue == "Select")
			{
				insertdata[15] = ddlHusbandSatutaion.SelectedItem.Text.ToString();
			}
			else
			{
				insertdata[15] = DBNull.Value;
			}

			insertdata[16] = txtHfirstName.Text.ToString();
			insertdata[17] = txtHmName.Text.ToString();
			insertdata[18] = txtHlastNmae.Text.ToString();
			insertdata[19] = ddl_states.SelectedItem.Text.ToString();
			insertdata[20] = txt_prev_advt_ref_no.Text.ToString(); //Employment Exchange field replaced by prev_advt_ref_no 
			if (ddl_Test_Centre.SelectedValue.ToString() != "0")
			{
				insertdata[21] = ddl_Test_Centre.SelectedValue.ToString();//53
			}
			else
			{
				insertdata[21] = DBNull.Value;
			}

			if (ddl_Secondary_Test_Centre.SelectedValue.ToString() != "0")
			{
				insertdata[51] = ddl_Secondary_Test_Centre.SelectedValue.ToString();//53
			}
			else
			{
				insertdata[51] = DBNull.Value;
			}

			if (!string.IsNullOrEmpty(txtExtraField1.Text.ToString()))
			{
				insertdata[22] = txtExtraField1.Text.ToString();//46
			}
			else
			{
				insertdata[22] = DBNull.Value;
			}
			if (!string.IsNullOrEmpty(txtExtraField2.Text.ToString()))
			{
				insertdata[23] = txtExtraField2.Text.ToString();//47
			}
			else
			{
				insertdata[23] = DBNull.Value;
			}
			if (!string.IsNullOrEmpty(txtExtraField3.Text.ToString()))
			{
				insertdata[24] = txtExtraField3.Text.ToString();//48
			}
			else
			{
				insertdata[24] = DBNull.Value;
			}
			if (!string.IsNullOrEmpty(txtExtraField4.Text.ToString()))
			{
				insertdata[25] = txtExtraField4.Text.ToString();//49
			}
			else
			{
				insertdata[25] = DBNull.Value;
			}
			if (!string.IsNullOrEmpty(txtExtraField5.Text.ToString()))
			{
				insertdata[26] = txtExtraField5.Text.ToString();//50
			}
			else
			{
				insertdata[26] = DBNull.Value;
			}

			if (!string.IsNullOrEmpty(lbl_age_relaxation.Text.ToString()))
			{
				insertdata[27] = lbl_age_relaxation.Text.ToString();//51
			}
			else
			{
				insertdata[27] = DBNull.Value;
			}
			if (!string.IsNullOrEmpty(lbl_age.Text.ToString()))
			{
				insertdata[28] = lbl_age.Text.ToString();//52
			}
			else
			{
				insertdata[28] = DBNull.Value;
			}
		   //Convert.ToDateTime((txt_last_date_apply.Text)
			//insertdata[29] = objdal.DateConvert(txtdob.Text.ToString()); //21
			//insertdata[29] =  Convert.ToDateTime(txtdob.Text); //21
			//insertdata[29] = Convert.ToDateTime(txtdob.Text.ToString()).ToString("yyyy/MM/dd"); //21
			
			insertdata[29] = objdal.DateConvert(txtdob.Text.ToString());
			insertdata[30] = lbl_nationality.Text.ToString();//22

			insertdata[31] = ddlReligion.SelectedItem.Text.ToString();//23
			insertdata[32] = txtOtherReligion.Text.ToString();//24

			insertdata[33] = ddlCategory.SelectedItem.Text.ToString();//25

			if (rbtnphysicalDetails.SelectedItem.Text.ToString() == "Yes")
			{
				insertdata[34] = "Y";//26
			}
			else
			{
				insertdata[34] = "N";
			}

			if (rbtnphysicalDetails.SelectedItem.Text.ToString() == "Yes")//27
			{
				if (ddl_disabilityType.SelectedItem.Text.ToString() != "Select")
				{
					insertdata[35] = ddl_disabilityType.SelectedItem.Text.ToString();
				}
				else
				{
					insertdata[35] = DBNull.Value;
				}
			}
			else
			{
				insertdata[35] = DBNull.Value;
			}

			if (ddl_Percentage_disability.SelectedIndex > 0)//28
			{
				insertdata[36] = ddl_Percentage_disability.SelectedItem.Text.ToString();
			}
			else
			{
				insertdata[36] = DBNull.Value;
			}

			if (td_AFC.Visible == true)
			{
				if (rtbnAFC.SelectedValue == "Yes") //chkAFC.Checked == true
				{
					insertdata[37] = 'Y';
				}
				else
				{
					insertdata[37] = 'N';
				}
				insertdata[50] = DBNull.Value;
			}
			else
			{
				insertdata[37] = DBNull.Value;
				if (rbtn_exserviceman.SelectedValue == "Yes")
				{
					insertdata[50] = 'Y';
				}
				else
				{
					insertdata[50] = 'N';
				}
			}

			insertdata[38] = txt_line1.Text.ToString();//36
			insertdata[39] = txt_line2.Text.ToString();//37
			insertdata[40] = txt_line3.Text.ToString();//38 
			insertdata[41] = ddl_City.SelectedItem.Text.ToString(); //txt_city.Text.ToString(); 
			insertdata[42] = ddl_State.SelectedItem.Text.ToString().Trim(); //txt_state.Text.ToString(); 
			insertdata[43] = txt_pin_code.Text.ToString();//41
			insertdata[44] = txt_prev_job_title.Text.ToString();//42  prev_job_title
			insertdata[45] = IpAddress();//43
			insertdata[46] = objdal.Decode(Request.QueryString["reg_id"].ToString());//44
			insertdata[47] = objdal.Decode(Request.QueryString["id"]);//45 
			insertdata[48] = hfExamFee.Value;
			insertdata[49] = txt_NATS_id.Text.ToString();
			//ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Reach Before data save');", true);
			string str = objApp.App_Update_Personal_Information(insertdata);
			//ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Reach After data save');", true);
			if (str == "1")
			{
				string job_id = objdal.Decode(Request.QueryString["id"].ToString());
				string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
				string strStage = objdal.ExecScal("SELECT Stage FROM [dbo_mdl].[tbl_App_Job_Applicants] WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
				int Stage = Convert.ToInt32(strStage);

				if (Stage > 1)
				{
				}
				else
				{
					int StageUpdate = objdal.ExecNonQuery("UPDATE [dbo_mdl].[tbl_App_Job_Applicants] SET Stage=1 WHERE Id=" + job_id + " and reg_Id=" + reg_id + " ");
				}

				Response.Redirect("Educational_details.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
			}
		}
        catch (Exception ex)
        {
			
ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert("+ex.ToString()+");", true);
			//ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert("+ex.ToString()+");", true);
        }
    }

    #endregion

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
            DataSet ds = objApp.App_GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"].ToString()));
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
                            //          details.Visible = false;
                        }
                        else
                        {
                            //        details.Visible = true;
                            if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH")
                            {
                                //        lbl_amount.Text = "0";
                                //          Session["lbl_amount"] = "0";
                            }
                            else
                            {
                                //      lbl_amount.Text = ds.Tables[0].Rows[0]["General_fees"].ToString();
                                //    Session["lbl_amount"] = ds.Tables[0].Rows[0]["General_fees"].ToString();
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
                    if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH")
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

            #region OBC CL
            if (ddlCategory.SelectedValue == "OBC(CL)")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "obccl")
                    {
                        if (ds.Tables[0].Rows[0]["Obc_fees"].ToString() == null || ds.Tables[0].Rows[0]["Obc_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Obc_fees"].ToString() == "0")
                        {
                            //    details.Visible = false;
                        }
                        else
                        {
                            //  details.Visible = true;
                            if (rbtnphysicalDetails.SelectedValue.ToString() == "No")
                            {
                                Session["lbl_amount"] = ds.Tables[0].Rows[0]["Obc_fees"].ToString();
                            }
                            else
                            {
                                if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH")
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

                }

                if (rbtnphysicalDetails.SelectedValue.ToString() == "No")
                {
                    lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["Obc_age_relaxation"].ToString();
                }
                else
                {
                    if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH")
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

            #region OBC NCL
            if (ddlCategory.SelectedValue == "OBC(NCL)")
            {
                // divNCL.Visible = true;

                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "obcncl")
                    {
                        if (ds.Tables[0].Rows[0]["Obc_ncl_fees"].ToString() == null || ds.Tables[0].Rows[0]["Obc_ncl_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Obc_ncl_fees"].ToString() == "0")
                        {
                            //    details.Visible = false;
                        }
                        else
                        {
                            //  details.Visible = true;
                            if (rbtnphysicalDetails.SelectedValue.ToString() == "No")
                            {
                                Session["lbl_amount"] = ds.Tables[0].Rows[0]["Obc_ncl_fees"].ToString();
                            }
                            else
                            {
                                if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH")
                                {
                                    //    lbl_amount.Text = "0";
                                    Session["lbl_amount"] = "0";
                                }
                                else
                                {
                                    //  lbl_amount.Text = ds.Tables[0].Rows[0]["Obc_fees"].ToString();
                                    Session["lbl_amount"] = ds.Tables[0].Rows[0]["Obc_ncl_fees"].ToString();
                                }
                            }
                        }
                    }
                }

                if (rbtnphysicalDetails.SelectedValue.ToString() == "No")
                {
                    lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["Obc_ncl_age_relaxation"].ToString();
                }
                else
                {
                    if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH")
                    {
                        lbl_rex.Text = hf_rex.Value = (10 + Convert.ToInt32(ds.Tables[0].Rows[0]["Obc_ncl_age_relaxation"])).ToString();
                    }
                    else
                    {
                        lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["Obc_ncl_age_relaxation"].ToString();
                    }
                }
            }
            else
            {
                // divNCL.Visible = false;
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
                    if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH")
                    {
                        lbl_rex.Text = hf_rex.Value = (10 + Convert.ToInt32(ds.Tables[0].Rows[0]["Sc_age_relaxation"])).ToString();
                    }
                    else
                    {
                        lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["Sc_age_relaxation"].ToString();
                    }
                }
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
                            //details.Visible = true;
                            //lbl_amount.Text = ds.Tables[0].Rows[0]["St_fees"].ToString();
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
                    if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH")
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

            #region EWS
            if (ddlCategory.SelectedValue == "EWS")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "ews")
                    {
                        if (ds.Tables[0].Rows[0]["EWS_fees"].ToString() == null || ds.Tables[0].Rows[0]["EWS_fees"].ToString() == "" || ds.Tables[0].Rows[0]["EWS_fees"].ToString() == "0")
                        {
                            //details.Visible = false;
                        }
                        else
                        {
                            //details.Visible = true;
                            //lbl_amount.Text = ds.Tables[0].Rows[0]["St_fees"].ToString();
                            Session["lbl_amount"] = ds.Tables[0].Rows[0]["EWS_fees"].ToString();
                        }
                    }

                }
                if (rbtnphysicalDetails.SelectedValue.ToString() == "No")
                {
                    lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["EWS_age_relaxation"].ToString();
                }
                else
                {
                    if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH")
                    {
                        lbl_rex.Text = hf_rex.Value = (10 + Convert.ToInt32(ds.Tables[0].Rows[0]["EWS_age_relaxation"])).ToString();
                    }
                    else
                    {
                        lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["EWS_age_relaxation"].ToString();
                    }
                }

            }
            #endregion

            #region SEBC
            if (ddlCategory.SelectedValue == "SEBC")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "sebc")
                    {
                        if (ds.Tables[0].Rows[0]["SEBC_fees"].ToString() == null || ds.Tables[0].Rows[0]["SEBC_fees"].ToString() == "" || ds.Tables[0].Rows[0]["SEBC_fees"].ToString() == "0")
                        {
                            //details.Visible = false;
                        }
                        else
                        {
                            //details.Visible = true;
                            //lbl_amount.Text = ds.Tables[0].Rows[0]["St_fees"].ToString();
                            Session["lbl_amount"] = ds.Tables[0].Rows[0]["SEBC_fees"].ToString();
                        }
                    }

                }
                if (rbtnphysicalDetails.SelectedValue.ToString() == "No")
                {
                    lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["SEBC_age_relaxation"].ToString();
                }
                else
                {
                    if (ddl_disabilityType.SelectedItem.Text == "VH" || ddl_disabilityType.SelectedItem.Text == "HH" || ddl_disabilityType.SelectedItem.Text == "OH")
                    {
                        lbl_rex.Text = hf_rex.Value = (10 + Convert.ToInt32(ds.Tables[0].Rows[0]["SEBC_age_relaxation"])).ToString();
                    }
                    else
                    {
                        lbl_rex.Text = hf_rex.Value = ds.Tables[0].Rows[0]["SEBC_age_relaxation"].ToString();
                    }
                }

            }
            #endregion


            #region age_rex_update
            if (ddlCategory.SelectedValue != "Select")
            {
                string dob = txtdob.Text;
                string age_on = hf_age_on.Value;
                int max = Convert.ToInt32(hf_age_max1.Value) + Convert.ToInt32(lbl_rex.Text);
                int min = Convert.ToInt32(hf_age_min1.Value);
                int upperAgeAfterRelax = Convert.ToInt32(hf_upperAgeAfterRelax.Value);
                string a = GetRelax(dob, age_on, max, min, upperAgeAfterRelax);
				//lblExamFee.Text = "dob => " + dob + ", age_on => " + age_on + ", max => " + max + ", min => " + min + ", upperAgeAfterRelax => " + upperAgeAfterRelax + ", a => " + a;
                if (a == "NO")
                {
                    lbl_age_category.Text = "Eligible";
                    lbl_age_category.Visible = true;

                    #region Exam Fee

                    int ExamFee = 0;
                    DataSet dsExamFee = objdal.ExecDataSet(" SELECT * FROM dbo_mdl.tbl_App_post_job WHERE Id='" + objdal.Decode(Request.QueryString["id"]) + "' ");
                    if (dsExamFee.Tables[0].Rows.Count > 0)
                    {
                        if (ds.Tables[0].Rows[0]["post_only_for"].ToString().Contains("pd"))
                        {
                            if (rbtnphysicalDetails.SelectedValue.ToString() == "Yes")
                            {
                                if (ddlCategory.SelectedValue.ToString() == "SC")
                                {
                                    ExamFee = 0;
                                }
                                else if (ddlCategory.SelectedValue.ToString() == "ST")
                                {
                                    ExamFee = 0;
                                }
                                else
                                {
                                    ExamFee = Convert.ToInt32(dsExamFee.Tables[0].Rows[0]["Physical_disability_fees"].ToString().Trim());
                                }
                            }
                            else
                            {
                                if (ddlCategory.SelectedValue.ToString() == "General")
                                {
                                    ExamFee = Convert.ToInt32(dsExamFee.Tables[0].Rows[0]["General_fees"].ToString().Trim());
                                }
                                else if (ddlCategory.SelectedValue.ToString() == "OBC(CL)")
                                {
                                    ExamFee = Convert.ToInt32(dsExamFee.Tables[0].Rows[0]["Obc_fees"].ToString().Trim());
                                }
                                else if (ddlCategory.SelectedValue.ToString() == "OBC(NCL)")
                                {
                                    ExamFee = Convert.ToInt32(dsExamFee.Tables[0].Rows[0]["Obc_ncl_fees"].ToString().Trim());
                                }
                                else if (ddlCategory.SelectedValue.ToString() == "SC")
                                {
                                    if (rbtnphysicalDetails.SelectedValue.ToString() == "Yes")
                                    {
                                        ExamFee = 0;
                                    }
                                    else
                                    {
                                        ExamFee = Convert.ToInt32(dsExamFee.Tables[0].Rows[0]["Sc_fees"].ToString().Trim());
                                    }
                                }
                                else if (ddlCategory.SelectedValue.ToString() == "ST")
                                {
                                    if (rbtnphysicalDetails.SelectedValue.ToString() == "Yes")
                                    {
                                        ExamFee = 0;
                                    }
                                    else
                                    {
                                        ExamFee = Convert.ToInt32(dsExamFee.Tables[0].Rows[0]["St_fees"].ToString().Trim());
                                    }
                                }

                                else if (ddlCategory.SelectedValue.ToString() == "EWS")
                                {
                                    ExamFee = Convert.ToInt32(dsExamFee.Tables[0].Rows[0]["EWS_fees"].ToString().Trim());
                                }
                                else if (ddlCategory.SelectedValue.ToString() == "SEBC")
                                {
                                    ExamFee = Convert.ToInt32(dsExamFee.Tables[0].Rows[0]["SEBC_fees"].ToString().Trim());
                                }
                            }
                        }
                        else
                        {
                            if (ddlCategory.SelectedValue.ToString() == "General")
                            {
                                ExamFee = Convert.ToInt32(dsExamFee.Tables[0].Rows[0]["General_fees"].ToString().Trim());
                            }
                            else if (ddlCategory.SelectedValue.ToString() == "OBC(CL)")
                            {
                                ExamFee = Convert.ToInt32(dsExamFee.Tables[0].Rows[0]["Obc_fees"].ToString().Trim());
                            }
                            else if (ddlCategory.SelectedValue.ToString() == "OBC(NCL)")
                            {
                                ExamFee = Convert.ToInt32(dsExamFee.Tables[0].Rows[0]["Obc_ncl_fees"].ToString().Trim());
                            }
                            else if (ddlCategory.SelectedValue.ToString() == "SC")
                            {
                                if (rbtnphysicalDetails.SelectedValue.ToString() == "Yes")
                                {
                                    ExamFee = 0;
                                }
                                else
                                {
                                    ExamFee = Convert.ToInt32(dsExamFee.Tables[0].Rows[0]["Sc_fees"].ToString().Trim());
                                }
                               
                            }
                            else if (ddlCategory.SelectedValue.ToString() == "ST")
                            {
                                if (rbtnphysicalDetails.SelectedValue.ToString() == "Yes")
                                {
                                    ExamFee = 0;
                                }
                                else
                                {
                                    ExamFee = Convert.ToInt32(dsExamFee.Tables[0].Rows[0]["St_fees"].ToString().Trim());
                                }
                              
                            }
                            else if (ddlCategory.SelectedValue.ToString() == "EWS")
                            {
                                ExamFee = Convert.ToInt32(dsExamFee.Tables[0].Rows[0]["EWS_fees"].ToString().Trim());
                            }
                            else if (ddlCategory.SelectedValue.ToString() == "SEBC")
                            {
                                ExamFee = Convert.ToInt32(dsExamFee.Tables[0].Rows[0]["SEBC_fees"].ToString().Trim());
                            }
                        }
                    }

                    lblExamFee.Text = ExamFee.ToString() + " " + "Rs.";
                    hfExamFee.Value = ExamFee.ToString();
                    btnSubmit.Enabled = true;

                    #endregion

                }
                else
                {
                     lblExamFee.Text = "";
					 hfExamFee.Value = "";

					 lbl_age_category.Text = "Age Limit exceeds.<br>You are not eligible for this Job Post.";
					 btnSubmit.Enabled = false;
					 //lbl_age_category.Text = a;
					 lbl_age_category.Visible = true;
					 //ddlCategory.ClearSelection();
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
            DataSet ds = objApp.App_GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"].ToString()));
            string[] get_post_id;
            string get_post_chk = "";
            if (ddlCategory.SelectedValue != "Select")
            {
                get_post_chk = RemoveSpecialChars(ddlCategory.SelectedValue.ToLower());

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
                    lblExamFee.Text = "";
                    hfExamFee.Value = "";

                    lbl_job_post_for.Text = "Job does not fall under this category";
                    lbl_age_category.Visible = false;
                    //btnSubmit.Visible = false;
                    //ddlCategory.ClearSelection();
                }

                else
                {
                    lbl_job_post_for.Text = "";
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
            string age = hf_age.Value;
            lbl_age.Text = age;
            Category_relaxation();
            Category_Jobs();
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
                age_on1 = mm + "/" + dd + "/" + yy;
            }
            string msg = "Invalid date of birth";
            DateTime birthDate = Convert.ToDateTime(date);
            DateTime age_cal_on = Convert.ToDateTime(age_on1);
            if (birthDate >= DateTime.Today)
            {

                return msg;
            }
            TimeSpanToDate(age_cal_on, birthDate, out years, out months, out days);
            msg = " On " + age_cal_on.ToString("dd/MMM/yyyy") + " is " + years.ToString() + " Years " + months.ToString() + " Months " + days.ToString() + " Days ";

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

            string dd2 = "";
            string mm2 = "";
            string yy2 = "";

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

            string[] age_on_date = age_on.Split('/');
            string age_on_date1 = "";
            if (tempdate.Length == 3)
            {
                dd2 = age_on_date[0];
                mm2 = age_on_date[1];
                yy2 = age_on_date[2];
                yy2 = yy2.Substring(0, 4);
                age_on_date1 = mm2 + "/" + dd2 + "/" + yy2;
            }

            string msg = "0";
            DateTime birthDate = Convert.ToDateTime(date);
            DateTime age_cal_on = Convert.ToDateTime(age_on_date1);
            if (birthDate >= DateTime.Today)
            {
                return msg;
            }

            TimeSpanToDate(age_cal_on, birthDate, out years, out months, out days);
            //Changing below if condition in oreder to check max age criteria for updated age relaxation procedure.
            //if (years<=max)       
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
                string[] tempdate1 = age_on.Split('/');
                if (tempdate1.Length >= 3)
                {
                    mm1 = tempdate1[0];
                    dd1 = tempdate1[1];
                    if (Convert.ToInt32(dd) == Convert.ToInt32(dd1) && Convert.ToInt32(mm) == Convert.ToInt32(mm1))
                    {
                        //Added following code in order to get 'Day' or 'Days' accordingly
                        msg = Convert.ToString((years - max == 0) ? "" : Convert.ToString((years - max == 1) ? "1 Year " : Convert.ToString(years - max) + " Years "));
                        msg = Convert.ToString((months == 0) ? msg : Convert.ToString((months == 1) ? msg + "1 Month " : msg + Convert.ToString(months) + " Months "));
                        msg = Convert.ToString((days == 0) ? msg : Convert.ToString((days == 1) ? msg + "1 Day " : msg + Convert.ToString(days) + " Days "));
                    }
                    else
                    {
                        //Added following code in order to get 'Day' or 'Days' accordingly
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

    // public static string GetRelax(string args, string age_on, int max, int min, int upperAgeAfterRelax)
    // {
        // //try
        // //{
            // int years = -1, months = -1, days = -1;
            // string dd = "";
            // string mm = "";
            // string yy = "";

            // string dd2 = "";
            // string mm2 = "";
            // string yy2 = "";

        // //string[] tempdate = args.Split('/');
        // //string date = "";
        // //if (tempdate.Length == 3)
        // //{
        // //    dd = tempdate[0];
        // //    mm = tempdate[1];
        // //    yy = tempdate[2];
        // //    yy = yy.Substring(0, 4);
        // //    date = mm + "/" + dd + "/" + yy;
        // //}

        // //string[] age_on_date = age_on.Split('/');
        // //string age_on_date1 = "";
        // //if (tempdate.Length == 3)
        // //{
        // //    dd2 = age_on_date[0];
        // //    mm2 = age_on_date[1];
        // //    yy2 = age_on_date[2];
        // //    yy2 = yy2.Substring(0, 4);
        // //    age_on_date1 = mm2 + "/" + dd2 + "/" + yy2;
        // //}

        // string date = Convert.ToDateTime(args).ToString("yyyy/MM/dd");
        // string age_on_date1 = Convert.ToDateTime(age_on).ToString("yyyy/MM/dd");

        // string msg = "0";
        // DateTime birthDate = Convert.ToDateTime(date);
        // DateTime age_cal_on = Convert.ToDateTime(age_on_date1);
        // if (birthDate >= DateTime.Today)
        // {
            // return msg;
        // }

        // TimeSpanToDate(age_cal_on, birthDate, out years, out months, out days);

        // if (years < min)
        // {
            // msg = "Minimum age criteria not fulfilled.";
            // return msg;
        // }

        // if (years > upperAgeAfterRelax)
        // {
            // msg = "Minimum age criteria not fulfilled.";
            // return msg;
        // }

        // if (years < max || (years == max && ((months == 0 && days <= 0) && (months <= 0 && days == 0))))
        // {
            // msg = "NO";
        // }
        // else
        // {
            // string dd1 = "";
            // string mm1 = "";
            // string[] tempdate1 = age_on.Split('/');
            // if (tempdate1.Length >= 3)
            // {
                // mm1 = tempdate1[0];
                // dd1 = tempdate1[1];
                // if (Convert.ToInt32(dd) == Convert.ToInt32(dd1) && Convert.ToInt32(mm) == Convert.ToInt32(mm1))
                // {
                    // //Added following code in order to get 'Day' or 'Days' accordingly
                    // msg = Convert.ToString((years - max == 0) ? "" : Convert.ToString((years - max == 1) ? "1 Year " : Convert.ToString(years - max) + " Years "));
                    // msg = Convert.ToString((months == 0) ? msg : Convert.ToString((months == 1) ? msg + "1 Month " : msg + Convert.ToString(months) + " Months "));
                    // msg = Convert.ToString((days == 0) ? msg : Convert.ToString((days == 1) ? msg + "1 Day " : msg + Convert.ToString(days) + " Days "));
                // }
                // else
                // {
                    // //Added following code in order to get 'Day' or 'Days' accordingly
                    // msg = Convert.ToString((years - max == 0) ? "" : Convert.ToString((years - max == 1) ? "1 Year " : Convert.ToString(years - max) + " Years "));
                    // msg = Convert.ToString((months == 0) ? msg : Convert.ToString((months == 1) ? msg + "1 Month " : msg + Convert.ToString(months) + " Months "));
                    // msg = Convert.ToString((days == 0) ? msg : Convert.ToString((days == 1) ? msg + "1 Day " : msg + Convert.ToString(days) + " Days "));
                // }
            // }
        // }

        // return msg;
        // //}
        // //catch (Exception ex)
        // //{
        // //    return ex.Message.ToString();
        // //}
    // }

    protected void rbtnphysicalDetails_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtnphysicalDetails.SelectedValue.ToString() == "Yes")
        {
            ddl_disabilityType.ClearSelection();
            ddl_Percentage_disability.Items.Clear();
            ddl_Percentage_disability.Items.Add(new ListItem("Select", "0"));

            for (int i = 0; i < 100; i++)
            {
                ddl_Percentage_disability.Items.Add(new ListItem((i + 1).ToString(), (i + 1).ToString()));
            }
            PhysicalDetail.Visible = true;
        }
        else
        {
            PhysicalDetail.Visible = false;
            ddl_Percentage_disability.ClearSelection();
            ddl_disabilityType.ClearSelection();
        }
        Category_relaxation();
    }

    private void bindstate_domicile()
    {
        DataSet ds = objJob.GetStates();

        ddl_states.Items.Add(new ListItem("Select", "0"));
        foreach (DataRow dr in ds.Tables[0].Rows)
        {
            ddl_states.Items.Add(new ListItem(dr["state_name"].ToString(), dr["ID"].ToString()));
        }
    }

    private void bindExamFee()
    {
        string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
        string Job_id = objdal.Decode(Request.QueryString["id"].ToString());

        DataSet dsExamFee = objdal.ExecDataSet(" SELECT * FROM dbo_mdl.tbl_App_Job_Applicants WHERE Id=" + Job_id + " AND reg_Id=" + reg_id + " ");
        if (dsExamFee.Tables[0].Rows.Count > 0)
        {
            if (!string.IsNullOrEmpty(dsExamFee.Tables[0].Rows[0]["Exam_Fee"].ToString()))
            {
                lblExamFee.Text = dsExamFee.Tables[0].Rows[0]["Exam_Fee"].ToString().Trim() + " " + "Rs.";
                hfExamFee.Value = dsExamFee.Tables[0].Rows[0]["Exam_Fee"].ToString().Trim();
            }
        }

    }

    private void bindBasicInfo()
    {
        string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
        DataSet ds = objApp.App_User_GetUserData(reg_id);
        if (ds.Tables[0].Rows.Count > 0)
        {
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["NATS_Portal_Enrollment_id"].ToString()))
            {
                txt_NATS_id.Text = ds.Tables[0].Rows[0]["NATS_Portal_Enrollment_id"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["salutation"].ToString()))
            {
                lblSalutation.Text = ds.Tables[0].Rows[0]["salutation"].ToString();
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["gender"].ToString()))
            {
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
                txtdob.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["date_of_birth"].ToString()).ToString("dd/MM/yyyy");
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


            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["OtherReligion"].ToString()))
            {
                txtOtherReligion.Text = ds.Tables[0].Rows[0]["OtherReligion"].ToString();
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Category"].ToString()))
            {
				if(ds.Tables[0].Rows[0]["Category"].ToString() != "")
					ddlCategory.Enabled = false;
                ddlCategory.Items.FindByText(ds.Tables[0].Rows[0]["Category"].ToString()).Selected = true;
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Religion"].ToString()))
            {
                ddlReligion.Items.FindByText(ds.Tables[0].Rows[0]["Religion"].ToString()).Selected = true;
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Person_With_Disability"].ToString()))
            {
                if (ds.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y")
                {
                    rbtnphysicalDetails.Items.FindByText("Yes").Selected = true;
                    rbtnphysicalDetails.Items.FindByText("No").Selected = false;
                    PhysicalDetail.Visible = true;
                }
                else
                {
                    rbtnphysicalDetails.Items.FindByText("No").Selected = true;
                    rbtnphysicalDetails.Items.FindByText("Yes").Selected = false;
                    PhysicalDetail.Visible = false;
                    ddl_disabilityType.ClearSelection();
                    ddl_Percentage_disability.Items.Clear();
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
            else
            {
                ddl_Percentage_disability.Items.Clear();
                ddl_Percentage_disability.Items.Add(new ListItem("Select", "0"));

                for (int i = 0; i < 100; i++)
                {
                    ddl_Percentage_disability.Items.Add(new ListItem((i + 1).ToString(), (i + 1).ToString()));
                }
            }


            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["IsAFC"].ToString())) //AFC New field
            {
                if (ds.Tables[0].Rows[0]["IsAFC"].ToString() == "Y")
                {
                    //chkAFC.Checked = true;
                    rtbnAFC.SelectedValue = "Yes";
                }
                else
                {
                    //chkAFC.Checked = false;
                    rtbnAFC.SelectedValue = "No";
                }
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ex_Servicemen"].ToString())) //AFC New field
            {
                if (ds.Tables[0].Rows[0]["ex_Servicemen"].ToString() == "Y")
                {
                    //chkAFC.Checked = true;
                    rbtn_exserviceman.SelectedValue = "Yes";
                }
                else
                {
                    //chkAFC.Checked = false;
                    rbtn_exserviceman.SelectedValue = "No";
                }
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
                ddl_State.Items.FindByText(ds.Tables[0].Rows[0]["State"].ToString()).Selected = true;
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Pin_Code"].ToString()))
            {
                txt_pin_code.Text = ds.Tables[0].Rows[0]["Pin_Code"].ToString();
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
                }
                ddl_City.Items.FindByText(ds.Tables[0].Rows[0]["City"].ToString()).Selected = true;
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
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ExtraField1"].ToString()))
            {
                txtExtraField1.Text = ds.Tables[0].Rows[0]["ExtraField1"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ExtraField2"].ToString()))
            {
                txtExtraField2.Text = ds.Tables[0].Rows[0]["ExtraField2"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ExtraField3"].ToString()))
            {
                txtExtraField3.Text = ds.Tables[0].Rows[0]["ExtraField3"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ExtraField4"].ToString()))
            {
                txtExtraField4.Text = ds.Tables[0].Rows[0]["ExtraField4"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ExtraField5"].ToString()))
            {
                txtExtraField5.Text = ds.Tables[0].Rows[0]["ExtraField5"].ToString();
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

    protected void ddl_disabilityType_SelectedIndexChanged(object sender, EventArgs e)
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
                 lbl_age_relaxation.Text = GetRelaxOnPage(txtdob.Text.ToString(), hf_age_on.Value.ToString(), Convert.ToInt32(hf_age_max1.Value.ToString()), Convert.ToInt32(hf_age_min1.Value.ToString()));
            }
            if (ddlCategory.SelectedValue != "Select")
            {
                Category_relaxation();
                Category_Jobs();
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
                age_on1 = mm + "/" + dd + "/" + yy;
            }
            string msg = "Invalid date of birth";
            DateTime birthDate = Convert.ToDateTime(date);
            DateTime age_cal_on = Convert.ToDateTime(age_on1);
            if (birthDate >= DateTime.Today)
            {

                return msg;
            }
            TimeSpanToDate(age_cal_on, birthDate, out years, out months, out days);
            msg = " On " + age_cal_on.ToString("dd/MMM/yyyy") + " is " + years.ToString() + " Years " + months.ToString() + " Months " + days.ToString() + " Days ";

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


            string[] tempdate3 = age_on.Split('/');
            string age_on3 = "";
            if (tempdate.Length == 3)
            {
                string dd3 = tempdate3[0];
                string mm3 = tempdate3[1];
                string yy3 = tempdate3[2];
                yy3 = yy3.Substring(0, 4);
                age_on3 = mm3 + "/" + dd3 + "/" + yy3;
            }


            string msg = "0";
            DateTime birthDate = Convert.ToDateTime(date);
            DateTime age_cal_on = Convert.ToDateTime(age_on3);
            if (birthDate >= DateTime.Today)
            {
                return msg;
            }

            TimeSpanToDate(age_cal_on, birthDate, out years, out months, out days);
            //Changing below if condition in oreder to check max age criteria for updated age relaxation procedure.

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
                string[] tempdate1 = age_on.Split('/');
                if (tempdate1.Length >= 3)
                {
                    mm1 = tempdate1[0];
                    dd1 = tempdate1[1];
                    if (Convert.ToInt32(dd) == Convert.ToInt32(dd1) && Convert.ToInt32(mm) == Convert.ToInt32(mm1))
                    {
                        //Added following code in order to get 'Day' or 'Days' accordingly

                        msg = Convert.ToString((years - max == 0) ? "" : Convert.ToString((years - max == 1) ? "1 Year " : Convert.ToString(years - max) + " Years "));
                        msg = Convert.ToString((months == 0) ? msg : Convert.ToString((months == 1) ? msg + "1 Month " : msg + Convert.ToString(months) + " Months "));
                        msg = Convert.ToString((days == 0) ? msg : Convert.ToString((days == 1) ? msg + "1 Day " : msg + Convert.ToString(days) + " Days "));
                    }
                    else
                    {
                        //Added following code in order to get 'Day' or 'Days' accordingly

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

 // public string GetRelaxOnPage(string args, string age_on, int max, int min)
    // {
        // try
        // {
            // int years = -1, months = -1, days = -1;
            // string dd = "";
            // string mm = "";

            // //string yy = "";
            // //string[] tempdate = args.Split('-');
            // //string date = "";
            // //if (tempdate.Length == 3)
            // //{
            // //    dd = tempdate[0];
            // //    mm = tempdate[1];
            // //    yy = tempdate[2];
            // //    yy = yy.Substring(0, 4);
            // //    date = mm + "/" + dd + "/" + yy;
            // //}

            // string date = Convert.ToDateTime(args).ToString("yyyy/MM/dd");
            // string age_on3 = Convert.ToDateTime(age_on).ToString("yyyy/MM/dd");

            // //string[] tempdate3 = age_on.Split('-');
            // //string age_on3 = "";
            // //if (tempdate.Length == 3)
            // //{
            // //    string dd3 = tempdate3[0];
            // //    string mm3 = tempdate3[1];
            // //    string yy3 = tempdate3[2];
            // //    yy3 = yy3.Substring(0, 4);
            // //    age_on3 = mm3 + "/" + dd3 + "/" + yy3;
            // //}


            // string msg = "0";
            // DateTime birthDate = Convert.ToDateTime(date);
            // DateTime age_cal_on = Convert.ToDateTime(age_on3);
            // if (birthDate >= DateTime.Today)
            // {
                // return msg;
            // }

            // TimeSpanToDate(age_cal_on, birthDate, out years, out months, out days);
            // //Changing below if condition in oreder to check max age criteria for updated age relaxation procedure.

            // //if (years<=max)       
            // if (years < min)
            // {
                // msg = "Minimum age criteria not fulfilled.";
                // return msg;
            // }

            // if (years < max || (years == max && ((months == 0 && days <= 0) && (months <= 0 && days == 0))))
            // {
                // msg = "NO";
            // }
            // else
            // {
                // string dd1 = "";
                // string mm1 = "";
                // string[] tempdate1 = age_on.Split('/');
                // if (tempdate1.Length >= 3)
                // {
                    // mm1 = tempdate1[0];
                    // dd1 = tempdate1[1];
                    // if (Convert.ToInt32(dd) == Convert.ToInt32(dd1) && Convert.ToInt32(mm) == Convert.ToInt32(mm1))
                    // {
                        // //Added following code in order to get 'Day' or 'Days' accordingly

                        // msg = Convert.ToString((years - max == 0) ? "" : Convert.ToString((years - max == 1) ? "1 Year " : Convert.ToString(years - max) + " Years "));
                        // msg = Convert.ToString((months == 0) ? msg : Convert.ToString((months == 1) ? msg + "1 Month " : msg + Convert.ToString(months) + " Months "));
                        // msg = Convert.ToString((days == 0) ? msg : Convert.ToString((days == 1) ? msg + "1 Day " : msg + Convert.ToString(days) + " Days "));
                    // }
                    // else
                    // {
                        // //Added following code in order to get 'Day' or 'Days' accordingly

                        // msg = Convert.ToString((years - max == 0) ? "" : Convert.ToString((years - max == 1) ? "1 Year " : Convert.ToString(years - max) + " Years "));
                        // msg = Convert.ToString((months == 0) ? msg : Convert.ToString((months == 1) ? msg + "1 Month " : msg + Convert.ToString(months) + " Months "));
                        // msg = Convert.ToString((days == 0) ? msg : Convert.ToString((days == 1) ? msg + "1 Day " : msg + Convert.ToString(days) + " Days "));
                    // }
                // }
            // }

            // //return msg;
            // return msg;
        // }
        // catch (Exception ex)
        // {
            // return ex.Message.ToString();
        // }
    // }


    // public string GetRelaxOnPage(string args, string age_on, int max, int min)
    // {
        // try
        // {
            // int years = -1, months = -1, days = -1;
            // string dd = "";
            // string mm = "";

            // //string yy = "";
            // //string[] tempdate = args.Split('-');
            // //string date = "";
            // //if (tempdate.Length == 3)
            // //{
            // //    dd = tempdate[0];
            // //    mm = tempdate[1];
            // //    yy = tempdate[2];
            // //    yy = yy.Substring(0, 4);
            // //    date = mm + "/" + dd + "/" + yy;
            // //}

            // string date = Convert.ToDateTime(args).ToString("yyyy/MM/dd");
            // string age_on3 = Convert.ToDateTime(age_on).ToString("yyyy/MM/dd");

            // //string[] tempdate3 = age_on.Split('-');
            // //string age_on3 = "";
            // //if (tempdate.Length == 3)
            // //{
            // //    string dd3 = tempdate3[0];
            // //    string mm3 = tempdate3[1];
            // //    string yy3 = tempdate3[2];
            // //    yy3 = yy3.Substring(0, 4);
            // //    age_on3 = mm3 + "/" + dd3 + "/" + yy3;
            // //}


            // string msg = "0";
            // DateTime birthDate = Convert.ToDateTime(date);
            // DateTime age_cal_on = Convert.ToDateTime(age_on3);
            // if (birthDate >= DateTime.Today)
            // {
                // return msg;
            // }

            // TimeSpanToDate(age_cal_on, birthDate, out years, out months, out days);
            // //Changing below if condition in oreder to check max age criteria for updated age relaxation procedure.

            // //if (years<=max)       
            // if (years < min)
            // {
                // msg = "Minimum age criteria not fulfilled.";
                // return msg;
            // }

            // if (years < max || (years == max && ((months == 0 && days <= 0) && (months <= 0 && days == 0))))
            // {
                // msg = "NO";
            // }
            // else
            // {
                // string dd1 = "";
                // string mm1 = "";
                // string[] tempdate1 = age_on.Split('/');
                // if (tempdate1.Length >= 3)
                // {
                    // mm1 = tempdate1[0];
                    // dd1 = tempdate1[1];
                    // if (Convert.ToInt32(dd) == Convert.ToInt32(dd1) && Convert.ToInt32(mm) == Convert.ToInt32(mm1))
                    // {
                        // //Added following code in order to get 'Day' or 'Days' accordingly

                        // msg = Convert.ToString((years - max == 0) ? "" : Convert.ToString((years - max == 1) ? "1 Year " : Convert.ToString(years - max) + " Years "));
                        // msg = Convert.ToString((months == 0) ? msg : Convert.ToString((months == 1) ? msg + "1 Month " : msg + Convert.ToString(months) + " Months "));
                        // msg = Convert.ToString((days == 0) ? msg : Convert.ToString((days == 1) ? msg + "1 Day " : msg + Convert.ToString(days) + " Days "));
                    // }
                    // else
                    // {
                        // //Added following code in order to get 'Day' or 'Days' accordingly

                        // msg = Convert.ToString((years - max == 0) ? "" : Convert.ToString((years - max == 1) ? "1 Year " : Convert.ToString(years - max) + " Years "));
                        // msg = Convert.ToString((months == 0) ? msg : Convert.ToString((months == 1) ? msg + "1 Month " : msg + Convert.ToString(months) + " Months "));
                        // msg = Convert.ToString((days == 0) ? msg : Convert.ToString((days == 1) ? msg + "1 Day " : msg + Convert.ToString(days) + " Days "));
                    // }
                // }
            // }

            // //return msg;
            // return msg;
        // }
        // catch (Exception ex)
        // {
            // return ex.Message.ToString();
        // }
    // }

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
                object[] insertdata = new object[2];
                insertdata[0] = objdal.Decode(Request.QueryString["reg_id"].ToString());
                insertdata[1] = objdal.Decode(Request.QueryString["id"]);
                DataSet ds_jobApply = objApp.App_GetUserData_by_Regid_AND_JobId(insertdata);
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

    private void BindTestCentre()
	{
		DataSet ds_Test_Centre = objdal.ExecDataSet(" SELECT Test_centerId, Secondary_Test_centerId, Id ,reg_Id ,Job_reg_No FROM dbo_mdl.tbl_App_Job_Applicants WHERE Id='" + objdal.Decode(Request.QueryString["id"]) + "' and reg_Id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "'");
		if (ds_Test_Centre.Tables[0].Rows.Count > 0)
		{
			ddl_Test_Centre.Items.FindByValue(ds_Test_Centre.Tables[0].Rows[0]["Test_centerId"].ToString()).Selected = true;
			ddl_Test_Centre_SelectedIndexChanged(ds_Test_Centre, EventArgs.Empty);
		}
	}

    #region Common Functions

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

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    #endregion 
    
    protected void rtbnAFC_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void lnkInfo_Click(object sender, EventArgs e)
    {
        string pdfPath = "~/mdlapprentice/writereaddata/student_manual_compressed.pdf";

        // Set the NavigateUrl property of the HyperLink control
        Response.Redirect(pdfPath, true);
    }
	
	// protected void ddl_Test_Centre_SelectedIndexChanged(object sender, EventArgs e)
	// {
		// ddl_Secondary_Test_Centre.Items.Clear();

		// ddl_Secondary_Test_Centre.Items.Add(new ListItem("--Select Secondary Test Centre--", "0"));

		// string selectedValue = ddl_Test_Centre.SelectedValue;
		// DataSet ds = (DataSet)sender;
		// foreach (ListItem item in ddl_Test_Centre.Items)
		// {
			// if (item.Value != selectedValue && item.Value != "0")
			// {
				// ddl_Secondary_Test_Centre.Items.Add(new ListItem(item.Text, item.Value));
			// }
		// }
		// ddl_Secondary_Test_Centre.Items.FindByValue(ds.Tables[0].Rows[0]["Secondary_Test_centerId"].ToString()).Selected = true;
	// }
	
	protected void ddl_Test_Centre_SelectedIndexChanged(object sender, EventArgs e)
	{
		ddl_Secondary_Test_Centre.Items.Clear();
		ddl_Secondary_Test_Centre.Items.Add(new ListItem("--Select Secondary Test Centre--", "0"));

		string selectedValue = string.Empty;
		DataSet ds = null;

		// Case 1: Triggered by DropDownList change event
		if (sender is DropDownList ddl)
		{
			selectedValue = ddl.SelectedValue;

			foreach (ListItem item in ddl.Items)
			{
				if (item.Value != selectedValue && item.Value != "0")
				{
					ddl_Secondary_Test_Centre.Items.Add(new ListItem(item.Text, item.Value));
				}
			}

			// Optional: fetch the dataset here if needed
			// ds = GetSecondaryTestCentreData();
		}
		// Case 2: Triggered by function with DataSet as sender
		else if (sender is DataSet dataset)
		{
			ds = dataset;

			// Optional: you might also need to pass selectedValue another way
			selectedValue = ViewState["SelectedTestCentreValue"]?.ToString() ?? "0";

			// Fill from ViewState or static list, assuming ddl_Test_Centre has already been loaded
			foreach (ListItem item in ddl_Test_Centre.Items)
			{
				if (item.Value != selectedValue && item.Value != "0")
				{
					ddl_Secondary_Test_Centre.Items.Add(new ListItem(item.Text, item.Value));
				}
			}
		}

		// Set the selected item if dataset is available
		if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
		{
			string secondaryId = ds.Tables[0].Rows[0]["Secondary_Test_centerId"].ToString();
			ListItem li = ddl_Secondary_Test_Centre.Items.FindByValue(secondaryId);
			if (li != null)
			{
				li.Selected = true;
			}
		}
	}

}
