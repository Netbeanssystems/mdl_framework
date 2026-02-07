using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.IO;
using ServiceProvider;
using System.Text;
using System.Web;
using System.Globalization;

public partial class MDLJobPortal2016_ProcessingFees : JobPortalUserSession
{
    DataTable dt;

    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();
    DataTable ds = new DataTable();
    IJob_User obj_JobUser = new Job_User();

    string flagChalan = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["Login_id"] != null)
            {

            }
            else
            {
                Response.Redirect("logout.aspx", false);
                return;
            }

            if (!IsPostBack)
            {
                if (Session["reg_id"] != null)
                {
                    GetAppliedJob_byRegId();
                    //Category_relaxation();
                    //LoadData();
                }
                else
                {
                    //ScriptManager.RegisterStartupScript(this, typeof(string), "Request", "alert('Session Expired, Plase login again to continue.');", true);
                    //return;
                    Response.Redirect("Logout.aspx", false);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_Fees_Click(object sender, EventArgs e)
    {
        try
        {
            #region
            if (Session["reg_id"] != null)
            {
                if (ddlJobList.SelectedValue.ToString() != "0")
                {
                    object[] insertdata = new object[10];
                    insertdata[0] = Session["reg_id"].ToString();
                    insertdata[1] = ddlJobList.SelectedValue.ToString();

                    if (!string.IsNullOrEmpty(txtDateOfRemitance.Text.ToString()))
                    {
                        insertdata[2] = objdal.DateConvert(txtDateOfRemitance.Text.ToString());
                    }
                    else
                    {
                        insertdata[2] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(txtBankCode.Text.ToString()))
                    {
                        insertdata[3] = txtBankCode.Text.ToString();
                    }
                    else
                    {
                        insertdata[3] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(txtBankBranch.Text.ToString()))
                    {
                        insertdata[4] = txtBankBranch.Text.ToString();
                    }
                    else
                    {
                        insertdata[4] = DBNull.Value;
                    }
                    insertdata[5] = IpAddress();
                    //added by sagar
                    if (!string.IsNullOrEmpty(txtDDNo.Text.ToString()))
                    {
                        insertdata[6] = txtDDNo.Text.ToString().Trim();
                    }
                    else
                    {
                        insertdata[6] = DBNull.Value;
                    }

                    if (!string.IsNullOrEmpty(lbl_amount.Text.ToString()))
                    {
                        insertdata[7] = lbl_amount.Text.ToString();
                    }
                    else
                    {
                        insertdata[7] = DBNull.Value;
                    }
                    //end by sagar
                    //added chalan

                    insertdata[8] = InsertChalan();

                    if (flagChalan == "true")
                    {
                        return;
                    }

                    string succcess = obj_JobUser.Insert_ProcessingFees(insertdata);

                    if (succcess == "1")
                    {
                        //  Response.Redirect("ThankYou.aspx?reg_id=" + Request.QueryString["reg_id"].ToString() + "&id=" + Request.QueryString["id"], false);
                        // Response.Redirect("ThankYou.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(ddlJobList.SelectedValue.ToString()), false);
                        //Response.Redirect("ThankYou.aspx");
                        Response.Redirect("ThankYou.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(ddlJobList.SelectedValue.ToString()), false);

                    }
                    else if (succcess == "2")
                    {
                        //lbl_ErrorMsg.Visible = true;
                        //lbl_ErrorMsg.Text = "Enter Valid Journal Number";
                        //txtDDNo.Text = "";

                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Enter Valid Journal Number');", true);
                        return;
                    }

                }
            }
            #endregion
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

    private void GetAppliedJob_byRegId()
    {
        try
        {
            DataSet ds1 = obj_JobUser.GetAppliedJobCompleted_byRegId(Session["reg_id"].ToString());
            if (ds1.Tables[0].Rows.Count > 0)
            {
                ddlJobList.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in ds1.Tables[0].Rows)
                {
                    ddlJobList.Items.Add(new ListItem(dr["Job_title"].ToString(), dr["Id"].ToString()));
                }
            }
            else
            {
                lbl_ErrorMsg.Visible = true;
                lbl_ErrorMsg.Text = "No Pending processing fees";
                divProcessingFees.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void Category_relaxation()
    {
        try
        {

            //added by sagar
            //DataSet ds = obj_JobUser.GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"].ToString()));

            //end
            DataSet ds = obj_JobUser.GetjobpostdatabyId(objdal.Decode(Request.QueryString["id"].ToString()));
            DataSet ds_User = obj_JobUser.GetUserInfo_byRegId(objdal.Decode(Request.QueryString["reg_id"].ToString()));
            string[] get_post_id;
            get_post_id = (ds.Tables[0].Rows[0]["post_only_for"].ToString()).Split(',');

            #region general
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "general")
                    {
                        if (ds.Tables[0].Rows[0]["General_fees"].ToString() == null || ds.Tables[0].Rows[0]["General_fees"].ToString() == "" || ds.Tables[0].Rows[0]["General_fees"].ToString() == "0")
                        {
                            divBankDetails.Visible = false;
                        }
                        else
                        {
                            divBankDetails.Visible = true;
                            if (ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "HH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "OH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "VH")
                            {
                                lbl_amount.Text = "0";
                                Session["lbl_amount"] = "0";
                            }
                            else
                            {
                                lbl_amount.Text = ds.Tables[0].Rows[0]["General_fees"].ToString();
                                Session["lbl_amount"] = ds.Tables[0].Rows[0]["General_fees"].ToString();
                            }
                        }
                    }
                }
            }
            #endregion

            #region OBC
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "obc")
                    {
                        if (ds.Tables[0].Rows[0]["Obc_fees"].ToString() == null || ds.Tables[0].Rows[0]["Obc_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Obc_fees"].ToString() == "0")
                        {
                            divBankDetails.Visible = false;
                        }
                        else
                        {
                            divBankDetails.Visible = true;
                            if (ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "HH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "OH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "VH")
                            {
                                lbl_amount.Text = "0";
                                Session["lbl_amount"] = "0";
                            }
                            else
                            {
                                lbl_amount.Text = ds.Tables[0].Rows[0]["Obc_fees"].ToString();
                                Session["lbl_amount"] = ds.Tables[0].Rows[0]["Obc_fees"].ToString();
                            }
                        }
                    }

                }
            }
            #endregion

            #region SC
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "sc")
                    {
                        if (ds.Tables[0].Rows[0]["Sc_fees"].ToString() == null || ds.Tables[0].Rows[0]["Sc_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Sc_fees"].ToString() == "0")
                        {
                            divBankDetails.Visible = false;
                        }
                        else
                        {
                            divBankDetails.Visible = true;
                            lbl_amount.Text = ds.Tables[0].Rows[0]["Sc_fees"].ToString();
                            Session["lbl_amount"] = ds.Tables[0].Rows[0]["Sc_fees"].ToString();
                        }
                    }

                }
            }
            #endregion

            #region ST
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "st")
                    {
                        if (ds.Tables[0].Rows[0]["St_fees"].ToString() == null || ds.Tables[0].Rows[0]["St_fees"].ToString() == "" || ds.Tables[0].Rows[0]["St_fees"].ToString() == "0")
                        {
                            divBankDetails.Visible = false;
                        }
                        else
                        {
                            divBankDetails.Visible = true;
                            lbl_amount.Text = ds.Tables[0].Rows[0]["St_fees"].ToString();
                            Session["lbl_amount"] = ds.Tables[0].Rows[0]["St_fees"].ToString();
                        }
                    }

                }
            }
            #endregion

            #region Exserviceman

            if (ds_User.Tables[0].Rows[0]["ex_Servicemen"].ToString() == "Y")
            {
                if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
                {

                    for (int i = 0; i < get_post_id.Length; i++)
                    {
                        if (get_post_id[i] == "Ex-serviceman")
                        {
                            if (ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString() == null || ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString() == "0")
                            {
                                lbl_amount.Text = "";
                                divBankDetails.Visible = false;
                            }
                            else
                            {
                                divBankDetails.Visible = true;
                                lbl_amount.Text = ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString();
                                Session["lbl_amount"] = ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString();
                            }
                        }
                    }
                }
            }

            #endregion

            #region MDL Empolyee

            if (ds_User.Tables[0].Rows[0]["Is_MDL_Employee"].ToString() == "Y")
            {
                if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
                {

                    for (int i = 0; i < get_post_id.Length; i++)
                    {
                        if (get_post_id[i] == "mdl")
                        {
                            if (ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == null || ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == "0")
                            {
                                lbl_amount.Text = "";
                                divBankDetails.Visible = false;
                            }
                            else
                            {
                                divBankDetails.Visible = true;
                                lbl_amount.Text = ds.Tables[0].Rows[0]["Mdl_fees"].ToString();
                                Session["lbl_amount"] = ds.Tables[0].Rows[0]["Mdl_fees"].ToString(); ;
                            }
                        }
                    }
                }
            }
            #endregion
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void Category_relaxationUser(string ID, string RegId)
    {
        try
        {
            DataSet ds = obj_JobUser.GetjobpostdatabyId(ID);
            DataSet ds_User = obj_JobUser.GetUserInfo_byRegId(RegId);
            string[] get_post_id;
            get_post_id = (ds.Tables[0].Rows[0]["post_only_for"].ToString()).Split(',');
            hfJob_post_date.Value = ds.Tables[0].Rows[0]["Job_post_date1"].ToString();

            #region general
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "general")
                    {
                        if (ds.Tables[0].Rows[0]["General_fees"].ToString() == null || ds.Tables[0].Rows[0]["General_fees"].ToString() == "" || ds.Tables[0].Rows[0]["General_fees"].ToString() == "0")
                        {
                            divBankDetails.Visible = false;
                        }
                        else
                        {
                            divBankDetails.Visible = true;
                            if (ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "HH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "OH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "VH")
                            {
                                lbl_amount.Text = "0";
                                Session["lbl_amount"] = "0";
                            }
                            else
                            {
                                lbl_amount.Text = ds.Tables[0].Rows[0]["General_fees"].ToString();
                                Session["lbl_amount"] = ds.Tables[0].Rows[0]["General_fees"].ToString();
                            }
                        }
                    }
                }
            }
            #endregion

            #region OBC
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "obc")
                    {
                        if (ds.Tables[0].Rows[0]["Obc_fees"].ToString() == null || ds.Tables[0].Rows[0]["Obc_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Obc_fees"].ToString() == "0")
                        {
                            divBankDetails.Visible = false;
                        }
                        else
                        {
                            divBankDetails.Visible = true;
                            if (ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "HH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "OH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "VH")
                            {
                                lbl_amount.Text = "0";
                                Session["lbl_amount"] = "0";
                            }
                            else
                            {
                                lbl_amount.Text = ds.Tables[0].Rows[0]["Obc_fees"].ToString();
                                Session["lbl_amount"] = ds.Tables[0].Rows[0]["Obc_fees"].ToString();
                            }
                        }
                    }

                }
            }
            #endregion

            #region SC
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "sc")
                    {
                        if (ds.Tables[0].Rows[0]["Sc_fees"].ToString() == null || ds.Tables[0].Rows[0]["Sc_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Sc_fees"].ToString() == "0")
                        {
                            divBankDetails.Visible = false;
                        }
                        else
                        {
                            divBankDetails.Visible = true;
                            lbl_amount.Text = ds.Tables[0].Rows[0]["Sc_fees"].ToString();
                            Session["lbl_amount"] = ds.Tables[0].Rows[0]["Sc_fees"].ToString();
                        }
                    }

                }
            }
            #endregion

            #region ST
            if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
            {
                for (int i = 0; i < get_post_id.Length; i++)
                {
                    if (get_post_id[i] == "st")
                    {
                        if (ds.Tables[0].Rows[0]["St_fees"].ToString() == null || ds.Tables[0].Rows[0]["St_fees"].ToString() == "" || ds.Tables[0].Rows[0]["St_fees"].ToString() == "0")
                        {
                            divBankDetails.Visible = false;
                        }
                        else
                        {
                            divBankDetails.Visible = true;
                            lbl_amount.Text = ds.Tables[0].Rows[0]["St_fees"].ToString();
                            Session["lbl_amount"] = ds.Tables[0].Rows[0]["St_fees"].ToString();
                        }
                    }

                }
            }
            #endregion

            #region Exserviceman

            if (ds_User.Tables[0].Rows[0]["ex_Servicemen"].ToString() == "Y")
            {
                if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
                {

                    for (int i = 0; i < get_post_id.Length; i++)
                    {
                        if (get_post_id[i] == "Ex-serviceman")
                        {
                            if (ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString() == null || ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString() == "0")
                            {
                                lbl_amount.Text = "";
                                divBankDetails.Visible = false;
                            }
                            else
                            {
                                divBankDetails.Visible = true;
                                lbl_amount.Text = ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString();
                                Session["lbl_amount"] = ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString();
                            }
                        }
                    }
                }
            }

            #endregion

            #region MDL Empolyee

            if (ds_User.Tables[0].Rows[0]["Is_MDL_Employee"].ToString() == "Y")
            {
                if (ds_User.Tables[0].Rows[0]["Category"].ToString() == "General" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "OBC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "SC" || ds_User.Tables[0].Rows[0]["Category"].ToString() == "ST")
                {

                    for (int i = 0; i < get_post_id.Length; i++)
                    {
                        if (get_post_id[i] == "mdl")
                        {
                            if (ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == null || ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == "" || ds.Tables[0].Rows[0]["Mdl_fees"].ToString() == "0")
                            {
                                lbl_amount.Text = "";
                                divBankDetails.Visible = false;
                            }
                            else
                            {
                                divBankDetails.Visible = true;
                                lbl_amount.Text = ds.Tables[0].Rows[0]["Mdl_fees"].ToString();
                                Session["lbl_amount"] = ds.Tables[0].Rows[0]["Mdl_fees"].ToString(); ;
                            }
                        }
                    }
                }
            }
            #endregion
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    public string InsertChalan()
    {
        string FileName = "";
        try
        {
            if (!string.IsNullOrEmpty(fu_chalan.FileName))
            {
                string filepath = Server.MapPath("~/MDLJobPortal/writereaddata/Chalan/");
                HttpFileCollection UploadFiles = Request.Files;

                for (int i = 0; i < UploadFiles.Count; i++)
                {
                    if (UploadFiles.GetKey(i).Contains("fu_chalan"))
                    {
                        HttpPostedFile UserPostedFile = UploadFiles[i];
                        string Extension = Path.GetExtension(UserPostedFile.FileName);

                        if (Extension == ".jpg" || Extension == ".jpeg" || Extension == ".JPG" ||
                            Extension == ".JPEG" || Extension == ".PNG" || Extension == ".png" ||
                            Extension == ".BMP" || Extension == ".bmp" || Extension == ".pdf" || Extension == ".PDF")
                        {
                            if (UserPostedFile.ContentLength >= 0 && UserPostedFile.ContentLength < 700000)
                            {
                                DateTime dt = DateTime.Now;
                                string date = dt.ToString();
                                date = date.ToString().Replace("/", "");
                                date = date.ToString().Replace(":", "");
                                date = date.ToString().Replace(" ", "");
                                FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
                                UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
                                string imgUrl = "~/MDLJobPortal/writereaddata/Chalan/" + FileName.ToString();
                                //img_Photo.Visible = true;
                                //img_Photo.ImageUrl = imgUrl;
                            }
                            else
                            {
                                flagChalan = "true";
                                lbl_ErrorMsg.Visible = true;
                                lbl_ErrorMsg.Text = "Chalan Upload File Size Limit Exceeds 700 KB";
                            }
                        }
                        else
                        {
                            flagChalan = "true";
                            lbl_ErrorMsg.Visible = true;
                            lbl_ErrorMsg.Text = "Please select only jpg, jpeg, bmp, png, gif and pdf file.";
                        }

                    }
                }
            }
            else
            {
                FileName = hfchalan.Value;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FileName;
    }
    protected void ddlJobList_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (Session["reg_id"] != null)
            {
                if (ddlJobList.SelectedValue.ToString() != "0")
                {
                    string JobId = ddlJobList.SelectedValue.ToString();
                    string RegID = Session["reg_id"].ToString();
                    Category_relaxationUser(JobId, RegID);
                    txtDateOfRemitance.Text = string.Empty;
                }
                else
                {
                    txtDateOfRemitance.Text = string.Empty;
                    lbl_amount.Text = string.Empty;
                    hfJob_post_date.Value = "";
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

}