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

public partial class MDLJobPortal_JoiningFormStep4 : JobPortalUserSession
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
                    hfApplicant_Id.Value = ds.Tables[0].Rows[0]["Applicant_Id"].ToString();
                    //txtMInstitution.Text = ds.Tables[0].Rows[0]["MInstitution"].ToString();
                    //txtMClass.Text = ds.Tables[0].Rows[0]["MClass"].ToString();
                    //txtMPassedYear.Text = ds.Tables[0].Rows[0]["MPassedYear"].ToString();
                    //txtMTitle.Text = ds.Tables[0].Rows[0]["MTitle"].ToString();
                    //txtMPeriodicalName.Text = ds.Tables[0].Rows[0]["MPeriodicalName"].ToString();
                    //txtSCouseName.Text = ds.Tables[0].Rows[0]["SCouseName"].ToString();
                    //txtSFromDate.Text = ds.Tables[0].Rows[0]["SFromDate"].ToString();
                    //txtSTodate.Text = ds.Tables[0].Rows[0]["STodate"].ToString();
                    //txtSpSportName.Text = ds.Tables[0].Rows[0]["SpSportName"].ToString();
                    //txtSpRepresentedLevel.Text = ds.Tables[0].Rows[0]["SpRepresentedLevel"].ToString();
                    //txtSpRepresntedDate.Text = ds.Tables[0].Rows[0]["SpRepresntedDate"].ToString();
                }
                SetInitialRow_LanguageData();
                BindLanguageData();

                SetInitialRow_EducationalData();
                BindEducationalData();

                SetInitialRow_PreviousWorkExperienceData();
                BindPreviousWorkExperienceData();

                SetInitialRow_MembershipInfoData();
                BindMembershipInfoData();

                SetInitialRow_ShortTermCourseData();
                BindShortTermCourseData();

                SetInitialRow_SportsActivities();
                BindSportsActivities();
            }

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void BindLanguageData()
    {
        try
        {
            string where = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetLanguageDataJn(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Gv_LanguageData.DataSource = ds.Tables[0];
                Gv_LanguageData.DataBind();
                ViewState["CurrentTable_LanguageData"] = ds.Tables[0];
                SetPreviousData_LanguageData();
                hfLanguageDataRowCount.Value = ds.Tables[0].Rows.Count.ToString();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #region LanguageData
    private void SetInitialRow_LanguageData()
    {
        try
        {
            DataTable dt = new DataTable();

            DataRow dr = null;

            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Language_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("Joining_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("Language_Name", typeof(string)));
            dt.Columns.Add(new DataColumn("SpeakSts", typeof(string)));
            dt.Columns.Add(new DataColumn("ReadSts", typeof(string)));
            dt.Columns.Add(new DataColumn("WriteSts", typeof(string)));

            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["Language_Id"] = string.Empty;
            dr["ApplicantId"] = string.Empty;
            dr["Joining_Id"] = string.Empty;
            dr["Language_Name"] = string.Empty;
            dr["SpeakSts"] = string.Empty;
            dr["ReadSts"] = string.Empty;
            dr["WriteSts"] = string.Empty;
            dt.Rows.Add(dr);
            ViewState["CurrentTable_LanguageData"] = dt;
            Gv_LanguageData.DataSource = dt;
            Gv_LanguageData.DataBind();
            hfLanguageDataRowCount.Value = dt.Rows.Count.ToString();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void IbtnRemove_LanguageData_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string[] index = ((ImageButton)sender).CommandArgument.ToString().Split(',');
            string RowId = index[0];
            SetCurrentdt_LanguageData();
            DataTable dt = (DataTable)ViewState["CurrentTable_LanguageData"];
            if (!string.IsNullOrEmpty(index[1].ToString()))
            {
                DataRow[] myrow = dt.Select("Language_Id='" + index[1] + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                string str = obj_JobUser.Update_LanguageDataDeleteStatus(index[1].ToString());
            }
            else
            {
                DataRow[] myrow = dt.Select("RowNumber='" + RowId + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
            }
            ViewState["CurrentTable_LanguageData"] = dt;
            Gv_LanguageData.DataSource = dt;
            Gv_LanguageData.DataBind();
            SetPreviousData_LanguageData();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void SetPreviousData_LanguageData()
    {
        try
        {
            if (ViewState["CurrentTable_LanguageData"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_LanguageData"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        Label lblLanguage_Id = (Label)Gv_LanguageData.Rows[i].Cells[0].FindControl("lblLanguage_Id");
                        Label lblApplicantId = (Label)Gv_LanguageData.Rows[i].Cells[1].FindControl("lblApplicantId");
                        Label lblJoining_Id = (Label)Gv_LanguageData.Rows[i].Cells[2].FindControl("lblJoining_Id");
                        TextBox txtLanguage_Name = (TextBox)Gv_LanguageData.Rows[i].Cells[3].FindControl("txtLanguage_Name");

                        RadioButtonList rbtnSpeakSts = (RadioButtonList)Gv_LanguageData.Rows[i].Cells[4].FindControl("rbtnSpeakSts");
                        RadioButtonList rbtnReadSts = (RadioButtonList)Gv_LanguageData.Rows[i].Cells[5].FindControl("rbtnReadSts");
                        RadioButtonList rbtnWriteSts = (RadioButtonList)Gv_LanguageData.Rows[i].Cells[6].FindControl("rbtnWriteSts");

                        lblLanguage_Id.Text = dt.Rows[i]["Language_Id"].ToString();
                        lblApplicantId.Text = dt.Rows[i]["ApplicantId"].ToString();
                        lblJoining_Id.Text = dt.Rows[i]["Joining_Id"].ToString();
                        txtLanguage_Name.Text = dt.Rows[i]["Language_Name"].ToString();
                        rbtnSpeakSts.SelectedValue = dt.Rows[i]["SpeakSts"].ToString();
                        rbtnReadSts.SelectedValue = dt.Rows[i]["ReadSts"].ToString();
                        rbtnWriteSts.SelectedValue = dt.Rows[i]["WriteSts"].ToString();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void ImgAddNew_LanguageData_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            AddNewRowToGrid_LanguageData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void AddNewRowToGrid_LanguageData()
    {
        try
        {
            if (ViewState["CurrentTable_LanguageData"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_LanguageData"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    int RowCount = dtCurrentTable.Rows.Count;
                    if (RowCount >= 5)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' You can add max 5 Languages');", true);
                        return;
                    }
                    drCurrentRow = dtCurrentTable.NewRow();
                    //drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    hfLanguageDataRowCount.Value = (Convert.ToInt16(hfLanguageDataRowCount.Value.ToString()) + 1).ToString();
                    drCurrentRow["RowNumber"] = hfLanguageDataRowCount.Value.ToString();

                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_LanguageData"] = dtCurrentTable;

                    for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                    {
                        Label lblLanguage_Id = (Label)Gv_LanguageData.Rows[i].Cells[0].FindControl("lblLanguage_Id");
                        Label lblApplicantId = (Label)Gv_LanguageData.Rows[i].Cells[1].FindControl("lblApplicantId");
                        Label lblJoining_Id = (Label)Gv_LanguageData.Rows[i].Cells[2].FindControl("lblJoining_Id");
                        TextBox txtLanguage_Name = (TextBox)Gv_LanguageData.Rows[i].Cells[3].FindControl("txtLanguage_Name");
                        RadioButtonList rbtnSpeakSts = (RadioButtonList)Gv_LanguageData.Rows[i].Cells[4].FindControl("rbtnSpeakSts");
                        RadioButtonList rbtnReadSts = (RadioButtonList)Gv_LanguageData.Rows[i].Cells[5].FindControl("rbtnReadSts");
                        RadioButtonList rbtnWriteSts = (RadioButtonList)Gv_LanguageData.Rows[i].Cells[6].FindControl("rbtnWriteSts");

                        if (!string.IsNullOrEmpty(lblLanguage_Id.Text))
                        {
                            dtCurrentTable.Rows[i]["Language_Id"] = lblLanguage_Id.Text;
                        }
                        if (!string.IsNullOrEmpty(lblApplicantId.Text))
                        {
                            dtCurrentTable.Rows[i]["ApplicantId"] = lblApplicantId.Text;
                        }
                        if (!string.IsNullOrEmpty(lblJoining_Id.Text))
                        {
                            dtCurrentTable.Rows[i]["Joining_Id"] = lblJoining_Id.Text;
                        }
                        dtCurrentTable.Rows[i]["Language_Name"] = txtLanguage_Name.Text.ToString();
                        dtCurrentTable.Rows[i]["SpeakSts"] = rbtnSpeakSts.SelectedValue.ToString();
                        dtCurrentTable.Rows[i]["ReadSts"] = rbtnReadSts.SelectedValue.ToString();
                        dtCurrentTable.Rows[i]["WriteSts"] = rbtnWriteSts.SelectedValue.ToString();
                    }
                    Gv_LanguageData.DataSource = dtCurrentTable;
                    Gv_LanguageData.DataBind();
                }
            }
            SetPreviousData_LanguageData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public void SetCurrentdt_LanguageData()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Language_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("Joining_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("Language_Name", typeof(string)));
            dt.Columns.Add(new DataColumn("SpeakSts", typeof(string)));
            dt.Columns.Add(new DataColumn("ReadSts", typeof(string)));
            dt.Columns.Add(new DataColumn("WriteSts", typeof(string)));
            for (int Index = 0; Index < Gv_LanguageData.Rows.Count; Index++)
            {

                dr = dt.NewRow();
                Label lblLanguage_Id = (Label)Gv_LanguageData.Rows[Index].FindControl("lblLanguage_Id");
                Label lblApplicantId = (Label)Gv_LanguageData.Rows[Index].FindControl("lblApplicantId");
                Label lblJoining_Id = (Label)Gv_LanguageData.Rows[Index].FindControl("lblJoining_Id");
                TextBox txtLanguage_Name = (TextBox)Gv_LanguageData.Rows[Index].FindControl("txtLanguage_Name");
                RadioButtonList rbtnSpeakSts = (RadioButtonList)Gv_LanguageData.Rows[Index].FindControl("rbtnSpeakSts");
                RadioButtonList rbtnReadSts = (RadioButtonList)Gv_LanguageData.Rows[Index].FindControl("rbtnReadSts");
                RadioButtonList rbtnWriteSts = (RadioButtonList)Gv_LanguageData.Rows[Index].FindControl("rbtnWriteSts");

                dr["RowNumber"] = Index + 1;
                dr["Language_Id"] = lblLanguage_Id.Text.ToString();
                dr["ApplicantId"] = lblApplicantId.Text.ToString();
                dr["Joining_Id"] = lblJoining_Id.Text.ToString();
                dr["Language_Name"] = txtLanguage_Name.Text.ToString();
                dr["SpeakSts"] = rbtnSpeakSts.SelectedValue.ToString();
                dr["ReadSts"] = rbtnReadSts.SelectedValue.ToString();
                dr["WriteSts"] = rbtnWriteSts.SelectedValue.ToString();
                dt.Rows.Add(dr);
                ViewState["CurrentTable_LanguageData"] = dt;

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void Gv_LanguageData_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                ImageButton IbtnRemove_LanguageData = (ImageButton)e.Row.FindControl("IbtnRemove_LanguageData");
                if (Gv_LanguageData.Rows.Count == 0)
                {
                    IbtnRemove_LanguageData.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    #endregion

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        try
        {

            object[] data = new object[20];

            //XML Data
            #region LanguageData

            string LanguageData_XMLDynamic = "<ROOT>";
            for (int Index = 0; Index < Gv_LanguageData.Rows.Count; Index++)
            {
                Label lblLanguage_Id = (Label)Gv_LanguageData.Rows[Index].FindControl("lblLanguage_Id");
                Label lblApplicantId = (Label)Gv_LanguageData.Rows[Index].FindControl("lblApplicantId");
                Label lblJoining_Id = (Label)Gv_LanguageData.Rows[Index].FindControl("lblJoining_Id");
                TextBox txtLanguage_Name = (TextBox)Gv_LanguageData.Rows[Index].FindControl("txtLanguage_Name");
                RadioButtonList rbtnSpeakSts = (RadioButtonList)Gv_LanguageData.Rows[Index].FindControl("rbtnSpeakSts");
                RadioButtonList rbtnReadSts = (RadioButtonList)Gv_LanguageData.Rows[Index].FindControl("rbtnReadSts");
                RadioButtonList rbtnWriteSts = (RadioButtonList)Gv_LanguageData.Rows[Index].FindControl("rbtnWriteSts");

                if (!string.IsNullOrEmpty(lblLanguage_Id.Text.ToString()))
                {
                    LanguageData_XMLDynamic += "<LanguageData Language_Id='" + lblLanguage_Id.Text + "' Language_Name='" + RemoveSpecialChars(txtLanguage_Name.Text.ToString().Replace("'", "")).Trim() + "' SpeakSts='" + RemoveSpecialChars(rbtnSpeakSts.SelectedValue.ToString()).Trim() + "' ReadSts='" + RemoveSpecialChars(rbtnReadSts.SelectedValue.ToString()).Trim() + "' WriteSts='" + RemoveSpecialChars(rbtnWriteSts.SelectedValue.ToString()).Trim() + "'></LanguageData>";
                }
                else
                {
                    LanguageData_XMLDynamic += "<LanguageData Language_Name='" + RemoveSpecialChars(txtLanguage_Name.Text.ToString().Replace("'", "")).Trim() + "' SpeakSts='" + RemoveSpecialChars(rbtnSpeakSts.SelectedValue.ToString()).Trim() + "' ReadSts='" + RemoveSpecialChars(rbtnReadSts.SelectedValue.ToString()).Trim() + "' WriteSts='" + RemoveSpecialChars(rbtnWriteSts.SelectedValue.ToString()).Trim() + "'></LanguageData>";
                }
            }
            LanguageData_XMLDynamic += "</ROOT>";

            #endregion

            if (LanguageData_XMLDynamic.Trim() != "</ROOT></ROOT>")
            {
                data[0] = LanguageData_XMLDynamic;
            }
            else
            {
                data[0] = string.Empty;
            }

            #region EducationalData
            string EducationalData_XMLDynamic = "<ROOT>";
            for (int Index = 0; Index < Gv_Educational.Rows.Count; Index++)
            {
                Label lblEdu_Id = (Label)Gv_Educational.Rows[Index].FindControl("lblEdu_Id");
                Label lblApplicantId = (Label)Gv_Educational.Rows[Index].FindControl("lblApplicantId");
                Label lblJoining_Id = (Label)Gv_Educational.Rows[Index].FindControl("lblJoining_Id");

                TextBox txtFrom_date = (TextBox)Gv_Educational.Rows[Index].FindControl("txtFrom_date");
                TextBox txtTo_date = (TextBox)Gv_Educational.Rows[Index].FindControl("txtTo_date");
                TextBox txtInstitution_name = (TextBox)Gv_Educational.Rows[Index].FindControl("txtInstitution_name");
                TextBox txtExam_passed = (TextBox)Gv_Educational.Rows[Index].FindControl("txtExam_passed");
                TextBox txtClass = (TextBox)Gv_Educational.Rows[Index].FindControl("txtClass");
                TextBox txtPassingYear = (TextBox)Gv_Educational.Rows[Index].FindControl("txtPassingYear");

                if (!string.IsNullOrEmpty(lblEdu_Id.Text.ToString()))
                {
                    EducationalData_XMLDynamic += "<EducationalData Edu_Id='" + lblEdu_Id.Text + "' From_date='" + objdal.DateConvert(txtFrom_date.Text).Replace("'", "").Trim() + "' To_date='" + objdal.DateConvert(txtTo_date.Text).Replace("'", "").Trim() + "' Institution_name='" + RemoveSpecialChars(txtInstitution_name.Text.ToString().Replace("'", "")).Trim() + "' Exam_passed='" + RemoveSpecialChars(txtExam_passed.Text.ToString().Replace("'", "")).Trim() + "' Class='" + RemoveSpecialChars(txtClass.Text.ToString().Replace("'", "")).Trim() + "' PassingYear='" + RemoveSpecialChars(txtPassingYear.Text.ToString().Replace("'", "")).Trim() + "'></EducationalData>";
                }
                else
                {
                    EducationalData_XMLDynamic += "<EducationalData From_date='" + objdal.DateConvert(txtFrom_date.Text).Replace("'", "").Trim() + "' To_date='" + objdal.DateConvert(txtTo_date.Text).Replace("'", "").Trim() + "' Institution_name='" + RemoveSpecialChars(txtInstitution_name.Text.ToString().Replace("'", "")).Trim() + "' Exam_passed='" + RemoveSpecialChars(txtExam_passed.Text.ToString().Replace("'", "")).Trim() + "' Class='" + RemoveSpecialChars(txtClass.Text.ToString().Replace("'", "")).Trim() + "' PassingYear='" + RemoveSpecialChars(txtPassingYear.Text.ToString().Replace("'", "")).Trim() + "'></EducationalData>";
                }
            }
            EducationalData_XMLDynamic += "</ROOT>";

            #endregion

            if (EducationalData_XMLDynamic.Trim() != "</ROOT></ROOT>")
            {
                data[1] = EducationalData_XMLDynamic;
            }
            else
            {
                data[1] = string.Empty;
            }
            //
            //data[2] = txtMInstitution.Text.ToString();
            //data[3] = txtMClass.Text.ToString();
            //data[4] = txtMPassedYear.Text.ToString();
            //data[5] = txtMTitle.Text.ToString();
            //data[6] = txtMPeriodicalName.Text.ToString();
            //data[7] = txtSCouseName.Text.ToString();
            //data[8] = txtSFromDate.Text.ToString();
            //data[9] = txtSTodate.Text.ToString();
            //data[10] = txtSpSportName.Text.ToString();
            //data[11] = txtSpRepresentedLevel.Text.ToString();
            //data[12] = txtSpRepresntedDate.Text.ToString();
            data[2] = IpAddress();
            data[3] = objdal.Decode(Request.QueryString["JId"].ToString());
            data[4] = hfApplicant_Id.Value.ToString();

            #region PreviousWorkExperienceData
            string PreviousWorkExperienceData_XMLDynamic = "<ROOT>";
            for (int Index = 0; Index < Gv_PreviousWorkExperience.Rows.Count; Index++)
            {
                Label lblPweId = (Label)Gv_PreviousWorkExperience.Rows[Index].FindControl("lblPweId");
                Label lblApplicantId = (Label)Gv_PreviousWorkExperience.Rows[Index].FindControl("lblApplicantId");
                Label lblJoining_Id = (Label)Gv_PreviousWorkExperience.Rows[Index].FindControl("lblJoining_Id");

                TextBox txtFrom_date = (TextBox)Gv_PreviousWorkExperience.Rows[Index].FindControl("txtFrom_date");
                TextBox txtTo_date = (TextBox)Gv_PreviousWorkExperience.Rows[Index].FindControl("txtTo_date");
                TextBox txtOrganization_name = (TextBox)Gv_PreviousWorkExperience.Rows[Index].FindControl("txtOrganization_name");
                TextBox txtPvtGovtPsu = (TextBox)Gv_PreviousWorkExperience.Rows[Index].FindControl("txtPvtGovtPsu");
                TextBox txtLastDesignation = (TextBox)Gv_PreviousWorkExperience.Rows[Index].FindControl("txtLastDesignation");
                TextBox txtLastNMSalary = (TextBox)Gv_PreviousWorkExperience.Rows[Index].FindControl("txtLastNMSalary");

                if (!string.IsNullOrEmpty(lblPweId.Text.ToString()))
                {
                    PreviousWorkExperienceData_XMLDynamic += "<PreviousWorkExperienceData PweId='" + lblPweId.Text + "' From_date='" + objdal.DateConvert(txtFrom_date.Text).Replace("'", "").Trim() + "' To_date='" + objdal.DateConvert(txtTo_date.Text).Replace("'", "").Trim() + "' Organization_name='" + RemoveSpecialChars(txtOrganization_name.Text.ToString().Replace("'", "")).Trim() + "' PvtGovtPsu='" + RemoveSpecialChars(txtPvtGovtPsu.Text.ToString().Replace("'", "")).Trim() + "' LastDesignation='" + RemoveSpecialChars(txtLastDesignation.Text.ToString().Replace("'", "")).Trim() + "' LastNMSalary='" + RemoveSpecialChars(txtLastNMSalary.Text.ToString().Replace("'", "")).Trim() + "'></PreviousWorkExperienceData>";
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtFrom_date.Text.ToString()) && !string.IsNullOrEmpty(txtTo_date.Text.ToString()) && !string.IsNullOrEmpty(txtOrganization_name.Text.ToString()) && !string.IsNullOrEmpty(txtPvtGovtPsu.Text.ToString()) && !string.IsNullOrEmpty(txtLastDesignation.Text.ToString()) && !string.IsNullOrEmpty(txtLastNMSalary.Text.ToString())) 
                    {
                        PreviousWorkExperienceData_XMLDynamic += "<PreviousWorkExperienceData From_date='" + objdal.DateConvert(txtFrom_date.Text).Replace("'", "").Trim() + "' To_date='" + objdal.DateConvert(txtTo_date.Text).Replace("'", "").Trim() + "' Organization_name='" + RemoveSpecialChars(txtOrganization_name.Text.ToString().Replace("'", "")).Trim() + "' PvtGovtPsu='" + RemoveSpecialChars(txtPvtGovtPsu.Text.ToString().Replace("'", "")).Trim() + "' LastDesignation='" + RemoveSpecialChars(txtLastDesignation.Text.ToString().Replace("'", "")).Trim() + "' LastNMSalary='" + RemoveSpecialChars(txtLastNMSalary.Text.ToString().Replace("'", "")).Trim() + "'></PreviousWorkExperienceData>";
                    }
                }
            }
            PreviousWorkExperienceData_XMLDynamic += "</ROOT>";

            #endregion

            if (PreviousWorkExperienceData_XMLDynamic.Trim() != "</ROOT></ROOT>")
            {
                data[5] = PreviousWorkExperienceData_XMLDynamic;
            }
            else
            {
                data[5] = string.Empty;
            }
            // 18 Membership of Professional Institutions/ Publications

            #region MembershipInfoData
            string MembershipInfoData_XMLDynamic = "<ROOT>";
            for (int Index = 0; Index < Gv_MembershipInfo.Rows.Count; Index++)
            {
                Label lblM_Id = (Label)Gv_MembershipInfo.Rows[Index].FindControl("lblM_Id");
                Label lblApplicantId = (Label)Gv_MembershipInfo.Rows[Index].FindControl("lblApplicantId");
                Label lblJoining_Id = (Label)Gv_MembershipInfo.Rows[Index].FindControl("lblJoining_Id");

                TextBox txtMInstitution = (TextBox)Gv_MembershipInfo.Rows[Index].FindControl("txtMInstitution");
                TextBox txtMClass = (TextBox)Gv_MembershipInfo.Rows[Index].FindControl("txtMClass");
                TextBox txtMPassedYear = (TextBox)Gv_MembershipInfo.Rows[Index].FindControl("txtMPassedYear");
                TextBox txtMTitle = (TextBox)Gv_MembershipInfo.Rows[Index].FindControl("txtMTitle");
                TextBox txtMPeriodicalName = (TextBox)Gv_MembershipInfo.Rows[Index].FindControl("txtMPeriodicalName");

                if (!string.IsNullOrEmpty(lblM_Id.Text.ToString()))
                {
                    MembershipInfoData_XMLDynamic += "<MembershipInfoData M_Id='" + lblM_Id.Text + "' MInstitution='" + RemoveSpecialChars(txtMInstitution.Text.ToString().Replace("'", "")).Trim() + "' MClass='" + RemoveSpecialChars(txtMClass.Text.ToString().Replace("'", "")).Trim() + "' MPassedYear='" + RemoveSpecialChars(txtMPassedYear.Text.ToString().Replace("'", "")).Trim() + "' MTitle='" + RemoveSpecialChars(txtMTitle.Text.ToString().Replace("'", "")).Trim() + "' MPeriodicalName='" + RemoveSpecialChars(txtMPeriodicalName.Text.ToString().Replace("'", "")).Trim() + "'></MembershipInfoData>";
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtMInstitution.Text.ToString()) && !string.IsNullOrEmpty(txtMClass.Text.ToString()) && !string.IsNullOrEmpty(txtMPassedYear.Text.ToString()) && !string.IsNullOrEmpty(txtMTitle.Text.ToString()) && !string.IsNullOrEmpty(txtMPeriodicalName.Text.ToString()))
                    {
                        MembershipInfoData_XMLDynamic += "<MembershipInfoData MInstitution='" + RemoveSpecialChars(txtMInstitution.Text.ToString().Replace("'", "")).Trim() + "' MClass='" + RemoveSpecialChars(txtMClass.Text.ToString().Replace("'", "")).Trim() + "' MPassedYear='" + RemoveSpecialChars(txtMPassedYear.Text.ToString().Replace("'", "")).Trim() + "' MTitle='" + RemoveSpecialChars(txtMTitle.Text.ToString().Replace("'", "")).Trim() + "' MPeriodicalName='" + RemoveSpecialChars(txtMPeriodicalName.Text.ToString().Replace("'", "")).Trim() + "'></MembershipInfoData>";
                    }
                   
                }
            }
            MembershipInfoData_XMLDynamic += "</ROOT>";

            #endregion
            data[6] = MembershipInfoData_XMLDynamic;
            //19 Short Term Courses Attended
            #region ShortTermCourseData
            string ShortTermCourseData_XMLDynamic = "<ROOT>";
            for (int Index = 0; Index < Gv_ShortTermCourse.Rows.Count; Index++)
            {
                Label lblSc_Id = (Label)Gv_ShortTermCourse.Rows[Index].FindControl("lblSc_Id");
                Label lblApplicantId = (Label)Gv_ShortTermCourse.Rows[Index].FindControl("lblApplicantId");
                Label lblJoining_Id = (Label)Gv_ShortTermCourse.Rows[Index].FindControl("lblJoining_Id");
                TextBox txtSCouseName = (TextBox)Gv_ShortTermCourse.Rows[Index].FindControl("txtSCouseName");
                TextBox txtSFromDate = (TextBox)Gv_ShortTermCourse.Rows[Index].FindControl("txtSFromDate");
                TextBox txtSTodate = (TextBox)Gv_ShortTermCourse.Rows[Index].FindControl("txtSTodate");

                if (!string.IsNullOrEmpty(lblSc_Id.Text.ToString()))
                {
                    ShortTermCourseData_XMLDynamic += "<ShortTermCourseData Sc_Id='" + lblSc_Id.Text + "' SCouseName='" + RemoveSpecialChars(txtSCouseName.Text.ToString().Replace("'", "")).Trim() + "' SFromDate='" + objdal.DateConvert(txtSFromDate.Text).Replace("'", "").Trim() + "' STodate='" + objdal.DateConvert(txtSTodate.Text).Replace("'", "").Trim() + "'></ShortTermCourseData>";
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtSCouseName.Text.ToString()) && !string.IsNullOrEmpty(txtSFromDate.Text.ToString()) && !string.IsNullOrEmpty(txtSTodate.Text.ToString()))
                    {
                        ShortTermCourseData_XMLDynamic += "<ShortTermCourseData SCouseName='" + RemoveSpecialChars(txtSCouseName.Text.ToString().Replace("'", "")).Trim() + "' SFromDate='" + objdal.DateConvert(txtSFromDate.Text).Replace("'", "").Trim() + "' STodate='" + objdal.DateConvert(txtSTodate.Text).Replace("'", "").Trim() + "'></ShortTermCourseData>";
                    }
                }
            }
            ShortTermCourseData_XMLDynamic += "</ROOT>";

            #endregion
            data[7] = ShortTermCourseData_XMLDynamic;
            //20 Sports/ Co-Curricular Activities
            #region SportsActivitiesData
            string SportsActivitiesData_XMLDynamic = "<ROOT>";
            for (int Index = 0; Index < Gv_SportsActivities.Rows.Count; Index++)
            {
                Label lblSp_Id = (Label)Gv_SportsActivities.Rows[Index].FindControl("lblSp_Id");
                Label lblApplicantId = (Label)Gv_SportsActivities.Rows[Index].FindControl("lblApplicantId");
                Label lblJoining_Id = (Label)Gv_SportsActivities.Rows[Index].FindControl("lblJoining_Id");
                TextBox txtSpSportName = (TextBox)Gv_SportsActivities.Rows[Index].FindControl("txtSpSportName");
                TextBox txtSpRepresentedLevel = (TextBox)Gv_SportsActivities.Rows[Index].FindControl("txtSpRepresentedLevel");
                TextBox txtSpRepresntedDate = (TextBox)Gv_SportsActivities.Rows[Index].FindControl("txtSpRepresntedDate");

                if (!string.IsNullOrEmpty(lblSp_Id.Text.ToString()))
                {
                    SportsActivitiesData_XMLDynamic += "<SportsActivitiesData Sp_Id='" + lblSp_Id.Text + "' SpSportName='" + RemoveSpecialChars(txtSpSportName.Text.ToString().Replace("'", "")).Trim() + "' SpRepresentedLevel='" + RemoveSpecialChars(txtSpRepresentedLevel.Text.ToString().Replace("'", "")).Trim() + "' SpRepresntedDate='" + RemoveSpecialChars(txtSpRepresntedDate.Text.ToString().Replace("'", "")).Trim() + "'></SportsActivitiesData>";
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtSpSportName.Text.ToString()) && !string.IsNullOrEmpty(txtSpRepresentedLevel.Text.ToString()) && !string.IsNullOrEmpty(txtSpRepresntedDate.Text.ToString()))
                    {
                        SportsActivitiesData_XMLDynamic += "<SportsActivitiesData SpSportName='" + RemoveSpecialChars(txtSpSportName.Text.ToString().Replace("'", "")).Trim() + "' SpRepresentedLevel='" + RemoveSpecialChars(txtSpRepresentedLevel.Text.ToString().Replace("'", "")).Trim() + "' SpRepresntedDate='" + RemoveSpecialChars(txtSpRepresntedDate.Text.ToString().Replace("'", "")).Trim() + "'></SportsActivitiesData>";
                    }
                }
            }
            SportsActivitiesData_XMLDynamic += "</ROOT>";

            #endregion
            data[8] = SportsActivitiesData_XMLDynamic;

            string succcess = obj_JobUser.Insert_Update_JoiningFormDetailsStep4(data);
            if (succcess != "0")
            {
                Response.Redirect("JoiningFormStep5.aspx?JId=" + objdal.Encode(succcess), false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        Response.Redirect("JoiningFormStep3.aspx?JId=" + Request.QueryString["JId"].ToString(), false);
    }

    public string RemoveSpecialChars(string str)
    {
        // Create  a string array and add the special characters you want to remove
        string[] chars = new string[] { ",", ".", "/", "!", "@", "#", "$", "%", "^", "*", "'", "\"", ";", "_", "(", ")", ":", "|", "[", "]" };
        //Iterate the number of times based on the String array length.
        return str;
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

    #region EducationalData
    private void SetInitialRow_EducationalData()
    {
        try
        {
            DataTable dt = new DataTable();

            DataRow dr = null;

            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Edu_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("Joining_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("From_date", typeof(string)));
            dt.Columns.Add(new DataColumn("To_date", typeof(string)));
            dt.Columns.Add(new DataColumn("Institution_name", typeof(string)));
            dt.Columns.Add(new DataColumn("Exam_passed", typeof(string)));
            dt.Columns.Add(new DataColumn("Class", typeof(string)));
            dt.Columns.Add(new DataColumn("PassingYear", typeof(string)));

            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["Edu_Id"] = string.Empty;
            dr["ApplicantId"] = string.Empty;
            dr["Joining_Id"] = string.Empty;
            dr["From_date"] = string.Empty;
            dr["To_date"] = string.Empty;
            dr["Institution_name"] = string.Empty;
            dr["Exam_passed"] = string.Empty;
            dr["Class"] = string.Empty;
            dr["PassingYear"] = string.Empty;

            dt.Rows.Add(dr);
            ViewState["CurrentTable_EducationalData"] = dt;
            Gv_Educational.DataSource = dt;
            Gv_Educational.DataBind();
            hfEducationalDataRowCount.Value = dt.Rows.Count.ToString();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void IbtnRemove_EducationalData_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string[] index = ((ImageButton)sender).CommandArgument.ToString().Split(',');
            string RowId = index[0];
            SetCurrentdt_EducationalData();
            DataTable dt = (DataTable)ViewState["CurrentTable_EducationalData"];
            if (!string.IsNullOrEmpty(index[1].ToString()))
            {
                DataRow[] myrow = dt.Select("Edu_Id='" + index[1] + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                string str = obj_JobUser.Update_EducationalDataDeleteStatus(index[1].ToString());
            }
            else
            {
                DataRow[] myrow = dt.Select("RowNumber='" + RowId + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
            }
            ViewState["CurrentTable_EducationalData"] = dt;
            Gv_Educational.DataSource = dt;
            Gv_Educational.DataBind();
            SetPreviousData_EducationalData();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void SetPreviousData_EducationalData()
    {
        try
        {
            if (ViewState["CurrentTable_EducationalData"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_EducationalData"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        Label lblEdu_Id = (Label)Gv_Educational.Rows[i].Cells[0].FindControl("lblEdu_Id");
                        Label lblApplicantId = (Label)Gv_Educational.Rows[i].Cells[1].FindControl("lblApplicantId");
                        Label lblJoining_Id = (Label)Gv_Educational.Rows[i].Cells[2].FindControl("lblJoining_Id");
                        TextBox txtFrom_date = (TextBox)Gv_Educational.Rows[i].Cells[3].FindControl("txtFrom_date");
                        TextBox txtTo_date = (TextBox)Gv_Educational.Rows[i].Cells[4].FindControl("txtTo_date");
                        TextBox txtInstitution_name = (TextBox)Gv_Educational.Rows[i].Cells[5].FindControl("txtInstitution_name");
                        TextBox txtExam_passed = (TextBox)Gv_Educational.Rows[i].Cells[6].FindControl("txtExam_passed");
                        TextBox txtClass = (TextBox)Gv_Educational.Rows[i].Cells[7].FindControl("txtClass");
                        TextBox txtPassingYear = (TextBox)Gv_Educational.Rows[i].Cells[8].FindControl("txtPassingYear");

                        lblEdu_Id.Text = dt.Rows[i]["Edu_Id"].ToString();
                        lblApplicantId.Text = dt.Rows[i]["ApplicantId"].ToString();
                        lblJoining_Id.Text = dt.Rows[i]["Joining_Id"].ToString();
                        txtFrom_date.Text = dt.Rows[i]["From_date"].ToString();
                        txtTo_date.Text = dt.Rows[i]["To_date"].ToString();
                        txtInstitution_name.Text = dt.Rows[i]["Institution_name"].ToString();
                        txtExam_passed.Text = dt.Rows[i]["Exam_passed"].ToString();
                        txtClass.Text = dt.Rows[i]["Class"].ToString();
                        txtPassingYear.Text = dt.Rows[i]["PassingYear"].ToString();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void ImgAddNew_EducationalData_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            AddNewRowToGrid_EducationalData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void AddNewRowToGrid_EducationalData()
    {
        try
        {
            if (ViewState["CurrentTable_EducationalData"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_EducationalData"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    int RowCount = dtCurrentTable.Rows.Count;
                    if (RowCount >= 5)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' You can add max 5 Educational details');", true);
                        return;
                    }
                    drCurrentRow = dtCurrentTable.NewRow();
                    //drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    hfEducationalDataRowCount.Value = (Convert.ToInt16(hfEducationalDataRowCount.Value.ToString()) + 1).ToString();
                    drCurrentRow["RowNumber"] = hfEducationalDataRowCount.Value.ToString();

                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_EducationalData"] = dtCurrentTable;

                    for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                    {
                        Label lblEdu_Id = (Label)Gv_Educational.Rows[i].Cells[0].FindControl("lblEdu_Id");
                        Label lblApplicantId = (Label)Gv_Educational.Rows[i].Cells[1].FindControl("lblApplicantId");
                        Label lblJoining_Id = (Label)Gv_Educational.Rows[i].Cells[2].FindControl("lblJoining_Id");
                        TextBox txtFrom_date = (TextBox)Gv_Educational.Rows[i].Cells[3].FindControl("txtFrom_date");
                        TextBox txtTo_date = (TextBox)Gv_Educational.Rows[i].Cells[4].FindControl("txtTo_date");
                        TextBox txtInstitution_name = (TextBox)Gv_Educational.Rows[i].Cells[5].FindControl("txtInstitution_name");
                        TextBox txtExam_passed = (TextBox)Gv_Educational.Rows[i].Cells[6].FindControl("txtExam_passed");
                        TextBox txtClass = (TextBox)Gv_Educational.Rows[i].Cells[7].FindControl("txtClass");
                        TextBox txtPassingYear = (TextBox)Gv_Educational.Rows[i].Cells[8].FindControl("txtPassingYear");
                        if (!string.IsNullOrEmpty(lblEdu_Id.Text))
                        {
                            dtCurrentTable.Rows[i]["Edu_Id"] = lblEdu_Id.Text;
                        }
                        if (!string.IsNullOrEmpty(lblApplicantId.Text))
                        {
                            dtCurrentTable.Rows[i]["ApplicantId"] = lblApplicantId.Text;
                        }
                        if (!string.IsNullOrEmpty(lblJoining_Id.Text))
                        {
                            dtCurrentTable.Rows[i]["Joining_Id"] = lblJoining_Id.Text;
                        }

                        if (!string.IsNullOrEmpty(txtFrom_date.Text))
                        {
                            dtCurrentTable.Rows[i]["From_date"] = txtFrom_date.Text.ToString();
                        }
                        if (!string.IsNullOrEmpty(txtTo_date.Text))
                        {
                            dtCurrentTable.Rows[i]["To_date"] = txtTo_date.Text.ToString();
                        }
                        dtCurrentTable.Rows[i]["Institution_name"] = txtInstitution_name.Text.ToString();
                        dtCurrentTable.Rows[i]["Exam_passed"] = txtExam_passed.Text.ToString();
                        dtCurrentTable.Rows[i]["Class"] = txtClass.Text.ToString();
                        dtCurrentTable.Rows[i]["PassingYear"] = txtPassingYear.Text.ToString();


                    }
                    Gv_Educational.DataSource = dtCurrentTable;
                    Gv_Educational.DataBind();
                }
            }
            SetPreviousData_EducationalData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public void SetCurrentdt_EducationalData()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Edu_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("Joining_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("Institution_name", typeof(string)));
            dt.Columns.Add(new DataColumn("From_date", typeof(string)));
            dt.Columns.Add(new DataColumn("To_date", typeof(string)));
            dt.Columns.Add(new DataColumn("Exam_passed", typeof(string)));
            dt.Columns.Add(new DataColumn("Class", typeof(string)));
            dt.Columns.Add(new DataColumn("PassingYear", typeof(string)));
            for (int Index = 0; Index < Gv_Educational.Rows.Count; Index++)
            {

                dr = dt.NewRow();
                Label lblEdu_Id = (Label)Gv_Educational.Rows[Index].FindControl("lblEdu_Id");
                Label lblApplicantId = (Label)Gv_Educational.Rows[Index].FindControl("lblApplicantId");
                Label lblJoining_Id = (Label)Gv_Educational.Rows[Index].FindControl("lblJoining_Id");
                TextBox txtFrom_date = (TextBox)Gv_Educational.Rows[Index].FindControl("txtFrom_date");
                TextBox txtTo_date = (TextBox)Gv_Educational.Rows[Index].FindControl("txtTo_date");
                TextBox txtInstitution_name = (TextBox)Gv_Educational.Rows[Index].FindControl("txtInstitution_name");
                TextBox txtExam_passed = (TextBox)Gv_Educational.Rows[Index].FindControl("txtExam_passed");
                TextBox txtClass = (TextBox)Gv_Educational.Rows[Index].FindControl("txtClass");
                TextBox txtPassingYear = (TextBox)Gv_Educational.Rows[Index].FindControl("txtPassingYear");

                dr["RowNumber"] = Index + 1;
                dr["Edu_Id"] = lblEdu_Id.Text.ToString();
                dr["ApplicantId"] = lblApplicantId.Text.ToString();
                dr["Joining_Id"] = lblJoining_Id.Text.ToString();
                dr["From_date"] = txtFrom_date.Text.ToString();
                dr["To_date"] = txtTo_date.Text.ToString();
                dr["Institution_name"] = txtInstitution_name.Text.ToString();
                dr["Exam_passed"] = txtExam_passed.Text.ToString();
                dr["Class"] = txtClass.Text.ToString();
                dr["PassingYear"] = txtPassingYear.Text.ToString();
                dt.Rows.Add(dr);

                ViewState["CurrentTable_EducationalData"] = dt;

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void Gv_Educational_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                ImageButton IbtnRemove_EducationalData = (ImageButton)e.Row.FindControl("IbtnRemove_EducationalData");
                if (Gv_Educational.Rows.Count == 0)
                {
                    IbtnRemove_EducationalData.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindEducationalData()
    {
        try
        {
            string where = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetEducationalDataJn(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Gv_Educational.DataSource = ds.Tables[0];
                Gv_Educational.DataBind();
                ViewState["CurrentTable_EducationalData"] = ds.Tables[0];
                SetPreviousData_EducationalData();
                hfEducationalDataRowCount.Value = ds.Tables[0].Rows.Count.ToString();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region PreviousWorkExperienceData
    private void SetInitialRow_PreviousWorkExperienceData()
    {
        try
        {
            DataTable dt = new DataTable();

            DataRow dr = null;

            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("PweId", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("Joining_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("From_date", typeof(string)));
            dt.Columns.Add(new DataColumn("To_date", typeof(string)));
            dt.Columns.Add(new DataColumn("Organization_name", typeof(string)));
            dt.Columns.Add(new DataColumn("PvtGovtPsu", typeof(string)));
            dt.Columns.Add(new DataColumn("LastDesignation", typeof(string)));
            dt.Columns.Add(new DataColumn("LastNMSalary", typeof(string)));

            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["PweId"] = string.Empty;
            dr["ApplicantId"] = string.Empty;
            dr["Joining_Id"] = string.Empty;
            dr["From_date"] = string.Empty;
            dr["To_date"] = string.Empty;
            dr["Organization_name"] = string.Empty;
            dr["PvtGovtPsu"] = string.Empty;
            dr["LastDesignation"] = string.Empty;
            dr["LastNMSalary"] = string.Empty;

            dt.Rows.Add(dr);
            ViewState["CurrentTable_PreviousWorkExperienceData"] = dt;
            Gv_PreviousWorkExperience.DataSource = dt;
            Gv_PreviousWorkExperience.DataBind();
            hfPreviousWorkExperienceDataRowCount.Value = dt.Rows.Count.ToString();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void IbtnRemove_PreviousWorkExperienceData_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string[] index = ((ImageButton)sender).CommandArgument.ToString().Split(',');
            string RowId = index[0];
            SetCurrentdt_PreviousWorkExperienceData();
            DataTable dt = (DataTable)ViewState["CurrentTable_PreviousWorkExperienceData"];
            if (!string.IsNullOrEmpty(index[1].ToString()))
            {
                DataRow[] myrow = dt.Select("PweId='" + index[1] + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                string str = obj_JobUser.UpdatePreviousWorkExperienceDataDeleteStatus(index[1].ToString());
            }
            else
            {
                DataRow[] myrow = dt.Select("RowNumber='" + RowId + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
            }
            ViewState["CurrentTable_PreviousWorkExperienceData"] = dt;
            Gv_PreviousWorkExperience.DataSource = dt;
            Gv_PreviousWorkExperience.DataBind();
            SetPreviousData_PreviousWorkExperienceData();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void SetPreviousData_PreviousWorkExperienceData()
    {
        try
        {
            if (ViewState["CurrentTable_PreviousWorkExperienceData"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_PreviousWorkExperienceData"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        Label lblPweId = (Label)Gv_PreviousWorkExperience.Rows[i].Cells[0].FindControl("lblPweId");
                        Label lblApplicantId = (Label)Gv_PreviousWorkExperience.Rows[i].Cells[1].FindControl("lblApplicantId");
                        Label lblJoining_Id = (Label)Gv_PreviousWorkExperience.Rows[i].Cells[2].FindControl("lblJoining_Id");
                        TextBox txtFrom_date = (TextBox)Gv_PreviousWorkExperience.Rows[i].Cells[3].FindControl("txtFrom_date");
                        TextBox txtTo_date = (TextBox)Gv_PreviousWorkExperience.Rows[i].Cells[4].FindControl("txtTo_date");
                        TextBox txtOrganization_name = (TextBox)Gv_PreviousWorkExperience.Rows[i].Cells[5].FindControl("txtOrganization_name");
                        TextBox txtPvtGovtPsu = (TextBox)Gv_PreviousWorkExperience.Rows[i].Cells[6].FindControl("txtPvtGovtPsu");
                        TextBox txtLastDesignation = (TextBox)Gv_PreviousWorkExperience.Rows[i].Cells[7].FindControl("txtLastDesignation");
                        TextBox txtLastNMSalary = (TextBox)Gv_PreviousWorkExperience.Rows[i].Cells[8].FindControl("txtLastNMSalary");

                        lblPweId.Text = dt.Rows[i]["Edu_Id"].ToString();
                        lblApplicantId.Text = dt.Rows[i]["ApplicantId"].ToString();
                        lblJoining_Id.Text = dt.Rows[i]["Joining_Id"].ToString();
                        txtFrom_date.Text = dt.Rows[i]["From_date"].ToString();
                        txtTo_date.Text = dt.Rows[i]["To_date"].ToString();
                        txtOrganization_name.Text = dt.Rows[i]["Institution_name"].ToString();
                        txtPvtGovtPsu.Text = dt.Rows[i]["Exam_passed"].ToString();
                        txtLastDesignation.Text = dt.Rows[i]["Class"].ToString();
                        txtLastNMSalary.Text = dt.Rows[i]["PassingYear"].ToString();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void ImgAddNew_PreviousWorkExperienceData_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            AddNewRowToGrid_PreviousWorkExperienceData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void AddNewRowToGrid_PreviousWorkExperienceData()
    {
        try
        {
            if (ViewState["CurrentTable_PreviousWorkExperienceData"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_PreviousWorkExperienceData"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    int RowCount = dtCurrentTable.Rows.Count;
                    if (RowCount >= 7)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' You can add max 7 Previous Work Experience details');", true);
                        return;
                    }
                    drCurrentRow = dtCurrentTable.NewRow();
                    //drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    hfPreviousWorkExperienceDataRowCount.Value = (Convert.ToInt16(hfPreviousWorkExperienceDataRowCount.Value.ToString()) + 1).ToString();
                    drCurrentRow["RowNumber"] = hfPreviousWorkExperienceDataRowCount.Value.ToString();

                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_PreviousWorkExperienceData"] = dtCurrentTable;

                    for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                    {
                        Label lblPweId = (Label)Gv_PreviousWorkExperience.Rows[i].Cells[0].FindControl("lblPweId");
                        Label lblApplicantId = (Label)Gv_PreviousWorkExperience.Rows[i].Cells[1].FindControl("lblApplicantId");
                        Label lblJoining_Id = (Label)Gv_PreviousWorkExperience.Rows[i].Cells[2].FindControl("lblJoining_Id");
                        TextBox txtFrom_date = (TextBox)Gv_PreviousWorkExperience.Rows[i].Cells[3].FindControl("txtFrom_date");
                        TextBox txtTo_date = (TextBox)Gv_PreviousWorkExperience.Rows[i].Cells[4].FindControl("txtTo_date");
                        TextBox txtOrganization_name = (TextBox)Gv_PreviousWorkExperience.Rows[i].Cells[5].FindControl("txtOrganization_name");
                        TextBox txtPvtGovtPsu = (TextBox)Gv_PreviousWorkExperience.Rows[i].Cells[6].FindControl("txtPvtGovtPsu");
                        TextBox txtLastDesignation = (TextBox)Gv_PreviousWorkExperience.Rows[i].Cells[7].FindControl("txtLastDesignation");
                        TextBox txtLastNMSalary = (TextBox)Gv_PreviousWorkExperience.Rows[i].Cells[8].FindControl("txtLastNMSalary");
                        if (!string.IsNullOrEmpty(lblPweId.Text))
                        {
                            dtCurrentTable.Rows[i]["PweId"] = lblPweId.Text;
                        }
                        if (!string.IsNullOrEmpty(lblApplicantId.Text))
                        {
                            dtCurrentTable.Rows[i]["ApplicantId"] = lblApplicantId.Text;
                        }
                        if (!string.IsNullOrEmpty(lblJoining_Id.Text))
                        {
                            dtCurrentTable.Rows[i]["Joining_Id"] = lblJoining_Id.Text;
                        }

                        if (!string.IsNullOrEmpty(txtFrom_date.Text))
                        {
                            dtCurrentTable.Rows[i]["From_date"] = txtFrom_date.Text.ToString();
                        }
                        if (!string.IsNullOrEmpty(txtTo_date.Text))
                        {
                            dtCurrentTable.Rows[i]["To_date"] = txtTo_date.Text.ToString();
                        }
                        dtCurrentTable.Rows[i]["Organization_name"] = txtOrganization_name.Text.ToString();
                        dtCurrentTable.Rows[i]["PvtGovtPsu"] = txtPvtGovtPsu.Text.ToString();
                        dtCurrentTable.Rows[i]["LastDesignation"] = txtLastDesignation.Text.ToString();
                        dtCurrentTable.Rows[i]["LastNMSalary"] = txtLastNMSalary.Text.ToString();


                    }
                    Gv_PreviousWorkExperience.DataSource = dtCurrentTable;
                    Gv_PreviousWorkExperience.DataBind();
                }
            }
            SetPreviousData_PreviousWorkExperienceData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public void SetCurrentdt_PreviousWorkExperienceData()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("PweId", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("Joining_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("From_date", typeof(string)));
            dt.Columns.Add(new DataColumn("To_date", typeof(string)));
            dt.Columns.Add(new DataColumn("Organization_name", typeof(string)));
            dt.Columns.Add(new DataColumn("PvtGovtPsu", typeof(string)));
            dt.Columns.Add(new DataColumn("LastDesignation", typeof(string)));
            dt.Columns.Add(new DataColumn("LastNMSalary", typeof(string)));
            for (int Index = 0; Index < Gv_PreviousWorkExperience.Rows.Count; Index++)
            {

                dr = dt.NewRow();
                Label lblPweId = (Label)Gv_PreviousWorkExperience.Rows[Index].FindControl("lblPweId");
                Label lblApplicantId = (Label)Gv_PreviousWorkExperience.Rows[Index].FindControl("lblApplicantId");
                Label lblJoining_Id = (Label)Gv_PreviousWorkExperience.Rows[Index].FindControl("lblJoining_Id");
                TextBox txtFrom_date = (TextBox)Gv_PreviousWorkExperience.Rows[Index].FindControl("txtFrom_date");
                TextBox txtTo_date = (TextBox)Gv_PreviousWorkExperience.Rows[Index].FindControl("txtTo_date");
                TextBox txtOrganization_name = (TextBox)Gv_PreviousWorkExperience.Rows[Index].FindControl("txtOrganization_name");
                TextBox txtPvtGovtPsu = (TextBox)Gv_PreviousWorkExperience.Rows[Index].FindControl("txtPvtGovtPsu");
                TextBox txtLastDesignation = (TextBox)Gv_PreviousWorkExperience.Rows[Index].FindControl("txtLastDesignation");
                TextBox txtLastNMSalary = (TextBox)Gv_PreviousWorkExperience.Rows[Index].FindControl("txtLastNMSalary");

                dr["RowNumber"] = Index + 1;
                dr["PweId"] = lblPweId.Text.ToString();
                dr["ApplicantId"] = lblApplicantId.Text.ToString();
                dr["Joining_Id"] = lblJoining_Id.Text.ToString();
                dr["From_date"] = txtFrom_date.Text.ToString();
                dr["To_date"] = txtTo_date.Text.ToString();
                dr["Organization_name"] = txtOrganization_name.Text.ToString();
                dr["PvtGovtPsu"] = txtPvtGovtPsu.Text.ToString();
                dr["LastDesignation"] = txtLastDesignation.Text.ToString();
                dr["LastNMSalary"] = txtLastNMSalary.Text.ToString();
                dt.Rows.Add(dr);

                ViewState["CurrentTable_PreviousWorkExperienceData"] = dt;

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void Gv_PreviousWorkExperience_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                ImageButton IbtnRemove_PreviousWorkExperienceData = (ImageButton)e.Row.FindControl("IbtnRemove_PreviousWorkExperienceData");
                if (Gv_PreviousWorkExperience.Rows.Count == 0)
                {
                    IbtnRemove_PreviousWorkExperienceData.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindPreviousWorkExperienceData()
    {
        try
        {
            string where = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetPreviousWorkExperienceDataJn(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Gv_PreviousWorkExperience.DataSource = ds.Tables[0];
                Gv_PreviousWorkExperience.DataBind();
                ViewState["CurrentTable_PreviousWorkExperienceData"] = ds.Tables[0];
                SetPreviousData_PreviousWorkExperienceData();
                hfPreviousWorkExperienceDataRowCount.Value = ds.Tables[0].Rows.Count.ToString();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion


    #region MembershipInfoData
    private void SetInitialRow_MembershipInfoData()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("M_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("Joining_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("MInstitution", typeof(string)));
            dt.Columns.Add(new DataColumn("MClass", typeof(string)));
            dt.Columns.Add(new DataColumn("MPassedYear", typeof(string)));
            dt.Columns.Add(new DataColumn("MTitle", typeof(string)));
            dt.Columns.Add(new DataColumn("MPeriodicalName", typeof(string)));
            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["M_Id"] = string.Empty;
            dr["ApplicantId"] = string.Empty;
            dr["Joining_Id"] = string.Empty;
            dr["MInstitution"] = string.Empty;
            dr["MClass"] = string.Empty;
            dr["MPassedYear"] = string.Empty;
            dr["MTitle"] = string.Empty;
            dr["MPeriodicalName"] = string.Empty;
            dt.Rows.Add(dr);
            ViewState["CurrentTable_MembershipInfoData"] = dt;
            Gv_MembershipInfo.DataSource = dt;
            Gv_MembershipInfo.DataBind();
            hfMembershipInfoDataRowCount.Value = dt.Rows.Count.ToString();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void IbtnRemove_MembershipInfo_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string[] index = ((ImageButton)sender).CommandArgument.ToString().Split(',');
            string RowId = index[0];
            SetCurrentdt_MembershipInfoData();
            DataTable dt = (DataTable)ViewState["CurrentTable_MembershipInfoData"];
            if (!string.IsNullOrEmpty(index[1].ToString()))
            {
                DataRow[] myrow = dt.Select("M_Id='" + index[1] + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                string str = obj_JobUser.UpdateMembershipInfoDataDeleteStatus(index[1].ToString());
            }
            else
            {
                DataRow[] myrow = dt.Select("RowNumber='" + RowId + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
            }
            ViewState["CurrentTable_MembershipInfoData"] = dt;
            Gv_MembershipInfo.DataSource = dt;
            Gv_MembershipInfo.DataBind();
            SetPreviousData_MembershipInfoData();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void SetPreviousData_MembershipInfoData()
    {
        try
        {
            if (ViewState["CurrentTable_MembershipInfoData"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_MembershipInfoData"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        Label lblM_Id = (Label)Gv_MembershipInfo.Rows[i].Cells[0].FindControl("lblM_Id");
                        Label lblApplicantId = (Label)Gv_MembershipInfo.Rows[i].Cells[1].FindControl("lblApplicantId");
                        Label lblJoining_Id = (Label)Gv_MembershipInfo.Rows[i].Cells[2].FindControl("lblJoining_Id");
                        TextBox txtMInstitution = (TextBox)Gv_MembershipInfo.Rows[i].Cells[3].FindControl("txtMInstitution");
                        TextBox txtMClass = (TextBox)Gv_MembershipInfo.Rows[i].Cells[4].FindControl("txtMClass");
                        TextBox txtMPassedYear = (TextBox)Gv_MembershipInfo.Rows[i].Cells[5].FindControl("txtMPassedYear");
                        TextBox txtMTitle = (TextBox)Gv_MembershipInfo.Rows[i].Cells[6].FindControl("txtMTitle");
                        TextBox txtMPeriodicalName = (TextBox)Gv_MembershipInfo.Rows[i].Cells[7].FindControl("txtMPeriodicalName");
                        

                        lblM_Id.Text = dt.Rows[i]["Edu_Id"].ToString();
                        lblApplicantId.Text = dt.Rows[i]["ApplicantId"].ToString();
                        lblJoining_Id.Text = dt.Rows[i]["Joining_Id"].ToString();
                        txtMInstitution.Text = dt.Rows[i]["MInstitution"].ToString();
                        txtMClass.Text = dt.Rows[i]["MClass"].ToString();
                        txtMPassedYear.Text = dt.Rows[i]["Institution_name"].ToString();
                        txtMTitle.Text = dt.Rows[i]["Exam_passed"].ToString();
                        txtMPeriodicalName.Text = dt.Rows[i]["Class"].ToString();
                       
                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void ImgAddNew_MembershipInfo_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            AddNewRowToGrid_MembershipInfoData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void AddNewRowToGrid_MembershipInfoData()
    {
        try
        {
            if (ViewState["CurrentTable_MembershipInfoData"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_MembershipInfoData"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    int RowCount = dtCurrentTable.Rows.Count;
                    if (RowCount >= 7)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' You can add max 7 Rows details');", true);
                        return;
                    }
                    drCurrentRow = dtCurrentTable.NewRow();
                    //drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    hfMembershipInfoDataRowCount.Value = (Convert.ToInt16(hfMembershipInfoDataRowCount.Value.ToString()) + 1).ToString();
                    drCurrentRow["RowNumber"] = hfMembershipInfoDataRowCount.Value.ToString();

                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_MembershipInfoData"] = dtCurrentTable;

                    for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                    {
                        Label lblM_Id = (Label)Gv_MembershipInfo.Rows[i].Cells[0].FindControl("lblM_Id");
                        Label lblApplicantId = (Label)Gv_MembershipInfo.Rows[i].Cells[1].FindControl("lblApplicantId");
                        Label lblJoining_Id = (Label)Gv_MembershipInfo.Rows[i].Cells[2].FindControl("lblJoining_Id");
                        TextBox txtMInstitution = (TextBox)Gv_MembershipInfo.Rows[i].Cells[3].FindControl("txtMInstitution");
                        TextBox txtMClass = (TextBox)Gv_MembershipInfo.Rows[i].Cells[4].FindControl("txtMClass");
                        TextBox txtMPassedYear = (TextBox)Gv_MembershipInfo.Rows[i].Cells[5].FindControl("txtMPassedYear");
                        TextBox txtMTitle = (TextBox)Gv_MembershipInfo.Rows[i].Cells[6].FindControl("txtMTitle");
                        TextBox txtMPeriodicalName = (TextBox)Gv_MembershipInfo.Rows[i].Cells[7].FindControl("txtMPeriodicalName");
                     
                        if (!string.IsNullOrEmpty(lblM_Id.Text))
                        {
                            dtCurrentTable.Rows[i]["M_Id"] = lblM_Id.Text;
                        }
                        if (!string.IsNullOrEmpty(lblApplicantId.Text))
                        {
                            dtCurrentTable.Rows[i]["ApplicantId"] = lblApplicantId.Text;
                        }
                        if (!string.IsNullOrEmpty(lblJoining_Id.Text))
                        {
                            dtCurrentTable.Rows[i]["Joining_Id"] = lblJoining_Id.Text;
                        }

                        if (!string.IsNullOrEmpty(txtMInstitution.Text))
                        {
                            dtCurrentTable.Rows[i]["MInstitution"] = txtMInstitution.Text.ToString();
                        }
                        if (!string.IsNullOrEmpty(txtMClass.Text))
                        {
                            dtCurrentTable.Rows[i]["MClass"] = txtMClass.Text.ToString();
                        }
                        dtCurrentTable.Rows[i]["MPassedYear"] = txtMPassedYear.Text.ToString();
                        dtCurrentTable.Rows[i]["MTitle"] = txtMTitle.Text.ToString();
                        dtCurrentTable.Rows[i]["MPeriodicalName"] = txtMPeriodicalName.Text.ToString();
                    }
                    Gv_MembershipInfo.DataSource = dtCurrentTable;
                    Gv_MembershipInfo.DataBind();
                }
            }
            SetPreviousData_MembershipInfoData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public void SetCurrentdt_MembershipInfoData()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("M_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("Joining_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("MInstitution", typeof(string)));
            dt.Columns.Add(new DataColumn("MClass", typeof(string)));
            dt.Columns.Add(new DataColumn("MPassedYear", typeof(string)));
            dt.Columns.Add(new DataColumn("MTitle", typeof(string)));
            dt.Columns.Add(new DataColumn("MPeriodicalName", typeof(string)));
         
            for (int Index = 0; Index < Gv_MembershipInfo.Rows.Count; Index++)
            {

                dr = dt.NewRow();
                Label lblM_Id = (Label)Gv_MembershipInfo.Rows[Index].FindControl("lblM_Id");
                Label lblApplicantId = (Label)Gv_MembershipInfo.Rows[Index].FindControl("lblApplicantId");
                Label lblJoining_Id = (Label)Gv_MembershipInfo.Rows[Index].FindControl("lblJoining_Id");
                TextBox txtMInstitution = (TextBox)Gv_MembershipInfo.Rows[Index].FindControl("txtMInstitution");
                TextBox txtMClass = (TextBox)Gv_MembershipInfo.Rows[Index].FindControl("txtMClass");
                TextBox txtMPassedYear = (TextBox)Gv_MembershipInfo.Rows[Index].FindControl("txtMPassedYear");
                TextBox txtMTitle = (TextBox)Gv_MembershipInfo.Rows[Index].FindControl("txtMTitle");
                TextBox txtMPeriodicalName = (TextBox)Gv_MembershipInfo.Rows[Index].FindControl("txtMPeriodicalName");

                dr["RowNumber"] = Index + 1;
                dr["M_Id"] = lblM_Id.Text.ToString();
                dr["ApplicantId"] = lblApplicantId.Text.ToString();
                dr["Joining_Id"] = lblJoining_Id.Text.ToString();
                dr["MInstitution"] = txtMInstitution.Text.ToString();
                dr["MClass"] = txtMClass.Text.ToString();
                dr["MPassedYear"] = txtMPassedYear.Text.ToString();
                dr["MTitle"] = txtMTitle.Text.ToString();
                dr["MPeriodicalName"] = txtMPeriodicalName.Text.ToString();
          
                dt.Rows.Add(dr);

                ViewState["CurrentTable_MembershipInfoData"] = dt;

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void Gv_MembershipInfo_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                ImageButton IbtnRemove_MembershipInfo = (ImageButton)e.Row.FindControl("IbtnRemove_MembershipInfo");
                if (Gv_MembershipInfo.Rows.Count == 0)
                {
                    IbtnRemove_MembershipInfo.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void BindMembershipInfoData()
    {
        try
        {
            string where = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetMembershipInfoDataJn(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Gv_MembershipInfo.DataSource = ds.Tables[0];
                Gv_MembershipInfo.DataBind();
                ViewState["CurrentTable_MembershipInfoData"] = ds.Tables[0];
                SetPreviousData_MembershipInfoData();
                hfMembershipInfoDataRowCount.Value = ds.Tables[0].Rows.Count.ToString();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region ShortTermCourseData
    private void SetInitialRow_ShortTermCourseData()
    {
        try
        {
            DataTable dt = new DataTable();

            DataRow dr = null;

            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Sc_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("Joining_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("SCouseName", typeof(string)));
            dt.Columns.Add(new DataColumn("SFromDate", typeof(string)));
            dt.Columns.Add(new DataColumn("STodate", typeof(string)));
            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["Sc_Id"] = string.Empty;
            dr["ApplicantId"] = string.Empty;
            dr["Joining_Id"] = string.Empty;
            dr["SCouseName"] = string.Empty;
            dr["SFromDate"] = string.Empty;
            dr["STodate"] = string.Empty;

            dt.Rows.Add(dr);
            ViewState["CurrentTable_ShortTermCourseData"] = dt;
            Gv_ShortTermCourse.DataSource = dt;
            Gv_ShortTermCourse.DataBind();
            hfShortTermCourseDataRowCount.Value = dt.Rows.Count.ToString();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void IbtnRemove_ShortTermCourse_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string[] index = ((ImageButton)sender).CommandArgument.ToString().Split(',');
            string RowId = index[0];
            SetCurrentdt_ShortTermCourseData();
            DataTable dt = (DataTable)ViewState["CurrentTable_ShortTermCourseData"];
            if (!string.IsNullOrEmpty(index[1].ToString()))
            {
                DataRow[] myrow = dt.Select("Sc_Id='" + index[1] + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                string str = obj_JobUser.UpdateShortTermCourseDataDeleteStatus(index[1].ToString());
            }
            else
            {
                DataRow[] myrow = dt.Select("RowNumber='" + RowId + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
            }
            ViewState["CurrentTable_ShortTermCourseData"] = dt;
            Gv_ShortTermCourse.DataSource = dt;
            Gv_ShortTermCourse.DataBind();
            SetPreviousData_ShortTermCourseData();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void SetPreviousData_ShortTermCourseData()
    {
        try
        {
            if (ViewState["CurrentTable_ShortTermCourseData"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_ShortTermCourseData"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        Label lblSc_Id = (Label)Gv_ShortTermCourse.Rows[i].Cells[0].FindControl("lblSc_Id");
                        Label lblApplicantId = (Label)Gv_ShortTermCourse.Rows[i].Cells[1].FindControl("lblApplicantId");
                        Label lblJoining_Id = (Label)Gv_ShortTermCourse.Rows[i].Cells[2].FindControl("lblJoining_Id");
                        TextBox txtSCouseName = (TextBox)Gv_ShortTermCourse.Rows[i].Cells[3].FindControl("txtSCouseName");
                        TextBox txtSFromDate = (TextBox)Gv_ShortTermCourse.Rows[i].Cells[4].FindControl("txtSFromDate");
                        TextBox txtSTodate = (TextBox)Gv_ShortTermCourse.Rows[i].Cells[5].FindControl("txtSTodate");

                        lblSc_Id.Text = dt.Rows[i]["Edu_Id"].ToString();
                        lblApplicantId.Text = dt.Rows[i]["ApplicantId"].ToString();
                        lblJoining_Id.Text = dt.Rows[i]["Joining_Id"].ToString();
                        txtSCouseName.Text = dt.Rows[i]["SCouseName"].ToString();
                        txtSFromDate.Text = dt.Rows[i]["SFromDate"].ToString();
                        txtSTodate.Text = dt.Rows[i]["Institution_name"].ToString();


                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void ImgAddNew_ShortTermCourse_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            AddNewRowToGrid_ShortTermCourseData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void AddNewRowToGrid_ShortTermCourseData()
    {
        try
        {
            if (ViewState["CurrentTable_ShortTermCourseData"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_ShortTermCourseData"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    int RowCount = dtCurrentTable.Rows.Count;
                    if (RowCount >= 7)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' You can add max 7 Rows details');", true);
                        return;
                    }
                    drCurrentRow = dtCurrentTable.NewRow();
                    //drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    hfShortTermCourseDataRowCount.Value = (Convert.ToInt16(hfShortTermCourseDataRowCount.Value.ToString()) + 1).ToString();
                    drCurrentRow["RowNumber"] = hfShortTermCourseDataRowCount.Value.ToString();

                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_ShortTermCourseData"] = dtCurrentTable;

                    for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                    {
                        Label lblSc_Id = (Label)Gv_ShortTermCourse.Rows[i].Cells[0].FindControl("lblSc_Id");
                        Label lblApplicantId = (Label)Gv_ShortTermCourse.Rows[i].Cells[1].FindControl("lblApplicantId");
                        Label lblJoining_Id = (Label)Gv_ShortTermCourse.Rows[i].Cells[2].FindControl("lblJoining_Id");
                        TextBox txtSCouseName = (TextBox)Gv_ShortTermCourse.Rows[i].Cells[3].FindControl("txtSCouseName");
                        TextBox txtSFromDate = (TextBox)Gv_ShortTermCourse.Rows[i].Cells[4].FindControl("txtSFromDate");
                        TextBox txtSTodate = (TextBox)Gv_ShortTermCourse.Rows[i].Cells[5].FindControl("txtSTodate");

                        if (!string.IsNullOrEmpty(lblSc_Id.Text))
                        {
                            dtCurrentTable.Rows[i]["Sc_Id"] = lblSc_Id.Text;
                        }
                        if (!string.IsNullOrEmpty(lblApplicantId.Text))
                        {
                            dtCurrentTable.Rows[i]["ApplicantId"] = lblApplicantId.Text;
                        }
                        if (!string.IsNullOrEmpty(lblJoining_Id.Text))
                        {
                            dtCurrentTable.Rows[i]["Joining_Id"] = lblJoining_Id.Text;
                        }

                        if (!string.IsNullOrEmpty(txtSCouseName.Text))
                        {
                            dtCurrentTable.Rows[i]["SCouseName"] = txtSCouseName.Text.ToString();
                        }
                        if (!string.IsNullOrEmpty(txtSFromDate.Text))
                        {
                            dtCurrentTable.Rows[i]["SFromDate"] = txtSFromDate.Text.ToString();
                        }
                        dtCurrentTable.Rows[i]["STodate"] = txtSTodate.Text.ToString();
                    }
                    Gv_ShortTermCourse.DataSource = dtCurrentTable;
                    Gv_ShortTermCourse.DataBind();
                }
            }
            SetPreviousData_ShortTermCourseData();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public void SetCurrentdt_ShortTermCourseData()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Sc_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("Joining_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("SCouseName", typeof(string)));
            dt.Columns.Add(new DataColumn("SFromDate", typeof(string)));
            dt.Columns.Add(new DataColumn("STodate", typeof(string)));
            for (int Index = 0; Index < Gv_ShortTermCourse.Rows.Count; Index++)
            {

                dr = dt.NewRow();
                Label lblSc_Id = (Label)Gv_ShortTermCourse.Rows[Index].FindControl("lblSc_Id");
                Label lblApplicantId = (Label)Gv_ShortTermCourse.Rows[Index].FindControl("lblApplicantId");
                Label lblJoining_Id = (Label)Gv_ShortTermCourse.Rows[Index].FindControl("lblJoining_Id");
                TextBox txtSCouseName = (TextBox)Gv_ShortTermCourse.Rows[Index].FindControl("txtSCouseName");
                TextBox txtSFromDate = (TextBox)Gv_ShortTermCourse.Rows[Index].FindControl("txtSFromDate");
                TextBox txtSTodate = (TextBox)Gv_ShortTermCourse.Rows[Index].FindControl("txtSTodate");
                dr["RowNumber"] = Index + 1;
                dr["Sc_Id"] = lblSc_Id.Text.ToString();
                dr["ApplicantId"] = lblApplicantId.Text.ToString();
                dr["Joining_Id"] = lblJoining_Id.Text.ToString();
                dr["SCouseName"] = txtSCouseName.Text.ToString();
                dr["SFromDate"] = txtSFromDate.Text.ToString();
                dr["STodate"] = txtSTodate.Text.ToString();
                dt.Rows.Add(dr);
                ViewState["CurrentTable_ShortTermCourseData"] = dt;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void Gv_ShortTermCourse_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                ImageButton IbtnRemove_ShortTermCourse = (ImageButton)e.Row.FindControl("IbtnRemove_ShortTermCourse");
                if (Gv_ShortTermCourse.Rows.Count == 0)
                {
                    IbtnRemove_ShortTermCourse.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void BindShortTermCourseData()
    {
        try
        {
            string where = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetShortTermCourseDataJn(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Gv_ShortTermCourse.DataSource = ds.Tables[0];
                Gv_ShortTermCourse.DataBind();
                ViewState["CurrentTable_ShortTermCourseData"] = ds.Tables[0];
                SetPreviousData_ShortTermCourseData();
                hfShortTermCourseDataRowCount.Value = ds.Tables[0].Rows.Count.ToString();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region SportsActivities
    private void SetInitialRow_SportsActivities()
    {
        try
        {
            DataTable dt = new DataTable();

            DataRow dr = null;

            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Sp_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("Joining_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("SpSportName", typeof(string)));
            dt.Columns.Add(new DataColumn("SpRepresentedLevel", typeof(string)));
            dt.Columns.Add(new DataColumn("SpRepresntedDate", typeof(string)));
            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["Sp_Id"] = string.Empty;
            dr["ApplicantId"] = string.Empty;
            dr["Joining_Id"] = string.Empty;
            dr["SpSportName"] = string.Empty;
            dr["SpRepresentedLevel"] = string.Empty;
            dr["SpRepresntedDate"] = string.Empty;

            dt.Rows.Add(dr);
            ViewState["CurrentTable_SportsActivities"] = dt;
            Gv_SportsActivities.DataSource = dt;
            Gv_SportsActivities.DataBind();
            hfSportsActivitiesRowCount.Value = dt.Rows.Count.ToString();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void IbtnRemove_SportsActivities_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            string[] index = ((ImageButton)sender).CommandArgument.ToString().Split(',');
            string RowId = index[0];
            SetCurrentdt_SportsActivities();
            DataTable dt = (DataTable)ViewState["CurrentTable_SportsActivities"];
            if (!string.IsNullOrEmpty(index[1].ToString()))
            {
                DataRow[] myrow = dt.Select("Sp_Id='" + index[1] + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
                string str = obj_JobUser.UpdateSportsActivitiesDeleteStatus(index[1].ToString());
            }
            else
            {
                DataRow[] myrow = dt.Select("RowNumber='" + RowId + "'");
                foreach (DataRow r in myrow)
                {
                    r.Delete();
                }
            }
            ViewState["CurrentTable_SportsActivities"] = dt;
            Gv_SportsActivities.DataSource = dt;
            Gv_SportsActivities.DataBind();
            SetPreviousData_SportsActivities();

        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void SetPreviousData_SportsActivities()
    {
        try
        {
            if (ViewState["CurrentTable_SportsActivities"] != null)
            {
                DataTable dt = (DataTable)ViewState["CurrentTable_SportsActivities"];
                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {

                        Label lblSp_Id = (Label)Gv_SportsActivities.Rows[i].Cells[0].FindControl("lblSp_Id");
                        Label lblApplicantId = (Label)Gv_SportsActivities.Rows[i].Cells[1].FindControl("lblApplicantId");
                        Label lblJoining_Id = (Label)Gv_SportsActivities.Rows[i].Cells[2].FindControl("lblJoining_Id");
                        TextBox txtSpSportName = (TextBox)Gv_SportsActivities.Rows[i].Cells[3].FindControl("txtSpSportName");
                        TextBox txtSpRepresentedLevel = (TextBox)Gv_SportsActivities.Rows[i].Cells[4].FindControl("txtSpRepresentedLevel");
                        TextBox txtSpRepresntedDate = (TextBox)Gv_SportsActivities.Rows[i].Cells[5].FindControl("txtSpRepresntedDate");

                        lblSp_Id.Text = dt.Rows[i]["Edu_Id"].ToString();
                        lblApplicantId.Text = dt.Rows[i]["ApplicantId"].ToString();
                        lblJoining_Id.Text = dt.Rows[i]["Joining_Id"].ToString();
                        txtSpSportName.Text = dt.Rows[i]["SpSportName"].ToString();
                        txtSpRepresentedLevel.Text = dt.Rows[i]["SpRepresentedLevel"].ToString();
                        txtSpRepresntedDate.Text = dt.Rows[i]["Institution_name"].ToString();


                    }
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void ImgAddNew_SportsActivities_Click(object sender, ImageClickEventArgs e)
    {
        try
        {
            AddNewRowToGrid_SportsActivities();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void AddNewRowToGrid_SportsActivities()
    {
        try
        {
            if (ViewState["CurrentTable_SportsActivities"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable_SportsActivities"];
                DataRow drCurrentRow = null;
                if (dtCurrentTable.Rows.Count > 0)
                {
                    int RowCount = dtCurrentTable.Rows.Count;
                    if (RowCount >= 7)
                    {
                        ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' You can add max 7 Previous Work Experience details');", true);
                        return;
                    }
                    drCurrentRow = dtCurrentTable.NewRow();
                    //drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    hfSportsActivitiesRowCount.Value = (Convert.ToInt16(hfSportsActivitiesRowCount.Value.ToString()) + 1).ToString();
                    drCurrentRow["RowNumber"] = hfSportsActivitiesRowCount.Value.ToString();

                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable_SportsActivities"] = dtCurrentTable;

                    for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                    {
                        Label lblSp_Id = (Label)Gv_SportsActivities.Rows[i].Cells[0].FindControl("lblSp_Id");
                        Label lblApplicantId = (Label)Gv_SportsActivities.Rows[i].Cells[1].FindControl("lblApplicantId");
                        Label lblJoining_Id = (Label)Gv_SportsActivities.Rows[i].Cells[2].FindControl("lblJoining_Id");
                        TextBox txtSpSportName = (TextBox)Gv_SportsActivities.Rows[i].Cells[3].FindControl("txtSpSportName");
                        TextBox txtSpRepresentedLevel = (TextBox)Gv_SportsActivities.Rows[i].Cells[4].FindControl("txtSpRepresentedLevel");
                        TextBox txtSpRepresntedDate = (TextBox)Gv_SportsActivities.Rows[i].Cells[5].FindControl("txtSpRepresntedDate");

                        if (!string.IsNullOrEmpty(lblSp_Id.Text))
                        {
                            dtCurrentTable.Rows[i]["Sp_Id"] = lblSp_Id.Text;
                        }
                        if (!string.IsNullOrEmpty(lblApplicantId.Text))
                        {
                            dtCurrentTable.Rows[i]["ApplicantId"] = lblApplicantId.Text;
                        }
                        if (!string.IsNullOrEmpty(lblJoining_Id.Text))
                        {
                            dtCurrentTable.Rows[i]["Joining_Id"] = lblJoining_Id.Text;
                        }

                        if (!string.IsNullOrEmpty(txtSpSportName.Text))
                        {
                            dtCurrentTable.Rows[i]["SpSportName"] = txtSpSportName.Text.ToString();
                        }
                        if (!string.IsNullOrEmpty(txtSpRepresentedLevel.Text))
                        {
                            dtCurrentTable.Rows[i]["SpRepresentedLevel"] = txtSpRepresentedLevel.Text.ToString();
                        }
                        dtCurrentTable.Rows[i]["SpRepresntedDate"] = txtSpRepresntedDate.Text.ToString();
                    }
                    Gv_SportsActivities.DataSource = dtCurrentTable;
                    Gv_SportsActivities.DataBind();
                }
            }
            SetPreviousData_SportsActivities();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public void SetCurrentdt_SportsActivities()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("Sp_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("ApplicantId", typeof(string)));
            dt.Columns.Add(new DataColumn("Joining_Id", typeof(string)));
            dt.Columns.Add(new DataColumn("SpSportName", typeof(string)));
            dt.Columns.Add(new DataColumn("SpRepresentedLevel", typeof(string)));
            dt.Columns.Add(new DataColumn("SpRepresntedDate", typeof(string)));
            for (int Index = 0; Index < Gv_SportsActivities.Rows.Count; Index++)
            {

                dr = dt.NewRow();
                Label lblSp_Id = (Label)Gv_SportsActivities.Rows[Index].FindControl("lblSp_Id");
                Label lblApplicantId = (Label)Gv_SportsActivities.Rows[Index].FindControl("lblApplicantId");
                Label lblJoining_Id = (Label)Gv_SportsActivities.Rows[Index].FindControl("lblJoining_Id");
                TextBox txtSpSportName = (TextBox)Gv_SportsActivities.Rows[Index].FindControl("txtSpSportName");
                TextBox txtSpRepresentedLevel = (TextBox)Gv_SportsActivities.Rows[Index].FindControl("txtSpRepresentedLevel");
                TextBox txtSpRepresntedDate = (TextBox)Gv_SportsActivities.Rows[Index].FindControl("txtSpRepresntedDate");
                dr["RowNumber"] = Index + 1;
                dr["Sp_Id"] = lblSp_Id.Text.ToString();
                dr["ApplicantId"] = lblApplicantId.Text.ToString();
                dr["Joining_Id"] = lblJoining_Id.Text.ToString();
                dr["SpSportName"] = txtSpSportName.Text.ToString();
                dr["SpRepresentedLevel"] = txtSpRepresentedLevel.Text.ToString();
                dr["SpRepresntedDate"] = txtSpRepresntedDate.Text.ToString();
                dt.Rows.Add(dr);
                ViewState["CurrentTable_SportsActivities"] = dt;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void Gv_SportsActivities_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                    || e.Row.RowState == DataControlRowState.Normal
                    || e.Row.RowState == DataControlRowState.Selected))
            {
                ImageButton IbtnRemove_SportsActivities = (ImageButton)e.Row.FindControl("IbtnRemove_SportsActivities");
                if (Gv_SportsActivities.Rows.Count == 0)
                {
                    IbtnRemove_SportsActivities.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    private void BindSportsActivities()
    {
        try
        {
            string where = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Status='App' and Del_sts='N'";
            DataSet ds = obj_JobUser.GetSportsActivitiesJn(where);
            if (ds.Tables[0].Rows.Count > 0)
            {
                Gv_SportsActivities.DataSource = ds.Tables[0];
                Gv_SportsActivities.DataBind();
                ViewState["CurrentTable_SportsActivities"] = ds.Tables[0];
                SetPreviousData_SportsActivities();
                hfSportsActivitiesRowCount.Value = ds.Tables[0].Rows.Count.ToString();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

}
  