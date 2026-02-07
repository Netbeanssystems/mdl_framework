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

public partial class MDLJobPortal_JoiningFormStep6 : JobPortalUserSession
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
                SetInitialRow_DebtsStatementData();
                BindDebtsStatementData();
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
            object[] data = new object[40];
            data[0] = txtPropertyDescription1.Text.ToString();
            data[1] = txtPropertyDescription2.Text.ToString();
            data[2] = txtPreciseLocation1.Text.ToString();
            data[3] = txtPreciseLocation2.Text.ToString();
            data[4] = txtLandArea1.Text.ToString();
            data[5] = txtLandArea2.Text.ToString();
            data[6] = txtNatureOfLand1.Text.ToString();
            data[7] = txtNatureOfLand2.Text.ToString();
            data[8] = txtExtentofInterest1.Text.ToString();
            data[9] = txtExtentofInterest2.Text.ToString();
            data[10] = txtPublicServantDesc1.Text.ToString();
            data[11] = txtPublicServantDesc2.Text.ToString();
            data[12] = txtDateofAcquisition1.Text.ToString();
            data[13] = txtDateofAcquisition2.Text.ToString();
            data[14] = txtHowAcquired1.Text.ToString();
            data[15] = txtHowAcquired2.Text.ToString();
            data[16] = txtPropertyValue1.Text.ToString();
            data[17] = txtPropertyValue2.Text.ToString();
            data[18] = txtTotalAnnualIncome1.Text.ToString();
            data[19] = txtTotalAnnualIncome2.Text.ToString();
            data[20] = txtIPRemarks1.Text.ToString();
            data[21] = txtIPRemarks2.Text.ToString();
            data[22] = objdal.Decode(Request.QueryString["JId"].ToString());
            data[23] = IpAddress();

            #region DebtsStatementData
            string DebtsStatementData_XMLDynamic = "<ROOT>";
            for (int Index = 0; Index < Gv_DebtsStatement.Rows.Count; Index++)
            {
                Label lblDebtId = (Label)Gv_DebtsStatement.Rows[Index].FindControl("lblDebtId");
                Label lblApplicantId = (Label)Gv_DebtsStatement.Rows[Index].FindControl("lblApplicantId");
                Label lblJoining_Id = (Label)Gv_DebtsStatement.Rows[Index].FindControl("lblJoining_Id");
                TextBox txtDebtor = (TextBox)Gv_DebtsStatement.Rows[Index].FindControl("txtDebtor");
                TextBox txtNameAddressCreditor = (TextBox)Gv_DebtsStatement.Rows[Index].FindControl("txtNameAddressCreditor");
                TextBox txtNatureDebtAmount = (TextBox)Gv_DebtsStatement.Rows[Index].FindControl("txtNatureDebtAmount");
                TextBox txtRemarks = (TextBox)Gv_DebtsStatement.Rows[Index].FindControl("txtRemarks");

                if (!string.IsNullOrEmpty(lblDebtId.Text.ToString()))
                {
                    DebtsStatementData_XMLDynamic += "<DebtsStatementData DebtId='" + lblDebtId.Text + "' Debtor='" + RemoveSpecialChars(txtDebtor.Text.Replace("'", "")).Trim() + "' NameAddressCreditor='" + RemoveSpecialChars(txtNameAddressCreditor.Text.Replace("'", "")).Trim() + "' NatureDebtAmount='" + RemoveSpecialChars(txtNatureDebtAmount.Text.ToString().Replace("'", "")).Trim() + "' Remarks='" + RemoveSpecialChars(txtRemarks.Text.ToString().Replace("'", "")).Trim() + "'></DebtsStatementData>";
                }
                else
                {
                    DebtsStatementData_XMLDynamic += "<DebtsStatementData Debtor='" + RemoveSpecialChars(txtDebtor.Text.Replace("'", "")).Trim() + "' NameAddressCreditor='" + RemoveSpecialChars(txtNameAddressCreditor.Text.Replace("'", "")).Trim() + "' NatureDebtAmount='" + RemoveSpecialChars(txtNatureDebtAmount.Text.ToString().Replace("'", "")).Trim() + "' Remarks='" + RemoveSpecialChars(txtRemarks.Text.ToString().Replace("'", "")).Trim() + "'></DebtsStatementData>";
                }
            }
            DebtsStatementData_XMLDynamic += "</ROOT>";

            #endregion

            if (DebtsStatementData_XMLDynamic.Trim() != "</ROOT></ROOT>")
            {
                data[24] = DebtsStatementData_XMLDynamic;
            }
            else
            {
                data[24] = string.Empty;
            }

            data[25] = hfApplicant_Id.Value.ToString();
            data[26] = txtExecutiveName.Text.ToString();
            data[27] = txtPNo.Text.ToString();
            data[28] = txtDesignation.Text.ToString();
            data[29] = rbtnIsEmployeePFSts.SelectedValue.ToString();
            data[30] = txtPFAccNo.Text.ToString();
            data[31] = txtPFAccMaintainedName.Text.ToString();
            data[32] = txtRPFCAddress.Text.ToString();
            data[33] = txtUANNo.Text.ToString();
            data[34] = rbtnIsMEPSSts.SelectedValue.ToString();
            data[35] = txtPensionAccNo.Text.ToString();
            data[36] = rbtnTransferPFToMdlSts.SelectedValue.ToString();

            string succcess = obj_JobUser.Insert_Update_JoiningFormDetailsStep6(data);
            if (succcess != "0")
            {
                Response.Redirect("JoiningFormPreview.aspx?JId=" + objdal.Encode(succcess), false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("JoiningFormStep5.aspx?JId=" + Request.QueryString["JId"].ToString(), false);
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
            hfApplicant_Id.Value = ds.Tables[0].Rows[0]["Applicant_Id"].ToString();

            txtPropertyDescription1.Text = ds.Tables[0].Rows[0]["PropertyDescription1"].ToString();
            txtPreciseLocation1.Text = ds.Tables[0].Rows[0]["PreciseLocation1"].ToString();
            txtLandArea1.Text = ds.Tables[0].Rows[0]["LandArea1"].ToString();
            txtNatureOfLand1.Text = ds.Tables[0].Rows[0]["NatureOfLand1"].ToString();
            txtExtentofInterest1.Text = ds.Tables[0].Rows[0]["ExtentofInterest1"].ToString();
            txtPublicServantDesc1.Text = ds.Tables[0].Rows[0]["PublicServantDesc1"].ToString();
            txtDateofAcquisition1.Text = ds.Tables[0].Rows[0]["DateofAcquisition1"].ToString();
            txtHowAcquired1.Text = ds.Tables[0].Rows[0]["HowAcquired1"].ToString();
            txtPropertyValue1.Text = ds.Tables[0].Rows[0]["PropertyValue1"].ToString();
            txtTotalAnnualIncome1.Text = ds.Tables[0].Rows[0]["TotalAnnualIncome1"].ToString();
            txtIPRemarks1.Text = ds.Tables[0].Rows[0]["IPRemarks1"].ToString();
            txtPropertyDescription2.Text = ds.Tables[0].Rows[0]["PropertyDescription2"].ToString();
            txtPreciseLocation2.Text = ds.Tables[0].Rows[0]["PreciseLocation2"].ToString();
            txtLandArea2.Text = ds.Tables[0].Rows[0]["LandArea2"].ToString();
            txtNatureOfLand2.Text = ds.Tables[0].Rows[0]["NatureOfLand2"].ToString();
            txtExtentofInterest2.Text = ds.Tables[0].Rows[0]["ExtentofInterest2"].ToString();
            txtPublicServantDesc2.Text = ds.Tables[0].Rows[0]["PublicServantDesc2"].ToString();
            txtDateofAcquisition2.Text = ds.Tables[0].Rows[0]["DateofAcquisition2"].ToString();
            txtHowAcquired2.Text = ds.Tables[0].Rows[0]["HowAcquired2"].ToString();
            txtPropertyValue2.Text = ds.Tables[0].Rows[0]["PropertyValue2"].ToString();
            txtTotalAnnualIncome2.Text = ds.Tables[0].Rows[0]["TotalAnnualIncome2"].ToString();
            txtIPRemarks2.Text = ds.Tables[0].Rows[0]["IPRemarks2"].ToString();

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["ExecutiveName"].ToString()))
            {
                txtExecutiveName.Text = ds.Tables[0].Rows[0]["ExecutiveName"].ToString();
            }
            else
            {
                txtExecutiveName.Text= ds.Tables[0].Rows[0]["Salutation"].ToString() + " " + ds.Tables[0].Rows[0]["Full_Name"].ToString();
            }
            txtPNo.Text = ds.Tables[0].Rows[0]["PNo"].ToString();
            txtDesignation.Text = ds.Tables[0].Rows[0]["Designation"].ToString();
            rbtnIsEmployeePFSts.SelectedValue = ds.Tables[0].Rows[0]["IsEmployeePFSts"].ToString();
            txtPFAccNo.Text = ds.Tables[0].Rows[0]["PFAccNo"].ToString();
            txtPFAccMaintainedName.Text = ds.Tables[0].Rows[0]["PFAccMaintainedName"].ToString();
            txtRPFCAddress.Text = ds.Tables[0].Rows[0]["RPFCAddress"].ToString();
            txtUANNo.Text = ds.Tables[0].Rows[0]["UANNo"].ToString();
            rbtnIsMEPSSts.SelectedValue = ds.Tables[0].Rows[0]["IsMEPSSts"].ToString();
            txtPensionAccNo.Text = ds.Tables[0].Rows[0]["PensionAccNo"].ToString();
            rbtnTransferPFToMdlSts.SelectedValue = ds.Tables[0].Rows[0]["TransferPFToMdlSts"].ToString();




        }
    }

    #region DebtsStatementData
    private void SetInitialRow_DebtsStatementData()
    {
        try
        {
            DataTable dt = new DataTable();

            DataRow dr = null;

            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("DebtId", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("Joining_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("Debtor", typeof(string)));
            dt.Columns.Add(new DataColumn("NameAddressCreditor", typeof(string)));
            dt.Columns.Add(new DataColumn("NatureDebtAmount", typeof(string)));
            dt.Columns.Add(new DataColumn("Remarks", typeof(string)));

            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["DebtId"] = string.Empty;
            dr["ApplicantId"] = string.Empty;
            dr["Joining_Id"] = string.Empty;
            dr["Debtor"] = string.Empty;
            dr["NameAddressCreditor"] = string.Empty;
            dr["NatureDebtAmount"] = string.Empty;
            dr["Remarks"] = string.Empty;


            dt.Rows.Add(dr);
            ViewState["CurrentTable_DebtsStatementData"] = dt;
            Gv_DebtsStatement.DataSource = dt;
            Gv_DebtsStatement.DataBind();
            hfDebtsStatementDataRowCount.Value = dt.Rows.Count.ToString();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void IbtnRemove_DebtsStatementData_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string[] index = ((ImageButton)sender).CommandArgument.ToString().Split(',');
            string RowId = index[0];
            SetCurrentdt_DebtsStatementData();
            DataTable dt = (DataTable)ViewState["CurrentTable_DebtsStatementData"];
            if (!string.IsNullOrEmpty(index[1].ToString()))
            {
                DataRow[] myrow = dt.Select("DebtId='" + index[1] + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                string str = obj_JobUser.Update_DebtsStatementDataDeleteStatus(index[1].ToString());
            }
            else
            {
                DataRow[] myrow = dt.Select("RowNumber='" + RowId + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
            }
            ViewState["CurrentTable_DebtsStatementData"] = dt;
            Gv_DebtsStatement.DataSource = dt;
            Gv_DebtsStatement.DataBind();
            SetPreviousData_DebtsStatementData();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void SetPreviousData_DebtsStatementData()
    {
        try
        {
            if (ViewState["CurrentTable_DebtsStatementData"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_DebtsStatementData"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        Label lblDebtId = (Label)Gv_DebtsStatement.Rows[i].Cells[0].FindControl("lblDebtId");
                        Label lblApplicantId = (Label)Gv_DebtsStatement.Rows[i].Cells[1].FindControl("lblApplicantId");
                        Label lblJoining_Id = (Label)Gv_DebtsStatement.Rows[i].Cells[2].FindControl("lblJoining_Id");
                        TextBox txtDebtor = (TextBox)Gv_DebtsStatement.Rows[i].Cells[3].FindControl("txtDebtor");
                        TextBox txtNameAddressCreditor = (TextBox)Gv_DebtsStatement.Rows[i].Cells[4].FindControl("txtNameAddressCreditor");
                        TextBox txtNatureDebtAmount = (TextBox)Gv_DebtsStatement.Rows[i].Cells[5].FindControl("txtNatureDebtAmount");
                        TextBox txtRemarks = (TextBox)Gv_DebtsStatement.Rows[i].Cells[6].FindControl("txtRemarks");

                        lblDebtId.Text = dt.Rows[i]["DebtId"].ToString();
                        lblApplicantId.Text = dt.Rows[i]["ApplicantId"].ToString();
                        lblJoining_Id.Text = dt.Rows[i]["Joining_Id"].ToString();
                        txtDebtor.Text = dt.Rows[i]["Debtor"].ToString();
                        txtNameAddressCreditor.Text = dt.Rows[i]["NameAddressCreditor"].ToString();
                        txtNatureDebtAmount.Text = dt.Rows[i]["NatureDebtAmount"].ToString();
                        txtRemarks.Text = dt.Rows[i]["Remarks"].ToString();

                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void ImgAddNew_DebtsStatementData_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            AddNewRowToGrid_DebtsStatementData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void AddNewRowToGrid_DebtsStatementData()
    {
        try
        {
            if (ViewState["CurrentTable_DebtsStatementData"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_DebtsStatementData"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    int RowCount = dtCurrentTable.Rows.Count;
                    if (RowCount >= 6)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('You can add max 6 details');", true);
                        return;
                    }
                    drCurrentRow = dtCurrentTable.NewRow();
                    hfDebtsStatementDataRowCount.Value = (Convert.ToInt16(hfDebtsStatementDataRowCount.Value.ToString()) + 1).ToString();
                    drCurrentRow["RowNumber"] = hfDebtsStatementDataRowCount.Value.ToString();

                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_DebtsStatementData"] = dtCurrentTable;

                    for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                    {
                        Label lblDebtId = (Label)Gv_DebtsStatement.Rows[i].Cells[0].FindControl("lblDebtId");
                        Label lblApplicantId = (Label)Gv_DebtsStatement.Rows[i].Cells[1].FindControl("lblApplicantId");
                        Label lblJoining_Id = (Label)Gv_DebtsStatement.Rows[i].Cells[2].FindControl("lblJoining_Id");
                        TextBox txtDebtor = (TextBox)Gv_DebtsStatement.Rows[i].Cells[3].FindControl("txtDebtor");
                        TextBox txtNameAddressCreditor = (TextBox)Gv_DebtsStatement.Rows[i].Cells[4].FindControl("txtNameAddressCreditor");
                        TextBox txtNatureDebtAmount = (TextBox)Gv_DebtsStatement.Rows[i].Cells[5].FindControl("txtNatureDebtAmount");
                        TextBox txtRemarks = (TextBox)Gv_DebtsStatement.Rows[i].Cells[6].FindControl("txtRemarks");

                        if (!string.IsNullOrEmpty(lblDebtId.Text))
                        {
                            dtCurrentTable.Rows[i]["DebtId"] = lblDebtId.Text;
                        }
                        if (!string.IsNullOrEmpty(lblApplicantId.Text))
                        {
                            dtCurrentTable.Rows[i]["ApplicantId"] = lblApplicantId.Text;
                        }
                        if (!string.IsNullOrEmpty(lblJoining_Id.Text))
                        {
                            dtCurrentTable.Rows[i]["Joining_Id"] = lblJoining_Id.Text;
                        }

                        if (!string.IsNullOrEmpty(txtDebtor.Text))
                        {
                            dtCurrentTable.Rows[i]["Debtor"] = txtDebtor.Text.ToString();
                        }
                        if (!string.IsNullOrEmpty(txtNameAddressCreditor.Text))
                        {
                            dtCurrentTable.Rows[i]["NameAddressCreditor"] = txtNameAddressCreditor.Text.ToString();
                        }
                        dtCurrentTable.Rows[i]["NatureDebtAmount"] = txtNatureDebtAmount.Text.ToString();
                        dtCurrentTable.Rows[i]["Remarks"] = txtRemarks.Text.ToString();



                    }
                    Gv_DebtsStatement.DataSource = dtCurrentTable;
                    Gv_DebtsStatement.DataBind();
                }
            }
            SetPreviousData_DebtsStatementData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public void SetCurrentdt_DebtsStatementData()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("DebtId", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("Joining_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("NatureDebtAmount", typeof(string)));
            dt.Columns.Add(new DataColumn("Debtor", typeof(string)));
            dt.Columns.Add(new DataColumn("NameAddressCreditor", typeof(string)));
            dt.Columns.Add(new DataColumn("Remarks", typeof(string)));

            for (int Index = 0; Index < Gv_DebtsStatement.Rows.Count; Index++)
            {

                dr = dt.NewRow();
                Label lblDebtId = (Label)Gv_DebtsStatement.Rows[Index].FindControl("lblDebtId");
                Label lblApplicantId = (Label)Gv_DebtsStatement.Rows[Index].FindControl("lblApplicantId");
                Label lblJoining_Id = (Label)Gv_DebtsStatement.Rows[Index].FindControl("lblJoining_Id");
                TextBox txtDebtor = (TextBox)Gv_DebtsStatement.Rows[Index].FindControl("txtDebtor");
                TextBox txtNameAddressCreditor = (TextBox)Gv_DebtsStatement.Rows[Index].FindControl("txtNameAddressCreditor");
                TextBox txtNatureDebtAmount = (TextBox)Gv_DebtsStatement.Rows[Index].FindControl("txtNatureDebtAmount");
                TextBox txtRemarks = (TextBox)Gv_DebtsStatement.Rows[Index].FindControl("txtRemarks");


                dr["RowNumber"] = Index + 1;
                dr["DebtId"] = lblDebtId.Text.ToString();
                dr["ApplicantId"] = lblApplicantId.Text.ToString();
                dr["Joining_Id"] = lblJoining_Id.Text.ToString();
                dr["Debtor"] = txtDebtor.Text.ToString();
                dr["NameAddressCreditor"] = txtNameAddressCreditor.Text.ToString();
                dr["NatureDebtAmount"] = txtNatureDebtAmount.Text.ToString();
                dr["Remarks"] = txtRemarks.Text.ToString();

                dt.Rows.Add(dr);

                ViewState["CurrentTable_DebtsStatementData"] = dt;

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void Gv_DebtsStatement_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                ImageButton IbtnRemove_DebtsStatementData = (ImageButton)e.Row.FindControl("IbtnRemove_DebtsStatementData");
                if (Gv_DebtsStatement.Rows.Count == 0)
                {
                    IbtnRemove_DebtsStatementData.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void BindDebtsStatementData()
    {
        try
        {
            string where = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetDebtsStatementDataJn(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Gv_DebtsStatement.DataSource = ds.Tables[0];
                Gv_DebtsStatement.DataBind();
                ViewState["CurrentTable_DebtsStatementData"] = ds.Tables[0];
                SetPreviousData_DebtsStatementData();
                hfDebtsStatementDataRowCount.Value = ds.Tables[0].Rows.Count.ToString();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    public string RemoveSpecialChars(string str)
    {
        // Create  a string array and add the special characters you want to remove
        string[] chars = new string[] { ",", ".", "/", "!", "@", "#", "$", "%", "^", "*", "'", "\"", ";", "_", "(", ")", ":", "|", "[", "]" };
        //Iterate the number of times based on the String array length.
        return str;
    }
} 