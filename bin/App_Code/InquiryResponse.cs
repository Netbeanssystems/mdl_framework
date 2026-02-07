using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for InquiryResponse
/// </summary>
public class InquiryResponse
{
    public InquiryResponse()
    {
        //
        // TODO: Add constructor logic here
        //
    }
    public string invoice { get; set; }
    public string status { get; set; }
    public string payment_reference { get; set; }
    public string payment_rev_reference { get; set; }
    public string amount { get; set; }
    public string addnl_detail { get; set; }
    public string error { get; set; }
    public string error_msg { get; set; }
}