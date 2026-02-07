using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MDLJobPortal_control_JoiningFormStep3 : JobPortalAdminSession
{
    jobportal objdal = new jobportal();
    IJob_User obj_JobUser = new Job_User();
    IJob_Admin objJob = new Job_Admin();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                string whereClause = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Del_sts='N' and Status='APP'  ";
                DataSet ds = obj_JobUser.GetJoining_FormDetailWhereClause(whereClause);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    txtEPersonName.Text = ds.Tables[0].Rows[0]["EPersonName"].ToString();
                    txtERelationship.Text = ds.Tables[0].Rows[0]["ERelationship"].ToString();
                    txtEAddressLine1.Text = ds.Tables[0].Rows[0]["EAddressLine1"].ToString();
                    txtEAddressLine2.Text = ds.Tables[0].Rows[0]["EAddressLine2"].ToString();
                    txtECity.Text = ds.Tables[0].Rows[0]["ECity"].ToString();
                    txtEPinCode.Text = ds.Tables[0].Rows[0]["EPinCode"].ToString();
                    txtELandline.Text = ds.Tables[0].Rows[0]["ELandline"].ToString();
                    txtEMobile.Text = ds.Tables[0].Rows[0]["EMobile"].ToString();
                    txtFName.Text = ds.Tables[0].Rows[0]["FName"].ToString();
                    txtFOccupation.Text = ds.Tables[0].Rows[0]["FOccupation"].ToString();
                    txtFNetIncome.Text = ds.Tables[0].Rows[0]["FNetIncome"].ToString();
                    rbtnFStaying.SelectedValue = ds.Tables[0].Rows[0]["FStaying"].ToString();
                    txtFBirthDate.Text = ds.Tables[0].Rows[0]["FBirthDate"].ToString();
                    txtMName.Text = ds.Tables[0].Rows[0]["MName"].ToString();
                    txtMOccupation.Text = ds.Tables[0].Rows[0]["MOccupation"].ToString();
                    txtMNetIncome.Text = ds.Tables[0].Rows[0]["MNetIncome"].ToString();
                    rbtnMStaying.SelectedValue = ds.Tables[0].Rows[0]["MStaying"].ToString();
                    txtMBirthDate.Text = ds.Tables[0].Rows[0]["MBirthDate"].ToString();
                    txtSPName.Text = ds.Tables[0].Rows[0]["SPName"].ToString();
                    txtSPOccupation.Text = ds.Tables[0].Rows[0]["SPOccupation"].ToString();
                    txtSPNetIncome.Text = ds.Tables[0].Rows[0]["SPNetIncome"].ToString();
                    rbtnSPStaying.SelectedValue = ds.Tables[0].Rows[0]["SPStaying"].ToString();
                    txtSPBirthDate.Text = ds.Tables[0].Rows[0]["SPBirthDate"].ToString();
                    txtSIName1.Text = ds.Tables[0].Rows[0]["SIName1"].ToString();
                    txtSPOccupation1.Text = ds.Tables[0].Rows[0]["SPOccupation1"].ToString();
                    txtSPNetIncome1.Text = ds.Tables[0].Rows[0]["SPNetIncome1"].ToString();
                    rbtnSPStaying1.SelectedValue = ds.Tables[0].Rows[0]["SPStaying1"].ToString();
                    txtSPBirthDate1.Text = ds.Tables[0].Rows[0]["SPBirthDate1"].ToString();
                    txtSIName2.Text = ds.Tables[0].Rows[0]["SIName2"].ToString();
                    txtSIOccupation2.Text = ds.Tables[0].Rows[0]["SIOccupation2"].ToString();
                    txtSINetIncome2.Text = ds.Tables[0].Rows[0]["SINetIncome2"].ToString();
                    rbtnSIStaying2.SelectedValue = ds.Tables[0].Rows[0]["SIStaying2"].ToString();
                    txtSIBirthDate2.Text = ds.Tables[0].Rows[0]["SIBirthDate2"].ToString();
                    txtSIName3.Text = ds.Tables[0].Rows[0]["SIName3"].ToString();
                    txtSIOccupation3.Text = ds.Tables[0].Rows[0]["SIOccupation3"].ToString();
                    txtSINetIncome3.Text = ds.Tables[0].Rows[0]["SINetIncome3"].ToString();
                    rbtnSIStaying3.SelectedValue = ds.Tables[0].Rows[0]["SIStaying3"].ToString();
                    txtSIBirthDate3.Text = ds.Tables[0].Rows[0]["SIBirthDate3"].ToString();
                    txtCName1.Text = ds.Tables[0].Rows[0]["CName1"].ToString();
                    txtCOccupation1.Text = ds.Tables[0].Rows[0]["COccupation1"].ToString();
                    txtCNetIncome1.Text = ds.Tables[0].Rows[0]["CNetIncome1"].ToString();
                    rbtnCStaying1.SelectedValue = ds.Tables[0].Rows[0]["CStaying1"].ToString();
                    txtCBirthDate1.Text = ds.Tables[0].Rows[0]["CBirthDate1"].ToString();
                    rbtnCGender1.SelectedValue = ds.Tables[0].Rows[0]["CGender1"].ToString();
                    txtCName2.Text = ds.Tables[0].Rows[0]["CName2"].ToString();
                    txtCOccupation2.Text = ds.Tables[0].Rows[0]["COccupation2"].ToString();
                    txtCNetIncome2.Text = ds.Tables[0].Rows[0]["CNetIncome2"].ToString();
                    rbtnCStaying2.SelectedValue = ds.Tables[0].Rows[0]["CStaying2"].ToString();
                    txtCBirthDate2.Text = ds.Tables[0].Rows[0]["CBirthDate2"].ToString();
                    rbtnCGender2.SelectedValue = ds.Tables[0].Rows[0]["CGender2"].ToString();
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
            object[] data = new object[60];
            data[0] = txtEPersonName.Text.ToString();
            data[1] = txtERelationship.Text.ToString();
            data[2] = txtEAddressLine1.Text.ToString();
            data[3] = txtEAddressLine2.Text.ToString();
            data[4] = txtECity.Text.ToString();
            data[5] = txtEPinCode.Text.ToString();
            data[6] = txtELandline.Text.ToString();
            data[7] = txtEMobile.Text.ToString();
            data[8] = txtFName.Text.ToString();
            data[9] = txtFOccupation.Text.ToString();
            data[10] = txtFNetIncome.Text.ToString();
            data[11] = rbtnFStaying.SelectedValue.ToString();
            data[12] = objdal.DateConvert(txtFBirthDate.Text.ToString());
            data[13] = txtMName.Text.ToString();
            data[14] = txtMOccupation.Text.ToString();
            data[15] = txtMNetIncome.Text.ToString();
            data[16] = rbtnMStaying.SelectedValue.ToString();
            data[17] = objdal.DateConvert(txtMBirthDate.Text.ToString());
            data[18] = txtSPName.Text.ToString();
            data[19] = txtSPOccupation.Text.ToString();
            data[20] = txtSPNetIncome.Text.ToString();
            data[21] = rbtnSPStaying.SelectedValue.ToString();
            data[22] = objdal.DateConvert(txtSPBirthDate.Text.ToString());
            data[23] = txtSIName1.Text.ToString();
            data[24] = txtSPOccupation1.Text.ToString();
            data[25] = txtSPNetIncome1.Text.ToString();
            data[26] = rbtnSPStaying1.SelectedValue.ToString();
            data[27] = objdal.DateConvert(txtSPBirthDate1.Text.ToString());
            data[28] = txtSIName2.Text.ToString();
            data[29] = txtSIOccupation2.Text.ToString();
            data[30] = txtSINetIncome2.Text.ToString();
            data[31] = rbtnSIStaying2.SelectedValue.ToString();
            data[32] = objdal.DateConvert(txtSIBirthDate2.Text.ToString());
            data[33] = txtSIName3.Text.ToString();
            data[34] = txtSIOccupation3.Text.ToString();
            data[35] = txtSINetIncome3.Text.ToString();
            data[36] = rbtnSIStaying3.SelectedValue.ToString();
            data[37] = objdal.DateConvert(txtSIBirthDate3.Text.ToString());
            data[38] = txtCName1.Text.ToString();
            data[39] = txtCOccupation1.Text.ToString();
            data[40] = txtCNetIncome1.Text.ToString();
            data[41] = rbtnCStaying1.SelectedValue.ToString();
            data[42] = objdal.DateConvert(txtCBirthDate1.Text.ToString());
            data[43] = rbtnCGender1.SelectedValue.ToString();
            data[44] = txtCName2.Text.ToString();
            data[45] = txtCOccupation2.Text.ToString();
            data[46] = txtCNetIncome2.Text.ToString();
            data[47] = rbtnCStaying2.SelectedValue.ToString();
            data[48] = objdal.DateConvert(txtCBirthDate2.Text.ToString());
            data[49] = rbtnCGender2.SelectedValue.ToString();
            data[50] = IpAddress();
            data[51] = objdal.Decode(Request.QueryString["JId"].ToString());
            data[52] = "";

            string succcess = obj_JobUser.Insert_Update_JoiningFormDetailsStep3(data);
            if (succcess != "0")
            {
                Response.Redirect("JoiningFormStep4.aspx?JId=" + objdal.Encode(succcess), false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        Response.Redirect("JoiningFormStep2.aspx?JId=" + Request.QueryString["JId"].ToString(), false);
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

    protected void btnPreview_Click(object sender, EventArgs e)
    {
        Response.Redirect("JoiningFormPrint.aspx?JId=" + Request.QueryString["JId"].ToString(), false);
    }
} 