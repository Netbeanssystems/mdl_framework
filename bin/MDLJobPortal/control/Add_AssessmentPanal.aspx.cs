using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using System.IO;
using ServiceProvider;
using System.Web;
using System.Globalization;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;

public partial class MDLJobPortal_control_Add_AssessmentPanal : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
               
                if (Request.QueryString["id"] != null)
                {
                    BindData();
                    rbtnCatgory.Enabled = false;
                    btn_submit.Text = "Update";
                }
                else
                {
                    BindDropdown();
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    private void BindDropdown()
    {
        try
        {
            DataSet ds = objAdmin.GetDataJobList_TechnicalPanal(rbtnCatgory.SelectedValue.ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {

                ddlJobList.Items.Clear();
                ddlJobList.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    ddlJobList.Items.Add(new ListItem(dr["Job_title"].ToString(), dr["Id"].ToString()));
                }
            }
            else
            {
                ddlJobList.Items.Clear();
                ddlJobList.Items.Add(new ListItem("Select", "0"));
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                lst_Technical_Panal.DataSource = ds.Tables[1];
                lst_Technical_Panal.DataTextField = "Employee_name";
                lst_Technical_Panal.DataValueField = "Id";
                lst_Technical_Panal.DataBind();
            }
            else
            {
                lst_Technical_Panal.ClearSelection();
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
            string message = "";
            foreach (ListItem item in lst_Technical_Panal.Items)
            {
                if (item.Selected)
                {
                    message += item.Value + ",";
                }
            }
            message = message.TrimEnd(',');

            object[] insertdata = new object[10];

            if (message != "")
            {
                insertdata[0] = message;
            }
            else
            {
                return;
            }
            if (Request.QueryString["id"] != null)
            {
                insertdata[1] = objdal.Decode(Request.QueryString["id"].ToString());
            }
            else
            {
                insertdata[1] = ddlJobList.SelectedValue.ToString();
            }
            insertdata[2] = IpAddress();
            string succcess = objAdmin.Add_Assessment_Panal(insertdata);
            if (succcess == "1")
            {
                clear();
                lblMessage.Visible = true;
                if (Request.QueryString["id"] != null)
                {
                    Response.Redirect("AssessmentPanal_List.aspx");
                }
                else
                {
                    lblMessage.Text = "Assessment Panal Added Successfully";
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
        try
        {
            ddlJobList.ClearSelection();
            lst_Technical_Panal.ClearSelection();
            rbtnCatgory.ClearSelection();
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
            BindDropdown();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void generate_mail(string id)
    {
        try
        {
            string strbody = "";
            string where = " where  dbo_mdl.tbl_mst_login.Id='" + id + "' and  dbo_mdl.tbl_mst_login.Login_del_sts='N'  and dbo_mdl.tbl_mst_login.Login_sts='APP'";
            DataSet ds = objAdmin.GetTechnical_panalDetails(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                string To = ds.Tables[0].Rows[0]["Email_Id"].ToString();
                string cc = ConfigurationManager.AppSettings["CC"].ToString();
                string from = ConfigurationManager.AppSettings["from"].ToString();
                string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED - Assign Job Details";
                string JobList = "";
                foreach (ListItem item in lst_Technical_Panal.Items)
                {
                    if (item.Selected)
                    {
                        JobList += item.Text.ToString() + ",";
                    }
                }
                JobList = JobList.TrimEnd(',');
                string validation = ConfigurationManager.AppSettings["MDLJOBURL"].ToString() + "control/login.aspx";
                strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
                strbody += "<b>Dear " + ds.Tables[0].Rows[0]["Employee_name"].ToString() + "</b></font> <br /><br />";
                strbody += "You have assigned jobs as follows : <br>";
                strbody += " Job : " + JobList;
                strbody += "<br>You can view above job by login.<br/> Please <a href='" + validation + "' target='_blank'>Click here</a> to login.Your credential is as follows <br><b> User Name : </b>" + ds.Tables[0].Rows[0]["Username"].ToString() + " <br /><b> Password : </b>" + ds.Tables[0].Rows[0]["Password_login"].ToString() + "<br /></td></tr><tr><td><br><font color='#00008A' size='2' face='Verdana'>";
                strbody += "<br>Warm regards,<br><b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br /><br />";
                strbody += "<br /><div><strong><em>* This is system generated mail please do not reply back.</em></strong> </div></p><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'><hr>";
                strbody += "<br>Site Crafted & Cared by <a href='http://ikf.co.in' target='_blank'><font color='#990000'>ikf.co.in</a>";
                strbody += "</font>. For any technical problems please contact <a href='mailto:project@ikf.co.in'><font color='#990000'>IKF Web Master</font></font></a></td></tr></table>";
                objdal.sendMail(To, from, strbody, subject, cc);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void BindData()
    {
        try
        {
            string Where = " where dbo_mdl.tbl_post_job.Id='" + objdal.Decode(Request.QueryString["Id"].ToString()) + "' ";
            DataSet ds = objAdmin.Get_Job_Detail_Where_Clause(Where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["IsExecutive"].ToString()))
                {
                    rbtnCatgory.Items.FindByValue(ds.Tables[0].Rows[0]["IsExecutive"].ToString()).Selected = true;
                    BindDropdown();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Id"].ToString()))
                {
                    ddlJobList.Items.FindByValue(ds.Tables[0].Rows[0]["Id"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["AssessmentPanal_Id"].ToString()))
                {
                    string[] AssessmentPanal = ds.Tables[0].Rows[0]["AssessmentPanal_Id"].ToString().Split(',');
                    for (int i = 0; i < AssessmentPanal.Length; i++)
                    {
                        lst_Technical_Panal.Items.FindByValue(AssessmentPanal[i]).Selected = true;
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
