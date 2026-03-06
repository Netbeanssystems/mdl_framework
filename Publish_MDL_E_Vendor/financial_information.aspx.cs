using DataProvider;
using MdlVendor;
using ServiceProvider;
using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using System.Web.Configuration;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class financial_information : VendorPortalUserSession
{
    IUserModel objuser = new UserModel();
    ILegalInforamationModel objlegal = new LegalInforamationModel();
    IFinancialInformation objfinance = new FinancialInformationModel();
    IFieldLevelDifferenciation objfield = new FieldLevelDifferenciation();
    ITransactionLog objtransaction = new TransactionLogModel();
    IVendorDocuments objVendor = new Vendor_Documents();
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
                SetInitialRow();
                Check_SQL_Injection();
                if (Session["login_vendor_id"].ToString() != null)
                { 

                    Get_Visible_Status();
                    Label lbl_vendor_code = (Label)header.FindControl("lbl_vendor_code");
                    Label lbl_vendor_name = (Label)header.FindControl("lbl_vendor_name");
                    objlegal.GetBankAccountType(ddl_type_of_account);
                    Get_Finanacial_Info();
                 
                    int id = Convert.ToInt32(Session["login_vendor_id"].ToString());
                    DataSet ds = objuser.Get_userdetails_after_login(id);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        //NEW
                        if (ds.Tables[0].Rows[0]["FormSubmitted"].ToString() == "Y" && ds.Tables[0].Rows[0]["Discrepancy_Status"].ToString() != "Y")
                        {
                            EnableField();
                        }
                        //
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_code"].ToString()))
                        {
                            lbl_vendor_code.Text = ds.Tables[0].Rows[0]["vendor_code"].ToString();
                        }
                        else
                        {
                            lbl_vendor_code.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString()))
                        {
                            lbl_vendor_name.Text = ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                        }
                        else
                        {
                            lbl_vendor_name.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["MSME_category"].ToString()))
                        {
                            hfMSME_category.Value = ds.Tables[0].Rows[0]["MSME_category"].ToString();
                        }
                        else
                        {
                            hfMSME_category.Value = "0";
                        }
                    }


                }
                else
                {
                    Response.Redirect("index.aspx", false);
                }


            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public void Get_Finanacial_Info()
    {
        try
        {
            if (Session["login_vendor_id"].ToString() != null)
            {
                DataSet ds = objfinance.GetFinancialInformation(Convert.ToInt32(Session["login_vendor_id"].ToString()));
                #region
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_pan_no1"].ToString()))
                    {
                        // txt_pan_no.text = ds.tables[0].rows[0]["vendor_reg_pan_no1"].tostring();

                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_pan_no1"].ToString()))
                        {
                            string pan = ds.Tables[0].Rows[0]["vendor_Reg_pan_no1"].ToString();

                            if (!string.IsNullOrEmpty(pan))
                            {
                                // Store full PAN in session only
                                Session["login_vendor_pan"] = pan;

                                // Show masked PAN
                                txt_pan_no.Text = MaskPAN(pan);
                               // lbl_pan.value = MaskPAN(pan);
                               // lbl_pan.value = MaskPAN(pan);
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_VAT"].ToString()))
                    {
                        txt_vat.Text = ds.Tables[0].Rows[0]["vendor_Reg_VAT"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_CST"].ToString()))
                    {
                        txt_cst.Text = ds.Tables[0].Rows[0]["vendor_Reg_CST"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Excise"].ToString()))
                    {
                        txt_Excise.Text = ds.Tables[0].Rows[0]["vendor_Reg_Excise"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Service_Tax"].ToString()))
                    {
                        txt_Service_Tax.Text = ds.Tables[0].Rows[0]["vendor_Reg_Service_Tax"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_name"].ToString()))
                    {
                        txt_Bank_Name.Text = ds.Tables[0].Rows[0]["vendor_bank_name"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_address"].ToString()))
                    {
                        txt_bank_address.Text = ds.Tables[0].Rows[0]["vendor_bank_address"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_Type_of_Account"].ToString()))
                    {
                        //ddl_type_of_account.SelectedValue = ds.Tables[0].Rows[0]["vendor_bank_Type_of_Account"].ToString();
                        ddl_type_of_account.Items.FindByValue(ds.Tables[0].Rows[0]["vendor_bank_Type_of_Account"].ToString().Trim()).Selected = true;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_MICR_code"].ToString()))
                    {
                        txt_micr_no.Text = ds.Tables[0].Rows[0]["vendor_bank_MICR_code"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_NEFT_no"].ToString()))
                    {
                        txt_NEFT_no.Text = ds.Tables[0].Rows[0]["vendor_bank_NEFT_no"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_branch"].ToString()))
                    {
                        txt_branch.Text = ds.Tables[0].Rows[0]["vendor_bank_branch"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_ph_no1"].ToString()))
                    {
                        txt_bank_ph_no.Text = ds.Tables[0].Rows[0]["vendor_bank_ph_no1"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_AC_no"].ToString()))
                    {
                        txt_ac_number.Text = ds.Tables[0].Rows[0]["vendor_bank_AC_no"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_RTGS_no"].ToString()))
                    {
                        txt_RTGS_no.Text = ds.Tables[0].Rows[0]["vendor_bank_RTGS_no"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_IFS_no"].ToString()))
                    {
                        txt_IFS_no.Text = ds.Tables[0].Rows[0]["vendor_bank_IFS_no"].ToString();
                    }
                 
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_annual_first_year_inr"].ToString()))
                    {
                        txt_turnover_1.Text = ds.Tables[0].Rows[0]["vendor_annual_first_year_inr"].ToString();
                    }
                  
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_annual_second_year_inr"].ToString()))
                    {
                        txt_turnover_2.Text = ds.Tables[0].Rows[0]["vendor_annual_second_year_inr"].ToString();
                    }
                   
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_annual_third_year_inr"].ToString()))
                    {
                        txt_turnover_3.Text = ds.Tables[0].Rows[0]["vendor_annual_third_year_inr"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_digital_sign_pkd_login"].ToString()))
                    {
                        txt_PKI_Based_Login.Text = ds.Tables[0].Rows[0]["vendor_digital_sign_pkd_login"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_digital_sign_serial_no"].ToString()))
                    {
                        txt_DC_serial_no.Text = ds.Tables[0].Rows[0]["vendor_digital_sign_serial_no"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_digital_sign_pki_sign"].ToString()))
                    {
                        lbl_sign.Text = ds.Tables[0].Rows[0]["vendor_digital_sign_pki_sign"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_Reg_PaidUP"].ToString()))
                    {
                        txt_Paid_UP.Text = ds.Tables[0].Rows[0]["vendor_foreign_Reg_PaidUP"].ToString();
                    }
                 
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_annual_first_year_US"].ToString()))
                    {
                        txt_last2_turnover_1.Text = ds.Tables[0].Rows[0]["vendor_foreign_annual_first_year_US"].ToString();
                    }
                
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_annual_second_year_US"].ToString()))
                    {
                        txt_last2_turnover_2.Text = ds.Tables[0].Rows[0]["vendor_foreign_annual_second_year_US"].ToString();
                    }
              
               
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_annual_third_year_US"].ToString()))
                    {
                        txt_last2_turnover_3.Text = ds.Tables[0].Rows[0]["vendor_foreign_annual_third_year_US"].ToString();
                    }
                    //NEW
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["GST_Number1"].ToString()))
                    {
                       // txt_GST_Number.Text = ds.Tables[0].Rows[0]["GST_Number1"].ToString();
                       // new code for GST masking
                        string gst = ds.Tables[0].Rows[0]["GST_Number1"].ToString();

                        if (!string.IsNullOrEmpty(gst))
                        {
                            Session["login_vendor_gst"] = gst;
                            txt_GST_Number.Text = MaskGST(gst);
                        }
                    }
                    if (ds.Tables[0].Rows[0]["Vendor_Loss_Incurred_Last_Three_Year_Status"].ToString() == "Y")
                    {
                        chk_LossesIncurred.Checked = true;
                        td_Clarification.Style.Add("display", "inline");
                        txt_losses_incurred.Text = ds.Tables[0].Rows[0]["Vendor_Loss_Clarification"].ToString();
                    }
                    else
                    {
                        rfv_txt_losses_incurred.Enabled = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Gross_Fixed_Asset"].ToString()))
                    {
                        txt_gross_block.Text = ds.Tables[0].Rows[0]["Gross_Fixed_Asset"].ToString();
                    }

                    if (hfFormSubmitted.Value=="Y")
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_annual_first_year"].ToString()))
                        {
                            txt_year_1.Text = ds.Tables[0].Rows[0]["vendor_annual_first_year"].ToString();
                        }

                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_annual_second_year"].ToString()))
                        {
                            txt_year_2.Text = ds.Tables[0].Rows[0]["vendor_annual_second_year"].ToString();
                        }

                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_annual_third_year"].ToString()))
                        {
                            txt_year_3.Text = ds.Tables[0].Rows[0]["vendor_annual_third_year"].ToString();
                        }

                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_annual_first_year"].ToString()))
                        {
                            txt_last2_year_1.Text = ds.Tables[0].Rows[0]["vendor_foreign_annual_first_year"].ToString();
                        }

                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_annual_second_year"].ToString()))
                        {
                            txt_last2_year_2.Text = ds.Tables[0].Rows[0]["vendor_foreign_annual_second_year"].ToString();
                        }

                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_annual_third_year"].ToString()))
                        {
                            txt_last2_year_3.Text = ds.Tables[0].Rows[0]["vendor_foreign_annual_third_year"].ToString();
                        }

                    }

                }
                #endregion

                #region Vendor Product
                if (ds.Tables[1].Rows.Count > 0)
                {
                    Gv_Vendor_Products.DataSource = ds.Tables[1];
                    Gv_Vendor_Products.DataBind();

                    ViewState["CurrentTable"] = ds.Tables[1];
                    SetPreviousData();
                }
                #endregion
            }
            else
            {
                Response.Redirect("index.aspx", false);
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            string photo = "";
            object[] InsertData = new object[38];
            if (Session["login_vendor_id"].ToString() != null)
            {
                InsertData[0] = Session["login_vendor_id"].ToString();
                if (!string.IsNullOrEmpty(txt_Paid_UP.Text.ToString()))
                {
                    InsertData[1] = Server.HtmlEncode(txt_Paid_UP.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[1] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_pan_no.Text.ToString()))
                {
                    // InsertData[2] = Server.HtmlEncode(txt_pan_no.Text).Replace("'", "''");
                    //InsertData[2] = CryptoHelper.Encrypt(Server.HtmlEncode(txt_pan_no.Text));

                    // new  logic
                    string submittedPan = txt_pan_no.Text.Trim();
                    string originalPan = Session["login_vendor_pan"]?.ToString();

                    if (!string.IsNullOrEmpty(submittedPan))
                    {
                        if (!string.IsNullOrEmpty(originalPan) &&
                            submittedPan == MaskPAN(originalPan))
                        {
                            // User did NOT change PAN
                            InsertData[2] = originalPan;
                        }
                        else
                        {
                            // User entered new PAN
                            InsertData[2] = submittedPan.ToUpper();
                        }
                    }
                    else
                    {
                        InsertData[2] = DBNull.Value;
                    }
                }
                else
                {
                    InsertData[2] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_vat.Text.ToString()))
                {
                    InsertData[3] = Server.HtmlEncode(txt_vat.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[3] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_cst.Text.ToString()))
                {
                    InsertData[4] = Server.HtmlEncode(txt_cst.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[4] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_Excise.Text.ToString()))
                {
                    InsertData[5] = Server.HtmlEncode(txt_Excise.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[5] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_Service_Tax.Text.ToString()))
                {
                    InsertData[6] = Server.HtmlEncode(txt_Service_Tax.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[6] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_Bank_Name.Text.ToString()))
                {
                    InsertData[7] = Server.HtmlEncode(txt_Bank_Name.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[7] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_branch.Text.ToString()))
                {
                    InsertData[8] = Server.HtmlEncode(txt_branch.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[8] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_bank_address.Text.ToString()))
                {
                    InsertData[9] = Server.HtmlEncode(txt_bank_address.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[9] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_bank_ph_no.Text.ToString()))
                {
                    InsertData[10] = Server.HtmlEncode(txt_bank_ph_no.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[10] = DBNull.Value;
                }
                if (ddl_type_of_account.SelectedValue.ToString() != "0")
                {
                    InsertData[11] = ddl_type_of_account.SelectedValue;
                }
                else
                {
                    InsertData[11] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_ac_number.Text.ToString()))
                {
                    InsertData[12] = Server.HtmlEncode(txt_ac_number.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[12] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_micr_no.Text.ToString()))
                {
                    InsertData[13] = Server.HtmlEncode(txt_micr_no.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[13] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_RTGS_no.Text.ToString()))
                {
                    InsertData[14] = Server.HtmlEncode(txt_RTGS_no.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[14] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_NEFT_no.Text.ToString()))
                {
                    InsertData[15] = Server.HtmlEncode(txt_NEFT_no.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[15] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_IFS_no.Text.ToString()))
                {
                    InsertData[16] = Server.HtmlEncode(txt_IFS_no.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[16] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_year_1.Text.ToString()))
                {
                    InsertData[17] = Server.HtmlEncode(txt_year_1.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[17] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_turnover_1.Text.ToString()))
                {
                    InsertData[18] = Server.HtmlEncode(txt_turnover_1.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[18] = 0;
                }
                if (!string.IsNullOrEmpty(txt_year_2.Text.ToString()))
                {
                    InsertData[19] = Server.HtmlEncode(txt_year_2.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[19] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_turnover_2.Text.ToString()))
                {
                    InsertData[20] = Server.HtmlEncode(txt_turnover_2.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[20] = 0;
                }
                if (!string.IsNullOrEmpty(txt_year_3.Text.ToString()))
                {
                    InsertData[21] = Server.HtmlEncode(txt_year_3.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[21] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_turnover_3.Text.ToString()))
                {
                    InsertData[22] = Server.HtmlEncode(txt_turnover_3.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[22] = 0;
                }
                if (!string.IsNullOrEmpty(txt_last2_year_1.Text.ToString()))
                {
                    InsertData[23] = Server.HtmlEncode(txt_last2_year_1.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[23] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_last2_turnover_1.Text.ToString()))
                {
                    InsertData[24] = Server.HtmlEncode(txt_last2_turnover_1.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[24] = 0;
                }
                if (!string.IsNullOrEmpty(txt_last2_year_2.Text.ToString()))
                {
                    InsertData[25] = Server.HtmlEncode(txt_last2_year_2.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[25] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_last2_turnover_2.Text.ToString()))
                {
                    InsertData[26] = Server.HtmlEncode(txt_last2_turnover_2.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[26] = 0;
                }

                if (!string.IsNullOrEmpty(txt_PKI_Based_Login.Text.ToString()))
                {
                    InsertData[27] = Server.HtmlEncode(txt_PKI_Based_Login.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[27] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_DC_serial_no.Text.ToString()))
                {
                    InsertData[28] = Server.HtmlEncode(txt_DC_serial_no.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[28] = DBNull.Value;
                }
                photo = Upload_file();
                if (!string.IsNullOrEmpty(photo.ToString()))
                {
                    if (photo.ToString() == "2")
                    {
                        lbl_msg.Text = MessageModel.File_Size;
                        return;
                    }
                    if (photo.ToString() == "3")
                    {
                        lbl_msg.Text = MessageModel.Invalid_file;
                        return;
                    }
                    else
                    {
                        lbl_msg.Text = "";
                        InsertData[29] = photo.ToString();
                    }
                }
                else
                {
                    InsertData[29] = lbl_sign.Text;
                }


                #region Vendor Product
                HttpFileCollection Dhfc = Request.Files;
                Random objrandomDynamic = new Random();

                string Vendor_Product_XMLDynamic = "<ROOT>";
                for (int Index = 0; Index < Gv_Vendor_Products.Rows.Count; Index++)
                {

                    Label lbl_Product_Id = (Label)Gv_Vendor_Products.Rows[Index].FindControl("lbl_Product_Id");
                    Label lbl_login_vendor_id = (Label)Gv_Vendor_Products.Rows[Index].FindControl("lbl_login_vendor_id");
                    TextBox txt_Product_SAC_Number = (TextBox)Gv_Vendor_Products.Rows[Index].FindControl("txt_Product_SAC_Number");
                    TextBox txt_Product_HSN = (TextBox)Gv_Vendor_Products.Rows[Index].FindControl("txt_Product_HSN");
                    if (!string.IsNullOrEmpty(txt_Product_SAC_Number.Text.ToString()) && !string.IsNullOrEmpty(txt_Product_HSN.Text.ToString()))
                    {

                        if (!string.IsNullOrEmpty(lbl_Product_Id.Text.ToString()))
                        {
                            //Vendor_Product_XMLDynamic += "<Vendor_Product Product_Id='" + lbl_Product_Id.Text + "' Product_SAC_Number='" + RemoveSpecialChars(txt_Product_SAC_Number.Text.Replace("'", "")).Trim() + "' Product_HSN='" + RemoveSpecialChars(txt_Product_HSN.Text.Replace("'", "")).Trim() + "'></Vendor_Product>";

                            Vendor_Product_XMLDynamic += "<Vendor_Product Product_Id='" + lbl_Product_Id.Text + "' Product_SAC_Number='" + RemoveSpecialChars(txt_Product_SAC_Number.Text.Replace("'", "")).Trim() + "' Product_HSN='" + RemoveSpecialChars(txt_Product_HSN.Text.Replace("'", "")).Trim() + "' Product_Type='N'></Vendor_Product>";
                        }
                        else
                        {
                            Vendor_Product_XMLDynamic += "<Vendor_Product Product_SAC_Number='" + RemoveSpecialChars(txt_Product_SAC_Number.Text.Replace("'", "")).Trim() + "' Product_HSN='" + RemoveSpecialChars(txt_Product_HSN.Text.Replace("'", "")).Trim() + "' Product_Type='N'></Vendor_Product>";
                        }
                    }
                    else
                    {
                        // lbl_msg.Text = "";
                    }
                }
                Vendor_Product_XMLDynamic += "</ROOT>";

                #endregion  

                if (!string.IsNullOrEmpty(Vendor_Product_XMLDynamic))
                {
                    InsertData[30] = Vendor_Product_XMLDynamic.Replace("&", "and");
                }
                else
                {
                    InsertData[30] = "";
                }

                InsertData[31] = IpAddress();

                //NEW
                if (chk_LossesIncurred.Checked)
                {
                    InsertData[32] = "Y";
                    InsertData[33] = txt_losses_incurred.Text.ToString();
                }
                else
                {
                    InsertData[32] = "N";
                    InsertData[33] = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(txt_gross_block.Text))
                {
                    InsertData[34] = txt_gross_block.Text.ToString();
                }
                else
                {
                    InsertData[34] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_GST_Number.Text))
                {
                    //  InsertData[35] = txt_GST_Number.Text.ToString();
                    //InsertData[35] = CryptoHelper.Encrypt(txt_GST_Number.Text);

                    string submittedGst = txt_GST_Number.Text.Trim();
                    string originalGst = Session["login_vendor_gst"]?.ToString();

                    if (!string.IsNullOrEmpty(submittedGst))
                    {
                        if (!string.IsNullOrEmpty(originalGst) &&
                            submittedGst == MaskGST(originalGst))
                        {
                            // User did NOT change GST
                            InsertData[35] = originalGst;
                        }
                        else
                        {
                            // User entered new GST
                            InsertData[35] = submittedGst.ToUpper();
                        }
                    }
                    else
                    {
                        InsertData[35] = DBNull.Value;
                    }
                }
                else
                {
                    InsertData[35] = DBNull.Value;
                }

                //
                if (!string.IsNullOrEmpty(txt_last2_year_3.Text.ToString()))
                {
                    InsertData[36] = Server.HtmlEncode(txt_last2_year_3.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[36] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_last2_turnover_3.Text.ToString()))
                {
                    InsertData[37] = Server.HtmlEncode(txt_last2_turnover_3.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[37] = 0;
                }
                //

                string msg = objfinance.Update_Financial_Information(InsertData);
                if (Convert.ToInt32(msg) > 0)
                {
                    error.Visible = false;
                    success.Visible = true;
                    lbl_success.Text = MessageModel.information_updated_next;
                    #region TransactionLog
                    object[] transaction = new object[10];
                    transaction[0] = "dbo.tbl_vendor_Financial_info";
                    transaction[1] = msg;
                    transaction[2] = "Update";
                    transaction[3] = DateTime.Now.ToString();
                    transaction[4] = Session["login_vendor_id"].ToString();
                    transaction[5] = IpAddress();
                    string log = objtransaction.Insert_transaction_log(transaction);


                    #endregion

                    #region Update_Reg_status

                    object[] Update = new object[2];
                    Update[0] = Session["login_vendor_id"].ToString();
                    string msg1 = objuser.Update_vendor_Reg_Status(Update);
                    IsFormCompleted();

                    #endregion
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

    private string Upload_file()
    {
        try
        {
            DataSet ds = new DataSet();
            string file = "";
            string fpath = "";
            string msg = "";
            int Id = Convert.ToInt32(Session["login_vendor_id"].ToString());
            ds = objfield.Get_file_extenstion();
            file = FileUpload_PKI_Signature.PostedFile.FileName;
            if (FileUpload_PKI_Signature.PostedFile.ContentLength < 4194304)
            {
                file = Path.GetFileName(file);
                if (!file.Equals(""))
                {
                    string filename = Path.GetFileNameWithoutExtension(file);
                    string extenssion = System.IO.Path.GetExtension(file);
                    extenssion = extenssion.Trim('.');
                    ds.Tables[0].DefaultView.RowFilter = "Fie_exet_type='" + extenssion.ToLower() + "'";
                    if (ds.Tables[0].DefaultView.Count > 0)
                    {
                        DateTime dt = DateTime.Now;
                        string fname = filename + "_" + dt.ToString().Replace("/", "");
                        fname = fname.ToString().Replace(":", "");
                        fname = fname.ToString().Replace(" ", "");
                        file = Id + "_" + fname + "_" + extenssion + "." + extenssion;
                        string s_path = Server.MapPath("~/writereaddata") + "\\";
                        fpath = s_path + file;
                        FileUpload_PKI_Signature.PostedFile.SaveAs(fpath);
                        lbl_sign.Text = file;
                        return file;
                    }
                    else
                    {
                        return msg = "3";
                    }
                }
            }
            else
            {
                return msg = "2";
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
        return "";
    }

    public void Get_Visible_Status()
    {
        try
        {
            DataSet ds = new DataSet();
            if (Session["login_vendor_id"].ToString() != null)
            {
                int id = Convert.ToInt32(Session["login_vendor_id"].ToString());
                DataSet ds_userdetail = objuser.Get_userdetails_after_login(id);
                if (ds_userdetail.Tables[0].Rows.Count > 0)
                {
                    string nature_of_bussiness = ds_userdetail.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString();
                    string vendor_type = ds_userdetail.Tables[0].Rows[0]["login_vendor_type"].ToString();
                    if (vendor_type == "2")
                    {
                        lbl_finance.Text = "2";
                        lbl_original.Text = "3";
                        legal.Visible = false;

                        gst_span.Visible = false;
                        rfv_txt_GST_Number.Enabled = false;

                        tr_GST.Visible = false;
                        Gv_Vendor_Products.Visible = false;
                        tr_new_product.Visible = false;
                    }
                    else
                    {
                        legal.Visible = true;
                    }
                    //NEW
                    if (ds_userdetail.Tables[0].Rows[0]["Vendor_DPSU_Status"].ToString() == "Y")
                    {
                        legal.Visible = false;
                        lbl_finance.Text = "2";
                        lbl_original.Text = "3";
                    }
                    //tr_gross_block
                    if (ds_userdetail.Tables[0].Rows[0]["MSME_Status"].ToString() == "Y")
                    {
                        tr_gross_block.Visible = true;
                    }
                    else
                    {
                        tr_gross_block.Visible = false;
                    }

                    //

                    #region 

                    string industry_type = ds_userdetail.Tables[0].Rows[0]["login_Industry_type"].ToString();
                    string tr_page = "financial_information.aspx";
                    ds = objfield.Get_Tr_Visible_True(vendor_type, nature_of_bussiness, industry_type, tr_page);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                        {
                            string tr_name_true = ds.Tables[0].Rows[i]["tr_table"].ToString();
                            switch (tr_name_true)
                            {
                                case "fieldset_Registration_Details":
                                    {
                                        fieldset_Registration_Details.Visible = true;
                                        break;
                                    }
                                case "tr_Bank_Name":
                                    {
                                        tr_Bank_Name.Visible = true;
                                        break;
                                    }
                                case "tr_Bank_Branch":
                                    {
                                        tr_Bank_Branch.Visible = true;
                                        break;
                                    }
                                case "tr_Bank_address":
                                    {
                                        tr_Bank_address.Visible = true;
                                        break;
                                    }
                                case "tr_Bank_phoneno":
                                    {
                                        tr_Bank_phoneno.Visible = true;
                                        break;
                                    }
                                case "fieldset_Bank_Details":
                                    {
                                        fieldset_Bank_Details.Visible = true;
                                        break;
                                    }
                                case "tr_Bank_type_account":
                                    {
                                        tr_Bank_type_account.Visible = true;

                                        break;
                                    }
                                case "tr_Bank_type_ac_account":
                                    {
                                        tr_Bank_type_ac_account.Visible = true;
                                        break;
                                    }
                                case "tr_Bank_micr_code":
                                    {
                                        tr_Bank_micr_code.Visible = true;
                                        break;
                                    }
                                case "tr_Bank_rtgs_no":
                                    {
                                        tr_Bank_rtgs_no.Visible = true;
                                        break;
                                    }
                                case "tr_Bank_neft_no":
                                    {
                                        tr_Bank_neft_no.Visible = true;
                                        break;
                                    }
                                case "tr_Bank_IFS_no":
                                    {
                                        tr_Bank_IFS_no.Visible = true;
                                        break;
                                    }
                                case "fieldsetlast3year":
                                    {
                                        fieldsetlast3year.Visible = true;
                                        break;
                                    }
                                case "tr_Bank_txt_year_1":
                                    {
                                        tr_Bank_txt_year_1.Visible = true;
                                        break;
                                    }
                                case "tr_Bank_txt_year_2":
                                    {
                                        tr_Bank_txt_year_2.Visible = true;
                                        break;
                                    }
                                case "tr_Bank_txt_year_3":
                                    {
                                        tr_Bank_txt_year_3.Visible = true;
                                        break;
                                    }
                                case "fieldsetlast2year":
                                    {
                                        le_turnover.InnerText = "Last 3 years Annual turnover";
                                        //fieldsetlast2year.Visible = true;
                                        tr_Bank_last2_year_1.Visible = true;
                                        tr_Bank_last2_year_2.Visible = true;
                                        tr_Bank_last2_year_3.Visible = true;

                                        break;
                                    }
                                case "tr_Bank_last2_year_1":
                                    {
                                        tr_Bank_last2_year_1.Visible = true;
                                        break;
                                    }
                                case "tr_Bank_last2_year_2":
                                    {
                                        tr_Bank_last2_year_2.Visible = true;
                                        break;
                                    }
                                case "fieldset_Digital_Sign_Details":
                                    {
                                        fieldset_Digital_Sign_Details.Visible = true;
                                        break;
                                    }
                                case "tr_PKI_Based_Login":
                                    {
                                        tr_PKI_Based_Login.Visible = true;
                                        break;
                                    }
                                case "tr_deg_cert":
                                    {
                                        tr_deg_cert.Visible = true;
                                        break;
                                    }
                                case "tr_paid_up":
                                    {
                                        tr_paid_up.Visible = true;
                                        break;
                                    }
                                case "tr_pan_no":
                                    {
                                        tr_pan_no.Visible = true;
                                        break;
                                    }
                                case "tr_vat":
                                    {
                                        //tr_vat.Visible = true;
                                        tr_vat.Visible = false;
                                        break;
                                    }
                                case "tr_cst":
                                    {
                                        //tr_cst.Visible = true;
                                        tr_cst.Visible = false;
                                        break;
                                    }
                                case "tr_Excise":
                                    {
                                        //tr_Excise.Visible = true;
                                        tr_Excise.Visible = false;
                                        break;
                                    }
                                case "tr_service_tax":
                                    {
                                        //tr_service_tax.Visible = true;
                                        tr_service_tax.Visible = false;
                                        break;
                                    }
                                default:
                                    {
                                        break;
                                    }
                            }
                        }
                    }
                    #endregion

                    if (vendor_type == "1")
                    {
                        string Manufactureflag = "0";
                        string Dealerflag = "0";
                        string ServiceSoughtflag = "0";
                        var Nature_of_business = ds_userdetail.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString().Split(',');
                        for (int i = 0; i < Nature_of_business.Length; i++)
                        {
                            if (Nature_of_business[i] == "1")
                            {
                                Manufactureflag = "1";
                                hfManufacture.Value = Manufactureflag;

                            }
                            if (Nature_of_business[i] == "4")
                            {
                                Dealerflag = "1";
                            }
                            if (Nature_of_business[i] == "2")
                            {
                                ServiceSoughtflag = "1";
                                hfServiceProvider.Value = ServiceSoughtflag;
                            }
                        }
                        //if (Manufactureflag == "1" || Dealerflag == "1")
                        //{
                        //    tr_vat.Visible = true;
                        //}
                        //else
                        //{
                        //    tr_vat.Visible = false;
                        //}
                    }
                    string Vendor_DPSU_Status = ds_userdetail.Tables[0].Rows[0]["Vendor_DPSU_Status"].ToString();
                    string FormSubmitted = ds_userdetail.Tables[0].Rows[0]["FormSubmitted"].ToString();

                    hfFormSubmitted.Value= ds_userdetail.Tables[0].Rows[0]["FormSubmitted"].ToString();
                    SetAnnualturnover(Vendor_DPSU_Status, FormSubmitted, vendor_type);
                }
            }
            else
            {
                Response.Redirect("index.aspx", false);
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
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

    //new Vendor Product

    private void SetInitialRow()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Product_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("login_vendor_id", typeof(string)));
            dt.Columns.Add(new DataColumn("Product_HSN", typeof(string)));
            dt.Columns.Add(new DataColumn("Product_SAC_Number", typeof(string)));

            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["Product_Id"] = string.Empty;
            dr["login_vendor_id"] = string.Empty;
            dr["Product_HSN"] = string.Empty;
            dr["Product_SAC_Number"] = string.Empty;


            dt.Rows.Add(dr);
            //Store the DataTable in ViewState for future reference 
            ViewState["CurrentTable"] = dt;
            //Bind the Gridview 
            Gv_Vendor_Products.DataSource = dt;
            Gv_Vendor_Products.DataBind();

        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void IbtnRemove_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string[] index = ((ImageButton)sender).CommandArgument.ToString().Split(',');
            string RowId = index[0];
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (!string.IsNullOrEmpty(index[1].ToString()))
            {
                DataRow[] myrow = dt.Select("Product_Id='" + index[1] + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                string str = objfinance.Update_Vendor_ProductDeleteStatus(index[1].ToString());
                Gv_Vendor_Products.DataSource = dt;
                Gv_Vendor_Products.DataBind();
                Get_Finanacial_Info();
            }
            else
            {
                DataRow[] myrow = dt.Select("RowNumber='" + RowId + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                Gv_Vendor_Products.DataSource = dt;
                Gv_Vendor_Products.DataBind();
                SetPreviousData();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void ImgAddNew_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            AddNewRowToGrid();
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void AddNewRowToGrid()
    {
        try
        {
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    int RowCount = dtCurrentTable.Rows.Count;
                    if (RowCount >= 20)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' You can add max 20 products');", true);
                        return;
                    }

                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable"] = dtCurrentTable;

                    for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                    {
                        Label lbl_Product_Id = (Label)Gv_Vendor_Products.Rows[i].Cells[0].FindControl("lbl_Product_Id");
                        Label lbl_login_vendor_id = (Label)Gv_Vendor_Products.Rows[i].Cells[1].FindControl("lbl_login_vendor_id");
                        TextBox txt_Product_HSN = (TextBox)Gv_Vendor_Products.Rows[i].Cells[2].FindControl("txt_Product_HSN");
                        TextBox txt_Product_SAC_Number = (TextBox)Gv_Vendor_Products.Rows[i].Cells[3].FindControl("txt_Product_SAC_Number");

                        if (!string.IsNullOrEmpty(lbl_Product_Id.Text))
                        {
                            dtCurrentTable.Rows[i]["Product_Id"] = lbl_Product_Id.Text;
                        }
                        if (!string.IsNullOrEmpty(lbl_login_vendor_id.Text))
                        {
                            dtCurrentTable.Rows[i]["login_vendor_id"] = lbl_login_vendor_id.Text;
                        }

                        dtCurrentTable.Rows[i]["Product_HSN"] = txt_Product_HSN.Text;
                        dtCurrentTable.Rows[i]["Product_SAC_Number"] = txt_Product_SAC_Number.Text;
                    }

                    Gv_Vendor_Products.DataSource = dtCurrentTable;
                    Gv_Vendor_Products.DataBind();
                }
            }
            SetPreviousData();
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void Gv_Vendor_Products_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                ImageButton img = (ImageButton)e.Row.FindControl("IbtnRemove");
                if (Gv_Vendor_Products.Rows.Count == 0)
                {
                    img.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void SetPreviousData()
    {
        try
        {
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        Label lbl_Product_Id = (Label)Gv_Vendor_Products.Rows[i].Cells[0].FindControl("lbl_Product_Id");
                        Label lbl_login_vendor_id = (Label)Gv_Vendor_Products.Rows[i].Cells[1].FindControl("lbl_login_vendor_id");
                        TextBox txt_Product_HSN = (TextBox)Gv_Vendor_Products.Rows[i].Cells[2].FindControl("txt_Product_HSN");
                        TextBox txt_Product_SAC_Number = (TextBox)Gv_Vendor_Products.Rows[i].Cells[3].FindControl("txt_Product_SAC_Number");


                        lbl_Product_Id.Text = dt.Rows[i]["Product_Id"].ToString();
                        lbl_login_vendor_id.Text = dt.Rows[i]["login_vendor_id"].ToString();
                        txt_Product_SAC_Number.Text = dt.Rows[i]["Product_SAC_Number"].ToString();
                        txt_Product_HSN.Text = dt.Rows[i]["Product_HSN"].ToString();

                    }
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    //

    public string RemoveSpecialChars(string str)
    {
        // Create  a string array and add the special characters you want to remove
        string[] chars = new string[] { ",", ".", "/", "!", "@", "#", "$", "%", "^", "*", "'", "\"", ";", "_", "(", ")", ":", "|", "[", "]" };
        //Iterate the number of times based on the String array length.
        for (int i = 0; i < chars.Length; i++)
        {
            if (str.Contains(chars[i]))
            {
                str = str.Replace(chars[i], "");
            }
        }
        return str;
    }
    private void EnableField()
    {
        try
        {
            txt_Paid_UP.Enabled = false;
            txt_pan_no.Enabled = false;
            txt_vat.Enabled = false;
            txt_cst.Enabled = false;
            txt_Excise.Enabled = false;
            txt_Service_Tax.Enabled = false;
            txt_GST_Number.Enabled = false;
            Gv_Vendor_Products.Enabled = false;
            txt_Bank_Name.Enabled = false;
            txt_branch.Enabled = false;
            txt_bank_address.Enabled = false;
            txt_bank_ph_no.Enabled = false;
            ddl_type_of_account.Enabled = false;
            txt_ac_number.Enabled = false;
            txt_micr_no.Enabled = false;
            txt_RTGS_no.Enabled = false;
            txt_NEFT_no.Enabled = false;
            txt_IFS_no.Enabled = false;
            txt_year_1.Enabled = false;
            txt_year_2.Enabled = false;
            txt_year_3.Enabled = false;
            txt_turnover_1.Enabled = false;
            txt_turnover_2.Enabled = false;
            txt_turnover_3.Enabled = false;
            chk_LossesIncurred.Enabled = false;
            txt_losses_incurred.Enabled = false;
            txt_gross_block.Enabled = false;
            txt_last2_year_1.Enabled = false;
            txt_last2_turnover_1.Enabled = false;
            txt_last2_year_2.Enabled = false;
            txt_last2_turnover_2.Enabled = false;
            txt_PKI_Based_Login.Enabled = false;
            FileUpload_PKI_Signature.Enabled = false;
            txt_DC_serial_no.Enabled = false;

            btn_submit.Visible = false;
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void IsFormCompleted()
    {
        try
        {
            DataSet dsGetVendorRegistrationStatus = objVendor.GetVendorRegistrationStatus(Session["login_vendor_id"].ToString());
            if (dsGetVendorRegistrationStatus.Tables[0].Rows.Count > 0)
            {
                if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["msg"].ToString() == "completed")
                {
                    //error.Visible = false;
                    //success.Visible = true;
                    //lbl_success.Text = MessageModel.save_message;
                    Response.Redirect("financial-information-preview.aspx", false);
                    return;
                }
                else
                {
                    if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["login_cat"].ToString() == "1")
                    {
                        if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["DPSU_sts"].ToString() == "Y")
                        {
                            if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["finance_sts"].ToString() == "N")
                            {
                                Response.Redirect("financial_information.aspx", false);
                                return;
                            }
                            else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_info_sts"].ToString() == "N")
                            {
                                Response.Redirect("organization_information.aspx", false);
                                return;
                            }
                            else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_doc_sts"].ToString() == "N")
                            {
                                Response.Redirect("Vendor_Documents.aspx", false);
                                return;
                            }

                        }
                        else
                        {

                            if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["finance_sts"].ToString() == "N")
                            {
                                Response.Redirect("financial_information.aspx", false);
                                return;
                            }
                            else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_info_sts"].ToString() == "N")
                            {
                                Response.Redirect("organization_information.aspx", false);
                                return;
                            }
                            else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["legal_sts"].ToString() == "N")
                            {
                                Response.Redirect("legal_information.aspx", false);
                                return;
                            }

                            else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_doc_sts"].ToString() == "N")
                            {
                                Response.Redirect("Vendor_Documents.aspx", false);
                                return;
                            }

                        }
                    }
                    else
                    {
                        if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["finance_sts"].ToString() == "N")
                        {
                            Response.Redirect("financial_information.aspx", false);
                            return;
                        }
                        else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_info_sts"].ToString() == "N")
                        {
                            Response.Redirect("organization_information.aspx", false);
                            return;
                        }

                        else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_doc_sts"].ToString() == "N")
                        {
                            Response.Redirect("Vendor_Documents.aspx", false);
                            return;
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

    private void SetAnnualturnover(string DPSU, string FormSubmitted, string VendorType)
    {
        try
        {
            if (FormSubmitted != "Y")
            {
                DateTime now = DateTime.Now;
                int Month = now.Month;
                int Year = now.Year;
                if (VendorType == "1")
                {
                    if (Month == 10)
                    {
                        txt_year_1.Text = (Year - 1).ToString() + " - " + Year.ToString();
                        txt_year_2.Text = (Year - 2).ToString() + " - " + (Year - 1).ToString();
                        txt_year_3.Text = (Year - 3).ToString() + " - " + (Year - 2).ToString();
                    }
                    else
                    {
                        txt_year_1.Text = (Year - 2).ToString() + " - " + (Year - 1).ToString();
                        txt_year_2.Text = (Year - 3).ToString() + " - " + (Year - 2).ToString();
                        txt_year_3.Text = (Year - 4).ToString() + " - " + (Year - 3).ToString();
                    }
                }
                else
                {
                    txt_last2_year_1.Text = (Year - 1).ToString();
                    txt_last2_year_2.Text = (Year - 2).ToString();
                    txt_last2_year_3.Text = (Year - 3).ToString();
                }
            }
            //if (DPSU == "Y")
            //{
            //    le_turnover.InnerText = "Last 1 years Annual turnover";
            //    tr_Bank_txt_year_3.Visible = false;
            //    tr_Bank_txt_year_2.Visible = false;

            //    tr_Bank_last2_year_2.Visible = false;
            //    tr_Bank_last2_year_3.Visible = false;
            //}


        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void txt_gross_block_TextChanged(object sender, EventArgs e)
    {
        try
        {
            //int gross_fix_asset = Convert.ToInt32(txt_gross_block.Text.ToString());
            double gross_fix_asset = Convert.ToDouble(txt_gross_block.Text.ToString());
            if (hfManufacture.Value.ToString() == "1" && hfServiceProvider.Value.ToString() == "1")
            {
                GrossBlockManufacture(gross_fix_asset);
            }
            else if (hfManufacture.Value.ToString() == "1")
            {
                GrossBlockManufacture(gross_fix_asset);
            }
            else if (hfServiceProvider.Value.ToString() == "1")
            {
                GrossBlockService(gross_fix_asset);
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    private void GrossBlockManufacture(double gross_fix_asset)
    {
        try
        {
            //micro
            if (hfMSME_category.Value.ToString() == "1")
            {
                if (gross_fix_asset >= 2500000)
                {
                    txt_gross_block.Text = string.Empty;
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Gross Block of fixed assets must be Less than Rs 25 Lacs.');", true);
                    return;
                }

            }
            //Small
            else if (hfMSME_category.Value.ToString() == "2")
            {
                if (gross_fix_asset >= 2500000 && gross_fix_asset <= 50000000)
                {

                }
                else
                {
                    txt_gross_block.Text = string.Empty;
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Gross Block of fixed assets must be between Rs 25 Lacs and Rs 5 Cr');", true);
                    return;
                }
            }
            //Medium
            else if (hfMSME_category.Value.ToString() == "3")
            {
                if (gross_fix_asset >= 50000000 && gross_fix_asset <= 100000000)
                {

                }
                else
                {
                    txt_gross_block.Text = string.Empty;
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Gross Block of fixed assets must be between Rs 5 Cr and Rs 10 Crores');", true);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }

    }
    private void GrossBlockService(double gross_fix_asset)
    {
        try
        {
            //micro
            if (hfMSME_category.Value.ToString() == "1")
            {
                if (gross_fix_asset >= 1000000)
                {
                    txt_gross_block.Text = string.Empty;
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Gross Block of fixed assets must be Less than Rs 10 Lacs.');", true);
                    return;

                }

            }
            //Small
            else if (hfMSME_category.Value.ToString() == "2")
            {
                if (gross_fix_asset >= 1000000 && gross_fix_asset <= 20000000)
                {

                }
                else
                {
                    txt_gross_block.Text = string.Empty;
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Gross Block of fixed assets must be Between Rs 10 Lacs and Rs 2 Crores');", true);
                    return;

                }
            }
            //Medium
            else if (hfMSME_category.Value.ToString() == "3")
            {
                if (gross_fix_asset >= 20000000 && gross_fix_asset <= 50000000)
                {

                }
                else
                {
                    txt_gross_block.Text = string.Empty;
                    ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Gross Block of fixed assets must be between Rs 2 Cr and Rs  5 Crores.');", true);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }

    }


    //[System.Web.Services.WebMethod]
    //public static string Check_IS_GST_PAN_VALID(string PAN_Number, string GST_Number)
    //{
    //    string msg = "";

    //    if (PAN_Number != "" && GST_Number != "")
    //    {
    //        if (GST_Number.Contains(PAN_Number))
    //        {
    //        }
    //        else
    //        {
    //            msg = " Invalid GST Number";
    //        }
    //    }
    //    return msg;
    //}

    [System.Web.Services.WebMethod(EnableSession = true)]
    public static string Check_IS_GST_PAN_VALID(string GST_Number)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(GST_Number) || GST_Number.Length < 12)
                return "";

            string panFromGST = GST_Number.Substring(2, 10);

            // Get current PAN (prefer textbox value)
            string currentPan = HttpContext.Current.Request.Form["txt_pan_no"];

            // If textbox not available, fallback to session
            if (string.IsNullOrEmpty(currentPan))
            {
                currentPan = HttpContext.Current.Session["login_vendor_pan"]?.ToString();
            }

            if (string.IsNullOrEmpty(currentPan))
                return "";

            if (!panFromGST.Equals(currentPan, StringComparison.OrdinalIgnoreCase))
            {
                return "Invalid GST Number (PAN mismatch)";
            }

            return "";
        }
        catch
        {
            return "Validation error.";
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

    // code for masking PAN & GST
    private string MaskPAN(string pan)
    {
        if (string.IsNullOrEmpty(pan) || pan.Length != 10)
            return "";

        return pan.Substring(0, 2) + "XXXXXX" + pan.Substring(8, 2);
    }

    private string MaskGST(string gst)
    {
        if (string.IsNullOrEmpty(gst) || gst.Length != 15)
            return "";

        return gst.Substring(0, 2) + "XXXXXXXXXX" + gst.Substring(12, 3);
    }
}
