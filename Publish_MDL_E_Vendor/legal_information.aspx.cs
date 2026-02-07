using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Web.Configuration;
using System.Configuration;

public partial class legal_information : VendorPortalUserSession
{
    ILegalInforamationModel objlegal = new LegalInforamationModel();
    IUserModel objuser = new UserModel();
    DataSet ds1 = new DataSet();
    IFieldLevelDifferenciation objfield = new FieldLevelDifferenciation();

    ITransactionLog objtransaction = new TransactionLogModel();
    IVendorDocuments objVendor = new Vendor_Documents();
    Validate objval = new Validate();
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
                if (Session["login_vendor_id"] != null || Session["login_user_cat"] != null)
                {
                    Field_Level_Validations();
                    if (Session["login_user_cat"].ToString() == "IND")
                    {
                        Get_state_city();
                    }
                    if (Session["login_user_cat"].ToString() == "FOR")
                    {
                        lbl_finance.Text = "2";
                        lbl_original.Text = "3";
                        legal.Visible = false;
                    }
                    Showdata();
                    objlegal.GetCompanyRegWith(ddl_company_reg_with);
                    Get_Legal_Info();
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

    private void Showdata()
    {
        try
        {
            Label lbl_vendor_code = (Label)header.FindControl("lbl_vendor_code");
            Label lbl_vendor_name = (Label)header.FindControl("lbl_vendor_name");
            int id = Convert.ToInt32(Session["login_vendor_id"].ToString());
            DataSet ds = objuser.Get_userdetails_after_login(id);
            if (ds.Tables[0].Rows.Count > 0)
            {

                if (ds.Tables[0].Rows[0]["FormSubmitted"].ToString() == "Y" && ds.Tables[0].Rows[0]["Discrepancy_Status"].ToString() != "Y")
                {
                    EnableField();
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
                    lbl_vendor_name.Text = ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                }
                else
                {
                    lbl_vendor_name.Text = "NA";
                }

                //NEW
                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString()))
                {
                    string Traderflag = "0";
                    string ServiceSubContractor = "0";
                    string Manufacturer = "0";

                    var Nature_of_business = ds.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString().Split(',');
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

                    if (ServiceSubContractor == "1")
                    {
                        //tr_PWD_Electrical.Visible = true;
                        spn_shop.Visible = true;
                        rfv_txt_shop_establish_certifi.Enabled = true;
                    }
                    //else
                    //{
                    //    tr_PWD_Electrical.Visible = false;
                    //}
                    //if (ServiceSubContractor=="1" || Manufacturer == "1")
                    //{
                    //    tr_List_of_Plant_machi.Visible = true;
                    //}
                    //else
                    //{
                    //    tr_List_of_Plant_machi.Visible = false;
                    //}

                }
                //
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_state_city()
    {
        try
        {
            DataSet dt = new DataSet();
            dt = objuser.Get_India_country_id();
            if (dt.Tables[0].Rows.Count > 0)
            {
                int country_id = Convert.ToInt32(dt.Tables[0].Rows[0]["country_id"].ToString());
                Get_auth_distri_state(country_id);
                Get_associated_state(country_id);
                ddl_associated_city.Items.Add(new ListItem("Select", "0"));
                ddl_auth_distri_city.Items.Add(new ListItem("Select", "0"));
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
            if (Session["login_vendor_id"].ToString() != "")
            {
                DataSet dt = new DataSet();
                dt = objuser.Get_India_country_id();
                if (dt.Tables[0].Rows.Count > 0)
                {
                    int country_id = Convert.ToInt32(dt.Tables[0].Rows[0]["country_id"].ToString());
                    Get_auth_distri_state(country_id);
                    Get_associated_state(country_id);
                    DataSet ds = objlegal.GetLegalInformation(Convert.ToInt32(Session["login_vendor_id"].ToString()));
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_name"].ToString()))
                        {
                            txt_auth_distri_name.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_name"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_state"].ToString()))
                        {
                            ddl_auth_distri_state.SelectedValue = ds.Tables[0].Rows[0]["vendor_auth_distributor_state"].ToString();
                            objlegal.GetCity(country_id, Convert.ToInt32(ddl_auth_distri_state.SelectedValue), ddl_auth_distri_city);
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_state"].ToString()))
                        {
                            ddl_associated_state.SelectedValue = ds.Tables[0].Rows[0]["vendor_associated_state"].ToString();
                            objlegal.GetCity(country_id, Convert.ToInt32(ddl_associated_state.SelectedValue), ddl_associated_city);
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_city"].ToString()))
                        {
                            ddl_auth_distri_city.SelectedValue = ds.Tables[0].Rows[0]["vendor_auth_distributor_city"].ToString();
                            
                            if (ddl_auth_distri_city.SelectedItem.Text.ToString() == "other" || ddl_auth_distri_city.SelectedItem.Text.ToString() == "Other")
                            {
                                txt_auth_distri_OtherCity.Visible = true;
                            }
                            else
                            {
                                txt_auth_distri_OtherCity.Visible = false;
                            }
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_city"].ToString()))
                        {
                            ddl_associated_city.SelectedValue = ds.Tables[0].Rows[0]["vendor_associated_city"].ToString();

                            if (ddl_associated_city.SelectedItem.Text.ToString() == "other" || ddl_associated_city.SelectedItem.Text.ToString() == "Other")
                            {
                                txt_associated_OtherCity.Visible = true;
                            }
                            else
                            {
                                txt_associated_OtherCity.Visible = false;
                            }
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_contact_person"].ToString()))
                        {
                            txt_auth_distri_contact_person.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_contact_person"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_email"].ToString()))
                        {
                            txt_auth_distri_emailid.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_email"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_ph_no1"].ToString()))
                        {
                            txt_auth_distri_ph_no.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_ph_no1"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_pin_code"].ToString()))
                        {
                            txt_auth_distri_code.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_pin_code"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_Desg"].ToString()))
                        {
                            txt_auth_distri_desg.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_Desg"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_fax_no"].ToString()))
                        {
                            txt_auth_distri_fax_no.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_fax_no"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_name"].ToString()))
                        {
                            txt_associated_name.Text = ds.Tables[0].Rows[0]["vendor_associated_name"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_contact_person"].ToString()))
                        {
                            txt_associated_contact_person.Text = ds.Tables[0].Rows[0]["vendor_associated_contact_person"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_email"].ToString()))
                        {
                            txt_associated_emailid.Text = ds.Tables[0].Rows[0]["vendor_associated_email"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_ph_no1"].ToString()))
                        {
                            txt_associated_ph_no.Text = ds.Tables[0].Rows[0]["vendor_associated_ph_no1"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_pin_code"].ToString()))
                        {
                            txt_associated_pin_code.Text = ds.Tables[0].Rows[0]["vendor_associated_pin_code"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_Desg"].ToString()))
                        {
                            txt_associated_desg.Text = ds.Tables[0].Rows[0]["vendor_associated_Desg"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_fax_no"].ToString()))
                        {
                            txt_associated_fax_no.Text = ds.Tables[0].Rows[0]["vendor_associated_fax_no"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_Registered_with"].ToString()))
                        {
                            ddl_company_reg_with.SelectedValue = ds.Tables[0].Rows[0]["vendor_company_Registered_with"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_Factory_License"].ToString()))
                        {
                            txt_factory_License.Text = ds.Tables[0].Rows[0]["vendor_company_Factory_License"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_shop_certificate"].ToString()))
                        {
                            txt_shop_establish_certifi.Text = ds.Tables[0].Rows[0]["vendor_company_shop_certificate"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_labor_certificate"].ToString()))
                        {
                            txt_Labor_Commissioner.Text = ds.Tables[0].Rows[0]["vendor_company_labor_certificate"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_Drug_License"].ToString()))
                        {
                            txt_Drug_License_Details.Text = ds.Tables[0].Rows[0]["vendor_company_Drug_License"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_PWD_License"].ToString()))
                        {
                            txt_PWD_Electrical.Text = ds.Tables[0].Rows[0]["vendor_company_PWD_License"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_Inspectorate_of_Boiler"].ToString()))
                        {
                            txt_reg_certifi.Text = ds.Tables[0].Rows[0]["vendor_company_Inspectorate_of_Boiler"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_Inspectorate_of_explosive"].ToString()))
                        {
                            txt_reg_certi_insp_of_explosive.Text = ds.Tables[0].Rows[0]["vendor_company_Inspectorate_of_explosive"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_list_of_plant"].ToString()))
                        {
                            txt_List_of_Plant.Text = ds.Tables[0].Rows[0]["vendor_company_list_of_plant"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_company_Transport_Facilities"].ToString()))
                        {
                            txt_Transport_Facilities.Text = ds.Tables[0].Rows[0]["vendor_company_Transport_Facilities"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_address"].ToString()))
                        {
                            txt_auth_distri_address.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_address"].ToString();
                        }

                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_address"].ToString()))
                        {
                            txt_associated_address.Text = ds.Tables[0].Rows[0]["vendor_associated_address"].ToString();
                        }
                        //
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_mobile_no1"].ToString()))
                        {
                            txt_auth_distri_Mobile_No.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_mobile_no1"].ToString();
                        }
                        else
                        {
                            txt_auth_distri_Mobile_No.Text = "NA";
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_mobile_no1"].ToString()))
                        {
                            txt_associated_Mobile_no.Text = ds.Tables[0].Rows[0]["vendor_associated_mobile_no1"].ToString();
                        }
                        else
                        {
                            txt_associated_Mobile_no.Text = "NA";
                        }
                        //
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_auth_distributor_OtherCity"].ToString()))
                        {
                            txt_auth_distri_OtherCity.Text = ds.Tables[0].Rows[0]["vendor_auth_distributor_OtherCity"].ToString();
                        }
                        if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_associated_OtherCity"].ToString()))
                        {
                            txt_associated_OtherCity.Text = ds.Tables[0].Rows[0]["vendor_associated_OtherCity"].ToString();
                        }

                        //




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

    protected void ddl_associated_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_associated_state.SelectedIndex > 0)
            {
                Get_associated_City(Convert.ToInt32(ddl_associated_state.SelectedValue.ToString()));
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void ddl_auth_distri_state_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddl_auth_distri_state.SelectedIndex > 0)
            {
                Get_auth_distri_City(Convert.ToInt32(ddl_auth_distri_state.SelectedValue.ToString()));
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

    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            object[] InsertData = new object[35];
            if (Session["login_vendor_id"].ToString() != null)
            {
                InsertData[0] = Session["login_vendor_id"].ToString();
                if (!string.IsNullOrEmpty(txt_auth_distri_name.Text.ToString()))
                {
                    InsertData[1] = Server.HtmlEncode(txt_auth_distri_name.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[1] = DBNull.Value;
                }
                if (ddl_auth_distri_state.SelectedValue != "0")
                {
                    InsertData[2] = ddl_auth_distri_state.SelectedValue;
                }
                else
                {
                    InsertData[2] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_auth_distri_contact_person.Text.ToString()))
                {
                    InsertData[3] = Server.HtmlEncode(txt_auth_distri_contact_person.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[3] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_auth_distri_emailid.Text.ToString()))
                {
                    InsertData[4] = Server.HtmlEncode(txt_auth_distri_emailid.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[4] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_auth_distri_ph_no.Text.ToString()))
                {
                    InsertData[5] = Server.HtmlEncode(txt_auth_distri_ph_no.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[5] = DBNull.Value;
                }
                if (ddl_auth_distri_city.SelectedValue != "0")
                {
                    InsertData[6] = ddl_auth_distri_city.SelectedValue;
                }
                else
                {
                    InsertData[6] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_auth_distri_code.Text.ToString()))
                {
                    InsertData[7] = Server.HtmlEncode(txt_auth_distri_code.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[7] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_auth_distri_desg.Text.ToString()))
                {
                    InsertData[8] = Server.HtmlEncode(txt_auth_distri_desg.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[8] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_auth_distri_fax_no.Text.ToString()))
                {
                    InsertData[9] = Server.HtmlEncode(txt_auth_distri_fax_no.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[9] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_associated_name.Text.ToString()))
                {
                    InsertData[10] = Server.HtmlEncode(txt_associated_name.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[10] = DBNull.Value;
                }
                if (ddl_associated_state.SelectedValue != "0")
                {
                    InsertData[11] = ddl_associated_state.SelectedValue;
                }
                else
                {
                    InsertData[11] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_auth_distri_contact_person.Text.ToString()))
                {
                    InsertData[12] = Server.HtmlEncode(txt_associated_contact_person.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[12] = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(txt_associated_emailid.Text.ToString()))
                {
                    InsertData[13] = Server.HtmlEncode(txt_associated_emailid.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[13] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_associated_ph_no.Text.ToString()))
                {
                    InsertData[14] = Server.HtmlEncode(txt_associated_ph_no.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[14] = DBNull.Value;
                }
                if (ddl_associated_city.SelectedValue != "0")
                {
                    InsertData[15] = ddl_associated_city.SelectedValue;
                }
                else
                {
                    InsertData[15] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_associated_pin_code.Text.ToString()))
                {
                    InsertData[16] = Server.HtmlEncode(txt_associated_pin_code.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[16] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_associated_desg.Text.ToString()))
                {
                    InsertData[17] = Server.HtmlEncode(txt_associated_desg.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[17] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_associated_fax_no.Text.ToString()))
                {
                    InsertData[18] = Server.HtmlEncode(txt_associated_fax_no.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[18] = DBNull.Value;
                }
                if (ddl_company_reg_with.SelectedValue != "0")
                {
                    InsertData[19] = ddl_company_reg_with.SelectedValue;
                }
                else
                {
                    InsertData[19] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_factory_License.Text.ToString()))
                {
                    InsertData[20] = Server.HtmlEncode(txt_factory_License.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[20] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_shop_establish_certifi.Text.ToString()))
                {
                    InsertData[21] = Server.HtmlEncode(txt_shop_establish_certifi.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[21] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_Labor_Commissioner.Text.ToString()))
                {
                    InsertData[22] = Server.HtmlEncode(txt_Labor_Commissioner.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[22] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_Drug_License_Details.Text.ToString()))
                {
                    InsertData[23] = Server.HtmlEncode(txt_Drug_License_Details.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[23] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_PWD_Electrical.Text.ToString()))
                {
                    InsertData[24] = Server.HtmlEncode(txt_PWD_Electrical.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[24] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_reg_certifi.Text.ToString()))
                {
                    InsertData[25] = Server.HtmlEncode(txt_reg_certifi.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[25] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_reg_certi_insp_of_explosive.Text.ToString()))
                {
                    InsertData[26] = Server.HtmlEncode(txt_reg_certi_insp_of_explosive.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[26] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_List_of_Plant.Text.ToString()))
                {
                    InsertData[27] = Server.HtmlEncode(txt_List_of_Plant.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[27] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_Transport_Facilities.Text.ToString()))
                {
                    InsertData[28] = Server.HtmlEncode(txt_Transport_Facilities.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[28] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_auth_distri_address.Text.ToString()))
                {
                    InsertData[29] = Server.HtmlEncode(txt_auth_distri_address.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[29] = DBNull.Value;
                }
                if (!string.IsNullOrEmpty(txt_associated_address.Text.ToString()))
                {
                    InsertData[30] = Server.HtmlEncode(txt_associated_address.Text).Replace("'", "''");
                }
                else
                {
                    InsertData[30] = DBNull.Value;
                }

                InsertData[31] = objval.OnlyValid(txt_auth_distri_Mobile_No.Text.Trim().ToString());
                InsertData[32] = objval.OnlyValid(txt_associated_Mobile_no.Text.Trim().ToString());

                //
                InsertData[33] = objval.OnlyValid(txt_auth_distri_OtherCity.Text.Trim().ToString());
                InsertData[34] = objval.OnlyValid(txt_associated_OtherCity.Text.Trim().ToString());
                //

                string msg = objlegal.Update_Legal_Information(InsertData);
                if (Convert.ToInt32(msg) > 0)
                {
                    success.Visible = true;
                    lbl_success.Text = MessageModel.information_updated_next;
                    #region TransactionLog
                    object[] transaction = new object[10];
                    transaction[0] = "dbo.tbl_vendor_legal_information";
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

    public void Field_Level_Validations()
    {
        try
        {
            DataSet ds = new DataSet();
            if (Session["login_vendor_id"].ToString() != null || Session["login_user_cat"].ToString() != null)
            {
                string vendor_type = Session["login_vendor_type"].ToString();
                int id = Convert.ToInt32(Session["login_vendor_id"].ToString());
                DataSet ds_user_detail = objuser.Get_userdetails_after_login(id);
                if (ds_user_detail.Tables[0].Rows.Count > 0)
                {
                    string nature_of_bussiness = ds_user_detail.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString();
                    string industry_type = ds_user_detail.Tables[0].Rows[0]["login_Industry_type"].ToString();
                    ds = objfield.Get_Tr_Visible_True(vendor_type, nature_of_bussiness, industry_type, "legal_information.aspx");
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

    private void Get_auth_distri_state(int id)
    {
        try
        {
            ds1 = objuser.Get_State(id);
            ddl_auth_distri_state.Items.Clear();
            ddl_auth_distri_state.Items.Add(new ListItem("Select", "0"));
            if (ds1.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds1.Tables[0].Rows)
                {
                    ddl_auth_distri_state.Items.Add(new ListItem(dr1["state_name"].ToString(), dr1["state_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_associated_state(int id)
    {
        try
        {
            ds1 = objuser.Get_State(id);
            ddl_associated_state.Items.Clear();
            ddl_associated_state.Items.Add(new ListItem("Select", "0"));
            if (ds1.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds1.Tables[0].Rows)
                {
                    ddl_associated_state.Items.Add(new ListItem(dr1["state_name"].ToString(), dr1["state_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_associated_City(int id)
    {
        try
        {
            ds1 = objuser.Get_City(id);
            ddl_associated_city.Items.Clear();
            ddl_associated_city.Items.Add(new ListItem("Select", "0"));
            if (ds1.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds1.Tables[0].Rows)
                {
                    ddl_associated_city.Items.Add(new ListItem(dr1["city_name"].ToString(), dr1["city_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Get_auth_distri_City(int id)
    {
        try
        {
            ds1 = objuser.Get_City(id);
            ddl_auth_distri_city.Items.Clear();
            ddl_auth_distri_city.Items.Add(new ListItem("Select", "0"));
            if (ds1.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr1 in ds1.Tables[0].Rows)
                {
                    ddl_auth_distri_city.Items.Add(new ListItem(dr1["city_name"].ToString(), dr1["city_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void EnableField()
    {
        try
        {
            txt_auth_distri_name.Enabled = false;
            txt_auth_distri_address.Enabled = false;
            ddl_auth_distri_state.Enabled = false;
            ddl_auth_distri_city.Enabled = false;
            txt_auth_distri_code.Enabled = false;
            txt_auth_distri_contact_person.Enabled = false;
            txt_auth_distri_desg.Enabled = false;
            txt_auth_distri_emailid.Enabled = false;
            txt_auth_distri_ph_no.Enabled = false;
            txt_auth_distri_fax_no.Enabled = false;
            txt_associated_name.Enabled = false;
            txt_associated_address.Enabled = false;
            ddl_associated_state.Enabled = false;
            ddl_associated_city.Enabled = false;
            txt_associated_pin_code.Enabled = false;
            txt_associated_contact_person.Enabled = false;
            txt_associated_desg.Enabled = false;
            txt_associated_emailid.Enabled = false;
            txt_associated_ph_no.Enabled = false;
            txt_associated_fax_no.Enabled = false;
            ddl_company_reg_with.Enabled = false;
            txt_factory_License.Enabled = false;
            txt_shop_establish_certifi.Enabled = false;
            txt_Labor_Commissioner.Enabled = false;
            txt_Drug_License_Details.Enabled = false;
            txt_PWD_Electrical.Enabled = false;
            txt_reg_certifi.Enabled = false;
            txt_reg_certi_insp_of_explosive.Enabled = false;
            txt_List_of_Plant.Enabled = false;
            txt_Transport_Facilities.Enabled = false;

            txt_auth_distri_OtherCity.Enabled = false;
            txt_auth_distri_Mobile_No.Enabled = false;
            txt_associated_OtherCity.Enabled = false;
            txt_associated_Mobile_no.Enabled = false;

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
                    Response.Redirect("legal-information-preview.aspx", false);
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
                            if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["legal_sts"].ToString() == "N")
                            {
                                Response.Redirect("legal_information.aspx", false);
                                return;
                            }
                            else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_info_sts"].ToString() == "N")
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


    protected void ddl_associated_city_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_associated_city.SelectedItem.Text.ToString() == "Other" || ddl_associated_city.SelectedItem.Text.ToString() == "other")
        {
            txt_associated_OtherCity.Visible = true;
        }
        else
        {
            txt_associated_OtherCity.Visible = false;
        }
    }

    protected void ddl_auth_distri_city_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddl_auth_distri_city.SelectedItem.Text.ToString() == "Other" || ddl_auth_distri_city.SelectedItem.Text.ToString() == "other")
        {
            txt_auth_distri_OtherCity.Visible = true;
        }
        else
        {
            txt_auth_distri_OtherCity.Visible = false;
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
