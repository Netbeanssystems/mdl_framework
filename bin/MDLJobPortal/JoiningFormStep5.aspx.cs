using System;
using System.Data;
using System.Web.UI;
using Com.MDL.Services;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Drawing;
using System.IO;
using ServiceProvider;
using System.Text;
using System.Web;
using System.Globalization;

public partial class MDLJobPortal_JoiningFormStep5 : JobPortalUserSession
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
                Binddata();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        Response.Redirect("JoiningFormStep4.aspx?JId=" + Request.QueryString["JId"].ToString(), false);
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {
            object[] data = new object[35];

            data[0] = txtPublicServantFullName.Text.ToString();
            data[1] = txtPublicServantDesignationAddress.Text.ToString();
            data[2] = txtPublicServantServiceBelong.Text.ToString();
            data[3] = txtPSSelfName.Text.ToString();
            data[4] = txtPSSelfPositionHeld.Text.ToString();
            data[5] = txtPSSelfIsReturnFiledSeparately.Text.ToString();
            data[6] = txtPSSpouseName.Text.ToString();
            data[7] = txtPSSpousePositionHeld.Text.ToString();
            data[8] = txtPSSpouseIsReturnFiledSeparately.Text.ToString();
            data[9] = txtPSDependentName1.Text.ToString();
            data[10] = txtPSDependentPositionHeld1.Text.ToString();
            data[11] = txtPSDependentIsReturnFiledSeparately1.Text.ToString();
            data[12] = txtPSDependentName2.Text.ToString();
            data[13] = txtPSDependentPositionHeld2.Text.ToString();
            data[14] = txtPSDependentIsReturnFiledSeparately2.Text.ToString();
            data[15] = txtPSDependentName3.Text.ToString();
            data[16] = txtPSDependentPositionHeld3.Text.ToString();
            data[17] = txtPSDependentIsReturnFiledSeparately3.Text.ToString();
            data[18] = txtCashRemark.Text.ToString();
            data[19] = txtInsuranceRemark.Text.ToString();
            data[20] = txtFixedRemark.Text.ToString();
            data[21] = txtShareRemark.Text.ToString();
            data[22] = txtMutualRemark.Text.ToString();
            data[23] = txtPensionSchemeRemark.Text.ToString();
            data[24] = txtOtherInvestmentsRemark.Text.ToString();
            data[25] = txtPersonalLoansRemark.Text.ToString();
            data[26] = txtMotorVehiclesRemark.Text.ToString();
            data[27] = txtJewelleryRemark.Text.ToString();
            data[28] = txtGoldRemark.Text.ToString();
            data[29] = txtSilverRemark.Text.ToString();
            data[30] = txtPreciousMetalsRemark.Text.ToString();
            data[31] = txtCompositeItemsRemark.Text.ToString();
            data[32] = txtAnyOtherAssetsRemark.Text.ToString();
            data[33] = objdal.Decode(Request.QueryString["JId"].ToString());
            data[34] = IpAddress();
            string succcess = obj_JobUser.Insert_Update_JoiningFormDetailsStep5(data);
            if (succcess != "0")
            {
                Response.Redirect("JoiningFormStep6.aspx?JId=" + objdal.Encode(succcess), false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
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
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    public void Binddata()
    {
        string whereClause = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Del_sts='N' and Status='APP'  ";
        DataSet ds = obj_JobUser.GetJoining_FormDetailWhereClause(whereClause);
        if (ds.Tables[0].Rows.Count > 0)
        {
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PublicServantFullName"].ToString()))
            {
                txtPublicServantFullName.Text = ds.Tables[0].Rows[0]["PublicServantFullName"].ToString();
            }
            else
            {
                txtPublicServantFullName.Text = ds.Tables[0].Rows[0]["Salutation"].ToString() + " " + ds.Tables[0].Rows[0]["Full_Name"].ToString();
            }
            txtPublicServantDesignationAddress.Text = ds.Tables[0].Rows[0]["PublicServantDesignationAddress"].ToString();
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PublicServantServiceBelong"].ToString()))
            {
                txtPublicServantServiceBelong.Text = ds.Tables[0].Rows[0]["PublicServantServiceBelong"].ToString();
            }
            else
            {
                txtPublicServantServiceBelong.Text = "Mazagon Dock Shipbuilders Limited";
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["PSSelfName"].ToString()))
            {
                txtPSSelfName.Text = ds.Tables[0].Rows[0]["PSSelfName"].ToString();
            }
            else
            {
                txtPSSelfName.Text = ds.Tables[0].Rows[0]["Salutation"].ToString() + " " + ds.Tables[0].Rows[0]["Full_Name"].ToString();
            }
            txtPSSelfPositionHeld.Text = ds.Tables[0].Rows[0]["PSSelfPositionHeld"].ToString();
            txtPSSelfIsReturnFiledSeparately.Text = ds.Tables[0].Rows[0]["PSSelfIsReturnFiledSeparately"].ToString();
            txtPSSpouseName.Text = ds.Tables[0].Rows[0]["PSSpouseName"].ToString();
            txtPSSpousePositionHeld.Text = ds.Tables[0].Rows[0]["PSSpousePositionHeld"].ToString();
            txtPSSpouseIsReturnFiledSeparately.Text = ds.Tables[0].Rows[0]["PSSpouseIsReturnFiledSeparately"].ToString();
            txtPSDependentName1.Text = ds.Tables[0].Rows[0]["PSDependentName1"].ToString();
            txtPSDependentPositionHeld1.Text = ds.Tables[0].Rows[0]["PSDependentPositionHeld1"].ToString();
            txtPSDependentIsReturnFiledSeparately1.Text = ds.Tables[0].Rows[0]["PSDependentIsReturnFiledSeparately1"].ToString();
            txtPSDependentName2.Text = ds.Tables[0].Rows[0]["PSDependentName2"].ToString();
            txtPSDependentPositionHeld2.Text = ds.Tables[0].Rows[0]["PSDependentPositionHeld2"].ToString();
            txtPSDependentIsReturnFiledSeparately2.Text = ds.Tables[0].Rows[0]["PSDependentIsReturnFiledSeparately2"].ToString();
            txtPSDependentName3.Text = ds.Tables[0].Rows[0]["PSDependentName3"].ToString();
            txtPSDependentPositionHeld3.Text = ds.Tables[0].Rows[0]["PSDependentPositionHeld3"].ToString();
            txtPSDependentIsReturnFiledSeparately3.Text = ds.Tables[0].Rows[0]["PSDependentIsReturnFiledSeparately3"].ToString();
            txtCashRemark.Text = ds.Tables[0].Rows[0]["CashRemark"].ToString();
            txtInsuranceRemark.Text = ds.Tables[0].Rows[0]["InsuranceRemark"].ToString();
            txtFixedRemark.Text = ds.Tables[0].Rows[0]["FixedRemark"].ToString();
            txtShareRemark.Text = ds.Tables[0].Rows[0]["ShareRemark"].ToString();
            txtMutualRemark.Text = ds.Tables[0].Rows[0]["MutualRemark"].ToString();
            txtPensionSchemeRemark.Text = ds.Tables[0].Rows[0]["PensionSchemeRemark"].ToString();
            txtOtherInvestmentsRemark.Text = ds.Tables[0].Rows[0]["OtherInvestmentsRemark"].ToString();
            txtPersonalLoansRemark.Text = ds.Tables[0].Rows[0]["PersonalLoansRemark"].ToString();
            txtMotorVehiclesRemark.Text = ds.Tables[0].Rows[0]["MotorVehiclesRemark"].ToString();
            txtJewelleryRemark.Text = ds.Tables[0].Rows[0]["JewelleryRemark"].ToString();
            txtGoldRemark.Text = ds.Tables[0].Rows[0]["GoldRemark"].ToString();
            txtSilverRemark.Text = ds.Tables[0].Rows[0]["SilverRemark"].ToString();
            txtPreciousMetalsRemark.Text = ds.Tables[0].Rows[0]["PreciousMetalsRemark"].ToString();
            txtCompositeItemsRemark.Text = ds.Tables[0].Rows[0]["CompositeItemsRemark"].ToString();
            txtAnyOtherAssetsRemark.Text = ds.Tables[0].Rows[0]["AnyOtherAssetsRemark"].ToString();
        }
    }
}
 