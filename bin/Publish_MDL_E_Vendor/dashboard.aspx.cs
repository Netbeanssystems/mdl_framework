using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Web.Configuration;
using System.Configuration;

public partial class dashboard : VendorPortalUserSession
{
    IUserModel objuser = new UserModel();
    IEmailTemplates objEmail = new EmailTemplateModel();
    DataSet ds = new DataSet();
    IMethods objmethod = new Methods_Model();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            checkSession();

            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
            if (Session["login_vendor_id"] == null || Session.Count == 0)
            {
                Response.Redirect("Logout.aspx", false);
                return;
            }
            if (!IsPostBack)
            {
                Check_SQL_Injection();
                login_dates.Visible = false;
                Showdata();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Showdata()
    {
        try
        {
            if (Session["login_vendor_id"] != null || Session["login_user_cat"] != null)
            {
                Session["menubar"] = "N";
                Label lbl_vendor_code = (Label)header.FindControl("lbl_vendor_code");
                Label lbl_vendor_name = (Label)header.FindControl("lbl_vendor_name");
                int id = Convert.ToInt32(Session["login_vendor_id"].ToString());
                Get_approve_reject_status();
                //  Get_Exp_date_intimation(id);

                DataSet ds = objuser.Get_userdetails_after_login(id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    //Logic For Process Bar

                    if (ds.Tables[0].Rows[0]["vendor_status"].ToString() == "Completed" && ds.Tables[0].Rows[0]["Discrepancy_Status"].ToString() != "Y")
                    {
                        tr_status.Visible = true;
                        lbl_status.Text = MessageModel.save_message;
                    }

                    if (ds.Tables[0].Rows[0]["FormSubmitted"].ToString() == "Y")
                    {
                        form_received.Attributes["class"] = "activetab";
                    }
                    else
                    {
                        if (ds.Tables[0].Rows[0]["Discrepancy_Status"].ToString() == "Y" && ds.Tables[0].Rows[0]["Disc_ID"].ToString() == "1")
                        {
                            form_received.Attributes["class"] = "discrepancytab";
                            form_received.InnerText = "Discrepancy in Online Form";
                            lbl_error.Text = "Discrepancy found in Online Form - " + ds.Tables[0].Rows[0]["Discrepancy_Desc"].ToString();
                            error.Visible = true;
                            success.Visible = false;
                        }
                        else if (ds.Tables[0].Rows[0]["Discrepancy_Status"].ToString() == "R" && ds.Tables[0].Rows[0]["Disc_ID"].ToString() == "1")
                        {
                            form_received.Attributes["class"] = "replytab";
                            form_received.InnerText = "Discrepancy in Online Form";
                            lbl_error.Text = "Discrepancy found in Online Form - " + ds.Tables[0].Rows[0]["Discrepancy_Desc"].ToString() + "--><strong>Verification is in process.</strong>"; 
                            error.Visible = true;
                            success.Visible = false;
                        }
                    }

                    if (ds.Tables[0].Rows[0]["Document_Verified"].ToString() == "Y")
                    {
                        verification_done.Attributes["class"] = "activetab";
                    }
                    else
                    {
                        if (ds.Tables[0].Rows[0]["Discrepancy_Status"].ToString() == "Y" && (ds.Tables[0].Rows[0]["Disc_ID"].ToString() == "3" || ds.Tables[0].Rows[0]["Disc_ID"].ToString() == "4"))
                        {
                            verification_done.Attributes["class"] = "discrepancytab";
                            verification_done.InnerText = "Discrepancy in Verification ";

                            lbl_error.Text = "Discrepancy found during verification - " + ds.Tables[0].Rows[0]["Discrepancy_Desc"].ToString();
                            error.Visible = true;
                            success.Visible = false;
                        }
                        else if (ds.Tables[0].Rows[0]["Discrepancy_Status"].ToString() == "R" && (ds.Tables[0].Rows[0]["Disc_ID"].ToString() == "3" || ds.Tables[0].Rows[0]["Disc_ID"].ToString() == "4"))
                        {
                            verification_done.Attributes["class"] = "replytab";
                            verification_done.InnerText = "Discrepancy in Verification ";
                            lbl_error.Text = "Discrepancy found during verification - " + ds.Tables[0].Rows[0]["Discrepancy_Desc"].ToString() + "--><strong> Verification is in process.</strong>";
                            error.Visible = true;
                            success.Visible = false;
                        }
                    }
                    if (ds.Tables[0].Rows[0]["Vendor_Authorization"].ToString() == "Y")
                    {
                        vendor_authentication.Attributes["class"] = "activetab";
                    }
                    else
                    {
                        if (ds.Tables[0].Rows[0]["Discrepancy_Status"].ToString() == "Y" && ds.Tables[0].Rows[0]["Disc_ID"].ToString() == "5")
                        {
                            vendor_authentication.Attributes["class"] = "discrepancytab";
                            vendor_authentication.InnerText = "Discrepancy in Vendor Authentication ";

                            lbl_error.Text = "Discrepancy found during Vendor Authentication - " + ds.Tables[0].Rows[0]["Discrepancy_Desc"].ToString();
                            error.Visible = true;
                            success.Visible = false;
                        }
                        else if (ds.Tables[0].Rows[0]["Discrepancy_Status"].ToString() == "R" && ds.Tables[0].Rows[0]["Disc_ID"].ToString() == "5")
                        {
                            vendor_authentication.Attributes["class"] = "replytab";
                            vendor_authentication.InnerText = "Discrepancy in Vendor Authentication ";

                            lbl_error.Text = "Discrepancy found during Vendor Authentication - " + ds.Tables[0].Rows[0]["Discrepancy_Desc"].ToString() + "--><strong> Verification is in process.</strong>";
                            error.Visible = true;
                            success.Visible = false;
                        }
                    }
                    if (ds.Tables[0].Rows[0]["Renewal_Status"].ToString() == "Y")
                    {
                        menu.Visible = false;
                        Renew_menu.Visible = true;
                        Session["menubar"] = "R";

                        vendor_code_created.InnerText = "Vendor Code Extended";

                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_exp_date"].ToString()))
                        {
                            DateTime vendor_exp_date = DateTime.ParseExact(ds.Tables[0].Rows[0]["vendor_exp_date1"].ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                            DateTime vendor_exp_date_beforeSixMonth = DateTime.ParseExact(ds.Tables[0].Rows[0]["vendor_exp_date_beforeSixMonth"].ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                            //if (vendor_exp_date >= DateTime.Today)
                            //{
                            //    vendor_code_created.Attributes["class"] = "activetab";
                            //}

                            if (vendor_exp_date_beforeSixMonth > DateTime.Today)
                            {
                                vendor_code_created.Attributes["class"] = "activetab";
                                tr_download_certificate.Visible = true;

                                tr_status.Visible = false;
                                lbl_status.Visible = false;
                            }

                        }
                    }
                    else
                    {
                        if (ds.Tables[0].Rows[0]["vendor_code"].ToString() != "NA")
                        {
                            vendor_code_created.Attributes["class"] = "activetab";
                            tr_download_certificate.Visible = true;

                            tr_status.Visible = false;
                            lbl_status.Visible = false;
                        }
                    }
                    //

                    if (lbl_Registration_Status.Text == "Pending")
                    {
                        lbl_msg.Visible = true;
                        anc_reg.Visible = true;
                        tr_renewal_msg.Visible = true;
                        tr_download_certificate.Visible = false;
                    }
                    else
                    {
                        lbl_msg.Visible = false;
                        anc_reg.Visible = false;
                        tr_renewal_msg.Visible = false;
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_exp_date1"].ToString()))
                    {
                        lbl_VendorExpiry_Date.Text = ds.Tables[0].Rows[0]["vendor_exp_date2"].ToString();
                        DateTime vendor_exp_date = DateTime.ParseExact(ds.Tables[0].Rows[0]["vendor_exp_date1"].ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        DateTime vendor_exp_date_beforeSixMonth = DateTime.ParseExact(ds.Tables[0].Rows[0]["vendor_exp_date_beforeSixMonth"].ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                        DateTime vendor_exp_date_AfterSixMonth = DateTime.ParseExact(ds.Tables[0].Rows[0]["vendor_exp_date_AfterSixMonth"].ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);

                        if (vendor_exp_date_beforeSixMonth <= DateTime.Today && vendor_exp_date_AfterSixMonth >= DateTime.Today)
                        {

                            if (lbl_Registration_Status.Text == "Pending")
                            {
                                tr_renewal_msg.Visible = true;
                            }
                            else
                            {

                                tr_renewal_msg.Visible = false;
                            }

                            tr_download_certificate.Visible = false;

                            tr_msg.Visible = false;
                            Renew_menu.Visible = true;
                            menu.Visible = false;
                            Session["menubar"] = "R";

                        }
                    }
                    else
                    {
                        lbl_VendorExpiry_Date.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_code"].ToString()))
                    {
                        lbl_vendor_code.Text = ds.Tables[0].Rows[0]["vendor_code"].ToString();

                        lbl_vendor_code1.Text = ds.Tables[0].Rows[0]["vendor_code"].ToString();
                    }
                    else
                    {
                        tr_msg.Visible = false;
                        lbl_vendor_code.Text = "NA";
                        lbl_vendor_code1.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString()))
                    {
                        lbl_vendor_name.Text = ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                        lbl_vendor_name1.Text = ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                    }
                    else
                    {
                        lbl_vendor_name.Text = "NA";
                        lbl_vendor_name1.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_reg_date"].ToString()))
                    {
                        lbl_Registration_Date.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["vendor_reg_date"].ToString()).ToString("dd-MMM-yyyy");
                    }
                    else
                    {
                        lbl_Registration_Date.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_exp_date"].ToString()))
                    {
                        lbl_Expiry_Date.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["vendor_exp_date"].ToString()).ToString("dd-MMM-yyyy");
                    }
                    else
                    {
                        lbl_Expiry_Date.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["login_after_reg_date"].ToString()))
                    {
                        lbl_reg_date.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["login_after_reg_date"].ToString()).ToString("dd-MMM-yyyy");
                    }
                    else
                    {
                        lbl_reg_date.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_status"].ToString()))
                    {
                        lbl_Registration_Status.Text = ds.Tables[0].Rows[0]["vendor_status"].ToString();
                    }
                    else
                    {
                        lbl_Registration_Status.Text = "NA";
                    }
                    //if (lbl_Registration_Status.Text == "Pending")
                    //{
                    //    lbl_msg.Visible = true;
                    //    anc_reg.Visible = true;
                    //    tr_renewal_msg.Visible = true;
                    //}
                    //else
                    //{
                    //    lbl_msg.Visible = false;
                    //    anc_reg.Visible = false;
                    //    tr_renewal_msg.Visible = false;
                    //}
                }
            }
            else
            {
                Response.Redirect("index.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Check_SQL_Injection()
    {
        try
        {
            string query_str = Request.QueryString.ToString();
            bool sts = vendor.IsQueryStringSecure(query_str);
            if (sts == false)
            {
                Response.Redirect("./Error.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public void Get_approve_reject_status()
    {
        try
        {
            if (lbl_Registration_Status.Text == "Approved")
            {
                login_dates.Visible = true;
                lbl_success.Text = MessageModel.vendor_ship_approval;
                error.Visible = false;
                success.Visible = true;
            }
            else if (lbl_Registration_Status.Text == "Rejected")
            {
                lbl_error.Text = MessageModel.vendor_ship_reject;
                error.Visible = true;
                success.Visible = false;
            }
            else if (lbl_Registration_Status.Text == "Completed")
            {
                lbl_success.Text = MessageModel.vendor_ship_completed;
                error.Visible = false;
                success.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public void Get_Exp_date_intimation(int vendor_id)
    {
        try
        {
            if (!string.IsNullOrEmpty(lbl_Expiry_Date.Text.ToString()))
            {
                DateTime exp_date = new DateTime();
                exp_date = Convert.ToDateTime(vendor.DateConvertmmddyyyy(lbl_Expiry_Date.Text)).AddMonths(-3);
                DateTime exp_date_today = new DateTime();
                exp_date_today = Convert.ToDateTime(vendor.DateConvertmmddyyyy(lbl_Expiry_Date.Text)).AddDays(1);
                DateTime today_date = new DateTime();
                today_date = Convert.ToDateTime(DateTime.Today);
                if (exp_date <= today_date)
                {
                    error.Visible = true;
                    success.Visible = false;
                    lbl_error.Text = MessageModel.Exp_date_Intimation.Replace("EXPDATE", lbl_Expiry_Date.Text);
                }
                if (exp_date_today == today_date)
                {
                    error.Visible = true;
                    Session["menu"] = "1";
                    menu.Visible = false;
                    dashboard_menu.Visible = true;
                    objmethod.Update_Exp_Date(vendor_id);
                    lbl_error.Text = MessageModel.Exp_date.Replace("EXPDATE", lbl_Expiry_Date.Text);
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
