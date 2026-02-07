using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using ServiceProvider;
using DataProvider;
using MdlVendor;

public partial class Original_Documents : VendorPortalAdminSession
{
    string str = "";
    IUserModel objuser = new UserModel();
    IEmailTemplates objEmail = new EmailTemplateModel();
    DataSet ds = new DataSet();
    string vendor_type = "";
    string tr_page = "";
    ILegalInforamationModel objlegal = new LegalInforamationModel();
    IFieldLevelDifferenciation objfield = new FieldLevelDifferenciation();
    IOriginalDocument objOrgDoc = new OriginalDocumentInfo();
    string file_icon = "";
    object[] Update_file = new object[3];
    string techfile = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
        try
        {                       
            if (!IsPostBack)
            {
                Check_SQL_Injection();
                if (Session["vendor_id_user"] != null)
                {
                    Get_Visible_Status();
                    Get_Original_Document_Info();
                }
                else
                {
                    Response.Redirect("organization_information.aspx", false);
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
                Response.Redirect("../Error.aspx", false);
                return;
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

    public void Get_Original_Document_Info()
    {
        try
        {
            if (Session["vendor_id_user"] != null)
            {
                DataSet ds = objOrgDoc.GetOriginalDocumentInformation(Convert.ToInt32(Session["vendor_id_user"].ToString()));
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Technical_leaflets"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Technical_leaflets"].ToString(), Img_tech_pro, anc_tech_pro);
                    }
                    else
                    {
                        Img_tech_pro.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_partnership_firm"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_partnership_firm"].ToString(), img_par_cert, anc_par_cert);
                    }
                    else
                    {
                        img_par_cert.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_MSME"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_MSME"].ToString(), img_MSME_cert, anc_MSME_cert);
                    }
                    else
                    {
                        img_MSME_cert.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_NSIC"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_NSIC"].ToString(), img_NSIC_cert, anc_NSIC_cert);
                    }
                    else
                    {
                        img_NSIC_cert.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_NSIC_valid_upto_date"].ToString()))
                    {
                        lbl_NSIC_cert.Text = vendor.DateConvert_to_ddmmyyyy(ds.Tables[0].Rows[0]["vendor_NSIC_valid_upto_date"].ToString());
                    }
                    else
                    {
                        lbl_NSIC_cert_valid_upto.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_PVT_PUB_Company"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_PVT_PUB_Company"].ToString(), img_Incorporation, anc_Incorporation);
                    }
                    else
                    {
                        img_Incorporation.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Association"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Association"].ToString(), img_mem_Association, anc_mem_Association);
                    }
                    else
                    {
                        img_mem_Association.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Defense_PSU_DGQA"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Defense_PSU_DGQA"].ToString(), img_cert_govt_psu, anc_cert_govt_psu);
                    }
                    else
                    {
                        img_cert_govt_psu.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_ISO_Certificate"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_ISO_Certificate"].ToString(), img_acc_cert_firm, anc_acc_cert_firm);
                    }
                    else
                    {
                        img_acc_cert_firm.Visible = false;
                        lbl_acc_cert_firm.Text = "";
                        lbl_acc_cert_firm_valid_upto.Text = "";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_ISO_Certificate_valid_upto_date"].ToString()))
                    {
                        lbl_acc_cert_firm.Text = vendor.DateConvert_to_ddmmyyyy(ds.Tables[0].Rows[0]["vendor_ISO_Certificate_valid_upto_date"].ToString());
                    }
                    else
                    {
                        lbl_acc_cert_firm_valid_upto.Visible = false;
                        lbl_acc_cert_firm_valid_upto.Text = "";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_License"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Factory_License"].ToString(), img_factory_licence, anc_factory_licence);
                    }
                    else
                    {
                        img_factory_licence.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_License_valid_upto_date"].ToString()))
                    {
                        lbl_factory_licence.Text = vendor.DateConvert_to_ddmmyyyy(ds.Tables[0].Rows[0]["vendor_Factory_License_valid_upto_date"].ToString());
                    }
                    else
                    {
                        lbl_factory_licence_valid_upto_date.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Establishment_certi"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Establishment_certi"].ToString(), img_shop_est_cert, anc_shop_est_cert);
                    }
                    else
                    {
                        img_shop_est_cert.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Establishment_certi_valid_up_to_date"].ToString()))
                    {
                        lbl_shop_est_cert.Text = vendor.DateConvert_to_ddmmyyyy(ds.Tables[0].Rows[0]["vendor_Establishment_certi_valid_up_to_date"].ToString());
                    }
                    else
                    {
                        lbl_shop_est_cert_valid_up_to.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Labour_commissioner"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Labour_commissioner"].ToString(), img_labor_comm_cert, anc_labor_comm_cert);
                    }
                    else
                    {
                        img_labor_comm_cert.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Drug_License"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Drug_License"].ToString(), img_drug_license, anc_drug_license);
                    }
                    else
                    {
                        img_drug_license.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_PWD_Electrical_License"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_PWD_Electrical_License"].ToString(), img_pwd_elec_con_lic, anc_pwd_elec_con_lic);
                    }
                    else
                    {
                        img_pwd_elec_con_lic.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Inspectorate_of_Boiler"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Inspectorate_of_Boiler"].ToString(), img_boiler_cert, anc_boiler_cert);
                    }
                    else
                    {
                        img_boiler_cert.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Inspectorate_of_Explosives"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Inspectorate_of_Explosives"].ToString(), img_Explosives_cert, anc_Explosives_cert);
                    }
                    else
                    {
                        img_Explosives_cert.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_PAN_copy"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_PAN_copy"].ToString(), img_pan_copy, anc_pan_copy);
                    }
                    else
                    {
                        img_pan_copy.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_VAT_Certificate"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_VAT_Certificate"].ToString(), img_vat_reg_cert, anc_vat_reg_cert);
                    }
                    else
                    {
                        img_vat_reg_cert.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_CST_Certificate"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_CST_Certificate"].ToString(), img_cst_cert, anc_cst_cert);
                    }
                    else
                    {
                        img_cst_cert.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Excise_Registration_Certificate"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Excise_Registration_Certificate"].ToString(), img_excise_ert, anc_excise_ert);
                    }
                    else
                    {
                        img_excise_ert.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Service_Tax_Certificate"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Service_Tax_Certificate"].ToString(), img_service_tax_cert, anc_service_tax_cert);
                    }
                    else
                    {
                        img_service_tax_cert.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Income_Tax_Returns"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Income_Tax_Returns"].ToString(), img_Income_tax_cert, anc_Income_tax_cert);
                    }
                    else
                    {
                        img_Income_tax_cert.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Audited_Balance_Sheet"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Audited_Balance_Sheet"].ToString(), img_Audit_profit_loss, anc_Audit_profit_loss);
                    }
                    else
                    {
                        img_Audit_profit_loss.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Turn_over"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Turn_over"].ToString(), img_turnover_threeyear, anc_turnover_threeyear);
                    }
                    else
                    {
                        img_turnover_threeyear.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Valid_Bank_Certificate"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Valid_Bank_Certificate"].ToString(), img_bank_cert, anc_bank_cert);
                    }
                    else
                    {
                        img_bank_cert.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Valid_Bank_Certificate_valid_upto_date"].ToString()))
                    {
                        lbl_bank_cert.Text = vendor.DateConvert_to_ddmmyyyy(ds.Tables[0].Rows[0]["vendor_Valid_Bank_Certificate_valid_upto_date"].ToString());
                    }
                    else
                    {
                        lbl_bank_cert_valid_up_to_date.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Valid_Authorization_letter"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Valid_Authorization_letter"].ToString(), img_principal_letter, anc_principal_letter);
                    }
                    else
                    {
                        img_principal_letter.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_5_Major_orders"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_5_Major_orders"].ToString(), img_major_order_govt, anc_major_order_govt);
                    }
                    else
                    {
                        img_major_order_govt.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Performance_Reports"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Performance_Reports"].ToString(), img_performance_cert, anc_performance_cert);
                    }
                    else
                    {
                        img_performance_cert.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_List_of_Plant"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_List_of_Plant"].ToString(), img_list_plant_man, anc_list_plant_man);
                    }
                    else
                    {
                        img_list_plant_man.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Latest_Rent_Receipts"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Latest_Rent_Receipts"].ToString(), img_rentrecipt_godown, anc_rentrecipt_godown);
                    }
                    else
                    {
                        img_rentrecipt_godown.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Quality_control_procedures"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Quality_control_procedures"].ToString(), img_qc_pro_adopted, anc_qc_pro_adopted);
                    }
                    else
                    {
                        img_qc_pro_adopted.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Confirmation_letter"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Confirmation_letter"].ToString(), img_dgqa_agencies, anc_dgqa_agencies);
                    }
                    else
                    {
                        img_dgqa_agencies.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_MDL_Purchase_Orders"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_MDL_Purchase_Orders"].ToString(), img_mdl_purchase, anc_mdl_purchase);
                    }
                    else
                    {
                        img_mdl_purchase.Visible = false;
                    }
                    //if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Declarations"].ToString()))
                    //{
                    //    Get_Icon(ds.Tables[0].Rows[0]["vendor_Declarations"].ToString(), img_dtion_per_firm, anc_dtion_per_firm);
                    //}
                    //else
                    //{
                    //    img_dtion_per_firm.Visible = false;
                    //}
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_information_pertaining_is_correct"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_information_pertaining_is_correct"].ToString(), img_dtion_per_firm, anc_dtion_per_firm);
                    }
                    else
                    {
                        img_dtion_per_firm.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_not_banned_by_any_Govt"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_not_banned_by_any_Govt"].ToString(), img_blaklistby_govt, anc_blaklistby_govt);
                    }
                    else
                    {
                        img_blaklistby_govt.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Proprietor_not_associated"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_Proprietor_not_associated"].ToString(), img_govt_dept_public, anc_govt_dept_public);
                    }
                    else
                    {
                        img_govt_dept_public.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_not_Servants_dismissed"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_not_Servants_dismissed"].ToString(), img_mdl_personnel_servent, anc_mdl_personnel_servent);
                    }
                    else
                    {
                        img_mdl_personnel_servent.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_business_from_MDL_Works"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_business_from_MDL_Works"].ToString(), img_contractor_mdl_work, anc_contractor_mdl_work);
                    }
                    else
                    {
                        img_contractor_mdl_work.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_contractor_more_than_one"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_contractor_more_than_one"].ToString(), img_contractor_mdl, anc_contractor_mdl);
                    }
                    else
                    {
                        img_contractor_mdl.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_proprietary_firms_to_be_attach"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_proprietary_firms_to_be_attach"].ToString(), img_relative_par_firm, anc_relative_par_firm);
                    }
                    else
                    {
                        img_relative_par_firm.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_Reg_certi_from_Indian_pub_sector"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_Reg_certi_from_Indian_pub_sector"].ToString(), img_Indian_Public_Sector, anc_Indian_Public_Sector);
                    }
                    else
                    {
                        img_Indian_Public_Sector.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_doc_evidence"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_doc_evidence"].ToString(), img_doc_evid_pro, anc_doc_evid_pro);
                    }
                    else
                    {
                        img_doc_evid_pro.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_govt_per_export_to_india"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_govt_per_export_to_india"].ToString(), img_Govt_per_ecport, anc_Govt_per_ecport);
                    }
                    else
                    {
                        img_Govt_per_ecport.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_audited_bal_sheet_for_last_2_year"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_audited_bal_sheet_for_last_2_year"].ToString(), img_balsheet_pro_loss, anc_balsheet_pro_loss);
                    }
                    else
                    {
                        img_balsheet_pro_loss.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_anuual_turnover_in_US"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_anuual_turnover_in_US"].ToString(), img_turnover_inUS, anc_turnover_inUS);
                    }
                    else
                    {
                        img_turnover_inUS.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_5_major_order"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_5_major_order"].ToString(), img_five_order_cust, anc_five_order_cust);
                    }
                    else
                    {
                        img_five_order_cust.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_performance_report"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_performance_report"].ToString(), img_per_report, anc_per_report);
                    }
                    else
                    {
                        img_per_report.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_list_of_plant_and_machineries"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_list_of_plant_and_machineries"].ToString(), img_list_plant_manu, anc_list_plant_manu);
                    }
                    else
                    {
                        img_list_plant_manu.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_list_of_quality_control"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_list_of_quality_control"].ToString(), img_qc_instruments, anc_qc_instruments);
                    }
                    else
                    {
                        img_qc_instruments.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_list_of_product_services"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_list_of_product_services"].ToString(), img_list_prod_services, anc_list_prod_services);
                    }
                    else
                    {
                        img_list_prod_services.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_name_and_desg"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_name_and_desg"].ToString(), img_business_mdl, anc_business_mdl);
                    }
                    else
                    {
                        img_business_mdl.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_confirmation_letter"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_confirmation_letter"].ToString(), img_Lloyds_dnv_bv, anc_Lloyds_dnv_bv);
                    }
                    else
                    {
                        img_Lloyds_dnv_bv.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_letter_period_of_contract"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_letter_period_of_contract"].ToString(), img_auth_agencies, anc_auth_agencies);
                    }
                    else
                    {
                        img_auth_agencies.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_letter_tech_used"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_letter_tech_used"].ToString(), img_manu_pro_nature, anc_manu_pro_nature);
                    }
                    else
                    {
                        img_manu_pro_nature.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_write_up_inspection"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_write_up_inspection"].ToString(), img_brief_inspection, anc_brief_inspection);
                    }
                    else
                    {
                        img_brief_inspection.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_declaration_by_firm"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_declaration_by_firm"].ToString(), img_dec_firm_company, anc_dec_firm_company);
                    }
                    else
                    {
                        img_dec_firm_company.Visible = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_letter_director_insert_in_india"].ToString()))
                    {
                        Get_Icon(ds.Tables[0].Rows[0]["vendor_foreign_letter_director_insert_in_india"].ToString(), img_interest_india, anc_interest_india);
                    }
                    else
                    {
                        img_interest_india.Visible = false;
                    }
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

    #region Validation Files Upload
    public void Get_Visible_Status()
    {
        try
        {
            DataSet ds = new DataSet();
            if (Session["vendor_id_user"].ToString() != null)
            {
                int id = Convert.ToInt32(Session["vendor_id_user"].ToString());
                ds = objuser.Get_userdetails_after_login(id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string nature_of_bussiness = ds.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString();
                    string vendor_type = ds.Tables[0].Rows[0]["login_vendor_type"].ToString();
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
                Response.Redirect("organization_information.aspx", false);
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    #endregion
}
