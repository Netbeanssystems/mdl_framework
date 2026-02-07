using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
/// <summary>
/// Summary description for GuestBook
/// </summary>
public class GuestBook : IGuestBook
{
    #region Object Declaration

    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion
    public DataSet GetGuestBook(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());

        ds = DAL.ExcuteDataSetProcwithParam(mylist, "USP_GetGuestBook");
        return ds;
    }


    public DataSet GetGuestBookDetails(string id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Guest_ID", id.ToString());

        ds = DAL.ExcuteDataSetProcwithParam(mylist, "USP_GetGuestBookDetails");
        return ds;
    }
	
	public DataSet GetGuestBook()
    {
		Dictionary<string, string> mylist = new Dictionary<string, string>();
		SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["mdlweb"].ConnectionString);
		
		SqlCommand cmd = new SqlCommand("USP_GetGuestBookDetails", con)
		{
			CommandType = CommandType.StoredProcedure
		};
		SqlDataAdapter da = new SqlDataAdapter(cmd);
		DataSet ds = new DataSet();
		da.Fill(ds);
		
		return ds;
    }

    public string InsertGuestBookDetails(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Guest_Name", InsertData[0].ToString());
        mylist.Add("@Guest_Designation", InsertData[1].ToString());
        mylist.Add("@Guest_Organization", InsertData[2].ToString());
        mylist.Add("@Guest_Address", InsertData[3].ToString());
        mylist.Add("@Guest_City", InsertData[4].ToString());
        mylist.Add("@Guest_EmailID", InsertData[5].ToString());
        mylist.Add("@Guest_Comments", InsertData[6].ToString());
        mylist.Add("@Added_IP", InsertData[7].ToString());

        mylist.Add("@Website", InsertData[8].ToString());
        mylist.Add("@OnlineRecruit", InsertData[9].ToString());
        mylist.Add("@VenderRegistration", InsertData[10].ToString());
        mylist.Add("@EProcurement", InsertData[11].ToString());
        mylist.Add("@OnlineBillStatus", InsertData[12].ToString());
        mylist.Add("@BalanceConfirmation", InsertData[13].ToString());
        mylist.Add("@SuggestionsForImprovement", InsertData[14].ToString());
        mylist.Add("@HighlySatisfied", InsertData[15].ToString());
        mylist.Add("@Dissatisfied", InsertData[16].ToString());

        mylist.Add("@OnlinePayment", InsertData[17].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_InsertGuestBookDetails");
        return str;
    }

}