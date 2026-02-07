using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class EmployeePortal_Dashboard : EmployeePortalUserSession
{
    #region Object Declaration
    IEmployee_AdminLogin objAdmin = new Employee_Admin();
    IEmployeePortal_User objUser = new EmployeePortal_User();
    string EmployeeId = "";
    string where = "";
    #endregion

    #region PageLoad
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {            
                    EmployeeId = Session["Employee_Id"].ToString();
                    BindEmployeeDetails();
                    BindClosingBalance();
                    BindProcedures();
                    BindCircular();        
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
            Response.Redirect("Login.aspx", false);
        }
    }
    #endregion

    #region Bind Data
    private void BindClosingBalance()
    {
        try
        {            
            where = "  Emp_PNO = '" + EmployeeId + "'";
            DataSet ds = new DataSet();
            ds = objAdmin.GetEmployeePensionDetailsByWhereClause(where);
            Double Closing_balance = 0.00;
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    Closing_balance = Closing_balance + Convert.ToDouble(dr["ClosingBalance"].ToString());
                }
                //Closing_balance = Convert.ToDouble(ds.Tables[0].Compute("SUM(ClosingBalance)", string.Empty));
            }
            lblclosingbalance.Text = Closing_balance.ToString();
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindEmployeeDetails()
    {
        try
        {
            where = "  dbo_mdl.tbl_Employee_Details.Emp_PNO = '" + EmployeeId + "'";
            DataSet ds = new DataSet();
            ds = objAdmin.GetEmployeeDetailsByWhereClause(where);            
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblname.Text= ds.Tables[0].Rows[0]["Full_Name"].ToString().ToUpper();
                lblEmployeeID.Text = EmployeeId.ToString();
                lblRetirementDt.Text = ds.Tables[0].Rows[0]["Emp_DORetirement"].ToString();
                lblmobile.Text = ds.Tables[0].Rows[0]["Emp_Mobile_no"].ToString();
                lblemail.Text = ds.Tables[0].Rows[0]["Emp_EmailID"].ToString();
                lblbitrthdt.Text = ds.Tables[0].Rows[0]["Emp_DOB"].ToString();
            }            
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindProcedures()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = objUser.Employee_Dashboard_GetThreeProcedure_Details();
            if (ds.Tables[0].Rows.Count > 0)
            {
                //string filepath = "../EmployeePortal/writereaddata/Upload_Procedure/";
                string str = "";
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    string filename =  dr["FileName"].ToString();
                    str += "<div class='bordiv'>";
                    str += "<div class='tit'>";
                    str += "<img class='conimg' src='images/pdf-icon.png'>";
                    str += "</div>";
                    str += "<div class='para'>";
                    str += "<p class='dummy'><a target='_blank' style='cursor:pointer' class='document td' data-file='"+filename+ "' data-document='Procedure'>" + dr["ProcedureContent"].ToString() + "</a><br> ";
                    str += "<span class='spncol'><Label>"+ dr["Added_on"].ToString() + "</Label></span></p></div>";
                    str += "</div>";
                }
                div_procedures.InnerHtml = str;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindCircular()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = objUser.Employee_Dashboard_GetTwoCircular_Details();
            if (ds.Tables[0].Rows.Count > 0)
            {
                //string filepath = "../EmployeePortal/writereaddata/Upload_Circular/";
                string str = "";
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    string filename =  dr["FileName"].ToString();
                    str += "<div class='bordiv'>";
                    str += "<div class='tit'>";
                    str += "<div class='div-date'>" + dr["Added_on"].ToString() + "</div>";
                    str += "</div>";
                    str += "<div class='para'>";
                    str += "<p class='dummy'><a target='_blank' style='cursor:pointer' class='document td' data-file='" + filename + "' data-document='Circular'>" + dr["CircularContent"].ToString() + "</a><br> ";
                    str += "<span class='spncol'><Label>" + dr["Added_on"].ToString() + "</Label></span></p></div>";
                    str += "</div>";
                } 
                
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }
    #endregion

    #region Commom functions
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
    #endregion

    #region Chart
    public class ChartDetails
    {
        public string Leaves { get; set; }
        public double LeaveCount { get; set; }

    }
    
    [WebMethod]
    public static List<ChartDetails> GetLeaveBalanceChartData(string EmployeeID)
    {
        var ctx = HttpContext.Current;
        string role = ctx.Session["Employee_Id"].ToString();
        if (role == EmployeeID)
        {
            IEmployeePortal_User objUser = new EmployeePortal_User();
        DataSet ds = objUser.GetEmployeeLeaveBalanceByEmployeeId(EmployeeID);
        DataTable dt = ds.Tables[0];

        List<ChartDetails> dataList = new List<ChartDetails>();

        foreach (DataRow dtrow in dt.Rows)
        {
            ChartDetails details = new ChartDetails();
            details.Leaves = dtrow["Leaves"].ToString();
            details.LeaveCount = Convert.ToDouble(dtrow["Orders"].ToString());
            dataList.Add(details);
        }
        return dataList;
        }
        return null;
    }
    #endregion
}