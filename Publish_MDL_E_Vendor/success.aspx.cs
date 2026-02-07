using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Web.Configuration;
using System.Configuration;

public partial class Publish_MDL_E_Vendor_success : VendorPortalUserSession
{
    IUserModel objuser = new UserModel();
   
    protected void Page_Load(object sender, EventArgs e)
    {
        checkSession();
        error.Visible = false;
        success.Visible = true;
        lbl_success.Text = MessageModel.save_message;
        showdata();
    }

    private void showdata()
    {
        try
        {
            if (Session["login_vendor_id"] != null)
            {
                int id = Convert.ToInt32(Session["login_vendor_id"].ToString());
                DataSet ds = objuser.Get_userdetails_after_login(id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_exp_date"].ToString()))
                    {
                        DateTime vendor_exp_date = DateTime.ParseExact(ds.Tables[0].Rows[0]["vendor_exp_date1"].ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        if (vendor_exp_date <= DateTime.Today)
                        {
                            Renew_menu.Visible = true;
                            menu.Visible = false;
                        }
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Discrepancy_Status"].ToString()) && !string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Discrepancy_PhaseID"].ToString()))
                    {
                        if (ds.Tables[0].Rows[0]["Discrepancy_Status"].ToString()=="Y" )
                        {
                            string Discrepancy_PhaseID = ds.Tables[0].Rows[0]["Discrepancy_PhaseID"].ToString();
                            string succcess = objuser.UpdateVendor_Discrepancy_Status(Session["login_vendor_id"].ToString(), Discrepancy_PhaseID);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void checkSession()
    {
        try
        {
            Session["Reset"] = true;
            Configuration config = WebConfigurationManager.OpenWebConfiguration("~/Web.Config");
            SessionStateSection section = (SessionStateSection)config.GetSection("system.web/sessionState");
            int timeout = (int)section.Timeout.TotalMinutes * 1000 * 60;
            Page.ClientScript.RegisterStartupScript(this.GetType(), "SessionAlert", "SessionExpireAlert(" + timeout + ");", true);
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
}