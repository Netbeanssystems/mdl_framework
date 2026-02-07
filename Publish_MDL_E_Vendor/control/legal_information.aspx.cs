using System;
using System.Data;
using System.Web.UI;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Configuration;
using System.Web.Configuration;

public partial class legal_information : VendorPortalAdminSession
{
    ILegalInforamationModel objlegal = new LegalInforamationModel();
    IUserModel objuser = new UserModel();
    IFieldLevelDifferenciation objfield = new FieldLevelDifferenciation();

    protected void Page_Load(object sender, EventArgs e)
    {
        Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
        if (!IsPostBack)
        {
            checkSession();
            try
            {
                if (Session["login_user_cat"] == null)
                {
                    Response.Redirect("Logout.aspx", false);
                    return;
                }
                Check_SQL_Injection();
                if (Session["vendor_id_user"] != null)
                {
                    Get_Legal_Info();
                    Field_Level_Validations();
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

    public void Get_Legal_Info()
    {
        try
        {
            if (Session["vendor_id_user"] != null)
            {
                DataSet ds = objlegal.GetLegalInformation_View(Convert.ToInt32(Session["vendor_id_user"].ToString()));
                if (ds.Tables[0].Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_name"].ToString()))
                    {
                        lbl_auth_distri_name.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_name"].ToString();
                    }
                    else
                    {
                        lbl_auth_distri_name.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["auth_distributor_state"].ToString()))
                    {
                        lbl_auth_distri_state.Text = ds.Tables[0].Rows[0]["auth_distributor_state"].ToString();
                    }
                    else
                    {
                        lbl_auth_distri_state.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["associated_state"].ToString()))
                    {
                        lbl_associated_state.Text = ds.Tables[0].Rows[0]["associated_state"].ToString();
                    }
                    else
                    {
                        lbl_associated_state.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_contact_person"].ToString()))
                    {
                        lbl_auth_distri_contact_person.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_contact_person"].ToString();
                    }
                    else
                    {
                        lbl_auth_distri_contact_person.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_email"].ToString()))
                    {
                        lbl_auth_distri_emailid.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_email"].ToString();
                    }
                    else
                    {
                        lbl_auth_distri_emailid.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_ph_no1"].ToString()))
                    {
                        lbl_auth_distri_ph_no.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_ph_no1"].ToString();
                    }
                    else
                    {
                        lbl_auth_distri_ph_no.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["auth_distributor_city"].ToString()))
                    {
                        if (ds.Tables[0].Rows[0]["auth_distributor_city"].ToString() == "Other" || ds.Tables[0].Rows[0]["auth_distributor_city"].ToString() == "Other")
                        {
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_OtherCity"].ToString()))
                            {
                                lbl_auth_distri_city.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_OtherCity"].ToString();
                            }
                            else
                            {
                                lbl_auth_distri_city.Text = "NA";
                            }
                        }
                        else
                        {
                            lbl_auth_distri_city.Text = ds.Tables[0].Rows[0]["auth_distributor_city"].ToString();
                        }
                    }
                    else
                    {
                        lbl_auth_distri_city.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_pin_code"].ToString()))
                    {
                        lbl_auth_distri_code.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_pin_code"].ToString();
                    }
                    else
                    {
                        lbl_auth_distri_code.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_Desg"].ToString()))
                    {
                        lbl_auth_distri_desg.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_Desg"].ToString();
                    }
                    else
                    {
                        lbl_auth_distri_desg.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_fax_no"].ToString()))
                    {
                        lbl_auth_distri_fax_no.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_fax_no"].ToString();
                    }
                    else
                    {
                        lbl_auth_distri_fax_no.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_name"].ToString()))
                    {
                        lbl_associated_name.Text = ds.Tables[0].Rows[0]["vendor_associated_name"].ToString();
                    }
                    else
                    {
                        lbl_associated_name.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_contact_person"].ToString()))
                    {
                        lbl_associated_contact_person.Text = ds.Tables[0].Rows[0]["vendor_associated_contact_person"].ToString();
                    }
                    else
                    {
                        lbl_associated_contact_person.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_email"].ToString()))
                    {
                        lbl_associated_emailid.Text = ds.Tables[0].Rows[0]["vendor_associated_email"].ToString();
                    }
                    else
                    {
                        lbl_associated_emailid.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_ph_no1"].ToString()))
                    {
                        lbl_associated_ph_no.Text = ds.Tables[0].Rows[0]["vendor_associated_ph_no1"].ToString();
                    }
                    else
                    {
                        lbl_associated_ph_no.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["associated_city"].ToString()))
                    {
                        if (ds.Tables[0].Rows[0]["associated_city"].ToString() == "Other" || ds.Tables[0].Rows[0]["associated_city"].ToString() == "Other")
                        {
                            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_OtherCity"].ToString()))
                            {
                                lbl_associated_city.Text = ds.Tables[0].Rows[0]["vendor_associated_OtherCity"].ToString();
                            }
                            else
                            {
                                lbl_associated_city.Text = "NA";
                            }
                        }
                        else
                        {
                            lbl_associated_city.Text = ds.Tables[0].Rows[0]["associated_city"].ToString();
                        }
                    }
                    else
                    {
                        lbl_associated_city.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_pin_code"].ToString()))
                    {
                        lbl_associated_pin_code.Text = ds.Tables[0].Rows[0]["vendor_associated_pin_code"].ToString();
                    }
                    else
                    {
                        lbl_associated_pin_code.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_Desg"].ToString()))
                    {
                        lbl_associated_desg.Text = ds.Tables[0].Rows[0]["vendor_associated_Desg"].ToString();
                    }
                    else
                    {
                        lbl_associated_desg.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_fax_no"].ToString()))
                    {
                        lbl_associated_fax_no.Text = ds.Tables[0].Rows[0]["vendor_associated_fax_no"].ToString();
                    }
                    else
                    {
                        lbl_associated_fax_no.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["company_Registered_with"].ToString()))
                    {
                        lbl_company_reg_with.Text = ds.Tables[0].Rows[0]["company_Registered_with"].ToString();
                    }
                    else
                    {
                        lbl_company_reg_with.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_Factory_License"].ToString()))
                    {
                        lbl_factory_License.Text = ds.Tables[0].Rows[0]["vendor_company_Factory_License"].ToString();
                    }
                    else
                    {
                        lbl_factory_License.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_shop_certificate"].ToString()))
                    {
                        lbl_shop_establish_certifi.Text = ds.Tables[0].Rows[0]["vendor_company_shop_certificate"].ToString();
                    }
                    else
                    {
                        lbl_shop_establish_certifi.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_labor_certificate"].ToString()))
                    {
                        lbl_Labor_Commissioner.Text = ds.Tables[0].Rows[0]["vendor_company_labor_certificate"].ToString();
                    }
                    else
                    {
                        lbl_Labor_Commissioner.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_Drug_License"].ToString()))
                    {
                        lbl_Drug_License_Details.Text = ds.Tables[0].Rows[0]["vendor_company_Drug_License"].ToString();
                    }
                    else
                    {
                        lbl_Drug_License_Details.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_PWD_License"].ToString()))
                    {
                        lbl_PWD_Electrical.Text = ds.Tables[0].Rows[0]["vendor_company_PWD_License"].ToString();
                    }
                    else
                    {
                        lbl_PWD_Electrical.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_Inspectorate_of_Boiler"].ToString()))
                    {
                        lbl_reg_certifi.Text = ds.Tables[0].Rows[0]["vendor_company_Inspectorate_of_Boiler"].ToString();
                    }
                    else
                    {
                        lbl_reg_certifi.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_Inspectorate_of_explosive"].ToString()))
                    {
                        lbl_reg_certi_insp_of_explosive.Text = ds.Tables[0].Rows[0]["vendor_company_Inspectorate_of_explosive"].ToString();
                    }
                    else
                    {
                        lbl_reg_certi_insp_of_explosive.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_list_of_plant"].ToString()))
                    {
                         lbl_List_of_Plant.Text = ds.Tables[0].Rows[0]["vendor_company_list_of_plant"].ToString();
                    }
                    else
                    {
                        lbl_List_of_Plant.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_Transport_Facilities"].ToString()))
                    {
                        lbl_Transport_Facilities.Text = ds.Tables[0].Rows[0]["vendor_company_Transport_Facilities"].ToString();
                    }       
                    else
                    {
                        lbl_Transport_Facilities.Text = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_address"].ToString()))
                    {
                        lbl_auth_distri_address.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_address"].ToString();
                    }
                    else
                    {
                        lbl_auth_distri_address.Text = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_address"].ToString()))
                    {
                        lbl_associated_address.Text = ds.Tables[0].Rows[0]["vendor_associated_address"].ToString();
                    }
                    else
                    {
                        lbl_associated_address.Text = "NA";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_mobile_no1"].ToString()))
                    {
                        lbl_auth_distri_Moble_no.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_mobile_no1"].ToString();
                    }
                    else
                    {
                        lbl_auth_distri_Moble_no.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_mobile_no1"].ToString()))
                    {
                        lbl_associated_mobile_no.Text = ds.Tables[0].Rows[0]["vendor_associated_mobile_no1"].ToString();
                    }
                    else
                    {
                        lbl_associated_mobile_no.Text = "NA";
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

    public void Field_Level_Validations()
    {
        try
        {
            DataSet ds = new DataSet();
            if (Session["vendor_id_user"] != null)
            {
                int id = Convert.ToInt32(Session["vendor_id_user"].ToString());
                DataSet ds_user_detail = objuser.Get_userdetails_after_login(id);
                if (ds_user_detail.Tables[0].Rows.Count > 0)
                {
                    string nature_of_bussiness = ds_user_detail.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString();
                    string vendor_type = ds_user_detail.Tables[0].Rows[0]["login_vendor_type"].ToString();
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
                    #region 
                    string industry_type = ds_user_detail.Tables[0].Rows[0]["login_Industry_type"].ToString();
                    string tr_page = "legal_information.aspx";
                    ds = objfield.Get_Tr_Visible_True(vendor_type, nature_of_bussiness, industry_type, tr_page);
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i <= ds.Tables[0].Rows.Count - 1; i++)
                        {
                            string tr_name_true = ds.Tables[0].Rows[i]["tr_table"].ToString();
                            switch (tr_name_true)
                            {
                                case "fieldset_Auth_Dist_Details":
                                    {
                                        fieldset_Auth_Dist_Details.Visible = true;
                                        break;
                                    }
                                case "td_auth_distri_name":
                                    {
                                        td_auth_distri_name.Visible = true;
                                        break;
                                    }
                                case "td_auth_distri_state":
                                    {
                                        td_auth_distri_state.Visible = true;
                                        break;
                                    }
                                case "td_Auth_Dist_city":
                                    {
                                        td_Auth_Dist_city.Visible = true;
                                        break;
                                    }
                                case "td_Auth_Dist_Pincode":
                                    {
                                        td_Auth_Dist_Pincode.Visible = true;
                                        break;
                                    }
                                case "td_Auth_Dist_ContactPerson":
                                    {
                                        td_Auth_Dist_ContactPerson.Visible = true;
                                        break;
                                    }
                                case "td_Auth_Dist_Designation":
                                    {
                                        td_Auth_Dist_Designation.Visible = true;
                                        break;
                                    }
                                case "td_Auth_Dist_E_mail":
                                    {
                                        td_Auth_Dist_E_mail.Visible = true;
                                        break;
                                    }
                                case "td_Auth_Dist_Phone_No":
                                    {
                                        td_Auth_Dist_Phone_No.Visible = true;
                                        break;
                                    }
                                case "td_Auth_Dist_Fax_No":
                                    {
                                        td_Auth_Dist_Fax_No.Visible = true;
                                        break;
                                    }
                                case "fieldset_Sister_Manufacturing":
                                    {
                                        fieldset_Sister_Manufacturing.Visible = true;
                                        break;
                                    }
                                case "td_Sister_Manu_name":
                                    {
                                        td_Sister_Manu_name.Visible = true;
                                        break;
                                    }
                                case "td_Sister_Manu_State":
                                    {
                                        td_Sister_Manu_State.Visible = true;
                                        break;
                                    }
                                case "td_Sister_Manu_City":
                                    {
                                        td_Sister_Manu_City.Visible = true;
                                        break;
                                    }
                                case "td_Sister_Manu_Pincode":
                                    {
                                        td_Sister_Manu_Pincode.Visible = true;
                                        break;
                                    }
                                case "td_Sister_Manu_Contactperson":
                                    {
                                        td_Sister_Manu_Contactperson.Visible = true;
                                        break;
                                    }
                                case "td_Sister_Manu_designation":
                                    {
                                        td_Sister_Manu_designation.Visible = true;
                                        break;
                                    }
                                case "td_Sister_Manu_Email":
                                    {
                                        td_Sister_Manu_Email.Visible = true;
                                        break;
                                    }
                                case "td_Sister_Manu_Phone":
                                    {
                                        td_Sister_Manu_Phone.Visible = true;
                                        break;
                                    }
                                case "td_Sister_Manu_faxno":
                                    {
                                        td_Sister_Manu_faxno.Visible = true;
                                        break;
                                    }
                                case "fieldset_Company_Firm":
                                    {
                                        fieldset_Company_Firm.Visible = true;
                                        break;
                                    }
                                case "tr_company_reg_with":
                                    {
                                        tr_company_reg_with.Visible = false;
                                        break;
                                    }
                                case "tr_factory_license":
                                    {
                                        tr_factory_license.Visible = true;
                                        break;
                                    }
                                case "tr_shops_and_Establishment":
                                    {
                                        tr_shops_and_Establishment.Visible = true;
                                        break;
                                    }
                                case "tr_Labor_Commissioner":
                                    {
                                        tr_Labor_Commissioner.Visible = true;
                                        break;
                                    }
                                case "tr_Drug_License":
                                    {
                                        tr_Drug_License.Visible = true;
                                        break;
                                    }
                                case "tr_PWD_Electrical":
                                    {
                                        tr_PWD_Electrical.Visible = true;
                                        break;
                                    }
                                case "tr_reg_certifi":
                                    {
                                        tr_reg_certifi.Visible = true;
                                        break;
                                    }
                                case "tr_reg_certi_insp":
                                    {
                                        tr_reg_certi_insp.Visible = true;
                                        break;
                                    }
                                case "tr_List_of_Plant_machi":
                                    {
                                        tr_List_of_Plant_machi.Visible = true;
                                        break;
                                    }
                                case "tr_Transport_Facilities":
                                    {
                                        tr_Transport_Facilities.Visible = true;
                                        break;
                                    }

                                case "td_auth_distri_address":
                                    {
                                        td_auth_distri_address.Visible = true;
                                        break;
                                    }
                                case "td_associated_address":
                                    {
                                        td_associated_address.Visible = true;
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

                    #region new visible true
                    //NEW
                    if (!string.IsNullOrEmpty(ds_user_detail.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString()))
                    {
                        string Traderflag = "0";
                        string ServiceSubContractor = "0";
                        string Manufacturer = "0";

                        var Nature_of_business = ds_user_detail.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString().Split(',');
                        for (int i = 0; i < Nature_of_business.Length; i++)
                        {
                            if (Nature_of_business[i] == "4")
                            {
                                Traderflag = "1";
                            }
                            if (Nature_of_business[i] == "2")
                            {
                                ServiceSubContractor = "1";
                            }
                            if (Nature_of_business[i] == "1")
                            {
                                Manufacturer = "1";
                            }

                        }
                        if (Traderflag == "1")
                        {
                            fieldset_Auth_Dist_Details.Visible = true;
                        }
                        else
                        {
                            fieldset_Auth_Dist_Details.Visible = false;
                        }

                        if (Manufacturer == "1")
                        {
                            tr_factory_license.Visible = true;
                            tr_Drug_License.Visible = true;
                        }
                        else
                        {
                            tr_factory_license.Visible = false;
                            tr_Drug_License.Visible = false;
                        }
                        //if (ServiceSubContractor == "1")
                        //{
                        //    tr_PWD_Electrical.Visible = true;
                        //}
                        //else
                        //{
                        //    tr_PWD_Electrical.Visible = false;
                        //}
                        //if (ServiceSubContractor == "1" || Manufacturer == "1")
                        //{
                        //    tr_List_of_Plant_machi.Visible = true;
                        //}
                        //else
                        //{
                        //    tr_List_of_Plant_machi.Visible = false;
                        //}

                    }
                    //
                    #endregion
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
