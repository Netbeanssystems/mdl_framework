using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Linq;
using System.Web;

public partial class MDLJobPortal2016_control_shortlist_candidates : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();
    string str = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Session["User_id"] == null)
                {
                    Response.Redirect("logout.aspx", false);
                }

                #region check sql injection
                string pageurl = HttpContext.Current.Request.Url.AbsoluteUri;
                bool pageurlsts = SecureQueryString.IsQueryStringSecure(pageurl);
                //if (pageurlsts == false)
                //{
                //    HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                //    return;
                //}
                //if (Request.QueryString != null)
                //{
                //    bool sts = SecureQueryString.IsQueryStringSecure(Request.QueryString.ToString());
                //    if (sts == false)
                //    {
                //        HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                //        return;
                //    }
                //}
                #endregion

                if (Session["IsExecutive"].ToString().Trim() == "ADMINEXE")
                {
                    ddlCategory.Items.Remove(ddlCategory.Items.FindByValue("N"));
                }
                else if (Session["IsExecutive"].ToString().Trim() == "ADMINNE")
                {
                    ddlCategory.Items.Remove(ddlCategory.Items.FindByValue("Y"));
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
            object[] insertdata = new object[10];


            if (ddlCategory.SelectedValue.ToString() != "0")
            {
                insertdata[0] = ddlCategory.SelectedValue.ToString();
            }
            else
            {
                insertdata[0] = DBNull.Value;
            }


            if (ddlTestType.SelectedValue.ToString() != "0")
            {
                insertdata[1] = ddlTestType.SelectedValue.ToString();
            }
            else
            {
                insertdata[1] = DBNull.Value;
            }
            if (ddlJobList.SelectedValue.ToString() != "0")
            {
                insertdata[2] = ddlJobList.SelectedValue.ToString();
            }
            else
            {
                insertdata[2] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txtJobRegistrationNo.Text.ToString()))
            {
                //str = this.txtJobRegistrationNo.Text.Replace("\r\n", "").ToString();
                //str = str.TrimEnd(',');
                //insertdata[3] = str;

                str = this.txtJobRegistrationNo.Text.Replace("\r\n", "").ToString();
                str = str.TrimEnd(',');
                string[] MinPer = str.Split(',');
                string jobRegiNumber = "";

                for (int i = 0; i < MinPer.Length; i++)
                {
                    jobRegiNumber += "'" + MinPer[i] + "',";
                }

                jobRegiNumber = jobRegiNumber.TrimEnd(',');
                insertdata[3] = jobRegiNumber;

            }
            else
            {
                insertdata[3] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txttest_date.Text.ToString()))
            {
                insertdata[4] = objdal.DateConvert(txttest_date.Text.ToString());
            }
            else
            {
                insertdata[4] = DBNull.Value;
            }
            //if (ddltest_venue.SelectedValue.ToString() != "0")
            //{
            //    insertdata[5] = ddltest_venue.SelectedValue.ToString();
            //}
            //else
            //{
            //    insertdata[5] = DBNull.Value;
            //}
            if (!string.IsNullOrEmpty(txtTesttime.Text.ToString()))
            {
                insertdata[5] = txtTesttime.Text.ToString();
            }
            else
            {
                insertdata[5] = DBNull.Value;
            }

            //
            DataSet DsGetValidRecord = objAdmin.GetValidRecords(insertdata);
            if (DsGetValidRecord.Tables[0].Rows.Count > 0)
            {
                string validUnique_reg_Id = "";
                string InvalidUnique_reg_Id = "";

                int index1 = Convert.ToInt32(DsGetValidRecord.Tables[0].Rows.Count.ToString());
                for (int i = 0; i < index1; i++)
                {
                    validUnique_reg_Id += DsGetValidRecord.Tables[0].Rows[i]["Job_reg_No"].ToString() + ",";
                }
                validUnique_reg_Id = validUnique_reg_Id.TrimEnd(',');
                //addded
                var list1 = str.ToString().Split(',');
                var list2 = validUnique_reg_Id.ToString().Split(',');
                var listDiff = list1.Except(list2);
                foreach (string s in listDiff)
                {
                    InvalidUnique_reg_Id += s + ",";
                }
                InvalidUnique_reg_Id = InvalidUnique_reg_Id.TrimEnd(',');
                if (InvalidUnique_reg_Id == "")
                {
                    #region shortlist candidate
                    string succcess = objAdmin.ShortlistCandidate(insertdata);
                    if (succcess == "1")
                    {
                        clear();
                        lblMessage.Visible = true;
                        lblMessage.Text = "Shortlisted Successfully";
                    }
                    #endregion
                }
                else
                {
                    string succcess = objAdmin.ShortlistCandidate(insertdata);
                    if (succcess == "1")
                    {
                        clear();
                        if (InvalidUnique_reg_Id != "")
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('The Candidate registration Number " + InvalidUnique_reg_Id + " are Invalid applicants');", true);
                        }
                        else
                        {
                            lblMessage.Visible = true;
                            lblMessage.ForeColor = Color.Green;
                            lblMessage.Text = "Shortlisted Successfully";
                        }
                    }
                }
            }
            else
            {
                lblMessage.Text = "Please Enter valid Records";
                lblMessage.ForeColor = Color.Green;
                lblMessage.Visible = true;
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
            lblMessage.Text = "";
            lblMessage.Visible = false;
            ddlJobList.Items.Clear();
            string IsExecutive = ddlCategory.SelectedValue.ToString();
            DataSet dsGetJobList = objAdmin.GetJobListByIsExecutive(IsExecutive);
            if (dsGetJobList.Tables[0].Rows.Count > 0)
            {
                ddlJobList.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dsGetJobList.Tables[0].Rows)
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

    private void clear()
    {
        ddlCategory.SelectedValue = "0";
        //BindTestVenue();
        //ddltest_venue.SelectedValue = "0";
        ddlTestType.SelectedValue = "0";
        ddlJobList.Items.Clear();
        txtJobRegistrationNo.Text = "";
        txttest_date.Text = "";
        txtTesttime.Text = "";

    }


    protected void ddlJobList_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            GetShortlistCandidate();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void GetShortlistCandidate()
    {
        try
        {
            if (ddlCategory.SelectedValue.ToString() != "0" && ddlTestType.SelectedValue.ToString() != "0" && ddlJobList.SelectedValue.ToString() != "0")
            {
                string Job_reg_No = "";
                string TestType = ddlTestType.SelectedValue.ToString();
                string JobId = ddlJobList.SelectedValue.ToString();
                DataSet ds = objAdmin.GetShortlistedCandidate(TestType, JobId);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        Job_reg_No += ds.Tables[0].Rows[i]["Job_reg_No"].ToString() + ",";
                        //Job_reg_No += ds.Tables[0].Rows[i]["Unique_reg_Id"].ToString()+",";

                    }

                    Job_reg_No = Job_reg_No.TrimEnd(',');
                }
                txtJobRegistrationNo.Text = Job_reg_No;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddlTestType_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            GetShortlistCandidate();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

}