using Com.MDL.Services;
using Microsoft.Security.Application;
using ServiceProvider;
using System;
using System.Configuration;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class OnlinePortal_UpdateProfile : OnlinePortalUserSession
{
    jobportal objdal = new jobportal();
    IOnline_AdminLogin objJob = new Online_AdminLogin();
    IOnlinePortal_User objOnlinePortal = new OnlinePortal_User();
    string succcess = "";
    string resume = "";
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
            if (!IsPostBack)
            {
                if (Session["reg_id"] != null)
                {
                    BindData();
                }
                else
                {
                    Response.Redirect("login.aspx", false);
                }

                ddl_salutation.Enabled = false;
                txt_first_name.Enabled = false;
                txt_middle_name.Enabled = false;
                txt_last_name.Enabled = false;
                txt_date_of_birth.Enabled = false;
                ddl_gender.Enabled = false;
                txtDesignation.Enabled = false;               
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
            DataSet dsUserDetails = objJob.Online_GetUpdateContactRequestUserList(Search());
            if (dsUserDetails.Tables[0].Rows.Count > 0)
            {
               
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

                txtFamillyMembers.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["FamillyMembers"].ToString());
                txtphysicallyMentallyChallengedChildName.Text = CheckTStringIsNullOrEmptyFunction(dsUserDetails.Tables[0].Rows[0]["PhysicallyMentallychallengedChildName"].ToString());

                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["Designation"].ToString()))
                {
                    txtDesignation.Text = dsUserDetails.Tables[0].Rows[0]["Designation"].ToString();
                }
                else
                {
                    lbl_NO_Designation.Visible = true;
                    txtDesignation.Visible = false;
                }
              

                //Label
                txtPensionID.Text = CheckTStringIsNullOrEmptyFunctionLabel(dsUserDetails.Tables[0].Rows[0]["PensionID"].ToString());
                txtCorpusAmount.Text = CheckTStringIsNullOrEmptyFunctionLabel(dsUserDetails.Tables[0].Rows[0]["CorpusAmount"].ToString());
                txtAnnuityAmount.Text = CheckTStringIsNullOrEmptyFunctionLabel(dsUserDetails.Tables[0].Rows[0]["AnnuityAmount"].ToString());
                txtCurrentRateOfInterest.Text = CheckTStringIsNullOrEmptyFunctionLabel(dsUserDetails.Tables[0].Rows[0]["CurrentRateOfInterest"].ToString());
                txtEmployeeID.Text = CheckTStringIsNullOrEmptyFunctionLabel(dsUserDetails.Tables[0].Rows[0]["Employee_Id"].ToString());
                 
                txtDateOfRetirement.Text = CheckTStringIsNullOrEmptyFunctionLabel(dsUserDetails.Tables[0].Rows[0]["DateOfRetirement"].ToString());

                hf_ddl_salutation.Value = dsUserDetails.Tables[0].Rows[0]["salutation"].ToString();
                hf_ddl_gender.Value = dsUserDetails.Tables[0].Rows[0]["gender"].ToString();

                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["Category"].ToString()))
                {
                    if (dsUserDetails.Tables[0].Rows[0]["Category"].ToString()=="Y")
                    {
                        li_Designation.Visible = true;
                    }
                    else
                    {
                        li_Designation.Visible = false;
                    }
                    ddl_category.Items.FindByValue(dsUserDetails.Tables[0].Rows[0]["Category"].ToString()).Selected = true;
                }

                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["salutation"].ToString()))
                {
                    ddl_salutation.Items.FindByText(dsUserDetails.Tables[0].Rows[0]["salutation"].ToString()).Selected = true;
                }
                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["gender"].ToString()))
                {
                    ddl_gender.Items.FindByText(dsUserDetails.Tables[0].Rows[0]["gender"].ToString()).Selected = true;
                }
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

                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["Spouse_Expire_sts"].ToString().Trim()))
                {
                    rbtn_Spouse_Expire.Items.FindByValue(dsUserDetails.Tables[0].Rows[0]["Spouse_Expire_sts"].ToString()).Selected = true;
                }
                else
                {
                    rbtn_Spouse_Expire.SelectedValue = "N";
                }

                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["Self_Expire_sts"].ToString().Trim()))
                {
                    rbtn_Self_Expire.Items.FindByValue(dsUserDetails.Tables[0].Rows[0]["Self_Expire_sts"].ToString()).Selected = true;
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

                if (!string.IsNullOrEmpty(dsUserDetails.Tables[0].Rows[0]["UpdateRequest"].ToString()))
                {
                    if (dsUserDetails.Tables[0].Rows[0]["UpdateRequest"].ToString() == "N")
                    {
                        ddl_salutation.Enabled = true;
                        ddl_gender.Enabled = true;
                        txt_first_name.Enabled = true;
                        txt_middle_name.Enabled = true;
                        txt_last_name.Enabled = true;
                        txt_date_of_birth.Enabled = true;
                        txt_primary_email.Enabled = true;
                        txt_mobile_no.Enabled = true;
                        txt_alternate_mobile_no.Enabled = true;
                        txtPAddress.Enabled = true;
                        txtCAddress.Enabled = true;
                        txt_alternate_email.Enabled = true;
                        txtLandlineNo.Enabled = true;
                        txtFamillyMembers.Enabled = true;
                        txtphysicallyMentallyChallengedChildName.Enabled = true;
                        txtEmpBankName.Enabled = true;
                        txtEmpBankAddress.Enabled = true;
                        txtEmpIFSCCode.Enabled = true;
                        txtEmpMICRCode.Enabled = true;
                        txtEmpAccountNumber.Enabled = true;
                        txtSpouseBankName.Enabled = true;
                        txtSpouseBankAddress.Enabled = true;
                        txtSpouseIFSC.Enabled = true;
                        txtSpouseMICR.Enabled = true;
                        txtSpouseAccountNumber.Enabled = true;
                        txtSpouseMobile.Enabled = true;
                        txtSpouseEmailId.Enabled = true;

                        //txtDateOfRetirement.Enabled = true;
                        //txtPensionID.Enabled = false;
                        //txtAnnuityAmount.Enabled = true;
                        //txtCurrentRateOfInterest.Enabled = true;
                        //txtCorpusAmount.Enabled = true;

                        btn_submit.Text = "Send Update Details Request";
                    }
                    else if (dsUserDetails.Tables[0].Rows[0]["UpdateRequest"].ToString() == "Y")
                    {
                        ShowMsg.Visible = true;
                        ShowMsg.InnerHtml = "Update Contact Details Request is Pending for Approval.";
                        btn_submit.Visible = false;
                        ddl_salutation.Enabled = false;
                        ddl_gender.Enabled = false;
                        txt_first_name.Enabled = false;
                        txt_middle_name.Enabled = false;
                        txt_last_name.Enabled = false;
                        txt_date_of_birth.Enabled = false;
                        txt_primary_email.Enabled = false;
                        txt_mobile_no.Enabled = false;
                        txt_alternate_mobile_no.Enabled = false;
                        txtPAddress.Enabled = false;
                        txtCAddress.Enabled = false;
                        txt_alternate_email.Enabled = false;
                        txtLandlineNo.Enabled = false;
                        txtFamillyMembers.Enabled = false;
                        txtphysicallyMentallyChallengedChildName.Enabled = false;
                        txtEmpBankName.Enabled = false;
                        txtEmpBankAddress.Enabled = false;
                        txtEmpIFSCCode.Enabled = false;
                        txtEmpMICRCode.Enabled = false;
                        txtEmpAccountNumber.Enabled = false;
                        txtSpouseBankName.Enabled = false;
                        txtSpouseBankAddress.Enabled = false;
                        txtSpouseIFSC.Enabled = false;
                        txtSpouseMICR.Enabled = false;
                        txtSpouseAccountNumber.Enabled = false;
                        txtSpouseMobile.Enabled = false;
                        txtSpouseEmailId.Enabled = false;
                        txtDateOfSurrenderSelf.Enabled = false;
                        txtDateOfSurrenderSpouse.Enabled = false;
                        rbtn_Self_Expire.Enabled = false;
                        rbtn_Spouse_Expire.Enabled = false;

                        //txtDateOfRetirement.Enabled = false;
                        //txtPensionID.Enabled = false;
                        //txtAnnuityAmount.Enabled = false;
                        //txtCurrentRateOfInterest.Enabled = false;
                        //txtCorpusAmount.Enabled = false;
                    }
                    else if (dsUserDetails.Tables[0].Rows[0]["UpdateRequest"].ToString() == "R")
                    {
                        ShowMsg.Visible = true;
                        ShowMsg.InnerHtml = "Update Contact Details Request is Rejected.";
                        ddl_salutation.Enabled = true;
                        ddl_gender.Enabled = true;
                        txt_first_name.Enabled = true;
                        txt_middle_name.Enabled = true;
                        txt_last_name.Enabled = true;
                        txt_date_of_birth.Enabled = true;
                        txt_primary_email.Enabled = true;
                        txt_mobile_no.Enabled = true;
                        txt_alternate_mobile_no.Enabled = true;
                        txtPAddress.Enabled = true;
                        txtCAddress.Enabled = true;
                        txt_alternate_email.Enabled = true;
                        txtLandlineNo.Enabled = true;
                        txtFamillyMembers.Enabled = true;
                        txtphysicallyMentallyChallengedChildName.Enabled = true;
                        txtEmpBankName.Enabled = true;
                        txtEmpBankAddress.Enabled = true;
                        txtEmpIFSCCode.Enabled = true;
                        txtEmpMICRCode.Enabled = true;
                        txtEmpAccountNumber.Enabled = true;
                        txtSpouseBankName.Enabled = true;
                        txtSpouseBankAddress.Enabled = true;
                        txtSpouseIFSC.Enabled = true;
                        txtSpouseMICR.Enabled = true;
                        txtSpouseAccountNumber.Enabled = true;
                        txtSpouseMobile.Enabled = true;
                        txtSpouseEmailId.Enabled = true;
                        txtDateOfSurrenderSelf.Enabled = true;
                        txtDateOfSurrenderSpouse.Enabled = true;
                        rbtn_Self_Expire.Enabled = true;
                        rbtn_Spouse_Expire.Enabled = true;
                        //txtDateOfRetirement.Enabled = true;
                        //txtPensionID.Enabled = false;
                        //txtAnnuityAmount.Enabled = true;
                        //txtCurrentRateOfInterest.Enabled = true;
                        //txtCorpusAmount.Enabled = true;

                        btn_submit.Text = "Send Update Details Request";
                    }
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
                    a_lblDocument_PDF.HRef = "writereaddata/PRMS\\" + lblDocument_PDF.Text;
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
            if (Session["reg_id"] != null)
            {
                where += " registration.reg_Id = " + Session["reg_id"].ToString() + " AND ";
            }
            else
            {
                Response.Redirect("login.aspx", false);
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

    public string CheckTStringIsNullOrEmptyFunctionLabel(string value)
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
    protected void btn_Submit_Click(object sender, EventArgs e)
    {
        try
        {
            if (Page.IsValid)
            {
                if (hf_ddl_salutation.Value.ToString()!=ddl_salutation.SelectedItem.Text.ToString() || hf_ddl_gender.Value.ToString() != ddl_gender.SelectedItem.Text.ToString())
                {
                    Response.Redirect("Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                #region Sql injection Input Field
                if (SecureQueryString.IsQueryStringSecure(txt_first_name.Text.ToString()) == false)
                {
                    Response.Redirect("Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure(txt_middle_name.Text.ToString()) == false)
                {
                    Response.Redirect("Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure(txt_last_name.Text.ToString()) == false)
                {
                    Response.Redirect("Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure(txtPAddress.Text.ToString()) == false)
                {
                    Response.Redirect("Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure(txtCAddress.Text.ToString()) == false)
                {
                    Response.Redirect("Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }

                if (SecureQueryString.IsQueryStringSecure(txtLandlineNo.Text.ToString()) == false)
                {
                    Response.Redirect("Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure(txt_mobile_no.Text.ToString()) == false)
                {
                    Response.Redirect("Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure(txt_alternate_mobile_no.Text.ToString()) == false)
                {
                    Response.Redirect("Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure2(txt_primary_email.Text.ToString()) == false)
                {
                    Response.Redirect("Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure2(txt_alternate_email.Text.ToString()) == false)
                {
                    Response.Redirect("Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
               
                if (SecureQueryString.IsQueryStringSecure2(txtDateOfRetirement.Text.ToString()) == false)
                {
                    Response.Redirect("Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure2(txtDesignation.Text.ToString()) == false)
                {
                    Response.Redirect("Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                if (SecureQueryString.IsQueryStringSecure2(txtFamillyMembers.Text.ToString()) == false)
                {
                    Response.Redirect("Error.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                #endregion

                Random objrandom = new Random();
                string PDF_XML = "<ROOT>";
                #region PDF_XML

                for (int Index = 0; Index < GridView1.Rows.Count; Index++)
                {
                    TextBox txtTitle = (TextBox)GridView1.Rows[Index].FindControl("txtTitle");
                    if (!string.IsNullOrEmpty(txtTitle.Text.ToString()))
                    {
                        #region Sql injection Input Field
                        if (SecureQueryString.IsQueryStringSecure(txtTitle.Text.ToString()) == false)
                        {
                            Response.Redirect("Error.aspx", false);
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
                            fuTitleFile.SaveAs(Server.MapPath("writereaddata/PRMS\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
                        }
                        else
                        {
                            ShowMsg.Visible = true;
                            ShowMsg.InnerText = "Please select file";
                        }
                    }
                    else
                    {
                        ShowMsg.Visible = true;
                        ShowMsg.InnerText = "Please select document title.";
                    }
                }
                #endregion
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
                    insertdata[1] = DBNull.Value;
                }

                insertdata[2] = xssFilter(txt_middle_name.Text.ToString());
                if (!string.IsNullOrEmpty(txt_last_name.Text.ToString()))
                {
                    insertdata[3] = xssFilter(txt_last_name.Text.ToString());
                }
                else
                {
                    insertdata[3] = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(txt_date_of_birth.Text.ToString()))
                {
                    insertdata[4] = objdal.DateConvert(xssFilter(txt_date_of_birth.Text.ToString()));
                }
                else
                {
                    insertdata[4] = DBNull.Value;
                }
             

                if (ddl_gender.SelectedValue.ToString()!="0")
                {
                    insertdata[5] = ddl_gender.SelectedItem.ToString();
                }
                else
                {
                    insertdata[5] = DBNull.Value ;
                }

                if (!string.IsNullOrEmpty(txt_primary_email.Text.ToString()))
                {
                    insertdata[6] = xssFilter(txt_primary_email.Text.ToString().Trim());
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

                        if (!string.IsNullOrEmpty(txt_mobile_no.Text.ToString()))
                        {
                            insertdata[8] = xssFilter(txt_mobile_no.Text.ToString());
                        }
                        else
                        {
                            insertdata[8] = DBNull.Value;
                        }
                     
                        insertdata[9] = xssFilter(txt_alternate_mobile_no.Text.ToString());

                        insertdata[10] = IpAddress();
                        insertdata[11] = objdal.CreateRandomtext(6);
                        insertdata[12] = "Y";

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

                        if (!string.IsNullOrEmpty(txtDateOfRetirement.Text) && txtDateOfRetirement.Text.ToString() != "NA")
                        {
                            insertdata[16] = objdal.DateConvert(xssFilter(txtDateOfRetirement.Text.ToString()));
                        }
                        else
                        {
                            insertdata[16] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txtFamillyMembers.Text))
                        {
                            insertdata[17] = xssFilter(txtFamillyMembers.Text.ToString());
                        }
                        else
                        {
                            insertdata[17] = DBNull.Value;
                        }

                        if (!string.IsNullOrEmpty(txtPensionID.Text) && txtPensionID.Text.ToString()!="NA")
                        {
                            insertdata[18] = txtPensionID.Text.ToString();
                        }
                        else
                        {
                            insertdata[18] = DBNull.Value;
                        }


                        if (!string.IsNullOrEmpty(txtCorpusAmount.Text) && txtCorpusAmount.Text.ToString() != "NA")
                        {
                            insertdata[19] = xssFilter(txtCorpusAmount.Text.ToString());
                        }
                        else
                        {
                            insertdata[19] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txtAnnuityAmount.Text) && txtAnnuityAmount.Text.ToString() != "NA")
                        {
                            insertdata[20] = xssFilter(txtAnnuityAmount.Text.ToString());
                        }
                        else
                        {
                            insertdata[20] = DBNull.Value;
                        }

                        if (!string.IsNullOrEmpty(txtCurrentRateOfInterest.Text) && txtCurrentRateOfInterest.Text.ToString() != "NA")
                        {
                            insertdata[21] = xssFilter(txtCurrentRateOfInterest.Text.ToString());
                        }
                        else
                        {
                            insertdata[21] = DBNull.Value;
                        }

                        insertdata[22] = DBNull.Value;

                        if (!string.IsNullOrEmpty(txtEmployeeID.Text) && txtEmployeeID.Text.ToString() != "NA")
                        {
                            insertdata[23] = xssFilter(txtEmployeeID.Text.ToString());
                        }
                        else
                        {
                            insertdata[23] = DBNull.Value;
                        }
                        insertdata[24] = PDF_XML.Replace("&", "and");
                        if (Session["reg_id"] != null)
                        {
                            insertdata[25] = Session["reg_id"].ToString();
                        }
                        else
                        {
                            Response.Redirect("login.aspx", false);
                        }
                        if (!string.IsNullOrEmpty(txtDesignation.Text.ToString()))
                        {
                            insertdata[26] = xssFilter(txtDesignation.Text.ToString());
                        }
                        else
                        {
                            insertdata[26] = DBNull.Value;
                        }

                        if (ddl_category.SelectedValue.ToString() != "0")
                        {
                            insertdata[27] = ddl_category.SelectedValue.ToString();
                        }
                        else
                        {
                            insertdata[27] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txtphysicallyMentallyChallengedChildName.Text) && txtphysicallyMentallyChallengedChildName.Text.ToString() != "NA")
                        {
                            insertdata[28] = txtphysicallyMentallyChallengedChildName.Text.ToString();
                        }
                        else
                        {
                            insertdata[28] = DBNull.Value;
                        }
                        //New code for Adding Employee and Spouse Bank Details added by suvarna 20\01\2021

                        if (!string.IsNullOrEmpty(txtEmpBankName.Text.ToString()))
                        {
                            insertdata[29] = txtEmpBankName.Text.ToString();
                        }
                        else
                        {
                            insertdata[29] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txtEmpBankAddress.Text.ToString()))
                        {
                            insertdata[30] = txtEmpBankAddress.Text.ToString();
                        }
                        else
                        {
                            insertdata[30] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txtEmpIFSCCode.Text.ToString()))
                        {
                            insertdata[31] = txtEmpIFSCCode.Text.ToString();
                        }
                        else
                        {
                            insertdata[31] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txtEmpMICRCode.Text.ToString()))
                        {
                            insertdata[32] = txtEmpMICRCode.Text.ToString();
                        }
                        else
                        {
                            insertdata[32] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txtEmpAccountNumber.Text.ToString()))
                        {
                            insertdata[33] = txtEmpAccountNumber.Text.ToString();
                        }
                        else
                        {
                            insertdata[33] = DBNull.Value;
                        }

                        if (!string.IsNullOrEmpty(txtSpouseBankName.Text.ToString()))
                        {
                            insertdata[34] = txtSpouseBankName.Text.ToString();
                        }
                        else
                        {
                            insertdata[34] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txtSpouseBankAddress.Text.ToString()))
                        {
                            insertdata[35] = txtSpouseBankAddress.Text.ToString();
                        }
                        else
                        {
                            insertdata[35] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txtSpouseIFSC.Text.ToString()))
                        {
                            insertdata[36] = txtSpouseIFSC.Text.ToString();
                        }
                        else
                        {
                            insertdata[36] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txtSpouseMICR.Text.ToString()))
                        {
                            insertdata[37] = txtSpouseMICR.Text.ToString();
                        }
                        else
                        {
                            insertdata[37] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txtSpouseAccountNumber.Text.ToString()))
                        {
                            insertdata[38] = txtSpouseAccountNumber.Text.ToString();
                        }
                        else
                        {
                            insertdata[38] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txtSpouseMobile.Text.ToString()))
                        {
                            insertdata[39] = txtSpouseMobile.Text.ToString();
                        }
                        else
                        {
                            insertdata[39] = DBNull.Value;
                        }
                        if (!string.IsNullOrEmpty(txtSpouseEmailId.Text.ToString()))
                        {
                            insertdata[40] = txtSpouseEmailId.Text.ToString();
                        }
                        else
                        {
                            insertdata[40] = DBNull.Value;
                        }
                        //Insert Surrender details added by Suvarna 15/4/2021
                        insertdata[41] = rbtn_Self_Expire.SelectedValue.ToString();
                        insertdata[42] = rbtn_Spouse_Expire.SelectedValue.ToString();
                        if (!string.IsNullOrEmpty(txtDateOfSurrenderSelf.Text))
                        {
                            insertdata[43] = objdal.DateConvert(xssFilter(txtDateOfSurrenderSelf.Text.ToString()));
                        }
                        else
                        {
                            insertdata[43] = DBNull.Value;
                        }

                        if (!string.IsNullOrEmpty(txtDateOfSurrenderSpouse.Text))
                        {
                            insertdata[44] = objdal.DateConvert(xssFilter(txtDateOfSurrenderSpouse.Text.ToString()));
                        }
                        else
                        {
                            insertdata[44] = DBNull.Value;
                        }
                        succcess = objOnlinePortal.Inserttbl_user_registration_User_End(insertdata);
                        if (succcess != "0")
                        {
                            //  generate_mail(succcess);
                            msg_alt_email.Visible = false;
                            RegForm.Visible = false;
                            ShowMsg.Visible = true;
                            ShowMsg.InnerHtml = "Update Contact Details Request is Sent for Approval.";
                        }
                        else
                        {
                            ShowMsg.Visible = true;
                            ShowMsg.InnerHtml = "You have already registered with same employee Id. <a href='" + ConfigurationManager.AppSettings["MDLJOBURL"].ToString() + "ForgotPassword.aspx'>Click here</a> to get password.";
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
            btnGenerateRow.Visible = false;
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
        return Encoder.HtmlEncode(str);
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }

    protected void rbtn_Self_Expire_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtn_Self_Expire.SelectedValue == "Y")
        {
            rfv_DateOfSurrenderSelf.Enabled = true;
            span1.Visible = true;
        }
        else
        {
            rfv_DateOfSurrenderSelf.Enabled = false;
            span1.Visible = false;
        }
    }

    protected void rbtn_Spouse_Expire_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtn_Spouse_Expire.SelectedValue == "Y")
        {
            rfv_DateOfSurrenderSpouse.Enabled = true;
            span2.Visible = true;
        }
        else
        {
            rfv_DateOfSurrenderSpouse.Enabled = false;
            span2.Visible = false;
        }
    }
}