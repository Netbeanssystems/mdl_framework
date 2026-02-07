using System;
using System.Data;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Configuration;
using System.Web.Configuration;

public partial class organization_information : VendorPortalAdminSession
{
    IUserModel objuser = new UserModel();
    IEmailTemplates objEmail = new EmailTemplateModel();
    DataSet ds = new DataSet();
    IAdmin objadmin = new AdminModel();
    IFieldLevelDifferenciation objfield = new FieldLevelDifferenciation();

    protected void Page_Load(object sender, EventArgs e)
    {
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
                if (Request.QueryString["vendor_id"] != null)
                {
                    int vendor_id = Convert.ToInt32(vendor.Decode(Request.QueryString["vendor_id"].ToString()));
                    Session["vendor_id_user"] = vendor_id.ToString();
                    Field_Level_Validations();
                    Get_Organization_information(vendor_id);
                }
                else
                {
                    if (Session["vendor_id_user"] != null)
                    {
                        int vendor_id = Convert.ToInt32(Session["vendor_id_user"].ToString());
                        Field_Level_Validations();
                        Get_Organization_information(vendor_id);
                    }
                    else
                    {
                        Response.Redirect("Vendor_list.aspx", false);
                    }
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
                    lbl_item_supply.Text = ds.Tables[0].Rows[0]["vendor_Items_of_manufacture"].ToString();
                }
                else
                {
                    lbl_item_supply.Text = "NA";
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
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_name"].ToString()))
                {
                    lbl_Sales_Services_name.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_name"].ToString();
                }
                else
                {
                    lbl_Sales_Services_name.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["MSME_Status"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["MSME_Status"].ToString()=="Y")
                    {
                        lbl_MSME_status.Text = "Yes";
                    }
                    else if (ds.Tables[0].Rows[0]["MSME_Status"].ToString() == "N")
                    {
                        lbl_MSME_status.Text = "No";
                        tr_category.Visible = false;
                        tr_scst_Sts.Visible = false;
                    }
                }
                else
                {
                    lbl_MSME_status.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["MSME_category"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["MSME_category"].ToString() == "1")
                    {
                        lbl_MSME_cat.Text = "Micro";
                    }
                    else if (ds.Tables[0].Rows[0]["MSME_category"].ToString() == "2")
                    {
                        lbl_MSME_cat.Text = "Small";
                    }
                    else if (ds.Tables[0].Rows[0]["MSME_category"].ToString() == "3")
                    {
                        lbl_MSME_cat.Text = "Medium";
                    }

                }
                else
                {
                    lbl_MSME_cat.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["OwnerSCST_Status"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["OwnerSCST_Status"].ToString() == "Y")
                    {
                        lbl_SCST_owner.Text = "Yes";
                    }
                    else if (ds.Tables[0].Rows[0]["OwnerSCST_Status"].ToString() == "N")
                    {
                        lbl_SCST_owner.Text = "No";
                    }
                }
                else
                {
                    lbl_SCST_owner.Text = "NA";
                }
             
                #endregion

                #region Factory Details

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_address"].ToString()))
                {
                    lbl_Factory_address.Text = ds.Tables[0].Rows[0]["vendor_Factory_address"].ToString();
                }
                else
                {
                    lbl_Factory_address.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["factory_country"].ToString()))
                {
                    lbl_Factory_country.Text = ds.Tables[0].Rows[0]["factory_country"].ToString();
                }
                else
                {
                    lbl_Factory_country.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["factory_state"].ToString()))
                {
                    lbl_Factory_state.Text = ds.Tables[0].Rows[0]["factory_state"].ToString();
                }
                else
                {
                    lbl_Factory_state.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["factorycity"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["factorycity"].ToString() == "Other" || ds.Tables[0].Rows[0]["factorycity"].ToString() == "Other")
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_Factory_OtherCity"].ToString()))
                        {
                            lbl_Factory_city.Text = ds.Tables[0].Rows[0]["Vendor_Factory_OtherCity"].ToString();
                        }
                        else
                        {
                            lbl_Factory_city.Text = "NA";
                        }
                    }
                    else
                    {
                        lbl_Factory_city.Text = ds.Tables[0].Rows[0]["factorycity"].ToString();
                    }
                }
                else
                {
                    lbl_Factory_city.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_pin_code"].ToString()))
                {
                    lbl_Factory_pincode.Text = ds.Tables[0].Rows[0]["vendor_Factory_pin_code"].ToString();
                }
                else
                {
                    lbl_Factory_pincode.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_Contact_person"].ToString()))
                {
                    lbl_Factory_contact_person.Text = ds.Tables[0].Rows[0]["vendor_Factory_Contact_person"].ToString();
                }
                else
                {
                    lbl_Factory_contact_person.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_Desg"].ToString()))
                {
                    lbl_Factory_designation.Text = ds.Tables[0].Rows[0]["vendor_Factory_Desg"].ToString();
                }
                else
                {
                    lbl_Factory_designation.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_emailid"].ToString()))
                {
                    lbl_Factory_email.Text = ds.Tables[0].Rows[0]["vendor_Factory_emailid"].ToString();
                }
                else
                {
                    lbl_Factory_email.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_ph_no1"].ToString()))
                {
                    lbl_Factory_phoneno.Text = ds.Tables[0].Rows[0]["vendor_Factory_ph_no1"].ToString();
                }
                else
                {
                    lbl_Factory_phoneno.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_fax_no"].ToString()))
                {
                    lbl_Factory_Faxno.Text = ds.Tables[0].Rows[0]["vendor_Factory_fax_no"].ToString();
                }
                else
                {
                    lbl_Factory_Faxno.Text = "NA";
                }

                #endregion

                #region Registered Office Details

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_address"].ToString()))
                {
                    lbl_office_address.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_address"].ToString();
                }
                else
                {
                    lbl_office_address.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["reg_country"].ToString()))
                {
                    lbl_office_Country.Text = ds.Tables[0].Rows[0]["reg_country"].ToString();
                }
                else
                {
                    lbl_office_Country.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["reg_state"].ToString()))
                {
                    lbl_office_state.Text = ds.Tables[0].Rows[0]["reg_state"].ToString();
                }
                else
                {
                    lbl_office_state.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["reg_city"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["reg_city"].ToString() == "Other" || ds.Tables[0].Rows[0]["reg_city"].ToString() == "Other")
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_office_OtherCity"].ToString()))
                        {
                            lbl_office_city.Text = ds.Tables[0].Rows[0]["Vendor_office_OtherCity"].ToString();
                        }
                        else
                        {
                            lbl_office_city.Text = "NA";
                        }
                    }
                    else
                    {
                        lbl_office_city.Text = ds.Tables[0].Rows[0]["reg_city"].ToString();
                    }
                }
                else
                {
                    lbl_office_city.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_pin_code"].ToString()))
                {
                    lbl_office_pincode.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_pin_code"].ToString();
                }
                else
                {
                    lbl_office_pincode.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_Contact_person"].ToString()))
                {
                    lbl_office_contactperson.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_Contact_person"].ToString();
                }
                else
                {
                    lbl_office_contactperson.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_Desg"].ToString()))
                {
                    lbl_office_designation.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_Desg"].ToString();
                }
                else
                {
                    lbl_office_designation.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_emailid"].ToString()))
                {
                    lbl_office_email.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_emailid"].ToString();
                }
                else
                {
                    lbl_office_email.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_ph_no1"].ToString()))
                {
                    lbl_office_phoneno.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_ph_no1"].ToString();
                }
                else
                {
                    lbl_office_phoneno.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_fax_no"].ToString()))
                {
                    lbl_Office_Faxno.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_fax_no"].ToString();
                }
                else
                {
                    lbl_Office_Faxno.Text = "NA";
                }

                #endregion

                #region Sales Office / Correspondence Details

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_address"].ToString()))
                {
                    lbl_sale_office_address.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_address"].ToString();
                }
                else
                {
                    lbl_sale_office_address.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["sales_country"].ToString()))
                {
                    lbl_sale_office_country.Text = ds.Tables[0].Rows[0]["sales_country"].ToString();
                }
                else
                {
                    lbl_sale_office_country.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["sales_state"].ToString()))
                {
                    lbl_sales_office_state.Text = ds.Tables[0].Rows[0]["sales_state"].ToString();
                }
                else
                {
                    lbl_sales_office_state.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["sales_city"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["sales_city"].ToString() == "Other" || ds.Tables[0].Rows[0]["sales_city"].ToString() == "Other")
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_Sales_Office_OtherCity"].ToString()))
                        {
                            lbl_Sales_Office_city.Text = ds.Tables[0].Rows[0]["Vendor_Sales_Office_OtherCity"].ToString();
                        }
                        else
                        {
                            lbl_Sales_Office_city.Text = "NA";
                        }
                    }
                    else
                    {
                        lbl_Sales_Office_city.Text = ds.Tables[0].Rows[0]["sales_city"].ToString();
                    }
                }
                else
                {
                    lbl_Sales_Office_city.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_pin_code"].ToString()))
                {
                    lbl_sale_office_pincode.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_pin_code"].ToString();
                }
                else
                {
                    lbl_sale_office_pincode.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_Contact_person"].ToString()))
                {
                    lbl_sale_office_Contactperson.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_Contact_person"].ToString();
                }
                else
                {
                    lbl_sale_office_Contactperson.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_Desg"].ToString()))
                {
                    lbl_sale_office_designation.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_Desg"].ToString();
                }
                else
                {
                    lbl_sale_office_designation.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_emailid"].ToString()))
                {
                    lbl_sale_office_email.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_emailid"].ToString();
                }
                else
                {
                    lbl_sale_office_email.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_ph_no1"].ToString()))
                {
                    lbl_sale_office_phoneno.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_ph_no1"].ToString();
                }
                else
                {
                    lbl_sale_office_phoneno.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_fax_no"].ToString()))
                {
                    lbl_sale_office_faxno.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_fax_no"].ToString();
                }
                else
                {
                    lbl_sale_office_faxno.Text = "NA";
                }

                #endregion

                #region Go Down / Warehouse Details

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_address"].ToString()))
                {
                    lbl_Warehouse_address.Text = ds.Tables[0].Rows[0]["vendor_GoDown_address"].ToString();
                }
                else
                {
                    lbl_Warehouse_address.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["go_country"].ToString()))
                {
                    lbl_Warehouse_Country.Text = ds.Tables[0].Rows[0]["go_country"].ToString();
                }
                else
                {
                    lbl_Warehouse_Country.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["go_state"].ToString()))
                {
                    lbl_warehouse_state.Text = ds.Tables[0].Rows[0]["go_state"].ToString();
                }
                else
                {
                    lbl_warehouse_state.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["go_city"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["go_city"].ToString() == "Other" || ds.Tables[0].Rows[0]["go_city"].ToString() == "Other")
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_warehouse_OtherCity"].ToString()))
                        {
                            lbl_warehouse_city.Text = ds.Tables[0].Rows[0]["Vendor_warehouse_OtherCity"].ToString();
                        }
                        else
                        {
                            lbl_warehouse_city.Text = "NA";
                        }
                    }
                    else
                    {
                        lbl_warehouse_city.Text = ds.Tables[0].Rows[0]["go_city"].ToString();
                    }
                }
                else
                {
                    lbl_warehouse_city.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_pin_code"].ToString()))
                {
                    lbl_Warehouse_pincode.Text = ds.Tables[0].Rows[0]["vendor_GoDown_pin_code"].ToString();
                }
                else
                {
                    lbl_Warehouse_pincode.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_Contact_person"].ToString()))
                {
                    lbl_Warehouse_contatperoson.Text = ds.Tables[0].Rows[0]["vendor_GoDown_Contact_person"].ToString();
                }
                else
                {
                    lbl_Warehouse_contatperoson.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_Desg"].ToString()))
                {
                    lbl_Warehouse_designation.Text = ds.Tables[0].Rows[0]["vendor_GoDown_Desg"].ToString();
                }
                else
                {
                    lbl_Warehouse_designation.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_emailid"].ToString()))
                {
                    lbl_Warehouse_email.Text = ds.Tables[0].Rows[0]["vendor_GoDown_emailid"].ToString();
                }
                else
                {
                    lbl_Warehouse_email.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_ph_no1"].ToString()))
                {
                    lbl_Warehouse_phoneno.Text = ds.Tables[0].Rows[0]["vendor_GoDown_ph_no1"].ToString();
                }
                else
                {
                    lbl_Warehouse_phoneno.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_fax_no"].ToString()))
                {
                    lbl_Warehouse_faxno.Text = ds.Tables[0].Rows[0]["vendor_GoDown_fax_no"].ToString();
                }
                else
                {
                    lbl_Warehouse_faxno.Text = "NA";
                }

                #endregion

                #region Services Stations / Agencies in India

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_name"].ToString()))
                {
                    lbl_Sales_Services_name.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_name"].ToString();
                }
                else
                {
                    lbl_Sales_Services_name.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ser_country"].ToString()))
                {
                    lbl_Sales_Services_country.Text = ds.Tables[0].Rows[0]["ser_country"].ToString();
                }
                else
                {
                    lbl_Sales_Services_country.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ser_state"].ToString()))
                {
                    lbl_Sales_Services_state.Text = ds.Tables[0].Rows[0]["ser_state"].ToString();
                }
                else
                {
                    lbl_Sales_Services_state.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ser_city"].ToString()))
                {
                    if (ds.Tables[0].Rows[0]["ser_city"].ToString() == "Other" || ds.Tables[0].Rows[0]["ser_city"].ToString() == "Other")
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_Sales_Services_OtherCity"].ToString()))
                        {
                            lbl_Sales_Services_city.Text = ds.Tables[0].Rows[0]["Vendor_Sales_Services_OtherCity"].ToString();
                        }
                        else
                        {
                            lbl_Sales_Services_city.Text = "NA";
                        }
                    }
                    else
                    {
                        lbl_Sales_Services_city.Text = ds.Tables[0].Rows[0]["ser_city"].ToString();
                    }
                }
                else
                {
                    lbl_Sales_Services_city.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vencor_foregin_Agencies_pincode"].ToString()))
                {
                    lbl_Sales_Services_pincode.Text = ds.Tables[0].Rows[0]["vencor_foregin_Agencies_pincode"].ToString();
                }
                else
                {
                    lbl_Sales_Services_pincode.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_contact_person"].ToString()))
                {
                    lbl_Sales_Services_contactperson.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_contact_person"].ToString();
                }
                else
                {
                    lbl_Sales_Services_contactperson.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_designation"].ToString()))
                {
                    lbl_Sales_Services_designation.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_designation"].ToString();
                }
                else
                {
                    lbl_Sales_Services_designation.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_email_id"].ToString()))
                {
                    lbl_Sales_Services_email.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_email_id"].ToString();
                }
                else
                {
                    lbl_Sales_Services_email.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_phone_no1"].ToString()))
                {
                    lbl_Sales_Services_phoneno.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_phone_no1"].ToString();
                }
                else
                {
                    lbl_Sales_Services_phoneno.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_faxno"].ToString()))
                {
                    lbl_Sales_Services_faxno.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_faxno"].ToString();
                }
                else
                {
                    lbl_Sales_Services_faxno.Text = "NA";
                }

                //Mobile No
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Factory_mobile_no1"].ToString()))
                {
                    lbl_Factory_mobile_no.Text = ds.Tables[0].Rows[0]["vendor_Factory_mobile_no1"].ToString();
                }
                else
                {
                    lbl_Factory_mobile_no.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Reg_Office_mobile_no1"].ToString()))
                {
                    lbl_office_mobile_no.Text = ds.Tables[0].Rows[0]["vendor_Reg_Office_mobile_no1"].ToString();
                }
                else
                {
                    lbl_office_mobile_no.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_Sales_Office_mobile_no1"].ToString()))
                {
                    lbl_sale_office_mobile_no.Text = ds.Tables[0].Rows[0]["vendor_Sales_Office_mobile_no1"].ToString();
                }
                else
                {
                    lbl_sale_office_mobile_no.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_GoDown_mobile_no1"].ToString()))
                {
                    lbl_Warehouse_mobile_No.Text = ds.Tables[0].Rows[0]["vendor_GoDown_mobile_no1"].ToString();
                }
                else
                {
                    lbl_Warehouse_mobile_No.Text = "NA";
                }
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_foregin_Agencies_mobile_no1"].ToString()))
                {
                    lbl_Sales_Services_mobile_no.Text = ds.Tables[0].Rows[0]["vendor_foregin_Agencies_mobile_no1"].ToString();
                }
                else
                {
                    lbl_Sales_Services_mobile_no.Text = "NA";
                }
                //
                #endregion
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public void Field_Level_Validations()
     {
        try
        {
            DataSet ds = new DataSet();
            if (Session["vendor_id_user"] != null)
            {
                int vendor_id = Convert.ToInt32(Session["vendor_id_user"].ToString());
                DataSet ds_user_detail = objuser.Get_userdetails_after_login(vendor_id);
                if (ds_user_detail.Tables[0].Rows.Count > 0)
                {
                    string vendor_type = ds_user_detail.Tables[0].Rows[0]["login_vendor_type"].ToString();
                    lbl_vendor_name.Text = ds_user_detail.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                    lbl_nature_business.Text = ds_user_detail.Tables[0].Rows[0]["NB_name"].ToString();
                    lbl_type_Industry.Text = ds_user_detail.Tables[0].Rows[0]["industry_type_name"].ToString();
                    string nature_of_bussiness = ds_user_detail.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString();
                    string industry_type = ds_user_detail.Tables[0].Rows[0]["login_Industry_type"].ToString();

                    #region Field Leval Validation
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
                    #endregion

                    if (!string.IsNullOrEmpty(vendor_type.ToString()))
                    {
                        if (vendor_type.ToString() == "1")
                        {
                            lbl_vendor_type.Text = "Indigenous Vendor";
                        }
                        else if (vendor_type.ToString() == "2")
                        {
                            td_Factory_country.Visible = true;
                            td_reg_office_Country.Visible = true;

                            lbl_vendor_type.Text = "Foreign Vendors";
                            tr_DPSU_registered_vendor.Visible = false;
                            td_godown_Country.Visible = true;
                        }
                    }
                    else
                    {
                        lbl_vendor_type.Text = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds_user_detail.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString()))
                    {
                        //string ProductSoughtflag = "0";
                        string ServiceSoughtflag = "0";
                        string Manufactureflag = "0";
                        var Nature_of_business = ds_user_detail.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString().Split(',');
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
                            if (ds_user_detail.Tables[0].Rows[0]["login_vendor_type"].ToString() == "1")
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
                    if (vendor_type == "2")
                    {
                        hrf_fincial.Visible = true;
                        lbl_finance.Text = "2";
                        lbl_original.Text = "3";
                        legal.Visible = false;

                        tr_MSME_sts.Visible = false;
                        tr_category.Visible = false;
                        tr_scst_Sts.Visible = false;
                        fieldset_Godown_warehouse.Visible = false;
                    }
                    else
                    {
                        hrf_legal.Visible = true;
                        hrf_fincial.Visible = false;
                        legal.Visible = true;
                    }
                    //
                    if (!string.IsNullOrEmpty(ds_user_detail.Tables[0].Rows[0]["Vendor_DPSU_Status"].ToString()))
                    {
                        if (ds_user_detail.Tables[0].Rows[0]["Vendor_DPSU_Status"].ToString() == "Y")
                        {
                            lbl_DPSU_vendor.Text = "Yes";

                            //tr_Directors.Visible = false;
                            //tr_Proprietors.Visible = false;
                            //tr_Partners.Visible = false;

                            //tr_item_manufacture.Visible = false;
                            //tr_service_reg_sought.Visible = false;
                            fieldset_Factory_Details.Visible = false;

                            legal.Visible = false;
                            lbl_finance.Text = "2";
                            lbl_original.Text = "3";

                            hrf_legal.Visible = false;
                            hrf_fincial.Visible = true;
                        }
                        else if (ds_user_detail.Tables[0].Rows[0]["Vendor_DPSU_Status"].ToString() == "N")
                        {
                            lbl_DPSU_vendor.Text = "No";
                        }
                    }
                    else
                    {
                        lbl_DPSU_vendor.Text = "NA";
                    }
                    //
                    //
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
            else
            {
                Response.Redirect("Vendor_list.aspx", false);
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
