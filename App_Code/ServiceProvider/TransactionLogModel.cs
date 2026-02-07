using System.Data;
using System.Collections.Generic;
using ServiceProvider;
using DataProvider;
using MdlVendor;
/// <summary>
/// Summary description for TransactionLogModel
/// </summary>
public class TransactionLogModel : ITransactionLog
{
    private static DataSet ds;
    
	public TransactionLogModel()
	{
		//
		// TODO: Add constructor logic here
		//
	}


    public string Insert_transaction_log(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@tbl_name", InsertData[0].ToString());
        mylist.Add("@tbl_id", InsertData[1].ToString());
        mylist.Add("@tbl_action", InsertData[2].ToString());
        mylist.Add("@tbl_action_date", InsertData[3].ToString());
        mylist.Add("@added_by", InsertData[4].ToString());
        mylist.Add("@add_ip", InsertData[5].ToString());
        string str = vendor.ExcuteNonQueryProcwithParam(mylist, "uspInsert_Transaction_Log");
        return str;
    }
}
