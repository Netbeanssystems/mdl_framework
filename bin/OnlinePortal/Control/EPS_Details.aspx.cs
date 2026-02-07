using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Drawing;
using System.Text;
namespace OnlinePortal
{
    public partial class EPS_Details : System.Web.UI.Page
    {
       SqlConnection conn =   new SqlConnection(ConfigurationManager.ConnectionStrings["mdlcconnect"].ConnectionString);
        private int m;
        private int m1;
        private int m3;
        private int m2;
        protected void Page_Load(object sender, EventArgs e)
        {
            //try
            //{
                if (!IsPostBack)
                {
                 //if (Session["reg_id"] == null)
                 //  {
                 //       Response.Redirect("Logout.aspx", false);
                 //  }
                }
            //}
            //catch (Exception ex)
            //{
            //    showError(ex.ToString());
            //}

        }
        protected void searchbtn_Click(object sender, EventArgs e)
        {
            string txtsearch = seach_emp_id.Text;
            conn.Open();
            SqlCommand cmd = new SqlCommand("sp_ESP", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@calltype", 1);
            cmd.Parameters.AddWithValue("@Emp_id", txtsearch);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            EPS.DataSource = dt;
            EPS.DataBind();



            //Label txtName = EPS.FooterRow.FindControl("ftotal_amt") as Label;
            //txtName.Text = m.ToString();
            //Label Interest_Rate = EPS.FooterRow.FindControl("fInterest_Rate") as Label;
            //Interest_Rate.Text = m1.ToString();
            //Label Interest_Bearing = EPS.FooterRow.FindControl("fInterest_Bearing") as Label;
            //Interest_Bearing.Text = m2.ToString();
            //Label Interest = EPS.FooterRow.FindControl("fInterest") as Label;
            //Interest.Text = m3.ToString();


        }

        //protected void EPS_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        Label total = (Label)e.Row.FindControl("Interest_Rate");
        //        m = m + int.Parse(total.Text);
        //        Label total1 = (Label)e.Row.FindControl("Interest_Bearing");
        //        m1 = m1 + int.Parse(total1.Text);
        //        Label total2 = (Label)e.Row.FindControl("Interest");
        //        m2 = m2 + int.Parse(total2.Text);
        //        Label total3 = (Label)e.Row.FindControl("Total_Amt");
        //        m3 = m3 + int.Parse(total3.Text);


        //    }
        //}


        public override void VerifyRenderingInServerForm(Control control)
        {

            /* Confirms that an HtmlForm control is rendered for the specified ASP.NET
               server control at run time. */
        }
        protected void exdown_Click(object sender, EventArgs e)
        {
            ExportGridToExcel();
        }
        private void ExportGridToExcel()
        {
            //GridView2.Visible = true;
            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string sp = "<b>Status On :</b> " + DateTime.Now.ToString("dd/MM/yyyy");
            string FileName = "EPS-95 Report" + DateTime.Now + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
            EPS.GridLines = GridLines.Both;
            EPS.HeaderStyle.Font.Bold = true;
            EPS.RenderControl(htmltextwrtter);
            Response.Write(sp);
            Response.Write(strwritter.ToString());
            Response.End();


        }
    }
}