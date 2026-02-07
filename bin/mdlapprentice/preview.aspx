<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="true" CodeFile="preview.aspx.cs"
    Inherits="preview" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Job Application :: Job Portal :: Mazagon Dock Limited</title>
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
    <style type="text/css">
        .style1 {
            height: 25px;
        }

        .style2 {
            height: 30px;
        }

        .break {
            page-break-after: always;
        }

        .colored-table th {
            background: #efefef;
        }

        .button {
            display: inline-block;
            padding: 7px 20px;
            color: #fff;
            text-decoration: none;
            cursor: pointer;
            border: 1px solid #35528e;
            border-radius: 4px;
            background: #6c97f3;
            background: -moz-linear-gradient(top, #6c97f3 0%, #4d70b9 46%, #35528e 100%);
            background: -webkit-linear-gradient(top, #6c97f3 0%,#4d70b9 46%,#35528e 100%);
            background: linear-gradient(to bottom, #6c97f3 0%,#4d70b9 46%,#35528e 100%);
            filter: progid:DXImageTransform.Microsoft.gradient( startColorstr='#6c97f3', endColorstr='#35528e',GradientType=0 );
        }
    </style>
    <style type="text/css">
        #divApplicantData {
            position: relative;
        }

            #divApplicantData #watermark {
                color: #d0d0d0;
                font-size: 80px;
                -webkit-transform: rotate(-45deg);
                -moz-transform: rotate(-45deg);
                position: absolute;
                z-index: -1;
                top: 3%;
                left: 10%;
                right: 20%;
                opacity: 0.4;
                font-weight: bold;
            }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table width="1250" border="0" align="center" cellpadding="0" cellspacing="0">
                <tr>
                    <td align="right" valign="top" style="padding-top: 20px;">
                        <asp:Button ID="btnDownloadpdf" runat="server" Text="Print Form" OnClientClick="return CallPrint('divApplicantData');" CssClass="button" />
                    </td>
                </tr>
                <tr>
                    <td align="left" valign="top" style="padding-top: 20px; padding-bottom: 20px;">
                        <asp:Label ID="lblmessage" runat="server" Visible="false"></asp:Label>
                        <div id="divAllForm" runat="server">
                            <div id="divclose" runat="server">
                                <%-- <br />
                                &nbsp;&nbsp; <a href="#" onclick="window.history.back();">Back</a>--%>
                            </div>
                            <br />
                            <br />
                            <div id="divApplicantData" runat="server">
                                <div id="watermark" runat="server">
                                    <p align="center">Preview </p>
                                    <p align="center">(Incomplete Application)</p>
                                </div>
                                <table width="830" border="1" align="center" cellpadding="5" cellspacing="0" bordercolor="#999999"
                                    style="font-family: Verdana, Geneva, sans-serif; font-size: 12px;">
                                    <tr>
                                        <td colspan="2" align="center" valign="middle" style="font-family: Verdana, Geneva, sans-serif; font-size: 17px;">
                                            <strong>Mazagon Dock Shipbuilders Limited.<br />
                                                Dockyard Road, Mumbai - 400010</strong>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="right" valign="middle">
                                            <table width="830" border="0" cellspacing="0" cellpadding="5" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px;">
                                                <tr>
                                                    <td align="left" width="250"><strong>REF. MDL Advertisement No</strong>
                                                    </td>
                                                    <td align="left">
                                                        <strong>
                                                            <asp:Label ID="lbl_Adv_ref_no" runat="server" Text=""></asp:Label></strong>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="top"><strong>APPLICATION FOR THE POST OF</strong>
                                                    </td>
                                                    <td align="left" valign="top">
                                                        <strong>
                                                            <asp:Label ID="lbl_post" runat="server" Text=""></asp:Label></strong>
                                                    </td>
                                                </tr>
                                                <tr>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="right" valign="top">
                                            <table width="100%" border="0" cellspacing="0" cellpadding="0" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; line-height: 22px;">
                                                <tr>
                                                    <td width="300" align="left">
                                                        <strong>To,<br />
                                                            AGM (ATS/MET) </strong>
                                                        <br />
                                                        Apprentice Training School,<br />
                                                        Gate No 09, Alcock Yard,<br />
                                                        Mazagon Dock Shipbuilders Limited,<br />
                                                        Dock Yard Road, Mumbai - 400010
                                                    </td>
                                                    <td width="650" align="right">
                                                        <%-- <asp:Image ID="img_photo" runat="server" Width="100" Height="100" />--%>
                                                        <%--       <asp:Image ID="img_photo" runat="server" Width="100" Height="100" Visible="true"  />       --%>
                                                        <img id="img_photo" runat="server" height="100" width="100" align="right" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td width="200" align="right" valign="top"><strong>Application Number</strong>
                                        </td>
                                        <td width="645" align="left" valign="top">
                                            <asp:Label ID="lblJobRegistrationNumber" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr id="tr_NATS" runat="server" visible="false">
                                        <td width="200" align="right" valign="top"><strong>NATS Portal Enrolment ID</strong>
                                        </td>
                                        <td width="645" align="left" valign="top">
                                            <asp:Label ID="lbl_enrollment" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td width="200" align="right" valign="top"><strong>Name in Full</strong>
                                        </td>
                                        <td width="645" align="left" valign="top">
                                            <asp:Label ID="lbl_Name" runat="server" Text=""></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" valign="top"><strong>Father's Name</strong>
                                        </td>
                                        <td align="left" valign="top">
                                            <asp:Label ID="lbl_fname" runat="server" Text=""></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" valign="top"><strong>Date of Birth</strong>
                                        </td>
                                        <td colspan="3">
                                            <asp:Label ID="lbl_dob" runat="server" Text=""></asp:Label>
                                            <div id="div_lblAge" runat="server" style="float: right">
                                                <strong>Age As 
                                            <asp:Label ID="lbl_ageOn" runat="server" Text="1111"></asp:Label>
                                                </strong>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="left" valign="top">
                                            <table width="100%" border="0" cellpadding="5" cellspacing="0" bordercolor="#999999"
                                                style="font-family: Verdana, Geneva, sans-serif; font-size: 12px;">
                                                <tr>
                                                    <td width="27%" align="right"><strong>Religion :</strong>
                                                    </td>
                                                    <td width="25%" align="left">
                                                        <asp:Label ID="lbl_religion" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td width="25%" align="right"><strong>Category :</strong>
                                                    </td>
                                                    <td width="23%" align="left">
                                                        <asp:Label ID="lbl_category" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right"><strong>Is Person With Disability :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_IsPerson_With_Disability" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_physicalDisabilityType" runat="server" visible="false">
                                                    <td align="right"><strong>Physical Disability Type :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_phy_disability" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_percentageDisability" runat="server" visible="false">
                                                    <td align="right"><strong>% Disability :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_dis_perc" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right" class="style1"><strong>Age Relaxation Sought :</strong>
                                                    </td>
                                                    <td colspan="3" align="left" class="style1">
                                                        <asp:Label ID="lbl_age_rex_sought" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right"><strong>Nationality :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_nationality" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td align="right"><strong>State of Domicile :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_stateOfDomicile" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right"><strong>Gender :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_gender" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td align="right"><strong>Marital Status :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_marital_sts" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_husband" runat="server" visible="false">
                                                    <td align="right"><strong>Husband's Name :</strong>
                                                    </td>
                                                    <td colspan="3" align="left">
                                                        <asp:Label ID="lbl_husband_name" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_AFC" runat="server" visible="false">
                                                    <td align="right"><strong>Are you an AFC :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_AFC" runat="server"></asp:Label>
                                                    </td>
                                                    <td align="right" runat="server" id="td_test_text"><strong>Test Center :</strong>
                                                    </td>
                                                    <td align="left" runat="server" id="td_test_center">
                                                        <asp:Label ID="lbl_TestCenter" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_ex_Servicemen_status" runat="server" visible="false">
                                                    <td align="right"><strong>Ex-serviceman Status :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_ex_Servicemen_Status" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_ex_Servicemen_date_of_retierment" runat="server" visible="false">
                                                    <td align="right"><strong>Ex-serviceman Date of Retierment :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_ex_Service_DateOfRetirement" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_get_regi_no" runat="server" visible="false">
                                                    <td align="right" valign="top"><strong>
                                                        <asp:Label ID="lbl_Gate_reg" Text="GATE Registration No.:" runat="server" /></strong>
                                                    </td>
                                                    <td align="left" valign="top">
                                                        <asp:Label ID="lbl_Gate_reg_no" class="width130" runat="server" />
                                                    </td>
                                                </tr>
                                                <tr id="tr_extra_field1" runat="server" visible="false">
                                                    <td align="right" valign="top">
                                                        <strong>
                                                            <asp:Label ID="lbl_field1_Name" runat="server" /></strong>
                                                    </td>
                                                    <td align="left" valign="top">
                                                        <asp:Label ID="lbl_field1data" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_extra_field2" runat="server" visible="false">
                                                    <td align="right" valign="top">
                                                        <strong>
                                                            <asp:Label ID="lbl_field2_Name" runat="server" /></strong>
                                                    </td>
                                                    <td align="left" valign="top">
                                                        <asp:Label ID="lbl_field2data" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_extra_field3" runat="server" visible="false">
                                                    <td align="right" valign="top">
                                                        <strong>
                                                            <asp:Label ID="lbl_field3_Name" runat="server" /></strong>
                                                    </td>
                                                    <td align="left" valign="top">
                                                        <asp:Label ID="lbl_field3data" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_extra_field4" runat="server" visible="false">
                                                    <td align="right" valign="top">
                                                        <strong>
                                                            <asp:Label ID="lbl_field4_Name" runat="server" /></strong>
                                                    </td>
                                                    <td align="left" valign="top">
                                                        <asp:Label ID="lbl_field4data" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_extra_field5" runat="server" visible="false">
                                                    <td align="right" valign="top">
                                                        <strong>
                                                            <asp:Label ID="lbl_field5_Name" runat="server" /></strong>
                                                    </td>
                                                    <td align="left" valign="top">
                                                        <asp:Label ID="lbl_field5data" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" colspan="4">
                                                        <hr style="border: 0; border-bottom: 1px solid #999; height: 1px;" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" colspan="4"><strong>Correspondence Address</strong>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right"><strong>Line 1 :</strong>
                                                    </td>
                                                    <td colspan="3">
                                                        <asp:Label ID="lbl_line1" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right"><strong>Line 2 :</strong>
                                                    </td>
                                                    <td colspan="3">
                                                        <asp:Label ID="lbl_line2" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="trLine3" runat="server" visible="false">
                                                    <td align="right"><strong>Line 3 :</strong>
                                                    </td>
                                                    <td colspan="3">
                                                        <asp:Label ID="lbl_line3" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="trcity" runat="server" visible="false">
                                                    <td align="right"><strong>City :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_city" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="trState" runat="server" visible="false">
                                                    <td align="right"><strong>State :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_state" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="trPinCode" runat="server" visible="false">
                                                    <td align="right"><strong>Pin code :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_pin" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td align="right"><strong>Mobile Number :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_mobile_no" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td align="right" id="tdAltMobileNo" runat="server"><strong>Alternate Mobile Number :</strong>
                                                    </td>
                                                    <td align="left" id="tdAltMobileNoText" runat="server">
                                                        <asp:Label ID="lbl_alt_mobile_no" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right"><strong>Personal Email :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_email" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td align="right" id="tdAltEmail" runat="server"><strong>Alternate Email :</strong>
                                                    </td>
                                                    <td align="left" id="tdAltEmailText" runat="server">
                                                        <asp:Label ID="lbl_alter_email" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_Driving_lincence" runat="server" visible="false">
                                                    <td align="right"><strong>Driving Lincence :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_drivinglincence" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_emp_exchange_no" runat="server" visible="false">
                                                    <td align="right"><strong>Employment Exchange No. :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_emp_exchange_no" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" colspan="4">
                                                        <hr style="border: 0; border-bottom: 1px solid #999; height: 1px;" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="left">
                                                        <strong>Educational Qualification</strong>
                                                    </td>
                                                </tr>
                                                <tr id="tr_InstructorPostApplied" runat="server" visible="false">
                                                    <td colspan="4" align="left">
                                                        <strong>Post Applied for:</strong>
                                                        <asp:Label ID="ddl_InstructorPostApplied" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="left">
                                                        <table width="100%" border="1" cellpadding="5" cellspacing="0" bgcolor="#efefef" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border-collapse: collapse; border: 1px solid #ccc;">
                                                            <tr>
                                                                <td height="30" width="100" align="center" valign="middle">
                                                                    <strong>Name of exam/ course</strong>
                                                                </td>
                                                                <td width="150" align="center" valign="middle">
                                                                    <strong>University/ Institute/ Board</strong>
                                                                </td>
                                                                <td width="100" align="center" valign="middle" id="td_admission" runat="server">
                                                                    <strong>Year of Admission</strong>
                                                                </td>
                                                                <td width="100" align="center" valign="middle">
                                                                    <strong>Year of Passing</strong>
                                                                </td>
                                                                <td width="50" valign="top" id="td_subject" runat="server" visible="false">
                                                                    <strong>Subject</strong>
                                                                </td>
                                                                <td width="50" valign="top" id="td_obtainedmarks" runat="server" visible="false">
                                                                    <strong>Marks Obtained</strong>
                                                                </td>
                                                                <td width="50" valign="top" id="td_totalmarks" runat="server" visible="false">
                                                                    <strong>Total Marks</strong>
                                                                </td>
                                                                <td width="50" align="center" valign="middle">
                                                                    <strong>% of Marks</strong>
                                                                </td>
                                                                <td width="50" align="center" valign="middle">
                                                                    <strong>
                                                                        <asp:Label ID="lbl_Course" runat="server" Text="Type of Course"></asp:Label></strong>
                                                                </td>
                                                                <td width="100" align="center" valign="middle">
                                                                    <strong>
                                                                        <asp:Label ID="lbl_class" runat="server" Text="Class / Div."></asp:Label></strong>
                                                                </td>
                                                                <td width="50" align="center" valign="middle" id="td_attempt" runat="server" visible="false">
                                                                    <strong>
                                                                        <asp:Label ID="lbl_attempt" runat="server" Text="Whether Passed in first attempt"></asp:Label></strong>
                                                                </td>
                                                                <td width="100" align="center" valign="middle" id="td_trade" runat="server">
                                                                    <strong>
                                                                        <asp:Label ID="lbl_trade" runat="server" Text="Trade Applied For"></asp:Label></strong>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_VIII" runat="server" visible="false">
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">8<sup>th</sup>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtVIII_Institute" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtVIII_Admission" runat="server" Text="NA"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtVIII_Passing" runat="server" Text="NA"></asp:Label>
                                                                </td>

                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtVIII_Marks" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlVIII_Mode" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlVIII_graduationGrade" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="tdVIII_attempt" runat="server">
                                                                    <asp:Label ID="ddlVIII_PassedAttempt" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="tdVIII_trade" runat="server">
                                                                    <asp:Label ID="ddlVIII_Trade" runat="server" Text=""></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_SSC" runat="server" visible="false">
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">SSC/10<sup>th</sup>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtSSC_Institute" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_sscadmission" runat="server">
                                                                    <asp:Label ID="txtSSC_Admission" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtSSC_Passing" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_sscsubject" runat="server" visible="false">
                                                                    <asp:Label ID="txtSSC_Subject" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_sscObtainedmarks" runat="server" visible="false">
                                                                    <asp:Label ID="txtSSC_obtainedMarks" runat="server" Text=""></asp:Label>                                        
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF" id="td_sscTotalmarks" runat="server" visible="false">
                                                                <asp:Label ID="txtSSC_TotalMarks" runat="server" Text=""></asp:Label>
                                                                </td>                                    
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtSSC_Marks" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlSSC_Mode" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlSSC_graduationGrade" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="tdSSC_attempt" runat="server">
                                                                    <asp:Label ID="ddlSSC_PassedAttempt" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="tdSSC_trade" runat="server">
                                                                    <asp:Label ID="ddlSSC_Trade" runat="server" Text="" />
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_HSC" runat="server" visible="false">
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">HSC
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtHSC_Institute" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_HSCAdmission" runat="server">
                                                                    <asp:Label ID="txtHSC_Admission" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtHSC_Passing" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_HSCSubject" runat="server" visible="false">
                                                                    <asp:Label ID="txtHSC_Subject" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtHSC_Marks" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlHSC_Mode" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlHSC_graduationGrade" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td" runat="server">
                                                                    <asp:Label ID="ddlHSC_PassedAttempt" runat="server" Text="" Visible="false" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td6" runat="server">
                                                                    <asp:Label ID="ddlHSC_Trade" runat="server" Text="" Visible="false" />
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_ITI" runat="server" visible="false">
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ITI" runat="server" Text="ITI"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtITI_Institute" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_ITIAdmission" runat="server">
                                                                    <asp:Label ID="txtITI_Admission" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtITI_Passing" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_ITISubject" runat="server" visible="false">
                                                                    <asp:Label ID="txt_ITISubject" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_ITIObtainedmarks" runat="server" visible="false">
                                                                    <asp:Label ID="txtITI_obtainedMarks" runat="server" Text=""></asp:Label>                                        
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF" id="td_ITITotalmarks" runat="server" visible="false">
                                                                <asp:Label ID="txtITI_TotalMarks" runat="server" Text=""></asp:Label>
                                                                </td> 
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtITI_Marks" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlITI_Mode" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlITI_graduationGrade" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="tdITI_Attempt" runat="server">
                                                                    <asp:Label ID="ddlITI_PassedAttempt" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_ITI_trade" runat="server">
                                                                    <asp:Label ID="ddlITI_Trade" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="tdITI_Experience" runat="server" visible="false">
                                                                    <asp:Label ID="ddlITI_Experience" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="tdITI_ExpYears" runat="server" visible="false">
                                                                    <asp:Label ID="txtITI_ExperienceYears" runat="server" Text="" />
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Diploma" runat="server" visible="false">
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Diploma" runat="server" Text="Diploma"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtDiploma_Institute" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_DiplomaAdmission" runat="server">
                                                                    <asp:Label ID="txtDiploma_Admission" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtDiploma_Passing" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_diplomaSubject" runat="server" visible="false">
                                                                    <asp:Label ID="txt_DiplomaSubject" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtDiploma_Marks" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlDiploma_Mode" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlDiploma_Grade" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_DiplomaPassedAttempt" runat="server">
                                                                    <asp:Label ID="ddlDiploma_PassedAttempt" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="tdDiploma_Trade" runat="server">
                                                                    <asp:Label ID="ddlDiploma_Trade" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_DiplomaExperience" runat="server" visible="false">
                                                                    <asp:Label ID="ddlDiploma_Experience" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_DiplomaExpYears" runat="server" visible="false">
                                                                    <asp:Label ID="txtDiploma_ExpYears" runat="server" Text="" />
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Graduation" runat="server" visible="false">
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddl_graduation" runat="server" Text="" />
                                                                    <asp:Label ID="lblGraduation" runat="server" Text="Graduation" Visible="false"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtgraduation_Institute" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_GradAdmission" runat="server">
                                                                    <asp:Label ID="txtgraduation_Admission" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtgraduation_Passing" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_GradSubject" runat="server" visible="false">
                                                                    <asp:Label ID="txt_gradSubject" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtgraduation_Marks" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlgraduation_Mode" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlgraduation_Grade" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_GradAttempt" runat="server">
                                                                    <asp:Label ID="ddlGraduation_PassedAttempt" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="tdGraduaction_trade" runat="server">
                                                                    <asp:Label ID="ddlGraduation_Trade" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_GradExperience" runat="server" visible="false">
                                                                    <asp:Label ID="ddlGraduation_Experience" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" id="td_GradExpYears" runat="server" visible="false">
                                                                    <asp:Label ID="txtGraduation_ExpYears" runat="server" Text="" />
                                                                </td>
                                                            </tr>
                                                            <%--<tr id="tr_Instructor" runat="server" visible="false">
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">Instructor on Contract
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtInstructor_Institute" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtInstructor_Admission" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtInstructor_Passing" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtInstructor_Marks" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlInstructor_Mode" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlInstructor_Grade" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlInstructor_PassedAttempt" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlInstructor_Trade" runat="server" Text="" />
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Excellence" runat="server" visible="false">
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">Center of Excellence
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtExcellence_Institute" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtExcellence_Admission" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtExcellence_Passing" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txtExcellence_Marks" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlExcellence_Mode" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlExcellence_Grade" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlExcellence_PassedAttempt" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlExcellence_Trade" runat="server" Text="" />
                                                                </td>
                                                            </tr>--%>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr id="tr_lblAdditionalInfo" runat="server">
                                                    <td colspan="4" align="left">
                                                        <strong>Additional Educational Qualification (If Any)</strong>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="left">
                                                        <table width="100%" border="1" cellpadding="5" cellspacing="0" bgcolor="#efefef" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border-collapse: collapse; border: 1px solid #ccc;">
                                                            <tr id="tr_AdditionalInfo" runat="server">
                                                                <td height="30" width="100" align="center" valign="middle">
                                                                    <strong>Name of exam/ course</strong>
                                                                </td>
                                                                <td width="150" align="center" valign="middle">
                                                                    <strong>University/ Institute/ Board</strong>
                                                                </td>
                                                                <td width="100" align="center" valign="middle">
                                                                    <strong>Passing Date</strong>
                                                                </td>

                                                                <td width="100" align="center" valign="middle">
                                                                    <strong>% of Marks</strong>
                                                                </td>
                                                                <td width="100" align="center" valign="middle">
                                                                    <strong>Type of Course</strong>
                                                                </td>
                                                                <td width="50" align="center" valign="middle"><strong>Class / Div</strong>
                                                                </td>
                                                                <td width="100" align="center" valign="middle">
                                                                    <strong>Subject / Trade</strong>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_AdditionalEducation" runat="server">
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txt_AddExam" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txt_AddInstitute" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txt_AddPassing" runat="server" Text="" />
                                                                </td>

                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txt_AddMarks" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddl_Mode" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlAddExam1_graduationGrade" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txt_AddTrade" runat="server" Text="" />
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_AdditionalEducation2" runat="server">
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txt_AddExam2" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txt_AddInstitute2" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txt_AddPassing2" runat="server" Text="" />
                                                                </td>

                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txt_AddMarks2" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddl_Mode2" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="ddlAddExam2_graduationGrade" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="txt_AddTrade2" runat="server" Text="" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr id="trAcademic_OtherInfo" runat="server" visible="false">
                                                    <td align="left" colspan="4">
                                                        <strong>Academic related other information :</strong><br />
                                                        <br />
                                                        <asp:Label ID="lbl_edu_qua_other" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" colspan="4">
                                                        <hr style="border: 0; border-bottom: 1px solid #999; height: 1px;" />
                                                    </td>
                                                </tr>
                                                <tr id="tr_lblParentInfo" runat="server">
                                                    <td colspan="4" align="left">
                                                        <strong>Parent Info</strong>
                                                    </td>
                                                </tr>
                                                <tr id="tr_ParentInfo" runat="server">
                                                    <td colspan="4">
                                                        <table width="100%">
                                                            <tr>
                                                                <td width="50%" id="td_FatherInfo" runat="server">
                                                                    <table width="100%" border="1" cellpadding="5" cellspacing="0" bgcolor="#efefef" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border-collapse: collapse; border: 1px solid #ccc;">
                                                                        <tr>
                                                                            <td align="center" colspan="2"><strong>Father Info</strong>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td valign="top" bgcolor="#FFFFFF" width="40%">Father Name   
                                                                            </td>
                                                                            <td valign="top" bgcolor="#FFFFFF" width="60%">
                                                                                <asp:Label ID="lblFatherName" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td valign="top" bgcolor="#FFFFFF">Department Name
                                                                            </td>
                                                                            <td valign="top" bgcolor="#FFFFFF">
                                                                                <asp:Label ID="lblFatherDepartmentName" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td valign="top" bgcolor="#FFFFFF">Employee No 
                                                                            </td>
                                                                            <td valign="top" bgcolor="#FFFFFF">
                                                                                <asp:Label ID="lblFatherEmployeeName" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td valign="top" bgcolor="#FFFFFF">Post Held 
                                                                            </td>
                                                                            <td valign="top" bgcolor="#FFFFFF">
                                                                                <asp:Label ID="lblFatherPostName" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                                <td width="50%" id="td_MotherInfo" runat="server">
                                                                    <table width="100%" border="1" cellpadding="5" cellspacing="0" bgcolor="#efefef" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border-collapse: collapse; border: 1px solid #ccc;">
                                                                        <tr>
                                                                            <td align="center" colspan="2"><strong>Mother Info</strong>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td valign="top" bgcolor="#FFFFFF" width="40%">Mother Name   
                                                                            </td>
                                                                            <td valign="top" bgcolor="#FFFFFF" width="60%">
                                                                                <asp:Label ID="lblMotherName" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td valign="top" bgcolor="#FFFFFF">Department Name
                                                                            </td>
                                                                            <td valign="top" bgcolor="#FFFFFF">
                                                                                <asp:Label ID="lblMotherDepartmentName" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td valign="top" bgcolor="#FFFFFF">Employee No 
                                                                            </td>
                                                                            <td valign="top" bgcolor="#FFFFFF">
                                                                                <asp:Label ID="lblMotherEmployeeName" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td valign="top" bgcolor="#FFFFFF">Post Held 
                                                                            </td>
                                                                            <td valign="top" bgcolor="#FFFFFF">
                                                                                <asp:Label ID="lblMotherPostName" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <%--<tr>
                                                    <td align="left" colspan="4">
                                                        <hr style="border: 0; border-bottom: 1px solid #999; height: 1px;" />
                                                    </td>
                                                </tr>--%>
                                                <tr id="trDocument" runat="server">
                                                    <td colspan="4" align="left">
                                                        <strong>Educational Document </strong>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="left">
                                                        <asp:GridView CssClass="classic-table colored-table" ID="gvBindUserDocuments" runat="server" AutoGenerateColumns="false" OnRowDataBound="gvBindUserDocuments_RowDataBound" Font-Size="12px" Font-Names="Verdana, Geneva, sans-serif"
                                                            Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="7" CellSpacing="0" Style="border-collapse: collapse;">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Document Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lbl_Documents_ID1" Text='<%# Eval("Documents_ID") %>' runat="server"
                                                                            Visible="false"></asp:Label>
                                                                        <asp:Label ID="lbl_document_Idmaster" Text='<%# Eval("Id") %>' runat="server" Visible="false"></asp:Label>
                                                                        <asp:Label ID="lblUserdocumentName" Text='<%# Eval("Document_name") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="50%" />
                                                                    <ItemStyle HorizontalAlign="Left" Width="50%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Document Title">
                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblUserdocument_fileName" Text='<%# Eval("Document_file_name") %>'
                                                                            runat="server" Visible="false"></asp:Label>
                                                                        <a id="hrefFile" data-fancybox-type="iframe" runat="server" target="_blank" class="fancybox"
                                                                            rel="group">Click here To see Document</a>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="50%" />
                                                                    <ItemStyle HorizontalAlign="Left" Width="50%" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                                <%-------%>
                                                <tr id="tr_AdditionalDoc" runat="server">
                                                    <td colspan="4" align="left">
                                                        <strong>Additional Document </strong>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="left">
                                                        <table width="100%" border="1" cellpadding="5" cellspacing="0" bgcolor="#efefef" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border-collapse: collapse; border: 1px solid #ccc;">
                                                            <tr>
                                                                <td align="center" width="50%"><strong>Document Name</strong></td>
                                                                <td align="center" width="50%"><strong>Document Title</strong></td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" bgcolor="#FFFFFF">Birth Certificate / Valid Photo Id Proof
                                                                </td>
                                                                <td valign="top" bgcolor="#FFFFFF">
                                                                    <a id="a_BirthCert" runat="server" target="_blank">Click here to view document</a>
                                                                    <asp:Label ID="lbl_BirthCert" runat="server" Visible="false"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_CasteCert" runat="server" visible="false">
                                                                <td valign="top" bgcolor="#FFFFFF">Caste Certificate
                                                                </td>
                                                                <td valign="top" bgcolor="#FFFFFF">
                                                                    <a id="a_CasteCert" runat="server" target="_blank">Click here to view document</a>
                                                                    <asp:Label ID="lbl_CasteCert" runat="server" Visible="false"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_NonCreamyCert" runat="server" visible="false">
                                                                <td valign="top" bgcolor="#FFFFFF">Non creamy layer certificate
                                                                </td>
                                                                <td valign="top" bgcolor="#FFFFFF">
                                                                    <a id="a_NonCreamyLayerCert" runat="server" target="_blank">Click here to view document </a>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_AFCCert" runat="server" visible="false">
                                                                <td valign="top" bgcolor="#FFFFFF">AFC certificate
                                                                </td>
                                                                <td valign="top" bgcolor="#FFFFFF">
                                                                    <a id="a_AFC" runat="server" target="_blank">Click here to view document</a>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_exservice" runat="server" visible="false">
                                                                <td valign="top" bgcolor="#FFFFFF">Ex-servicemen certificate
                                                                </td>
                                                                <td valign="top" bgcolor="#FFFFFF">
                                                                    <a id="a_exservice" runat="server" target="_blank">Click here to view document</a>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Relevant" runat="server"  visible="false">
                                                                <td valign="top" bgcolor="#FFFFFF">First Attempt Certificate
                                                                </td>
                                                                <td valign="top" bgcolor="#FFFFFF">
                                                                    <a id="a_Relevant" runat="server" target="_blank">Click here to view document</a>
                                                                    <asp:Label ID="lbl_Relevant" runat="server" Visible="false"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_PWD" runat="server" visible="false">
                                                                <td valign="top" bgcolor="#FFFFFF">PWD Certificate
                                                                </td>
                                                                <td valign="top" bgcolor="#FFFFFF">
                                                                    <a id="a_PWD_Certificate" runat="server" target="_blank">Click here to view document</a>
                                                                    <asp:Label ID="lbl_PWD_Certificate" runat="server" Visible="false"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <%-------%>
                                                <%-------%>
                                                <tr id="trExtraDocumentTitle" runat="server" visible="false">
                                                    <td colspan="4" align="left">
                                                        <strong>Extra Document </strong>
                                                    </td>
                                                </tr>
                                                <tr id="trExtraDocument" runat="server" visible="false">
                                                    <td colspan="4" align="left">
                                                        <table width="100%" border="1" cellpadding="5" cellspacing="0" bgcolor="#efefef" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border-collapse: collapse; border: 1px solid #ccc;">
                                                            <tr>
                                                                <td align="center" width="50%"><strong>Document Name</strong></td>
                                                                <td align="center" width="50%"><strong>Document Title</strong></td>
                                                            </tr>
                                                            <tr id="trdoc1" runat="server" visible="false">
                                                                <td valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_AdditionalDocument1_Name" runat="server"></asp:Label>
                                                                </td>
                                                                <td valign="top" bgcolor="#FFFFFF">
                                                                    <a id="a_AdditionalDocument1" runat="server" target="_blank">Click here to view document</a>
                                                                    <asp:Label ID="lblAdditionalDocument1" runat="server" Visible="false"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="trdoc2" runat="server" visible="false">
                                                                <td valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_AdditionalDocument2_Name" runat="server"></asp:Label>
                                                                </td>
                                                                <td valign="top" bgcolor="#FFFFFF">
                                                                    <a id="a_AdditionalDocument2" runat="server" target="_blank">Click here to view document</a>
                                                                    <asp:Label ID="lblAdditionalDocument2" runat="server" Visible="false"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <%-------%>
                                                <tr>
                                                    <td align="left" colspan="4">
                                                        <hr style="border: 0; border-bottom: 1px solid #999; height: 1px;" />
                                                    </td>
                                                </tr>
                                                <tr id="bank" runat="server">
                                                    <td colspan="4" align="center">
                                                        <table width="100%" border="0" cellspacing="0" cellpadding="5" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border: 1px solid #ccc;">
                                                            <tr>
                                                                <td colspan="4" align="center"><strong>Bank Transaction</strong>
                                                                </td>
                                                            </tr>
                                                            <tr id="troff" runat="server">
                                                                <td width="30%" align="right" valign="middle"><strong>Branch Code :</strong>
                                                                </td>
                                                                <td width="25%" valign="top">
                                                                    <asp:Label ID="lbl_bank_code" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td width="20%" align="right" valign="top"><strong>Branch Name :</strong>
                                                                </td>
                                                                <td width="25%" valign="top">
                                                                    <asp:Label ID="lbl_branch_name" runat="server" Text=""></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="middle" align="right"><strong>
                                                                    <asp:Label ID="lbl_trnasaction" runat="server"></asp:Label>
                                                                    :</strong>
                                                                </td>
                                                                <td valign="top">
                                                                    <asp:Label ID="lbl_Journal_number" runat="server"></asp:Label>
                                                                </td>
                                                                <td valign="middle" align="right"><strong>
                                                                    <asp:Label ID="lbl_transaction_Id" runat="server"></asp:Label>
                                                                    :</strong>
                                                                </td>
                                                                <td valign="top">
                                                                    <asp:Label ID="lbl_DateOfRemitance" runat="server" Text=""></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="middle" align="right"><strong>Transaction Amount :</strong>
                                                                </td>
                                                                <td valign="top">
                                                                    <asp:Label ID="lbl_transaction_amount" runat="server" Text=""></asp:Label>&nbsp;INR
                                                                </td>
                                                                <td valign="middle" align="right"><strong>Exam Fee :</strong>
                                                                </td>
                                                                <td valign="top">
                                                                    <asp:Label ID="lbl_ExamFee" runat="server" Text=""></asp:Label>&nbsp;INR
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="middle" align="right"><strong>Payment Mode :</strong>
                                                                </td>
                                                                <td valign="top">
                                                                    <asp:Label ID="lbl_payment_mode" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td valign="middle" align="right"></td>
                                                                <td valign="top"></td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>

                                                <tr id="exam_status" runat="server" visible="false">
                                                    <td colspan="2" align="left">
                                                        <strong>
                                                            <label>Exam Fee Status : Not Applicable</label></strong>
                                                    </td>
                                                    <td colspan="2" align="left"></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="center" valign="top">
                                            <strong>Declaration</strong>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="left" valign="top" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; line-height: 22px;">I hereby certify that the above information furnished is correct to the best of my knowledge and belief. I have not suppressed any material fact or factual information. I also declare that if I do not satisfy the eligibility criteria according to the advertisement , my candidature will be rejected / services terminated even after permanent employment without giving any notice or reasons thereof.
                                        <br />
                                            <br />
                                            I hereby certify that I am satisfying the eligibility criteria for the post applied in terms of the required criteria in respect of age, Educational Qualification, Experience, etc.
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="center" valign="top">
                                            <strong>Signature</strong>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="left">
                                            <img id="img_sign" runat="server" height="50" width="100" align="left" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="left" valign="top">
                                            <table width="100%" border="0" cellspacing="0" cellpadding="5" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; line-height: 22px;">
                                                <tr>
                                                    <td colspan="2" height="40px">SIGNATURE OF THE CANDIDATE
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="50%">Place :
                                                    </td>
                                                    <td>Date :&nbsp;&nbsp;
                                                    <asp:Label ID="lbl_app_sub_date" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div id="EditAndSubmitpreview" runat="server">
                                <table width="845" border="1" align="center" cellpadding="5" cellspacing="0" bordercolor="#999999"
                                    style="font-family: Verdana, Geneva, sans-serif; font-size: 12px;">
                                    <tr>
                                        <td align="center">
                                            <asp:Button ID="btn_edit" runat="server" OnClick="btn_edit_Click" Text="Edit" CssClass="button" />
                                        </td>
                                        <td align="center">
                                            <asp:Button ID="btn_submit" runat="server" OnClick="btn_submit_Click" Text="Submit" CssClass="button" />
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
