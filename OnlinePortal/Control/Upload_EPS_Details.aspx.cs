using System;
using System.Collections.Generic;
using System.Configuration;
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
        Validate objvalid = new Validate();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

            }
        }

        protected void imgbtnShortlisted_Click(object sender, ImageClickEventArgs e)
        {

        }

        protected void btn_submit_Click(object sender, EventArgs e)
		{
			if (fu_PensionDetails.HasFile)
			{
				var extension = objvalid.GetFileExtType(fu_PensionDetails.FileBytes).ToUpper();

				var allowedExtensionsStr = "XLSX,XLS";
				var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

				if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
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

					XLWorkbook workBook = new XLWorkbook(ExcelPath);

					var worksheet = workBook.Worksheet(1); // Assuming data is on the first sheet
					var rows = worksheet.RangeUsed().Rows().Skip(1); // Skip the header row

					foreach (var row in rows)
					{
						Emp_Id = row.Cell(1).GetValue<string>();
						Fin_year = row.Cell(2).GetValue<string>();
						year_month = row.Cell(3).GetValue<string>();
						EPS_Deducted = row.Cell(4).GetValue<string>();
						EPS_Cont_Remitted = row.Cell(5).GetValue<string>();
						EPS_Cont_New = row.Cell(6).GetValue<string>();
						EPS_Cont_Add = row.Cell(7).GetValue<string>();
						Interest = row.Cell(8).GetValue<string>();
						Interest_Bearing = row.Cell(9).GetValue<string>();
						Interest_Rate = row.Cell(10).GetValue<string>();
						Total_Amt = row.Cell(11).GetValue<string>();
						savedata(Emp_Id, Fin_year, year_month, EPS_Deducted, EPS_Cont_Remitted, EPS_Cont_New, EPS_Cont_Add, Interest, Interest_Bearing, Interest_Rate, Total_Amt);
					}
				}
				else
				{
					ScriptManager.RegisterStartupScript(this, this.GetType(), "MessageBox", "alert('Please Upload a valid file.');", true);
					return;
				}
			}
			else
			{
			}
		}

        private void savedata(string Emp_Id, string Fin_year, string year_month, string EPS_Deducted, string EPS_Cont_Remitted, string EPS_Cont_New, string EPS_Cont_Add, string Interest, string Interest_Bearing, string Interest_Rate, string Total_Amt)
        {
            String query = "insert into EPS (Emp_Id,Fin_year,year_month,EPS_Deducted,EPS_Cont_Remitted,EPS_Cont_New,EPS_Cont_Add,Interest,Interest_Bearing,Interest_Rate,Total_Amt,CreateBy,Createdate) values " + "('" + Emp_Id + "','" + Fin_year + "','" + year_month + "','" + EPS_Deducted + "','" + EPS_Cont_Remitted + "','" + EPS_Cont_New + "','" + EPS_Cont_Add + "','" + Interest + "','" + Interest_Bearing + "','" + Interest_Rate + "','" + Total_Amt + "','Admin','" + DateTime.Now + "')";
            SqlConnection Con = new SqlConnection(conn);
            Con.Open();
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = query;
            cmd.Connection = Con;
            cmd.ExecuteNonQuery();
            Con.Close();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "MessageBox", "alert('Data Insert Successfully.');", true);

        }
    }
}