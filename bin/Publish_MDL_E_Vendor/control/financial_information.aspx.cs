using System;
using System.Data;
using System.Web.UI;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Web.Configuration;

public partial class financial_information : VendorPortalAdminSession
{
    IUserModel objuser = new UserModel();
    ILegalInforamationModel objlegal = new LegalInforamationModel();
    IFinancialInformation objfinance = new FinancialInformationModel();
    IFieldLevelDifferenciation objfield = new FieldLevelDifferenciation();

    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
        if (!IsPostBack)
        {
            try
            {
                checkSession();
                if (Session["login_user_cat"] == null)
                {
                    Response.Redirect("Logout.aspx", false);
                    return;
                }
                Check_SQL_Injection();
                if (Session["vendor_id_user"] != null)
                {
                    Get_Visible_Status();
                    Get_Finanacial_Info();
                }
                else
                {
                    Response.Redirect("organization_information.aspx", false);
                }
            }
            catch (Exception ex)
            {
                vendor.ErrorLog(ex.Message, ex.StackTrace);
            }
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
                Response.Redirect("../Error.aspx", false);
                return;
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
            if (Session["vendor_id_user"] != null)
            {
                DataSet ds = objfinance.GetFinancialInformation(Convert.ToInt32(Session["vendor_id_user"].ToString()));
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_pan_no1"].ToString()))
                    {
                        lbl_pan_no.Text = ds.Tables[0].Rows[0]["vendor_Reg_pan_no1"].ToString();
                    }
                    else
                    {
                        lbl_pan_no.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_VAT"].ToString()))
                    {
                        lbl_vat.Text = ds.Tables[0].Rows[0]["vendor_Reg_VAT"].ToString();
                    }
                    else
                    {
                        lbl_vat.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_CST"].ToString()))
                    {
                        lbl_cst.Text = ds.Tables[0].Rows[0]["vendor_Reg_CST"].ToString();
                    }
                    else
                    {
                        lbl_cst.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Excise"].ToString()))
                    {
                        lbl_Excise.Text = ds.Tables[0].Rows[0]["vendor_Reg_Excise"].ToString();
                    }
                    else
                    {
                        lbl_Excise.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Service_Tax"].ToString()))
                    {
                        lbl_Service_Tax.Text = ds.Tables[0].Rows[0]["vendor_Reg_Service_Tax"].ToString();
                    }
                    else
                    {
                        lbl_Service_Tax.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["GST_Number1"].ToString()))
                    {
                        lbl_GST.Text = ds.Tables[0].Rows[0]["GST_Number1"].ToString();
                    }
                    else
                    {
                        lbl_GST.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_name"].ToString()))
                    {
                        lbl_Bank_Name.Text = ds.Tables[0].Rows[0]["vendor_bank_name"].ToString();
                    }
                    else
                    {
                        lbl_Bank_Name.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_address"].ToString()))
                    {
                        lbl_bank_address.Text = ds.Tables[0].Rows[0]["vendor_bank_address"].ToString();
                    }
                    else
                    {
                        lbl_bank_address.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["bank_account"].ToString()))
                    {
                        lbl_type_of_account.Text = ds.Tables[0].Rows[0]["bank_account"].ToString();
                    }
                    else
                    {
                        lbl_type_of_account.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_MICR_code"].ToString()))
                    {
                        lbl_micr_no.Text = ds.Tables[0].Rows[0]["vendor_bank_MICR_code"].ToString();
                    }
                    else
                    {
                        lbl_micr_no.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_NEFT_no"].ToString()))
                    {
                        lbl_NEFT_no.Text = ds.Tables[0].Rows[0]["vendor_bank_NEFT_no"].ToString();
                    }
                    else
                    {
                        lbl_NEFT_no.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_branch"].ToString()))
                    {
                        lbl_branch.Text = ds.Tables[0].Rows[0]["vendor_bank_branch"].ToString();
                    }
                    else
                    {
                        lbl_branch.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_ph_no1"].ToString()))
                    {
                        lbl_bank_ph_no.Text = ds.Tables[0].Rows[0]["vendor_bank_ph_no1"].ToString();
                    }
                    else
                    {
                        lbl_bank_ph_no.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_AC_no"].ToString()))
                    {
                        lbl_ac_number.Text = ds.Tables[0].Rows[0]["vendor_bank_AC_no"].ToString();
                    }
                    else
                    {
                        lbl_ac_number.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_RTGS_no"].ToString()))
                    {
                        lbl_RTGS_no.Text = ds.Tables[0].Rows[0]["vendor_bank_RTGS_no"].ToString();
                    }
                    else
                    {
                        lbl_RTGS_no.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_bank_IFS_no"].ToString()))
                    {
                        lbl_IFS_no.Text = ds.Tables[0].Rows[0]["vendor_bank_IFS_no"].ToString();
                    }
                    else
                    {
                        lbl_IFS_no.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_annual_first_year"].ToString()))
                    {
                        lbl_year_1.Text = ds.Tables[0].Rows[0]["vendor_annual_first_year"].ToString();
                    }
                    else
                    {
                        lbl_year_1.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_annual_first_year_inr"].ToString()))
                    {
                        lbl_turnover_1.Text = ds.Tables[0].Rows[0]["vendor_annual_first_year_inr"].ToString();
                    }
                    else
                    {
                        lbl_turnover_1.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_annual_second_year"].ToString()))
                    {
                        lbl_year_2.Text = ds.Tables[0].Rows[0]["vendor_annual_second_year"].ToString();
                    }
                    else
                    {
                        lbl_year_2.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_annual_second_year_inr"].ToString()))
                    {
                        lbl_turnover_2.Text = ds.Tables[0].Rows[0]["vendor_annual_second_year_inr"].ToString();
                    }
                    else
                    {
                        lbl_turnover_2.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_annual_third_year"].ToString()))
                    {
                        lbl_year_3.Text = ds.Tables[0].Rows[0]["vendor_annual_third_year"].ToString();
                    }
                    else
                    {
                        lbl_year_3.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_annual_third_year_inr"].ToString()))
                    {
                        lbl_turnover_3.Text = ds.Tables[0].Rows[0]["vendor_annual_third_year_inr"].ToString();
                    }
                    else
                    {
                        lbl_turnover_3.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_digital_sign_pkd_login"].ToString()))
                    {
                        lbl_PKI_Based_Login.Text = ds.Tables[0].Rows[0]["vendor_digital_sign_pkd_login"].ToString();
                    }
                    else
                    {
                        lbl_PKI_Based_Login.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_digital_sign_serial_no"].ToString()))
                    {
                        lbl_DC_serial_no.Text = ds.Tables[0].Rows[0]["vendor_digital_sign_serial_no"].ToString();
                    }
                    else
                    {
                        lbl_DC_serial_no.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_digital_sign_pki_sign"].ToString()))
                    {
                        lbl_sign.Text = ds.Tables[0].Rows[0]["vendor_digital_sign_pki_sign"].ToString();
                        anc_file.HRef = "../writereaddata/" + lbl_sign.Text;
                    }
                    else
                    {
                        lbl_sign.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_Reg_PaidUP"].ToString()))
                    {
                        lbl_Paid_UP.Text = ds.Tables[0].Rows[0]["vendor_foreign_Reg_PaidUP"].ToString();
                    }
                    else
                    {
                        lbl_Paid_UP.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_annual_first_year"].ToString()))
                    {
                        lbl_last2_year_1.Text = ds.Tables[0].Rows[0]["vendor_foreign_annual_first_year"].ToString();
                    }
                    else
                    {
                        lbl_last2_year_1.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_annual_first_year_US"].ToString()))
                    {
                        lbl_last2_turnover_1.Text = ds.Tables[0].Rows[0]["vendor_foreign_annual_first_year_US"].ToString();
                    }
                    else
                    {
                        lbl_last2_turnover_1.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_annual_second_year"].ToString()))
                    {
                        lbl_last2_year_2.Text = ds.Tables[0].Rows[0]["vendor_foreign_annual_second_year"].ToString();
                    }
                    else
                    {
                        lbl_last2_year_2.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_annual_second_year_US"].ToString()))
                    {
                        lbl_last2_turnover_2.Text = ds.Tables[0].Rows[0]["vendor_foreign_annual_second_year_US"].ToString();
                    }
                    else
                    {
                        lbl_last2_turnover_2.Text = "NA";
                    }
                    //
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_annual_third_year"].ToString()))
                    {
                        lbl_last2_year_3.Text = ds.Tables[0].Rows[0]["vendor_foreign_annual_third_year"].ToString();
                    }
                    else
                    {
                        lbl_last2_year_3.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_annual_third_year_US"].ToString()))
                    {
                        lbl_last2_turnover_3.Text = ds.Tables[0].Rows[0]["vendor_foreign_annual_third_year_US"].ToString();
                    }
                    else
                    {
                        lbl_last2_turnover_3.Text = "NA";
                    }
                    //
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_Loss_Incurred_Last_Three_Year_Status"].ToString()))
                    {

                        if (ds.Tables[0].Rows[0]["Vendor_Loss_Incurred_Last_Three_Year_Status"].ToString() == "Y")
                        {
                            lbl_losses.Text = "Yes";
                            tr_Clarification.Visible = true;
                            lbl_reason_loss.Text = ds.Tables[0].Rows[0]["Vendor_Loss_Clarification"].ToString();
                        }
                        else
                        {
                            lbl_losses.Text = "No";
                            tr_Clarification.Visible = false;
                        }
                    }
                    else
                    {
                        tr_Clarification.Visible = false;
                        lbl_losses.Text = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Gross_Fixed_Asset"].ToString()))
                    {
                        lbl_grass_block.Text = ds.Tables[0].Rows[0]["Gross_Fixed_Asset"].ToString();
                    }
                    else
                    {
                        lbl_grass_block.Text = "NA";
                    }
                }
                #region Vendor Product
                if (ds.Tables[1].Rows.Count > 0)
                {
                    Gv_Vendor_Products.DataSource = ds.Tables[1];
                    Gv_Vendor_Products.DataBind();
                }
                else
                {
                    tr_new_product.Visible = false;
                }
                #endregion
            }
            else
            {
                Response.Redirect("organization_information.aspx", false);
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public void Get_Visible_Status()
    {
        try
        {
            DataSet ds = new DataSet();
            if (Session["vendor_id_user"] != null)
            {
                int id = Convert.ToInt32(Session["vendor_id_user"].ToString());
                DataSet ds_userdetail = objuser.Get_userdetails_after_login(id);
                if (ds_userdetail.Tables[0].Rows.Count > 0)
                {
                    string nature_of_bussiness = ds_userdetail.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString();
                    string vendor_type = ds_userdetail.Tables[0].Rows[0]["login_vendor_type"].ToString();
                    if (vendor_type == "2")
                    {
                        hrf_organization.Visible = true;
                        lbl_finance.Text = "2";
                        lbl_original.Text = "3";
                        legal.Visible = false;

                        tr_GST.Visible = false;
                        Gv_Vendor_Products.Visible = false;
                        tr_new_product.Visible = false;
                    }
                    else
                    {
                        hrf_legal.Visible = true;
                        hrf_organization.Visible = false;
                        legal.Visible = true;
                    }

                    //NEW
                    if (ds_userdetail.Tables[0].Rows[0]["Vendor_DPSU_Status"].ToString() == "Y")
                    {
                        legal.Visible = false;
                        lbl_finance.Text = "2";
                        lbl_original.Text = "3";

                        hrf_legal.Visible = false;
                        hrf_organization.Visible = true;
                    }

                    if (ds_userdetail.Tables[0].Rows[0]["MSME_Status"].ToString() == "Y")
                    {
                        tr_gross_block.Visible = true;
                    }
                    else
                    {
                        tr_gross_block.Visible = false;
                    }

                    #region

                    //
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
                                case "fieldset_Bank_Details":
                                    {
                                        fieldset_Bank_Details.Visible = true;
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
                        var Nature_of_business = ds_userdetail.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString().Split(',');
                        for (int i = 0; i < Nature_of_business.Length; i++)
                        {
                            if (Nature_of_business[i] == "1")
                            {
                                Manufactureflag = "1";
                            }
                            if (Nature_of_business[i] == "4")
                            {
                                Dealerflag = "1";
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
                    //if (Vendor_DPSU_Status == "Y")
                    //{
                    //    le_turnover.InnerText = "Last 1 years Annual turnover";
                    //    tr_Bank_txt_year_3.Visible = false;
                    //    tr_Bank_txt_year_2.Visible = false;

                    //    tr_Bank_last2_year_2.Visible = false;
                    //    tr_Bank_last2_year_3.Visible = false;
                    //}
                }
            }
            else
            {
                Response.Redirect("organization_information.aspx", false);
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
