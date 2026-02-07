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
public partial class MDLJobPortal2016_control_Assign_Job : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();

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
                //
                if (Request.QueryString["id"] != null)
                {
                    string de_id = objdal.Decode(Request.QueryString["id"]);

                    DataSet Ds_TechnicalPanalInfo = objAdmin.GetTechnical_Panal_Info_By_Id(objdal.Decode(Request.QueryString["id"].ToString()));
                    if (!string.IsNullOrEmpty(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["IsExecutive"].ToString()))
                    {
                        rbtnCatgory.Items.FindByValue(Ds_TechnicalPanalInfo.Tables[0].Rows[0]["IsExecutive"].ToString()).Selected = true;
                    }

                    BindData();
                    Bind_Assign_Job_By_Id();
                    rbtnCatgory.Enabled = false;
                }
                else
                {
                    BindDropdownList();
                }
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
            DataSet ds = objAdmin.GetDataJobList_TechnicalPanal(rbtnCatgory.SelectedValue.ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                lst_Job_list.DataSource = ds.Tables[0];
                lst_Job_list.DataTextField = "Job_title";
                lst_Job_list.DataValueField = "Id";
                lst_Job_list.DataBind();
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                ddl_technicalPanal.Items.Clear();
                ddl_technicalPanal.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in ds.Tables[1].Rows)
                {
                    ddl_technicalPanal.Items.Add(new ListItem(dr["Employee_name"].ToString(), dr["Id"].ToString()));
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
            string message = "";
            foreach (ListItem item in lst_Job_list.Items)
            {
                if (item.Selected)
                {
                    message += item.Value + ",";
                }
            }
            message = message.TrimEnd(',');
            //


            object[] insertdata = new object[10];

            if (message != "")
            {

                insertdata[0] = message;
            }
            else
            {
                insertdata[0] = DBNull.Value;
            }
            //

            if (ddl_technicalPanal.SelectedValue.ToString() != "0")
            {
                insertdata[1] = ddl_technicalPanal.SelectedValue.ToString();
            }
            else
            {
                insertdata[1] = DBNull.Value;
            }

            insertdata[2] = IpAddress();

            if (Request.QueryString["id"] != null)
            {
                insertdata[3] = objdal.Decode(Request.QueryString["id"].ToString());
            }
            else
            {
                insertdata[3] = DBNull.Value;
            }

            string succcess = objAdmin.InsertAssigned_Jobs(insertdata);

            if (succcess != "0")
            {
                if (Request.QueryString["id"] != null)
                {
                    generate_mail(ddl_technicalPanal.SelectedValue.ToString());
                    lblMessage.Visible = true;
                    lblMessage.Text = "Job Assign Updated";
                }
                else
                {
                    generate_mail(ddl_technicalPanal.SelectedValue.ToString());
                    clear();
                    lblMessage.Visible = true;
                    lblMessage.Text = "Job Assign Successfully";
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
            ddl_technicalPanal.ClearSelection();
            lst_Job_list.ClearSelection();
            rbtnCatgory.ClearSelection();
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

    private void BindDropdownList()
    {
        try
        {
            DataSet ds = objAdmin.GetDataJobList_TechnicalPanal(rbtnCatgory.SelectedValue.ToString());
            lst_Job_list.Items.Clear();
            ddl_technicalPanal.Items.Clear();

            if (ds.Tables[0].Rows.Count > 0)
            {

                lst_Job_list.DataSource = ds.Tables[0];
                lst_Job_list.DataTextField = "Job_title";
                lst_Job_list.DataValueField = "Id";
                lst_Job_list.DataBind();

            }
            if (ds.Tables[1].Rows.Count > 0)
            {

                ddl_technicalPanal.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in ds.Tables[1].Rows)
                {
                    ddl_technicalPanal.Items.Add(new ListItem(dr["Employee_name"].ToString(), dr["Id"].ToString()));
                }
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void Bind_Assign_Job_By_Id()
    {
        try
        {
            string id = objdal.Decode(Request.QueryString["id"].ToString());
            DataSet ds_AssignJob = objAdmin.GetAssign_Job_By_Id(objdal.Decode(Request.QueryString["id"].ToString()));
            //
            if (ds_AssignJob.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds_AssignJob.Tables[0].Rows[0]["Job_list"].ToString()))
                {
                    string[] Job_list = ds_AssignJob.Tables[0].Rows[0]["Job_list"].ToString().Split(',');
                    for (int i = 0; i < Job_list.Length; i++)
                    {
                        lst_Job_list.Items.FindByValue(Job_list[i]).Selected = true;
                    }
                }
                if (!string.IsNullOrEmpty(ds_AssignJob.Tables[0].Rows[0]["tech_panal_Id"].ToString()))
                {
                    ddl_technicalPanal.Items.FindByValue(ds_AssignJob.Tables[0].Rows[0]["tech_panal_Id"].ToString()).Selected = true;
                }
            }
            //
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


    protected void ddl_technicalPanal_OnSelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string TechID = ddl_technicalPanal.SelectedValue.ToString();
            DataSet ds = objAdmin.GetAssignJobByTechId(TechID);
            if (Request.QueryString["id"] == null)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddl_technicalPanal.ClearSelection();
                    lblMessage.Visible = true;
                    lblMessage.Text = "You have already assigned this job to this technical panel.";
                }
                else
                {
                    lblMessage.Visible = false;
                }
            }
            else
            {
                string id = objdal.Decode(Request.QueryString["id"].ToString());
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (id != ds.Tables[0].Rows[0]["Id"].ToString())
                    {
                        ddl_technicalPanal.ClearSelection();
                        lblMessage.Visible = true;
                        lblMessage.Text = "You have already assigned this job to this technical panel.";
                    }
                    else
                    {
                        lblMessage.Visible = false;
                    }
                }
                else
                {
                    lblMessage.Visible = false;
                }
            }



        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void rbtnCatgory_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            BindDropdownList();
            Bind_Assign_Job_By_Id();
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
            string where = " where  dbo_mdl.tbl_mst_login.Id='"+id+ "' and  dbo_mdl.tbl_mst_login.Login_del_sts='N'  and dbo_mdl.tbl_mst_login.Login_sts='APP'";
            DataSet ds = objAdmin.GetTechnical_panalDetails(where);
            if (ds.Tables[0].Rows.Count>0)
            {
                string To = ds.Tables[0].Rows[0]["Email_Id"].ToString();
                string cc = ConfigurationManager.AppSettings["CC"].ToString();
                string from = ConfigurationManager.AppSettings["from"].ToString();
                string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED - Assign Job Details";
                string JobList = "";
                foreach (ListItem item in lst_Job_list.Items)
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
                strbody += " Job : "+ JobList;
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
}