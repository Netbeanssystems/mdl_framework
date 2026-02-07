<%@ Page Language="C#" AutoEventWireup="true" CodeFile="appointment_letter.aspx.cs" Inherits="MDLJobPortal2016_appointment_letter" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Job Application :: Job Portal :: Mazagon Dock Limited</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript" language="javascript">
        //Disable right click script III- By Renigade (renigade@mediaone.net)
        //For full source code, visit http://www.dynamicdrive.com

        var message = "";
        ///////////////////////////////////
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if
        (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers)
        { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>


    <style type="text/css">
        body {
            width: 830px;
            text-align: justify;
            margin: 0 auto;
            line-height: normal;
            padding: 0 20px;
            font-size: 11px;
        }

        h3 {
            margin-top: 12.0pt;
            margin-right: 0in;
            margin-bottom: 3.0pt;
            margin-left: 0in;
            page-break-after: avoid;
            font-size: 13.0pt;
            font-family: "Cambria", "serif";
        }

        @media print {
            a[href]:after {
                content: " (" attr(href) ")";
            }
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {

            window.print();

        });
    </script>
</head>
<body style="width: 830px; text-align: justify; margin: 0 auto; line-height: 18px; padding: 0 20px;">
    <form id="form1" runat="server">
        <div id="divApplicantData" runat="server">
            <asp:Label ID="lbl_message" runat="server" Visible="true" />
           <meta charset="utf-8">
<table style="font-family:Arial,sans-serif;text-align:center;border:1px solid #eeeeee" width="600" cellspacing="0" cellpadding="0" border="0" align="center">
    <tbody>
        <tr>
            <td colspan="2" style="font-family:Tahoma,Helvetica,sans-serif;color:#000;text-align:center;line-height:16px; padding:20px 25px; background:#fff"><img src="http://digitalmaketers.co.in/emailers/mdls/logo.jpg" alt=" mazagon=" dock="" shipbuilders="" height="82" width="366" /></td>
        </tr>
        <tr>
            <td style="padding:20px 25px;border:0;font-family:Arial,Helvetica,sans-serif" valign="top" bgcolor="#fff" align="left">XYZ<br />
            Address Line 1,<br />
            Address Line 2,<br />
            Address Line 3,<br />
            New Delhi, Pin-Code - 110 066</td>
            <td style="padding:20px 25px;border:0;font-family:Arial,Helvetica,sans-serif" valign="top" bgcolor="#fff" align="right">Advertisement No: <asp:Label ID="lblAdvertisementNo" runat="server"></asp:Label>
                <br />
                Job Registration Number: <asp:Label ID="lblJob_reg_No" runat="server"></asp:Label> <br />
                <br />
           </td>
        </tr>
        <tr>
            <td colspan="2" style="font-family:Tahoma,Helvetica,sans-serif;color:#000;line-height:16px; padding:20px 25px; background:#fff" align="left"><asp:Label ID="lbl_Candidate_full_name" runat="server"></asp:Label>,<br />
            <div style="text-align:center; display:block;">
            <p>Sub:- Appointment for the post of &quot; <asp:Label ID="lbl_job_title" runat="server"></asp:Label> &quot;</p>
            </div>
            <p>With reference to your application, and interview you had with us in <asp:Label ID="lblPI_date" runat="server"></asp:Label> we have pleasure in offering you the post of <asp:Label ID="lbl_job_title1" runat="server"></asp:Label> in the E-2 grade on IDA pay scale of ` <asp:Label ID="lblPay_scale" runat="server"></asp:Label> in our Company on the following general terms and conditions:-</p>
            <ul style="list-style-type:none; text-align:justify; padding-left:0;">
                <li>1. <strong>Your appointment is subject to -</strong>
                <ul style="padding-left:0; list-style-type:none;">
                    <li>a. You being certified fit by the Chief Medical Officer, MDL. It may be noted that your appointment is subject to your being continuously physically and mentally fit. In case during the period of your employment you become medically unfit for employment in the company, the Management reserves its right to terminate your services.</li>
                    <li>b. Since you are working in a Govt. Organization/PSU, and your application has been forwarded through proper channel/ NOC submitted, you may join the Company on the basis of Identity certificate to be submitted by you as per the enclosed format, duly certified by a Gazetted Officer of the Central/ State Govt.</li>
                </ul>
                </li>
                <li>2. Your starting Basic Pay will be 20,600/- per month in the above grade. As you are presently employed in Government Organization and have produced NOC at the time of interview, pay protection will be granted as per our Company policy. You will be entitled for annual increments, which is currently paid @3% of this Basic Pay subject to performance.</li>
                <li>3. The following allowances will be payable to you as per rules of the company :
                <ul style="padding-left:0; list-style-type:none;">
                    <li>a. Dearness Allowance <br />
                    Dearness Allowance will be paid to you per month as per Industrial Dearness Allowance pattern.</li>
                    <li>b. House Rent Allowance (HRA)                 House Rent Allowance when posted at Mumbai will be paid at the rate of 30% of your current basic pay.</li>
                    <li>c. Company Accommodation (if available)                 In case you are provided Company accommodation, you will not be entitled for   H.R.A.  In addition, you would be required to pay a license fee (which varies depending upon the type of accommodation) besides water charges and electricity charges as per rules of the company.</li>
                    <li>d. Other Allowances                  In addition to the above, you will be entitled to receive such other allowances and benefits, including medical benefits, as are applicable to MDL officers on IDA pay scale.</li>
                </ul>
                </li>
                <div align="right">Cont. 2/-<br />
                XYZ</div>
                <li>4. In case of candidates claiming to be belonging to Scheduled Caste / Scheduled Tribe/ Other Backward Class :             &quot;The appointment is provisional and is subject to the caste/tribe certificate being verified from Prescribed Authority and if the verification reveals that the claim to belong to Scheduled Caste or Scheduled Tribe or Other Backward Class (Not belonging to Creamy layer) as the case may be, is false, the services will be terminated forthwith without assigning any further reasons and without prejudice to such further action as may be taken under the provisions of the Indian Penal Code and other rules, time being in force, for production of false Certificates&quot;.</li>
                <li>5. You will be on probation for a period of one year from the date of joining.</li>
                <li>6. You will be confirmed to the post on your work, ability and conduct being found satisfactory during probation period. However during probation, if your work, ability or conduct is unsatisfactory, your probationary period may be extended or your services may be terminated at any time by giving you one calendar month's notice in writing or salary in lieu of notice.</li>
                <li>7. For any absence on leave without pay for reasons other than hospitalisation up to one month, your probation period shall be extended to that extent. Further, in the case of absence on account of hospitalisation beyond a period of one month, your probation will be extended by that extent.</li>
                <li>8. You are required to become a member of the Mazagon Dock Limited Staff Provident Fund from the date of your joining the Company.</li>
                <li>9. On your joining the Company, you will devote your whole time and attention to the interests of the Company.</li>
                <li>10. You may be required to serve the Company either at Mumbai or at Nhava or elsewhere or any of its Branch Offices, as decided by the Management from time to time.</li>
                <li>11. You will have to work in any shift either within the Yard or outside or external premises or precincts of the establishments with Company's clients, contractor's site etc.</li>
                <li>12. In addition to the functions related to the above post, you will carry out such other functions as may be entrusted to you from time to time by the Management. Your charter of duties will be decided by your superiors from time to time.</li>
                <li>13. You will treat as strictly confidential the affairs of the Company and its customers and will not enter into any speculation or become interested in any business or do any trading on your own account without receiving the Company's permission in writing.</li>
                <li>14. You will be subject to the Supervisory Staff Service Rules, Mazagon Dock Officers' Conduct, Discipline &amp; Appeal Rules and such other rules and regulations as are applicable to officers of the Company and any other amendment made thereof from time to time to the extent applicable to the Officers  of the Company.</li>
                <li>15. While you are on probation you will neither be issued any NOC for attending interview for employment in other organization nor will your application be forwarded.</li>
                <li>16. Please confirm within 15 days of the receipt of this letter whether you are interested to join the above post and whether the above-mentioned terms and conditions are acceptable to you. As a token of acceptance of the above post, pay scale and terms / service conditions, please sign the duplicate copy of this letter and return the same to us.  In case we do not hear from you by the said period, it will be construed that you are not interested in joining our Organization and accordingly, this appointment letter will stand cancelled automatically.</li>
                <div align="right">Cont. 3/-<br />
                XYZ</div>
                <li>17. In case of acceptance of this offer of appointment and receipt of Medical Fitness certificate which will be communicated to you, please note that you are required to join MDL on or before 01 July 2016. In case you fail to join by the said date, your appointment letter shall stand cancelled automatically.</li>
                <li>18. At the time of joining you are advised to bring photocopies of certificates in respect of age, qualification, experience, caste and PWD (if applicable) along with the originals and three passport size photographs.</li>
                <li>19. If any of the declarations made and/or documents furnished by you are found, at any time later on to be false, you will be liable for disciplinary action as per Company's rules, which may result in termination of your services.</li>
            </ul>
            </td>
        </tr>
        <tr>
            <td style="padding:15px 0;border:0;font-family:Arial,Helvetica,sans-serif" bgcolor="#fff" align="center">&nbsp;</td>
            <td style="padding:15px 0;border:0;font-family:Arial,Helvetica,sans-serif" bgcolor="#fff" align="center">
            <p style="font-size:12px;margin:0;color:#000000">Yours faithfully, <br />
            <strong>For MAZAGON DOCK SHIPBUILDERS LIMITED,</strong></p>
            </td>
        </tr>
        <tr>
            <td style="padding:15px 0;border:0;font-family:Arial,Helvetica,sans-serif" bgcolor="#fff" align="center">&nbsp;</td>
            <td style="padding:15px 0;border:0;font-family:Arial,Helvetica,sans-serif" bgcolor="#fff" align="center">
            <p style="font-size:12px;margin:0;color:#000000">(Soumendra K Dalal) <br />
            <strong>CHIEF MANAGER (HR-CR)</strong></p>
            </td>
        </tr>
        <tr>
            <td colspan="2" style="font-family:Tahoma,Helvetica,sans-serif;color:#000;text-align:justify;line-height:16px; padding:20px 25px; background:#fff">N.B.:	A Public Grievance Cell has been set up in the Company. Members of the public having complaints or grievances are advised to contact the Grievance Cell or send their complaints/ grievances to him in writing for redressal.         Copy to: Deputy General Manager (F-OPR)<br />
            <div align="center"><strong>II</strong></div>
            I hereby accept without any reservation the above-mentioned terms of employment, which have been fully understood by me. The original of this appointment letter is in my possession.</td>
        </tr>
        <tr>
            <td style="padding:15px 0;border:0;font-family:Arial,Helvetica,sans-serif" valign="top" bgcolor="#fff" align="center">&nbsp;</td>
            <td style="padding:15px 0;border:0;font-family:Arial,Helvetica,sans-serif" valign="top" bgcolor="#fff" align="center">_________________________<br />
            (SIGNATURE)</td>
        </tr>
        <tr>
            <td style="padding:15px 0;border:0;font-family:Arial,Helvetica,sans-serif" valign="top" bgcolor="#fff" align="center">Date ___/___/2017</td>
            <td style="padding:15px 0;border:0;font-family:Arial,Helvetica,sans-serif" valign="top" bgcolor="#fff" align="center">Full Name _____________________</td>
        </tr>
        <tr>
            <td colspan="2" style="font-family:Tahoma,Helvetica,sans-serif;color:#000;text-align:justify;line-height:16px; padding:20px 25px; background:#fff">&nbsp;</td>
        </tr>
    </tbody>
</table>
</meta>
        </div>
    </form>
</body>
</html>
