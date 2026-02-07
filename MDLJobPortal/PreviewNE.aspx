<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PreviewNE.aspx.cs" Inherits="MDLJobPortal2016_PreviewNE" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Job Application :: Job Portal :: Mazagon Dock Limited</title>
    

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
                        <asp:Button ID="sbtnDownloadpdf" visible="false" runat="server" Text="Print Form" OnClientClick="return CallPrint('divApplicantData');" CssClass="button" />
                        <%--<input type="button" onclick="demoFromHTML();" value="test" />--%>
                    </td>
                </tr>
                <tr>
                    <td align="left" valign="top" style="padding-top: 20px; padding-bottom: 20px;">
                        <asp:Label ID="lblmessage" runat="server" Visible="false"></asp:Label>
                        <div id="divAllForm" runat="server">
                            <div id="divClose" runat="server">
                                <br />
                                &nbsp;&nbsp; <a href="#" onclick="window.history.back();">Back</a>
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
                                                    <td align="left" width="250">REF. MDL Advertisement No
                                                    </td>
                                                    <td align="left">
                                                        <strong>
                                                            <asp:Label ID="lbl_Adv_ref_no" runat="server" Text=""></asp:Label></strong>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" valign="top">APPLICATION FOR THE POST OF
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
                                                            Additional General Manager (HR-TA/CC/MP) </strong>
                                                        <br />
                                                        Recruitment Section,<br />
                                                        03rd Floor, Service Block,<br />
                                                        Mazagon Dock Shipbuilders Limited,<br />
                                                        Mazgaon, Mumbai - 400010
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
                                        <td width="200" align="right" valign="top"><strong>Job Registration Number</strong></td>
                                        <td width="645" align="left" valign="top">
                                            <asp:Label ID="lblJobRegistrationNumber" runat="server"></asp:Label>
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
                                                    <td align="right"><strong>Is Person With Disability : </strong>
                                                    </td>
                                                    <td align="left" colspan="3">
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
                                                    <td align="left" colspan="3">
                                                        <asp:Label ID="lbl_dis_perc" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                 <tr id="tr_Scribe" runat="server" visible="false">
                                                    <td align="right"><strong>Do you require scribe in case of PWD candidates:</strong>
                                                    </td>
                                                    <td align="left" colspan="3">
                                                        <asp:Label ID="lbl_scribe_sts" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right"><strong>Age Relaxation Sought :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_age_rex_sought" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <div id="divOET" Visible="false" runat="server">
                                                     <td align="right"><strong> Online Exam Training :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_OnlineExamTraining" Visible="false" runat="server" Text=""></asp:Label>
                                                    </td>
                                                     </div>
                                                   <%-- <td colspan="2">
                                                    </td>--%>
                                                </tr>
                                                <tr>
                                                   <td align="right"><strong>Is ex-MDL Apprentice :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_Is_MDL_Apprentice" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td align="right"><strong>Apprentice Duration :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_ApprenticeDuration" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_ApprenticeDate" runat="server">
                                                    <td align="right"><strong>Apprentice Start Date :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_ApprenticeStartDate" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td align="right"><strong>Apprentice Last Date :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_ApprenticeEndDate" runat="server" Text=""></asp:Label>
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
                                                <tr>
                                                    <td align="right"><strong>Are you an Ex-serviceman (Army/ Navy/ Airforce) :</strong>
                                                    </td>
                                                    <td align="left" colspan="3">
                                                        <asp:Label ID="lbl_ex_Servicemen" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_ex_Servicemen_Years" runat="server" visible="false">
                                                    <td align="right"><strong>Experience In Defence(Years) :</strong>
                                                    </td>
                                                    <td align="left" colspan="3">
                                                        <asp:Label ID="lbl_ex_Servicemen_Years" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_ex_Servicemen_status" runat="server" visible="false">
                                                    <td align="right"><strong>Ex-serviceman Status :</strong>
                                                    </td>
                                                    <td align="left" colspan="3">
                                                        <asp:Label ID="lbl_ex_Servicemen_Status" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_ex_Servicemen_date_of_retierment" runat="server" visible="false">
                                                    <td align="right"><strong>Ex-serviceman Date of Retierment :</strong>
                                                    </td>
                                                    <td align="left" colspan="3">
                                                        <asp:Label ID="lbl_ex_Service_DateOfRetirement" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                 <tr>
                                                    <td align="right"><strong>Have you worked in Shipbuilding Industry :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_Is_work_in_shipbuilding_industry" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right"><strong>Are you an employee of MDL :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_mdl_emp" runat="server"></asp:Label>
                                                    </td>

                                                </tr>
                                                <tr id="tr_MDL_Employee_No" runat="server" visible="false">
                                                    <td align="right"><strong>MDL_Employee_No :</strong>
                                                    </td>
                                                    <td align="left" colspan="3">
                                                        <asp:Label ID="lbl_MDL_Employee_No" runat="server"></asp:Label>
                                                    </td>
                                                </tr>


                                                <tr id="tr_disciplinary" runat="server" visible="false">
                                                    <td align="right"><strong>Whether any disciplinary action/ court/criminal/police case was initiated/registered against you </strong>
                                                    </td>
                                                    <td align="left" colspan="3">
                                                        <asp:Label ID="lbl_Is_disciplianry" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_disciplinary_Detail" runat="server" visible="false">
                                                    <td align="right"><strong>Disciplinary Detail</strong>
                                                    </td>
                                                    <td align="left" colspan="3">
                                                        <asp:Label ID="lbl_Disciplianry_Detail" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right" runat="server" id="td_test_text"><strong>Test Center:</strong>
                                                    </td>
                                                    <td align="left" runat="server" id="td_test_center">
                                                        <asp:Label ID="lbl_TestCenter" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_Driving_lincence" runat="server" visible="true">
                                                    <td align="right"><strong>Do you process a Driving License:</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_drivinglincence" runat="server"></asp:Label>
                                                    </td>
                                                    <td align="right">
                                                        <strong>
                                                            <asp:Label ID="lbl_LicenseType" runat="server" Text="Driving License Type/Number :"></asp:Label></strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_DrivingLicenseType" runat="server"></asp:Label>
                                                        <asp:Label ID="lbl_DrivingLicenseNumber" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" colspan="4">
                                                        <hr style="border: 0; border-bottom: 1px solid #999; height: 1px;" />
                                                    </td>
                                                </tr>
                                                <%--added by rohit--%>
                                                <tr>
                                                    <td align="left" colspan="2"><strong>Correspondence Address</strong>
                                                    </td>

                                                    <td align="left" colspan="2"><strong>Permanent  Address</strong>
                                                    </td>

                                                </tr>
                                                <tr>
                                                    <td align="right"><strong>Line 1 :</strong>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lbl_line1" runat="server" Text=""></asp:Label>
                                                    </td>

                                                    <td align="right"><strong>Line 1 :</strong>
                                                    </td>
                                                    <td >
                                                        <asp:Label ID="plbl_line1" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right"><strong>Line 2 :</strong>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lbl_line2" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td align="right"><strong>Line 2 :</strong>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="plbl_line2" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="trLine3" runat="server" visible="false">
                                                    <td align="right"><strong>Line 3 :</strong>
                                                    </td>
                                                    <td >
                                                        <asp:Label ID="lbl_line3" runat="server" Text=""></asp:Label>
                                                    </td>
                                                     <td align="right"><strong>Line 3 :</strong>
                                                    </td>
                                                    <td >
                                                        <asp:Label ID="plbl_line3" runat="server" Text=""></asp:Label>
                                                    </td>

                                                </tr>
                                                <tr id="trcity" runat="server" visible="false">
                                                    <td align="right"><strong>City :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_city" runat="server" Text=""></asp:Label>
                                                    </td>
                                                     <td align="right"><strong>City :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="plbl_city" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr id="trState" runat="server" visible="false">
                                                    <td align="right"><strong>State :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_state" runat="server" Text=""></asp:Label>
                                                    </td>
                                                        <td align="right"><strong>State :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="plbl_state" runat="server" Text=""></asp:Label>
                                                    </td>

                                                </tr>
                                                <tr id="trPinCode" runat="server" visible="false">
                                                    <td align="right"><strong>Pin code :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_pin" runat="server" Text=""></asp:Label>
                                                    </td>
                                                     <td align="right"><strong>Pin code :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="plbl_pin" runat="server" Text=""></asp:Label>
                                                    </td>

                                                </tr>
                                                  <%--added by rohit--%>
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

                                                <tr id="tr_emp_exchange_no" runat="server" visible="false">
                                                    <td align="right"><strong>Employment Exchange No. :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_emp_exchange_no" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>

                                                <tr id="tr_extra_field1" runat="server" visible="false">
                                                    <td align="right" valign="top"><strong>
                                                        <asp:Label ID="lbl_field1_Name" runat="server" /></strong>
                                                    </td>
                                                    <td align="left" valign="top">
                                                        <asp:Label ID="lbl_field1data" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_extra_field2" runat="server" visible="false">
                                                    <td align="right" valign="top"><strong>
                                                        <asp:Label ID="lbl_field2_Name" runat="server" /></strong>
                                                    </td>
                                                    <td align="left" valign="top">
                                                        <asp:Label ID="lbl_field2data" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_extra_field3" runat="server" visible="false">
                                                    <td align="right" valign="top"><strong>
                                                        <asp:Label ID="lbl_field3_Name" runat="server" /></strong>
                                                    </td>
                                                    <td align="left" valign="top">
                                                        <asp:Label ID="lbl_field3data" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_extra_field4" runat="server" visible="false">
                                                    <td align="right" valign="top"><strong>
                                                        <asp:Label ID="lbl_field4_Name" runat="server" /></strong>
                                                    </td>
                                                    <td align="left" valign="top">
                                                        <asp:Label ID="lbl_field4data" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_extra_field5" runat="server" visible="false">
                                                    <td align="right" valign="top"><strong>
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
                                                    <td colspan="4" align="left">
                                                        <strong>Educational Qualification</strong>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="left">
                                                        <table width="100%" border="1" cellpadding="5" cellspacing="0" bgcolor="#efefef" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border-collapse: collapse; border: 1px solid #ccc;">
                                                            <tr>
                                                                <td height="20%" width="100" align="center" valign="middle">
                                                                    <strong>Exam Passed</strong>
                                                                </td>
                                                                <td width="10%" align="center" valign="middle">
                                                                    <strong>Course</strong>
                                                                </td>
                                                                <td width="20%" align="center" valign="middle">
                                                                    <strong>Name of Institute</strong>
                                                                </td>
                                                                <td width="10%" align="center" valign="middle">
                                                                    <strong>Year of Passing</strong>
                                                                </td>
                                                                <td width="10%" align="center" valign="middle">
                                                                    <strong>Subject</strong>
                                                                </td>
                                                                <td width="10%" align="center" valign="middle">
                                                                    <strong>% Of Marks</strong>
                                                                </td>
                                                                <td width="10%" align="center" valign="middle">
                                                                    <strong>Medium of passing</strong>
                                                                </td>
                                                                <td width="10%" align="center" valign="middle">
                                                                    <strong>Class/Div</strong>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_SSC" runat="server" visible="false">
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">VIII/ SSC/Army Class I or equivalent
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ssc_cource" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ssc_institute" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ssc_pass_date" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ssc_subject" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ssc_per" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_SSCMediumOfPassing" runat="server" Text="" />
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ssc_Class" runat="server" />
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_HSC" runat="server" visible="false">
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">HSC/12<sup>th</sup>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_hsc_Course" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_hsc_institute" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_hsc_pass_date" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_hsc_subject" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_hsc_per" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_HSC_MediumOfPassing" runat="server" Text="" />
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_hsc_Class" runat="server" />
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_ITI" runat="server" visible="false">
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">ITI
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ITI_course" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ITI_institute" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ITI_pass_date" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ITI_subject" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ITI_per" runat="server" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ITI_MediumOfPassing" runat="server" />
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ITI_Class" runat="server" />
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Apprenticeship" runat="server" visible="false">
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">Apprenticeship-NAC
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Appretice_Course" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Apprentice_institute" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Apprentice_pass_date" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Apprentice_subject" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Apprentice_per" runat="server" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ApprenticeMediumOfPassing" runat="server" />
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Apprentice_Class" runat="server" />
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Other" runat="server" visible="false">
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">Other
                                                                <br />
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_others_Course" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_others__institute" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_others_pass_date" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_others_subject" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_others_per" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Other_MediumOfPassing" runat="server" Text="" />
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_others_Class" runat="server" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <table id="tbl_Diploma" runat="server" visible="false" width="100%" border="1" cellpadding="5" cellspacing="0" bgcolor="#FFFFFF" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border-collapse: collapse; border: 1px solid #ccc;">
                                                            <tr>
                                                                <td colspan="6"><strong>
                                                                    <br />
                                                                    Diploma<br />
                                                                </strong>
                                                                </td>
                                                            </tr>
                                                            <tr bgcolor="#efefef">
                                                                <th>Diploma Course Name</th>
                                                                <th>Institute Name</th>
                                                                <th>Year of Passing</th>
                                                                <th>Aggregate Percentage</th>
                                                                <th>Medium Of Passing</th>
                                                                <th>Class/Div</th>
                                                            </tr>
                                                            <tr>
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Diploma_Course" runat="server"> </asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Diploma_InstituteName" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Diploma_YearPassing" runat="server"> </asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Diploma_Percentage" runat="server"> </asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Diploma_MediumOfPassing" runat="server"> </asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Diploma_Class" runat="server"> </asp:Label>
                                                                </td>
                                                            </tr>

                                                            <tr id="tr_sem_count" runat="server">
                                                                <td colspan="6">Number of Semester :
                                                                    <asp:Label ID="lbl_Diploma_No_Of_Sem" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>

                                                            <tr id="tr_sem_title" runat="server">
                                                                <th>Semester
                                                                </th>
                                                                <th>Obtained Marks
                                                                </th>
                                                                <th>Out of Marks
                                                                </th>
                                                                <th>Percentage
                                                                </th>
                                                            </tr>

                                                            <tr id="tr_Sem1" runat="server">
                                                                <td>1</td>
                                                                <td>
                                                                    <asp:Label ID="lbl_ObtainedMark_Sem1" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_OutOf_Mark_Sem1" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Diploma_Percentage_Sem1" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Sem2" runat="server">
                                                                <td>2</td>
                                                                <td>
                                                                    <asp:Label ID="lbl_ObtainedMark_Sem2" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_OutOf_Mark_Sem2" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Diploma_Percentage_Sem2" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Sem3" runat="server">
                                                                <td>3</td>
                                                                <td>
                                                                    <asp:Label ID="lbl_ObtainedMark_Sem3" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_OutOf_Mark_Sem3" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Diploma_Percentage_Sem3" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Sem4" runat="server">
                                                                <td>4</td>
                                                                <td>
                                                                    <asp:Label ID="lbl_ObtainedMark_Sem4" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_OutOf_Mark_Sem4" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Diploma_Percentage_Sem4" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Sem5" runat="server">
                                                                <td>5</td>
                                                                <td>
                                                                    <asp:Label ID="lbl_ObtainedMark_Sem5" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_OutOf_Mark_Sem5" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Diploma_Percentage_Sem5" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Sem6" runat="server">
                                                                <td>6</td>
                                                                <td>
                                                                    <asp:Label ID="lbl_ObtainedMark_Sem6" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_OutOf_Mark_Sem6" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Diploma_Percentage_Sem6" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Sem7" runat="server">
                                                                <td>7</td>
                                                                <td>
                                                                    <asp:Label ID="lbl_ObtainedMark_Sem7" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_OutOf_Mark_Sem7" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Diploma_Percentage_Sem7" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Sem8" runat="server">
                                                                <td>8</td>
                                                                <td>
                                                                    <asp:Label ID="lbl_ObtainedMark_Sem8" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_OutOf_Mark_Sem8" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Diploma_Percentage_Sem8" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                        <table id="tbl_Degree" visible="false" runat="server" width="100%" border="1" cellpadding="5" cellspacing="0" bgcolor="#FFFFFF" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border-collapse: collapse; border: 1px solid #ccc;">
                                                            <tr>
                                                                <td colspan="7"><strong>
                                                                    <br />
                                                                    Degree
                                                                    <br />
                                                                </strong></td>
                                                            </tr>
                                                            <tr bgcolor="#efefef">
                                                                <th>Degree Course Name</th>
                                                                <th>Specialization Name</th>
                                                                <th>Institute Name</th>
                                                                <th>Year of Passing</th>
                                                                <th>Aggregate Percentage</th>
                                                                <th>Medium Of Passing	</th>
                                                                <th>Class/Div</th>
                                                            </tr>
                                                            <tr>
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Degree_Course_Name" runat="server"> </asp:Label>
                                                                </td>
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Specialization_Name" runat="server"> </asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Degree_InstituteName" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Degree_YearPassing" runat="server"> </asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Degree_Percentage" runat="server"> </asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Degree_MediumOfPassing" runat="server"> </asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_Degree_Class" runat="server"> </asp:Label>
                                                                </td>
                                                            </tr>

                                                            <tr id="tr_degree_sem_count" runat="server">
                                                                <td colspan="7">Number of Semester :<asp:Label ID="lbl_Degree_No_Of_Sem" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_degree_sem_title" runat="server">
                                                                <th>Semester</th>
                                                                <th>Obtained Marks
                                                                </th>
                                                                <th>Out of Marks
                                                                </th>
                                                                <th>Percentage
                                                                </th>
                                                            </tr>
                                                            <tr id="tr_Degree_Sem1" runat="server">
                                                                <td>1</td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_obtained_Marks_Sem1" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_OutOfMarks_Sem1" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_Percentage_Sem1" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>

                                                            <tr id="tr_Degree_Sem2" runat="server">
                                                                <td>2</td>

                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_obtained_Marks_Sem2" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_OutOfMarks_Sem2" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_Percentage_Sem2" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Degree_Sem3" runat="server">
                                                                <td>3</td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_obtained_Marks_Sem3" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_OutOfMarks_Sem3" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_Percentage_Sem3" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Degree_Sem4" runat="server">
                                                                <td>4</td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_obtained_Marks_Sem4" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_OutOfMarks_Sem4" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_Percentage_Sem4" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Degree_Sem5" runat="server">
                                                                <td>5</td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_obtained_Marks_Sem5" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_OutOfMarks_Sem5" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_Percentage_Sem5" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>

                                                            <tr id="tr_Degree_Sem6" runat="server">
                                                                <td>6</td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_obtained_Marks_Sem6" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_OutOfMarks_Sem6" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_Percentage_Sem6" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Degree_Sem7" runat="server">
                                                                <td>7</td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_obtained_Marks_Sem7" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_OutOfMarks_Sem7" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_Percentage_Sem7" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Degree_Sem8" runat="server">
                                                                <td>8</td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_obtained_Marks_Sem8" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_OutOfMarks_Sem8" runat="server"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lbl_Degree_Percentage_Sem8" runat="server"></asp:Label>
                                                                </td>
                                                            </tr>

                                                        </table>
                                                    </td>
                                                </tr>

                                                <tr id="trAcademic_OtherInfo" runat="server" visible="false">
                                                    <td colspan="4">
                                                        <table width="100%" border="0">
                                                            <tr>
                                                                <td align="left" colspan="2">
                                                                    <hr style="border: 0; border-bottom: 1px solid #999; height: 1px;" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="left" width="27%">
                                                                    <strong>Academic related other information:</strong>
                                                                </td>
                                                                <td align="left">
                                                                    <asp:Label ID="lbl_edu_qua_other" runat="server" Text=""></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>

                                                </tr>
                                                <tr>
                                                    <td align="left" colspan="4">
                                                        <hr style="border: 0; border-bottom: 1px solid #999; height: 1px;" />
                                                    </td>
                                                </tr>


                                                <tr id="trWorkExp" runat="server" visible="true">
                                                    <td colspan="4" align="left">
                                                    <label style="font-size:14px;">   <strong>Work Experience</strong></label> 
                                                    </td>
                                                </tr>

                                                <%------%>
                                                <tr id="trTotalWorkExp_MDL" runat="server" visible="true">
                                                    <td align="left" colspan="4">
                                                         <br />
                                                        <strong>Total Post Qualification Experience (Shipbuilding / MDL Experience): </strong>
                                                        <asp:Label ID="lbltotalExperineceMDL" runat="server" Text=""></asp:Label>
                                                         <br />
                                                          <br />
                                                    </td>
                                                </tr>
                                                <tr id="tr_MdlEmployee" runat="server" visible="false">
                                                    <td colspan="4" align="left">
                                                        <asp:GridView ID="Gv_MdlEmployee" runat="server" BorderWidth="1" runat="server" AutoGenerateColumns="false" Width="100%" CellPadding="5" CssClass="colored-table" BorderColor="#CCCCCC">
                                                            <Columns>
                                                                <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />
                                                                <asp:TemplateField HeaderText="Sr.No.">
                                                                    <ItemTemplate>
                                                                        <%# Container.DataItemIndex + 1 %>
                                                                        <asp:Label ID="lbl_Emp_Id" runat="server" Width="90%" Text='<%#Eval("Emp_Id") %>' Visible="false"></asp:Label>
                                                                        <asp:Label ID="lbl_reg_id" runat="server" Width="90%" Text='<%#Eval("reg_id") %>' Visible="false"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" Width="5%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Employee ID">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="txt_EmployeeID" runat="server" Text='<%# Eval("MDL_EmployeeID") %>' MaxLength="20"
                                                                            Width="90%"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Name of Organization">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="txt_Trade" runat="server" Width="90%" Text='<%#Eval("Trade") %>' MaxLength="500"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" Width="25%" />
                                                                </asp:TemplateField>
                                                                   <asp:TemplateField HeaderText="Post Held">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="txt_Post_Held" runat="server" Width="90%" Text='<%#Eval("Post_Held") %>' MaxLength="500"></asp:Label>
                                                                                        <asp:Label ID="txt_Post_Held_other" runat="server" Width="90%" Text='<%#Eval("txt_Post_Held_other") %>'  MaxLength="500"></asp:Label>
                                                                       </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Working From">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="txt_Fromdate" runat="server" Width="90%" Text='<%#Eval("Fromdate") %>' CssClass="gvdate" MaxLength="500"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Working Till">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="txt_Todate" runat="server" Width="90%" Text='<%#Eval("Todate") %>' CssClass="gvdate" MaxLength="500"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Duration">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lbl_period_MDL_Experience" runat="server" Width="90%" Text='<%#Eval("Duration") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" Width="25%" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>

                                                    </td>
                                                </tr>

                                                <%------%>

                                                <tr id="trTotalWorkExp" runat="server" visible="true">
                                                    <td align="left" colspan="4">
                                                         <br />
                                                        <strong>Total Post Qualification Experience (Other than Shipbuilding Experience) : </strong>
                                                        <asp:Label ID="lbltotalExperinece" runat="server" Text=""></asp:Label>
                                                         <br />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="left">
                                                       
                                                        <asp:GridView ID="GvExperienceDetails" BorderWidth="1" runat="server" AutoGenerateColumns="false" Width="100%" CellPadding="5" CssClass="colored-table" BorderColor="#CCCCCC">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Sr.No">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblSrNo" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                                                                        <asp:Label ID="lblwork_experienceID" runat="server" Text='<%# Eval("work_experienceID") %>'
                                                                            Visible="false"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Center" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Name of Organization">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="txtOrganizationName" runat="server" Text='<%# Eval("Company_Name") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Post Held">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="txtdesignation" runat="server" Text='<%# Eval("Designation") %>'></asp:Label></br>
                                                                           <asp:Label ID="Designationother" runat="server" Text='<%# Eval("Designationother") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Working From">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="txt_From" runat="server" Text='<%# Eval("Working_From") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Working Till">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="txt_To" runat="server" Text='<%# Eval("Working_till") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Duration">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lbl_period" runat="server" Text='<%#Eval("Duration") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                                <tr id="bank" runat="server">
                                                    <td colspan="4" align="center">
                                                        <table width="99%" border="0" cellspacing="0" cellpadding="5" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border-color: #ccc;">
                                                            <tr>
                                                                <td colspan="4" align="left">
                                                                    <strong>Bank Transaction</strong>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="left" valign="middle"><strong>Bank Code :</strong>
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <asp:Label ID="lbl_bank_code" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top"><strong>Branch Name :</strong>
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <asp:Label ID="lbl_branch_name" runat="server" Text=""></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="left" valign="middle"><strong>Journal_number :</strong>
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <asp:Label ID="lbl_Journal_number" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="middle"><strong>Date Of Remitance :</strong>
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <asp:Label ID="lbl_DateOfRemitance" runat="server" Text=""></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <t
                                                                r>
                                                                <td align="left" valign="middle"><strong>Transaction Amount :</strong>
                                                                </td>
                                                                <td align="left" valign="top" colspan="3">
                                                                    <strong>
                                                                        <asp:Label ID="lbl_transaction_amount" runat="server" Text=""></asp:Label>&nbsp;INR
                                                                    </strong>
                                                                </td>
                                                            </t>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" colspan="4">
                                                        <hr style="border: 0; border-bottom: 1px solid #999; height: 1px;" />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="left">
                                                        <strong>Parent Info </strong>:<asp:Label ID="lbl_Parent" runat="server" Visible="false">NA</asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" colspan="4">
                                                        <table width="100%" cellpadding="0" cellspacing="0">
                                                            <tr>
                                                                <td width="49%">
                                                                    <table id="divFatherInfo" runat="server" border="1" class="colored-table" width="100%" cellpadding="5" cellspacing="0" visible="false" style="border-collapse: collapse; border: 1px solid #ccc;">
                                                                        <tr>
                                                                            <th colspan="2" align="left">
                                                                                <strong>Father Info</strong>
                                                                            </th>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="left" width="40%" valign="top" bgcolor="#FFFFFF">Father Name
                                                                            </td>
                                                                            <td align="left" width="60%" valign="top" bgcolor="#FFFFFF">
                                                                                <asp:Label ID="lblFatherFullName" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="left" valign="top" bgcolor="#FFFFFF">Department Name
                                                                            </td>
                                                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                                <asp:Label ID="lblFDepartment" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="left" valign="top" bgcolor="#FFFFFF">Employee No
                                                                            </td>
                                                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                                <asp:Label ID="lblFEmployeeNo" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="left" valign="top" bgcolor="#FFFFFF">Post Held
                                                                            </td>
                                                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                                <asp:Label ID="lblFDesignation" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                                <td width="2%">&nbsp;</td>
                                                                <td width="49%">
                                                                    <table id="divMotherInfo" runat="server" visible="false" width="100%" class="colored-table" border="1" cellpadding="5" cellspacing="0" style="border-collapse: collapse; border: 1px solid #ccc;">
                                                                        <tr>
                                                                            <th colspan="2" align="left">
                                                                                <strong>Mother Info</strong>
                                                                            </th>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="left" width="40%" valign="top" bgcolor="#FFFFFF">Mother Name
                                                                            </td>
                                                                            <td align="left" width="60%" valign="top" bgcolor="#FFFFFF">
                                                                                <asp:Label ID="lblMotherFullName" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="left" valign="top" bgcolor="#FFFFFF">Department Name
                                                                            </td>
                                                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                                <asp:Label ID="lblMDepartment" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="left" valign="top" bgcolor="#FFFFFF">Employee No
                                                                            </td>
                                                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                                <asp:Label ID="lblMEmployeeNo" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                        <tr>
                                                                            <td align="left" valign="top" bgcolor="#FFFFFF">Post Held
                                                                            </td>
                                                                            <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                                <asp:Label ID="lblMDesignation" runat="server"></asp:Label>
                                                                            </td>
                                                                        </tr>
                                                                    </table>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>

                                                </tr>
                                                <tr>
                                                    <td align="left" colspan="4">&nbsp;</td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>

                                    <tr id="trsignature" runat="server" visible="false">
                                        <td width="650" colspan="2" align="left"></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="center" valign="top">
                                            <strong>Declaration</strong>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="left" valign="top" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; line-height: 22px;">I hereby certify that I am satisfying the eligibility criteria for the post applied in terms of the required criteria in respect of age, educational qualifications, experience etc<br/><br/>



I hereby declare that all particulars furnished above are correct to the best of my knowledge and no information is suppressed.<br/><br/>



I am aware that if any of the above information furnished by me is found suppressed, incomplete, incorrect/distorted or false, the application is liable to be summarily rejected or if the same is detected after my selection/appointment my services are liable to be terminated without any compensation or prior notice. 
                                            <br/>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" align="left" valign="top">
                                            <table width="100%" border="0" cellspacing="0" cellpadding="5" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; line-height: 22px;">
                                                <tr>
                                                    <td colspan="2" align="left">
                                                        <%--   <asp:Image ID="img_sign" runat="server" Width="100" Height="100" />     --%>
                                                        <img id="img_sign" runat="server" height="50" width="100" align="left" />
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td colspan="2" height="40px">SIGNATURE OF THE CANDIDATE
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="50%">Place :
                                                        <asp:Label ID="lbl_app_sub_place" runat="server"></asp:Label>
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
                                        <td colspan="2">
                                            <asp:CheckBox  runat="server" ID="desccheck" Text="I confirm that I have checked the details in the form above and found them to be correct.  I am submitting the form ensuring the details to be correct."/>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <asp:Button ID="btn_edit" runat="server" OnClick="btn_edit_Click" Text="Edit" CssClass="button" />
                                        </td>
                                        <td align="center">
                                            <asp:Button ID="btn_submit" runat="server" OnClientClick="return validateForm();" OnClick="btn_submit_Click" Text="Submit" CssClass="button" />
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
<%--        <script  type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.6.0/jquery.min.js"></script>--%>
    <%-- <script  type="text/javascript">
         function validateForm() {
             var chkcheck = $("#desccheck");
             if (!$(chkcheck).is(':checked')) {
                 alert('Checked Declaration before Submit.');
                 return false;
             }
             else {

             }
         };

     </script>--%>

    <script>
        function validateForm() {
            var option1 = document.getElementById("desccheck");
            // var option2 = document.getElementById("chkOption2");

            if (!option1.checked) {
                alert("Kindly check the declaration before Submission");
                return false; // Prevent form submission
            }
            return true; // Allow form submission
        }
    </script>

    <script type="text/javascript" src="../js/html2canvas_1.3.2_html2canvas.min.js"></script>
<script type="text/javascript" src="../js/jspdf.debug.js"></script>
    <script src="../js/html2pdf.bundle.min.js"></script>
    <script type="text/javascript" language="javascript">

        function CallPrint() {
            const divToPrint = document.getElementById('divApplicantData');
            const printWindow = window.open('', '_blank', 'width=800,height=600');

            printWindow.document.open();
            printWindow.document.write(divToPrint.innerHTML);
            printWindow.document.close();

            // Wait for the content to be loaded before printing
            printWindow.onload = function () {
                printWindow.print();
                printWindow.close();
            };
        }


        function CallPrint2(strid) {
            var prtContent = document.getElementById(strid);
            var WinPrint = window.open('', '', 'left=0,top=0,width=1000,height=1000,toolbar=1,scrollbars=1,status=0');
            WinPrint.document.write(prtContent.innerHTML);
            WinPrint.document.close();
            WinPrint.focus();
            WinPrint.print();
            WinPrint.close();
        }


        function demoFromHTML() {
            //const div = document.getElementById('divApplicantData');

            //// Step 1: Convert the div to a canvas (optional)
            //html2canvas(div).then(canvas => {
            //    // Step 2: Use jsPDF to generate the PDF

            //    const pdf = new jsPDF('p', 'mm', 'a4');
            //    const imgData = canvas.toDataURL('image/png');
            //    const imgProps = pdf.getImageProperties(imgData);
            //    const pdfWidth = pdf.internal.pageSize.getWidth();
            //    const pdfHeight = (imgProps.height * pdfWidth) / imgProps.width;

            //    pdf.addImage(imgData, 'PNG', 0, 0, pdfWidth, pdfHeight);

            //    // Step 3: Download or open the PDF
            //    pdf.save('myDivAsPDF.pdf');
            //});

            const div = document.getElementById('divApplicantData');

            // Step 1: Create a new instance of html2pdf
            const opt = {
                margin: 10,
                filename: 'myDivAsPDF.pdf',
                image: { type: 'jpeg', quality: 0.98 },
                html2canvas: { scale: 2 },
                jsPDF: { unit: 'mm', format: 'a4', orientation: 'portrait' }
            };

            // Step 2: Use html2pdf to generate the PDF
            html2pdf().from(div).set(opt).outputPdf().then(pdf => {
                // Step 3: Download or open the PDF
                const blob = new Blob([pdf], { type: 'application/pdf' });
                const url = URL.createObjectURL(blob);
                const a = document.createElement('a');
                a.href = url;
                a.download = 'myDivAsPDF.pdf';
                a.click();
                URL.revokeObjectURL(url);
            });
        }
    </script>
</body>
</html>
