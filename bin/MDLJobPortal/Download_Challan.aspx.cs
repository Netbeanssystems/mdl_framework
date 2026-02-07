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
using System.Web.UI.HtmlControls;
using System.Linq;

public partial class MDLJobPortal2016_Download_Challan : System.Web.UI.Page
{
    DataTable dt;
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();
    DataTable ds = new DataTable();
    IJob_User obj_JobUser = new Job_User();
    string type = "";
    int lbl_Amount = 0;
    int Bank_Amoumt = 40;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {

                if (Request.QueryString["reg_id"] != null)
                {
                    lblDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
                    lblDate2.Text = DateTime.Now.ToString("dd/MM/yyyy");
                    lblDate3.Text = DateTime.Now.ToString("dd/MM/yyyy");
                    string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
                    Session["reg_id"] = reg_id;
                    Session["Job_id"] = objdal.Decode(Request.QueryString["id"]);
                    Category_relaxation();
                    Get_UserData_by_Regid_AND_JobId();
                    if (lbl_Amount.ToString() != "0")
                    {
                        int totalamount = Bank_Amoumt + lbl_Amount;

                        lblBankCharges1Tab1.Text= lblBankCharges2Tab1.Text= lblBankCharges1Tab2.Text = lblBankCharges2Tab2.Text = lblBankCharges1Tab3.Text = lblBankCharges2Tab3.Text = lblBankCharges.Text = lblBankCharges2.Text = lblBankCharges3.Text = Bank_Amoumt.ToString();
                        lblTotalPayableTab1.Text= lblTotalPayableTab2.Text = lblTotalPayableTab3.Text = lblTotalPayable.Text = lblTotalPayable2.Text = lblTotalPayable3.Text = totalamount.ToString();
                        lblApplicationFeesTab1.Text = lblApplicationFeesTab2.Text = lblApplicationFeesTab3.Text = lblApplicationFees.Text = lblApplicationFees2.Text = lblApplicationFees3.Text = lbl_Amount.ToString();
                    }
                    else
                    {
                        //lblBankCharges.Text = lblBankCharges2.Text = lblBankCharges3.Text = "NA";
                        //lblTotalPayable.Text = lblTotalPayable2.Text = lblTotalPayable3.Text = "NA";
                        //lblApplicationFees.Text = lblApplicationFees2.Text = lblApplicationFees3.Text = "NA";
                        lblBankCharges1Tab1.Text = lblBankCharges2Tab1.Text = lblBankCharges1Tab2.Text = lblBankCharges2Tab2.Text = lblBankCharges1Tab3.Text = lblBankCharges2Tab3.Text = lblBankCharges.Text = lblBankCharges2.Text = lblBankCharges3.Text = "NA";
                        lblTotalPayableTab1.Text = lblTotalPayableTab2.Text = lblTotalPayableTab3.Text = lblTotalPayable.Text = lblTotalPayable2.Text = lblTotalPayable3.Text = "NA";
                        lblApplicationFeesTab1.Text = lblApplicationFeesTab2.Text = lblApplicationFeesTab3.Text = lblApplicationFees.Text = lblApplicationFees2.Text = lblApplicationFees3.Text = "NA";
                    }
                }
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
                            //lbl_Amount = "Not Applicable";
                        }
                        else
                        {
                            //divBankDetails.Visible = true;
                            if (ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "HH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "OH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "VH")
                            {
                                lbl_Amount = 0;
                                Session["lbl_amount"] = "0";
                            }
                            else
                            {
                                lbl_Amount = Convert.ToInt32(ds.Tables[0].Rows[0]["General_fees"].ToString());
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
                            //divBankDetails.Visible = false;
                        }
                        else
                        {
                            //divBankDetails.Visible = true;
                            if (ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "HH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "OH" || ds_User.Tables[0].Rows[0]["Disability_Type"].ToString() == "VH")
                            {
                                lbl_Amount = 0;
                                Session["lbl_amount"] = "0";
                            }
                            else
                            {
                                lbl_Amount = Convert.ToInt32(ds.Tables[0].Rows[0]["Obc_fees"].ToString());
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
                            //lbl_Amount = "Not Applicable";
                            //divBankDetails.Visible = false;
                        }
                        else
                        {
                            // divBankDetails.Visible = true;
                            lbl_Amount = Convert.ToInt32(ds.Tables[0].Rows[0]["Sc_fees"].ToString());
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
                            //lbl_Amount = "Not Applicable";
                            //divBankDetails.Visible = false;
                        }
                        else
                        {
                            //divBankDetails.Visible = true;
                            lbl_Amount = Convert.ToInt32(ds.Tables[0].Rows[0]["St_fees"].ToString());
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
                                //lbl_Amount = "Not Applicable";
                                // divBankDetails.Visible = false;
                            }
                            else
                            {
                                // divBankDetails.Visible = true;
                                lbl_Amount = Convert.ToInt32(ds.Tables[0].Rows[0]["Ex_serviceman_fees"].ToString());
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
                                //lbl_amount.Text = "";
                                //lbl_Amount = "Not Applicable";
                            }
                            else
                            {
                                // divBankDetails.Visible = true;
                                lbl_Amount = Convert.ToInt32(ds.Tables[0].Rows[0]["Mdl_fees"].ToString());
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

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

    private void Get_UserData_by_Regid_AND_JobId()
    {
        try
        {

            object[] insertdata = new object[5];
            insertdata[0] = Session["reg_id"].ToString();
            insertdata[1] = Session["Job_id"].ToString();
            DataSet ds = obj_JobUser.GetUserData_by_Regid_AND_JobId(insertdata);
            if (ds.Tables[0].Rows.Count > 0)
            {
                string Full_Name = ds.Tables[0].Rows[0]["first_name"].ToString()+" "+ ds.Tables[0].Rows[0]["middle_name"].ToString()+" "+ds.Tables[0].Rows[0]["last_name"].ToString() ;
                lblName.Text = lblName2.Text = lblName3.Text = Full_Name;
                lblPostName.Text = lblPostName2.Text = lblPostName3.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
                lblAdvertisementNoTab1.Text = lblAdvertisementNoTab2.Text = lblAdvertisementNoTab3.Text = ds.Tables[0].Rows[0]["Advertisement_no"].ToString();
                lbl_Last_date_applyTab1.Text= lbl_Last_date_applyTab2.Text = lbl_Last_date_applyTab3.Text = ds.Tables[0].Rows[0]["Last_date_apply1"].ToString();
                

                string[] BirthDate = ds.Tables[0].Rows[0]["date_of_birth"].ToString().Split('/');
                string Day = BirthDate[0].ToString();
                string Month = BirthDate[1].ToString();
                string Year = BirthDate[2].ToString();  
                char[] Day1 = Day.ToCharArray();
                char[] Month1 = Month.ToCharArray();
                char[] Year1 = Year.ToCharArray();

                lblTabOneDay1.Text = lblTabTwoDay1.Text = lblTabThreeDay1.Text = Day1[0].ToString();
                lblTabOneDay2.Text = lblTabTwoDay2.Text = lblTabThreeDay2.Text = Day1[1].ToString();
                lblTabOneMonth1.Text = lblTabTwoMonth1.Text = lblTabThreeMonth1.Text = Month1[0].ToString();
                lblTabOneMonth2.Text = lblTabTwoMonth2.Text = lblTabThreeMonth2.Text = Month1[1].ToString();
                lblTabOneYear1.Text = lblTabTwoYear1.Text = lblTabThreeYear1.Text = Year1[0].ToString();
                lblTabOneYear2.Text = lblTabTwoYear2.Text = lblTabThreeYear2.Text = Year1[1].ToString();
                lblTabOneYear3.Text = lblTabTwoYear3.Text = lblTabThreeYear3.Text = Year1[2].ToString();
                lblTabOneYear4.Text = lblTabTwoYear4.Text = lblTabThreeYear4.Text = Year1[3].ToString();

            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

}