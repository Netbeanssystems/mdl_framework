<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="true" CodeFile="preview.aspx.cs"
    Inherits="preview" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Job Application :: Job Portal :: Mazagon Dock Limited</title>

    <script type="text/javascript" language="javascript">
        function CallPrint(strid) {
            //var prtContent = document.getElementById(strid);
            //var WinPrint = window.open('', '', 'left=0,top=0,width=1000,height=1000,toolbar=1,scrollbars=1,status=0');
            //WinPrint.document.write(prtContent.innerHTML);
            //WinPrint.document.close();
            //WinPrint.focus();
            //WinPrint.print();
            //WinPrint.close();
            const divToPrint = document.getElementById('divApplicantData');
            const printWindow = window.open('', '_blank', 'width=800,height=600');

            printWindow.document.open();
            printWindow.document.write(divToPrint.innerHTML);
            printWindow.document.close();
        }
        printWindow.onload = function () {
            printWindow.print();
            printWindow.close();
        };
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
      .button{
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
                                                            Additional General Manager (HR-TA/CC/MP)</strong>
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
                                        <td width="200" align="right" valign="top"><strong>Job Registration Number</strong>
                                        </td>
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
                                           <div id="div_lblAge" runat="server" style="float:right">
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
                                                    <td align="right"><strong>Is Person With Disability</strong>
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
                                                <tr>
                                                    <td align="right"><strong>Are you an Ex-serviceman :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_ex_Servicemen" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_ex_Servicemen_Years" runat="server" visible="false">
                                                    <td align="right"><strong>Experience In Defence(Years) :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_ex_Servicemen_Years" runat="server"></asp:Label>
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
                                                <tr>
                                                    <td align="right"><strong>Are you an employee of MDL :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_mdl_emp" runat="server"></asp:Label>
                                                    </td>
                                                    <td align="right" runat="server" id="td_test_text"><strong>Test Center:</strong>
                                                    </td>
                                                    <td align="left" runat="server" id="td_test_center">
                                                        <asp:Label ID="lbl_TestCenter" runat="server"></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr id="tr_MDL_Employee_No" runat="server" visible="false">
                                                    <td align="right"><strong>MDL_Employee_No :</strong>
                                                    </td>
                                                    <td align="left">
                                                        <asp:Label ID="lbl_MDL_Employee_No" runat="server"></asp:Label>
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
                                                                <td width="100" align="center" valign="middle">
                                                                    <strong>Degree</strong>
                                                                </td>
                                                                <td width="100" align="center" valign="middle">
                                                                    <strong>Specialization</strong>
                                                                </td>
                                                                <td width="100" align="center" valign="middle">
                                                                    <strong>Date of Passing</strong>
                                                                </td>
                                                                <td width="50" align="center" valign="middle">
                                                                    <strong>Course
                                                                    <br />
                                                                        Duration</strong>
                                                                </td>
                                                                <td width="100" align="center" valign="middle">
                                                                    <strong>Type of Course</strong>
                                                                </td>
                                                                <td width="50" align="center" valign="middle">
                                                                    <strong>Grade</strong>
                                                                </td>
                                                                <td width="50" align="center" valign="middle">
                                                                    <strong>Percentage</strong>
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_SSC" runat="server" visible="false">
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">SSC/10<sup>th</sup>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ssc_institute" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ssc_name" runat="server" Text="NA"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ssc_sp" runat="server" Text="NA"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ssc_pass_date" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ssc_duration" runat="server" Text="1"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ssc_type" runat="server" Text="" />
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ssc_grade" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ssc_per" runat="server" Text="" />
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_HSC" runat="server" visible="false">
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">HSC/12<sup>th</sup>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_hsc_institute" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_hsc_name" runat="server" Text="NA"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_hsc_sp" runat="server" Text="NA"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_hsc_pass_date" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_hsc_duration" runat="server" Text="1"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_hsc_type" runat="server" Text="" />
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_hsc_grade" runat="server" Text="" />
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_hsc_per" runat="server" Text="" />
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_UG" runat="server" visible="false">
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
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_ug_per" runat="server" Text="" />
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_PG" runat="server" visible="false">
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
                                                                <td align="center" valign="top" bgcolor="#FFFFFF" class="style2">
                                                                    <asp:Label ID="lbl_pg_per" runat="server" Text="" />
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Diploma" runat="server" visible="false">
                                                                <td height="30" align="left" valign="top" bgcolor="#FFFFFF">Diploma
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_diploma_institute" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_diploma_name" runat="server" Text=""></asp:Label><br />
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">NA
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_diploma_pass_date" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_diploma_duration" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="left" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_diploma_type" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_diploma_grade" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_diploma_perc" runat="server" Text="" />
                                                                </td>
                                                            </tr>
                                                            <tr id="tr_Other" runat="server" visible="false">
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
                                                                <td align="center" valign="top" bgcolor="#FFFFFF">
                                                                    <asp:Label ID="lbl_others_per" runat="server" Text="" />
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
                                                <tr id="trWorkExp" runat="server" visible="false">
                                                    <td colspan="4" align="left">
                                                        <strong>Work Experience</strong>
                                                    </td>
                                                </tr>
                                                <tr id="trTotalWorkExp" runat="server" visible="false">
                                                    <td align="left" colspan="2">
                                                        <strong>Total Post Qualification Experience :</strong>
                                                        <asp:Label ID="lblTotalPostQualificationExperinece" runat="server" Text=""></asp:Label>
                                                    </td>
                                                    <td align="right" colspan="2">
                                                        <strong>Total Experience :</strong>
                                                        <asp:Label ID="lblTotalExperince" runat="server" Text=""></asp:Label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="4" align="left">
                                                        <asp:GridView ID="gvWorkExperienceDetails" runat="server" OnRowDataBound="gvWorkExperienceDetails_RowDataBound" BorderColor="#CCCCCC" Width="100%" CellPadding="5" CssClass="colored-table" AutoGenerateColumns="false" Font-Size="12px" Font-Names="Verdana, Geneva, sans-serif">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Company Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblwork_experienceID" runat="server" Visible="false" Text='<%# Eval("work_experienceID") %>'></asp:Label>
                                                                        <asp:Label ID="lbl_company_name" runat="server" Text='<%# Eval("Company_Name") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="10%"  />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Company Address">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lbl_company_Address" runat="server" Text='<%# Eval("Company_Address") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                      <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="12%"  />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Company Type / Turnover (in Rs.Crore)">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lbl_type_of_company" runat="server" Text='<%# Eval("Type_of_company") %>'></asp:Label>
                                                                        /<br /><asp:Label ID="lbl_turn_over" runat="server" Text='<%#Eval("Turn_Over") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                      <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="12%"  />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Designation">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lbl_designation" runat="server" Text='<%# Eval("Designation") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                      <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="10%"  />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Working From To Working Till">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lbl_workingFrom" runat="server" Text='<%# Eval("Working_From") %>'></asp:Label> To
                                                                        <asp:Label ID="lbl_workingTill" runat="server" Text='<%# Eval("Working_till") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                      <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="12%"  />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Duration">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lbl_duration" runat="server" Text='<%#Eval("Duration") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                                                    <ItemStyle HorizontalAlign="Center" Width="12%"  />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Job Profile">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lbl_job_profile" runat="server" Text='<%#Eval("Job_Profile") %>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="32%" />
                                                                    <ItemStyle HorizontalAlign="Left" Width="32%"  />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="left" colspan="4">
                                                        <hr style="border: 0; border-bottom: 1px solid #999; height: 1px;" />
                                                    </td>
                                                </tr>
                                                <tr id="trDocument" runat="server" visible="false">
                                                    <td colspan="4" align="left">
                                                        <strong>Document </strong>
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
                                                                    <HeaderStyle HorizontalAlign="Center" Width="70%" />
                                                                    <ItemStyle HorizontalAlign="Left" Width="70%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Document Title">
                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblUserdocument_fileName" Text='<%# Eval("Document_file_name") %>'
                                                                            runat="server" Visible="false"></asp:Label>
                                                                        <a id="hrefFile" data-fancybox-type="iframe" runat="server" target="_blank" class="fancybox"
                                                                            rel="group">Click here To see Document</a>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                                                    <ItemStyle HorizontalAlign="Left" Width="30%" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                                <%-------%>
                                                <tr id="trAddDocTitle" runat="server" visible="false">
                                                    <td colspan="4" align="left">
                                                        <strong>Additional Document </strong>
                                                    </td>
                                                </tr>
                                                <tr id="trAddDocGrid" runat="server">
                                                    <td colspan="4" align="left">
                                                        <asp:GridView CssClass="classic-table colored-table" ID="gvBindUserAdditionalDocuments" runat="server" Width="100%" CellPadding="7" BorderColor="#CCCCCC" OnRowDataBound="gvBindUserAdditionalDocuments_RowDataBound" Font-Size="12px" Font-Names="Verdana, Geneva, sans-serif"
                                                            AutoGenerateColumns="false">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Additional Document Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAdditionalDoc_ID" Text='<%# Eval("AdditionalDoc_ID") %>' runat="server"
                                                                            Visible="false"></asp:Label>
                                                                        <asp:Label ID="lblDegree_Id" Text='<%# Eval("Degree_Id") %>' runat="server" Visible="false"></asp:Label>
                                                                        <asp:Label ID="lblAdditionalDoc_name" Text='<%# Eval("AdditionalDoc_name") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="70%" />
                                                                    <ItemStyle HorizontalAlign="Left" Width="70%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Additional Document Title">
                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblAdditionalDoc_file_name" Text='<%# Eval("AdditionalDoc_file_name") %>'
                                                                            runat="server" Visible="false">
                                                                        </asp:Label>
                                                                        <a id="hrefAddtionalFile" data-fancybox-type="iframe" runat="server" target="_blank"
                                                                            class="fancybox" rel="group">Click here To see Document</a>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                                                    <ItemStyle HorizontalAlign="Left" Width="30%" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>

                                                <tr id="trExtraDocumentTitle" runat="server" visible="false">
                                                    <td colspan="4" align="left">
                                                        <strong>Extra Document </strong>
                                                    </td>
                                                </tr>
                                                <tr id="trExtraDocument" runat="server" visible="false">
                                                    <td colspan="4" align="left">
                                                        <asp:GridView CssClass="classic-table colored-table" ID="gvBindExtraDoc" runat="server" Width="100%" CellPadding="7" BorderColor="#CCCCCC" OnRowDataBound="gvBindExtraDoc_RowDataBound" Font-Size="12px" Font-Names="Verdana, Geneva, sans-serif"
                                                            AutoGenerateColumns="false">
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Extra Document Name">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblExtraDocId" Text='<%# Eval("ExtraDocId") %>' runat="server"
                                                                            Visible="false"></asp:Label>
                                                                        <asp:Label ID="lblreg_id" Text='<%# Eval("reg_id") %>' runat="server" Visible="false"></asp:Label>
                                                                        <asp:Label ID="lblExtraDocName" Text='<%# Eval("ExtraDocName") %>' runat="server"></asp:Label>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="70%" />
                                                                    <ItemStyle HorizontalAlign="Left" Width="70%" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Extra Document Title">
                                                                    <HeaderStyle HorizontalAlign="Center" />
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lblExtraDocFileName" Text='<%# Eval("ExtraDocFileName") %>'
                                                                            runat="server" Visible="false">
                                                                        </asp:Label>
                                                                        <a id="hrefExtraFile" data-fancybox-type="iframe" runat="server" target="_blank"
                                                                            class="fancybox" rel="group">Click here To see Document</a>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" Width="30%" />
                                                                    <ItemStyle HorizontalAlign="Left" Width="30%" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </td>
                                                </tr>
                                                <%-------%>
                                                <tr id="bank" runat="server">
                                                    <td colspan="4" align="center">
                                                        <table width="100%" border="0" cellspacing="0" cellpadding="5" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border: 1px solid #ccc;">
                                                            <tr>
                                                                <td colspan="4" align="center"><strong>Bank Transaction  </strong>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" valign="middle">Bank Code:
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <asp:Label ID="lbl_bank_code" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="right" valign="top">Branch Name:
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <asp:Label ID="lbl_branch_name" runat="server" Text=""></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" valign="middle">Journal Number:
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <asp:Label ID="lbl_Journal_number" runat="server"></asp:Label>
                                                                </td>
                                                                <td align="right" valign="middle">Date Of Remitance:
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <asp:Label ID="lbl_DateOfRemitance" runat="server" Text=""></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" valign="middle">Transaction Amount:
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <strong>
                                                                        <asp:Label ID="lbl_transaction_amount" runat="server" Text=""></asp:Label>&nbsp;INR
                                                                    </strong>
                                                                </td>
                                                              <td align="right" valign="middle">Transaction Mode:
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <asp:Label ID="lbltransactionMode" runat="server" Text=""></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                                <%--//--%>
                                                    <tr id="trBankOnline" runat="server" visible="false">
                                                           <td colspan="4" align="center">
                                                         <table width="100%" border="0" cellspacing="0" cellpadding="5" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border: 1px solid #ccc;">
                                                            <tr>
                                                                <td colspan="4" align="center"><strong>Bank Transaction </strong>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" valign="middle">Transaction Number:
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <asp:Label ID="lbl_payment_referenceOnline" runat="server" Text=""></asp:Label>
                                                                </td>
                                                                <td align="right" valign="top">Payment Detail:
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <asp:Label ID="lbl_payment_detailOnline" runat="server" Text=""></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" valign="middle">Transaction Amount:
                                                                </td>
                                                                <td align="left" valign="top">
                                                               <strong>    <asp:Label ID="lbl_Transaction_AmountOnline" runat="server"></asp:Label>&nbsp;INR</strong> 
                                                                </td>
                                                                <td align="right" valign="middle">Transaction Date:
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <asp:Label ID="lbl_payment_dateOnline" runat="server" Text=""></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="right" valign="middle">Transaction Type:
                                                                </td>
                                                                <td align="left" valign="top">
                                                                        <asp:Label ID="lbl_payment_typeOnline" runat="server" Text=""></asp:Label> 
                                                                </td>
                                                                 <td align="right" valign="middle">Transaction Mode:
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <asp:Label ID="lbl_payment_modeOnline" runat="server" Text=""></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                               </td>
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
                                            <%--   <asp:Image ID="img_sign" runat="server" Width="100" Height="100" />     --%>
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
                                        <td align="center">
                                            <asp:Button ID="btn_edit" runat="server" OnClick="btn_edit_Click" Text="Edit" CssClass="button" />
                                        </td>
                                        <td  align="center">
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
