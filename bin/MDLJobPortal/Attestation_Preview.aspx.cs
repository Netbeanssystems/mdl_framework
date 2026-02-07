using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using ServiceProvider;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using Com.MDL.Services;
using System.Text;

public partial class MDLJobPortal_Attestation_Preview : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IJob_User obj_JobUser = new Job_User();
    IJob_Admin objJob = new Job_Admin();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string query = " select * from [dbo_mdl].[tbl_Job_Applicants] where Id=" + objdal.Decode(Request.QueryString["id"]) + "  and reg_id=" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + " and UserAttestation_UploadStatus ='N' ";
            DataSet ds= objdal.ExecDataSet(query);
            if (ds.Tables[0].Rows.Count>0)
            {
                Binddata();
            }
            else
            {
                Response.Redirect("Dashboard.aspx",false);
                return;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            string s_query = " update [dbo_mdl].[tbl_Job_Applicants] set UserAttestation_UploadStatus='Y' , UserAttestation_UploadDate=getdate() where Id=" + objdal.Decode(Request.QueryString["id"]) + "  and reg_id=" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "  ";
            int i = objdal.ExecNonQuery(s_query);
            if (i > 0)
            {
                divAttestation.Visible = false;
                divAttestationSucessmsg.Visible = true;
                string Dashboard = "<a href=\"Dashboard.aspx\">Dashboard</a>";
                lblmsg.Text = "Thank you for submitting Attestation form. Status of your Attestation Form Approval can be seen on the “" + Dashboard + "” page under 'Download / Uplaod Document' column. ";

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

    protected void btnEdit_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("fill_attestation_form.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"].ToString());
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }

    public void Binddata()
    {
        string Where = "  Where  ";
        Where += "  dbo_mdl.tbl_Attestation.Job_Id='" + objdal.Decode(Request.QueryString["id"]) + "'  and ";
        Where += "  dbo_mdl.tbl_Attestation.reg_Id='" + objdal.Decode(Request.QueryString["reg_Id"]) + "' ";
        Where += "  and  dbo_mdl.tbl_Attestation.Status='APP' and  dbo_mdl.tbl_Attestation.Del_Sts='N'   ";

        DataSet ds = obj_JobUser.GetAttestationDetailWhereClause(Where);
        if (ds.Tables[0].Rows.Count > 0)
        {
            //Applicant_Id

            string photo = "";
            string query = "  select top 1 signature_name,photo_name from dbo_mdl.tbl_photo_and_signature where reg_id='" + ds.Tables[0].Rows[0]["reg_Id"].ToString() + "'";
            DataSet dsphoto = objdal.ExecDataSet(query);
            if (!string.IsNullOrEmpty(dsphoto.Tables[0].Rows[0]["photo_name"].ToString()))
            {
                photo = dsphoto.Tables[0].Rows[0]["photo_name"].ToString();
                string photo_name = Server.MapPath("~/MDLJobPortal/writereaddata/Photo/" + dsphoto.Tables[0].Rows[0]["photo_name"].ToString());
                if (File.Exists(photo_name))
                {
                    img_photo.Src = "~/MDLJobPortal/writereaddata/Photo/" + dsphoto.Tables[0].Rows[0]["photo_name"].ToString();
                }
                else
                {
                    img_photo.Src = "~/MDLJobPortal/writereaddata/Photo/no_photo_icon_big.gif";
                }
            }
            else
            {
                img_photo.Src = "~/MDLJobPortal/writereaddata/Photo/no_photo_icon_big.gif";
            }

            if (!string.IsNullOrEmpty(dsphoto.Tables[0].Rows[0]["signature_name"].ToString()))
            {
                photo = dsphoto.Tables[0].Rows[0]["signature_name"].ToString();
                string photo_name = Server.MapPath("~/MDLJobPortal/writereaddata/Signature/" + dsphoto.Tables[0].Rows[0]["signature_name"].ToString());
                if (File.Exists(photo_name))
                {
                    img_signature.Src = "~/MDLJobPortal/writereaddata/Signature/" + dsphoto.Tables[0].Rows[0]["signature_name"].ToString();
                }
                else
                {
                    img_signature.Src = "~/MDLJobPortal/writereaddata/Signature/no_photo_icon_big.gif";
                }
            }
            else
            {
                img_signature.Src = "~/MDLJobPortal/writereaddata/Signature/no_photo_icon_big.gif";
            }

            #region Attestation Addn
            StringBuilder strAttestationAddn = new StringBuilder();
            string where = " where ApplicantId=" + ds.Tables[0].Rows[0]["Applicant_Id"].ToString() + " and Status='App' and Del_sts='N'   ";
            DataSet dsAttestationAddn = obj_JobUser.GetAttestationAddnAddressAttn(where);
            if (dsAttestationAddn.Tables[0].Rows.Count > 0)
            {

                for (int i = 0; i < dsAttestationAddn.Tables[0].Rows.Count; i++)
                {
                    strAttestationAddn.Append(" <tr>");
                    strAttestationAddn.Append(" <td width=\"102\" valign=\"top\" height=\"50\" style=\"border: 1px solid #000; border-top: none;\"><label style=\"margin-left:7px;\">" + dsAttestationAddn.Tables[0].Rows[i]["FromDate"].ToString() + "</label></td>");
                    strAttestationAddn.Append(" <td width=\"101\" valign=\"top\" height=\"50\" style=\"border: 1px solid #000; border-top: none; border-left: none;\"><label style=\"margin-left:7px;\">" + dsAttestationAddn.Tables[0].Rows[i]["ToDate"].ToString() + "</label></td>");
                    strAttestationAddn.Append("<td width=\"291\" valign=\"top\" height=\"50\" style=\"border: 1px solid #000; border-top: none; border-left: none;\"><label style=\"margin-left:7px;\">" + dsAttestationAddn.Tables[0].Rows[i]["ResidentialAddress"].ToString() + "</label></td>");
                    strAttestationAddn.Append("<td width=\"291\" valign=\"top\" height=\"50\" style=\"border: 1px solid #000; border-top: none; border-left: none;\"><label style=\"margin-left:7px;\">" + dsAttestationAddn.Tables[0].Rows[i]["DistinctHeadquarters"].ToString() + "</label></td>");
                    strAttestationAddn.Append(" </tr>");
                }
            }
            else
            {
                strAttestationAddn.Append(" <tr>");
                strAttestationAddn.Append(" <td colspan=\"4\" width=\"102\" col valign=\"top\" height=\"50\" style=\"border: 1px solid #000; border-top: none;\"><label style=\"margin: 2% 0% 2% 39%;\"> Information not available</label></td>");
                strAttestationAddn.Append(" </tr>");
            }

            lblAttestationAddnAddress.Text = strAttestationAddn.ToString();
            #endregion

            #region EduQualificationAttn

            StringBuilder strEduQualificationAttn = new StringBuilder();
            string whererEduQualificationAttn = " where ApplicantId=" + ds.Tables[0].Rows[0]["Applicant_Id"].ToString() + " and Status='App' and Del_sts='N'";
            DataSet dsrEduQualificationAttn = obj_JobUser.GetEducationalQualificationAttn(whererEduQualificationAttn);

            if (dsrEduQualificationAttn.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dsrEduQualificationAttn.Tables[0].Rows.Count; i++)
                {
                    strEduQualificationAttn.Append("<tr>");
                    strEduQualificationAttn.Append(" <td width=\"216\" valign=\"top\" height=\"60\" style=\"border: 1px solid #000; border-top: none;\"><label style=\"margin-left:7px;\">" + dsrEduQualificationAttn.Tables[0].Rows[i]["SchoolNameFullAddress"].ToString() + "</label></td>");
                    strEduQualificationAttn.Append(" <td width=\"120\" valign=\"top\" height=\"60\" style=\"border: 1px solid #000; border-top: none; border-left: none;\"><label style=\"margin-left:7px;\">" + dsrEduQualificationAttn.Tables[0].Rows[i]["EnteringDate"].ToString() + "</label></td>");
                    strEduQualificationAttn.Append(" <td width=\"78\" valign=\"top\" height=\"60\" style=\"border: 1px solid #000; border-top: none; border-left: none;\"><label style=\"margin-left:7px;\">" + dsrEduQualificationAttn.Tables[0].Rows[i]["LeavingDate"].ToString() + "</label></td>");
                    strEduQualificationAttn.Append(" <td width=\"225\" valign=\"top\" height=\"60\" style=\"border: 1px solid #000; border-top: none; border-left: none;\"><label style=\"margin-left:7px;\">" + dsrEduQualificationAttn.Tables[0].Rows[i]["ExaminationPassedAppearing"].ToString() + "</label></td>");
                    strEduQualificationAttn.Append("</tr>");
                }
            }
            else
            {
                strEduQualificationAttn.Append(" <tr>");
                strEduQualificationAttn.Append(" <td colspan=\"4\" width=\"102\" col valign=\"top\" height=\"50\" style=\"border: 1px solid #000; border-top: none;\"><label style=\"margin: 2% 0% 2% 39%;\"> Information not available</label></td>");
                strEduQualificationAttn.Append(" </tr>");
            }

            lblEduQualificationAttn.Text = strEduQualificationAttn.ToString();
            #endregion

            #region Edu Qualification Attn

            StringBuilder strEmploymentDetailsAttn = new StringBuilder();
            string whererEmploymentDetailsAttn = " where ApplicantId=" + ds.Tables[0].Rows[0]["Applicant_Id"].ToString() + " and Status='App' and Del_sts='N'";
            DataSet dsEmploymentDetailsAttn = obj_JobUser.GetEmploymentDetailsAttn(whererEduQualificationAttn);

            if (dsEmploymentDetailsAttn.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < dsEmploymentDetailsAttn.Tables[0].Rows.Count; i++)
                {
                    strEmploymentDetailsAttn.Append("<tr>");
                    strEmploymentDetailsAttn.Append(" <td width=\"85\" valign=\"top\" style=\"border: 1px solid #000; border-top: none;\"><label style=\"margin-left:7px;\">" + dsEmploymentDetailsAttn.Tables[0].Rows[i]["EmpFrom"].ToString() + "</label></td>");
                    strEmploymentDetailsAttn.Append("  <td width=\"84\" valign=\"top\" style=\"border: 1px solid #000; border-top: none; border-left: none;\"><label style=\"margin-left:7px;\">" + dsEmploymentDetailsAttn.Tables[0].Rows[i]["EmpTo"].ToString() + "</label></td>");
                    strEmploymentDetailsAttn.Append("  <td width=\"135\" valign=\"top\" style=\"border: 1px solid #000; border-top: none; border-left: none;\"><label style=\"margin-left:7px;\">" + dsEmploymentDetailsAttn.Tables[0].Rows[i]["PostEmpCategory"].ToString() + "</label></td>");
                    strEmploymentDetailsAttn.Append("  <td width=\"162\" valign=\"top\" style=\"border: 1px solid #000; border-top: none; border-left: none;\"><label style=\"margin-left:7px;\">" + dsEmploymentDetailsAttn.Tables[0].Rows[i]["EmpNameAddress"].ToString() + "</label></td>");
                    strEmploymentDetailsAttn.Append("  <td width=\"144\" valign=\"top\" style=\"border: 1px solid #000; border-top: none; border-left: none;\"><label style=\"margin-left:7px;\">" + dsEmploymentDetailsAttn.Tables[0].Rows[i]["EmpReasonLeaving"].ToString() + "</label></td>");
                    strEmploymentDetailsAttn.Append("</tr>");
                }
            }
            else
            {
                strEmploymentDetailsAttn.Append(" <tr>");
                strEmploymentDetailsAttn.Append(" <td colspan=\"5\" width=\"102\" col valign=\"top\" height=\"50\" style=\"border: 1px solid #000; border-top: none;\"><label style=\"margin: 2% 0% 2% 39%;\"> Information not available</label></td>");
                strEmploymentDetailsAttn.Append(" </tr>");
            }

            lblEmploymentDetailsAttn.Text = strEmploymentDetailsAttn.ToString();
            #endregion

            //hfAttn_Id.Value = ds.Tables[0].Rows[0]["Attn_Id"].ToString();
            //lblName.InnerHtml = ds.Tables[0].Rows[0]["Name"].ToString();
            string[] name = ds.Tables[0].Rows[0]["Name"].ToString().Split(' ');
            string fullname = name[2] + " " + name[0] + " " + name[1];
            lblName.InnerHtml = fullname.ToString();
            lblPresentResidentialAddress.InnerHtml = ds.Tables[0].Rows[0]["PresentResidentialAddress"].ToString();
            lblPoliceStationNearestAddress.InnerHtml = ds.Tables[0].Rows[0]["PoliceStationNearestAddress"].ToString();
            lblAuthorityCompleteAddress.InnerHtml = ds.Tables[0].Rows[0]["AuthorityCompleteAddress"].ToString();
            lblHomeAddress.InnerHtml = ds.Tables[0].Rows[0]["HomeAddress"].ToString();
            lblROPakAddress.InnerHtml = ds.Tables[0].Rows[0]["ROPakAddress"].ToString();

            lblFName.InnerHtml = ds.Tables[0].Rows[0]["FName"].ToString();
            lblFBirthPlace.InnerHtml = ds.Tables[0].Rows[0]["FBirthPlace"].ToString();
            lblFOccupation.InnerHtml = ds.Tables[0].Rows[0]["FOccupation"].ToString();
            lblFPostalAddress.InnerHtml = ds.Tables[0].Rows[0]["FPostalAddress"].ToString();
            lblFHomeAddress.InnerHtml = ds.Tables[0].Rows[0]["FHomeAddress"].ToString();

            lblMName.InnerHtml = ds.Tables[0].Rows[0]["MName"].ToString();
            lblMBirthPlace.InnerHtml = ds.Tables[0].Rows[0]["MBirthPlace"].ToString();
            lblMOccupation.InnerHtml = ds.Tables[0].Rows[0]["MOccupation"].ToString();
            lblMPostalAddress.InnerHtml = ds.Tables[0].Rows[0]["MPostalAddress"].ToString();
            lblMHomeAddress.InnerHtml = ds.Tables[0].Rows[0]["MHomeAddress"].ToString();

            lblWHName.InnerHtml = ds.Tables[0].Rows[0]["WHName"].ToString();
            lblWHSBirthPlace.InnerHtml = ds.Tables[0].Rows[0]["WHSBirthPlace"].ToString();
            lblWHSOccupation.InnerHtml = ds.Tables[0].Rows[0]["WHSOccupation"].ToString();
            lblWHSPostalAddress.InnerHtml = ds.Tables[0].Rows[0]["WHSPostalAddress"].ToString();
            lblWHSHomeAddress.InnerHtml = ds.Tables[0].Rows[0]["WHSHomeAddress"].ToString();

            lblBName.InnerHtml = ds.Tables[0].Rows[0]["BName"].ToString();
            lblBBirthPlace.InnerHtml = ds.Tables[0].Rows[0]["BBirthPlace"].ToString();
            lblBOccupation.InnerHtml = ds.Tables[0].Rows[0]["BOccupation"].ToString();
            lblBPostalAddress.InnerHtml = ds.Tables[0].Rows[0]["BPostalAddress"].ToString();
            lblBHomeAddress.InnerHtml = ds.Tables[0].Rows[0]["BHomeAddress"].ToString();

            lblSName.InnerHtml = ds.Tables[0].Rows[0]["SName"].ToString();
            lblSBirthPlace.InnerHtml = ds.Tables[0].Rows[0]["SBirthPlace"].ToString();
            lblSOccupation.InnerHtml = ds.Tables[0].Rows[0]["SOccupation"].ToString();
            lblSPostalAddress.InnerHtml = ds.Tables[0].Rows[0]["SPostalAddress"].ToString();
            lblSHomeAddress.InnerHtml = ds.Tables[0].Rows[0]["SHomeAddress"].ToString();

            lblForeignChildName1.InnerHtml = ds.Tables[0].Rows[0]["ForeignChildName1"].ToString();
            lblForeignChildNationality1.InnerHtml = ds.Tables[0].Rows[0]["ForeignChildNationality1"].ToString();
            lblForeignChildBirthPlace1.InnerHtml = ds.Tables[0].Rows[0]["ForeignChildBirthPlace1"].ToString();
            lblForeignChildCountryStuding1.InnerHtml = ds.Tables[0].Rows[0]["ForeignChildCountryStuding1"].ToString();
            lblForeignChildStudingCountryDate1.InnerHtml = ds.Tables[0].Rows[0]["ForeignChildStudingCountryDate1"].ToString();

            lblForeignChildName2.InnerHtml = ds.Tables[0].Rows[0]["ForeignChildName2"].ToString();
            lblForeignChildNationality2.InnerHtml = ds.Tables[0].Rows[0]["ForeignChildNationality2"].ToString();
            lblForeignChildBirthPlace2.InnerHtml = ds.Tables[0].Rows[0]["ForeignChildBirthPlace2"].ToString();
            lblForeignChildCountryStuding2.InnerHtml = ds.Tables[0].Rows[0]["ForeignChildCountryStuding2"].ToString();
            lblForeignChildStudingCountryDate2.InnerHtml = ds.Tables[0].Rows[0]["ForeignChildStudingCountryDate2"].ToString();

            lblNationality.InnerHtml = ds.Tables[0].Rows[0]["Nationality"].ToString();
            lblDOB.InnerHtml = ds.Tables[0].Rows[0]["DOB"].ToString();
            lblPresentAge.InnerHtml = ds.Tables[0].Rows[0]["PresentAge"].ToString();
            lblAgeAtMatriculation.InnerHtml = ds.Tables[0].Rows[0]["AgeAtMatriculation"].ToString();
            lblPlaceofBirth.InnerHtml = ds.Tables[0].Rows[0]["PlaceofBirth"].ToString();

            lblDistrictStateToBelong.InnerHtml = ds.Tables[0].Rows[0]["DistrictStateToBelong"].ToString();
            lblDistrictStateToOriginallyBelong.InnerHtml = ds.Tables[0].Rows[0]["DistrictStateToOriginallyBelong"].ToString();
            lblReligion.InnerHtml = ds.Tables[0].Rows[0]["Religion"].ToString();
            lblIsMemberOfScheduleCaste.InnerHtml = ds.Tables[0].Rows[0]["IsMemberOfScheduleCaste"].ToString();
            lblResponsiblePerson1.InnerHtml = ds.Tables[0].Rows[0]["ResponsiblePerson1"].ToString();
            lblResponsiblePerson2.InnerHtml = ds.Tables[0].Rows[0]["ResponsiblePerson2"].ToString();

            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Filename_castecert"].ToString()))
            {
                string imgUrl = "~/MDLJobPortal/writereaddata/Documents/" + ds.Tables[0].Rows[0]["Filename_castecert"].ToString();
                a_caste.Visible = true;
                a_caste.HRef = imgUrl;                
            }
            else
            {
                a_caste.Visible = false;
                lbl_caste.Visible = true;
                lbl_caste.Text = "NA";
            }
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Case_details"].ToString()))
            {
                txtcasedetails.Text = ds.Tables[0].Rows[0]["Case_details"].ToString();
            }
            else
            {
                txtcasedetails.Text = "NA";
            }

            if (ds.Tables[0].Rows[0]["ArrestedSts"].ToString()=="Y")
            {
                lblArrestedSts.InnerHtml = " है <br/>Yes";
            }
            else
            {
                lblArrestedSts.InnerHtml = " नहीं <br/>No";
            }

            if (ds.Tables[0].Rows[0]["ProsecutedSts"].ToString() == "Y")
            {
                lblProsecutedSts.InnerHtml = " है <br/>Yes";
            }
            else
            {
                lblProsecutedSts.InnerHtml = " नहीं <br/>No";
            }

            if (ds.Tables[0].Rows[0]["DetentionSts"].ToString() == "Y")
            {
                lblDetentionSts.InnerHtml = " है <br/>Yes";
            }
            else
            {
                lblDetentionSts.InnerHtml = " नहीं <br/>No";
            }

            if (ds.Tables[0].Rows[0]["BoundDownSts"].ToString() == "Y")
            {
                lblBoundDownSts.InnerHtml = " है <br/>Yes";
            }
            else
            {
                lblBoundDownSts.InnerHtml = " नहीं <br/>No";
            }
            if (ds.Tables[0].Rows[0]["FinedByCourtSts"].ToString() == "Y")
            {
                lblFinedByCourtSts.InnerHtml = " है <br/>Yes";
            }
            else
            {
                lblFinedByCourtSts.InnerHtml = " नहीं <br/>No";
            }
            if (ds.Tables[0].Rows[0]["ConvictedCourtOfLawSts"].ToString() == "Y")
            {
                lblConvictedCourtOfLawSts.InnerHtml = " है <br/>Yes";
            }
            else
            {
                lblConvictedCourtOfLawSts.InnerHtml = " नहीं <br/>No";
            }
            if (ds.Tables[0].Rows[0]["DebarredRusticatedSts"].ToString() == "Y")
            {
                lblDebarredRusticatedSts.InnerHtml = " है <br/>Yes";
            }
            else
            {
                lblDebarredRusticatedSts.InnerHtml = " नहीं <br/>No";
            }

            if (ds.Tables[0].Rows[0]["DebarredPublicServiceSts"].ToString() == "Y")
            {
                lblDebarredPublicServiceSts.InnerHtml = " है <br/>Yes";
            }
            else
            {
                lblDebarredPublicServiceSts.InnerHtml = " नहीं <br/>No";
            }

            if (ds.Tables[0].Rows[0]["CasePendingCourtSts"].ToString() == "Y")
            {
                lblCasePendingCourtSts.InnerHtml = " है <br/>Yes";
            }
            else
            {
                lblCasePendingCourtSts.InnerHtml = " नहीं <br/>No";
            }
            if (ds.Tables[0].Rows[0]["CasePendingAgainstUniversitySts"].ToString() == "Y")
            {
                lblCasePendingAgainstUniversitySts.InnerHtml = " है <br/>Yes";
            }
            else
            {
                lblCasePendingAgainstUniversitySts.InnerHtml = " नहीं <br/>No";
            }
            if (ds.Tables[0].Rows[0]["DischargeTrainingInstitutionSts"].ToString() == "Y")
            {
                lblDischargeTrainingInstitutionSts.InnerHtml = " है <br/>Yes";
            }
            else
            {
                lblDischargeTrainingInstitutionSts.InnerHtml = " नहीं <br/>No";
            }
            lbldate.InnerText = ds.Tables[0].Rows[0]["AddedOn"].ToString();
            lblplace.InnerText = ds.Tables[0].Rows[0]["City"].ToString();
        }

    }
}