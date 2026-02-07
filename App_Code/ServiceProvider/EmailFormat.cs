using System.Configuration;

/// <summary>
/// Summary description for EmailFormat
/// </summary>
/// 


public class EmailFormat
{
    public EmailFormat()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public static string ActivationMail()
    {
        string body = "";
        body = "<table width='100%' border='0' cellspacing='0' cellpadding='0'>";
        body += "<tr><td align='left' valign='top'>Dear <b>@login_vendor_company_name@</b>,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Congratulations! Your account has been successfully created.</td></tr>";
        body += "<tr><td align='left' valign='top'>You are welcome to the usage of the e-Vendor Registration System of Mazagon Dock Shipbuilders Limited and hope you will be benefited through the system.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>To activate your account :<a href='" + ConfigurationManager.AppSettings["URL"].ToString() + "index.aspx?acc_code=@login_vendor_verification_code@&msg=E'> Click Here </a></td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Or Copy and Paste the following URL into your web browser : <a href='" + ConfigurationManager.AppSettings["URL"].ToString() + "index.aspx?acc_code=@login_vendor_verification_code@&msg=E'>" + ConfigurationManager.AppSettings["URL"].ToString() + "index.aspx?acc_code=@login_vendor_verification_code@&msg=E</a></td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>We wish you all the best !</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Feel free to consult in case of any queries.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 25px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Thanks & Regards,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Deputy General Manager,<br/>Supplier Relation and Registration Section,<br/>Mazagon Dock Shipbuilders Ltd.Mumbai-400 010.<br/>Ph: 022-23763057/23763253.</td></tr>"; 
        body += "<tr><td align='left' valign='top' style='height: 40px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>[<b>Note:</b> This is an auto generated mail from the e-Vendor Registration System. Please do not reply to this e-mail id]</td></tr>";
        body += "</table>";
        return body;
    }

    public static string Login_Details()
    {
        string body = "";
        body = "<table width='100%' border='0' cellspacing='0' cellpadding='0'>";
        body += "<tr><tr/><tr><td align='left' valign='top'>Dear <b>@login_vendor_company_name@</b>,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Your Login details are as follows.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>User Name : <b>@user_name@</b></td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><tr/><tr><td align='left' valign='top'>Password :<b>@Password@</b></td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Your request for registration in the e-Vendor Registration System has been accepted.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>You are welcome to the usage of the e-Vendor Registration System of Mazagon Dock Shipbuilders Limited and hope you will be benefited through the system.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>To Login :<a href='" + ConfigurationManager.AppSettings["URL"].ToString() + "index.aspx?msg=E'> Click Here </a></td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>We wish you all the best !</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 25px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Thanks & Regards,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Deputy General Manager,<br/>Supplier Relation and Registration Section,<br/>Mazagon Dock Shipbuilders Ltd.Mumbai-400 010.<br/>Ph: 022-23763057/23763253.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 40px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>[<b>Note:</b> This is an auto generated mail from the e-Vendor Registration System. Please do not reply to this e-mail id]</td></tr>";
        body += "</table>";
        return body;
    }

    public static string attachement = "";

    public static string ForgotPasswordSub = "Forgot Password";

    public static string ForgotPassword()
    {
        string body = "";
        body = "<table width='100%' border='0' cellspacing='0' cellpadding='0'>";
        body += "<tr><td align='left' valign='top'>Dear <b>@comp_name@</b>,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>As per your request, your Login details are as follows.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Your login credentials are,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Username : <b>@user_name@</b></td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Password :<b>@Password@</b></td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>All the best & feel free to consult in case of any queries.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 25px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Thanks & Regards,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Head of Section,<br/>Supplier Relation and Registration Section,<br/>Mazagon Dock Shipbuilders Limited, Mumbai-400010.<br/>Ph: 022-23763057/23763253.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 40px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>[<b>Note:</b> This is an auto generated mail from the e-Vendor Registration System. Please do not reply to this e-mail id].</td></tr>";
        body += "</table>";
        return body;
    }

    public static string ApprovalMail()
    {
        string body = "";
        body = "<table width='100%' border='0' cellspacing='0' cellpadding='0'>";
        body += "<tr><td align='left' valign='top'>Dear <b>@company_name@</b>,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Congratulations! Your Registration for Vendor with Mazagon Dock Shipbuilders Limited has been <u>Approved</u> by MDL Authorities.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>You can login to the system and check your Bill Status by using the Vendor Code assigned.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Your Vendor Code is  : <b>@vendor_code@</b></td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Your Vendor Registration Expiry date is : <b>@exp_date@</b></td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>We wish you all the best !</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Feel free to consult in case of any queries.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 25px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Thanks & Regards,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Deputy General Manager,<br/>Supplier Relation and Registration Section,<br/>Mazagon Dock Shipbuilders Ltd.Mumbai-400 010.<br/>Ph: 022-23763057/23763253.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 40px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>[<b>Note:</b> This is an auto generated mail from the e-Vendor Registration System. Please do not reply to this e-mail id]</td></tr>";
        body += "</table>";
        return body;
    }

    public static string Reject_Mail()
    {
        string body = "";
        body = "<table width='100%' border='0' cellspacing='0' cellpadding='0'>";
        body += "<tr><td align='left' valign='top'>Dear <b>@company_name@</b>,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Hello,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>We want to inform you that your registration for Vendor with Mazagon Dock Shipbuilders Limited has been <u>Rejected</u> by MDL Authorities.<br />You need to review the following things remarked by MDL Authorities:.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'><b>Remarks :</b>@rejection@</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>We wish you all the best !</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Feel free to consult in case of any queries.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Thanks & Regards,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Deputy General Manager,<br/>Supplier Relation and Registration Section,<br/>Mazagon Dock Shipbuilders Ltd.Mumbai-400 010.<br/>Ph: 022-23763057/23763253.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 40px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>[<b>Note:</b> This is an auto generated mail from the e-Vendor Registration System. Please do not reply to this e-mail id]</td></tr>";
        body += "</table>";
        return body;
    }

    public static string Discrepancy_Mail()
    {
        string body = "";
        body = "<table width='100%' border='0' cellspacing='0' cellpadding='0'>";
        body += "<tr><td align='left' valign='top'>Dear <b>@company_name@</b>,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Hello,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>We want to inform you that in your verification process there are @Discrepancy@ <br />You need to review the following Discrepancy by MDL Authorities:.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'><b>Discrepancy : </b>@Discrepancy_Desc@</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>We wish you all the best !</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Feel free to consult in case of any queries.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Thanks & Regards,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Deputy General Manager,<br/>Supplier Relation and Registration Section,<br/>Mazagon Dock Shipbuilders Ltd.Mumbai-400 010.<br/>Ph: 022-23763057/23763253.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 40px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>[<b>Note:</b> This is an auto generated mail from the e-Vendor Registration System. Please do not reply to this e-mail id]</td></tr>";
        body += "</table>";
        return body;
    }

    public static string Appointment_Mail()
    {
        string body = "";
        body = "<table width='100%' border='0' cellspacing='0' cellpadding='0'>";
        body += "<tr><td align='left' valign='top'>Dear <b>@company_name@</b>,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Hello,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'> Your Appointment date for document verification is @date@. <br/> Please come with your original documents</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>We wish you all the best !</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Feel free to consult in case of any queries.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Thanks & Regards,</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 15px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>Deputy General Manager,<br/>Supplier Relation and Registration Section,<br/>Mazagon Dock Shipbuilders Ltd.Mumbai-400 010.<br/>Ph: 022-23763057/23763253.</td></tr>";
        body += "<tr><td align='left' valign='top' style='height: 40px;'></td></tr>";
        body += "<tr><td align='left' valign='top'>[<b>Note:</b> This is an auto generated mail from the e-Vendor Registration System. Please do not reply to this e-mail id]</td></tr>";
        body += "</table>";
        return body;
    }
}

