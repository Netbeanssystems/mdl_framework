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
public partial class MDLJobPortal_PEME_Preview : JobPortalUserSession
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
                if (Request.QueryString["id"] != null && Request.QueryString["reg_id"] != null)
                {
                    string WherePEME = "  Where  ";
                    WherePEME += "  dbo_mdl.tbl_Job_Applicants.Id='" + objdal.Decode(Request.QueryString["id"]) + "'  and ";
                    WherePEME += "  dbo_mdl.tbl_Job_Applicants.reg_Id='" + objdal.Decode(Request.QueryString["reg_Id"]) + "' ";
                    DataSet dsPEME = obj_JobUser.GetPEMEDetailsWhere(WherePEME);
                    if (dsPEME.Tables[0].Rows.Count > 0)
                    {
                        lblPEME_Doc_Verify_date.InnerText = dsPEME.Tables[0].Rows[0]["PEME_Date"].ToString();
                        if (dsPEME.Tables[0].Rows[0]["PEME_upload_u_sts"].ToString()=="Y")
                        {
                            Response.Redirect("Dashboard.aspx",false);
                            return;
                        }

                        string photo = "", signature="";
                        string query = "  select top 1 signature_name,photo_name from dbo_mdl.tbl_photo_and_signature where reg_id='" + objdal.Decode(Request.QueryString["reg_Id"]) + "'";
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
                            signature = dsphoto.Tables[0].Rows[0]["signature_name"].ToString();
                            string signature_name = Server.MapPath("~/MDLJobPortal/writereaddata/Signature/" + dsphoto.Tables[0].Rows[0]["signature_name"].ToString());
                            if (File.Exists(signature_name))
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


                        #region Section 1
                        lblAdvertisement_no.InnerHtml = dsPEME.Tables[0].Rows[0]["Advertisement_no"].ToString();
                        lblJob_title.InnerHtml = dsPEME.Tables[0].Rows[0]["Job_title"].ToString();
                        lblJob_reg_No.InnerHtml = dsPEME.Tables[0].Rows[0]["Job_reg_No"].ToString();
                        lblJob_reg_No.InnerHtml = dsPEME.Tables[0].Rows[0]["Job_reg_No"].ToString();
                        string FullName = "";
                        if (!string.IsNullOrEmpty(dsPEME.Tables[0].Rows[0]["salutation"].ToString()))
                        {
                            FullName += dsPEME.Tables[0].Rows[0]["salutation"].ToString();
                        }
                        if (!string.IsNullOrEmpty(dsPEME.Tables[0].Rows[0]["first_name"].ToString()))
                        {
                            FullName += " " + dsPEME.Tables[0].Rows[0]["first_name"].ToString();
                        }
                        if (!string.IsNullOrEmpty(dsPEME.Tables[0].Rows[0]["middle_name"].ToString()))
                        {
                            FullName += " " + dsPEME.Tables[0].Rows[0]["middle_name"].ToString().Trim();
                        }
                        if (!string.IsNullOrEmpty(dsPEME.Tables[0].Rows[0]["last_name"].ToString()))
                        {
                            FullName += " " + dsPEME.Tables[0].Rows[0]["last_name"].ToString().Trim();
                        }
                        lblCandidatename.InnerHtml= lblFullName.InnerHtml = FullName;
                        string fathername = dsPEME.Tables[0].Rows[0]["Father_salutation"].ToString() + " " + dsPEME.Tables[0].Rows[0]["Father_First_Name"].ToString() + " " + dsPEME.Tables[0].Rows[0]["Father_Middle_Name"].ToString() + " " + dsPEME.Tables[0].Rows[0]["Father_Last_Name"].ToString();
                        string husband_name = dsPEME.Tables[0].Rows[0]["Husband_Salutation"].ToString() + " " + dsPEME.Tables[0].Rows[0]["Husband_First_Name"].ToString() + " " + dsPEME.Tables[0].Rows[0]["Husband_Middle_Name"].ToString() + " " + dsPEME.Tables[0].Rows[0]["Husband_Last_Name"].ToString();
                        if (dsPEME.Tables[0].Rows[0]["Marital_Status"].ToString().Trim() == "Married" && dsPEME.Tables[0].Rows[0]["gender"].ToString().Trim() == "Female")
                        {
                            lbl_fh_name.InnerHtml = fathername + " / " + husband_name;
                        }
                        else
                        {
                            lbl_fh_name.InnerHtml = fathername + " / - ";
                        }
                        #region Corespondance address

                        string address = "";
                        address += dsPEME.Tables[0].Rows[0]["Line1"].ToString();
                        address += " "+dsPEME.Tables[0].Rows[0]["Line2"].ToString();
                        address += " " + dsPEME.Tables[0].Rows[0]["Line3"].ToString();
                        address += ",<br/> City :" + dsPEME.Tables[0].Rows[0]["City"].ToString();
                        address += ",<br/> State : " + dsPEME.Tables[0].Rows[0]["State"].ToString();
                        address += ", Pin Code : " + dsPEME.Tables[0].Rows[0]["Pin_Code"].ToString();
                        lbl_address1.InnerHtml = address;
                        #endregion

                        if (!string.IsNullOrEmpty(dsPEME.Tables[0].Rows[0]["date_of_birth"].ToString()))
                        {
                            string date_of_birth = (dsPEME.Tables[0].Rows[0]["date_of_birth"]).ToString();
                            string[] dob = date_of_birth.Select(c => c.ToString()).ToArray();
                            lbl_dob1.InnerHtml = dob[0];
                            lbl_dob2.InnerHtml = dob[1];
                            lbl_dob3.InnerHtml = dob[3];
                            lbl_dob4.InnerHtml = dob[4];
                            lbl_dob5.InnerHtml = dob[6];
                            lbl_dob6.InnerHtml = dob[7];
                            lbl_dob7.InnerHtml = dob[8];
                            lbl_dob8.InnerHtml = dob[9];
                        }
                        else
                        {
                            lbl_dob1.InnerHtml = "-";
                            lbl_dob2.InnerHtml = "-";
                            lbl_dob3.InnerHtml = "-";
                            lbl_dob4.InnerHtml = "-";
                            lbl_dob5.InnerHtml = "-";
                            lbl_dob6.InnerHtml = "-";
                            lbl_dob7.InnerHtml = "-";
                            lbl_dob8.InnerHtml = "-";
                        }

                        if (dsPEME.Tables[0].Rows[0]["gender"].ToString().Trim() == "Male")
                        {
                            lblGender.InnerHtml = "पुरुष-Male";
                        }
                        else
                        {
                            lblGender.InnerHtml = "स्त्री-Female";
                        }

                        lblPhotoIdentityVerifiedSts.InnerText = dsPEME.Tables[0].Rows[0]["PhotoIdentityVerifiedSts"].ToString();

                        
                        #endregion

                        #region Section 2

                        if (dsPEME.Tables[0].Rows[0]["FrequentHeadachesSts"].ToString()=="Y")
                        {
                            imgFrequentHeadachesStsY.Visible = true;
                        }
                        else
                        {
                            imgFrequentHeadachesStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["AnydefectsInVisionSts"].ToString() == "Y")
                        {
                            imgAnydefectsInVisionStsY.Visible = true;
                        }
                        else
                        {
                            imgAnydefectsInVisionStsN.Visible = true;
                        }

                        if (dsPEME.Tables[0].Rows[0]["HighBloodPressureSts"].ToString() == "Y")
                        {
                            imgHighBloodPressureStsY.Visible = true;
                        }
                        else
                        {
                            imgHighBloodPressureStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["HeartDiseasesSts"].ToString() == "Y")
                        {
                            imgHeartDiseasesStsY.Visible = true;
                        }
                        else
                        {
                            imgHeartDiseasesStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["ChestPainSts"].ToString() == "Y")
                        {
                            imgChestPainStsY.Visible = true;
                        }
                        else
                        {
                            imgChestPainStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["AsthmaSts"].ToString() == "Y")
                        {
                            imgAsthmaStsY.Visible = true;
                        }
                        else
                        {
                            imgAsthmaStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["JointPainsSts"].ToString() == "Y")
                        {
                            imgJointPainsStsY.Visible = true;
                        }
                        else
                        {
                            imgJointPainsStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["HerniaSts"].ToString() == "Y")
                        {
                            imgHerniaStsY.Visible = true;
                        }
                        else
                        {
                            imgHerniaStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["EarInfectionsSts"].ToString() == "Y")
                        {
                            imgEarInfectionsStsY.Visible = true;
                        }
                        else
                        {
                            imgEarInfectionsStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["TyphoidSts"].ToString() == "Y")
                        {
                            imgTyphoidStsY.Visible = true;
                        }
                        else
                        {
                            imgTyphoidStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["DiabetesSts"].ToString() == "Y")
                        {
                            imgDiabetesStsY.Visible = true;
                        }
                        else
                        {
                            imgDiabetesStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["UrinarySts"].ToString() == "Y")
                        {
                            imgUrinaryStsY.Visible = true;
                        }
                        else
                        {
                            imgUrinaryStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["FitsSts"].ToString() == "Y")
                        {
                            imgFitsStsY.Visible = true;
                        }
                        else
                        {
                            imgFitsStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["ChronicNeckPainSts"].ToString() == "Y")
                        {
                            imgChronicNeckPainStsY.Visible = true;
                        }
                        else
                        {
                            imgChronicNeckPainStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["PepticUlcerSts"].ToString() == "Y")
                        {
                            imgPepticUlcerStsY.Visible = true;
                        }
                        else
                        {
                            imgPepticUlcerStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["VenerealDiseaseSts"].ToString() == "Y")
                        {
                            imgVenerealDiseaseStsY.Visible = true;
                        }
                        else
                        {
                            imgVenerealDiseaseStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["PastAccidentsSts"].ToString() == "Y")
                        {
                            imgPastAccidentsStsY.Visible = true;
                        }
                        else
                        {
                            imgPastAccidentsStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["PastOperationsSts"].ToString() == "Y")
                        {
                            imgPastOperationsStsY.Visible = true;
                        }
                        else
                        {
                            imgPastOperationsStsN.Visible = true;
                        }

                        if (dsPEME.Tables[0].Rows[0]["PsychologicalSts"].ToString() == "Y")
                        {
                            imgPsychologicalStsY.Visible = true;
                        }
                        else
                        {
                            imgPsychologicalStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["SkinDiseaseSts"].ToString() == "Y")
                        {
                            imgSkinDiseaseStsY.Visible = true;
                        }
                        else
                        {
                            imgSkinDiseaseStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["KidneyStonesSts"].ToString() == "Y")
                        {
                            imgKidneyStonesStsY.Visible = true;
                        }
                        else
                        {
                            imgKidneyStonesStsN.Visible = true;
                        }
                        if (dsPEME.Tables[0].Rows[0]["LiverDiseaseSts"].ToString() == "Y")
                        {
                            imgLiverDiseaseStsY.Visible = true;
                        }
                        else
                        {
                            imgLiverDiseaseStsN.Visible = true;
                        }
                        #endregion

                        #region  Section 3
                        lblRemarksAddnInformation.InnerText = dsPEME.Tables[0].Rows[0]["RemarksAddnInformation"].ToString();
                        lblFamilyHistory.InnerText = dsPEME.Tables[0].Rows[0]["FamilyHistory"].ToString();
                        #endregion

                        lblDate.InnerText = DateTime.Now.ToString("dd/MM/yyyy");      
                    }
                }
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
            string s_query = " update [dbo_mdl].[tbl_Job_Applicants] set PEME_upload_u_sts='Y' , PEME_upload_u_date=getdate() where Id=" + objdal.Decode(Request.QueryString["id"]) + "  and reg_id=" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "";
            int i = objdal.ExecNonQuery(s_query);
            if (i > 0)
            {
                divPEME.Visible = false;
                divPEMESucessmsg.Visible = true;
                string Dashboard = "<a href=\"Dashboard.aspx\">Dashboard</a>";
                lblmsg.Text = "Thank you for submitting PEME form. Status of your PEME Approval can be seen on the “" + Dashboard + "” page under 'Download / Uplaod Document' column. ";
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
            Response.Redirect("fill_peme_form.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"].ToString());
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }

    }
}
