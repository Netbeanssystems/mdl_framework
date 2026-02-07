using Com.MDL.Services;
using Microsoft.Security.Application;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class OnlinePortal_Dashboard : OnlinePortalUserSession
{
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

            if (Session["reg_id"] == null && Session["Employee_Id"] == null)
            {
                Response.Redirect("Logout.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            calculate_average();

            if (!IsPostBack)
            {
                if (Session["reg_id"] != null && Session["Employee_Id"] != null)
                {
                    BindData();
                    BindNotice();

                    Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
                    string strScript = "";
                    strScript += "<script type='text/javascript'>";
                    strScript += "{";
                    strScript += "	var frm = document.aspnetForm;";
                    strScript += "	var chkSts = checkAllBox.checked;";
                    strScript += "	for(i=0;i<frm.length;i++)";
                    strScript += "	{  ";
                    strScript += "		e=frm.elements[i];";
                    strScript += "		if(e.type=='checkbox' && e.name.indexOf('Id') != -1)";
                    strScript += "		alert(e.type);";
                    strScript += "			e.checked =  chkSts;";
                    strScript += "	}";
                    strScript += "}";
                    strScript += "</script>";
                    if (!this.IsClientScriptBlockRegistered("clientScriptCheckAll"))
                    {
                        this.RegisterClientScriptBlock("clientScrieptCheckAll", strScript);
                    }
                }
                else
                {

                    Response.Redirect("Logout.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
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
            DataSet dsUserDetails = objJob.Online_GetEmployeeDetailsByWhereClause(Search());
            if (dsUserDetails.Tables[0].Rows.Count > 0)
            {
                lbl_name.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Full_Name"].ToString());
                lbl_Employee_Id.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Id"].ToString());
                lbl_DateOfRetirement.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["DateOfRetirement"].ToString());
                lbl_primary_email.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["primary_email"].ToString());
                lbl_mobile_no.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["mobile_no"].ToString());
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void calculate_average()
    {
        DataSet ds = new DataSet();
        ds = objdal.ExecDataSet("select Feedback_rating from [dbo_mdl].tbl_Online_feedback");
        if (ds.Tables[0].Rows.Count > 0)
        {
            float total = ds.Tables[0].Rows.Count;
            int rating = 0;
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                rating = rating + Convert.ToInt32(dr[0]);
            }
            float average = (float)Math.Round(rating / total);
            lblaverage.Text = average.ToString();
            lblTotal.Text = total.ToString();
        }
    }
    private string Search()
    {
        string where = "";
        try
        {
            if (Session["reg_id"] != null)
            {
                where += "  dbo_mdl.tbl_Online_user_registration.reg_Id like " + Session["reg_id"].ToString() + " AND ";
            }
            else
            {
                Response.Redirect("login.aspx", false);
            }

            where += " dbo_mdl.tbl_Online_user_registration.Del_Sts='N' ";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    public string CheckTStringIsNullOrEmptyFunction(string value)
    {
        if (!string.IsNullOrEmpty(value.ToString()))
        {
            return CommonModel.Strings.HtmlDecode(value.ToString());
        }
        else
        {
            return "NA";
        }
    }
    protected void dlNewsAdmin_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        try
        {
            Label lbl_Notice_Id = (Label)e.Item.FindControl("lbl_Notice_Id");
            Label lbl_NoticeFileName = (Label)e.Item.FindControl("lbl_NoticeFileName");
            HiddenField hfNewimg = (HiddenField)e.Item.FindControl("hfNewimg");
            Image imgbtnNew = (Image)e.Item.FindControl("imgbtnNew");
            Label lbl_Title = (Label)e.Item.FindControl("lbl_Title");
            if (hfNewimg.Value.Trim() == "1")
            {
                imgbtnNew.Visible = true;
                lbl_Title.Text = "<br/>" + lbl_Title.Text + "<br/>";
            }
            else
            {
                lbl_Title.Text = lbl_Title.Text + "<br/>";
                imgbtnNew.Visible = false;
            }
            if (!string.IsNullOrEmpty(lbl_NoticeFileName.Text.ToString()))
            {
                HtmlAnchor hrefNoticeFile = (HtmlAnchor)e.Item.FindControl("hrefNoticeFile");
                hrefNoticeFile.HRef = ConfigurationManager.AppSettings["RetiredExecutiveUploadNotice"] + lbl_NoticeFileName.Text.ToString();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void BindNotice()
    {
        string Where = " where Status='APP' AND Del_sts='N' and NoticeFor='2' and  ToDate >=GETDATE() ";
        DataSet ds = objJob.GetUploadNoticeDetails(Where);
        if (ds.Tables[0].Rows.Count > 0)
        {
            dlNewsAdmin.DataSource = ds;
            dlNewsAdmin.DataBind();
        }
        else
        {
            div_nonews.Visible = true;
            hrefViewAllNews.Visible = false;
        }
    }

    public string xssFilter(string str)
    {
        return Encoder.HtmlEncode(str);
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }

    [WebMethod]
    public static List<ChartDetails> GetChartData()
    {   
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["mdlcconnect"].ToString()))
        {
            SqlCommand cmd = new SqlCommand("usp_online_feedback_chartdata", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            DataSet ds = new DataSet();
            da.Fill(ds);            

            float total = Convert.ToSingle(ds.Tables[0].Rows[0]["Total"].ToString());
            int[] rating = new int[5];

            rating[0] = Convert.ToInt32(ds.Tables[0].Rows[0]["feedback_rating_1"].ToString());
            rating[1] = Convert.ToInt32(ds.Tables[0].Rows[0]["feedback_rating_2"].ToString());
            rating[2] = Convert.ToInt32(ds.Tables[0].Rows[0]["feedback_rating_3"].ToString());
            rating[3] = Convert.ToInt32(ds.Tables[0].Rows[0]["feedback_rating_4"].ToString());
            rating[4] = Convert.ToInt32(ds.Tables[0].Rows[0]["feedback_rating_5"].ToString());

            float[] percentage_rating = new float[5];

            for (int i = 0; i < 5; i++)
            {
                float value = Convert.ToSingle(rating[i]);
                percentage_rating[i] = (float)Math.Round((value * 100) / total, 2);
            }

            List<ChartDetails> dataList = new List<ChartDetails>();

            for (int i = 0; i < 5; i++)
            {
                ChartDetails details = new ChartDetails();
                details.rating = i + 1;
                details.number_of_feedbacks = Convert.ToSingle(percentage_rating[i]);
                details.feedback_value = percentage_rating[i] + "% (" + rating[i].ToString() + " Responses)";
                dataList.Add(details);
            }
            return dataList;

        }
    }
}
