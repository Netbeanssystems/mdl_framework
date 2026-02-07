using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Web.UI.HtmlControls;
using System.Web.Mail;

public partial class Publish_MDL_E_Vendor_control_Vendor_Details : VendorPortalAdminSession
{

    #region Object Initialization

    IUserModel objuser = new UserModel();
    IEmailTemplates objEmail = new EmailTemplateModel();
    DataSet ds = new DataSet();
    IAdmin objadmin = new AdminModel();
    IFieldLevelDifferenciation objfield = new FieldLevelDifferenciation();
    DAL objdal = new DAL();

    #endregion

    #region Page load / Bind Data

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["id"] == null)
        {
            Response.Redirect("index.aspx", false);
            return;
        }
        if (!IsPostBack)
        {
            try
            {
                Check_SQL_Injection();
                if (Request.QueryString["id"] != null)
                {
                    int vendor_id = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString()));
                    Field_Level_Validations();
                    Get_Organization_information(vendor_id);
                    BindData();
                }
            }
            catch (Exception ex)
            {
                vendor.ErrorLog(ex.Message, ex.StackTrace);
            }
        }
    }

    public void Field_Level_Validations()
    {
        try
        {
            int vendor_id = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString()));
            DataSet ds = new DataSet();
            DataSet ds_user_detail = objuser.Get_userdetails_after_login(vendor_id);
            if (ds_user_detail.Tables[0].Rows.Count > 0)
            {
                string vendor_type = ds_user_detail.Tables[0].Rows[0]["login_vendor_type"].ToString();
                lbl_vendor_name.Text = ds_user_detail.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                lbl_nature_business.Text = ds_user_detail.Tables[0].Rows[0]["NB_name"].ToString();
                lbl_type_Industry.Text = ds_user_detail.Tables[0].Rows[0]["industry_type_name"].ToString();
                hf_Renewal_Status.Value = ds_user_detail.Tables[0].Rows[0]["Renewal_Status"].ToString();

                if (hf_Renewal_Status.Value.ToString()=="Y")
                {
                    btnVendorCode.Text = "Renew Vendor Registration";
                }

                if (!string.IsNullOrEmpty(vendor_type.ToString()))
                {
                    if (vendor_type.ToString() == "1")
                    {
                        lbl_vendor_type.Text = "Indigenous Vendor";
                    }
                    else if (vendor_type.ToString() == "2")
                    {
                        lbl_vendor_type.Text = "Foreign Vendors";
                    }
                }
                else
                {
                    lbl_vendor_type.Text = "NA";
                }
                string nature_of_bussiness = ds_user_detail.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString();
                string industry_type = ds_user_detail.Tables[0].Rows[0]["login_Industry_type"].ToString();

                ds = objfield.Get_Tr_Visible_True(vendor_type, nature_of_bussiness, industry_type, "organization_information.aspx");
                if (ds.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                    {
                        string tr_name_true = ds.Tables[0].Rows[i]["tr_table"].ToString();
                        switch (tr_name_true)
                        {
                            case "tr_Vendor_Name":
                                {
                                    tr_Vendor_Name.Visible = true;
                                    break;
                                }
                            case "tr_vendor_type":
                                {
                                    tr_vendor_type.Visible = true;
                                    break;
                                }
                            case "tr_Nature_of_Business":
                                {
                                    tr_Nature_of_Business.Visible = true;
                                    break;
                                }
                            case "tr_Typ_of_Industry":
                                {
                                    tr_Typ_of_Industry.Visible = true;
                                    break;
                                }
                            case "tr_Directors":
                                {
                                    tr_Directors.Visible = false;
                                    break;
                                }
                            case "tr_Date_commencement_business":
                                {
                                    tr_Date_commencement_business.Visible = true;
                                    break;
                                }
                            case "tr_Proprietors":
                                {
                                    tr_Proprietors.Visible = false;
                                    break;
                                }
                            case "tr_Partners":
                                {
                                    tr_Partners.Visible = false;
                                    break;
                                }
                            case "tr_company_firm":
                                {
                                    tr_company_firm.Visible = true;
                                    break;
                                }
                            case "tr_Indian_Representative":
                                {
                                    tr_Indian_Representative.Visible = true;
                                    break;
                                }
                            case "tr_item_manufacture":
                                {
                                    tr_item_manufacture.Visible = false;
                                    break;
                                }
                            case "tr_service_reg_sought":
                                {
                                    tr_service_reg_sought.Visible = false;
                                    break;
                                }
                            default:
                                {
                                    break;
                                }
                        }
                    }
                }

                //
                if (!string.IsNullOrEmpty(ds_user_detail.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString()))
                {
                    var Nature_of_business = ds_user_detail.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString().Split(',');
                    for (int i = 0; i < Nature_of_business.Length; i++)
                    {
                        if (Nature_of_business[i] == "1")
                        {
                            tr_item_manufacture.Visible = true;
                        }
                        if (Nature_of_business[i] == "4")
                        {
                            tr_item_manufacture.Visible = true;
                        }
                        if (Nature_of_business[i] == "2")
                        {
                            tr_service_reg_sought.Visible = true;
                        }
                    }
                }

                if (ds_user_detail.Tables[0].Rows[0]["login_Industry_type"].ToString() == "1" || ds_user_detail.Tables[0].Rows[0]["login_Industry_type"].ToString() == "2" || ds_user_detail.Tables[0].Rows[0]["login_Industry_type"].ToString() == "3")
                {
                    tr_Directors.Visible = true;
                    tr_Proprietors.Visible = false;
                    tr_Partners.Visible = false;
                }
                else if (ds_user_detail.Tables[0].Rows[0]["login_Industry_type"].ToString() == "4")
                {
                    tr_Partners.Visible = true;
                    tr_Directors.Visible = false;
                    tr_Proprietors.Visible = false;

                }
                else if (ds_user_detail.Tables[0].Rows[0]["login_Industry_type"].ToString() == "5")
                {
                    tr_Proprietors.Visible = true;
                    tr_Directors.Visible = false;
                    tr_Partners.Visible = false;
                }
                //
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public void Get_Organization_information(int vendor_id)
    {
        try
        {
            DataSet ds = objadmin.Get_organization_information(vendor_id);
            if (ds.Tables[0].Rows.Count > 0)
            {
                #region Company / Firm Details

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_name_of_directors"].ToString()))
                {
                    lbl_name_of_director.Text = ds.Tables[0].Rows[0]["vendor_name_of_directors"].ToString();
                }
                else
                {
                    lbl_name_of_director.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_date_of_commencement"].ToString()))
                {
                    lbl_date_comm_business.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["vendor_date_of_commencement"].ToString()).ToString("dd/MM/yyyy"); ;
                }
                else
                {
                    lbl_date_comm_business.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Items_of_manufacture"].ToString()))
                {
                    lbl_item_manufacture.Text = ds.Tables[0].Rows[0]["vendor_Items_of_manufacture"].ToString();
                }
                else
                {
                    lbl_item_manufacture.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_service"].ToString()))
                {
                    lbl_service_reg_sought.Text = ds.Tables[0].Rows[0]["vendor_service"].ToString();
                }
                else
                {
                    lbl_service_reg_sought.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_Names_of_Proprietors"].ToString()))
                {
                    lbl_name_Proprietors.Text = ds.Tables[0].Rows[0]["vendor_foreign_Names_of_Proprietors"].ToString();
                }
                else
                {
                    lbl_name_Proprietors.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_Names_of_Partners"].ToString()))
                {
                    lbl_name_Partners.Text = ds.Tables[0].Rows[0]["vendor_foreign_Names_of_Partners"].ToString();
                }
                else
                {
                    lbl_name_Partners.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Company_reg_with_name"].ToString()))
                {
                    lbl_company_firm.Text = ds.Tables[0].Rows[0]["Company_reg_with_name"].ToString();
                }
                else
                {
                    lbl_company_firm.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_Indian_Representative"].ToString()))
                {
                    lbl_Indian_Representative.Text = ds.Tables[0].Rows[0]["vendor_foreign_Indian_Representative"].ToString();
                }
                else
                {
                    lbl_Indian_Representative.Text = "NA";
                }

                #endregion
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public void BindData()
    {
        try
        {
            int vendor_id = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString()));
            DataSet dsFormReceivedDiscrepancies = objuser.GetVenderVerificationDiscrepancies(vendor_id, 1);
            if (dsFormReceivedDiscrepancies.Tables[0].Rows.Count > 0)
            {

                if (dsFormReceivedDiscrepancies.Tables[0].Rows[0]["Disc_ID"].ToString().Trim() == "1")
                {
                    tr_showFormReceivedDiscrepancy.Visible = true;
                    lblFormReceivedDiscrepancy.Text = dsFormReceivedDiscrepancies.Tables[0].Rows[0]["Discrepancy_Desc"].ToString();
                }
            }
            DataSet dsPhysicalCopyDiscrepancy = objuser.GetVenderVerificationDiscrepancies(vendor_id, 2);
            if (dsPhysicalCopyDiscrepancy.Tables[0].Rows.Count > 0)
            {
                //if (dsPhysicalCopyDiscrepancy.Tables[0].Rows[0]["Disc_ID"].ToString().Trim() == "2")
                //{
                //    tr_showPhysicalCopyDiscrepancy.Visible = true;
                //    lblPhysicalCopyDiscrepancy.Text = dsPhysicalCopyDiscrepancy.Tables[0].Rows[0]["Discrepancy_Desc"].ToString();
                //}
            }
            DataSet dsDocumentsVerifiedDiscrepancy = objuser.GetVenderVerificationDiscrepancies(vendor_id, 3);
            if (dsDocumentsVerifiedDiscrepancy.Tables[0].Rows.Count > 0)
            {
                if (dsDocumentsVerifiedDiscrepancy.Tables[0].Rows[0]["Disc_ID"].ToString().Trim() == "3")
                {
                    tr_showDocumentsVerifiedDiscrepancy.Visible = true;
                    lblDocumentsVerifiedDiscrepancy.Text = dsDocumentsVerifiedDiscrepancy.Tables[0].Rows[0]["Discrepancy_Desc"].ToString();
                }
            }
            DataSet dsPoliceVerificationDiscrepancy = objuser.GetVenderVerificationDiscrepancies(vendor_id, 4);
            if (dsPoliceVerificationDiscrepancy.Tables[0].Rows.Count > 0)
            {
                //if (dsPoliceVerificationDiscrepancy.Tables[0].Rows[0]["Disc_ID"].ToString().Trim() == "4")
                //{
                //    tr_showPoliceVerificationDiscrepancy.Visible = true;
                //    lblPoliceVerificationDiscrepancy.Text = dsPoliceVerificationDiscrepancy.Tables[0].Rows[0]["Discrepancy_Desc"].ToString();
                //}
            }
            DataSet dsVendorAuthorizationDiscrepancy = objuser.GetVenderVerificationDiscrepancies(vendor_id, 5);
            if (dsVendorAuthorizationDiscrepancy.Tables[0].Rows.Count > 0)
            {
                if (dsVendorAuthorizationDiscrepancy.Tables[0].Rows[0]["Disc_ID"].ToString().Trim() == "5")
                {
                    tr_showVendorAuthorizationDiscrepancy.Visible = true;
                    lblVendorauthorizationDiscrepancy.Text = dsVendorAuthorizationDiscrepancy.Tables[0].Rows[0]["Discrepancy_Desc"].ToString();
                }
            }


            DataSet dsVerificationStatus = objuser.GetVenderVerificationStatus(vendor_id);
            if (dsVerificationStatus.Tables[0].Rows.Count > 0)
            {
                hfUserEmailID.Value = dsVerificationStatus.Tables[0].Rows[0]["login_user_name"].ToString().Trim();
                if (dsVerificationStatus.Tables[0].Rows[0]["FormSubmitted"].ToString().Trim() == "Y")
                {
                    tr_FormReceived.Visible = false;
                    tr_FormReceivedDiscrepancy.Visible = false;
                    tr_showFormReceivedDiscrepancy.Visible = false;
                }
                else
                {
                    tr_FormReceived.Visible = true;
                    return;
                } 
                fieldset_Factory_Details.Visible = true;
                if (!string.IsNullOrEmpty(dsVerificationStatus.Tables[0].Rows[0]["Appointment_Date"].ToString()))
                {
                    tr_AppointmentDate.Visible = true;
                    lblAppointmentDate.Text = dsVerificationStatus.Tables[0].Rows[0]["Appointment_Date"].ToString();
                }
                else
                {
                    tr_Appointment.Visible = true;
                    return;
                }
                //if (dsVerificationStatus.Tables[0].Rows[0]["Physical_Copy_Received"].ToString().Trim() == "Y")
                //{
                //    tr_showPhysicalCopyDiscrepancy.Visible = false;
                //    tr_StatusPhysicalCopyReceived.Visible = true;
                //    lbl_StatusPhysicalCopyReceived.Text = "Yes";
                //}
                //else
                //{
                //    tr_PhysicalCopy.Visible = true;
                //    return;
                //}
                if (dsVerificationStatus.Tables[0].Rows[0]["Document_Verified"].ToString().Trim() == "Y")
                {
                    tr_showDocumentsVerifiedDiscrepancy.Visible = false;
                    tr_StatusDocumentVerified.Visible = true;
                    lbl_StatusDocumentVerified.Text = "Yes";

                    btn_EditAppointmentDate.Visible = false;
                }
                else
                {
                    tr_DocumentVerified.Visible = true;
                    return;
                }
                //if (dsVerificationStatus.Tables[0].Rows[0]["Police_Verification"].ToString().Trim() == "Y")
                //{
                //    tr_showPoliceVerificationDiscrepancy.Visible = false;
                //    tr_StatusPoliceVerification.Visible = true;
                //    lbl_StatusPoliceVerification.Text = "Yes";
                //}
                //else
                //{
                //    tr_PoliceVerification.Visible = true;
                //    return;
                //}
                if (dsVerificationStatus.Tables[0].Rows[0]["Vendor_Authorization"].ToString().Trim() == "Y")
                {
                    tr_showVendorAuthorizationDiscrepancy.Visible = false;
                    tr_StatusVendorAuthorization.Visible = true;
                    lbl_StatusVendorAuthorization.Text = "Yes";
                    tbl_VendorCode.Visible = true;
                }
                else
                {
                    tr_VendorAuthorization.Visible = true;
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #endregion

    #region Button Click / Text Changed Events

    #region FormReceived

    protected void btnFormReceived_Click(object sender, EventArgs e)
    {
        try
        {
            object[] UpdateData = new object[4];
            UpdateData[0] = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString())); ;
            UpdateData[1] = 1;
            UpdateData[2] = Convert.ToInt32(Session["Admin_id"].ToString());
            UpdateData[3] = Request.ServerVariables["REMOTE_ADDR"];
            string succcess = objuser.UpdateVendorVerificationStatus(UpdateData);
            if (succcess == "1")
            {
                tr_FormReceived.Visible = false;
                fieldset_Factory_Details.Visible = true;
                tr_Appointment.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btnFormReceivedDiscrepancy_Click(object sender, EventArgs e)
    {
        try
        {
            tr_FormReceivedDiscrepancy.Visible = true;
            tr_FormReceived.Visible = false;
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btn_FormReceivedDiscrepancySubmit_Click(object sender, EventArgs e)
    {
        try
        {
            object[] InsertData = new object[5];
            InsertData[0] = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString())); ;
            InsertData[1] = 1;
            InsertData[2] = txt_FormReceivedDiscrepancy.Text.ToString().Trim();
            InsertData[3] = Request.ServerVariables["REMOTE_ADDR"];
            InsertData[4] = Convert.ToInt32(Session["Admin_id"].ToString());
            string succcess = objuser.InsertVendorVerificationDiscrepancy(InsertData);
            if (succcess == "1")
            {
                #region Redirect
                string message = "Form Received Discrepancies sent to the Vendor on its registered email id";
                string url = "";
                if (hf_Renewal_Status.Value.ToString() == "Y")
                {
                    url = "renew_vendor_list.aspx";
                }
                else
                {
                    url = "vendor_list.aspx";
                }
                string script = "window.onload = function(){ alert('";
                script += message;
                script += "');";
                script += "window.location = '";
                script += url;
                script += "'; }";
                ClientScript.RegisterStartupScript(this.GetType(), "Redirect", script, true);
                #endregion

                #region Email Send
                string user_name = hfUserEmailID.Value.ToString();
                string comp_name = lbl_vendor_name.Text.ToString().Trim();
                string body = EmailFormat.Discrepancy_Mail();
                body = body.Replace("@company_name@", comp_name);
                body = body.Replace("@user_name@", user_name);
                body = body.Replace("@Discrepancy@", "Form Received Discrepancy");
                body = body.Replace("@Discrepancy_Desc@", txt_FormReceivedDiscrepancy.Text.ToString().Trim());
                objdal.sendMail(user_name, "srr@mazdock.com", body, "E-Vendor Form Received Discrepancy", "");
                #endregion
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btn_FormReceivedDiscrepancyCancel_Click(object sender, EventArgs e)
    {
        try
        {
            txt_FormReceivedDiscrepancy.Text = "";
            tr_FormReceivedDiscrepancy.Visible = false;
            tr_FormReceived.Visible = true;
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #endregion FormReceived

    #region Appointment

    protected void txtAppointment_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string AppointmentDate = vendor.DateConvertmmddyyyy(txtAppointment.Text.ToString().Trim());
            if (!string.IsNullOrEmpty(AppointmentDate.ToString()))
            {
                DataSet dsAppointmentDate = objuser.GetVendorCountByAppointmentDate(AppointmentDate.ToString().Trim());
                if (dsAppointmentDate.Tables[0].Rows.Count > 0)
                {
                    #region Show Appointment Count
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Show", "alert('You have " + dsAppointmentDate.Tables[0].Rows[0]["Count"] + " appointments scheduled on " + txtAppointment.Text.ToString().Trim() + " .');", true);
                    return;
                    #endregion
                }
            }

        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btnAppointment_Click(object sender, EventArgs e)
    {
        try
        {
            string AppointmentDate = vendor.DateConvertmmddyyyy(txtAppointment.Text.ToString().Trim());
            object[] Data = new object[4];
            Data[0] = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString())); ;
            Data[1] = AppointmentDate.ToString();
            string succcess = objuser.UpdateVendorAppoinmentDate(Data);
            if (succcess == "1")
            {
                #region Redirect
                string message = "Appointment Date sent to the Vendor on its registered email id";
                string url = "";
                if (hf_Renewal_Status.Value.ToString() == "Y")
                {
                    url = "renew_vendor_list.aspx";
                }
                else
                {
                    url = "vendor_list.aspx";
                }
                string script = "window.onload = function(){ alert('";
                script += message;
                script += "');";
                script += "window.location = '";
                script += url;
                script += "'; }";
                ClientScript.RegisterStartupScript(this.GetType(), "Redirect", script, true);
                #endregion

                #region Email Send
                string user_name = hfUserEmailID.Value.ToString();
                string comp_name = lbl_vendor_name.Text.ToString().Trim();
                string body = EmailFormat.Appointment_Mail();
                body = body.Replace("@company_name@", comp_name);
                body = body.Replace("@user_name@", user_name);
                body = body.Replace("@date@", txtAppointment.Text.ToString().Trim());
                objdal.sendMail(user_name, "srr@mazdock.com", body, "E-Vendor Appointment Date for Document Verification", "");
                #endregion

            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #endregion Appointment

    #region Document Verified

    protected void btn_DocumentVerifiedYes_Click(object sender, EventArgs e)
    {
        try
        {
            object[] UpdateData = new object[4];
            UpdateData[0] = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString())); ;
            UpdateData[1] = 3;
            UpdateData[2] = Convert.ToInt32(Session["Admin_id"].ToString());
            UpdateData[3] = Request.ServerVariables["REMOTE_ADDR"];
            string succcess = objuser.UpdateVendorVerificationStatus(UpdateData);
            if (succcess == "1")
            {
                if (hf_Renewal_Status.Value.ToString() == "Y")
                {
                    Response.Redirect("renew_vendor_list.aspx", false);
                }
                else
                {
                    Response.Redirect("vendor_list.aspx", false);
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btn_DocumentVerifiedNo_Click(object sender, EventArgs e)
    {
        try
        {
            tr_DocumentVerifiedDiscrepancy.Visible = true;
            tr_DocumentVerified.Visible = false;
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btn_DocumentsVerifiedDiscrepancySubmit_Click(object sender, EventArgs e)
    {
        try
        {
            object[] InsertData = new object[5];
            InsertData[0] = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString())); ;
            InsertData[1] = 3;
            InsertData[2] = txt_DocumentsVerifiedDiscrepancy.Text.ToString().Trim();
            InsertData[3] = Request.ServerVariables["REMOTE_ADDR"];
            InsertData[4] = Convert.ToInt32(Session["Admin_id"].ToString());
            string succcess = objuser.InsertVendorVerificationDiscrepancy(InsertData);
            if (succcess == "1")
            {
                #region Redirect
                string message = "Documents Verified Discrepancies sent to the Vendor on its registered email id";
                string url = "";
                if (hf_Renewal_Status.Value.ToString() == "Y")
                {
                    url = "renew_vendor_list.aspx";
                }
                else
                {
                    url = "vendor_list.aspx";
                }
                string script = "window.onload = function(){ alert('";
                script += message;
                script += "');";
                script += "window.location = '";
                script += url;
                script += "'; }";
                ClientScript.RegisterStartupScript(this.GetType(), "Redirect", script, true);
                #endregion

                #region Email Send
                string user_name = hfUserEmailID.Value.ToString();
                string comp_name = lbl_vendor_name.Text.ToString().Trim();
                string body = EmailFormat.Discrepancy_Mail();
                body = body.Replace("@company_name@", comp_name);
                body = body.Replace("@user_name@", user_name);
                body = body.Replace("@Discrepancy@", "Document Verification Discrepancy");
                body = body.Replace("@Discrepancy_Desc@", txt_DocumentsVerifiedDiscrepancy.Text.ToString().Trim());
                objdal.sendMail(user_name, "srr@mazdock.com", body, "E-Vendor Document Verification Discrepancy", ""); 
                #endregion

            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btn_DocumentsVerifiedDiscrepancyCancel_Click(object sender, EventArgs e)
    {
        try
        {
            tr_DocumentVerifiedDiscrepancy.Visible = false;
            txt_DocumentsVerifiedDiscrepancy.Text = "";
            tr_DocumentVerified.Visible = true;
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #endregion Document Verified

    #region Vendor authorization

    protected void btn_VendorauthorizationYes_Click(object sender, EventArgs e)
    {
        try
        {
            object[] UpdateData = new object[4];
            UpdateData[0] = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString())); ;
            UpdateData[1] = 5;
            UpdateData[2] = Convert.ToInt32(Session["Admin_id"].ToString());
            UpdateData[3] = Request.ServerVariables["REMOTE_ADDR"];
            string succcess = objuser.UpdateVendorVerificationStatus(UpdateData);
            if (succcess == "1")
            {
                if (hf_Renewal_Status.Value.ToString() == "Y")
                {
                    Response.Redirect("renew_vendor_list.aspx", false);
                }
                else
                {
                    Response.Redirect("vendor_list.aspx", false);
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btn_VendorauthorizationNo_Click(object sender, EventArgs e)
    {
        try
        {
            tr_VendorauthorizationDiscrepancy.Visible = true;
            tr_VendorAuthorization.Visible = false;
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btn_VendorauthorizationDiscrepancySubmit_Click(object sender, EventArgs e)
    {
        try
        {
            object[] InsertData = new object[5];
            InsertData[0] = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString())); ;
            InsertData[1] = 5;
            InsertData[2] = txt_VendorauthorizationDiscrepancy.Text.ToString().Trim();
            InsertData[3] = Request.ServerVariables["REMOTE_ADDR"];
            InsertData[4] = Convert.ToInt32(Session["Admin_id"].ToString());
            string succcess = objuser.InsertVendorVerificationDiscrepancy(InsertData);
            if (succcess == "1")
            {
                #region Redirect
                string message = "Vendor Authorization Discrepancies sent to the Vendor on its registered email id";
                string url = "";
                if (hf_Renewal_Status.Value.ToString() == "Y")
                {
                    url = "renew_vendor_list.aspx";
                }
                else
                {
                    url = "vendor_list.aspx";
                }
                string script = "window.onload = function(){ alert('";
                script += message;
                script += "');";
                script += "window.location = '";
                script += url;
                script += "'; }";
                ClientScript.RegisterStartupScript(this.GetType(), "Redirect", script, true);
                #endregion

                #region Email Send
                string user_name = hfUserEmailID.Value.ToString();
                string comp_name = lbl_vendor_name.Text.ToString().Trim();
                string body = EmailFormat.Discrepancy_Mail();
                body = body.Replace("@company_name@", comp_name);
                body = body.Replace("@user_name@", user_name);
                body = body.Replace("@Discrepancy@", "Vendor Authorization Discrepancy");
                body = body.Replace("@Discrepancy_Desc@", txt_VendorauthorizationDiscrepancy.Text.ToString().Trim());
                objdal.sendMail(user_name, "srr@mazdock.com", body, "E-Vendor Vendor Authorization Discrepancy", "");
                #endregion

            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btn_VendorauthorizationDiscrepancyCancel_Click(object sender, EventArgs e)
    {
        try
        {
            tr_VendorauthorizationDiscrepancy.Visible = false;
            txt_VendorauthorizationDiscrepancy.Text = "";
            tr_VendorAuthorization.Visible = true;
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #endregion Vendor authorization

    protected void btnVendorCode_Click(object sender, EventArgs e)
    {
        try
        {
            int vendor_id = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString()));
            Response.Redirect("Vendor_Code.aspx?id=" + vendor.Encode(vendor_id.ToString()), false);
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #endregion

    #region Check SQL Injection Function

    private void Check_SQL_Injection()
    {
        try
        {
            string query_str = Request.QueryString.ToString();
            bool sts = vendor.IsQueryStringSecure(query_str);
            if (sts == false)
            {
                Response.Redirect("../Error.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #endregion


    protected void btn_EditAppointmentDate_Click(object sender, EventArgs e)
    {
        try
        {
            tr_Appointment.Visible = true;
            btn_Cancel.Visible = true;
            btn_EditAppointmentDate.Visible = false;
            tr_AppointmentDate.Visible = false;

            tr_DocumentVerified.Visible = false;


        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_Cancel_Click(object sender, EventArgs e)
    {
        try
        {
            btn_Cancel.Visible = false;
            btn_EditAppointmentDate.Visible = true;
            tr_Appointment.Visible = false;
            tr_AppointmentDate.Visible = true;
            tr_DocumentVerified.Visible = true;
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

}