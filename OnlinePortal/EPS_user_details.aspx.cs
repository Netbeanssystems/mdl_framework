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
    public partial class EPS_user_details : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["mdlcconnect"].ConnectionString);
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
                    if (Session["reg_id"] != null)
                    {
                        bindyear();
                     

                    }
                    else
                    {
                        Response.Redirect("Logout.aspx", false);
                    }
                }
            //}
            //catch (Exception ex)
            //{
            //    showError(ex.ToString());
            //}            
        }
         private void bindyear()
        {
            string emp_id = Session["Employee_Id"].ToString();
            conn.Open();
            SqlCommand cmd = new SqlCommand("sp_ESP", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@calltype", 2);
            cmd.Parameters.AddWithValue("@Emp_id", emp_id);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conn.Close();
            year_dropdown.DataSource = dt;
            year_dropdown.DataBind();
            year_dropdown.DataTextField= "fin_year";
            year_dropdown.DataValueField = "fin_year";
            year_dropdown.DataBind();
            year_dropdown.Items.Insert(0, new ListItem("--Select--", "0"));
        }



        protected void searchbtn_Click(object sender, EventArgs e)
        {
            string emp_id = Session["Employee_Id"].ToString();
            conn.Open();
            SqlCommand cmd = new SqlCommand("sp_ESP", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@calltype", 3);
            cmd.Parameters.AddWithValue("@Emp_id", emp_id);
            cmd.Parameters.AddWithValue("@year",year_dropdown.SelectedValue);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conn.Close();
            EPS_user.DataSource = dt;
            EPS_user.DataBind();

            if (EPS_user.Rows.Count > 0)
            {
                //Adds THEAD and TBODY Section.
                EPS_user.HeaderRow.TableSection = TableRowSection.TableHeader;

                //Adds TH element in Header Row.  
                EPS_user.UseAccessibleHeader = true;

                //Adds TFOOT section. 
                EPS_user.FooterRow.TableSection = TableRowSection.TableFooter;
            }

            //Label txtName = EPS_user.FooterRow.FindControl("ftotal_Amt") as Label;
            //txtName.Text = m.ToString();
            //Label Interest_Rate = EPS_user.FooterRow.FindControl("fInterest_Rate") as Label;
            //Interest_Rate.Text = m1.ToString();
            //Label Interest_Bearing = EPS_user.FooterRow.FindControl("fInterest_Bearing") as Label;
            //Interest_Bearing.Text = m2.ToString();
            //Label Interest = EPS_user.FooterRow.FindControl("fInterest") as Label;
            //Interest.Text = m3.ToString();
        }


        //protected void EPS_user_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    if(e.Row.RowType == DataControlRowType.DataRow)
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
        //    if(e.Row.RowType == DataControlRowType.Footer)
        //    {
        //        //Label total_Amt = (Label)e.Row.FindControl("ftotal_Amt");
        //        //total_Amt.Text = m.ToString();

        //        //    Label ftot = (Label)EPS_user.FooterRow.FindControl("ftotal_Amt");


        //    }
        //}
        public override void VerifyRenderingInServerForm(Control control)
        {
            //required to avoid the run time error "  
            //Control 'GridView1' of type 'Grid View' must be placed inside a form tag with runat=server."  
        }
        protected void exdownload_Click(object sender, EventArgs e)
        {
            string emp_id = Session["Employee_Id"].ToString();
            conn.Open();
            SqlCommand cmd = new SqlCommand("sp_ESP", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@calltype", 3);
            cmd.Parameters.AddWithValue("@Emp_id", emp_id);
            cmd.Parameters.AddWithValue("@year", "TOTAL");
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conn.Close();
            EPS_user.DataSource = dt;
            EPS_user.DataBind();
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
            EPS_user.GridLines = GridLines.Both;
            EPS_user.HeaderStyle.Font.Bold = true;
            EPS_user.RenderControl(htmltextwrtter);
            Response.Write(sp);
            Response.Write(strwritter.ToString());
            Response.End();


        }
    }
}