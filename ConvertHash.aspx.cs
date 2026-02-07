using AjaxControlToolkit.HTMLEditor.ToolbarButton;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ConvertHash : System.Web.UI.Page
{
    public static SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db_MDLConnectionString"].ToString());
    SHA512Helper sHA512Helper = new SHA512Helper();


    protected void Page_Load(object sender, EventArgs e)
    {
        con.Close();
        //// Generate a random salt
        //byte[] salt = GenerateSalt();

        //// Get the password to hash
        //string password = "a";

        //// Combine the password and salt
        //byte[] passwordAndSaltBytes = Encoding.UTF8.GetBytes(password).Concat(salt).ToArray();

        //byte[] passwordBytes = Encoding.UTF8.GetBytes(password).ToArray();

        //// Compute the SHA512 hash of the password and salt
        //byte[] hashBytes = ComputeSha512Hash(passwordAndSaltBytes);

        //// Convert the salt and hash to base64 strings for storage
        //string saltString = Convert.ToBase64String(salt);
        //string hashString = Convert.ToBase64String(hashBytes);
        //string PwdhashString = Convert.ToBase64String(ComputeSha512Hash(passwordBytes));

        //txtSalt.Text = saltString;
        //txtpwdhashed.Text = hashString;
        //txtspwdhashed.Text = PwdhashString;

        txtspwdhashed.Text = sHA512Helper.sha512hash("esZF7UJB");
    }

    static byte[] GenerateSalt()
    {
        // Generate a random salt
        byte[] salt = new byte[32];
        using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
        {
            rng.GetBytes(salt);
        }
        return salt;
    }

    static byte[] ComputeSha512Hash(byte[] inputBytes)
    {
        using (SHA512 sha512 = SHA512.Create())
        {
            return sha512.ComputeHash(inputBytes);
        }
    }

    protected void btnserver_Click(object sender, EventArgs e)
    {
        DataTable dta = new DataTable();
        //For Reading Data
        con.Open();
        SqlCommand cmd = new SqlCommand("SP_ConvertToHash", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@tblname", txt_tbl.Text);
        cmd.Parameters.AddWithValue("@colname1", txt_col1.Text);
        cmd.Parameters.AddWithValue("@colname2", txt_col2.Text);
        cmd.Parameters.AddWithValue("@ctype", "GetData");
        SqlDataAdapter adp = new SqlDataAdapter(cmd);

        adp.Fill(dta);
        con.Close();

        if (dta.Rows.Count > 0)
        {
            foreach (DataRow row in dta.Rows)
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(row[1].ToString()).ToArray();

                // Compute the SHA512 hash of the password and salt
                byte[] hashBytes = ComputeSha512Hash(passwordBytes);

                var hashedstring = Convert.ToBase64String(hashBytes);

                //For Updating readed data
                con.Open();
                SqlCommand cmd2 = new SqlCommand("SP_ConvertToHash", con);
                cmd2.CommandType = CommandType.StoredProcedure;
                cmd2.Parameters.AddWithValue("@Id", Convert.ToInt32(row[0].ToString()));
                cmd2.Parameters.AddWithValue("@tblname", txt_tbl.Text);
                cmd2.Parameters.AddWithValue("@colname1", txt_col1.Text);
                cmd2.Parameters.AddWithValue("@colname2", txt_col2.Text);
                cmd2.Parameters.AddWithValue("@val", hashedstring);
                cmd2.Parameters.AddWithValue("@ctype", "UpdData");
                cmd2.ExecuteNonQuery();
                con.Close();
            }
        }

        Response.Write("'"+ txt_col2 + "' Column Hashed Successfully");
    }

    protected void btnPwdToBeHash_Click(object sender, EventArgs e)
    {
        var Pwd = PwdToBeHash.Text.ToString();
        HashShowHere.Text = sHA512Helper.sha512hash(Pwd);
    }
}