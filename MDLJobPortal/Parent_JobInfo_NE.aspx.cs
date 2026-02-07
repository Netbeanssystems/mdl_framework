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

public partial class MDLJobPortal2016_Parent_JobInfo_NE : JobPortalUserSession
{
    jobportal objdal = new jobportal();
    IJob_User obj_JobUser = new Job_User();
    IValidate val = new Validate();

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
                if (Request.QueryString["id"] != null)
                {
                    string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
                    string Job_id = objdal.Decode(Request.QueryString["id"]);
                    bindTabs();
                    bindJobTitle();
                    BindData(reg_id);
                }
                else
                {
                    Response.Redirect("Login.aspx", false);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void bindTabs()
    {
        try
        { 
            ancPI.HRef = "job_application_NE.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
            ancEQ.HRef = "Educational_details_NE.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
            ancWE.HRef = "Educational_details_NE.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "&sts=W";
            ancDUP.HRef = "Photograph_SignatureNE.aspx?reg_id=" + Request.QueryString["reg_id"] + "&id=" + Request.QueryString["id"] + "";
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

    private void BindData(string reg_id)
    {
        DataSet ds = obj_JobUser.Get_ParentJobInfo_Non_Executive(reg_id.ToString());
        if (ds.Tables[0].Rows.Count > 0)
        {
            rbtnIsEmployee.Items.FindByValue(ds.Tables[0].Rows[0]["IsEmployee"].ToString()).Selected = true;
            if (rbtnIsEmployee.SelectedValue.ToString() == "Y")
            {
                chkFather_Mother.Visible = true;
            }
            else
            {
                chkFather_Mother.Visible = false;
            }

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["FatherSalutation"].ToString()))
            {
                ddlFatherSalutation.Items.FindByValue(ds.Tables[0].Rows[0]["FatherSalutation"].ToString()).Selected = true;
                chkFather_Mother.Items[0].Selected = true;
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Father_FirstName"].ToString()))
            {
                txtFFirstName.Text = ds.Tables[0].Rows[0]["Father_FirstName"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Father_MiddleName"].ToString()))
            {
                txtFMiddleName.Text = ds.Tables[0].Rows[0]["Father_MiddleName"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Father_LastName"].ToString()))
            {
                txtFLastName.Text = ds.Tables[0].Rows[0]["Father_LastName"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Father_DepartmentName"].ToString()))
            {
                txtFDepartment.Text = ds.Tables[0].Rows[0]["Father_DepartmentName"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Father_EmployeeNo"].ToString()))
            {
                txtFEmployeeNo.Text = ds.Tables[0].Rows[0]["Father_EmployeeNo"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Father_Designation"].ToString()))
            {
                txtFDesignation.Text = ds.Tables[0].Rows[0]["Father_Designation"].ToString();
            }


            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["MotherSalutation"].ToString()))
            {
                ddlMotherSalutation.Items.FindByValue(ds.Tables[0].Rows[0]["MotherSalutation"].ToString()).Selected = true;
                chkFather_Mother.Items[1].Selected = true;
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Mother_FirstName"].ToString()))
            {
                txtMFirstName.Text = ds.Tables[0].Rows[0]["Mother_FirstName"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Mother_MiddleName"].ToString()))
            {
                txtMMiddleName.Text = ds.Tables[0].Rows[0]["Mother_MiddleName"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Mother_LastName"].ToString()))
            {
                txtMLastName.Text = ds.Tables[0].Rows[0]["Mother_LastName"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Mother_DepartmentName"].ToString()))
            {
                txtMDepartment.Text = ds.Tables[0].Rows[0]["Mother_DepartmentName"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Mother_EmployeeNo"].ToString()))
            {
                txtMEmployeeNo.Text = ds.Tables[0].Rows[0]["Mother_EmployeeNo"].ToString();
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Mother_Designation"].ToString()))
            {
                txtMDesignation.Text = ds.Tables[0].Rows[0]["Mother_Designation"].ToString();
            }


            if (chkFather_Mother.Items[0].Selected == true)
            {
                divFatherInfo.Visible = true;
            }
            else
            {
                divFatherInfo.Visible = false;
            }
            if (chkFather_Mother.Items[1].Selected == true)
            {
                divMotherInfo.Visible = true;
            }
            else
            {
                divMotherInfo.Visible = false;
            }
            btn_next.Visible = true;
            btn_Previous.Visible = true;
        }
    }

    protected void rbtnIsEmployee_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (rbtnIsEmployee.SelectedValue.ToString() == "Y")
            {
                chkFather_Mother.Visible = true;
            }
            else
            {
                chkFather_Mother.Visible = false;
                chkFather_Mother.ClearSelection();
                ClearFatherInfo();
                ClearMotherInfo();
                divFatherInfo.Visible = false;
                divMotherInfo.Visible = false;
            }
            btn_next.Visible = true;
            btn_Previous.Visible = true;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void chkFather_Mother_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (chkFather_Mother.Items[0].Selected == true)
            {
                divFatherInfo.Visible = true;
            }
            else
            {
                divFatherInfo.Visible = false;
                ClearFatherInfo();
            }
            if (chkFather_Mother.Items[1].Selected == true)
            {
                divMotherInfo.Visible = true;
            }
            else
            {
                divMotherInfo.Visible = false;
                ClearMotherInfo();
            }

            if (chkFather_Mother.Items[0].Selected == true && chkFather_Mother.Items[1].Selected == true)
            {
                tr_MotherInfo.Visible = false;
            }
            else
            {
                tr_MotherInfo.Visible = true;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_next_Click(object sender, EventArgs e)
    {
        try
        {
            object[] insertdata = new object[18];

            if (rbtnIsEmployee.SelectedValue.ToString() == "Y")
            {
                if (chkFather_Mother.Items[0].Selected == true || chkFather_Mother.Items[1].Selected == true)
                {
                    insertdata[0] = "Y";
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Please Select at least one checkbox');", true);
                    return;
                }
            }
            else
            {
                insertdata[0] = "N";
            }

            if (ddlFatherSalutation.SelectedIndex > 0)
            {
                insertdata[1] = ddlFatherSalutation.SelectedValue.ToString();
            }
            else
            {
                insertdata[1] = DBNull.Value;
            }
            insertdata[2] = val.OnlyValid(txtFFirstName.Text.ToString().Trim());
            insertdata[3] = val.OnlyValid(txtFMiddleName.Text.ToString().Trim());
            insertdata[4] = val.OnlyValid(txtFLastName.Text.ToString().Trim());
            insertdata[5] = val.OnlyValid(txtFDepartment.Text.ToString().Trim());
            insertdata[6] = val.OnlyValid(txtFEmployeeNo.Text.ToString().Trim());
            insertdata[7] = val.OnlyValid(txtFDesignation.Text.ToString().Trim());
            if (ddlMotherSalutation.SelectedIndex > 0)
            {
                insertdata[8] = ddlMotherSalutation.SelectedValue.ToString();
            }
            else
            {
                insertdata[8] = DBNull.Value;
            }
            insertdata[9] = val.OnlyValid(txtMFirstName.Text.ToString().Trim());
            insertdata[10] = val.OnlyValid(txtMMiddleName.Text.ToString().Trim());
            insertdata[11] = val.OnlyValid(txtMLastName.Text.ToString().Trim());
            insertdata[12] = val.OnlyValid(txtMDepartment.Text.ToString().Trim());
            insertdata[13] = val.OnlyValid(txtMEmployeeNo.Text.ToString().Trim());
            insertdata[14] = val.OnlyValid(txtMDesignation.Text.ToString().Trim());
            insertdata[15] = val.OnlyValid(IpAddress());
            insertdata[16] = val.OnlyValid(objdal.Decode(Request.QueryString["reg_id"].ToString()));
            insertdata[17] = val.OnlyValid(objdal.Decode(Request.QueryString["id"]));

            string succcess = obj_JobUser.Insert_Update_ParentJobInfo_Non_Executive(insertdata);
            if (succcess != "0")
            {
                Response.Redirect("PreviewNE.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);                
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_Previous_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("Photograph_SignatureNE.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"] + "&sts=W", false);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void ClearFatherInfo()
    {
        ddlFatherSalutation.ClearSelection();
        txtFFirstName.Text = "";
        txtFMiddleName.Text = "";
        txtFLastName.Text = "";
        txtFDepartment.Text = "";
        txtFEmployeeNo.Text = "";
        txtFDesignation.Text = "";
    }

    private void ClearMotherInfo()
    {
        ddlMotherSalutation.ClearSelection();
        txtMFirstName.Text = "";
        txtMMiddleName.Text = "";
        txtMLastName.Text = "";
        txtMDepartment.Text = "";
        txtMEmployeeNo.Text = "";
        txtMDesignation.Text = "";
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

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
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

}