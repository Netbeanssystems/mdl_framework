using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
//using ServiceProvider;
using System.Globalization;
using System.Data;
using ClosedXML.Excel;

namespace OnlinePortal.Control
{
    public partial class Upload_EPS_Details : System.Web.UI.Page
    {
        string conn = ConfigurationManager.ConnectionStrings["mdlcconnect"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            //try
            //{
                if (!IsPostBack)
                {
                    //if (Session["reg_id"] == null)
                    //{

                    //    Response.Redirect("Logout.aspx", false);
                    //}
                  
                }
            //}
            //catch (Exception ex)
            //{
            //    showError(ex.ToString());
            //}

        }

        protected void imgbtnShortlisted_Click(object sender, ImageClickEventArgs e)
        {

        }

        protected void btn_submit_Click(object sender, EventArgs e)
        {
            if (fu_PensionDetails.HasFile)
            {
                string Emp_Id;
                string Fin_year;
                string year_month;
                string EPS_Deducted;
                string EPS_Cont_Remitted;
                string EPS_Cont_New;
                string EPS_Cont_Add;
                string Interest;
                string Interest_Bearing;
                string Interest_Rate;
                string Total_Amt;

                string path = Path.GetFileName(fu_PensionDetails.FileName);
                string fileEx = Path.GetExtension(fu_PensionDetails.FileName);
                path = path.Replace(" ", "_");
                string[] filenameonly = path.Split('.');
                string ExcelPath = Server.MapPath("~/ExcelFile/") + filenameonly[0] + DateTime.Now.ToString("dd_MM_yyyy_hh_mm_ss") + fileEx;
                fu_PensionDetails.SaveAs(ExcelPath);
                path = path.Replace(" ", "");
                OleDbConnection mycon = new OleDbConnection("Provider = Microsoft.ACE.OLEDB.12.0; Data Source = " + ExcelPath + "; Extended Properties=Excel 8.0; Persist Security Info = False");
                mycon.Open();
                OleDbCommand cmd = new OleDbCommand("select * from [Sheet1$]", mycon);
                OleDbDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    Emp_Id = dr[0].ToString();
                    Fin_year = dr[1].ToString();
                    year_month = dr[2].ToString();
                    EPS_Deducted = dr[3].ToString();
                    EPS_Cont_Remitted = dr[4].ToString();
                    EPS_Cont_New = dr[5].ToString();
                    EPS_Cont_Add = dr[6].ToString();
                    Interest = dr[7].ToString();
                    Interest_Bearing = dr[8].ToString();
                    Interest_Rate = dr[9].ToString();
                    Total_Amt = dr[10].ToString();
                    savedata(Emp_Id, Fin_year, year_month, EPS_Deducted, EPS_Cont_Remitted, EPS_Cont_New, EPS_Cont_Add, Interest, Interest_Bearing, Interest_Rate, Total_Amt);
                }
            }
            else
            { }
        }
        private void savedata(string Emp_Id, string Fin_year, string year_month, string EPS_Deducted, string EPS_Cont_Remitted, string EPS_Cont_New, string EPS_Cont_Add, string Interest, string Interest_Bearing, string Interest_Rate,string Total_Amt)
        {
            String query = "insert into EPS (Emp_Id,Fin_year,year_month,EPS_Deducted,EPS_Cont_Remitted,EPS_Cont_New,EPS_Cont_Add,Interest,Interest_Bearing,Interest_Rate,Total_Amt,CreateBy,Createdate) values "+"('" + Emp_Id + "','" + Fin_year + "','" + year_month + "','" + EPS_Deducted + "','" + EPS_Cont_Remitted + "','" + EPS_Cont_New + "','" + EPS_Cont_Add + "','" + Interest + "','" + Interest_Bearing + "','" + Interest_Rate + "','"+ Total_Amt + "','Admin','" + DateTime.Now + "')";
            //     String query = "insert into tbl_DSRItems (Itemnumber,ItemDescription,Quantity,Rate,unit,Amount,Remarks,updated,createdby) values" + "('" + ItemNumber + "','" + ItemDES + "','" + Quantity + "','" + rate + "','" + unit + "','" + Amount + "','" + remarks + "','" + DateTime.Now + "','" + Session["UID"].ToString() + "')";
            SqlConnection Con = new SqlConnection(conn);
            Con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = query;
            cmd.Connection = Con;
            cmd.ExecuteNonQuery();
            Con.Close();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "MessageBox", "alert('Data Insert Successfully.');", true);

        }

        //protected void imgbtnShortlisted_Click1(object sender, ImageClickEventArgs e)
        //{
        //    using (var wb = new XLWorkbook())
        //    {
        //        //Create a DataTable with schema same as DataSet Table columns.
        //        DataTable dt = new DataTable("Customers");
        //        foreach (DataColumn columnin ds.Tables[0].Columns)
        //        {
        //            dt.Columns.Add(column.ColumnName);
        //        }

        //        DataRow dr = dt.NewRow();
        //        foreach (DataColumn columnin ds.Tables[0].Columns)
        //        {
        //            dr[column.ColumnName] = column.ColumnName;
        //        }
        //        //Add Header rows from DataSet Table to DataTable.
        //        dt.Rows.Add(dr);
        //        //Loop and add rows from DataSet Table to DataTable.
        //        foreach (DataRow rowin ds.Tables[0].Rows)
        //        {
        //            dt.ImportRow(row);
        //        }

        //        var ws = wb.Worksheets.Add(dt.TableName);
        //        ws.Cell(1, 1).InsertData(dt.Rows);
        //        ws.Columns().AdjustToContents();

        //        //Export the Excel file.
        //        Response.Clear();
        //        Response.Buffer = true;
        //        Response.Charset = "";
        //        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //        Response.AddHeader("content-disposition", "attachment;filename=Customers.xlsx");
        //        using (MemoryStream MyMemoryStream = new MemoryStream())
        //        {
        //            wb.SaveAs(MyMemoryStream);
        //            MyMemoryStream.WriteTo(Response.OutputStream);
        //            Response.Flush();
        //            Response.End();
        //        }
        //    }
        //}

    }
}