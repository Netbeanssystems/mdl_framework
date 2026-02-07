using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class BalanceConfirmation_Control_Vendor_Balance_confirmationEn : Online_BCSAdminSession
{
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
    jobportal objdal = new jobportal();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            #region check sql injection
            if (Check_SQL_Injection() == false)
            {
                Response.Redirect("../Error.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            #endregion

            if (Request.QueryString["ID"] !=null)
            {
                string Where = " where Balance_Id='"+ objdal.Decode(Request.QueryString["ID"].ToString()) + "' and Status='APP' AND Del_Sts='N' ";
                DataSet ds = objBCS.Online_BCS_Balance_ConfirmationList(Where);
                if (ds.Tables[0].Rows.Count>0)
                {
                    string WhereTemplate = " where TemplateType='E' and Status='APP' AND Del_sts='N'";
                    DataSet dsTemplate = objBCS.Online_BCS_mst_Template_WhereClause(WhereTemplate);
                    string TemplateBody = WebUtility.HtmlDecode(dsTemplate.Tables[0].Rows[0]["TemplateBody"].ToString());

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_Code"].ToString()))
                    {
                        lbl_Vendor_Code.Text = lbl_Vendor_Code1.Text = lbl_Vendor_Code2.Text=ds.Tables[0].Rows[0]["Vendor_Code"].ToString();
                    }
                    //Address
                    #region Vendor Address

                    string AddressLine1 = "";
                    string AddressLine2 = "";
                    string AddressLine3 = "";
                    string AddressLine4 = "";

                    //Line 1
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Address01"].ToString()))
                    {
                        AddressLine1 += ds.Tables[0].Rows[0]["Address01"].ToString() + ",";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Address02"].ToString()))
                    {
                        AddressLine1 += ds.Tables[0].Rows[0]["Address02"].ToString() + ",";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Address03"].ToString()))
                    {
                        AddressLine1 += ds.Tables[0].Rows[0]["Address03"].ToString() + ",";
                    }
                    //Line 2
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Address04"].ToString()))
                    {
                        AddressLine2 += ds.Tables[0].Rows[0]["Address04"].ToString() + ",";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Address05"].ToString()))
                    {
                        AddressLine2 += ds.Tables[0].Rows[0]["Address05"].ToString() + ",";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Address06"].ToString()))
                    {
                        AddressLine2 += ds.Tables[0].Rows[0]["Address06"].ToString() + ",";
                    }
                    //Line 3

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Address07"].ToString()))
                    {
                        AddressLine3 += ds.Tables[0].Rows[0]["Address07"].ToString() + ",";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Address08"].ToString()))
                    {
                        AddressLine3 += ds.Tables[0].Rows[0]["Address08"].ToString() + ",";
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Address09"].ToString()))
                    {
                        AddressLine3 += ds.Tables[0].Rows[0]["Address09"].ToString() + ",";
                    }
                    //Line 4
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Address10"].ToString()))
                    {
                        AddressLine4 += ds.Tables[0].Rows[0]["Address10"].ToString() + ",";
                    }

                    if (string.IsNullOrEmpty(AddressLine3) && string.IsNullOrEmpty(AddressLine4))
                    {
                        tr_address3.Visible = false;
                        tr_address4.Visible = false;
                        AddressLine2 = AddressLine2.TrimEnd(',');
                    }
                    else if (string.IsNullOrEmpty(AddressLine3))
                    {
                        tr_address3.Visible = false;
                        AddressLine3 = AddressLine3.TrimEnd(',');
                    }
                    else if (string.IsNullOrEmpty(AddressLine4))
                    {
                        tr_address4.Visible = false;
                        AddressLine3 = AddressLine3.TrimEnd(',');
                    }
                    else
                    {
                        AddressLine4 = AddressLine4.TrimEnd(',');
                    }
                    //lblAddressLine1.Text = lblAddressLine11.Text = AddressLine1;
                    //lblAddressLine2.Text = lblAddressLine22.Text = AddressLine2;
                    //lblAddressLine3.Text = lblAddressLine33.Text = AddressLine3;
                    //lblAddressLine4.Text = lblAddressLine44.Text = AddressLine4;
                    lblAddressLine1.Text = lblAddressLine11.Text = AddressLine1;
                    lblAddressLine2.Text = lblAddressLine22.Text = AddressLine2;
                    lblAddressLine3.Text = AddressLine3;
                    lblAddressLine4.Text = AddressLine4;

                    #region Vendor Logic for Part B
                    if (string.IsNullOrEmpty(AddressLine3) && string.IsNullOrEmpty(AddressLine4))
                    {
                        lblAddressLine33.Text = "Vendor Code-" + ds.Tables[0].Rows[0]["Vendor_Code"].ToString();
                        P_vendor_Code.Visible = false;
                    }
                    else if (string.IsNullOrEmpty(AddressLine3) && (!string.IsNullOrEmpty(AddressLine4)))
                    {
                        lblAddressLine33.Text = AddressLine4;
                        lblAddressLine44.Text = "Vendor Code-" + ds.Tables[0].Rows[0]["Vendor_Code"].ToString();
                        P_vendor_Code.Visible = false;
                    }
                    else if (string.IsNullOrEmpty(AddressLine4))
                    {
                        lblAddressLine3.Text = AddressLine3;
                        lblAddressLine44.Text = "Vendor Code-" + ds.Tables[0].Rows[0]["Vendor_Code"].ToString();
                        P_vendor_Code.Visible = false;
                    }
                    else if (!string.IsNullOrEmpty(AddressLine3) && (!string.IsNullOrEmpty(AddressLine4)))
                    {
                        lblAddressLine33.Text = AddressLine3;
                        lblAddressLine44.Text = AddressLine4;
                        P_vendor_Code.Visible = true;
                    }
                    #endregion

                    #endregion
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Run_Date"].ToString()))
                    {
                        TemplateBody = TemplateBody.Replace("@RUNDATE@", ds.Tables[0].Rows[0]["Run_Date"].ToString().Replace('.', '/'));
                        lbl_RUNDATE.Text = ds.Tables[0].Rows[0]["Run_Date"].ToString().Replace('.', '/');

                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["As_On_Date"].ToString()))
                    {
                        lbl_As_On_Date1.Text = ds.Tables[0].Rows[0]["As_On_Date"].ToString().Replace('.', '/');
                        TemplateBody = TemplateBody.Replace("@ASONDATE@", ds.Tables[0].Rows[0]["As_On_Date"].ToString().Replace('.', '/'));
                    }
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Balance_Amount"].ToString()))
                    {
                        lbl_Balance_Amount1.Text = ds.Tables[0].Rows[0]["Balance_Amount"].ToString();
                        TemplateBody = TemplateBody.Replace("@BALANCEAMOUNT@", ds.Tables[0].Rows[0]["Balance_Amount"].ToString());
                    }
                    //Conpany Info
                    string WhereCompany = " where Id='1' and  Del_status='N' AND Status='APP'";
                    DataSet dsCompany = objBCS.Online_BCS_Get_comapny_info(WhereCompany);
                    if (dsCompany.Tables[0].Rows.Count>0)
                    {
                        if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["Comapny_name"].ToString()))
                        {
                            lbl_CompanyName.Text = dsCompany.Tables[0].Rows[0]["Comapny_name"].ToString();
                            TemplateBody = TemplateBody.Replace("@COMPANYNAME@", dsCompany.Tables[0].Rows[0]["Comapny_name"].ToString());
                        }
                        if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["Designation"].ToString()))
                        {
                            lbl_Designation.Text = dsCompany.Tables[0].Rows[0]["Designation"].ToString();
                        }

                        if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine1"].ToString()))
                        {
                            lblCompany_AddressLine1.Text = dsCompany.Tables[0].Rows[0]["AddressLine1"].ToString();
                        }
                        if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine2"].ToString()))
                        {
                            lblCompany_AddressLine2.Text = dsCompany.Tables[0].Rows[0]["AddressLine2"].ToString();
                        }
                        if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine3"].ToString()))
                        {
                            lblCompany_AddressLine3.Text = dsCompany.Tables[0].Rows[0]["AddressLine3"].ToString();
                        }

                        string Address = "";

                        if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine4"].ToString()))
                        {
                            Address+=dsCompany.Tables[0].Rows[0]["AddressLine4"].ToString()+",";
                        }
                        if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine5"].ToString()))
                        {
                            Address += dsCompany.Tables[0].Rows[0]["AddressLine5"].ToString() + ",";
                        }
                        if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine6"].ToString()))
                        {
                            Address += dsCompany.Tables[0].Rows[0]["AddressLine6"].ToString() + ",";
                        }
                        if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine7"].ToString()))
                        {
                            Address += dsCompany.Tables[0].Rows[0]["AddressLine7"].ToString() + ",";
                        }
                        if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine8"].ToString()))
                        {
                            Address += dsCompany.Tables[0].Rows[0]["AddressLine8"].ToString() + ",";
                        }
                        if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine9"].ToString()))
                        {
                            Address += dsCompany.Tables[0].Rows[0]["AddressLine9"].ToString() + ",";
                        }
                        if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["AddressLine10"].ToString()))
                        {
                            Address += dsCompany.Tables[0].Rows[0]["AddressLine10"].ToString() + ",";
                        }
                        Address = Address.TrimEnd(',');
                        lblCompany_AddressLine4.Text = Address;

                        if (!string.IsNullOrEmpty(dsCompany.Tables[0].Rows[0]["Email_ID"].ToString()))
                        {
                            lbl_Email_ID.Text = dsCompany.Tables[0].Rows[0]["Email_ID"].ToString();
                        }
                    }

                    div_TemplateBody.InnerHtml = TemplateBody;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");

    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }

}