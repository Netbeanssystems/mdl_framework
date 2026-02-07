using Com.MDL.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OnlinePortal_Control_feedback_response : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    protected void Page_Load(object sender, EventArgs e)
    {
        calculate_average();
    }

    private void calculate_average()
    {
        DataSet ds = new DataSet();
        ds = objdal.ExecDataSet("select Feedback_rating from [dbo_mdl].tbl_Online_feedback");
        if (ds.Tables[0].Rows.Count > 0)
        {
            float total = ds.Tables[0].Rows.Count;
            int rating = 0;
            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                rating = rating + Convert.ToInt32(dr[0]);
            }
            float average = (float)Math.Round(rating / total);
            lblaverage.Text = average.ToString();
            lblTotal.Text = total.ToString();
        }
    }

    [WebMethod]
    public static List<ChartDetails> GetChartData()
    {
        using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["mdlcconnect"].ToString()))
        {

            SqlCommand cmd = new SqlCommand("usp_online_feedback_chartdata", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            DataSet ds = new DataSet();
            da.Fill(ds);

            float total = Convert.ToSingle(ds.Tables[0].Rows[0]["Total"].ToString());
            int[] rating = new int[5];

            rating[0] = Convert.ToInt32(ds.Tables[0].Rows[0]["feedback_rating_1"].ToString());
            rating[1] = Convert.ToInt32(ds.Tables[0].Rows[0]["feedback_rating_2"].ToString());
            rating[2] = Convert.ToInt32(ds.Tables[0].Rows[0]["feedback_rating_3"].ToString());
            rating[3] = Convert.ToInt32(ds.Tables[0].Rows[0]["feedback_rating_4"].ToString());
            rating[4] = Convert.ToInt32(ds.Tables[0].Rows[0]["feedback_rating_5"].ToString());

            float[] percentage_rating = new float[5];

            for (int i = 0; i < 5; i++)
            {
                float value = Convert.ToSingle(rating[i]);
                percentage_rating[i] = (float)Math.Round((value * 100) / total, 2);
            }

            List<ChartDetails> dataList = new List<ChartDetails>();

            for (int i = 0; i < 5; i++)
            {
                ChartDetails details = new ChartDetails();
                details.rating = i + 1;
                details.number_of_feedbacks = Convert.ToSingle(percentage_rating[i]);
                details.feedback_value = percentage_rating[i] + "% (" + rating[i].ToString() + " Responses)";
                dataList.Add(details);
            }
            return dataList;

        }
    }
}