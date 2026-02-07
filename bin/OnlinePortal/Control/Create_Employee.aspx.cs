using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using ServiceProvider;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.Security.Application;
using System.IO;
using System.Data.OleDb;
using System.Drawing;
using System.Text;

public partial class OnlinePortal_Control_Create_Employee : OnlinePortalAdminSession
{
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();

    string succcess = "";
    string resume = "";
    public static string connString = string.Empty;
    string query = string.Empty;
    string flagXls = "";
    string fileName = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion
            if (!IsPostBack)
            {
                href_download.HRef = ConfigurationManager.AppSettings["OnlinePortal_Upload_Employee"].ToString() + "AddEmployeeSampleExcel.xlsx";
                
                if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
                {
                    BindData();                    
                }
                else
                {
                    rbtn_Self_Expire.SelectedValue = "N";
                    rbtn_Spouse_Expire.SelectedValue = "N";
                }
                
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindDesignation()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = objJob.Online_GetEmployeeDesignation();

            if (ds.Tables[0].Rows.Count > 0)
            {
                ddl_Designation.Items.Clear();
                ddl_Designation.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    ddl_Designation.Items.Add(new ListItem(dr["Employee_Designation"].ToString(), dr["Designation_Id"].ToString()));
                }
            }
        }
        catch(Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindData()
    {
        try
        {
            DataSet dsUserDetails = objJob.Online_GetUpdateContactRequestUserList(Search());
            if (dsUserDetails.Tables[0].Rows.Count > 0)
            {
                lbltitle.Text = "Edit Profile";
                txt_first_name.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["first_name"].ToString());
                txt_middle_name.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["middle_name"].ToString());
                txt_last_name.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["last_name"].ToString());
                txtPAddress.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["PermanentAddress"].ToString());
                txtCAddress.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["CorrespondenceAddress"].ToString());
                txtLandlineNo.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["LandlineNo"].ToString());
                txt_mobile_no.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["mobile_no"].ToString());
                txt_alternate_mobile_no.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["alternate_mobile_no"].ToString());
                txt_primary_email.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["primary_email"].ToString());
                txt_alternate_email.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["alternate_email"].ToString());    

                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["date_of_birth"].ToString()))
                {
                    string[] date = dsUserDetails.Tables[0].Rows[0]["date_of_birth"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        txt_date_of_birth.Text = string.Empty;
                    }
                    else
                    {
                        txt_date_of_birth.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["date_of_birth"].ToString());
                    }
                }
                else
                {
                    txt_date_of_birth.Text = string.Empty;
                }

                txtDateOfRetirement.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["DateOfRetirement"].ToString());
                txtSpouseName.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["FamillyMembers"].ToString());
                txtPensionID.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["PensionID"].ToString());
                txtCorpusAmount.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["CorpusAmount"].ToString());
                txtAnnuityAmount.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["AnnuityAmount"].ToString());
                txtCurrentRateOfInterest.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["CurrentRateOfInterest"].ToString());
                txtEmployeeID.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_Id"].ToString());
                txtPassword.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["pwd"].ToString());
                
                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["Category"].ToString()))
                {
                    ddl_category.Items.FindByValue(dsUserDetails.Tables[0].Rows[0]["Category"].ToString()).Selected = true;
                }
                if (ddl_category.SelectedValue == "Y")
                {
                    ddl_Designation.Visible = true;
                    rfvddldesg.Enabled = true;
                    BindDesignation();
                    try
                    {
                        if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["Designation"].ToString()))
                        {

                            ddl_Designation.Items.FindByText(dsUserDetails.Tables[0].Rows[0]["Designation"].ToString()).Selected = true;
                        }
                    }
                    catch (Exception)
                    {
                        ddl_Designation.Items.FindByValue("0").Selected = true;
                    }  
                }
                else
                {
                    txtDesignation.Visible = true;
                    rfvtxtdesg.Enabled = true;
                    txtDesignation.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Designation"].ToString());
                }
                
                txtPhysicallyMentallyChallengedChildName.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["PhysicallyMentallychallengedChildName"].ToString());
                
                //New Code for employee and spouse bank details by Suvarna 
                txtEmpBankName.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_BankName"].ToString());
                txtEmpBankAddress.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_BankAddress"].ToString());
                txtEmpIFSCCode.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_IFSCCode"].ToString());
                txtEmpMICRCode.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_MICRCode"].ToString());
                txtEmpAccountNumber.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Employee_AccountNumber"].ToString());
                txtSpouseBankName.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Spouse_BankName"].ToString());
                txtSpouseBankAddress.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Spouse_BankAddress"].ToString());
                txtSpouseIFSC.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Spouse_IFSCCode"].ToString());
                txtSpouseMICR.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Spouse_MICRCode"].ToString());
                txtSpouseAccountNumber.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Spouse_AccountNumber"].ToString());
                txtSpouseMobile.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Spouse_MobileNumber"].ToString());
                txtSpouseEmailId.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["Spouse_EmailID"].ToString());

                
                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["gender"].ToString()))
                {
                    ddl_gender.Items.FindByText(dsUserDetails.Tables[0].Rows[0]["gender"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["salutation"].ToString()))
                {
                    ddl_salutation.Items.FindByText(dsUserDetails.Tables[0].Rows[0]["salutation"].ToString()).Selected = true;
                }
                //
                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["Spouse_Expire_sts"].ToString().Trim()))
                {
                    rbtn_Spouse_Expire.Items.FindByValue(dsUserDetails.Tables[0].Rows[0]["Spouse_Expire_sts"].ToString()).Selected = true;
                    if (dsUserDetails.Tables[0].Rows[0]["Spouse_Expire_sts"].ToString().Trim() == "Y")
                    {
                        txtDateOfSurrenderSpouse.Enabled = true;
                    }
                }
                else
                {
                    rbtn_Spouse_Expire.SelectedValue = "N";
                }

                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["Self_Expire_sts"].ToString().Trim()))
                {
                    rbtn_Self_Expire.Items.FindByValue(dsUserDetails.Tables[0].Rows[0]["Self_Expire_sts"].ToString()).Selected = true;
                    if (dsUserDetails.Tables[0].Rows[0]["Self_Expire_sts"].ToString().Trim() == "Y")
                    {
                        txtDateOfSurrenderSelf.Enabled = true;
                    }
                }
                else
                {
                    rbtn_Self_Expire.SelectedValue = "N";
                }


                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["DateOfSurrenderSelf"].ToString()))
                {
                    string[] date = dsUserDetails.Tables[0].Rows[0]["DateOfSurrenderSelf"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        txtDateOfSurrenderSelf.Text = string.Empty;
                    }
                    else
                    {
                        txtDateOfSurrenderSelf.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["DateOfSurrenderSelf"].ToString());
                    }
                }
                else
                {
                    txtDateOfSurrenderSelf.Text = string.Empty;
                }

                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["DateOfSurrenderSpouse"].ToString()))
                {
                    string[] date = dsUserDetails.Tables[0].Rows[0]["DateOfSurrenderSpouse"].ToString().Split('/');
                    if (date[2].ToString() == "1900")
                    {
                        txtDateOfSurrenderSpouse.Text = string.Empty;
                    }
                    else
                    {
                        txtDateOfSurrenderSpouse.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["DateOfSurrenderSpouse"].ToString());
                    }
                }
                else
                {
                    txtDateOfSurrenderSpouse.Text = string.Empty;
                }

                #region Edited Field fore Color change

                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["UpdateRequest"].ToString()))
                {
                    if (dsUserDetails.Tables[0].Rows[0]["UpdateRequest"].ToString() == "Y")
                    {
                        if (dsUserDetails.Tables[0].Rows[0]["P_PermanentAddress"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["PermanentAddress"].ToString().Trim())
                        {
                            txtPAddress.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_CorrespondenceAddress"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["CorrespondenceAddress"].ToString().Trim())
                        {
                            txtCAddress.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_LandlineNo"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["LandlineNo"].ToString().Trim())
                        {
                            txtLandlineNo.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_mobile_no"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["mobile_no"].ToString().Trim())
                        {
                            txt_mobile_no.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_alternate_mobile_no"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["alternate_mobile_no"].ToString().Trim())
                        {
                            txt_alternate_mobile_no.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_primary_email"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["primary_email"].ToString().Trim())
                        {
                            txt_primary_email.CssClass += " Edit";
                        }
                       
                        if (dsUserDetails.Tables[0].Rows[0]["P_alternate_email"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["alternate_email"].ToString().Trim())
                        {
                            txt_alternate_email.CssClass += " Edit";
                        }

                        if (dsUserDetails.Tables[0].Rows[0]["P_date_of_birth"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["date_of_birth"].ToString().Trim())
                        {
                            txt_date_of_birth.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_FamillyMembers"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["FamillyMembers"].ToString().Trim())
                        {
                            txtSpouseName.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_PhysicallyMentallyChallengedChildName"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["PhysicallyMentallyChallengedChildName"].ToString().Trim())
                        {
                            txtPhysicallyMentallyChallengedChildName.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_Designation"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["Designation"].ToString().Trim())
                        {
                            ddl_Designation.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_DateOfSurrenderSelf"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["DateOfSurrenderSelf"].ToString().Trim())
                        {
                            txtDateOfSurrenderSelf.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_DateOfSurrenderSpouse"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["DateOfSurrenderSpouse"].ToString().Trim())
                        {
                            txtDateOfSurrenderSpouse.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_Employee_AccountNumber"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["Employee_AccountNumber"].ToString().Trim())
                        {
                            txtEmpAccountNumber.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_Employee_BankName"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["Employee_BankName"].ToString().Trim())
                        {
                            txtEmpBankName.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_Employee_BankAddress"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["Employee_BankAddress"].ToString().Trim())
                        {
                            txtEmpBankAddress.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_Employee_IFSCCode"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["Employee_IFSCCode"].ToString().Trim())
                        {
                            txtEmpIFSCCode.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_Employee_MICRCode"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["Employee_MICRCode"].ToString().Trim())
                        {
                            txtEmpMICRCode.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_Spouse_BankName"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["Spouse_BankName"].ToString().Trim())
                        {
                            txtSpouseBankName.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_Spouse_BankAddress"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["Spouse_BankAddress"].ToString().Trim())
                        {
                            txtSpouseBankAddress.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_Spouse_IFSCCode"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["Spouse_IFSCCode"].ToString().Trim())
                        {
                            txtSpouseIFSC.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_Spouse_MICRCode"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["Spouse_MICRCode"].ToString().Trim())
                        {
                            txtSpouseMICR.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_Spouse_AccountNumber"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["Spouse_AccountNumber"].ToString().Trim())
                        {
                            txtSpouseAccountNumber.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_Spouse_MobileNumber"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["Spouse_MobileNumber"].ToString().Trim())
                        {
                            txtSpouseMobile.CssClass += " Edit";
                        }
                        if (dsUserDetails.Tables[0].Rows[0]["P_Spouse_EmailID"].ToString().Trim() != dsUserDetails.Tables[0].Rows[0]["Spouse_EmailID"].ToString().Trim())
                        {
                            txtSpouseEmailId.CssClass += " Edit";
                        }
                    }
                }

                #endregion
                
                // Bind Fees Details GridView
            }
            if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["Document_PDF"].ToString()))
            {
                dsUserDetails.Tables[0].DefaultView.RowFilter = "Del_Sts='N'";
                dsUserDetails.AcceptChanges();
                GVCOntractDocuments.Visible = true;
                GVCOntractDocuments.DataSource = dsUserDetails.Tables[0].DefaultView;
                GVCOntractDocuments.DataBind();
                lblContractsDocuments.Visible = true;
            }
            else
            {
                GVCOntractDocuments.Visible = false;
                lblContractsDocuments.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void GVCOntractDocuments_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblDocument_PDF = (Label)e.Row.FindControl("lblDocument_PDF");
                HtmlAnchor a_lblDocument_PDF = (HtmlAnchor)e.Row.FindControl("a_lblDocument_PDF");
                if (!string.IsNullOrEmpty(lblDocument_PDF.Text))
                {
                    a_lblDocument_PDF.HRef = ConfigurationManager.AppSettings["RetiredExecutivePRMS"].ToString() + lblDocument_PDF.Text;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private string Search()
    {
        string where = "";
        try
        {
            if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
            {
                where += "  registration.reg_Id like " + SecureQueryString.PrimaryId.ToString() + " AND ";
            }

            where += " registration.Del_Sts='N' ";
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return where;
    }

    protected void imgbtndelete_Click(object sender, EventArgs e)
    {
        try
        {
            string id = ((ImageButton)sender).CommandArgument.ToString();
            string msg = objOnlinePortal.Online_delete_Online_PRMS_Documents(id);
            if (msg == "1")
            {
                BindData();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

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

    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        try
        {

            //#region Sql Injection for Input Field
            //if (SecureQueryString.IsQueryStringSecure(txt_first_name.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txt_middle_name.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txt_last_name.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txtPAddress.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txtCAddress.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txtLandlineNo.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txt_mobile_no.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txt_alternate_mobile_no.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure2(txt_primary_email.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure2(txt_alternate_email.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txt_date_of_birth.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txtDateOfRetirement.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txtDesignation.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txtFamillyMembers.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txtCorpusAmount.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txtAnnuityAmount.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txtCurrentRateOfInterest.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txtEmployeeID.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //#endregion


            Random objrandom = new Random();
            string PDF_XML = "<ROOT>";

            for (int Index = 0; Index < GridView1.Rows.Count; Index++)
            {
                TextBox txtTitle = (TextBox)GridView1.Rows[Index].FindControl("txtTitle");
                if (!string.IsNullOrEmpty(txtTitle.Text.ToString()))
                {
                    #region SQL Injection for Input field
                    if (SecureQueryString.IsQueryStringSecure(txtTitle.Text.ToString()) == false)
                    {
                        Response.Redirect("../Error.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                        return;
                    }
                    #endregion

                    FileUpload fuTitleFile = (FileUpload)GridView1.Rows[Index].FindControl("fuTitleFile");
                    if (fuTitleFile.HasFile)
                    {
                        string act_file = System.IO.Path.GetFileName(fuTitleFile.FileName);
                        string extenssion = System.IO.Path.GetExtension(act_file);
                        extenssion = extenssion.Trim('.');
                        if (extenssion.ToLower() != "pdf")
                        {
                            HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                            return;
                        }
                        bool IsInputSecure = SecureQueryString.IsStringSecure3(txtTitle.Text.ToString());
                        if (IsInputSecure == false)
                        {
                            HttpContext.Current.Response.Redirect("~/Error.aspx", false);
                            return;
                        }

                        DateTime dt = DateTime.Now;
                        int mil = dt.Millisecond;
                        string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
                        fname += dt.ToString().Replace("/", "");
                        fname = fname.ToString().Replace(":", "");
                        fname = fname.ToString().Replace(" ", "");
                        fname = fname + act_file.Replace(" ", "");

                        PDF_XML += "<pdf Document_Name='" + RemoveSpecialChars(txtTitle.Text.Replace("'", "")).Trim() + "' Document_PDF='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
                        fuTitleFile.SaveAs(Server.MapPath(ConfigurationManager.AppSettings["RetiredExecutivePRMS"].ToString()) + RemoveSpecialChars(fname.Replace("'", "")).Trim());
                    }
                    else
                    {
                        ShowMsg.InnerText = "Please select file";
                    }
                }
                else
                {
                    ShowMsg.InnerText = "Please select document title.";
                }
            }
            PDF_XML += "</ROOT>";

            object[] insertdata = new object[45];
            if (ddl_salutation.SelectedValue.ToString() != "0")
            {
                insertdata[0] = ddl_salutation.SelectedItem.ToString();
            }
            else
            {
                return;
            }
            if (!string.IsNullOrEmpty(txt_first_name.Text.ToString()))
            {
                insertdata[1] = xssFilter(txt_first_name.Text.ToString());
            }
            else
            {
                return;
            }

            insertdata[2] = xssFilter(txt_middle_name.Text.ToString());

            if (!string.IsNullOrEmpty(txt_last_name.Text.ToString()))
            {
                insertdata[3] = xssFilter(txt_last_name.Text.ToString());
            }
            else
            {
                return;
            }

            insertdata[4] = objdal.DateConvert(txt_date_of_birth.Text.ToString());
            insertdata[5] = ddl_gender.SelectedItem.ToString();

            if (!string.IsNullOrEmpty(txt_primary_email.Text.ToString()))
            {
                insertdata[6] = xssFilter(txt_primary_email.Text.ToString().Trim());
                //if (txt_primary_email.Text.ToString().Trim().Contains("@mazdock.com"))
                //{
                //    insertdata[6] = xssFilter(txt_primary_email.Text.ToString().Trim());
                //}
                //else
                //{
                //    return;
                //}
            }
            else
            {
                insertdata[6] = DBNull.Value;
            }



            if (txt_alternate_email.Text.ToString() == "" || txt_alternate_email.Text.ToString() != txt_primary_email.Text.ToString())
            {
                if (txt_alternate_mobile_no.Text.ToString() == "" || txt_alternate_mobile_no.Text.ToString() != txt_mobile_no.Text.ToString())
                {
                    insertdata[7] = xssFilter(txt_alternate_email.Text.ToString());
                    insertdata[8] = xssFilter(txt_mobile_no.Text.ToString());
                    insertdata[9] = xssFilter(txt_alternate_mobile_no.Text.ToString());

                    insertdata[10] = IpAddress();
                    insertdata[11] = objdal.CreateRandomtext(6);
                    insertdata[12] = "N";
                   
                    insertdata[13] = xssFilter(txtPAddress.Text.ToString());
                    if (!string.IsNullOrEmpty(txtCAddress.Text))
                    {
                        insertdata[14] = xssFilter(txtCAddress.Text.ToString());
                    }
                    else
                    {
                        insertdata[14] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(txtLandlineNo.Text))
                    {
                        insertdata[15] = xssFilter(txtLandlineNo.Text.ToString());
                    }
                    else
                    {
                        insertdata[15] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txtDateOfRetirement.Text))
                    {
                        insertdata[16] = objdal.DateConvert(xssFilter(txtDateOfRetirement.Text.ToString()));
                    }
                    else
                    {
                        return;
                    }

                    if (!string.IsNullOrEmpty(txtSpouseName.Text))
                    {
                        insertdata[17] = xssFilter(txtSpouseName.Text.ToString());
                    }
                    else
                    {
                        insertdata[17] = DBNull.Value;
                    }                    

                    if (!string.IsNullOrEmpty(txtPensionID.Text))
                    {
                        insertdata[18] = xssFilter(txtPensionID.Text.ToString());
                    }
                    else
                    {
                        insertdata[18] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(txtCorpusAmount.Text))
                    {
                        insertdata[19] = xssFilter(txtCorpusAmount.Text.ToString());
                    }
                    else
                    {
                        insertdata[19] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(txtAnnuityAmount.Text))
                    {
                        insertdata[20] = xssFilter(txtAnnuityAmount.Text.ToString());
                    }
                    else
                    {
                        insertdata[20] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(txtCurrentRateOfInterest.Text))
                    {
                        insertdata[21] = xssFilter(txtCurrentRateOfInterest.Text.ToString());
                    }
                    else
                    {
                        insertdata[21] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(txtPassword.Text))
                    {
                        insertdata[22] = xssFilter(txtPassword.Text.ToString());
                    }
                    else
                    {
                        return;
                    }

                    if (!string.IsNullOrEmpty(txtEmployeeID.Text))
                    {
                        insertdata[23] = xssFilter(txtEmployeeID.Text.ToString());
                    }
                    else
                    {
                        return;
                    }

                    insertdata[24] = PDF_XML.Replace("&", "and");

                    if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
                    {
                        insertdata[25] = SecureQueryString.PrimaryId.ToString();
                    }
                    else
                    {
                        insertdata[25] = "0";
                    }
                    if (ddl_category.SelectedValue == "Y")
                    {
                        if (!string.IsNullOrEmpty(ddl_Designation.SelectedItem.Text.ToString()))
                        {
                            insertdata[26] = xssFilter(ddl_Designation.SelectedItem.Text.ToString());
                        }
                        else
                        {
                            return;
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(txtDesignation.Text.ToString()))
                        {
                            insertdata[26] = xssFilter(txtDesignation.Text.ToString());
                        }
                        else
                        {
                            return;
                        }
                    }

                    if (ddl_category.SelectedValue.ToString() != "0")
                    {
                        insertdata[27] = ddl_category.SelectedValue.ToString();
                    }
                    else
                    {
                        insertdata[27] = DBNull.Value;
                    }
                    //
                    insertdata[28] = rbtn_Self_Expire.SelectedValue.ToString();
                    insertdata[29] = rbtn_Spouse_Expire.SelectedValue.ToString();

                    if (!string.IsNullOrEmpty(txtPhysicallyMentallyChallengedChildName.Text))
                    {
                        insertdata[30] = xssFilter(txtPhysicallyMentallyChallengedChildName.Text.ToString());
                    }
                    else
                    {
                        insertdata[30] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(txtDateOfSurrenderSelf.Text))
                    {
                        insertdata[31] = objdal.DateConvert(xssFilter(txtDateOfSurrenderSelf.Text.ToString()));
                    }
                    else
                    {
                        insertdata[31] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(txtDateOfSurrenderSpouse.Text))
                    {
                        insertdata[32] = objdal.DateConvert(xssFilter(txtDateOfSurrenderSpouse.Text.ToString()));
                    }
                    else
                    {
                        insertdata[32] = DBNull.Value;
                    }
                    //New code for Adding Employee and Spouse Bank Details added by suvarna 20\01\2021

                    if (!string.IsNullOrEmpty(txtEmpBankName.Text.ToString()))
                    {
                        insertdata[33] = txtEmpBankName.Text.ToString();
                    }
                    else
                    {
                        insertdata[33] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txtEmpBankAddress.Text.ToString()))
                    {
                        insertdata[34] = txtEmpBankAddress.Text.ToString();
                    }
                    else
                    {
                        insertdata[34] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txtEmpIFSCCode.Text.ToString()))
                    {
                        insertdata[35] = txtEmpIFSCCode.Text.ToString();
                    }
                    else
                    {
                        insertdata[35] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txtEmpMICRCode.Text.ToString()))
                    {
                        insertdata[36] = txtEmpMICRCode.Text.ToString();
                    }
                    else
                    {
                        insertdata[36] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txtEmpAccountNumber.Text.ToString()))
                    {
                        insertdata[37] = txtEmpAccountNumber.Text.ToString();
                    }
                    else
                    {
                        insertdata[37] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(txtSpouseBankName.Text.ToString()))
                    {
                        insertdata[38] = txtSpouseBankName.Text.ToString();
                    }
                    else
                    {
                        insertdata[38] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txtSpouseBankAddress.Text.ToString()))
                    {
                        insertdata[39] = txtSpouseBankAddress.Text.ToString();
                    }
                    else
                    {
                        insertdata[39] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txtSpouseIFSC.Text.ToString()))
                    {
                        insertdata[40] = txtSpouseIFSC.Text.ToString();
                    }
                    else
                    {
                        insertdata[40] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txtSpouseMICR.Text.ToString()))
                    {
                        insertdata[41] = txtSpouseMICR.Text.ToString();
                    }
                    else
                    {
                        insertdata[41] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txtSpouseAccountNumber.Text.ToString()))
                    {
                        insertdata[42] = txtSpouseAccountNumber.Text.ToString();
                    }
                    else
                    {
                        insertdata[42] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txtSpouseMobile.Text.ToString()))
                    {
                        insertdata[43] = txtSpouseMobile.Text.ToString();
                    }
                    else
                    {
                        insertdata[43] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txtSpouseEmailId.Text.ToString()))
                    {
                        insertdata[44] = txtSpouseEmailId.Text.ToString();
                    }
                    else
                    {
                        insertdata[44] = DBNull.Value;
                    }

                    succcess = objOnlinePortal.Insert_user_registration(insertdata);

                    if (succcess != "0")
                    {
                        //  generate_mail(succcess);
                        if (succcess == "R")
                        {
                            ShowMsg.InnerHtml = "Employee ID is duplicate.";
                            ShowMsg.Style.Add("color", "red");
                        }
                        else
                        {
                            msg_alt_email.Visible = false;
                            RegForm.Visible = false;

                            if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
                            {
                                ShowMsg.InnerHtml = "Employee details updated Successfully.";
                            }
                            else
                            {
                                ShowMsg.InnerHtml = "Employee Login is created Successfully.";
                            }
                            ShowMsg.Style.Add("color", "green");
                        }
                    }
                    else
                    {
                        ShowMsg.InnerHtml = "Error!";
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Alternate Mobile No must be different than primary Mobile No');", true);
                    return;
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Alternate Email Id must be different than primary Email Id');", true);
                return;
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.ToString());   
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
    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
    private void generate_mail(string id)
    {
        try
        {
            string strbody = "";
            //string cc = ConfigurationManager.AppSettings["CC"].ToString();
            //string from = ConfigurationManager.AppSettings["from"].ToString();

            string cc = ConfigurationManager.AppSettings["from_Online_Portal"].ToString();
            string from = ConfigurationManager.AppSettings["from_Online_Portal"].ToString();


            string subject = "MAZAGON DOCK SHIPBUILDERS LIMITED Registration Mail";
            string validation = ConfigurationManager.AppSettings["MDLOnlineRetiredExecutive"].ToString() + "ValidationLink.aspx?id=" + objdal.Encode(id);
            strbody = "<table width='100%' border='0' cellspacing='0' cellpadding='0'><tr><td valign='top'><font color='#00008A' size='2' face='Verdana, Arial, Helvetica, sans-serif'>";
            strbody += "<b>Dear " + txt_first_name.Text.ToString() + " " + txt_last_name.Text.ToString() + "</b><br><br> Please <a href='" + validation + "' target='_blank'><font color='#990000'>Click here</a></font> to validate the email.<br /></td></tr><tr><td><br><font color='#00008A' size='2' face='Verdana'>";
            strbody += "<br>Warm regards,<br><b>MAZAGON DOCK SHIPBUILDERS LIMITED</b><br /><br />";
            strbody += "<br /><br /><strong><em>* This is system generated mail please do not reply back.</em></strong></font> </td></tr></table>";
            objdal.sendMail_Online(txt_primary_email.Text.ToString(), from, strbody, subject, cc);
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void GenerateRows(object sender, EventArgs e)
    {
        try
        {
            int numbers = int.Parse(this.txtNumbers.Text.Trim());
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Number", typeof(int));
            for (int i = 0; i < numbers; i++)
            {
                dt.Rows.Add("", "", null);
            }
            GridView1.DataSource = dt;
            GridView1.DataBind();
            //    btnGenerateRow.Visible = false;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public string RemoveSpecialChars(string str)
    {
        // Create  a string array and add the special characters you want to remove
        string[] chars = new string[] { ",", ".", "/", "!", "@", "#", "$", "%", "^", "*", "'", "\"", ";", "_", "(", ")", ":", "|", "[", "]" };
        //Iterate the number of times based on the String array length.
        return str;
    }
    public string xssFilter(string str)
    {
        return Microsoft.Security.Application.Encoder.HtmlEncode(str);
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }

    //
    protected void btn_bulk_upload_Click(object sender, EventArgs e)
    {
        fileName = InsertFile();
        if (flagXls == "true")
        {
            return;
        }
        ImportData();
    }
    public string InsertFile()
    {
        string FileName = "";
        try
        {
            if (!string.IsNullOrEmpty(fu_file.FileName))
            {
                string filepath = Server.MapPath(ConfigurationManager.AppSettings["OnlinePortal_Upload_Employee"].ToString());
                HttpFileCollection UploadFiles = Request.Files;
                for (int i = 0; i < UploadFiles.Count; i++)
                {
                    if (UploadFiles.GetKey(i).Contains("fu_file"))
                    {
                        HttpPostedFile UserPostedFile = UploadFiles[i];
                        string Extension = Path.GetExtension(UserPostedFile.FileName);

                        if (Extension == ".xlsx" || Extension == ".XLSX")
                        {
                            DateTime dt = DateTime.Now;
                            string date = dt.ToString();
                            date = date.ToString().Replace("/", "");
                            date = date.ToString().Replace(":", "");
                            date = date.ToString().Replace(" ", "");
                            FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
                            UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
                        }
                        else
                        {
                            flagXls = "true";
                            lblMessage.Visible = true;
                            lblMessage.Text = "Please select only xlsx file.";
                        }

                    }
                }
            }
            else
            {

                FileName = hfflagXls.Value;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FileName;
    }
    protected void ImportData()
    {
        string connString = "";
        string query = "";
        string table = "";
        OleDbConnection conn = new OleDbConnection();
        OleDbCommand cmd = new OleDbCommand();
        OleDbDataAdapter da = new OleDbDataAdapter();
        DataSet ds = new DataSet();

        string strNewPath = Server.MapPath(ConfigurationManager.AppSettings["OnlinePortal_Upload_Employee"].ToString()) + fileName;
        string FileExten = fileName;
        try
        {
            string[] Exten = FileExten.Split('.');
            if (!string.IsNullOrEmpty(strNewPath))
            {
                if (Exten[1].Trim() == "xls")
                {
                    connString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + strNewPath + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                }
                else if (Exten[1].Trim() == "xlsx")
                {
                    connString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + strNewPath + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                }
                else
                {
                    lblMessage.Text = "Invalid file formats. Please upload file which having " + Exten[1].Trim() + " extension";
                    lblMessage.ForeColor = Color.Red;
                    return;
                }
                query = "SELECT * FROM [Sheet1$]";
                using (conn = new OleDbConnection(connString))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }
                    cmd = new OleDbCommand(query, conn);
                    da = new OleDbDataAdapter(cmd);
                    ds = new DataSet();
                    da.Fill(ds);
                    if (ds.Tables.Count > 0)
                    {
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            BulkInsert(ds.Tables[0]);
                        }
                    }
                }

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            lblMessage.Text = ex.Message.ToString();
            lblMessage.ForeColor = Color.Red;
            lblMessage.Visible = true;
        }
        finally
        {
            conn.Dispose();
            conn.Close();
            cmd.Dispose();
            ds.Dispose();
            ds = null;
        }
    }
    private void BulkInsert(DataTable dt)
    {
        if (dt.Rows.Count > 0)
        {
            string IsvalidFormat = "0";
            for (int j = 0; j < dt.Rows.Count; j++)
            {
                if (dt.Rows[j][1].ToString() == "" || dt.Rows[j][20].ToString() == "" || dt.Rows[j][21].ToString() == "")
                {
                    IsvalidFormat = "1";
                    break;
                }
            }

            if (IsvalidFormat == "1")
            {
                lbl_dupmsg.Text = "Data is not in valid format. Please check First_Name, Employee_ID , Password coulumn in xls file, it might be empty";
                lbl_dupmsg.Visible = true;
                lbl_msg.Visible = false;
                return;
            }

            string EmployeId = "";
            string not_insert_Employee = "";
            for (int j = 0; j < dt.Rows.Count; j++)
            {

                object[] inserdata = new object[26];
                inserdata[0] = dt.Rows[j][0].ToString();
                inserdata[1] = dt.Rows[j][1].ToString();
                inserdata[2] = dt.Rows[j][2].ToString();
                inserdata[3] = dt.Rows[j][3].ToString();
                //date
                if (!string.IsNullOrEmpty(dt.Rows[j][11].ToString()))
                {
                    inserdata[4] = objdal.DateConvert(dt.Rows[j][11].ToString()); // dt.Rows[j][11].ToString(); 
                }
                else
                {
                    inserdata[4] = DBNull.Value;
                }
                inserdata[5] = dt.Rows[j][12].ToString();
                inserdata[6] = dt.Rows[j][9].ToString();
                inserdata[7] = dt.Rows[j][10].ToString();
                inserdata[8] = dt.Rows[j][7].ToString();
                inserdata[9] = dt.Rows[j][8].ToString();
                inserdata[10] = IpAddress();

                inserdata[11] = "N";
                inserdata[12] = dt.Rows[j][4].ToString();
                inserdata[13] = dt.Rows[j][5].ToString();
                inserdata[14] = dt.Rows[j][6].ToString();
                //date 
                if (!string.IsNullOrEmpty(dt.Rows[j][13].ToString()))
                {
                    inserdata[15] = objdal.DateConvert(dt.Rows[j][13].ToString()); // dt.Rows[j][13].ToString();
                }
                else
                {
                    inserdata[15] = DBNull.Value;
                }
                inserdata[16] = dt.Rows[j][15].ToString();
                inserdata[17] = dt.Rows[j][16].ToString();
                inserdata[18] = dt.Rows[j][17].ToString();
                inserdata[19] = dt.Rows[j][18].ToString();
                inserdata[20] = dt.Rows[j][19].ToString();
                inserdata[21] = dt.Rows[j][21].ToString();
                inserdata[22] = dt.Rows[j][20].ToString();
                inserdata[23] = dt.Rows[j][14].ToString();
                inserdata[24] = dt.Rows[j][22].ToString();

                string str = objOnlinePortal.Online_Inserttbl_user_registration_bulk_upload_excel(inserdata);
                if (str == "1")
                {
                    EmployeId += dt.Rows[j][20].ToString() + ",";
                }
                else
                {
                    not_insert_Employee += dt.Rows[j][20].ToString() + ",";
                }

            }

            if (!string.IsNullOrEmpty(EmployeId))
            {
                EmployeId = EmployeId.TrimEnd(',');
                lbl_msg.Text = "Employee Id : " + EmployeId + " Records Added in Database<br/>";
                lbl_msg.Visible = true;
            }
            else
            {
                lbl_msg.Text = "Records Not Inserted in to  Database<br/>";
                lbl_msg.Visible = true;
            }
            if (!string.IsNullOrEmpty(not_insert_Employee))
            {
                not_insert_Employee = not_insert_Employee.TrimEnd(',');
                lbl_dupmsg.Text = "<br/>Employee Id	 " + not_insert_Employee + " is seen to duplicate. Not inserted in to database.";
                lbl_dupmsg.Visible = true;
            }
            else
            {
                lbl_dupmsg.Visible = false;
            }
        }
    }

    protected void rbtn_Self_Expire_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtn_Self_Expire.SelectedValue == "Y")
        {
            txtDateOfSurrenderSelf.Enabled = true;
            rfv_DateOfSurrenderSelf.Enabled = true;
            span1.Visible = true;
        }
        else
        {
            txtDateOfSurrenderSelf.Enabled = false;
            rfv_DateOfSurrenderSelf.Enabled = false;
            span1.Visible = false;
        }
    }

    protected void rbtn_Spouse_Expire_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtn_Spouse_Expire.SelectedValue == "Y")
        {
            txtDateOfSurrenderSpouse.Enabled = true;
            rfv_DateOfSurrenderSpouse.Enabled = true;
            span2.Visible = true;
        }
        else
        {
            txtDateOfSurrenderSpouse.Enabled = false;
            rfv_DateOfSurrenderSpouse.Enabled = false;
            span2.Visible = false;
        }
    }

    protected void ddl_category_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_category.SelectedValue == "Y")
        {
            BindDesignation();
            ddl_Designation.Visible = true;
            rfvddldesg.Enabled = true;
            txtDesignation.Visible = false;
            rfvtxtdesg.Visible = false;
        }
        else if (ddl_category.SelectedValue == "N")
        {
            ddl_Designation.Visible = false;
            rfvddldesg.Enabled = false;
            txtDesignation.Visible = true;
            rfvtxtdesg.Visible = true;
        }
        else
        {
            ddl_Designation.Visible = false;
            rfvddldesg.Enabled = false;
            txtDesignation.Visible = false;
            rfvtxtdesg.Visible = false;
        }
    }
}