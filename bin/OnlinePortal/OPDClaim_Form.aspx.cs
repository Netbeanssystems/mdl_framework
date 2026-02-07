using Com.MDL.Services;
using Microsoft.Security.Application;
using ServiceProvider;
using System;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class OnlinePortal_OPDClaim_Form : OnlinePortalUserSession
{
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();
    NumericWord numeric = new NumericWord();
    string success = "";
    string resume = "";

    #region Page load
    protected void Page_Load(object sender, EventArgs e)
    {
        #region check sql injection
        if (Check_SQL_Injection() == false)
        {
            Response.Redirect("Error.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        #endregion
        if (!IsPostBack)
        {
            if (Session["reg_id"] != null)
            {
                ShowMsg.Visible = false;
                GetData();
                if (Session["Opd_id"] != null)
                {
                    BindData(Session["Opd_id"].ToString());
                }
            }
            else
            {
                Response.Redirect("login.aspx", false);
            }
        }
    }
    #endregion

    private void GetData()
    {
        try
        {
            string reg_id = Session["reg_Id"].ToString();
            DataSet dsUserDetails = objOnlinePortal.GetUserData(reg_id);
            if (dsUserDetails.Tables[0].Rows.Count > 0)
            {
                if (dsUserDetails.Tables[0].Rows[0]["Category"].ToString() == "N")
                {
                    div_opdform.Visible = false;
                    ShowMsg.Visible = true;
                    ShowMsg.InnerText = "OPD Claims are applied only for Executive category.";
                    return;
                }
                else
                {
                    if ((dsUserDetails.Tables[0].Rows[0]["P_DateOfSurrenderSelf"].ToString().Trim() == dsUserDetails.Tables[0].Rows[0]["DateOfSurrenderSelf"].ToString().Trim()))
                    {
                        hf_retirmentdate.Value = dsUserDetails.Tables[0].Rows[0]["RetirementDate"].ToString();                        
                        BindperiodYear();
                    }
                    else
                    {
                        div_opdform.Visible = false;
                        ShowMsg.Visible = true;
                        ShowMsg.InnerText = "Edit profile request is pending for approval.";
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

    private void BindperiodYear()
    {
        ddl_periodYear.Items.Clear();
        ddl_periodYear.Items.Add(new ListItem("Select", "0"));
        DateTime dt = new DateTime();
        dt = Convert.ToDateTime(hf_retirmentdate.Value);
        int retirementYear = dt.Year;
        int year = DateTime.Now.Year;

        if (retirementYear == year)
        {
            if (DateTime.Now.Month <= 6)
            {
                ShowMsg.Visible = true;
                ShowMsg.InnerHtml = "Cannot Apply OPD Claim now.";
                ShowMsg.Style.Add("Color", "Red");
                cleardata();
                div_opdform.Visible = false;
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Cannot Apply OPD Claim now.');", true);
            }
            else
            {
                int count = 1;
                for (int i = year; i >= retirementYear; i--)
                {
                    if (count <= 3)
                    {
                        ddl_periodYear.Items.Add(new ListItem(i.ToString(), count.ToString()));
                        count++;
                    }
                }
                if (ddl_periodMonth.SelectedValue == "2" || ddl_periodMonth.SelectedValue == "3")
                {
                    ShowMsg.Visible = true;
                    ShowMsg.InnerHtml = "Cannot Apply for this period.";
                    ShowMsg.Style.Add("Color", "Red");
                    cleardata();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Cannot Apply for this period.');", true);
                }
            }
        }
        else
        {
            if (retirementYear < year)
            {
                int count = 1;
                for (int i = year; i >= retirementYear; i--)
                {
                    if (count <= 3)
                    {
                        ddl_periodYear.Items.Add(new ListItem(i.ToString(), count.ToString()));
                        count++;
                    }
                }
                if (DateTime.Now.Month <= 6)
                {
                    ddl_periodYear.Items.RemoveAt(1);
                }
                else
                {
                    if (ddl_periodMonth.SelectedValue == "2" || ddl_periodMonth.SelectedValue == "3")
                    {
                        ShowMsg.Visible = true;
                        ShowMsg.InnerHtml = "Cannot Apply for this period.";
                        ShowMsg.Style.Add("Color", "Red");
                        cleardata();
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Cannot Apply for this period.');", true);
                    }
                }
            }
        }
    }

    private void CheckClaimAppliedPeriod()
    {

        try
        {
            DataSet dsOpdData = new DataSet();
            dsOpdData = objOnlinePortal.GetOPDData(Session["reg_id"].ToString());

            #region Commented Code for Date check
            //int count = 0;
            //if (dsOpdData.Tables[0].Rows.Count > 0)
            //{            
            //    string str_fromdate = objdal.DateConvert(txt_periodfrom.Text);
            //    string str_todate = objdal.DateConvert(txt_periodto.Text);
            //    DateTime Latestfromdate = DateTime.Parse(str_fromdate);
            //    DateTime Latesttodate = DateTime.Parse(str_todate);
            //    for (int i = 0; i < dsOpdData.Tables[0].Rows.Count; i++)
            //    {
            //        DateTime fromdate = DateTime.Parse(dsOpdData.Tables[0].Rows[i]["FromPeriod"].ToString());
            //        DateTime todate = DateTime.Parse(dsOpdData.Tables[0].Rows[i]["ToPeriod"].ToString());
            //        if ((Latestfromdate.Date >= fromdate.Date && Latestfromdate.Date <= todate.Date) || (Latesttodate.Date >= fromdate.Date && Latesttodate.Date <= todate.Date))
            //        {
            //            count++;
            //        }
            //    }
            //}
            //return count;
            #endregion

            if (dsOpdData.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dsOpdData.Tables[0].Rows.Count; i++)
                {
                    if ((dsOpdData.Tables[0].Rows[i]["Claim_period"].ToString() == ddl_periodMonth.SelectedValue) && (dsOpdData.Tables[0].Rows[i]["Claim_year"].ToString() == ddl_periodYear.SelectedItem.Text))
                    {
                        ShowMsg.Visible = true;
                        ShowMsg.InnerHtml = "OPD Claim is already applied for this period.";
                        ShowMsg.Style.Add("Color", "Red");
                        cleardata();
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('OPD Claim already applied for this period.');", true);
                    }
                    else if ((dsOpdData.Tables[0].Rows[i]["Claim_period"].ToString() == "1") && (ddl_periodMonth.SelectedValue == "3") && (dsOpdData.Tables[0].Rows[i]["Claim_year"].ToString() == ddl_periodYear.SelectedItem.Text))
                    {
                        ShowMsg.Visible = true;
                        ShowMsg.InnerHtml = "OPD Claim is already applied for the period Jan-Jun.";
                        ShowMsg.Style.Add("Color", "Red");
                        cleardata();
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('OPD Claim is already applied for the period Jan-Jun. You can only apply for Jul-Dec.');", true);
                    }
                    else if ((dsOpdData.Tables[0].Rows[i]["Claim_period"].ToString() == "2") && (ddl_periodMonth.SelectedValue == "3") && (dsOpdData.Tables[0].Rows[i]["Claim_year"].ToString() == ddl_periodYear.SelectedItem.Text))
                    {
                        ShowMsg.Visible = true;
                        ShowMsg.InnerHtml = "OPD Claim is already applied for the period Jul-Dec.";
                        ShowMsg.Style.Add("Color", "Red");
                        cleardata();
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('OPD Claim is already applied for the period Jul-Dec.');", true);
                    }
                    else if ((dsOpdData.Tables[0].Rows[i]["Claim_period"].ToString() == "3") && (ddl_periodMonth.SelectedValue == "1" || ddl_periodMonth.SelectedValue == "2") && (dsOpdData.Tables[0].Rows[i]["Claim_year"].ToString() == ddl_periodYear.SelectedItem.Text))
                    {
                        ShowMsg.Visible = true;
                        ShowMsg.InnerHtml = "OPD Claim is already applied for selected period. Cannot apply again.";
                        ShowMsg.Style.Add("Color", "Red");
                        cleardata();
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('OPD Claim is already applied for selected period. Cannot apply again.');", true);
                    }
                    else
                    {
                        ShowMsg.Visible = false;
                    }
                }
            }
        }
        catch (Exception ex)
        {
        }
    }        

    protected void rbt_claimperson_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbt_claimperson.SelectedValue == "1")
        {
            cleardata();
            string reg_id = Session["reg_Id"].ToString();
            DataSet dsUserDetails = objOnlinePortal.GetUserData(reg_id);
            if (dsUserDetails.Tables[0].Rows.Count > 0)
            {
                if (dsUserDetails.Tables[0].Rows[0]["Self_Expire_sts"].ToString() == "N" || string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["Self_Expire_sts"].ToString()))
                {
                    ShowMsg.Visible = true;
                    ShowMsg.InnerHtml = "Please update Self Expire Status from ACTION => ";
                    ShowMsg.InnerHtml += "<a href='UpdateProfile.aspx' target='_parent'>Edit Profile</a>";
                    ShowMsg.Style.Add("Color", "Red");
                    div_opdform.Visible = false;
                }
                else
                {
                    ShowMsg.Visible = false;
                    if (dsUserDetails.Tables[0].Rows[0]["Self_Expire_sts"].ToString() == "Y")
                    {
                        int Annual_Limit = Convert.ToInt32(dsUserDetails.Tables[0].Rows[0]["Employee_Annual_Limit"].ToString());
                        Annual_Limit = Annual_Limit / 2;
                        Session["Annual_Limit"] = Annual_Limit;
                        ddl_periodMonth.Enabled = true;
                    }
                }
            }
        }
        else
        {
            cleardata();
            string reg_id = Session["reg_Id"].ToString();
            DataSet dsUserDetails = objOnlinePortal.GetUserData(reg_id);
            if (dsUserDetails.Tables[0].Rows.Count > 0)
            {
                if (dsUserDetails.Tables[0].Rows[0]["Self_Expire_sts"].ToString() == "N")
                {
                    ShowMsg.Visible = false;
                    int Annual_Limit = Convert.ToInt32(dsUserDetails.Tables[0].Rows[0]["Employee_Annual_Limit"].ToString());
                    Session["Annual_Limit"] = Annual_Limit;
                    ddl_periodMonth.Enabled = true;
                }
		else if (string.IsNullOrWhiteSpace(dsUserDetails.Tables[0].Rows[0]["Self_Expire_sts"].ToString()))
                {
                    ShowMsg.Visible = true;
                    ShowMsg.InnerHtml = "Please update Self Expire Status from ACTION => ";
                    ShowMsg.InnerHtml += "<a href='UpdateProfile.aspx' target='_parent'>Edit Profile</a>";
                    ShowMsg.Style.Add("Color", "Red");
                    div_opdform.Visible = false;
                }
                else
                {
                    ShowMsg.Visible = true;
                    ShowMsg.InnerHtml = "Employee's Self Expire status is Yes. Cannot apply claim for executive criteria. Please select spouse.";
                    ShowMsg.Style.Add("Color", "Red");
                    rbt_claimperson.ClearSelection();
                    ScriptManager.RegisterClientScriptBlock(Page, typeof(Page), "clentscript", "alert('Employees Self Expire status is Yes. Cannot apply claim for executive criteria. Please select spouse.');", true);
                }
            }
        }
    }

    protected void ddl_periodMonth_SelectedIndexChanged(object sender, EventArgs e)
    {
            ddl_periodYear.Enabled = true;
            ddl_periodYear.ClearSelection();
            txt_periodfrom.Text = string.Empty;
            txt_periodto.Text = string.Empty;
            txt_claimAmount.Text = string.Empty;
            txt_claimAmount_inwords.Text = string.Empty;
    }

    protected void ddl_periodYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_periodYear.SelectedValue != "0")
        {
            if (ddl_periodMonth.SelectedValue == "0")
            {
                lbl_message.Visible = true;
                lbl_message.Text = "Please Select the claim period first";
                return;
            }
            else
            {
                lbl_message.Visible = false;
            }
            int Annual_Limit = Convert.ToInt32(Session["Annual_Limit"].ToString());
            DateTime dt = new DateTime();
            dt = Convert.ToDateTime(hf_retirmentdate.Value);
            if (ddl_periodYear.SelectedItem.Text != dt.Year.ToString())
            {
                if (ddl_periodMonth.SelectedValue != "0" && ddl_periodYear.SelectedValue != "0")
                {
                    if (ddl_periodMonth.SelectedValue == "1")
                    {
                        txt_periodfrom.Text = "01/01/" + ddl_periodYear.SelectedItem.Text;
                        txt_periodto.Text = "30/06/" + ddl_periodYear.SelectedItem.Text;
                        Annual_Limit = Annual_Limit / 2;
                        txt_claimAmount.Text = Annual_Limit.ToString();
                        txt_claimAmount_inwords.Text = numeric.changeCurrencyToWords(txt_claimAmount.Text.ToString());
                        hf_claimAmount.Value= Annual_Limit.ToString();
                    }
                    if (ddl_periodMonth.SelectedValue == "2")
                    {
                        txt_periodfrom.Text = "01/07/" + ddl_periodYear.SelectedItem.Text;
                        txt_periodto.Text = "31/12/" + ddl_periodYear.SelectedItem.Text;
                        Annual_Limit = Annual_Limit / 2;
                        txt_claimAmount.Text = Annual_Limit.ToString();
                        txt_claimAmount_inwords.Text = numeric.changeCurrencyToWords(txt_claimAmount.Text.ToString());
                        hf_claimAmount.Value = Annual_Limit.ToString();
                    }
                    if (ddl_periodMonth.SelectedValue == "3")
                    {
                        txt_periodfrom.Text = "01/01/" + ddl_periodYear.SelectedItem.Text;
                        txt_periodto.Text = "31/12/" + ddl_periodYear.SelectedItem.Text;
                        txt_claimAmount.Text = Annual_Limit.ToString();
                        txt_claimAmount_inwords.Text = numeric.changeCurrencyToWords(txt_claimAmount.Text.ToString());
                        hf_claimAmount.Value = Annual_Limit.ToString();
                    }
                }
            }
            else
            {
                if (ddl_periodYear.SelectedItem.Text == dt.Year.ToString())
                {
                    if (dt.Month <= 6)
                    {
                        if (ddl_periodMonth.SelectedValue == "1")
                        {
                            int difference = 7 - dt.Month;
                            Annual_Limit = (Annual_Limit / 12) * difference;
                            //txt_periodfrom.Text = dt.Day.ToString() + "/" + dt.Month.ToString() + "/" + dt.Year.ToString();
                            txt_periodfrom.Text = "01" + "/" + dt.Month.ToString() + "/" + dt.Year.ToString();
                            txt_periodto.Text = "30/06/" + ddl_periodYear.SelectedItem.Text;
                            txt_claimAmount.Text = Annual_Limit.ToString();
                            txt_claimAmount_inwords.Text = numeric.changeCurrencyToWords(txt_claimAmount.Text.ToString());
                            hf_claimAmount.Value = Annual_Limit.ToString();
                        }
                        else if (ddl_periodMonth.SelectedValue == "2")
                        {
                            txt_periodfrom.Text = "01/07/" + ddl_periodYear.SelectedItem.Text;
                            txt_periodto.Text = "31/12/" + ddl_periodYear.SelectedItem.Text;
                            Annual_Limit = Annual_Limit / 2;
                            txt_claimAmount.Text = Annual_Limit.ToString();
                            txt_claimAmount_inwords.Text = numeric.changeCurrencyToWords(txt_claimAmount.Text.ToString());
                            hf_claimAmount.Value = Annual_Limit.ToString();
                        }
                        else if (ddl_periodMonth.SelectedValue == "3")
                        {
                            int difference = 13 - dt.Month;
                            Annual_Limit = (Annual_Limit / 12) * difference;
                            //txt_periodfrom.Text = dt.Day.ToString() + "/" + dt.Month.ToString() + "/" + dt.Year.ToString();
                            txt_periodfrom.Text = "01" + "/" + dt.Month.ToString() + "/" + dt.Year.ToString();
                            txt_periodto.Text = "31/12/" + ddl_periodYear.SelectedItem.Text;
                            txt_claimAmount.Text = Annual_Limit.ToString();
                            txt_claimAmount_inwords.Text = numeric.changeCurrencyToWords(txt_claimAmount.Text.ToString());
                            hf_claimAmount.Value = Annual_Limit.ToString();
                        }
                        
                    }
                    else
                    {
                        if (ddl_periodMonth.SelectedValue == "1")
                        {
                            ShowMsg.Visible = true;
                            ShowMsg.InnerHtml = "You cannot apply claim for this period. As claim is applicable only after retirement.";
                            ShowMsg.Style.Add("Color", "Red");
                            cleardata();                            
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('You cannot apply claim for this period. As claim is applicable only after retirement.');", true);
                            return;
                        }
                        else
                        {
                            int difference = 13 - dt.Month;
                            Annual_Limit = (Annual_Limit / 12) * difference;
                            //txt_periodfrom.Text = dt.Day.ToString() + "/" + dt.Month.ToString() + "/" + dt.Year.ToString();
                            txt_periodfrom.Text = "01" + "/" + dt.Month.ToString() + "/" + dt.Year.ToString();
                            txt_periodto.Text = "31/12/" + ddl_periodYear.SelectedItem.Text;
                            txt_claimAmount.Text = Annual_Limit.ToString();
                            txt_claimAmount_inwords.Text = numeric.changeCurrencyToWords(txt_claimAmount.Text.ToString());
                            hf_claimAmount.Value = Annual_Limit.ToString();
                        }
                    }
                }
            }
            CheckClaimAppliedPeriod();                       
        }
        else
        {
            txt_periodfrom.Text = string.Empty;
            txt_periodto.Text = string.Empty;
        }
    }

    #region Button Click
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["reg_id"] != null)
            {
                DataSet dsOpdData = new DataSet();
                dsOpdData = objOnlinePortal.GetOPDData(Session["reg_id"].ToString());

                object[] insertdata = new object[10];

                insertdata[0] = rbt_claimperson.SelectedValue;
                insertdata[1] = ddl_periodMonth.SelectedValue;
                insertdata[2] = ddl_periodYear.SelectedItem.Text;
                insertdata[3] = objdal.DateConvert(xssFilter(txt_periodfrom.Text.ToString()));
                insertdata[4] = objdal.DateConvert(xssFilter(txt_periodto.Text.ToString()));
                insertdata[5] = xssFilter(txt_claimAmount.Text.ToString());
                insertdata[6] = xssFilter(txt_claimAmount_inwords.Text.ToString());                
                insertdata[7] = IpAddress();                
                insertdata[8] = Session["reg_id"].ToString();

                string success = objOnlinePortal.InsertOPDClaimAmountPeriod(insertdata);
                if (Convert.ToInt32(success.ToString()) > 0)
                {
                    ShowMsg.Visible = false;
                    Session["OPD_id"] = success.ToString();
                    string Opd_id = success.ToString();
                    BindData(Opd_id);                    
                    div_OPDclaim.Visible = true;
                }
                else if (success == "0")
                {
                    ShowMsg.Visible = true;
                    ShowMsg.InnerHtml = "OPD Claim already applied for this period.";
                    ShowMsg.Style.Add("Color", "Red");
                    //ShowMsg.Style.Add("FontSize", "20");
                    //div_OPDclaim.Visible = false;
                    cleardata();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('OPD Claim already applied for this period.');", true);
                }
                else
                {
                    div_OPDclaim.Visible = false;
                }
            }
            else
            {
                Response.Redirect("login.aspx", false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }   

    protected void btn_Confirm_Click(object sender, EventArgs e)
    {
        try
        {
            object[] insertdata = new object[38];

            insertdata[0] = txt_name.Text.ToString();
            insertdata[1] = txt_emp_id.Text.ToString();
            insertdata[2] = objdal.DateConvert(txt_dof_retirement.Text.ToString());
            insertdata[3] = txt_Designation.Text.ToString();
            if (!string.IsNullOrEmpty(txt_spouse_name.Text))
            {
                insertdata[4] = xssFilter(txt_spouse_name.Text.ToString());
            }
            else
            {
                insertdata[4] = "NA";
            }

            if (!string.IsNullOrEmpty(txt_name_of_child.Text))
            {
                insertdata[5] = xssFilter(txt_name_of_child.Text.ToString());
            }
            else
            {
                insertdata[5] = "NA";
            }
            insertdata[6] = txt_name1.Text.ToString();
            insertdata[7] = txt_emp_id1.Text.ToString();
            insertdata[8] = objdal.DateConvert(txt_dof_retirement1.Text.ToString());
            insertdata[9] = txt_Designation1.Text.ToString();
            insertdata[10] = txt_Rs_English.Text.ToString();
            insertdata[11] = txt_Rs_Words.Text.ToString();
            insertdata[12] = objdal.DateConvert(txt_FromPeriod.Text.ToString());
            insertdata[13] = objdal.DateConvert(txt_ToPeriod.Text.ToString());
            insertdata[14] = txt_name2.Text.ToString();
            insertdata[15] = txt_emp_id2.Text.ToString();
            insertdata[16] = objdal.DateConvert(txt_dof_retirement2.Text.ToString());
            insertdata[17] = txt_Designation2.Text.ToString();
            insertdata[18] = txt_Rs_English1.Text.ToString();
            insertdata[19] = txt_Rs_Words1.Text.ToString();
            insertdata[20] = objdal.DateConvert(txt_FromPeriod1.Text.ToString());
            insertdata[21] = objdal.DateConvert(txt_ToPeriod1.Text.ToString());
            insertdata[22] = IpAddress();
            //insertdata[23] = xssFilter(txt_OTP.Text.ToString());
            if (Session["OPD_id"] != null)
            {
                insertdata[23] = Session["OPD_id"].ToString();
            }
            else
            {
                Response.Redirect("login.aspx", false);
            }
            insertdata[24] = txt_Mobile.Text.ToString();

            if (Session["reg_id"] != null)
            {
                insertdata[25] = Session["reg_id"].ToString();
            }
            else
            {
                Response.Redirect("login.aspx", false);
            }

            success = objOnlinePortal.Online_Confirm_OPD_Claims(insertdata);
            if (success == "1")
            {
                ShowMsg.Visible = true;
                ShowMsg.InnerHtml = "OPD Claim is sent to the admin for the approval.";
                div_opdform.Visible = false;
                div_anchor.Visible = true;
                view_OPDClaim.Attributes.Add("href", "View_Claim.aspx?pkid=" + objdal.Encode(Session["OPD_id"].ToString()));
                Session["OPD_id"] = string.Empty;
                //cleardata();
                //Response.Redirect("OPD_Claim_List.aspx",false);
            }
            else
            {
                ShowMsg.Visible = true;
                ShowMsg.Style.Add("Color", "Red");
                //ShowMsg.InnerHtml = "There should be at least 6 months gap between previous and current OPD Claim.";
                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('There should be at least 6 months gap between previous and current OPD Claim.');", true);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region BindData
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

    private void BindData(string Opd_id)
    {
        try
        {
            if (Opd_id != "")
            {
                rbt_claimperson.Enabled = false;
                ddl_periodMonth.Enabled = false;
                ddl_periodYear.Enabled = false;
                txt_claimAmount.Enabled = false;
                txt_claimAmount_inwords.Enabled = false;
                btn_Submit.Enabled = false;
                div_OPDclaim.Visible = true;
                object[] getdata = new object[3];
                getdata[0] = Session["reg_Id"].ToString();
                getdata[1] = Opd_id.ToString();
                DataSet dsUserDetails = objOnlinePortal.GetUserDatawithOPDDetailsformail(getdata);
                if (dsUserDetails.Tables[0].Rows.Count > 0)
                {
                    rbt_claimperson.SelectedValue = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Claiming_person"].ToString());
                    ddl_periodMonth.SelectedValue = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Claim_period"].ToString());
                    ddl_periodYear.Items.FindByText(dsUserDetails.Tables[0].Rows[0]["Claim_year"].ToString()).Selected = true;
                    txt_periodfrom.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["FromPeriod"].ToString());
                    txt_periodto.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["ToPeriod"].ToString());
                    txt_claimAmount.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Rs_English"].ToString());
                    txt_claimAmount_inwords.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Rs_Words"].ToString());

                    txt_name.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Full_Name"].ToString());
                    if (dsUserDetails.Tables[0].Rows[0]["Self_Expire_sts"].ToString() == "N")
                    {
                        txt_name1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Full_Name"].ToString());
                        txt_name2.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Full_Name"].ToString());
                    }
                    else
                    {
                        txt_name1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["SpouseName"].ToString());
                        txt_name2.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["SpouseName"].ToString());
                    }
                    txt_emp_id.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Id"].ToString());
                    txt_emp_id1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Id"].ToString());
                    txt_emp_id2.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Id"].ToString());
                    txt_Mobile.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["mobile_no"].ToString());
                    txt_Designation.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Designation"].ToString());
                    txt_Designation1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Designation"].ToString());
                    txt_Designation2.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Designation"].ToString());

                    txt_dof_retirement.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["DateOfRetirement"].ToString());
                    txt_dof_retirement1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["DateOfRetirement"].ToString());
                    txt_dof_retirement2.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["DateOfRetirement"].ToString());
                    //txt_mobile_no.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["mobile_no"].ToString());
                    //txt_alt_mobile_no.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["alternate_mobile_no"].ToString());
                    //txt_email_id.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["primary_email"].ToString());
                    //txt_alternate_email_id.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["alternate_email"].ToString());  
                    txt_spouse_name.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["SpouseName"].ToString());
                    txt_name_of_child.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["PhysicallyMentallyChallengedChildName"].ToString());
                    txt_Rs_English.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Rs_English"].ToString());
                    txt_Rs_Words.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Rs_Words"].ToString());
                    txt_FromPeriod.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["FromPeriod"].ToString());
                    txt_ToPeriod.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["ToPeriod"].ToString());
                    txt_Rs_English1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Rs_English"].ToString());
                    txt_Rs_Words1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Rs_Words"].ToString());
                    txt_FromPeriod1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["FromPeriod"].ToString());
                    txt_ToPeriod1.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["ToPeriod"].ToString());

                    if (rbt_claimperson.SelectedValue == "0")
                    {
                        lbl_spouse.Visible = false;
                        lbl_spouse1.Visible = false;
                        lbl_declare.Visible = true;
                        lbl_declare1.Visible = true;
                    }
                    else
                    {
                        lbl_spouse.Visible = true;
                        lbl_spouse1.Visible = true;
                        lbl_declare.Visible = false;
                        lbl_declare1.Visible = false;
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
       

    #region Common functions
    public string CheckTStringIsNullOrEmptyFunction(string value)
    {
        if (!string.IsNullOrEmpty(value.ToString()))
        {
            return CommonModel.Strings.HtmlDecode(value.ToString());
        }
        else
        {
            return DBNull.Value.ToString();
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
    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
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
    private void cleardata()
    {
        //rbt_claimperson.ClearSelection();
        txt_Rs_English.Text = string.Empty;
        txt_Rs_Words.Text = string.Empty;
        txt_FromPeriod.Text = string.Empty;
        txt_ToPeriod.Text = string.Empty;
        ddl_periodMonth.ClearSelection();
        ddl_periodYear.ClearSelection();
        txt_periodfrom.Text = string.Empty;
        txt_periodto.Text = string.Empty;
        txt_claimAmount.Text = string.Empty;
        txt_claimAmount_inwords.Text = string.Empty;
    }
    #endregion

    protected void txt_claimAmount_TextChanged(object sender, EventArgs e)
    {
        if (txt_claimAmount.Text != null)
        {
            if (Convert.ToInt32(hf_claimAmount.Value) >= Convert.ToInt32(txt_claimAmount.Text.ToString()))
            {
                string inwords = numeric.changeCurrencyToWords(txt_claimAmount.Text.ToString());
                txt_claimAmount_inwords.Text = inwords.ToString();
            }
            else
            {
                ShowMsg.Visible = true;
                ShowMsg.InnerHtml = "Claim amount should not more than "+ hf_claimAmount.Value + " for selected period.";
                ShowMsg.Style.Add("Color", "Red");
                txt_claimAmount.Text = hf_claimAmount.Value.ToString();
                txt_claimAmount_inwords.Text = numeric.changeCurrencyToWords(txt_claimAmount.Text.ToString());
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Claim amount should not more than " + hf_claimAmount.Value +" for selected period.');", true);
            }
        }
    }
    
}
