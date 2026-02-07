<%@ Page Language="C#" AutoEventWireup="true"  ValidateRequest="true" CodeFile="Application_print.aspx.cs"
    Inherits="Application_print" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Job Application :: Job Portal :: Mazagon Dock Limited</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="js/jquery.min.js"></script>

    <script type="text/javascript" src="js/jquery.tools.min.js"></script>

    <script type="text/javascript" language="javascript">
        function CallPrint(strid) {
            var prtContent = document.getElementById(strid);
            var WinPrint = window.open('', '', 'left=0,top=0,width=1000,height=1000,toolbar=1,scrollbars=1,status=0');
            WinPrint.document.write(prtContent.innerHTML);
            WinPrint.document.close();
            WinPrint.focus();
            WinPrint.print();
            WinPrint.close();
        }
    </script>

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
        .style1
        {
            height: 25px;
        }

        .style2
        {
            height: 30px;
        }

        .break
        {
            page-break-after: always;
        }

        .style3
        {
            width: 288px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <table width="830" border="0" align="center" cellspacing="0" cellpadding="5" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px;">
            <tr>
                <td valign="middle" class="style3">Print Application Form <a onclick="return CallPrint('divApplicantData');" style="cursor: pointer;">
                    <img src="../images/print.png" alt="Print" height="40" align="middle" /></a>

                </td>
                <td>

                    <%--<a href="envelope.aspx">Print Envelope</a>--%>
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <asp:Label ID="lbl_message" Style="float: left;" runat="server" Visible="false" />
                </td>
            </tr>
        </table>
        <div id="divApplicantData">
            <table width="830" border="1" align="center" cellpadding="5" cellspacing="0" bordercolor="#999999"
                style="font-family: Verdana, Geneva, sans-serif; font-size: 12px;">
                <tr>
                    <td colspan="2" align="center" valign="middle" style="font-family: Verdana, Geneva, sans-serif; font-size: 17px;">
                        <strong>Mazagon Dock Shipbuilders Limited</strong><br />
                        Dockyard Road, Mazagon, Mumbai-400 010
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="right" valign="middle">
                        <table width="830" border="0" cellspacing="0" cellpadding="5" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px;">
                            <tr>
                                <td align="right" width="250">REF.NO.MDL / Advertisement No
                                </td>
                                <td align="left">
                                    <strong>
                                        <asp:Label ID="lbl_Adv_ref_no" runat="server" Text=""></asp:Label></strong>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" valign="top">APPLICATION FOR THE POST OF
                                </td>
                                <td align="left" valign="top">
                                    <strong>
                                        <asp:Label ID="lbl_post" runat="server" Text=""></asp:Label></strong>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="right" valign="top">
                        <table width="100%" border="0" cellspacing="0" cellpadding="0" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; line-height: 20px;">
                            <tr>
                                <td width="200" colspan="2" align="left" valign="middle">
                                    <p style="font-family: Verdana; font: 20px; font-style: normal; font-weight: bold">
                                        <strong>To,<br />
                                            ED(HR),<br />
                                            Mazagon Dock Shipbuilders Limited,<br />
                                            Dockyard Road,<br />
                                            Mazagon, Mumbai-400010.</strong>
                                </td>
                                <td width="650" align="right">
                                    <asp:ImageButton ID="img_photo" runat="server" Width="100" Height="100" /><br />
                                    <strong>Job Registration Number. :
                                    <asp:Label ID="Reg_no" runat="server" Text=""></asp:Label></strong>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td width="200" align="right" valign="top">Name in Full
                    </td>
                    <td width="645" align="left" valign="top">
                        <asp:Label ID="lbl_Name" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" valign="top">Father's Name
                    </td>
                    <td align="left" valign="top">
                        <asp:Label ID="lbl_fname" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right" valign="top">Date of Birth
                    </td>
                    <td align="left" valign="top">
                        <strong>
                            <asp:Label ID="lbl_dob" runat="server" Text=""></asp:Label></strong><strong>
                                <asp:Label ID="lbl_ageOn" runat="server" Text=""></asp:Label></strong>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="left" valign="top">
                        <table width="830" border="0" cellpadding="5" cellspacing="0" bordercolor="#999999"
                            style="font-family: Verdana, Geneva, sans-serif; font-size: 12px;">
                            <tr>
                                <td width="190" align="right">Religion :
                                </td>
                                <td width="220" align="left">
                                    <asp:Label ID="lbl_religion" runat="server" Text=""></asp:Label>
                                </td>
                                <td width="205" align="right">Category:
                                </td>
                                <td width="205" align="left">
                                    <asp:Label ID="lbl_category" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">Physical Disability:
                                </td>
                                <td align="left">OH:<asp:Label ID="lbl_phy_dis_OH" runat="server" Text=""></asp:Label>
                                    &nbsp; VH:<asp:Label ID="lbl_phy_disVH" runat="server" Text=""></asp:Label>
                                    &nbsp; HH:<asp:Label ID="lbl_phy_disHH" runat="server" Text=""></asp:Label>
                                </td>
                                <td align="right">% Disability:
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbl_dis_perc" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" class="style1">Age Relaxation Sought:
                                </td>
                                <td colspan="3" align="left" class="style1">
                                    <asp:Label ID="lbl_age_rex_sought" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">Nationality:
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbl_nationality" runat="server" Text=""></asp:Label>
                                </td>
                                <td align="right">State of Domicile:
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbl_stateOfDomicile" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">Gender:
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbl_gender" runat="server" Text=""></asp:Label>
                                </td>
                                <td align="right">Marital Status:
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbl_marital_sts" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr id="tr_husband" runat="server">
                                <td align="right">Husband's Name:
                                </td>
                                <td colspan="3" align="left">
                                    <asp:Label ID="lbl_husband_name" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">Are you an Ex-serviceman:
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbl_ex_service" runat="server"></asp:Label>
                                    <asp:Label ID="lbl_exp" runat="server" Visible="false">, Experience In Defence(Years) : </asp:Label>
                                    <asp:Label ID="lbl_exservicemanexprience" runat="server" Visible="false"></asp:Label>
                                </td>
                                <td align="right">Are you an employee of MDL:
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbl_mdl_emp" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">Correspondence Address:
                                </td>
                                <td colspan="3" align="left">
                                    <asp:Label ID="lbl_corre_add" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">City:
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbl_city" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">Pin code:
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbl_pin" runat="server" Text=""></asp:Label>
                                </td>
                                <td align="right">State:
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbl_state" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">Contact Number:
                                </td>
                                <td align="left">(Office):
                                <asp:Label ID="lbl_office_no" runat="server" Text=""></asp:Label>
                                </td>
                                <td align="left">(Resi.) :<asp:Label ID="lbl_resi_no" runat="server" Text=""></asp:Label>
                                </td>
                                <td align="left">(Mobile):
                                <asp:Label ID="lbl_mobile_no" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">Nearest Railway Station:
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbl_near_ralways" runat="server" Text=""></asp:Label>
                                </td>
                                <td align="left">&nbsp;
                                </td>
                                <td align="left">&nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td align="right">Personal Email:
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbl_email" runat="server" Text=""></asp:Label>
                                </td>
                                <td align="right">Alternate Email:
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbl_alter_email" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">Employment Exchange No.:
                                </td>
                                <td align="left">
                                    <asp:Label ID="lbl_emp_exchange_no" runat="server" Text=""></asp:Label>
                                </td>
                                <td align="right" valign="top">
                                    <asp:Label ID="lbl_Gate_reg" Text="GATE Registration No. :" runat="server" Visible="false" />
                                </td>
                                <td align="left" valign="top">
                                    <asp:Label ID="lbl_Gate_reg_no" class="width130" runat="server" Visible="false" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4" align="left">
                                    <strong>Educational Qualification</strong>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4" align="left">
                                    <table width="830" border="1" cellpadding="5" cellspacing="1" bgcolor="#efefef" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px;">
                                        <tr>
                                            <td height="30" width="100" align="center" valign="top">
                                                <strong>Name of exam/ course</strong>
                                            </td>
                                            <td width="150" align="center" valign="top">
                                                <strong>University/ Institute/ Board</strong>
                                            </td>
                                            <td width="100" align="center" valign="top">
                                                <strong>Degree</strong>
                                            </td>
                                            <td width="100" align="center" valign="top">
                                                <strong>Specialization</strong>
                                            </td>
                                            <td width="100" align="center" valign="top">
                                                <strong>Date of Passing</strong>
                                            </td>
                                            <td width="50" align="center" valign="top">
                                                <strong>Course
                                                <br />
                                                    Duration</strong>
                                            </td>
                                            <td width="100" align="center" valign="top">
                                                <strong>Type of Course</strong>
                                            </td>
                                            <td width="50" align="center" valign="top">
                                                <strong>Grade</strong>
                                            </td>
                                            <td width="50" align="center" valign="top">
                                                <strong>%</strong>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="30" align="left" valign="top" bgcolor="#FFFFFF">SSC/10<sup>th</sup></td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_ssc_institute" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_ssc_name" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_ssc_sp" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_ssc_pass_date" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_ssc_duration" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_ssc_type" runat="server" Text="" />
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_ssc_grade" runat="server" Text="" />
                                            </td>
                                            <td align="right" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_ssc_per" runat="server" Text="" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="30" align="left" valign="top" bgcolor="#FFFFFF">HSC/12<sup>th</sup>/Diploma</td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_hsc_institute" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_hsc_name" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_hsc_sp" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_hsc_pass_date" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_hsc_duration" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_hsc_type" runat="server" Text="" />
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_hsc_grade" runat="server" Text="" />
                                            </td>
                                            <td align="right" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_hsc_per" runat="server" Text="" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="30" align="left" valign="top" bgcolor="#FFFFFF">Degree
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_degree_univ" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_ug_name" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_ug_sp" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_ug_pass_date" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_ug_duration" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_ug_type" runat="server" Text="" />
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_ug_grade" runat="server" Text="" />
                                            </td>
                                            <td align="right" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_ug_per" runat="server" Text="" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left" valign="top" bgcolor="#FFFFFF" class="style2">Post Graduation
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF" class="style2">
                                                <asp:Label ID="lbl_pg_univ" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF" class="style2">
                                                <asp:Label ID="lbl_pg_name" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF" class="style2">
                                                <asp:Label ID="lbl_pg_sp" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF" class="style2">
                                                <asp:Label ID="lbl_pg_pass_date" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF" class="style2">
                                                <asp:Label ID="lbl_pg_duration" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF" class="style2">
                                                <asp:Label ID="lbl_pg_type" runat="server" Text="" />
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF" class="style2">
                                                <asp:Label ID="lbl_pg_grade" runat="server" Text="" />
                                            </td>
                                            <td align="right" valign="top" bgcolor="#FFFFFF" class="style2">
                                                <asp:Label ID="lbl_pg_per" runat="server" Text="" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="30" align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_others_course" runat="server" Text=""></asp:Label><br />
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_others_univ" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_others_name" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_others_sp" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_others_pass_date" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_others_duration" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_others_type" runat="server" Text="" />
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_others_grade" runat="server" Text="" />
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_others_per" runat="server" Text="" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">Academic related other information:
                                </td>
                                <td colspan="3" align="left">
                                    <asp:Label ID="lbl_edu_qua_other" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4" align="center">
                                    <strong>Work Experience</strong>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4" align="left">
                                    <table width="100%" border="1" cellpadding="5" cellspacing="1" bgcolor="#efefef"
                                        style="font-family: Verdana, Geneva, sans-serif; font-size: 12px;">
                                        <tr>
                                            <td width="200" rowspan="2" align="center" valign="top">
                                                <strong>Company Name
                                        <br />
                                                    &
                                        <br />
                                                    Address</strong>
                                            </td>
                                            <td width="100" rowspan="2" align="center" valign="top">
                                                <strong>Type of Company</strong>
                                            </td>
                                            <td width="100" rowspan="2" align="center" valign="top">
                                                <strong>Salary Band / Pay Scale</strong>
                                            </td>
                                            <td width="150" rowspan="2" align="center" valign="top">
                                                <strong>Designation</strong>
                                            </td>
                                            <td width="100" rowspan="2" align="center" valign="top">
                                                <strong>Current Employer</strong>
                                            </td>
                                            <td width="200" colspan="2" align="center" valign="top">
                                                <strong>Duration</strong>
                                            </td>
                                            <td width="100" rowspan="2" align="center" valign="top">
                                                <strong>Job Profile</strong>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="150" align="center" valign="top" bgcolor="#EFEFEF">From
                                            </td>
                                            <td width="150" align="center" valign="top" bgcolor="#EFEFEF">To
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="30" align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_company_name1" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_company_type1" runat="server" Text=""></asp:Label>
                                                <br />
                                                <asp:Label ID="lbl_turnover_company1" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_payscale1" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_designation1" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_curr_emp1" runat="server"></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_from1" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_to1" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_job_profile1" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="30" align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_company_name2" runat="server" Text=""></asp:Label>

                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_company_type2" runat="server" Text=""></asp:Label>
                                                <br />
                                                <asp:Label ID="lbl_turnover_company2" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_payscale2" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_designation2" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_curr_emp2" runat="server"></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_from2" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_to2" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_job_profile2" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="30" align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_company_name3" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_company_type3" runat="server" Text=""></asp:Label>
                                                <br />
                                                <asp:Label ID="lbl_turnover_company3" runat="server" Text=""></asp:Label>

                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_payscale3" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_designation3" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_curr_emp3" runat="server"></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_from3" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_to3" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_job_profile3" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="30" align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_company_name4" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_company_type4" runat="server" Text=""></asp:Label>
                                                <br />
                                                <asp:Label ID="lbl_turnover_company4" runat="server" Text=""></asp:Label>

                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_payscale4" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_designation4" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_curr_emp4" runat="server"></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_from4" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_to4" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_job_profile4" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="30" align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_company_name5" runat="server" Text=""></asp:Label>

                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_company_type5" runat="server" Text=""></asp:Label>
                                                <br />
                                                <asp:Label ID="lbl_turnover_company5" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_payscale5" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_designation5" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_curr_emp5" runat="server"></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_from5" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_to5" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_job_profile5" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="30" align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_company_name6" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_company_type6" runat="server" Text=""></asp:Label>
                                                <br />
                                                <asp:Label ID="lbl_turnover_company6" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_payscale6" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_designation6" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_curr_emp6" runat="server"></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_from6" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_to6" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_job_profile6" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td height="30" align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_company_name7" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_company_type7" runat="server" Text=""></asp:Label>
                                                <br />
                                                <asp:Label ID="lbl_turnover_company7" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_payscale7" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_designation7" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_curr_emp7" runat="server"></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_from7" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="center" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_to7" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                <asp:Label ID="lbl_job_profile7" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="right">Work experience related other information:
                                </td>
                                <td colspan="3" align="left">
                                    <asp:Label ID="lbl_work_other" runat="server" Text=""></asp:Label>
                                </td>
                            </tr>
                            <tr id="bank" runat="server">
                                <td colspan="4" align="center">
                                    <table width="99%" border="0" cellspacing="0" cellpadding="5" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px;">
                                        <tr>
                                            <td colspan="4" align="center"><b>Bank Transaction</b></td>
                                        </tr>
                                        <tr>
                                            <td align="right" valign="middle">Branch Code:
                                            </td>
                                            <td align="left" valign="top">
                                                <asp:Label ID="lbl_bank_name" runat="server" Text=""></asp:Label>
                                            </td>
                                            <td align="right" valign="middle">Branch Name:
                                            </td>
                                            <td align="left" valign="top">
                                                <asp:Label ID="lbl_branch_name" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" valign="middle">Journal Number:
                                            </td>
                                            <td align="left" valign="top">
                                                <asp:Label ID="lbl_dd_no" runat="server"></asp:Label>
                                            </td>
                                            <td align="right" valign="middle">Date of Remittance:
                                            </td>
                                            <td align="left" valign="top">
                                                <asp:Label ID="lbl_dd_date" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="right" valign="middle">Transaction Amount:
                                            </td>
                                            <td align="left" valign="top">
                                                <strong>
                                                    <asp:Label ID="dd_amount" runat="server" Text=""></asp:Label>&nbsp;INR </strong>
                                            </td>
                                            <td align="right" valign="top">&nbsp;
                                            </td>
                                            <td align="left" valign="top">&nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td align="right" valign="top">
                                    <strong>Test Center :</strong>
                                </td>
                                <td><asp:Label ID="lblTest_Center" runat="server" Text=""></asp:Label></td>
                            </tr>
                            <tr>
                                <td colspan="4" align="center" valign="top">
                                    <strong>Signature</strong>
                                </td>
                            </tr>
                            <tr>
                                <td width="650" colspan="4" align="left">
                                    <asp:ImageButton ID="img_sign" runat="server" Width="100" Height="100" /><br />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4" align="center" valign="top">
                                    <strong>Declaration</strong>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4" align="left" valign="top" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; line-height: 22px;">I hereby certify that the above information furnished is correct to the best of
                    my knowledge and belief. I have not suppressed any material fact or factual information.
                    I also declare that if I do not satisfy the eligibility criteria according to the
                    advertisement , my candidature will be rejected / services terminated even after
                    permanent employment without giving any notice or reasons thereof.
                    <br />
                                    <br />
                                    I hereby certify that I am satisfying the eligibility criteria for the post applied
                    in terms of the required criteria in respect of age, Educational Qualification,
                    Experience, etc.
                                </td>
                            </tr>
                            <tr>
                                <td colspan="4" align="right" valign="top">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="5" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; line-height: 22px;">
                                        <tr>
                                            <td colspan="2" height="40px" align="left">SIGNATURE OF THE CANDIDATE
                                            </td>
                                        </tr>
                                        <tr>
                                            <td width="50%" align="left">Place :
                                            </td>
                                            <td align="left">Date :&nbsp;&nbsp;
                                <asp:Label ID="lbl_app_sub_date" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
        </div>
        <p>&nbsp;
            
        </p>
    </form>
</body>
</html>
