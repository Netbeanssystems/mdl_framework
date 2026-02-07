using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.IO;
using ServiceProvider;
using DataProvider;
using MdlVendor;
public partial class Original_Documents : VendorPortalUserSession
{
    string str = "";
    IUserModel objuser = new UserModel();
    IEmailTemplates objEmail = new EmailTemplateModel();
    DataSet ds = new DataSet();
    string vendor_type = "";
    string tr_page = "";
    ILegalInforamationModel objlegal = new LegalInforamationModel();
    IFieldLevelDifferenciation objfield = new FieldLevelDifferenciation();
    ITransactionLog objtransaction = new TransactionLogModel();
    IOriginalDocument objOrgDoc = new OriginalDocumentInfo();
    string file_icon = "";
    object[] Update_file = new object[3];
    string techfile = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
            if (Session["login_vendor_id"] == null || Session.Count == 0)
            {
                Response.Redirect("Logout.aspx", false);
                return;
            }
            if (!IsPostBack)
            {
                Check_SQL_Injection();
                if (Session["login_vendor_id"] != null || Session["login_user_cat"] != null)
                {
                    Get_Visible_Status();
                    Get_Original_Document_Info();
                    showdata();
                }
                else
                {
                    Response.Redirect("index.aspx", false);
                    return;
                }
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

    private void showdata()
    {
        try
        {
            Label lbl_vendor_code = (Label)header.FindControl("lbl_vendor_code");
            Label lbl_vendor_name = (Label)header.FindControl("lbl_vendor_name");
            int id = Convert.ToInt32(Session["login_vendor_id"].ToString());
            DataSet ds = objuser.Get_userdetails_after_login(id);
            if (ds.Tables[0].Rows.Count > 0)
            {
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
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_exp_date"].ToString()))
                {
                    hdd_exp_date.Value = ds.Tables[0].Rows[0]["vendor_exp_date"].ToString();
                }
                hdd_today.Value = vendor.DateConvert_to_ddmmyyyy(DateTime.Now.ToString());
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public void Get_Icon(string Filename, Image img, HtmlAnchor anc)
    {
        try
        {
            int len = techfile.Length;
            string exten = Filename.Substring(Filename.LastIndexOf('.') + 1, Filename.Length - (Filename.LastIndexOf('.') + 1));
            file_icon = objOrgDoc.GetFileIcon(exten);
            img.ImageUrl = "~/images/" + file_icon;
            anc.HRef = "~/writereaddata/" + Filename;
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public string Remove_files(string file_type)
    {
        string msg = "";
        int Id = Convert.ToInt32(Session["login_vendor_id"].ToString());
        Update_file[0] = DBNull.Value;
        Update_file[1] = file_type;
        Update_file[2] = Id.ToString();
        msg = objOrgDoc.File_Remove(Update_file);
        if (msg == "1")
        {
            error.Visible = false;
            success.Visible = true;
        }
        return msg;

    }

    public void Get_Original_Document_Info()
    {
        try
        {
            if (Session["login_vendor_id"].ToString() != null)
            {
                DataSet ds = objOrgDoc.GetOriginalDocumentInformation(Convert.ToInt32(Session["login_vendor_id"].ToString()));
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (ds.Tables[0].Rows[0]["vendor_Technical_leaflets"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Technical_leaflets"].ToString(), Img_tech_pro, anc_tech_pro);
                        lbtn_tech_pro.Visible = true;
                    }
                    else { Img_tech_pro.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_partnership_firm"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_partnership_firm"].ToString(), img_par_cert, anc_par_cert);
                        lbtn_par_cert.Visible = true;
                    }
                    else { img_par_cert.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_MSME"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_MSME"].ToString(), img_MSME_cert, anc_MSME_cert);
                        lbtn_MSME_cert.Visible = true;
                    }
                    else { img_MSME_cert.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_NSIC"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_NSIC"].ToString(), img_NSIC_cert, anc_NSIC_cert);
                        lbtn_NSIC_cert.Visible = true;
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_NSIC_valid_upto_date"].ToString()))
                        {
                            txt_NSIC_cert.Text = vendor.DateConvert_to_ddmmyyyy(ds.Tables[0].Rows[0]["vendor_NSIC_valid_upto_date"].ToString());
                        }
                    }
                    else { img_NSIC_cert.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_PVT_PUB_Company"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_PVT_PUB_Company"].ToString(), img_Incorporation, anc_Incorporation);
                        lbtn_Incorporation.Visible = true;
                    }
                    else { img_Incorporation.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Association"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Association"].ToString(), img_mem_Association, anc_mem_Association);
                        lbtn_mem_Association.Visible = true;
                    }
                    else { img_mem_Association.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Defense_PSU_DGQA"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Defense_PSU_DGQA"].ToString(), img_cert_govt_psu, anc_cert_govt_psu);
                        lbtn_cert_govt_psu.Visible = true;
                    }
                    else { img_cert_govt_psu.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_ISO_Certificate"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_ISO_Certificate"].ToString(), img_acc_cert_firm, anc_acc_cert_firm);
                        lbtn_acc_cert_firm.Visible = true;
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_ISO_Certificate_valid_upto_date"].ToString()))
                        {
                            txt_acc_cert_firm.Text = vendor.DateConvert_to_ddmmyyyy(ds.Tables[0].Rows[0]["vendor_ISO_Certificate_valid_upto_date"].ToString());
                        }
                    }
                    else { img_acc_cert_firm.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Factory_License"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Factory_License"].ToString(), img_factory_licence, anc_factory_licence);
                        lbtn_factory_licence.Visible = true;
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_License_valid_upto_date"].ToString()))
                        {
                            txt_factory_licence.Text = vendor.DateConvert_to_ddmmyyyy(ds.Tables[0].Rows[0]["vendor_Factory_License_valid_upto_date"].ToString());
                        }
                    }
                    else { img_factory_licence.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Establishment_certi"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Establishment_certi"].ToString(), img_shop_est_cert, anc_shop_est_cert);
                        lbtn_shop_est_cert.Visible = true;
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Establishment_certi_valid_up_to_date"].ToString()))
                        {
                            txt_shop_est_cert.Text = vendor.DateConvert_to_ddmmyyyy(ds.Tables[0].Rows[0]["vendor_Establishment_certi_valid_up_to_date"].ToString());
                        }
                    }
                    else { img_shop_est_cert.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Labour_commissioner"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Labour_commissioner"].ToString(), img_labor_comm_cert, anc_labor_comm_cert);
                        lbtn_labor_comm_cert.Visible = true;
                    }
                    else { img_labor_comm_cert.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Drug_License"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Drug_License"].ToString(), img_drug_license, anc_drug_license);
                        lbtn_drug_license.Visible = true;
                    }
                    else { img_drug_license.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_PWD_Electrical_License"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_PWD_Electrical_License"].ToString(), img_pwd_elec_con_lic, anc_pwd_elec_con_lic);
                        lbtn_pwd_elec_con_lic.Visible = true;
                    }
                    else { img_pwd_elec_con_lic.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Inspectorate_of_Boiler"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Inspectorate_of_Boiler"].ToString(), img_boiler_cert, anc_boiler_cert);
                        lbtn_boiler_cert.Visible = true;
                    }
                    else { img_boiler_cert.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Inspectorate_of_Explosives"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Inspectorate_of_Explosives"].ToString(), img_Explosives_cert, anc_Explosives_cert);
                        lbtn_Explosives_cert.Visible = true;
                    }
                    else { img_Explosives_cert.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_PAN_copy"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_PAN_copy"].ToString(), img_pan_copy, anc_pan_copy);
                        lbtn_pan_copy.Visible = true;
                    }
                    else { img_pan_copy.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_VAT_Certificate"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_VAT_Certificate"].ToString(), img_vat_reg_cert, anc_vat_reg_cert);
                        lbtn_vat_reg_cert.Visible = true;
                    }
                    else { img_vat_reg_cert.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_CST_Certificate"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_CST_Certificate"].ToString(), img_cst_cert, anc_cst_cert);
                        lbtn_cst_cert.Visible = true;
                    }
                    else { img_cst_cert.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Excise_Registration_Certificate"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Excise_Registration_Certificate"].ToString(), img_excise_ert, anc_excise_ert);
                        lbtn_excise_ert.Visible = true;
                    }
                    else { img_excise_ert.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Service_Tax_Certificate"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Service_Tax_Certificate"].ToString(), img_service_tax_cert, anc_service_tax_cert);
                        lbtn_service_tax_cert.Visible = true;
                    }
                    else { img_service_tax_cert.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Income_Tax_Returns"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Income_Tax_Returns"].ToString(), img_Income_tax_cert, anc_Income_tax_cert);
                        lbtn_Income_tax_cert.Visible = true;
                    }
                    else { img_Income_tax_cert.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Audited_Balance_Sheet"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Audited_Balance_Sheet"].ToString(), img_Audit_profit_loss, anc_Audit_profit_loss);
                        lbtn_Audit_profit_loss.Visible = true;
                    }
                    else { img_Audit_profit_loss.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Turn_over"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Turn_over"].ToString(), img_turnover_threeyear, anc_turnover_threeyear);
                        lbtn_turnover_threeyear.Visible = true;
                    }
                    else { img_turnover_threeyear.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Valid_Bank_Certificate"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Valid_Bank_Certificate"].ToString(), img_bank_cert, anc_bank_cert);
                        lbtn_bank_cert.Visible = true;
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Valid_Bank_Certificate_valid_upto_date"].ToString()))
                        {
                            txt_bank_cert.Text = vendor.DateConvert_to_ddmmyyyy(ds.Tables[0].Rows[0]["vendor_Valid_Bank_Certificate_valid_upto_date"].ToString());
                        }
                    }
                    else { img_bank_cert.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Valid_Authorization_letter"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Valid_Authorization_letter"].ToString(), img_principal_letter, anc_principal_letter);
                        lbtn_principal_letter.Visible = true;
                    }
                    else { img_principal_letter.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_5_Major_orders"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_5_Major_orders"].ToString(), img_major_order_govt, anc_major_order_govt);
                        lbtn_major_order_govt.Visible = true;
                    }
                    else { img_major_order_govt.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Performance_Reports"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Performance_Reports"].ToString(), img_performance_cert, anc_performance_cert);
                        lbtn_performance_cert.Visible = true;
                    }
                    else { img_performance_cert.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_List_of_Plant"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_List_of_Plant"].ToString(), img_list_plant_man, anc_list_plant_man);
                        lbtn_list_plant_man.Visible = true;
                    }
                    else { img_list_plant_man.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Latest_Rent_Receipts"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Latest_Rent_Receipts"].ToString(), img_rentrecipt_godown, anc_rentrecipt_godown);
                        lbtn_rentrecipt_godown.Visible = true;
                    }
                    else { img_rentrecipt_godown.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Quality_control_procedures"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Quality_control_procedures"].ToString(), img_qc_pro_adopted, anc_qc_pro_adopted);
                        lbtn_qc_pro_adopted.Visible = true;
                    }
                    else { img_qc_pro_adopted.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Confirmation_letter"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Confirmation_letter"].ToString(), img_dgqa_agencies, anc_dgqa_agencies);
                        lbtn_dgqa_agencies.Visible = true;
                    }
                    else { img_dgqa_agencies.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_MDL_Purchase_Orders"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_MDL_Purchase_Orders"].ToString(), img_mdl_purchase, anc_mdl_purchase);
                        lbtn_mdl_purchase.Visible = true;
                    }
                    else { img_mdl_purchase.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Declarations"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Declarations"].ToString(), img_dtion_per_firm, anc_dtion_per_firm);
                        lbtn_dtion_per_firm.Visible = true;
                    }
                    else { img_dtion_per_firm.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_information_pertaining_is_correct"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_information_pertaining_is_correct"].ToString(), img_dtion_per_firm, anc_dtion_per_firm);
                        lbtn_dtion_per_firm.Visible = true;
                    }
                    else { img_dtion_per_firm.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_not_banned_by_any_Govt"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_not_banned_by_any_Govt"].ToString(), img_blaklistby_govt, anc_blaklistby_govt);
                        lbtn_blaklistby_govt.Visible = true;
                    }
                    else { img_blaklistby_govt.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_Proprietor_not_associated"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Proprietor_not_associated"].ToString(), img_govt_dept_public, anc_govt_dept_public);
                        lbtn_govt_dept_public.Visible = true;
                    }
                    else { img_govt_dept_public.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_not_Servants_dismissed"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_not_Servants_dismissed"].ToString(), img_mdl_personnel_servent, anc_mdl_personnel_servent);
                        lbtn_mdl_personnel_servent.Visible = true;
                    }
                    else { img_mdl_personnel_servent.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_business_from_MDL_Works"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_business_from_MDL_Works"].ToString(), img_contractor_mdl_work, anc_contractor_mdl_work);
                        lbtn_contractor_mdl_work.Visible = true;
                    }
                    else { img_contractor_mdl_work.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_contractor_more_than_one"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_contractor_more_than_one"].ToString(), img_contractor_mdl, anc_contractor_mdl);
                        lbtn_contractor_mdl.Visible = true;
                    }
                    else { img_contractor_mdl.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_proprietary_firms_to_be_attach"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_proprietary_firms_to_be_attach"].ToString(), img_relative_par_firm, anc_relative_par_firm);
                        lbtn_relative_par_firm.Visible = true;
                    }
                    else { img_relative_par_firm.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_Reg_certi_from_Indian_pub_sector"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_Reg_certi_from_Indian_pub_sector"].ToString(), img_Indian_Public_Sector, anc_Indian_Public_Sector);
                        lbtn_Indian_Public_Sector.Visible = true;
                    }
                    else { img_Indian_Public_Sector.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_doc_evidence"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_doc_evidence"].ToString(), img_doc_evid_pro, anc_doc_evid_pro);
                        lbtn_doc_evid_pro.Visible = true;
                    }
                    else { img_doc_evid_pro.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_govt_per_export_to_india"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_govt_per_export_to_india"].ToString(), img_Govt_per_ecport, anc_Govt_per_ecport);
                        lbtn_Govt_per_ecport.Visible = true;
                    }
                    else { img_Govt_per_ecport.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_audited_bal_sheet_for_last_2_year"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_audited_bal_sheet_for_last_2_year"].ToString(), img_balsheet_pro_loss, anc_balsheet_pro_loss);
                        lbtn_balsheet_pro_loss.Visible = true;
                    }
                    else { img_balsheet_pro_loss.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_anuual_turnover_in_US"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_anuual_turnover_in_US"].ToString(), img_turnover_inUS, anc_turnover_inUS);
                        lbtn_turnover_inUS.Visible = true;
                    }
                    else { img_turnover_inUS.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_5_major_order"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_5_major_order"].ToString(), img_five_order_cust, anc_five_order_cust);
                        lbtn_five_order_cust.Visible = true;
                    }
                    else { img_five_order_cust.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_performance_report"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_performance_report"].ToString(), img_per_report, anc_per_report);
                        lbtn_per_report.Visible = true;
                    }
                    else { img_per_report.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_list_of_plant_and_machineries"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_list_of_plant_and_machineries"].ToString(), img_list_plant_manu, anc_list_plant_manu);
                        lbtn_list_plant_manu.Visible = true;
                    }
                    else { img_list_plant_manu.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_list_of_quality_control"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_list_of_quality_control"].ToString(), img_qc_instruments, anc_qc_instruments);
                        lbtn_qc_instruments.Visible = true;
                    }
                    else { img_qc_instruments.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_list_of_product_services"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_list_of_product_services"].ToString(), img_list_prod_services, anc_list_prod_services);
                        lbtn_list_prod_services.Visible = true;
                    }
                    else { img_list_prod_services.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_name_and_desg"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_name_and_desg"].ToString(), img_business_mdl, anc_business_mdl);
                        lbtn_business_mdl.Visible = true;
                    }
                    else { img_business_mdl.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_confirmation_letter"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_confirmation_letter"].ToString(), img_Lloyds_dnv_bv, anc_Lloyds_dnv_bv);
                        lbtn_Lloyds_dnv_bv.Visible = true;
                    }
                    else { img_Lloyds_dnv_bv.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_letter_period_of_contract"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_letter_period_of_contract"].ToString(), img_auth_agencies, anc_auth_agencies);
                        lbtn_auth_agencies.Visible = true;
                    }
                    else { img_auth_agencies.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_letter_tech_used"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_letter_tech_used"].ToString(), img_manu_pro_nature, anc_manu_pro_nature);
                        lbtn_manu_pro_nature.Visible = true;
                    }
                    else { img_manu_pro_nature.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_write_up_inspection"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_write_up_inspection"].ToString(), img_brief_inspection, anc_brief_inspection);
                        lbtn_brief_inspection.Visible = true;
                    }
                    else { img_brief_inspection.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_declaration_by_firm"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_declaration_by_firm"].ToString(), img_dec_firm_company, anc_dec_firm_company);
                        lbtn_dec_firm_company.Visible = true;

                    }
                    else { img_dec_firm_company.Visible = false; }
                    if (ds.Tables[0].Rows[0]["vendor_foreign_letter_director_insert_in_india"].ToString() != "")
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_letter_director_insert_in_india"].ToString(), img_interest_india, anc_interest_india);
                        lbtn_interest_india.Visible = true;
                    }
                    else { img_interest_india.Visible = false; }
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

    #region Validation Files Upload
    public void Get_Visible_Status()
    {
        try
        {
            DataSet ds = new DataSet();
            if (Session["login_vendor_id"].ToString() != null || Session["login_user_cat"].ToString() != null)
            {
                string vendor_type = Session["login_vendor_type"].ToString();
                if (vendor_type == "2")
                {
                    lbl_finance.Text = "2";
                    lbl_original.Text = "3";
                    legal.Visible = false;
                }
                else
                {
                    legal.Visible = true;
                }
                int id = Convert.ToInt32(Session["login_vendor_id"].ToString());
                ds = objuser.Get_userdetails_after_login(id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string nature_of_bussiness = ds.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString();
                    string industry_type = ds.Tables[0].Rows[0]["login_Industry_type"].ToString();
                    tr_page = "Original_Documents.aspx";
                    ds = objfield.Get_Tr_Visible_True(vendor_type, nature_of_bussiness, industry_type, tr_page);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                        {
                            string tr_name_true = ds.Tables[0].Rows[i]["tr_table"].ToString();
                            switch (tr_name_true)
                            {
                                case "tr_tech_pro_services":
                                    {
                                        tr_tech_pro_services.Visible = true;
                                        break;
                                    }
                                case "tr_par_cert":
                                    {
                                        tr_par_cert.Visible = true;
                                        break;
                                    }
                                case "tr_MSME_cert":
                                    {
                                        tr_MSME_cert.Visible = true;
                                        break;
                                    }
                                case "tr_NSIC_cert":
                                    {
                                        tr_NSIC_cert.Visible = true;
                                        break;
                                    }
                                case "tr_Incorporation":
                                    {
                                        tr_Incorporation.Visible = true;
                                        break;
                                    }
                                case "tr_mem_Association":
                                    {
                                        tr_mem_Association.Visible = true;
                                        break;
                                    }
                                case "tr_Indian_Public_Sector":
                                    {
                                        tr_Indian_Public_Sector.Visible = true;
                                        break;
                                    }
                                case "tr_doc_evid_pro":
                                    {
                                        tr_doc_evid_pro.Visible = true;
                                        break;
                                    }
                                case "tr_Govt_per_ecport":
                                    {
                                        tr_Govt_per_ecport.Visible = true;
                                        break;
                                    }
                                case "tr_balsheet_pro_loss":
                                    {
                                        tr_balsheet_pro_loss.Visible = true;
                                        break;
                                    }
                                case "tr_turnover_inUS":
                                    {
                                        tr_turnover_inUS.Visible = true;
                                        break;
                                    }
                                case "tr_five_order_cust":
                                    {
                                        tr_five_order_cust.Visible = true;
                                        break;
                                    }
                                case "tr_per_report":
                                    {
                                        tr_per_report.Visible = true;
                                        break;
                                    }
                                case "tr_list_plant_manu":
                                    {
                                        tr_list_plant_manu.Visible = true;
                                        break;
                                    }
                                case "tr_qc_instruments":
                                    {
                                        tr_qc_instruments.Visible = true;
                                        break;
                                    }
                                case "tr_list_prod_services":
                                    {
                                        tr_list_prod_services.Visible = true;
                                        break;
                                    }
                                case "tr_business_mdl":
                                    {
                                        tr_business_mdl.Visible = true;
                                        break;
                                    }
                                case "tr_Lloyds_dnv_bv":
                                    {
                                        tr_Lloyds_dnv_bv.Visible = true;
                                        break;
                                    }
                                case "tr_auth_agencies":
                                    {
                                        tr_auth_agencies.Visible = true;
                                        break;
                                    }
                                case "tr_interest_india":
                                    {
                                        tr_interest_india.Visible = true;
                                        break;
                                    }
                                case "tr_manu_pro_nature":
                                    {
                                        tr_manu_pro_nature.Visible = true;
                                        break;
                                    }
                                case "tr_brief_inspection":
                                    {
                                        tr_brief_inspection.Visible = true;
                                        break;
                                    }
                                case "tr_dec_firm_company":
                                    {
                                        tr_dec_firm_company.Visible = true;
                                        break;
                                    }
                                case "tr_cert_govt_psu":
                                    {
                                        tr_cert_govt_psu.Visible = true;
                                        break;
                                    }
                                case "tr_acc_cert_firm":
                                    {
                                        tr_acc_cert_firm.Visible = true;
                                        break;
                                    }
                                case "tr_factory_licence":
                                    {
                                        tr_factory_licence.Visible = true;
                                        break;
                                    }
                                case "tr_shop_est_cert":
                                    {
                                        tr_shop_est_cert.Visible = true;
                                        break;
                                    }
                                case "tr_labor_comm_cert":
                                    {
                                        tr_labor_comm_cert.Visible = true;
                                        break;
                                    }
                                case "tr_drug_license":
                                    {
                                        tr_drug_license.Visible = true;
                                        break;
                                    }
                                case "tr_pwd_elec_con_lic":
                                    {
                                        tr_pwd_elec_con_lic.Visible = true;
                                        break;
                                    }
                                case "tr_boiler_cert":
                                    {
                                        tr_boiler_cert.Visible = true;
                                        break;
                                    }
                                case "tr_Explosives_cert":
                                    {
                                        tr_Explosives_cert.Visible = true;
                                        break;
                                    }
                                case "tr_pan_copy":
                                    {
                                        tr_pan_copy.Visible = true;
                                        break;
                                    }
                                case "tr_vat_reg_cert":
                                    {
                                        tr_vat_reg_cert.Visible = true;
                                        break;
                                    }
                                case "tr_cst_cert":
                                    {
                                        tr_cst_cert.Visible = true;
                                        break;
                                    }
                                case "tr_excise_ert":
                                    {
                                        tr_excise_ert.Visible = true;
                                        break;
                                    }
                                case "tr_service_tax_cert":
                                    {
                                        tr_service_tax_cert.Visible = true;
                                        break;
                                    }
                                case "tr_Income_tax_cert":
                                    {
                                        tr_Income_tax_cert.Visible = true;
                                        break;
                                    }
                                case "tr_Audit_profit_loss":
                                    {
                                        tr_Audit_profit_loss.Visible = true;
                                        break;
                                    }
                                case "tr_turnover_threeyear":
                                    {
                                        tr_turnover_threeyear.Visible = true;
                                        break;
                                    }
                                case "tr_bank_cert":
                                    {
                                        tr_bank_cert.Visible = true;
                                        break;
                                    }
                                case "tr_principal_letter":
                                    {
                                        tr_principal_letter.Visible = true;
                                        break;
                                    }
                                case "tr_major_order_govt":
                                    {
                                        tr_major_order_govt.Visible = true;
                                        break;
                                    }
                                case "tr_performance_cert":
                                    {
                                        tr_performance_cert.Visible = true;
                                        break;
                                    }
                                case "tr_list_plant_man":
                                    {
                                        tr_list_plant_man.Visible = true;
                                        break;
                                    }
                                case "tr_rentrecipt_godown":
                                    {
                                        tr_rentrecipt_godown.Visible = true;
                                        break;
                                    }
                                case "tr_qc_pro_adopted":
                                    {
                                        tr_qc_pro_adopted.Visible = true;
                                        break;
                                    }
                                case "tr_dgqa_agencies":
                                    {
                                        tr_dgqa_agencies.Visible = true;
                                        break;
                                    }
                                case "tr_mdl_purchase":
                                    {
                                        tr_mdl_purchase.Visible = true;
                                        break;
                                    }
                                case "tr_dtion_per_firm":
                                    {
                                        tr_dtion_per_firm.Visible = true;
                                        break;
                                    }
                                case "tr_blaklistby_govt":
                                    {
                                        tr_blaklistby_govt.Visible = true;
                                        break;
                                    }
                                case "tr_govt_dept_public":
                                    {
                                        tr_govt_dept_public.Visible = true;
                                        break;
                                    }
                                case "tr_mdl_personnel_servent":
                                    {
                                        tr_mdl_personnel_servent.Visible = true;
                                        break;
                                    }
                                case "tr_contractor_mdl_work":
                                    {
                                        tr_contractor_mdl_work.Visible = true;
                                        break;
                                    }
                                case "tr_contractor_mdl":
                                    {
                                        tr_contractor_mdl.Visible = true;
                                        break;
                                    }
                                case "tr_relative_par_firm":
                                    {
                                        tr_relative_par_firm.Visible = true;
                                        break;
                                    }
                                case "tr_doc49":
                                    {
                                        tr_doc49.Visible = true;
                                        break;
                                    }
                                default:
                                    {
                                        break;
                                    }
                            }
                        }
                    }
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
    #endregion

    public string Upload_valid_upto_date(string file_type, string file_valid_upto_date)
    {
        string msg = "";
        int Id = Convert.ToInt32(Session["login_vendor_id"].ToString());
        Update_file[0] = vendor.DateConvertmmddyyyy(file_valid_upto_date.ToString());
        Update_file[1] = file_type.ToString();
        Update_file[2] = Id.ToString();
        msg = objfield.File_Valid_upto_date(Update_file);
        return msg;
    }

    private string getfile(FileUpload Filecontrol)
    {
        try
        {
            string file = "";
            string fpath = "";
            int Id = Convert.ToInt32(Session["login_vendor_id"].ToString());
            ds = objfield.Get_file_extenstion();
            file = Filecontrol.PostedFile.FileName;
            if (Filecontrol.PostedFile.ContentLength < 4194304)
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
                        Filecontrol.PostedFile.SaveAs(fpath);
                        return file;
                    }
                    else
                    {
                        return "2";
                    }
                }
            }
            else
            {
                return "3";
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
        return "";
    }

    public string Upload_files(string photo_name, FileUpload file_upload)
    {
        string msg = "";
        string photo = "";
        int Id = Convert.ToInt32(Session["login_vendor_id"].ToString());
        if (file_upload.HasFile)
        {
            photo = getfile(file_upload);
            if (photo == "3")
            {
                success.Visible = false;
                error.Visible = true;
                lbl_error.Text = MessageModel.File_Size;
                return msg = "";
            }
            else if (photo == "2")
            {
                success.Visible = false;
                error.Visible = true;
                lbl_error.Text = MessageModel.Invalid_file;
                return msg = "";

            }
            else
            {
                Update_file[0] = photo.ToString();
                Update_file[1] = photo_name.ToString(); ;
                Update_file[2] = Id.ToString();
                msg = objfield.File_update(Update_file);
                Get_Original_Document_Info();
                if (msg == "1")
                {
                    error.Visible = false;
                    success.Visible = true;
                }
            }
        }
        return msg;
    }

    #region Upload Files

    protected void btn_tech_pro_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_tech_pro_services;
            str = Upload_files("Technical leaflets", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_tech_pro.Visible = true;
                Get_Original_Document_Info();
                Img_tech_pro.Visible = true;
                anc_tech_pro.Visible = true;
                Image1.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_par_cert_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_par_cert;
            str = Upload_files("par_cert", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_par_cert.Visible = true;
                Get_Original_Document_Info();
                img_par_cert.Visible = true;
                anc_par_cert.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_MSME_cert_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_MSME_cert;
            str = Upload_files("MSME_cert", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_MSME_cert.Visible = true;
                Get_Original_Document_Info();
                img_MSME_cert.Visible = true;
                anc_MSME_cert.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_NSIC_cert_Click(object sender, EventArgs e)
    {
        try
        {
            if (txt_NSIC_cert.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Update", "alert('Please Select Valid Upto Date...');", true);
                return;
            }
            FileUpload file = new FileUpload();
            file = Fup_NSIC_cert;
            str = Upload_valid_upto_date("NSIC_cert", txt_NSIC_cert.Text);
            str = Upload_files("NSIC_cert", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_NSIC_cert.Visible = true; Get_Original_Document_Info();
                img_NSIC_cert.Visible = true;
                anc_NSIC_cert.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_Incorporation_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_Incorporation;
            str = Upload_files("Incorporation", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_Incorporation.Visible = true; Get_Original_Document_Info();
                img_Incorporation.Visible = true;
                anc_Incorporation.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_mem_Association_Click(object sender, EventArgs e)
    {

        try
        {
            FileUpload file = new FileUpload();
            file = Fup_mem_Association;
            str = Upload_files("mem_Association", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_mem_Association.Visible = true; Get_Original_Document_Info();
                img_mem_Association.Visible = true;
                anc_mem_Association.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_Indian_Public_Sector_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_Indian_Public_Sector;
            str = Upload_files("Indian_Public_Sector", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_Indian_Public_Sector.Visible = true; Get_Original_Document_Info();
                img_Indian_Public_Sector.Visible = true;
                anc_Indian_Public_Sector.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_doc_evid_pro_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_doc_evid_pro;
            str = Upload_files("doc_evid_pro", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_doc_evid_pro.Visible = true; Get_Original_Document_Info();
                img_doc_evid_pro.Visible = true;
                anc_doc_evid_pro.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_Govt_per_ecport_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_Govt_per_ecport;
            str = Upload_files("Govt_per_ecport", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_Govt_per_ecport.Visible = true; Get_Original_Document_Info();
                img_Govt_per_ecport.Visible = true;
                anc_Govt_per_ecport.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_balsheet_pro_loss_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_balsheet_pro_loss;
            str = Upload_files("balsheet_pro_loss", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_Govt_per_ecport.Visible = true; Get_Original_Document_Info();
                img_Govt_per_ecport.Visible = true;
                anc_Govt_per_ecport.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_turnover_inUS_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_turnover_inUS;
            str = Upload_files("turnover_inUS", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_turnover_inUS.Visible = true; Get_Original_Document_Info();
                img_turnover_inUS.Visible = true;
                anc_turnover_inUS.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_five_order_cust_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_five_order_cust;
            str = Upload_files("five_order_cust", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_five_order_cust.Visible = true; Get_Original_Document_Info();
                img_five_order_cust.Visible = true;
                anc_five_order_cust.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_per_report_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_per_report;
            str = Upload_files("per_report", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_per_report.Visible = true; Get_Original_Document_Info();
                img_per_report.Visible = true;
                anc_per_report.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_list_plant_manu_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_list_plant_manu;
            str = Upload_files("list_plant_manu", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_list_plant_manu.Visible = true; Get_Original_Document_Info();
                img_list_plant_manu.Visible = true;
                anc_list_plant_manu.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_qc_instruments_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_qc_instruments;
            str = Upload_files("qc_instruments", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_qc_instruments.Visible = true; Get_Original_Document_Info();
                img_qc_instruments.Visible = true;
                anc_qc_instruments.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_list_prod_services_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_list_prod_services;
            str = Upload_files("list_prod_services", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_list_prod_services.Visible = true; Get_Original_Document_Info();
                img_list_prod_services.Visible = true;
                anc_list_prod_services.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_business_mdl_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_business_mdl;
            str = Upload_files("business_mdl", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_business_mdl.Visible = true; Get_Original_Document_Info();
                img_business_mdl.Visible = true;
                anc_business_mdl.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_Lloyds_dnv_bv_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_Lloyds_dnv_bv;
            str = Upload_files("Lloyds_dnv_bv", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_Lloyds_dnv_bv.Visible = true; Get_Original_Document_Info();
                img_Lloyds_dnv_bv.Visible = true;
                anc_Lloyds_dnv_bv.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_auth_agencies_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_auth_agencies;
            str = Upload_files("auth_agencies", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_auth_agencies.Visible = true; Get_Original_Document_Info();
                img_auth_agencies.Visible = true;
                anc_auth_agencies.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_interest_india_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_interest_india;
            str = Upload_files("interest_india", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_interest_india.Visible = true; Get_Original_Document_Info();
                img_interest_india.Visible = true;
                anc_interest_india.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_manu_pro_nature_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_manu_pro_nature;
            str = Upload_files("manu_pro_nature", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_manu_pro_nature.Visible = true; Get_Original_Document_Info();
                img_manu_pro_nature.Visible = true;
                anc_manu_pro_nature.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_brief_inspection_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_brief_inspection;
            str = Upload_files("brief_inspection", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_brief_inspection.Visible = true; Get_Original_Document_Info();
                img_brief_inspection.Visible = true;
                anc_brief_inspection.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_dec_firm_company_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_dec_firm_company;
            str = Upload_files("dec_firm_company", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_dec_firm_company.Visible = true; Get_Original_Document_Info();
                img_dec_firm_company.Visible = true;
                anc_dec_firm_company.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_cert_govt_psu_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_cert_govt_psu;
            str = Upload_files("cert_govt_psu", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_cert_govt_psu.Visible = true; Get_Original_Document_Info();
                img_cert_govt_psu.Visible = true;
                anc_cert_govt_psu.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_acc_cert_firm_Click(object sender, EventArgs e)
    {
        try
        {
            if (txt_acc_cert_firm.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Update", "alert('Please Select Valid Upto Date...');", true);
                return;
            }
            FileUpload file = new FileUpload();
            file = Fup_acc_cert_firm;
            str = Upload_valid_upto_date("acc_cert_firm", txt_acc_cert_firm.Text);
            str = Upload_files("acc_cert_firm", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_acc_cert_firm.Visible = true; Get_Original_Document_Info();
                img_acc_cert_firm.Visible = true;
                anc_acc_cert_firm.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_factory_licence_Click(object sender, EventArgs e)
    {
        try
        {
            if (txt_factory_licence.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Update", "alert('Please Select Valid Upto Date...');", true);
                return;
            }

            FileUpload file = new FileUpload();
            file = Fup_factory_licence;
            str = Upload_valid_upto_date("factory_licence", txt_factory_licence.Text);
            str = Upload_files("factory_licence", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_factory_licence.Visible = true; Get_Original_Document_Info();
                img_factory_licence.Visible = true;
                anc_factory_licence.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_shop_est_cert_Click(object sender, EventArgs e)
    {
        try
        {
            if (txt_shop_est_cert.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Update", "alert('Please Select Valid Upto Date...');", true);
                return;
            }
            FileUpload file = new FileUpload();
            file = Fup_shop_est_cert;
            str = Upload_valid_upto_date("shop_est_cert", txt_shop_est_cert.Text);
            str = Upload_files("shop_est_cert", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_shop_est_cert.Visible = true; Get_Original_Document_Info();
                img_shop_est_cert.Visible = true;
                anc_shop_est_cert.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_labor_comm_cert_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_labor_comm_cert;
            str = Upload_files("labor_comm_cert", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_labor_comm_cert.Visible = true; Get_Original_Document_Info();
                img_labor_comm_cert.Visible = true;
                anc_labor_comm_cert.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_drug_license_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_drug_license;
            str = Upload_files("drug_license", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_drug_license.Visible = true; Get_Original_Document_Info();
                img_drug_license.Visible = true;
                anc_drug_license.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_pwd_elec_con_lic_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_pwd_elec_con_lic;
            str = Upload_files("pwd_elec_con_lic", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_pwd_elec_con_lic.Visible = true; Get_Original_Document_Info();
                img_pwd_elec_con_lic.Visible = true;
                anc_pwd_elec_con_lic.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_boiler_cert_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_boiler_cert;
            str = Upload_files("boiler_cert", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_boiler_cert.Visible = true; Get_Original_Document_Info();
                img_boiler_cert.Visible = true;
                anc_boiler_cert.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_Explosives_cert_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_Explosives_cert;
            str = Upload_files("Explosives_cert", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_Explosives_cert.Visible = true; Get_Original_Document_Info();
                img_Explosives_cert.Visible = true;
                anc_Explosives_cert.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_pan_copy_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_pan_copy;
            str = Upload_files("pan_copy", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_pan_copy.Visible = true; Get_Original_Document_Info();
                img_pan_copy.Visible = true;
                anc_pan_copy.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_vat_reg_cert_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_vat_reg_cert;
            str = Upload_files("vat_reg_cert", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_vat_reg_cert.Visible = true; Get_Original_Document_Info();
                img_vat_reg_cert.Visible = true;
                anc_vat_reg_cert.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_cst_cert_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_cst_cert;
            str = Upload_files("cst_cert", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_cst_cert.Visible = true; Get_Original_Document_Info();
                img_cst_cert.Visible = true;
                anc_cst_cert.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_excise_ert_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_excise_ert;
            str = Upload_files("excise_ert", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_excise_ert.Visible = true; Get_Original_Document_Info();
                img_excise_ert.Visible = true;
                anc_excise_ert.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_service_tax_cert_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_service_tax_cert;
            str = Upload_files("service_tax_cert", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_service_tax_cert.Visible = true; Get_Original_Document_Info();
                img_service_tax_cert.Visible = true;
                anc_service_tax_cert.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_Income_tax_cert_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_Income_tax_cert;
            str = Upload_files("Income_tax_cert", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_Income_tax_cert.Visible = true; Get_Original_Document_Info();
                img_Income_tax_cert.Visible = true;
                anc_Income_tax_cert.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_Audit_profit_loss_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_Audit_profit_loss;
            str = Upload_files("Audit_profit_loss", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_Audit_profit_loss.Visible = true; Get_Original_Document_Info();
                img_Audit_profit_loss.Visible = true;
                anc_Audit_profit_loss.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_turnover_threeyear_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_turnover_threeyear;
            str = Upload_files("turnover_threeyear", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_turnover_threeyear.Visible = true; Get_Original_Document_Info();
                img_turnover_threeyear.Visible = true;
                anc_turnover_threeyear.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_bank_cert_Click(object sender, EventArgs e)
    {
        try
        {
            if (txt_bank_cert.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Update", "alert('Please Select Valid Upto Date...');", true);
                return;
            }

            FileUpload file = new FileUpload();
            file = Fup_bank_cert;
            str = Upload_valid_upto_date("bank_cert", txt_bank_cert.Text);
            str = Upload_files("bank_cert", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_bank_cert.Visible = true; Get_Original_Document_Info();
                img_bank_cert.Visible = true;
                anc_bank_cert.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_principal_letter_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_principal_letter;
            str = Upload_files("principal_letter", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_principal_letter.Visible = true; Get_Original_Document_Info();
                img_principal_letter.Visible = true;
                anc_principal_letter.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_major_order_govt_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_major_order_govt;
            str = Upload_files("major_order_govt", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_major_order_govt.Visible = true; Get_Original_Document_Info();
                img_major_order_govt.Visible = true;
                anc_major_order_govt.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_performance_cert_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_performance_cert;
            str = Upload_files("performance_cert", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_performance_cert.Visible = true; Get_Original_Document_Info();
                img_performance_cert.Visible = true;
                anc_performance_cert.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_list_plant_man_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_list_plant_man;
            str = Upload_files("list_plant_man", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_list_plant_man.Visible = true; Get_Original_Document_Info();
                img_list_plant_man.Visible = true;
                anc_list_plant_man.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_rentrecipt_godown_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_rentrecipt_godown;
            str = Upload_files("rentrecipt_godown", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_rentrecipt_godown.Visible = true; Get_Original_Document_Info();
                img_rentrecipt_godown.Visible = true;
                anc_rentrecipt_godown.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_qc_pro_adopted_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_qc_pro_adopted;
            str = Upload_files("qc_pro_adopted", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_qc_pro_adopted.Visible = true; Get_Original_Document_Info();
                img_qc_pro_adopted.Visible = true;
                anc_qc_pro_adopted.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_dgqa_agencies_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_dgqa_agencies;
            str = Upload_files("dgqa_agencies", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_dgqa_agencies.Visible = true; Get_Original_Document_Info();
                img_dgqa_agencies.Visible = true;
                anc_dgqa_agencies.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_mdl_purchase_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_mdl_purchase;
            str = Upload_files("mdl_purchase", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_mdl_purchase.Visible = true; Get_Original_Document_Info();
                img_mdl_purchase.Visible = true;
                anc_mdl_purchase.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_dtion_per_firm_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_dtion_per_firm;
            str = Upload_files("dtion_per_firm", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_dtion_per_firm.Visible = true; Get_Original_Document_Info();
                img_dtion_per_firm.Visible = true;
                anc_dtion_per_firm.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_blaklistby_govt_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_blaklistby_govt;
            str = Upload_files("blaklistby_govt", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_blaklistby_govt.Visible = true; Get_Original_Document_Info();
                img_blaklistby_govt.Visible = true;
                anc_blaklistby_govt.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_govt_dept_public_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_govt_dept_public;
            str = Upload_files("govt_dept_public", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_govt_dept_public.Visible = true; Get_Original_Document_Info();
                img_govt_dept_public.Visible = true;
                anc_govt_dept_public.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_mdl_personnel_servent_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_mdl_personnel_servent;
            str = Upload_files("mdl_personnel_servent", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_mdl_personnel_servent.Visible = true; Get_Original_Document_Info();
                img_mdl_personnel_servent.Visible = true;
                anc_mdl_personnel_servent.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_contractor_mdl_work_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_contractor_mdl_work;
            str = Upload_files("contractor_mdl_work", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_contractor_mdl_work.Visible = true; Get_Original_Document_Info();
                img_contractor_mdl_work.Visible = true;
                anc_contractor_mdl_work.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_contractor_mdl_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_contractor_mdl;
            str = Upload_files("contractor_mdl", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_contractor_mdl.Visible = true; Get_Original_Document_Info();
                img_contractor_mdl.Visible = true;
                anc_contractor_mdl.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void btn_relative_par_firm_Click(object sender, EventArgs e)
    {
        try
        {
            FileUpload file = new FileUpload();
            file = Fup_relative_par_firm;
            str = Upload_files("relative_par_firm", file);
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_upload_suc;
                lbtn_relative_par_firm.Visible = true; Get_Original_Document_Info();
                img_relative_par_firm.Visible = true;
                anc_relative_par_firm.Visible = true;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    #endregion

    #region Remove Files

    protected void lbtn_tech_pro_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("Technical leaflets");
            if (str == "1")
            {
                lbtn_tech_pro.Visible = false;
                Image1.Visible = false;
                lbl_success.Text = MessageModel.File_remove;
                Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_dec_firm_company_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("dec_firm_company");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_dec_firm_company.Visible = false;
                Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_par_cert_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("par_cert");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_par_cert.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_MSME_cert_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("MSME_cert");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_MSME_cert.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_NSIC_cert_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("NSIC_cert");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_NSIC_cert.Visible = false; Get_Original_Document_Info();

                Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_Incorporation_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("Incorporation");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_Incorporation.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }

    }
    protected void lbtn_mem_Association_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("mem_Association");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_mem_Association.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_Indian_Public_Sector_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("Indian_Public_Sector");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_Indian_Public_Sector.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_doc_evid_pro_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("doc_evid_pro");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_doc_evid_pro.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_Govt_per_ecport_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("Govt_per_ecport");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_Govt_per_ecport.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_balsheet_pro_loss_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("balsheet_pro_loss");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_balsheet_pro_loss.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_turnover_inUS_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("turnover_inUS");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_turnover_inUS.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_five_order_cust_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("five_order_cust");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_five_order_cust.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_per_report_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("per_report");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_per_report.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_list_plant_manu_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("list_plant_man");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_list_plant_manu.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_qc_instruments_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("qc_instruments");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_qc_instruments.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_list_prod_services_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("list_prod_services");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_list_prod_services.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_business_mdl_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("business_mdl");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_business_mdl.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_Lloyds_dnv_bv_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("Lloyds_dnv_bv");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_Lloyds_dnv_bv.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_auth_agencies_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("auth_agencies");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_auth_agencies.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_interest_india_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("interest_india");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_interest_india.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_manu_pro_nature_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("manu_pro_nature");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_manu_pro_nature.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_brief_inspection_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("brief_inspection");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_brief_inspection.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_cert_govt_psu_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("cert_govt_psu");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_cert_govt_psu.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_acc_cert_firm_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("acc_cert_firm");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_acc_cert_firm.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_factory_licence_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("factory_licence");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_factory_licence.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_shop_est_cert_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("shop_est_cert");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_shop_est_cert.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_labor_comm_cert_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("labor_comm_cert");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_labor_comm_cert.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_drug_license_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("drug_license");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_drug_license.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_pwd_elec_con_lic_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("pwd_elec_con_lic");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_pwd_elec_con_lic.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_boiler_cert_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("boiler_cert");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_boiler_cert.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_Explosives_cert_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("Explosives_cert");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_Explosives_cert.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_pan_copy_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("pan_copy");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_pan_copy.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_vat_reg_cert_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("vat_reg_cert");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_vat_reg_cert.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_cst_cert_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("cst_cert");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_cst_cert.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_excise_ert_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("excise_ert");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_excise_ert.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_service_tax_cert_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("service_tax_cert");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_service_tax_cert.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_Income_tax_cert_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("Income_tax_cert");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_Income_tax_cert.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_Audit_profit_loss_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("Audit_profit_loss");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_Audit_profit_loss.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_turnover_threeyear_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("turnover_threeyear");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_turnover_threeyear.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_bank_cert_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("bank_cert");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_bank_cert.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_principal_letter_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("principal_letter");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_principal_letter.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_major_order_govt_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("major_order_govt");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_major_order_govt.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_performance_cert_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("performance_cert");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_performance_cert.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_list_plant_man_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("list_plant_man");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_list_plant_man.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_rentrecipt_godown_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("rentrecipt_godown");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_rentrecipt_godown.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_qc_pro_adopted_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("qc_pro_adopted");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_qc_pro_adopted.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_dgqa_agencies_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("dgqa_agencies");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_dgqa_agencies.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_mdl_purchase_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("mdl_purchase");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_mdl_purchase.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_dtion_per_firm_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("dtion_per_firm");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_dtion_per_firm.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_blaklistby_govt_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("blaklistby_govt");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_blaklistby_govt.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_govt_dept_public_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("govt_dept_public");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_govt_dept_public.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_mdl_personnel_servent_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("mdl_personnel_servent");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_mdl_personnel_servent.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_contractor_mdl_work_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("contractor_mdl_work");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_contractor_mdl_work.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_contractor_mdl_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("contractor_mdl");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_contractor_mdl.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void lbtn_relative_par_firm_Click(object sender, EventArgs e)
    {
        try
        {
            str = Remove_files("relative_par_firm");
            if (str == "1")
            {
                lbl_success.Text = MessageModel.File_remove;
                lbtn_relative_par_firm.Visible = false; Get_Original_Document_Info();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #endregion

    [System.Web.Services.WebMethod]
    public static string DateCheck(string sel_date, string follow_up_date)
    {
        string[] tempdate = sel_date.Split('/');
        string date1 = "";
        if (tempdate.Length == 3)
        {
            string dd = tempdate[0];
            string mm = tempdate[1];
            string yy = tempdate[2];
            yy = yy.Substring(0, 4);
            date1 = mm + "/" + dd + "/" + yy;
        }
        tempdate = follow_up_date.Split('/');
        string date2 = "";
        if (tempdate.Length == 3)
        {
            string dd = tempdate[0];
            string mm = tempdate[1];
            string yy = tempdate[2];
            yy = yy.Substring(0, 4);
            date2 = mm + "/" + dd + "/" + yy;
        }
        string msg = "";
        DateTime selDate = Convert.ToDateTime(date1);
        DateTime followUpDate = Convert.ToDateTime(date2);
        if (selDate < followUpDate)
        {
            msg = "Invalid date";
        }
        return msg;

    }

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            int c = Update_data();
            if (c == 0)
            {
                success.Visible = false;
                error.Visible = true;
                lbl_error.Text = MessageModel.Mandatory;
                return;
            }
            else
            {
                object[] update = new object[2];
                if (Session["login_vendor_id"] != null)
                {
                    update[0] = Session["login_vendor_id"].ToString();
                    string msg = objOrgDoc.Update_Status(update);
                    if (Convert.ToInt32(msg) > 0)
                    {
                        success.Visible = true;
                        error.Visible = false;
                        lbl_success.Text = MessageModel.Add;
                        #region TransactionLog
                        object[] transaction = new object[10];
                        transaction[0] = "dbo.tbl_vendor_original_documents";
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
                        if (msg1 == "1")
                        {
                            error.Visible = false;
                            success.Visible = true;
                            lbl_success.Text = MessageModel.save_message;
                        }
                        #endregion
                    }
                }
                else
                {
                    Response.Redirect("index.aspx", false);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private int Update_data()
    {
        try
        {
            if (tr_tech_pro_services.Visible == true && lbtn_tech_pro.Visible != true)
            {
                return 0;
            }
            else if (tr_par_cert.Visible == true && lbtn_par_cert.Visible != true)
            {
                return 0;
            }

            else if (tr_Incorporation.Visible == true && lbtn_Incorporation.Visible != true)
            {
                return 0;
            }
            else if (tr_mem_Association.Visible == true && lbtn_mem_Association.Visible != true)
            {
                return 0;
            }
            else if (tr_doc_evid_pro.Visible == true && lbtn_doc_evid_pro.Visible != true)
            {
                return 0;
            }
            else if (tr_Govt_per_ecport.Visible == true && lbtn_Govt_per_ecport.Visible != true)
            {
                return 0;
            }
            else if (tr_balsheet_pro_loss.Visible == true && lbtn_balsheet_pro_loss.Visible != true)
            {
                return 0;
            }
            else if (tr_turnover_inUS.Visible == true && lbtn_turnover_inUS.Visible != true)
            {
                return 0;
            }
            else if (tr_five_order_cust.Visible == true && lbtn_five_order_cust.Visible != true)
            {
                return 0;
            }
            else if (tr_per_report.Visible == true && lbtn_per_report.Visible != true)
            {
                return 0;
            }
            else if (tr_list_plant_manu.Visible == true && lbtn_list_plant_manu.Visible != true)
            {
                return 0;
            }
            else if (tr_list_prod_services.Visible == true && lbtn_list_prod_services.Visible != true)
            {
                return 0;
            }
            else if (tr_business_mdl.Visible == true && lbtn_business_mdl.Visible != true)
            {
                return 0;
            }
            else if (tr_Lloyds_dnv_bv.Visible == true && lbtn_Lloyds_dnv_bv.Visible != true)
            {
                return 0;
            }
            else if (tr_interest_india.Visible == true && lbtn_interest_india.Visible != true)
            {
                return 0;
            }
            else if (tr_manu_pro_nature.Visible == true && lbtn_manu_pro_nature.Visible != true)
            {
                return 0;
            }
            else if (tr_dec_firm_company.Visible == true && lbtn_dec_firm_company.Visible != true)
            {
                return 0;
            }
            else if (tr_cert_govt_psu.Visible == true && lbtn_cert_govt_psu.Visible != true)
            {
                return 0;
            }
            else if (tr_dec_firm_company.Visible == true && lbtn_dec_firm_company.Visible != true)
            {
                return 0;
            }
            else if (tr_acc_cert_firm.Visible == true && lbtn_acc_cert_firm.Visible != true)
            {
                return 0;
            }
            else if (tr_factory_licence.Visible == true && lbtn_factory_licence.Visible != true)
            {
                return 0;
            }
            else if (tr_shop_est_cert.Visible == true && lbtn_shop_est_cert.Visible != true)
            {
                return 0;
            }
            else if (tr_drug_license.Visible == true && lbtn_drug_license.Visible != true)
            {
                return 0;
            }
            else if (tr_pan_copy.Visible == true && lbtn_pan_copy.Visible != true)
            {
                return 0;
            }
            else if (tr_vat_reg_cert.Visible == true && lbtn_vat_reg_cert.Visible != true)
            {
                return 0;
            }
            else if (tr_cst_cert.Visible == true && lbtn_cst_cert.Visible != true)
            {
                return 0;
            }
            else if (tr_service_tax_cert.Visible == true && lbtn_service_tax_cert.Visible != true)
            {
                return 0;
            }
            else if (tr_Income_tax_cert.Visible == true && lbtn_Income_tax_cert.Visible != true)
            {
                return 0;
            }
            else if (tr_Audit_profit_loss.Visible == true && lbtn_Audit_profit_loss.Visible != true)
            {
                return 0;
            }
            else if (tr_turnover_threeyear.Visible == true && lbtn_turnover_threeyear.Visible != true)
            {
                return 0;
            }
            else if (tr_bank_cert.Visible == true && lbtn_bank_cert.Visible != true)
            {
                return 0;
            }
            else if (tr_major_order_govt.Visible == true && lbtn_major_order_govt.Visible != true)
            {
                return 0;
            }
            else if (tr_performance_cert.Visible == true && lbtn_performance_cert.Visible != true)
            {
                return 0;
            }
            else if (tr_dgqa_agencies.Visible == true && lbtn_dgqa_agencies.Visible != true)
            {
                return 0;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
        return 1;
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

}
