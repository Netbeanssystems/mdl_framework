using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ServiceProvider;
using System.Data;
using System.Configuration;
using System.Web.UI.HtmlControls;
using DataProvider;
using System.Text;


public partial class control_GuestBookDetail : Session
{

    IGuestBook objGuestBook = new GuestBook();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["pkid"] != null)
            {
                BindData();
            }
        }
    }
    private void BindData()
    {
        try
        {
            string Guest_ID = SecureQueryString.PrimaryId.ToString();
            string Where = " Where ";
            Where += " tbl_GuestBook.Guest_ID='" + Guest_ID + "' And ";
            Where += " tbl_GuestBook.Del_Sts='N'";
            DataSet ds = objGuestBook.GetGuestBook(Where);

            if (ds.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Guest_Name"].ToString()))
                {
                    lblName.Text = ds.Tables[0].Rows[0]["Guest_Name"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Guest_Designation"].ToString()))
                {
                    lblDesignation.Text = ds.Tables[0].Rows[0]["Guest_Designation"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Guest_Organization"].ToString()))
                {
                    lblOrganization.Text = ds.Tables[0].Rows[0]["Guest_Organization"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Guest_Address"].ToString()))
                {
                    lblAddress.Text = ds.Tables[0].Rows[0]["Guest_Address"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Guest_City"].ToString()))
                {
                    lblCity.Text = ds.Tables[0].Rows[0]["Guest_City"].ToString();
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Guest_EmailID"].ToString()))
                {
                    lblEmailID.Text = ds.Tables[0].Rows[0]["Guest_EmailID"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Guest_Comments"].ToString()))
                {
                    lblComments.Text = ds.Tables[0].Rows[0]["Guest_Comments"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Website"].ToString()))
                {
                    rbtnWebsite.Items.FindByValue(ds.Tables[0].Rows[0]["Website"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["OnlineRecruit"].ToString()))
                {
                    rbtnOnlineRecruit.Items.FindByValue(ds.Tables[0].Rows[0]["OnlineRecruit"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["VenderRegistration"].ToString()))
                {
                    rbtnVenderReg.Items.FindByValue(ds.Tables[0].Rows[0]["VenderRegistration"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["EProcurement"].ToString()))
                {
                    rbtnEProcurement.Items.FindByValue(ds.Tables[0].Rows[0]["EProcurement"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["OnlineBillStatus"].ToString()))
                {
                    rbtnOnlineBillStatus.Items.FindByValue(ds.Tables[0].Rows[0]["OnlineBillStatus"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["BalanceConfirmation"].ToString()))
                {
                    rbtnVenderBalanceConfirmation.Items.FindByValue(ds.Tables[0].Rows[0]["BalanceConfirmation"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["HighlySatisfied"].ToString()))
                {
                    lblHighlySatisfied.Text = ds.Tables[0].Rows[0]["HighlySatisfied"].ToString();
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Dissatisfied"].ToString()))
                {
                    lblDissatisfied.Text = ds.Tables[0].Rows[0]["Dissatisfied"].ToString();
                }

                //    Website, OnlineRecruit, VenderRegistration, EProcurement, OnlineBillStatus, BalanceConfirmation, SuggestionsForImprovement, 
                //HighlySatisfied, Dissatisfied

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
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

}