using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Web.Configuration;
using System.Configuration;

public partial class organization_information : VendorPortalUserSession
{
    IUserModel objuser = new UserModel();
    IEmailTemplates objEmail = new EmailTemplateModel();
    DataSet ds = new DataSet();
    IFieldLevelDifferenciation objfield = new FieldLevelDifferenciation();
    ITransactionLog objtransaction = new TransactionLogModel();
    IVendorDocuments objVendor = new Vendor_Documents();
    //new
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
                Field_Level_Validations();
                dispaly_select();
              //  txt_date_comm_business.Attributes.Add("ReadOnly", "ReadOnly");
                if (Session["login_vendor_id"] != null || Session["login_user_cat"] != null)
                {
                    if (Session["login_user_cat"].ToString() == "FOR")
                    {
                        Get_Foregin_Country();
                        tr_dpsu_vendor.Visible = false;
                    }
                    else if (Session["login_user_cat"].ToString() == "IND")
                    {
                        Get_Indigenous_vendor_data();
                    }
                    Showdata();
                    Get_Firm_Registered_Major();
                    Get_Organization_information();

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

    private void dispaly_select()
    {
        try
        {
            ddl_Factory_state.Items.Add(new ListItem("Select", "0"));
            ddl_office_state.Items.Add(new ListItem("Select", "0"));
            ddl_sales_office_state.Items.Add(new ListItem("Select", "0"));
            ddl_warehouse_state.Items.Add(new ListItem("Select", "0"));
            ddl_Sales_Services_state.Items.Add(new ListItem("Select", "0"));
            ddl_Factory_city.Items.Add(new ListItem("Select", "0"));
            ddl_office_city.Items.Add(new ListItem("Select", "0"));
            ddl_Sales_Office_city.Items.Add(new ListItem("Select", "0"));
            ddl_warehouse_city.Items.Add(new ListItem("Select", "0"));
            ddl_Sales_Services_city.Items.Add(new ListItem("Select", "0"));
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public void Get_Organization_information()
    {
        try
        {
            if (Session["login_vendor_id"].ToString() != null)
            {
                DataSet ds = objuser.Get_organization_information_by_vendor_id(Convert.ToInt32(Session["login_vendor_id"].ToString()));
                if (ds.Tables[0].Rows.Count > 0)
                {
                    #region Company / Firm Details

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_name_of_directors"].ToString()))
                    {
                        txt_name_of_director.Text = ds.Tables[0].Rows[0]["vendor_name_of_directors"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_date_of_commencement"].ToString()))
                    {
                        txt_date_comm_business.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["vendor_date_of_commencement"].ToString()).ToString("dd/MM/yyyy"); ;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Items_of_manufacture"].ToString()))
                    {
                        txt_item_manufacture.Text = ds.Tables[0].Rows[0]["vendor_Items_of_manufacture"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_service"].ToString()))
                    {
                        txt_service_reg_sought.Text = ds.Tables[0].Rows[0]["vendor_service"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_Names_of_Proprietors"].ToString()))
                    {
                        txt_name_Proprietors.Text = ds.Tables[0].Rows[0]["vendor_foreign_Names_of_Proprietors"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_Names_of_Partners"].ToString()))
                    {
                        txt_name_Partners.Text = ds.Tables[0].Rows[0]["vendor_foreign_Names_of_Partners"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_company_reg_with"].ToString()))
                    {
                        ddl_company_firm.SelectedValue = ds.Tables[0].Rows[0]["vendor_foreign_company_reg_with"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_Indian_Representative"].ToString()))
                    {
                        txt_Indian_Representative.Text = ds.Tables[0].Rows[0]["vendor_foreign_Indian_Representative"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_name"].ToString()))
                    {
                        txt_Sales_Services_name.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_name"].ToString();
                    }

                    #endregion

                    #region Factory Details

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_address"].ToString()))
                    {
                        txt_Factory_address.Text = ds.Tables[0].Rows[0]["vendor_Factory_address"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_Factory_country"].ToString()))
                    {
                        ddl_Factory_country.SelectedValue = ds.Tables[0].Rows[0]["vendor_foreign_Factory_country"].ToString();
                        Get_Factory_state(Convert.ToInt32(ds.Tables[0].Rows[0]["vendor_foreign_Factory_country"].ToString()));
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_State"].ToString()))
                    {
                        ddl_Factory_state.SelectedValue = ds.Tables[0].Rows[0]["vendor_Factory_State"].ToString();
                        Get_Factory_City(Convert.ToInt32(ds.Tables[0].Rows[0]["vendor_Factory_State"].ToString()));
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_City"].ToString()))
                    {
                        ddl_Factory_city.SelectedValue = ds.Tables[0].Rows[0]["vendor_Factory_City"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_pin_code"].ToString()))
                    {
                        txt_Factory_pincode.Text = ds.Tables[0].Rows[0]["vendor_Factory_pin_code"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_Contact_person"].ToString()))
                    {
                        txt_Factory_contact_person.Text = ds.Tables[0].Rows[0]["vendor_Factory_Contact_person"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_Desg"].ToString()))
                    {
                        txt_Factory_designation.Text = ds.Tables[0].Rows[0]["vendor_Factory_Desg"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_emailid"].ToString()))
                    {
                        txt_Factory_email.Text = ds.Tables[0].Rows[0]["vendor_Factory_emailid"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_ph_no1"].ToString()))
                    {
                        txt_Factory_phoneno.Text = ds.Tables[0].Rows[0]["vendor_Factory_ph_no1"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_fax_no"].ToString()))
                    {
                        txt_Factory_Faxno.Text = ds.Tables[0].Rows[0]["vendor_Factory_fax_no"].ToString();
                    }

                    #endregion

                    #region Registered Office Details

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_address"].ToString()))
                    {
                        txt_office_address.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_address"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_Reg_Office_country"].ToString()))
                    {
                        ddl_office_Country.SelectedValue = ds.Tables[0].Rows[0]["vendor_foreign_Reg_Office_country"].ToString();
                        Get_Office_state(Convert.ToInt32(ds.Tables[0].Rows[0]["vendor_foreign_Reg_Office_country"].ToString()));
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_state"].ToString()))
                    {
                        ddl_office_state.SelectedValue = ds.Tables[0].Rows[0]["vendor_Reg_Office_state"].ToString();
                        Get_office_city(Convert.ToInt32(ds.Tables[0].Rows[0]["vendor_Reg_Office_state"].ToString()));
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_city"].ToString()))
                    {
                        ddl_office_city.SelectedValue = ds.Tables[0].Rows[0]["vendor_Reg_Office_city"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_pin_code"].ToString()))
                    {
                        txt_office_pincode.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_pin_code"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_Contact_person"].ToString()))
                    {
                        txt_office_contactperson.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_Contact_person"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_Desg"].ToString()))
                    {
                        txt_office_designation.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_Desg"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_emailid"].ToString()))
                    {
                        txt_office_email.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_emailid"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_ph_no1"].ToString()))
                    {
                        txt_office_phoneno.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_ph_no1"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_fax_no"].ToString()))
                    {
                        txt_Office_Faxno.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_fax_no"].ToString();
                    }

                    #endregion

                    #region Sales Office / Correspondence Details

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_address"].ToString()))
                    {
                        txt_sale_office_address.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_address"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_sales_Office_country"].ToString()))
                    {
                        ddl_sale_office_country.SelectedValue = ds.Tables[0].Rows[0]["vendor_foreign_sales_Office_country"].ToString();
                        Get_Sales_office_state(Convert.ToInt32(ds.Tables[0].Rows[0]["vendor_foreign_sales_Office_country"].ToString()));
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_state"].ToString()))
                    {
                        ddl_sales_office_state.SelectedValue = ds.Tables[0].Rows[0]["vendor_Sales_Office_state"].ToString();
                        Get_Sales_office_City(Convert.ToInt32(ds.Tables[0].Rows[0]["vendor_Sales_Office_state"].ToString()));
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_city"].ToString()))
                    {
                        ddl_Sales_Office_city.SelectedValue = ds.Tables[0].Rows[0]["vendor_Sales_Office_city"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_pin_code"].ToString()))
                    {
                        txt_sale_office_pincode.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_pin_code"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_Contact_person"].ToString()))
                    {
                        txt_sale_office_Contactperson.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_Contact_person"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_Desg"].ToString()))
                    {
                        txt_sale_office_designation.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_Desg"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_emailid"].ToString()))
                    {
                        txt_sale_office_email.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_emailid"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_ph_no1"].ToString()))
                    {
                        txt_sale_office_phoneno.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_ph_no1"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_fax_no"].ToString()))
                    {
                        txt_sale_office_faxno.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_fax_no"].ToString();
                    }

                    #endregion

                    #region Go Down / Warehouse Details

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_address"].ToString()))
                    {
                        txt_Warehouse_address.Text = ds.Tables[0].Rows[0]["vendor_GoDown_address"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foreign_GoDown_country"].ToString()))
                    {
                        ddl_Warehouse_Country.SelectedValue = ds.Tables[0].Rows[0]["vendor_foreign_GoDown_country"].ToString();
                        Get_Warehouse_state(Convert.ToInt32(ds.Tables[0].Rows[0]["vendor_foreign_GoDown_country"].ToString()));
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_state"].ToString()))
                    {
                        ddl_warehouse_state.SelectedValue = ds.Tables[0].Rows[0]["vendor_GoDown_state"].ToString();
                        Get_Warehouse_City(Convert.ToInt32(ds.Tables[0].Rows[0]["vendor_GoDown_state"].ToString()));
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_city"].ToString()))
                    {
                        ddl_warehouse_city.SelectedValue = ds.Tables[0].Rows[0]["vendor_GoDown_city"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_pin_code"].ToString()))
                    {
                        txt_Warehouse_pincode.Text = ds.Tables[0].Rows[0]["vendor_GoDown_pin_code"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_Contact_person"].ToString()))
                    {
                        txt_Warehouse_contatperoson.Text = ds.Tables[0].Rows[0]["vendor_GoDown_Contact_person"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_Desg"].ToString()))
                    {
                        txt_Warehouse_designation.Text = ds.Tables[0].Rows[0]["vendor_GoDown_Desg"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_emailid"].ToString()))
                    {
                        txt_Warehouse_email.Text = ds.Tables[0].Rows[0]["vendor_GoDown_emailid"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_ph_no1"].ToString()))
                    {
                        txt_Warehouse_phoneno.Text = ds.Tables[0].Rows[0]["vendor_GoDown_ph_no1"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_fax_no"].ToString()))
                    {
                        txt_Warehouse_faxno.Text = ds.Tables[0].Rows[0]["vendor_GoDown_fax_no"].ToString();
                    }

                    #endregion

                    #region Services Stations / Agencies in India

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_name"].ToString()))
                    {
                        txt_Sales_Services_name.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_name"].ToString();
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_country"].ToString()))
                    {
                        ddl_Sales_Services_country.SelectedValue = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_country"].ToString();
                        Get_Sales_Services_state(Convert.ToInt32(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_country"].ToString()));
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_state"].ToString()))
                    {
                        ddl_Sales_Services_state.SelectedValue = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_state"].ToString();
                        Get_Sales_Services_City(Convert.ToInt32(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_state"].ToString()));
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_city"].ToString()))
                    {
                        ddl_Sales_Services_city.SelectedValue = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_city"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vencor_foregin_Agencies_pincode"].ToString()))
                    {
                        txt_Sales_Services_pincode.Text = ds.Tables[0].Rows[0]["vencor_foregin_Agencies_pincode"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_contact_person"].ToString()))
                    {
                        txt_Sales_Services_contactperson.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_contact_person"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_designation"].ToString()))
                    {
                        txt_Sales_Services_designation.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_designation"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_email_id"].ToString()))
                    {
                        txt_Sales_Services_email.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_email_id"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_phone_no1"].ToString()))
                    {
                        txt_Sales_Services_phoneno.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_phone_no1"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_faxno"].ToString()))
                    {
                        txt_Sales_Services_faxno.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_faxno"].ToString();
                    }

                    //Mobile No.

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_mobile_no1"].ToString()))
                    {
                        txt_Factory_mobile_no.Text = ds.Tables[0].Rows[0]["vendor_Factory_mobile_no1"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_mobile_no1"].ToString()))
                    {
                        txt_office_Mobile_no.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_mobile_no1"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_mobile_no1"].ToString()))
                    {
                        txt_sale_office_Mobile_no.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_mobile_no1"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_mobile_no1"].ToString()))
                    {
                        txt_Warehouse_Mobile_no.Text = ds.Tables[0].Rows[0]["vendor_GoDown_mobile_no1"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_mobile_no1"].ToString()))
                    {
                        txt_Sales_Services_Mobile_no.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_mobile_no1"].ToString();
                    }
                    //
                    #endregion

                    #region NEW

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["MSME_Status"].ToString().Trim()))
                    {
                        rbtn_msme_sts.Items.FindByValue(ds.Tables[0].Rows[0]["MSME_Status"].ToString()).Selected = true;
                        if (ds.Tables[0].Rows[0]["MSME_Status"].ToString() == "Y")
                        {
                            tr_category.Visible = true;
                            tr_scst_Sts.Visible = true;
                        }
                        else
                        {
                            tr_category.Visible = false;
                            tr_scst_Sts.Visible = false;
                        }
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["MSME_category"].ToString().Trim()))
                    {
                        rbtn_MSME_category.Items.FindByValue(ds.Tables[0].Rows[0]["MSME_category"].ToString()).Selected = true;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["OwnerSCST_Status"].ToString().Trim()))
                    {
                        rbtn_OwnerSCST.Items.FindByValue(ds.Tables[0].Rows[0]["OwnerSCST_Status"].ToString()).Selected = true;
                    }

                    hf_msme_sts.Value = ds.Tables[0].Rows[0]["MSME_Status"].ToString();
                    hf_MSME_category.Value = ds.Tables[0].Rows[0]["MSME_category"].ToString();
                    hf_OwnerSCST.Value = ds.Tables[0].Rows[0]["OwnerSCST_Status"].ToString();

                    #endregion


                    //new

                    if (ds.Tables[0].Rows[0]["IsAddressSame"].ToString() == "Y")
                    {
                        chk_RegisteredOffice.Checked = true;
                    }
                    else
                    {
                        chk_RegisteredOffice.Checked = false;
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_office_OtherCity"].ToString()))
                    {
                        txt_office_OtherCity.Text = ds.Tables[0].Rows[0]["Vendor_office_OtherCity"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_Factory_OtherCity"].ToString()))
                    {
                        txt_Factory_OtherCity.Text = ds.Tables[0].Rows[0]["Vendor_Factory_OtherCity"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_Sales_Office_OtherCity"].ToString()))
                    {
                        txt_Sales_Office_OtherCity.Text = ds.Tables[0].Rows[0]["Vendor_Sales_Office_OtherCity"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_warehouse_OtherCity"].ToString()))
                    {
                        txt_warehouse_OtherCity.Text = ds.Tables[0].Rows[0]["Vendor_warehouse_OtherCity"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_Sales_Services_OtherCity"].ToString()))
                    {
                        txt_Sales_Services_OtherCity.Text = ds.Tables[0].Rows[0]["Vendor_Sales_Services_OtherCity"].ToString();
                    }
                    Set_OtherCity();
                    //
                    if (hflogin_vendor_type.Value.ToString() == "2")
                    {
                        tr_MSME_sts.Visible = false;
                        tr_category.Visible = false;
                        tr_scst_Sts.Visible = false;
                        fieldset_Godown_warehouse.Visible = false;
                    }
                    if (hf_trader.Value == "1")
                    {
                        tr_MSME_sts.Visible = false;
                        tr_category.Visible = false;
                        tr_scst_Sts.Visible = false;
                    }

                    if (ds.Tables[0].Rows[0]["vendor_org_info_status"].ToString().Trim() == "Y")
                    {
                        href_legal.Attributes.Add("class", "");
                        href_financial_info.Attributes.Add("class", "");
                        href_vendor_doc.Attributes.Add("class", "");
                    }
                    else
                    {
                        href_legal.Attributes.Add("class", "not-active");
                        href_financial_info.Attributes.Add("class", "not-active");
                        href_vendor_doc.Attributes.Add("class", "not-active");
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

    private void Get_Indigenous_vendor_data()
    {
        try
        {
            ds = objuser.Get_India_country_id();
            if (ds.Tables[0].Rows.Count > 0)
            {
                int id = Convert.ToInt32(ds.Tables[0].Rows[0]["country_id"].ToString());
                ds = objuser.Get_State(id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr1 in ds.Tables[0].Rows)
                    {
                        ddl_Factory_state.Items.Add(new ListItem(dr1["state_name"].ToString(), dr1["state_id"].ToString()));
                        ddl_office_state.Items.Add(new ListItem(dr1["state_name"].ToString(), dr1["state_id"].ToString()));
                        ddl_sales_office_state.Items.Add(new ListItem(dr1["state_name"].ToString(), dr1["state_id"].ToString()));
                        ddl_warehouse_state.Items.Add(new ListItem(dr1["state_name"].ToString(), dr1["state_id"].ToString()));
                        ddl_Sales_Services_state.Items.Add(new ListItem(dr1["state_name"].ToString(), dr1["state_id"].ToString()));
                    }
                }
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
            Label lbl_vendor_code = (Label)header.FindControl("lbl_vendor_code");
            Label lbl_vendor_name1 = (Label)header.FindControl("lbl_vendor_name");
            int id = Convert.ToInt32(Session["login_vendor_id"].ToString());
            ds = objuser.Get_userdetails_after_login(id);
            if (ds.Tables[0].Rows.Count > 0)
            {
                //NEW
                if (ds.Tables[0].Rows[0]["FormSubmitted"].ToString() == "Y" && ds.Tables[0].Rows[0]["Discrepancy_Status"].ToString() != "Y")
                {
                    EnableField();
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString()))
                {
                    string ServiceSoughtflag = "0";
                    string Manufactureflag = "0";
                    hf_trader.Value = "0";
                    var Nature_of_business = ds.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString().Split(',');
                    for (int i = 0; i < Nature_of_business.Length; i++)
                    {
                        if (Nature_of_business[i] == "1")
                        {
                            Manufactureflag = "1";
                            tr_item_manufacture.Visible = true;
                        }
                        if (Nature_of_business[i] == "4")
                        {
                            tr_item_manufacture.Visible = true;
                            hf_trader.Value = "1";
                        }
                        if (Nature_of_business[i] == "2")
                        {
                            ServiceSoughtflag = "1";
                            tr_service_reg_sought.Visible = true;
                        }
                    }

                    if (Manufactureflag == "1" || ServiceSoughtflag == "1")
                    {
                        fieldset_Factory_Details.Visible = true;
                        if (ds.Tables[0].Rows[0]["login_vendor_type"].ToString() == "1")
                        {
                            tr_MSME_sts.Visible = true;
                            tr_category.Visible = true;
                            tr_scst_Sts.Visible = true;
                        }
                        else
                        {
                            tr_MSME_sts.Visible = false;
                            tr_category.Visible = false;
                            tr_scst_Sts.Visible = false;
                        }
                    }
                    else
                    {
                        fieldset_Factory_Details.Visible = false;

                        tr_MSME_sts.Visible = false;
                        tr_category.Visible = false;
                        tr_scst_Sts.Visible = false;
                    }
                }

                //

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["login_vendor_type"].ToString()))
                {
                    hflogin_vendor_type.Value = ds.Tables[0].Rows[0]["login_vendor_type"].ToString();
                    Industry_Type();
                    ddl_Industry_type.Items.FindByValue(ds.Tables[0].Rows[0]["login_Industry_type"].ToString()).Selected = true;

                    if (ds.Tables[0].Rows[0]["login_Industry_type"].ToString() == "1" || ds.Tables[0].Rows[0]["login_Industry_type"].ToString() == "2" || ds.Tables[0].Rows[0]["login_Industry_type"].ToString() == "3")
                    {
                        tr_Directors.Visible = true;
                        tr_Proprietors.Visible = false;
                        tr_Partners.Visible = false;
                    }
                    else if (ds.Tables[0].Rows[0]["login_Industry_type"].ToString() == "4")
                    {
                        tr_Partners.Visible = true;
                        tr_Directors.Visible = false;
                        tr_Proprietors.Visible = false;

                    }
                    else if (ds.Tables[0].Rows[0]["login_Industry_type"].ToString() == "5")
                    {
                        tr_Proprietors.Visible = true;
                        tr_Directors.Visible = false;
                        tr_Partners.Visible = false;
                    }

                    //
                }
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
                    lbl_vendor_name1.Text = ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                    lbl_vendor_name.Text = ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                }
                else
                {
                    lbl_vendor_name1.Text = "NA";
                    lbl_vendor_name.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["NB_name"].ToString()))
                {
                    lbl_nature_business.Text = ds.Tables[0].Rows[0]["NB_name"].ToString();
                }
                else
                {
                    lbl_nature_business.Text = "NA";
                }
                //if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["industry_type_name"].ToString()))
                //{
                //    lbl_type_Industry.Text = ds.Tables[0].Rows[0]["industry_type_name"].ToString();
                //}
                //else
                //{
                //    lbl_type_Industry.Text = "NA";
                //}
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_DPSU_Status"].ToString()))
                {
                    rbtn_DPSU_Vendor.Items.FindByValue(ds.Tables[0].Rows[0]["Vendor_DPSU_Status"].ToString()).Selected = true;

                    if (ds.Tables[0].Rows[0]["Vendor_DPSU_Status"].ToString() == "Y")
                    {
                        //tr_Directors.Visible = false;
                        //tr_Proprietors.Visible = false;
                        //tr_Partners.Visible = false;

                        //tr_item_manufacture.Visible = false;
                        //tr_service_reg_sought.Visible = false;
                        fieldset_Factory_Details.Visible = false;

                        legal.Visible = false;
                        lbl_finance.Text = "2";
                        lbl_original.Text = "3";
                    }
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["login_vendor_type"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["login_vendor_type"].ToString() == "1")
                    {
                        lbl_vendor_type.Text = "Indigenous Vendor";
                    }
                    else if (ds.Tables[0].Rows[0]["login_vendor_type"].ToString() == "2")
                    {
                        lbl_vendor_type.Text = "Foreign Vendors";
                    }
                }
                else
                {
                    lbl_vendor_type.Text = "NA";
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #region Get foregin Country

    public void Get_Foregin_Country()
    {
        try
        {
            td_Factory_country.Visible = true;
            td_reg_office_Country.Visible = true;

            ds = objuser.Get_County();
            ddl_office_Country.Items.Clear();
            ddl_Factory_country.Items.Clear();
            ddl_Warehouse_Country.Items.Clear();
            ddl_sale_office_country.Items.Clear();
            ddl_Sales_Services_country.Items.Clear();
            ddl_office_Country.Items.Add(new ListItem("Select", "0"));
            ddl_Factory_country.Items.Add(new ListItem("Select", "0"));
            ddl_Warehouse_Country.Items.Add(new ListItem("Select", "0"));
            ddl_sale_office_country.Items.Add(new ListItem("Select", "0"));
            ddl_Sales_Services_country.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_Factory_country.Items.Add(new ListItem(dr1["country_name"].ToString(), dr1["country_id"].ToString()));
                    ddl_office_Country.Items.Add(new ListItem(dr1["country_name"].ToString(), dr1["country_id"].ToString()));
                    ddl_Warehouse_Country.Items.Add(new ListItem(dr1["country_name"].ToString(), dr1["country_id"].ToString()));
                    ddl_sale_office_country.Items.Add(new ListItem(dr1["country_name"].ToString(), dr1["country_id"].ToString()));
                    ddl_Sales_Services_country.Items.Add(new ListItem(dr1["country_name"].ToString(), dr1["country_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #endregion

    #region Get State,City

    #region Factory State,City

    protected void ddl_Factory_country_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_Factory_country.SelectedIndex > 0)
            {
                Get_Factory_state(Convert.ToInt32(ddl_Factory_country.SelectedValue));
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_Factory_state(int id)
    {
        try
        {
            ds = objuser.Get_State(id);
            ddl_Factory_state.Items.Clear();
            ddl_Factory_state.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_Factory_state.Items.Add(new ListItem(dr1["state_name"].ToString(), dr1["state_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void ddl_Factory_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_Factory_state.SelectedIndex > 0)
            {
                Get_Factory_City(Convert.ToInt32(ddl_Factory_state.SelectedValue));
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_Factory_City(int id)
    {
        try
        {
            ds = objuser.Get_City(id);
            ddl_Factory_city.Items.Clear();
            ddl_Factory_city.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_Factory_city.Items.Add(new ListItem(dr1["city_name"].ToString(), dr1["city_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #endregion

    #region Registered Office State,City

    protected void ddl_office_Country_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_office_Country.SelectedIndex > 0)
            {
                Get_Office_state(Convert.ToInt32(ddl_office_Country.SelectedValue));
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_Office_state(int id)
    {
        try
        {
            ds = objuser.Get_State(id);
            ddl_office_state.Items.Clear();
            ddl_office_state.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_office_state.Items.Add(new ListItem(dr1["state_name"].ToString(), dr1["state_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void ddl_office_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_office_state.SelectedIndex > 0)
            {
                Get_office_city(Convert.ToInt32(ddl_office_state.SelectedValue));
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_office_city(int id)
    {
        try
        {
            ds = objuser.Get_City(id);
            ddl_office_city.Items.Clear();
            ddl_office_city.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_office_city.Items.Add(new ListItem(dr1["city_name"].ToString(), dr1["city_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #endregion

    #region Warehouse State,City

    protected void ddl_Warehouse_Country_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_Warehouse_Country.SelectedIndex > 0)
            {
                Get_Warehouse_state(Convert.ToInt32(ddl_Warehouse_Country.SelectedValue));
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_Warehouse_state(int id)
    {
        try
        {
            ds = objuser.Get_State(id);
            ddl_warehouse_state.Items.Clear();
            ddl_warehouse_state.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_warehouse_state.Items.Add(new ListItem(dr1["state_name"].ToString(), dr1["state_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void ddl_warehouse_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_warehouse_state.SelectedIndex > 0)
            {
                Get_Warehouse_City(Convert.ToInt32(ddl_warehouse_state.SelectedValue));
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_Warehouse_City(int id)
    {
        try
        {
            ds = objuser.Get_City(id);
            ddl_warehouse_city.Items.Clear();
            ddl_warehouse_city.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_warehouse_city.Items.Add(new ListItem(dr1["city_name"].ToString(), dr1["city_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #endregion

    #region Sales Office State,City

    protected void ddl_sale_office_country_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_sale_office_country.SelectedIndex > 0)
            {
                Get_Sales_office_state(Convert.ToInt32(ddl_sale_office_country.SelectedValue));
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_Sales_office_state(int id)
    {
        try
        {
            ds = objuser.Get_State(id);
            ddl_sales_office_state.Items.Clear();
            ddl_sales_office_state.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_sales_office_state.Items.Add(new ListItem(dr1["state_name"].ToString(), dr1["state_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void ddl_sales_office_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_sales_office_state.SelectedIndex > 0)
            {
                Get_Sales_office_City(Convert.ToInt32(ddl_sales_office_state.SelectedValue));
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_Sales_office_City(int id)
    {
        try
        {
            ds = objuser.Get_City(id);
            ddl_Sales_Office_city.Items.Clear();
            ddl_Sales_Office_city.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_Sales_Office_city.Items.Add(new ListItem(dr1["city_name"].ToString(), dr1["city_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #endregion

    #region Sales_Services State,City

    protected void ddl_Sales_Services_country_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_Sales_Services_country.SelectedIndex > 0)
            {
                Get_Sales_Services_state(Convert.ToInt32(ddl_Sales_Services_country.SelectedValue));
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_Sales_Services_state(int id)
    {
        try
        {
            ds = objuser.Get_State(id);
            ddl_Sales_Services_state.Items.Clear();
            ddl_Sales_Services_state.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_Sales_Services_state.Items.Add(new ListItem(dr1["state_name"].ToString(), dr1["state_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void ddl_Sales_Services_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_Sales_Services_state.SelectedIndex > 0)
            {
                Get_Sales_Services_City(Convert.ToInt32(ddl_Sales_Services_state.SelectedValue));
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_Sales_Services_City(int id)
    {
        try
        {
            ds = objuser.Get_City(id);
            ddl_Sales_Services_city.Items.Clear();
            ddl_Sales_Services_city.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_Sales_Services_city.Items.Add(new ListItem(dr1["city_name"].ToString(), dr1["city_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #endregion

    #endregion

    #region Fill Dropdown

    private void Get_Firm_Registered_Major()
    {
        try
        {
            ds = objuser.Get_Firm_Registered_Major_foregin();
            ddl_company_firm.Items.Clear();
            ddl_company_firm.Items.Add(new ListItem("Select", "0"));
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds.Tables[0].Rows)
                {
                    ddl_company_firm.Items.Add(new ListItem(dr1["Company_reg_with_name"].ToString(), dr1["Company_reg_with_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #endregion

    protected void btn_Save_Continue_Click(object sender, EventArgs e)
    {
        try
        {

            //Logic for hf_Date_of_commencement 
            DateTime Date_of_commencement = DateTime.ParseExact(hf_Date_of_commencement.Value.ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            DateTime Vendor_date_comm_business = DateTime.ParseExact(txt_date_comm_business.Text.ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            if (Date_of_commencement < Vendor_date_comm_business)
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Date of commencement of business must be less than or equal to " + hf_Date_of_commencement.Value.ToString() + "  ie (less than 3 year from today date)');", true);
                return;
            }

            //

            object[] update_data = new object[78];
            #region Company / Firm Details

            int id = Convert.ToInt32(Session["login_vendor_id"].ToString());
            update_data[0] = id.ToString();
            if (!string.IsNullOrEmpty(txt_name_of_director.Text.ToString()))
            {
                update_data[1] = Server.HtmlEncode(txt_name_of_director.Text).Replace("'", "''");
            }
            else
            {
                update_data[1] = DBNull.Value;
            }
            update_data[2] = vendor.DateConvertmmddyyyy(txt_date_comm_business.Text);
            if (!string.IsNullOrEmpty(txt_name_Proprietors.Text))
            {
                update_data[3] = Server.HtmlEncode(txt_name_Proprietors.Text).Replace("'", "''");
            }
            else
            {
                update_data[3] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_name_Partners.Text))
            {
                update_data[4] = Server.HtmlEncode(txt_name_Partners.Text).Replace("'", "''");
            }
            else
            {
                update_data[4] = DBNull.Value;
            }
            if (ddl_company_firm.SelectedValue != "0")
            {
                update_data[5] = ddl_company_firm.SelectedValue;
            }
            else
            {
                update_data[5] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Indian_Representative.Text))
            {
                update_data[6] = Server.HtmlEncode(txt_Indian_Representative.Text.ToString()).Replace("'", "''");
            }
            else
            {
                update_data[6] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_item_manufacture.Text.ToString()))
            {
                update_data[7] = Server.HtmlEncode(txt_item_manufacture.Text.ToString()).Replace("'", "''");
            }
            else
            {
                update_data[7] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_service_reg_sought.Text.ToString()))
            {
                update_data[8] = Server.HtmlEncode(txt_service_reg_sought.Text.ToString()).Replace("'", "''");
            }
            else
            {
                update_data[8] = DBNull.Value;
            }

            #endregion

            #region Factory Details
            if (!string.IsNullOrEmpty(txt_Factory_address.Text.ToString()))
            {
                update_data[9] = Server.HtmlEncode(txt_Factory_address.Text).Replace("'", "''");
            }
            else
            {
                update_data[9] = DBNull.Value;
            }
            if (ddl_Factory_state.SelectedValue != "0")
            {
                update_data[10] = ddl_Factory_state.SelectedValue;
            }
            else
            {
                update_data[10] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Factory_contact_person.Text.ToString()))
            {
                update_data[11] = Server.HtmlEncode(txt_Factory_contact_person.Text).Replace("'", "''");
            }
            else
            {
                update_data[11] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Factory_email.Text.ToString()))
            {
                update_data[12] = Server.HtmlEncode(txt_Factory_email.Text).Replace("'", "''");
            }
            else
            {
                update_data[12] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Factory_phoneno.Text.ToString()))
            {
                update_data[13] = Server.HtmlEncode(txt_Factory_phoneno.Text).Replace("'", "''");
            }
            else
            {
                update_data[13] = DBNull.Value;
            }
            if (ddl_Factory_city.SelectedValue != "0")
            {
                update_data[14] = ddl_Factory_city.SelectedValue;
            }
            else
            {
                update_data[14] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Factory_pincode.Text.ToString()))
            {
                update_data[15] = Server.HtmlEncode(txt_Factory_pincode.Text).Replace("'", "''");
            }
            else
            {
                update_data[15] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Factory_designation.Text.ToString()))
            {
                update_data[16] = Server.HtmlEncode(txt_Factory_designation.Text).Replace("'", "''");
            }
            else
            {
                update_data[16] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Factory_Faxno.Text.ToString()))
            {
                update_data[17] = Server.HtmlEncode(txt_Factory_Faxno.Text).Replace("'", "''");
            }
            else
            {
                update_data[17] = DBNull.Value;
            }
            #endregion

            #region Registered Office Details
            if (!string.IsNullOrEmpty(txt_office_address.Text.ToString()))
            {
                update_data[18] = Server.HtmlEncode(txt_office_address.Text).Replace("'", "''");
            }
            else
            {
                update_data[18] = DBNull.Value;
            }
            if (ddl_office_state.SelectedValue != "0")
            {
                update_data[19] = ddl_office_state.SelectedValue;
            }
            else
            {
                update_data[19] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_office_contactperson.Text.ToString()))
            {
                update_data[20] = Server.HtmlEncode(txt_office_contactperson.Text).Replace("'", "''");
            }
            else
            {
                update_data[20] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_office_email.Text.ToString()))
            {
                update_data[21] = Server.HtmlEncode(txt_office_email.Text).Replace("'", "''");
            }
            else
            {
                update_data[21] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_office_phoneno.Text.ToString()))
            {
                update_data[22] = Server.HtmlEncode(txt_office_phoneno.Text).Replace("'", "''");
            }
            else
            {
                update_data[22] = DBNull.Value;
            }
            if (ddl_office_city.SelectedValue != "0")
            {
                update_data[23] = ddl_office_city.SelectedValue;
            }
            else
            {
                update_data[23] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_office_pincode.Text.ToString()))
            {
                update_data[24] = Server.HtmlEncode(txt_office_pincode.Text).Replace("'", "''");
            }
            else
            {
                update_data[24] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_office_designation.Text.ToString()))
            {
                update_data[25] = Server.HtmlEncode(txt_office_designation.Text).Replace("'", "''");
            }
            else
            {
                update_data[25] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Office_Faxno.Text.ToString()))
            {
                update_data[26] = Server.HtmlEncode(txt_Office_Faxno.Text).Replace("'", "''");
            }
            else
            {
                update_data[26] = DBNull.Value;
            }
            #endregion

            #region Sales Office / Correspondence Details
            if (!string.IsNullOrEmpty(txt_sale_office_address.Text.ToString()))
            {
                update_data[27] = Server.HtmlEncode(txt_sale_office_address.Text).Replace("'", "''");
            }
            else
            {
                update_data[27] = DBNull.Value;
            }
            if (ddl_sales_office_state.SelectedValue != "0")
            {
                update_data[28] = ddl_sales_office_state.SelectedValue;
            }
            else
            {
                update_data[28] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_sale_office_Contactperson.Text.ToString()))
            {
                update_data[29] = Server.HtmlEncode(txt_sale_office_Contactperson.Text).Replace("'", "''");
            }
            else
            {
                update_data[29] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_sale_office_email.Text.ToString()))
            {
                update_data[30] = Server.HtmlEncode(txt_sale_office_email.Text).Replace("'", "''");
            }
            else
            {
                update_data[30] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_sale_office_phoneno.Text.ToString()))
            {
                update_data[31] = Server.HtmlEncode(txt_sale_office_phoneno.Text).Replace("'", "''");
            }
            else
            {
                update_data[31] = DBNull.Value;
            }
            if (ddl_Sales_Office_city.SelectedValue != "0")
            {
                update_data[32] = ddl_Sales_Office_city.SelectedValue;
            }
            else
            {
                update_data[32] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_sale_office_pincode.Text.ToString()))
            {
                update_data[33] = Server.HtmlEncode(txt_sale_office_pincode.Text).Replace("'", "''");
            }
            else
            {
                update_data[33] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_sale_office_designation.Text.ToString()))
            {
                update_data[34] = Server.HtmlEncode(txt_sale_office_designation.Text).Replace("'", "''");
            }
            else
            {
                update_data[34] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_sale_office_faxno.Text.ToString()))
            {
                update_data[35] = Server.HtmlEncode(txt_sale_office_faxno.Text).Replace("'", "''");
            }
            else
            {
                update_data[35] = DBNull.Value;
            }
            #endregion

            #region Go Down / Warehouse Details

            if (!string.IsNullOrEmpty(txt_Warehouse_address.Text.ToString()))
            {
                update_data[36] = Server.HtmlEncode(txt_Warehouse_address.Text).Replace("'", "''");
            }
            else
            {
                update_data[36] = DBNull.Value;
            }
            if (ddl_warehouse_state.SelectedValue != "0")
            {
                update_data[37] = ddl_warehouse_state.SelectedValue;
            }
            else
            {
                update_data[37] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Warehouse_contatperoson.Text.ToString()))
            {
                update_data[38] = Server.HtmlEncode(txt_Warehouse_contatperoson.Text).Replace("'", "''");
            }
            else
            {
                update_data[38] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Warehouse_email.Text.ToString()))
            {
                update_data[39] = Server.HtmlEncode(txt_Warehouse_email.Text).Replace("'", "''");
            }
            else
            {
                update_data[39] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Warehouse_phoneno.Text.ToString()))
            {
                update_data[40] = Server.HtmlEncode(txt_Warehouse_phoneno.Text).Replace("'", "''");
            }
            else
            {
                update_data[40] = DBNull.Value;
            }
            if (ddl_warehouse_city.SelectedValue != "0")
            {
                update_data[41] = ddl_warehouse_city.SelectedValue;
            }
            else
            {
                update_data[41] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Warehouse_pincode.Text.ToString()))
            {
                update_data[42] = Server.HtmlEncode(txt_Warehouse_pincode.Text).Replace("'", "''");
            }
            else
            {
                update_data[42] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Warehouse_designation.Text.ToString()))
            {
                update_data[43] = Server.HtmlEncode(txt_Warehouse_designation.Text).Replace("'", "''");
            }
            else
            {
                update_data[43] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Warehouse_faxno.Text.ToString()))
            {
                update_data[44] = Server.HtmlEncode(txt_Warehouse_faxno.Text).Replace("'", "''");
            }
            else
            {
                update_data[44] = DBNull.Value;
            }

            #endregion

            #region Authorized After Sales Services Stations / Agencies in India
            if (!string.IsNullOrEmpty(txt_Sales_Services_name.Text.ToString()))
            {
                update_data[45] = Server.HtmlEncode(txt_Sales_Services_name.Text).Replace("'", "''");
            }
            else
            {
                update_data[45] = DBNull.Value;
            }
            if (ddl_Sales_Services_state.SelectedValue != "0")
            {
                update_data[46] = ddl_Sales_Services_state.SelectedValue;
            }
            else
            {
                update_data[46] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Sales_Services_contactperson.Text.ToString()))
            {
                update_data[47] = Server.HtmlEncode(txt_Sales_Services_contactperson.Text).Replace("'", "''");
            }
            else
            {
                update_data[47] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Sales_Services_phoneno.Text.ToString()))
            {
                update_data[48] = Server.HtmlEncode(txt_Sales_Services_phoneno.Text).Replace("'", "''");
            }
            else
            {
                update_data[48] = DBNull.Value;
            }
            if (ddl_Sales_Services_city.SelectedValue != "0")
            {
                update_data[49] = ddl_Sales_Services_city.SelectedValue;
            }
            else
            {
                update_data[49] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Sales_Services_pincode.Text.ToString()))
            {
                update_data[50] = Server.HtmlEncode(txt_Sales_Services_pincode.Text).Replace("'", "''");
            }
            else
            {
                update_data[50] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Sales_Services_designation.Text.ToString()))
            {
                update_data[51] = Server.HtmlEncode(txt_Sales_Services_designation.Text).Replace("'", "''");
            }
            else
            {
                update_data[51] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Sales_Services_faxno.Text.ToString()))
            {
                update_data[52] = Server.HtmlEncode(txt_Sales_Services_faxno.Text).Replace("'", "''");
            }
            else
            {
                update_data[52] = DBNull.Value;
            }
            if (!string.IsNullOrEmpty(txt_Sales_Services_email.Text.ToString()))
            {
                update_data[53] = Server.HtmlEncode(txt_Sales_Services_email.Text).Replace("'", "''");
            }
            else
            {
                update_data[53] = DBNull.Value;
            }
            #endregion

            #region foreign_Country
            if (Session["login_user_cat"].ToString() == "IND")
            {
                ds = objuser.Get_India_country_id();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    int Country_id = Convert.ToInt32(ds.Tables[0].Rows[0]["country_id"].ToString());
                    update_data[54] = Country_id;
                    update_data[55] = Country_id;
                    update_data[56] = Country_id;
                    update_data[57] = Country_id;
                    update_data[58] = Country_id;
                }
            }
            else
            {
                update_data[54] = ddl_Factory_country.SelectedValue;
                update_data[55] = ddl_office_Country.SelectedValue;
                update_data[56] = ddl_sale_office_country.SelectedValue;
                update_data[57] = ddl_Warehouse_Country.SelectedValue;
                if (ddl_Sales_Services_country.SelectedValue != "0")
                {
                    update_data[58] = ddl_Sales_Services_country.SelectedValue;
                }
                else
                {
                    update_data[58] = DBNull.Value;
                }
            }
            #endregion

            update_data[59] = IpAddress();
            update_data[60] = id.ToString();

            //
            update_data[61] = rbtn_msme_sts.SelectedValue.ToString();
            update_data[62] = rbtn_MSME_category.SelectedValue.ToString();

            update_data[63] = rbtn_OwnerSCST.SelectedValue.ToString();

            update_data[64] = rbtn_DPSU_Vendor.SelectedValue.ToString();

            update_data[65] = "N";

            update_data[66] = ddl_Industry_type.SelectedValue.ToString();

            update_data[67] = txt_Factory_mobile_no.Text.Trim().ToString();
            update_data[68] = txt_office_Mobile_no.Text.Trim().ToString();
            update_data[69] = txt_sale_office_Mobile_no.Text.Trim().ToString();
            update_data[70] = txt_Warehouse_Mobile_no.Text.Trim().ToString();
            update_data[71] = txt_Sales_Services_Mobile_no.Text.Trim().ToString();

            if (chk_RegisteredOffice.Checked)
            {
                update_data[72] = "Y";
            }
            else
            {
                update_data[72] = "N";
            }

            update_data[73] = txt_office_OtherCity.Text.Trim().ToString();
            update_data[74] = txt_Factory_OtherCity.Text.Trim().ToString();
            update_data[75] = txt_Sales_Office_OtherCity.Text.Trim().ToString();
            update_data[76] = txt_warehouse_OtherCity.Text.Trim().ToString();
            update_data[77] = txt_Sales_Services_OtherCity.Text.Trim().ToString();
            //
            string mgs = objuser.Update_organization_information(update_data);
            if (Convert.ToInt32(mgs) > 0)
            {
                href_legal.Attributes.Add("class", "");
                href_financial_info.Attributes.Add("class", "");
                href_vendor_doc.Attributes.Add("class", "");

                success.Visible = true;
                lbl_success.Text = MessageModel.information_updated_next;

                if (hf_msme_sts.Value != rbtn_msme_sts.SelectedValue || hf_MSME_category.Value != rbtn_MSME_category.SelectedValue || hf_OwnerSCST.Value != rbtn_OwnerSCST.SelectedValue)
                {
                    string msg = objuser.Update_Financial_status(Session["login_vendor_id"].ToString());
                }

                #region TransactionLog
                object[] transaction = new object[10];
                transaction[0] = "dbo.tbl_vendor_organisation_info";
                transaction[1] = mgs;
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

                //if (msg1 == "1")
                //{
                //    error.Visible = false;
                //    success.Visible = true;
                //    lbl_success.Text = MessageModel.save_message;
                //}
                #endregion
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

    public void Field_Level_Validations()
    {
        try
        {
            DataSet ds = new DataSet();
            if (Session["login_vendor_id"].ToString() != null || Session["login_user_cat"].ToString() != null)
            {
                if (Session["menu"] != null)
                {
                    if (Session["menu"].ToString() == "1")
                    {
                        menu.Visible = false;
                        dashboard_menu.Visible = true;
                    }
                    else
                    {
                        menu.Visible = true;
                        dashboard_menu.Visible = false;
                    }
                }
                string vendor_type = Session["login_vendor_type"].ToString();
                int id = Convert.ToInt32(Session["login_vendor_id"].ToString());
                DataSet ds_user_detail = objuser.Get_userdetails_after_login(id);
                if (ds_user_detail.Tables[0].Rows.Count > 0)
                {
                    hf_Date_of_commencement.Value = ds_user_detail.Tables[0].Rows[0]["Date_of_commencement"].ToString();
                    string nature_of_bussiness = ds_user_detail.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString();
                    string industry_type = ds_user_detail.Tables[0].Rows[0]["login_Industry_type"].ToString();
                    if (vendor_type == "2")
                    {
                        legal.Visible = false;
                        lbl_finance.Text = "2";
                        lbl_original.Text = "3";

                        tr_MSME_sts.Visible = false;
                        tr_category.Visible = false;
                        tr_scst_Sts.Visible = false;
                        td_godown_Country.Visible = true;
                    }
                    else
                    {
                        legal.Visible = true;
                    }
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
                                        tr_Directors.Visible = true;
                                        break;
                                    }
                                case "tr_Date_commencement_business":
                                    {
                                        tr_Date_commencement_business.Visible = true;
                                        break;
                                    }
                                case "tr_Proprietors":
                                    {
                                        tr_Proprietors.Visible = true;
                                        break;
                                    }
                                case "tr_Partners":
                                    {
                                        tr_Partners.Visible = true;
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
                                case "fieldset_Factory_Details":
                                    {
                                        fieldset_Factory_Details.Visible = true;
                                        break;
                                    }
                                case "tr_Factory_E_mail_ID":
                                    {
                                        tr_Factory_E_mail_ID.Visible = true;
                                        break;
                                    }
                                case "td_Factory_address":
                                    {
                                        td_Factory_address.Visible = true;
                                        break;
                                    }
                                case "td_Factory_country":
                                    {
                                        td_Factory_country.Visible = true;
                                        break;
                                    }
                                case "td_factory_State":
                                    {
                                        td_factory_State.Visible = true;
                                        break;
                                    }
                                case "td_factory_City":
                                    {
                                        td_factory_City.Visible = true;
                                        break;
                                    }
                                case "tr_Factory_pincode":
                                    {
                                        tr_Factory_pincode.Visible = true;
                                        break;
                                    }
                                case "td_Factory_Contact_Person":
                                    {
                                        td_Factory_Contact_Person.Visible = true;
                                        break;
                                    }
                                case "td_Factory_Designation":
                                    {
                                        td_Factory_Designation.Visible = true;
                                        break;
                                    }
                                case "td_Factory_phoneno":
                                    {
                                        td_Factory_phoneno.Visible = true;
                                        break;
                                    }
                                case "td_Factory_Fax_No":
                                    {
                                        td_Factory_Fax_No.Visible = true;
                                        break;
                                    }
                                case "fieldset_reg_office":
                                    {
                                        fieldset_reg_office.Visible = true;
                                        break;
                                    }
                                case "td_reg_office_address":
                                    {
                                        td_reg_office_address.Visible = true;
                                        break;
                                    }
                                case "td_reg_office_Country":
                                    {
                                        td_reg_office_Country.Visible = true;
                                        break;
                                    }
                                case "td_reg_office_State":
                                    {
                                        td_reg_office_State.Visible = true;
                                        break;
                                    }
                                case "td_reg_office_City":
                                    {
                                        td_reg_office_City.Visible = true;
                                        break;
                                    }
                                case "tr_reg_office_Pincode":
                                    {
                                        tr_reg_office_Pincode.Visible = true;
                                        break;
                                    }
                                case "tr_reg_office_Contact_person":
                                    {
                                        tr_reg_office_Contact_person.Visible = true;
                                        break;
                                    }
                                case "tr_reg_office_designation":
                                    {
                                        tr_reg_office_designation.Visible = true;
                                        break;
                                    }
                                case "tr_reg_office_email":
                                    {
                                        tr_reg_office_email.Visible = true;
                                        break;
                                    }
                                case "td_reg_office_Phoneno":
                                    {
                                        td_reg_office_Phoneno.Visible = true;
                                        break;
                                    }
                                case "td_reg_office_faxno":
                                    {
                                        td_reg_office_faxno.Visible = true;
                                        break;
                                    }
                                case "fieldset_Sales_Office":
                                    {
                                        fieldset_Sales_Office.Visible = true;
                                        break;
                                    }
                                case "td_sales_office_address":
                                    {
                                        td_sales_office_address.Visible = true;
                                        break;
                                    }
                                case "td_sales_office_country":
                                    {
                                        td_sales_office_country.Visible = true;
                                        break;
                                    }
                                case "td_sales_office_state":
                                    {
                                        td_sales_office_state.Visible = true;
                                        break;
                                    }

                                case "td_sales_office_City":
                                    {
                                        td_sales_office_City.Visible = true;
                                        break;
                                    }
                                case "td_sales_office_Pin_Code":
                                    {
                                        td_sales_office_Pin_Code.Visible = true;
                                        break;
                                    }
                                case "td_sales_office_contact_person":
                                    {
                                        td_sales_office_contact_person.Visible = true;
                                        break;
                                    }
                                case "td_sales_office_Designation":
                                    {
                                        td_sales_office_Designation.Visible = true;
                                        break;
                                    }
                                case "td_sales_office_email_id":
                                    {
                                        td_sales_office_email_id.Visible = true;
                                        break;
                                    }
                                case "td_sales_office_phoneno":
                                    {
                                        td_sales_office_phoneno.Visible = true;
                                        break;
                                    }
                                case "td_sales_office_Faxno":
                                    {
                                        td_sales_office_Faxno.Visible = true;
                                        break;
                                    }
                                case "fieldset_Godown_warehouse":
                                    {
                                        fieldset_Godown_warehouse.Visible = true;
                                        break;
                                    }
                                case "td_godown_address":
                                    {
                                        td_godown_address.Visible = true;
                                        break;
                                    }
                                case "td_godown_Country":
                                    {
                                        td_godown_Country.Visible = true;
                                        break;
                                    }
                                case "td_godown_State":
                                    {
                                        td_godown_State.Visible = true;
                                        break;
                                    }
                                case "td_godown_City":
                                    {
                                        td_godown_City.Visible = true;
                                        break;
                                    }
                                case "td_godown_Pincode":
                                    {
                                        td_godown_Pincode.Visible = true;
                                        break;
                                    }
                                case "td_godown_Contact_person":
                                    {
                                        td_godown_Contact_person.Visible = true;
                                        break;
                                    }
                                case "td_godown_Contact_Designation":
                                    {
                                        td_godown_Contact_Designation.Visible = true;
                                        break;
                                    }
                                case "td_godown_Contact_E_mail_ID":
                                    {
                                        td_godown_Contact_E_mail_ID.Visible = true;
                                        break;
                                    }
                                case "td_godown_Contact_Phone_No":
                                    {
                                        td_godown_Contact_Phone_No.Visible = true;
                                        break;
                                    }
                                case "td_godown_Contact_Fax_No":
                                    {
                                        td_godown_Contact_Fax_No.Visible = true;
                                        break;
                                    }
                                case "fieldset_Sales_Services":
                                    {
                                        fieldset_Sales_Services.Visible = true;
                                        break;
                                    }
                                case "td_Sales_Services_address":
                                    {
                                        td_Sales_Services_address.Visible = true;
                                        break;
                                    }
                                case "td_Sales_Services_Country":
                                    {
                                        td_Sales_Services_Country.Visible = true;
                                        break;
                                    }
                                case "td_Sales_Services_State":
                                    {
                                        td_Sales_Services_State.Visible = true;
                                        break;
                                    }
                                case "td_Sales_Services_City":
                                    {
                                        td_Sales_Services_City.Visible = true;
                                        break;
                                    }
                                case "td_Sales_Services_Pincode":
                                    {
                                        td_Sales_Services_Pincode.Visible = true;
                                        break;
                                    }
                                case "td_Sales_Services_Contact_person":
                                    {
                                        td_Sales_Services_Contact_person.Visible = true;
                                        break;
                                    }
                                case "td_Sales_Services_Designation":
                                    {
                                        td_Sales_Services_Designation.Visible = true;
                                        break;
                                    }
                                case "td_Sales_Services_Email_id":
                                    {
                                        td_Sales_Services_Email_id.Visible = true;
                                        break;
                                    }

                                case "td_Sales_Services_Phoneno":
                                    {
                                        td_Sales_Services_Phoneno.Visible = true;
                                        break;
                                    }
                                case "td_Sales_Services_faxno":
                                    {
                                        td_Sales_Services_faxno.Visible = true;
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
    //new
    private void Industry_Type()
    {
        try
        {
            DataSet ds_Industry_type = objmethod.Industry_Type(Convert.ToInt32(hflogin_vendor_type.Value));
            ddl_Industry_type.Items.Clear();
            ddl_Industry_type.Items.Add(new ListItem("Select", "0"));
            if (ds_Industry_type.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds_Industry_type.Tables[0].Rows)
                {
                    ddl_Industry_type.Items.Add(new ListItem(dr1["industry_type_name"].ToString(), dr1["industry_type_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
    protected void rbtn_msme_sts_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (rbtn_msme_sts.SelectedValue.ToString() == "Y")
        {
            tr_category.Visible = true;
            tr_scst_Sts.Visible = true;
        }
        else
        {
            tr_category.Visible = false;
            tr_scst_Sts.Visible = false;
            rbtn_MSME_category.ClearSelection();
            rbtn_OwnerSCST.ClearSelection();
        }
    }

    private void EnableField()
    {
        try
        {
            txt_date_comm_business.Enabled = false;
            txt_name_Proprietors.Enabled = false;
            txt_name_Partners.Enabled = false;
            ddl_company_firm.Enabled = false;
            txt_Indian_Representative.Enabled = false;
            txt_item_manufacture.Enabled = false;
            txt_service_reg_sought.Enabled = false;
            rbtn_msme_sts.Enabled = false;
            rbtn_MSME_category.Enabled = false;
            rbtn_OwnerSCST.Enabled = false;
            txt_Factory_address.Enabled = false;
            ddl_Factory_country.Enabled = false;
            ddl_Factory_state.Enabled = false;
            ddl_Factory_city.Enabled = false;
            txt_Factory_pincode.Enabled = false;
            txt_Factory_contact_person.Enabled = false;
            txt_Factory_designation.Enabled = false;
            txt_Factory_email.Enabled = false;
            txt_Factory_phoneno.Enabled = false;
            txt_Factory_Faxno.Enabled = false;
            txt_office_address.Enabled = false;
            ddl_office_Country.Enabled = false;
            ddl_office_state.Enabled = false;
            ddl_office_city.Enabled = false;
            txt_office_pincode.Enabled = false;
            txt_office_contactperson.Enabled = false;
            txt_office_designation.Enabled = false;
            txt_office_email.Enabled = false;
            txt_office_phoneno.Enabled = false;
            txt_Office_Faxno.Enabled = false;
            txt_sale_office_address.Enabled = false;
            ddl_sale_office_country.Enabled = false;
            ddl_sales_office_state.Enabled = false;
            ddl_Sales_Office_city.Enabled = false;
            txt_sale_office_pincode.Enabled = false;
            txt_sale_office_Contactperson.Enabled = false;
            txt_sale_office_designation.Enabled = false;
            txt_sale_office_email.Enabled = false;
            txt_sale_office_phoneno.Enabled = false;
            txt_sale_office_faxno.Enabled = false;
            txt_Warehouse_address.Enabled = false;
            ddl_Warehouse_Country.Enabled = false;
            ddl_warehouse_state.Enabled = false;
            ddl_warehouse_city.Enabled = false;
            txt_Warehouse_pincode.Enabled = false;
            txt_Warehouse_contatperoson.Enabled = false;
            txt_Warehouse_designation.Enabled = false;
            txt_Warehouse_email.Enabled = false;
            txt_Warehouse_phoneno.Enabled = false;
            txt_Warehouse_faxno.Enabled = false;
            txt_Sales_Services_name.Enabled = false;
            ddl_Sales_Services_country.Enabled = false;
            ddl_Sales_Services_state.Enabled = false;
            ddl_Sales_Services_city.Enabled = false;
            txt_Sales_Services_pincode.Enabled = false;
            txt_Sales_Services_contactperson.Enabled = false;
            txt_Sales_Services_designation.Enabled = false;
            txt_Sales_Services_email.Enabled = false;
            txt_Sales_Services_phoneno.Enabled = false;
            txt_Sales_Services_faxno.Enabled = false;
            txt_name_of_director.Enabled = false;

            txt_office_OtherCity.Enabled = false;
            txt_Factory_OtherCity.Enabled = false;
            txt_Sales_Office_OtherCity.Enabled = false;
            txt_Sales_Services_OtherCity.Enabled = false;
            txt_warehouse_OtherCity.Enabled = false;

            txt_Factory_mobile_no.Enabled = false;
            txt_office_Mobile_no.Enabled = false;
            txt_sale_office_Mobile_no.Enabled = false;
            txt_Warehouse_Mobile_no.Enabled = false;
            txt_Sales_Services_Mobile_no.Enabled = false;

            btn_Save_Continue.Visible = false;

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
                    Response.Redirect("organization-information-preview.aspx", false);
                    return;
                }
                else
                {
                    if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["login_cat"].ToString() == "1")
                    {
                        if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["DPSU_sts"].ToString() == "Y")
                        {

                            if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_info_sts"].ToString() == "N")
                            {
                                Response.Redirect("organization_information.aspx", false);
                                return;
                            }
                            else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["finance_sts"].ToString() == "N")
                            {
                                Response.Redirect("financial_information.aspx", false);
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

                            if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_info_sts"].ToString() == "N")
                            {
                                Response.Redirect("organization_information.aspx", false);
                                return;
                            }
                            else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["legal_sts"].ToString() == "N")
                            {
                                Response.Redirect("legal_information.aspx", false);
                                return;
                            }
                            else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["finance_sts"].ToString() == "N")
                            {
                                Response.Redirect("financial_information.aspx", false);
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

                        if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_info_sts"].ToString() == "N")
                        {
                            Response.Redirect("organization_information.aspx", false);
                            return;
                        }
                        else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["finance_sts"].ToString() == "N")
                        {
                            Response.Redirect("financial_information.aspx", false);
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

    [System.Web.Services.WebMethod]
    public static string DateCheck(string sel_date, string follow_up_date)
    {
        string msg = "";
        DateTime Date_of_commencement = DateTime.ParseExact(follow_up_date.ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
        DateTime Vendor_date_comm_business = DateTime.ParseExact(sel_date.ToString(), "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
        if (Date_of_commencement < Vendor_date_comm_business)
        {
            msg = " Date of commencement of business must be less than or equal to " + follow_up_date.ToString() + "  ie (less than 3 year from today date";
        }
        return msg;
    }
    protected void chk_RegisteredOffice_CheckedChanged(object sender, EventArgs e)
    {
        if (chk_RegisteredOffice.Checked)
        {
            txt_Factory_address.Text = txt_office_address.Text;

            txt_Factory_pincode.Text = txt_office_pincode.Text;
            txt_Factory_contact_person.Text = txt_office_contactperson.Text;
            txt_Factory_designation.Text = txt_office_designation.Text;
            txt_Factory_email.Text = txt_office_email.Text;
            txt_Factory_Faxno.Text = txt_Office_Faxno.Text;
            txt_Factory_phoneno.Text = txt_office_phoneno.Text;
            txt_Factory_mobile_no.Text = txt_office_Mobile_no.Text;

            if (Session["login_user_cat"].ToString() == "FOR")
            {
                ddl_Factory_country.SelectedValue = ddl_office_Country.SelectedValue;
                Get_Factory_state(Convert.ToInt32(ddl_Factory_country.SelectedValue.ToString()));
            }


            ddl_Factory_state.SelectedValue = ddl_office_state.SelectedValue;
            Get_Factory_City(Convert.ToInt32(ddl_Factory_state.SelectedValue.ToString()));

            ddl_Factory_city.SelectedValue = ddl_office_city.SelectedValue;

            if (ddl_Factory_city.SelectedItem.Text == "Other")
            {
                txt_Factory_OtherCity.Visible = true;
                txt_Factory_OtherCity.Text = txt_office_OtherCity.Text;
            }
            else
            {
                txt_Factory_OtherCity.Visible = false;
            }


        }
        else
        {
            txt_Factory_address.Text = string.Empty;
            ddl_Factory_country.ClearSelection();
            ddl_Factory_state.ClearSelection();
            ddl_Factory_city.ClearSelection();
            txt_Factory_pincode.Text = string.Empty;
            txt_Factory_contact_person.Text = string.Empty;
            txt_Factory_designation.Text = string.Empty;
            txt_Factory_email.Text = string.Empty;
            txt_Factory_Faxno.Text = string.Empty;
            txt_Factory_phoneno.Text = string.Empty;
            txt_Factory_mobile_no.Text = string.Empty;
            txt_Factory_OtherCity.Visible = false;
        }
    }
    protected void ddl_office_city_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_office_city.SelectedItem.Text.ToString() == "Other" || ddl_office_city.SelectedItem.Text.ToString() == "other")
        {
            txt_office_OtherCity.Visible = true;
        }
        else
        {
            txt_office_OtherCity.Visible = false;
        }
    }
    protected void ddl_Factory_city_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_Factory_city.SelectedItem.Text.ToString() == "Other" || ddl_Factory_city.SelectedItem.Text.ToString() == "other")
        {
            txt_Factory_OtherCity.Visible = true;
        }
        else
        {
            txt_Factory_OtherCity.Visible = false;
        }
    }
    protected void ddl_Sales_Office_city_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_Sales_Office_city.SelectedItem.Text.ToString() == "Other" || ddl_Sales_Office_city.SelectedItem.Text.ToString() == "other")
        {
            txt_Sales_Office_OtherCity.Visible = true;
        }
        else
        {
            txt_Sales_Office_OtherCity.Visible = false;
        }
    }
    protected void ddl_warehouse_city_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_warehouse_city.SelectedItem.Text.ToString() == "Other" || ddl_warehouse_city.SelectedItem.Text.ToString() == "other")
        {
            txt_warehouse_OtherCity.Visible = true;
        }
        else
        {
            txt_warehouse_OtherCity.Visible = false;
        }
    }
    protected void ddl_Sales_Services_city_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_Sales_Services_city.SelectedItem.Text.ToString() == "Other" || ddl_Sales_Services_city.SelectedItem.Text.ToString() == "other")
        {
            txt_Sales_Services_OtherCity.Visible = true;
        }
        else
        {
            txt_Sales_Services_OtherCity.Visible = false;
        }
    }

    private void Set_OtherCity()
    {
        try
        {
            if (ddl_office_city.SelectedItem.Text.ToString() == "Other" || ddl_office_city.SelectedItem.Text.ToString() == "other")
            {
                txt_office_OtherCity.Visible = true;
            }
            else
            {
                txt_office_OtherCity.Visible = false;
            }
            if (ddl_Factory_city.SelectedItem.Text.ToString() == "Other" || ddl_Factory_city.SelectedItem.Text.ToString() == "other")
            {
                txt_Factory_OtherCity.Visible = true;
            }
            else
            {
                txt_Factory_OtherCity.Visible = false;
            }
            if (ddl_Sales_Office_city.SelectedItem.Text.ToString() == "Other" || ddl_Sales_Office_city.SelectedItem.Text.ToString() == "other")
            {
                txt_Sales_Office_OtherCity.Visible = true;
            }
            else
            {
                txt_Sales_Office_OtherCity.Visible = false;
            }
            if (ddl_warehouse_city.SelectedItem.Text.ToString() == "Other" || ddl_warehouse_city.SelectedItem.Text.ToString() == "other")
            {
                txt_warehouse_OtherCity.Visible = true;
            }
            else
            {
                txt_warehouse_OtherCity.Visible = false;
            }
            if (ddl_Sales_Services_city.SelectedItem.Text.ToString() == "Other" || ddl_Sales_Services_city.SelectedItem.Text.ToString() == "other")
            {
                txt_Sales_Services_OtherCity.Visible = true;
            }
            else
            {
                txt_Sales_Services_OtherCity.Visible = false;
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
