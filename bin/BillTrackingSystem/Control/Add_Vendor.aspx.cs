using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Microsoft.Security.Application;

public partial class BillTrackingSystem_Control_Add_Vendor : System.Web.UI.Page
{
    IOnline_BalanceConfirmation objBCS = new Online_BalanceConfirmation();
    jobportal objdal = new jobportal();
    IOnline_BTS_AdminLogin objOnlineBTS = new Online_BTS_AdminLogin();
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
            if (!IsPostBack)
            {
                if (Request.QueryString["ID"] != null)
                {
                    BindData();
                    btnSubmit.Text = "Update";
                    lbl_pagename1.Text = lbl_pagename.Text = "Update Vendor";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            //#region Sql Injection Input
            //if (SecureQueryString.IsQueryStringSecure(txtVendorCode.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            ////if (SecureQueryString.IsQueryStringSecure(txt_VendorName.Text.ToString()) == false)
            ////{
            ////    Response.Redirect("../Error.aspx", false);
            ////    Context.ApplicationInstance.CompleteRequest();
            ////    return;
            ////}
            //if (SecureQueryString.IsQueryStringSecure(txtPanNumber.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //if (SecureQueryString.IsQueryStringSecure(txt_Mobile_no.Text.ToString()) == false)
            //{
            //    Response.Redirect("../Error.aspx", false);
            //    Context.ApplicationInstance.CompleteRequest();
            //    return;
            //}
            //#endregion


            if (Page.IsValid)
            {
                if (Request.QueryString["ID"] != null)
                {
                    object[] InsertData = new object[9];
                    InsertData[0] = xssFilter(txtVendorCode.Text.ToString());
                    InsertData[1] = xssFilter(txt_VendorName.Text.Trim());
                    InsertData[2] = xssFilter(txtPanNumber.Text.ToString());
                    InsertData[3] = xssFilter(txtEmailID.Text.ToString());
                    // InsertData[4] = "";//objdal.CreateRandomtext(6);
                    InsertData[4] = IpAddress();
                    InsertData[5] = objdal.Decode(Request.QueryString["ID"].ToString());
                    InsertData[6] = xssFilter(txt_Mdl_VendorEmailID.Text.ToString());
                    InsertData[7] = xssFilter(txt_Mobile_no.Text.ToString());
                    string msg = objOnlineBTS.Online_BTS_UpdateVendorDetails(InsertData);
                    if (msg == "1")
                    {
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Text = "Vendor Updated Successfully!";
                        clearData();
                        //Response.Redirect("Vendor_List.aspx", false);
                    }
                    else
                    {
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Maroon;
                        lblMessage.Text = "Error.";
                    }
                }
                else
                {
                    object[] InsertData = new object[8];
                    InsertData[0] = xssFilter(txtVendorCode.Text.ToString());
                    InsertData[1] = xssFilter(txt_VendorName.Text.Trim());
                    InsertData[2] = xssFilter(txtPanNumber.Text.ToString());
                    InsertData[3] = xssFilter(txtEmailID.Text.ToString());
                    InsertData[4] = xssFilter(txtPanNumber.Text.ToString()); //objdal.CreateRandomtext(6);
                    InsertData[5] = IpAddress();
                    InsertData[6] = xssFilter(txt_Mdl_VendorEmailID.Text.ToString());
                    InsertData[7] = xssFilter(txt_Mobile_no.Text.ToString());
                    string msg = objOnlineBTS.Online_BTS_InsertVendorDetails(InsertData);
                    if (msg == "1")
                    {
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Green;
                        lblMessage.Text = "Vendor Added Successfully!";
                    }
                    else if (msg == "2")
                    {
                        lblMessage.Visible = true;
                        lblMessage.ForeColor = Color.Maroon;
                        lblMessage.Text = "Vendor Already Exists";
                    }
                    clearData();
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
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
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

    private void BindData()
    {
        try
        {

            if (Request.QueryString["ID"] != null)
            {
                string Where = " where Vendor_Id='" + objdal.Decode(Request.QueryString["ID"].ToString()) + "'";
                DataSet ds = objBCS.Online_BCS_Get_VendorDetail(Where);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    txtVendorCode.Text = ds.Tables[0].Rows[0]["Vendor_Code"].ToString();
                    txt_VendorName.Text = ds.Tables[0].Rows[0]["Vendor_Name"].ToString();
                    txtPanNumber.Text = ds.Tables[0].Rows[0]["PAN_No"].ToString();
                    txtEmailID.Text = ds.Tables[0].Rows[0]["EmailID"].ToString();
                    txt_Mobile_no.Text = ds.Tables[0].Rows[0]["Mobile_no"].ToString();
                    txt_Mdl_VendorEmailID.Text = ds.Tables[0].Rows[0]["Mdl_VendorEmailID"].ToString();
                }

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void clearData()
    {
        txtVendorCode.Text = string.Empty;
        txtPanNumber.Text = string.Empty;
        txt_VendorName.Text = string.Empty;
        txtEmailID.Text = string.Empty;
        txt_Mobile_no.Text = string.Empty;
        txt_Mdl_VendorEmailID.Text = string.Empty;
    }
    public string xssFilter(string str)
    {
        return Encoder.HtmlEncode(str);
    }
    private bool Check_SQL_Injection()
    {
        string query_str = Request.QueryString.ToString();
        bool sts = SecureQueryString.IsQueryStringSecure(query_str);
        return sts;
    }
}