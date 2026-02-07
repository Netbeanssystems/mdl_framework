using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MDLJobPortal_JoiningFormStep2 : JobPortalUserSession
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

    public void Binddata()
    {
        try
        {
            string photo = "";
            string query = "  select [dbo_mdl].[fn_GetPhoto_Name]('" + Session["reg_id"].ToString() + "') as photo_name ";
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

            string whereClause = " where Joining_Id=" + objdal.Decode(Request.QueryString["JId"].ToString()) + " and Del_sts='N' and Status='APP' and Biodata_submit_sts='Y' ";
            DataSet ds = obj_JobUser.GetJoining_FormDetailWhereClause(whereClause);
            if (ds.Tables[0].Rows.Count > 0)
            {
                hfJobId.Value = ds.Tables[0].Rows[0]["Job_Id"].ToString();
                txtPresent.Text = ds.Tables[0].Rows[0]["Present_scale"].ToString();
                txtBasic.Text = ds.Tables[0].Rows[0]["Basic_pay"].ToString();
                txtNationality.Text = ds.Tables[0].Rows[0]["Nationality"].ToString();
                txtStateofDomicile.Text = ds.Tables[0].Rows[0]["Domicile_State"].ToString();
                txtReligion.Text = ds.Tables[0].Rows[0]["Religion"].ToString();
                txtCategory.Text = ds.Tables[0].Rows[0]["Category"].ToString();

                if (ds.Tables[0].Rows[0]["PWD"].ToString() == "OH")
                {
                    chkOH.Checked = true;
                }
                else if (ds.Tables[0].Rows[0]["PWD"].ToString() == "VH")
                {
                    chkVH.Checked = true;
                }
                else if (ds.Tables[0].Rows[0]["PWD"].ToString() == "HH")
                {
                    chkHH.Checked = true;
                }

                if (ds.Tables[0].Rows[0]["ExServiceman"].ToString() == "Y")
                {
                    chkExServiceman.Checked = true;
                }

                rbtnMinority.SelectedValue = ds.Tables[0].Rows[0]["IsMinority"].ToString();
                txtIdentification.Text = ds.Tables[0].Rows[0]["Identification_Mark"].ToString();
                txtBloodGroup.Text = ds.Tables[0].Rows[0]["BloodGroup"].ToString();

                if (ds.Tables[0].Rows[0]["MaritalStatus"].ToString() == "M")
                {
                    chkMarried.Checked = true;
                }
                else if (ds.Tables[0].Rows[0]["MaritalStatus"].ToString() == "U")
                {
                    chkUnmarried.Checked = true;
                }
                else if (ds.Tables[0].Rows[0]["MaritalStatus"].ToString() == "D")
                {
                    chkDivorcee.Checked = true;
                }
                else if (ds.Tables[0].Rows[0]["MaritalStatus"].ToString() == "W")
                {
                    chkWidower.Checked = true;
                }

                txtPAddressLine1.Text = ds.Tables[0].Rows[0]["PAddressLine1"].ToString();
                txtPAddressLine2.Text = ds.Tables[0].Rows[0]["PAddressLine2"].ToString();
                txtPCity.Text = ds.Tables[0].Rows[0]["PCity"].ToString();
                txtPPinCode.Text = ds.Tables[0].Rows[0]["PPinCode"].ToString();
                txtPLandline.Text = ds.Tables[0].Rows[0]["PLandline"].ToString();
                txtPMobile.Text = ds.Tables[0].Rows[0]["PMobile"].ToString();
                txtPResidingSince.Text = ds.Tables[0].Rows[0]["PResidingSince"].ToString();
                txtLAddressLine1.Text = ds.Tables[0].Rows[0]["LAddressLine1"].ToString();
                txtLAddressLine2.Text = ds.Tables[0].Rows[0]["LAddressLine2"].ToString();
                txtLCity.Text = ds.Tables[0].Rows[0]["LCity"].ToString();
                txtLPinCode.Text = ds.Tables[0].Rows[0]["LPinCode"].ToString();
                txtLState.Text = ds.Tables[0].Rows[0]["LState"].ToString();
                txtLLandline.Text = ds.Tables[0].Rows[0]["LLandline"].ToString();
                txtLMobile.Text = ds.Tables[0].Rows[0]["LMobile"].ToString();
                txtPersonal_Email_ID.Text = ds.Tables[0].Rows[0]["Personal_Email_ID"].ToString();
                txtPersonal_Email_ID_BL.Text = ds.Tables[0].Rows[0]["Personal_Email_ID_BL"].ToString();

                txtName1.Text = ds.Tables[0].Rows[0]["Full_Name"].ToString();
                lblSalutation.Text= ds.Tables[0].Rows[0]["Salutation"].ToString();
                //char[] charArray = new char[30];

                //char[] Full_Name = ds.Tables[0].Rows[0]["Full_Name"].ToString().ToCharArray();

                //for (int i = 0; i < Full_Name.Length; i++)
                //{
                //    charArray[i] = Full_Name[i];
                //}

                #region Name

                //  txtName1.Text = charArray[0].ToString().Replace("\0", "");
                //txtName2.Text = charArray[1].ToString().Replace("\0", "");
                //txtName3.Text = charArray[2].ToString().Replace("\0", "");
                //txtName4.Text = charArray[3].ToString().Replace("\0", "");
                //txtName5.Text = charArray[4].ToString().Replace("\0", "");
                //txtName6.Text = charArray[5].ToString().Replace("\0", "");
                //txtName7.Text = charArray[6].ToString().Replace("\0", "");
                //txtName8.Text = charArray[7].ToString().Replace("\0", "");
                //txtName9.Text = charArray[8].ToString().Replace("\0", "");
                //txtName10.Text = charArray[9].ToString().Replace("\0", "");
                //txtName11.Text = charArray[10].ToString().Replace("\0", "");
                //txtName12.Text = charArray[11].ToString().Replace("\0", "");
                //txtName13.Text = charArray[12].ToString().Replace("\0", "");
                //txtName14.Text = charArray[13].ToString().Replace("\0", "");
                //txtName15.Text = charArray[14].ToString().Replace("\0", "");
                //txtName16.Text = charArray[15].ToString().Replace("\0", "");
                //txtName17.Text = charArray[16].ToString().Replace("\0", "");
                //txtName18.Text = charArray[17].ToString().Replace("\0", "");
                //txtName19.Text = charArray[18].ToString().Replace("\0", "");
                //txtName20.Text = charArray[19].ToString().Replace("\0", "");
                //txtName21.Text = charArray[20].ToString().Replace("\0", "");
                //txtName22.Text = charArray[21].ToString().Replace("\0", "");
                //txtName23.Text = charArray[22].ToString().Replace("\0", "");
                //txtName24.Text = charArray[23].ToString().Replace("\0", "");
                //txtName25.Text = charArray[24].ToString().Replace("\0", "");
                //txtName26.Text = charArray[25].ToString().Replace("\0", "");
                //txtName27.Text = charArray[26].ToString().Replace("\0", "");
                //txtName28.Text = charArray[27].ToString().Replace("\0", "");
                //txtName29.Text = charArray[28].ToString().Replace("\0", "");
                //txtName30.Text = charArray[29].ToString().Replace("\0", "");

                #endregion

                #region DOB 

                //char[] Birthdate = ds.Tables[0].Rows[0]["Birthdate"].ToString().ToCharArray();
                txtDD1.Text = ds.Tables[0].Rows[0]["Birthdate"].ToString();
                //txtDD2.Text = Birthdate[1].ToString();

                //txtDM1.Text = Birthdate[3].ToString();
                //txtDM2.Text = Birthdate[4].ToString();

                //txtDY1.Text = Birthdate[6].ToString();
                //txtDY2.Text = Birthdate[7].ToString();
                //txtDY3.Text = Birthdate[8].ToString();
                //txtDY4.Text = Birthdate[9].ToString();

                #endregion

                #region Joining Date
                //char[] date_of_Joining = ds.Tables[0].Rows[0]["date_of_Joining"].ToString().ToCharArray();

                txtJD1.Text = ds.Tables[0].Rows[0]["date_of_Joining"].ToString();
                
                //txtJD1.Text = date_of_Joining[0].ToString();
                //txtJD2.Text = date_of_Joining[1].ToString();

                //txtJM1.Text = date_of_Joining[3].ToString();
                //txtJM2.Text = date_of_Joining[4].ToString();

                //txtJY1.Text = date_of_Joining[6].ToString();
                //txtJY2.Text = date_of_Joining[7].ToString();
                //txtJY3.Text = date_of_Joining[8].ToString();
                //txtJY4.Text = date_of_Joining[9].ToString();

                #endregion

                //if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Salutation"].ToString()))
                //{
                //    ddlsalutation.SelectedValue = ds.Tables[0].Rows[0]["Salutation"].ToString();
                //}
                //else
                //{
                //    ddlsalutation.SelectedValue = "0";
                //}

            }
            else
            {
                hfJobId.Value = objdal.Decode(Request.QueryString["id"].ToString());
                object[] insertdata = new object[5];
                insertdata[0] = Session["reg_id"].ToString();
                insertdata[1] = objdal.Decode(Request.QueryString["id"].ToString()); //hfJobId.Text.ToString();
                #region Bind data by_reg id and job_id
                DataSet ds_data = obj_JobUser.GetUserData_by_Regid_AND_JobId(insertdata);
                if (ds_data.Tables[0].Rows.Count > 0)
                {
                    #region Name
                    string FullName = ds_data.Tables[0].Rows[0]["first_name"].ToString();
                    if (!string.IsNullOrEmpty(ds_data.Tables[0].Rows[0]["middle_name"].ToString()))
                    {
                        FullName += " " + ds_data.Tables[0].Rows[0]["middle_name"].ToString();
                    }
                    if (!string.IsNullOrEmpty(ds_data.Tables[0].Rows[0]["last_name"].ToString()))
                    {
                        FullName += " " + ds_data.Tables[0].Rows[0]["last_name"].ToString();
                    }
                    lblSalutation.Text = ds_data.Tables[0].Rows[0]["salutation"].ToString();
                    txtName1.Text = FullName;
                    txtJD1.Text = ds_data.Tables[0].Rows[0]["Tentative_Joining_Date"].ToString(); 
                    //char[] charArray = new char[30];
                    //char[] Full_Name = FullName.ToCharArray();
                    //for (int i = 0; i < Full_Name.Length; i++)
                    //{
                    //    charArray[i] = Full_Name[i];
                    //}

                    //txtName1.Text = charArray[0].ToString().Replace("\0", "");
                    //txtName2.Text = charArray[1].ToString().Replace("\0", "");
                    //txtName3.Text = charArray[2].ToString().Replace("\0", "");
                    //txtName4.Text = charArray[3].ToString().Replace("\0", "");
                    //txtName5.Text = charArray[4].ToString().Replace("\0", "");
                    //txtName6.Text = charArray[5].ToString().Replace("\0", "");
                    //txtName7.Text = charArray[6].ToString().Replace("\0", "");
                    //txtName8.Text = charArray[7].ToString().Replace("\0", "");
                    //txtName9.Text = charArray[8].ToString().Replace("\0", "");
                    //txtName10.Text = charArray[9].ToString().Replace("\0", "");
                    //txtName11.Text = charArray[10].ToString().Replace("\0", "");
                    //txtName12.Text = charArray[11].ToString().Replace("\0", "");
                    //txtName13.Text = charArray[12].ToString().Replace("\0", "");
                    //txtName14.Text = charArray[13].ToString().Replace("\0", "");
                    //txtName15.Text = charArray[14].ToString().Replace("\0", "");
                    //txtName16.Text = charArray[15].ToString().Replace("\0", "");
                    //txtName17.Text = charArray[16].ToString().Replace("\0", "");
                    //txtName18.Text = charArray[17].ToString().Replace("\0", "");
                    //txtName19.Text = charArray[18].ToString().Replace("\0", "");
                    //txtName20.Text = charArray[19].ToString().Replace("\0", "");
                    //txtName21.Text = charArray[20].ToString().Replace("\0", "");
                    //txtName22.Text = charArray[21].ToString().Replace("\0", "");
                    //txtName23.Text = charArray[22].ToString().Replace("\0", "");
                    //txtName24.Text = charArray[23].ToString().Replace("\0", "");
                    //txtName25.Text = charArray[24].ToString().Replace("\0", "");
                    //txtName26.Text = charArray[25].ToString().Replace("\0", "");
                    //txtName27.Text = charArray[26].ToString().Replace("\0", "");
                    //txtName28.Text = charArray[27].ToString().Replace("\0", "");
                    //txtName29.Text = charArray[28].ToString().Replace("\0", "");
                    //txtName30.Text = charArray[29].ToString().Replace("\0", "");

                    //       ddlsalutation.SelectedValue = ds_data.Tables[0].Rows[0]["salutation"].ToString();

                    #endregion

                    txtNationality.Text = ds_data.Tables[0].Rows[0]["Nationality"].ToString();
                    txtReligion.Text = ds_data.Tables[0].Rows[0]["Religion"].ToString();
                    txtStateofDomicile.Text = ds_data.Tables[0].Rows[0]["State_of_Domicile"].ToString();

                    #region date_of_birth

                    txtDD1.Text = ds_data.Tables[0].Rows[0]["date_of_birth"].ToString();
                    //char[] Birthdate = ds_data.Tables[0].Rows[0]["date_of_birth"].ToString().ToCharArray();
                    //txtDD1.Text = Birthdate[0].ToString();
                    //txtDD2.Text = Birthdate[1].ToString();

                    //txtDM1.Text = Birthdate[3].ToString();
                    //txtDM2.Text = Birthdate[4].ToString();

                    //txtDY1.Text = Birthdate[6].ToString();
                    //txtDY2.Text = Birthdate[7].ToString();
                    //txtDY3.Text = Birthdate[8].ToString();
                    //txtDY4.Text = Birthdate[9].ToString();
                    #endregion

                    txtLMobile.Text= ds_data.Tables[0].Rows[0]["mobile_no"].ToString();
                    txtPersonal_Email_ID.Text= ds_data.Tables[0].Rows[0]["primary_email"].ToString();
                    txtCategory.Text = ds_data.Tables[0].Rows[0]["Category"].ToString();

                    
                    #region Disability_Type
                    if (ds_data.Tables[0].Rows[0]["Person_With_Disability"].ToString() == "Y")
                    {
                        //Disability_Type
                        if (ds_data.Tables[0].Rows[0]["Disability_Type"].ToString() == "OH")
                        {
                            chkOH.Checked = true;
                        }
                        else if (ds_data.Tables[0].Rows[0]["Disability_Type"].ToString() == "VH")
                        {
                            chkVH.Checked = true;
                        }
                        else if (ds_data.Tables[0].Rows[0]["Disability_Type"].ToString() == "HH")
                        {
                            chkHH.Checked = true;
                        }
                    }
                    #endregion

                    //ex_Servicemen_Status
                    if (ds_data.Tables[0].Rows[0]["ex_Servicemen_Status"].ToString() == "Y")
                    {
                        chkExServiceman.Checked = true;
                    }
                    //Marital_Status
                    #region Marital_Status
                    if (ds_data.Tables[0].Rows[0]["Marital_Status"].ToString() == "Married")
                    {
                        chkMarried.Checked = true;
                    }
                    else if (ds_data.Tables[0].Rows[0]["Marital_Status"].ToString() == "Unmarried")
                    {
                        chkUnmarried.Checked = true;
                    }
                    else if (ds_data.Tables[0].Rows[0]["Marital_Status"].ToString() == "Divorcee")
                    {
                        chkDivorcee.Checked = true;
                    }
                    else if (ds_data.Tables[0].Rows[0]["Marital_Status"].ToString() == "Widower")
                    {
                        chkWidower.Checked = true;
                    }

                    #endregion

                    #region Local address

                    txtLAddressLine1.Text = ds_data.Tables[0].Rows[0]["Line1"].ToString() + "," + ds_data.Tables[0].Rows[0]["Line2"].ToString();
                    txtLAddressLine2.Text = ds_data.Tables[0].Rows[0]["Line3"].ToString();
                    txtLCity.Text = ds_data.Tables[0].Rows[0]["City"].ToString();
                    txtLState.Text = ds_data.Tables[0].Rows[0]["State"].ToString();
                    txtLPinCode.Text = ds_data.Tables[0].Rows[0]["Pin_Code"].ToString();

                    #endregion
                }
                #endregion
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
            if (txtPersonal_Email_ID.Text.ToString().Trim().ToUpper()!=txtPersonal_Email_ID_BL.Text.ToString().Trim())
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert(' Email is not match.');", true);
                return;
            }

            object[] data = new object[40];
            string name = "";
            #region name
            name = txtName1.Text.ToString();
            //name += ReturnChar(txtName1.Text.ToString());
            //name += ReturnChar(txtName2.Text.ToString());
            //name += ReturnChar(txtName3.Text.ToString());
            //name += ReturnChar(txtName4.Text.ToString());
            //name += ReturnChar(txtName5.Text.ToString());
            //name += ReturnChar(txtName6.Text.ToString());
            //name += ReturnChar(txtName7.Text.ToString());
            //name += ReturnChar(txtName8.Text.ToString());
            //name += ReturnChar(txtName9.Text.ToString());
            //name += ReturnChar(txtName10.Text.ToString());
            //name += ReturnChar(txtName11.Text.ToString());
            //name += ReturnChar(txtName12.Text.ToString());
            //name += ReturnChar(txtName13.Text.ToString());
            //name += ReturnChar(txtName14.Text.ToString());
            //name += ReturnChar(txtName15.Text.ToString());
            //name += ReturnChar(txtName16.Text.ToString());
            //name += ReturnChar(txtName17.Text.ToString());
            //name += ReturnChar(txtName18.Text.ToString());
            //name += ReturnChar(txtName19.Text.ToString());
            //name += ReturnChar(txtName20.Text.ToString());
            //name += ReturnChar(txtName21.Text.ToString());
            //name += ReturnChar(txtName22.Text.ToString());
            //name += ReturnChar(txtName23.Text.ToString());
            //name += ReturnChar(txtName24.Text.ToString());
            //name += ReturnChar(txtName25.Text.ToString());
            //name += ReturnChar(txtName26.Text.ToString());
            //name += ReturnChar(txtName27.Text.ToString());
            //name += ReturnChar(txtName28.Text.ToString());
            //name += ReturnChar(txtName29.Text.ToString());
            //name += ReturnChar(txtName30.Text.ToString());

            #endregion
            
            //string JoiningDate = txtJM1.Text.ToString() + txtJM2.Text.ToString() + "/" + txtJD1.Text.ToString() + txtJD2.Text.ToString() + "/" + txtJY1.Text.ToString() + txtJY2.Text.ToString() + txtJY3.Text.ToString() + txtJY4.Text.ToString();
            //string Dob = txtDM1.Text.ToString() + txtDM2.Text.ToString() + "/" + txtDD1.Text.ToString() + txtDD2.Text.ToString() + "/" + txtDY1.Text.ToString() + txtDY2.Text.ToString() + txtDY3.Text.ToString() + txtDY4.Text.ToString();

            string JoiningDate = objdal.DateConvert(txtJD1.Text.ToString());
            string Dob = objdal.DateConvert(txtDD1.Text.ToString());
            data[0] = name;
            data[1] = txtPresent.Text.ToString();
            data[2] = txtBasic.Text.ToString();
            data[3] = JoiningDate;
            data[4] = Dob;
            data[5] = txtNationality.Text.ToString();
            data[6] = txtStateofDomicile.Text.ToString();
            data[7] = txtReligion.Text.ToString();
            data[8] = txtCategory.Text.ToString();
            if (chkOH.Checked)
            {
                data[9] = "OH";
            }
            else if (chkVH.Checked)
            {
                data[9] = "VH";
            }
            else if (chkHH.Checked)
            {
                data[9] = "HH";
            }
            else
            {
                data[9] = DBNull.Value;
            }

            if (chkExServiceman.Checked)
            {
                data[10] = "Y";
            }
            else
            {
                data[10] = "N";
            }
            data[11] = rbtnMinority.SelectedValue.ToString();
            data[12] = txtIdentification.Text.ToString();
            data[13] = txtBloodGroup.Text.ToString();
            if (chkMarried.Checked)
            {
                data[14] = "M";
            }
            else if (chkUnmarried.Checked)
            {
                data[14] = "U";
            }
            else if (chkDivorcee.Checked)
            {
                data[14] = "D";
            }
            else if (chkWidower.Checked)
            {
                data[14] = "W";
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "Information", "alert('Select Marital Status.');", true);
                return;
            }
            data[15] = txtPAddressLine1.Text.ToString();
            data[16] = txtPAddressLine2.Text.ToString();
            data[17] = txtPCity.Text.ToString();
            data[18] = txtPPinCode.Text.ToString();
            data[19] = "";//PState
            data[20] = txtPLandline.Text.ToString();
            data[21] = txtPMobile.Text.ToString();
            data[22] = txtPResidingSince.Text.ToString();
            data[23] = txtLAddressLine1.Text.ToString();
            data[24] = txtLAddressLine2.Text.ToString();
            data[25] = txtLCity.Text.ToString();
            data[26] = txtLPinCode.Text.ToString();
            data[27] = txtLState.Text.ToString();
            data[28] = txtLLandline.Text.ToString();
            data[29] = txtLMobile.Text.ToString();
            data[30] = "";//LResidingSince
            data[31] = txtPersonal_Email_ID.Text.ToString();
            data[32] = txtPersonal_Email_ID_BL.Text.ToString();
            data[33] = IpAddress();
            data[34] = objdal.Decode(Request.QueryString["JId"].ToString());
            data[35] = lblSalutation.Text.ToString();
            string succcess = obj_JobUser.Insert_Update_JoiningFormDetailsStep2(data);
            if (succcess != "0")
            {
                Response.Redirect("JoiningFormStep3.aspx?JId=" + objdal.Encode(succcess), false);
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        Response.Redirect("JoiningForm.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(hfJobId.Value.ToString()), false);
    }

    public string ReturnChar(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            name = " ";
        }
        return name;
    }
}
 