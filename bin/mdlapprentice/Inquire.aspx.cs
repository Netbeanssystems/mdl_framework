using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;


public partial class Inquire : System.Web.UI.Page
{
    protected void Page_Load( object sender, EventArgs e )
    {

    }

    protected void Button1_Click( object sender, EventArgs e )
    {
        string hashValue = fonePaisaHelper.apiKey; //Pass your Registered secret key available from EBS secure portal
        string HashData = hashValue;
        string pemstr;
        using ( StreamReader sr = File.OpenText( Server.MapPath( "~/App_Data/priv.pem" ) ) )
        {
            pemstr = sr.ReadToEnd().Trim();
            sr.Close();
        }
        RSACryptoServiceProvider rsa = fonePaisaHelper.DecodeRSAPrivateKey( fonePaisaHelper.PEM( "RSA PRIVATE KEY", pemstr ) );
        //Initiate a new instanse with 2048 bit key size
        StringBuilder sBuilder = new StringBuilder();
        byte[] data = rsa.SignData( Encoding.UTF8.GetBytes( HashData ), CryptoConfig.MapNameToOID( "SHA512" ) );
        for ( int i = 0; i < data.Length; i++ )
        {
            sBuilder.Append( data[i].ToString( "x2" ) );
        }
        string sign = sBuilder.ToString();
        Invoice invoice = new Invoice()
        {
            id = fonePaisaHelper.id,
            merchant_id = fonePaisaHelper.merchant_id,
            invoice = txtInvoiceNo.Text.Trim(),
            sign = sign
        };
        HttpClient client = new HttpClient();
        client.BaseAddress = new Uri( "https://test.fonepaisa.com/" );
        client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue( "application/json" ) );
        var content = new StringContent( JsonConvert.SerializeObject( invoice ).ToString(), Encoding.UTF8, "application/json" );

        HttpResponseMessage response = client.PostAsync( "portal/payment/inquire", content ).Result;
        //HttpResponseMessage response = client.GetAsync( "api/User" ).Result;
        StringBuilder sb = new StringBuilder();
        sb.Append( "<div>" );
        sb.Append( "<div style='background-color:lightblue'><h2> Response Details</h2></div><table width=600px>" );
        if ( response.IsSuccessStatusCode )
        {
            InquiryResponse resp = JsonConvert.DeserializeObject<InquiryResponse>( response.Content.ReadAsStringAsync().Result );
            foreach ( PropertyInfo property in resp.GetType().GetProperties() )
            {
                sb.Append( "<tr><td> " + property.Name + " </td><td> " + property.GetValue(resp,null) + " </td></tr>" );
            }
        }
        sb.Append( "</table>" );
        Literal1.InnerHtml = sb.ToString();
    }
}