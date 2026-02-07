<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Call_letter_personal_interviewNE.aspx.cs" Inherits="MDLJobPortal2016_Call_letter_personal_interviewNE" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Job Application :: Job Portal :: Mazagon Dock Limited</title>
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
            font-size: 13px;
            font-family: Arial, sans-serif;
        }

        h3 {
            margin-top: 12.0pt;
            margin-right: 0in;
            margin-bottom: 3.0pt;
            margin-left: 0in;
            page-break-after: avoid;
            font-size: 12.0pt;
            font-family: "Cambria","serif";
        }

        p.MsoNormal {
            margin-bottom: .0001pt;
            font-size: 12.0pt;
            font-family: "Times New Roman","serif";
            margin-left: 0in;
            margin-right: 0in;
            margin-top: 0in;
        }

        p.MsoHeader {
            margin-bottom: .0001pt;
            tab-stops: center 3.25in right 6.5in;
            font-size: 12.0pt;
            font-family: "Times New Roman","serif";
            margin-left: 0in;
            margin-right: 0in;
            margin-top: 0in;
        }

        .style2 {
            width: 100.0%;
            border-collapse: collapse;
            font-size: 10.0pt;
            font-family: "Times New Roman", serif;
            border-style: none;
            border-color: inherit;
            border-width: medium;
        }

        .style3 {
            border-collapse: collapse;
            font-size: 10.0pt;
            font-family: "Times New Roman", serif;
            margin-left: 1.0in;
        }

        h1 {
            margin-top: 24.0pt;
            margin-right: 0in;
            margin-bottom: 0in;
            margin-left: 0in;
            margin-bottom: .0001pt;
            line-height: 115%;
            page-break-after: avoid;
            font-size: 14.0pt;
            font-family: "Cambria","serif";
            color: #365F91;
        }

        .shape {
            behavior: url(#default#VML);
        }

        .colored-table th {
            background: #efefef;
            color: #000;
        }

        ol {
            padding: 0 15px 0 35px;
        }

            ol ol {
                padding-top: 7px;
            }

        li {
            padding-bottom: 7px;
            line-height: 22px;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            window.print();
        });
    </script>

</head>
<body>
    <form id="form1" runat="server">

        <div id="divApplicantData" runat="server">
            <table width="830" border="1" align="center" cellpadding="5" cellspacing="0" bordercolor="#999999">
                <%------%>
                <tr>
                    <td align="left" valign="middle">
                        <div>
                            <asp:Label ID="lbl_message" runat="server" Visible="false" /></div>
                        <table border="0" width="80%" cellpadding="0" cellspacing="0" align="center">
                            <tbody>
                                <tr>
                                    <td width="20%">

                                        <img src="images/mdl.png" height="150" width="150" style="margin-right: 20px">
                                    </td>
                                    <td width="80%">
                                        <table border="0" width="100%" cellpadding="5" cellspacing="5">
                                            <tbody>
                                                <tr>
                                                    <td align="center">
                                                        <strong>मांझगाव डॉक शिपबिल्डर्स लिमिटेड / MAZAGON DOCK SHIPBUILDERS LIMITED </strong>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <strong>(भारत सरकार का उपक्रम)/ ( A Government of India Undertaking ) </strong>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="center">
                                                        <strong>डॉकयार्ड रोड, मुंबई - 400 010/ Dockyard Road, Mumbai - 400 010 </strong>
                                                    </td>
                                                </tr>

                                                <tr>
                                                    <td align="center">
                                                        <strong style="text-transform: uppercase;">Interview for the post of <u>
                                                            <asp:Label ID="lbl_job_post1" runat="server" /></u></strong>
                                                    </td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                        <br />
                        <table width="100%" border="0" cellpadding="0" cellspacing="0">
                            <tr>
                                <td align="left">
                                    <asp:Label ID="lbl_advt_no" runat="server" /></td>
                                <td align="right">
                                    <asp:Label ID="lbl_dt_call" runat="server" /></td>
                            </tr>
                        </table>

                        <p>
                            <strong lang="EN-GB">Dear
                                <asp:Label ID="lbl_candidate_full_name" runat="server" />&nbsp;,
                            </strong>
                        </p>
                        <p>
                            <strong>Subject : Interview for the post of <u>
                                <asp:Label ID="lbl_job_post" runat="server" /></u></strong>
                        </p>
                        <p>
                            <strong>Ref :- Advertisement No. <u>
                                <asp:Label ID="lbl_advt_no_1" runat="server" /></u></strong>
                        </p>
                        <p style="height: 5px;">&nbsp;</p>
                        <p>
                            We thank you for responding to our advertisement under reference for the post of <strong>
                                <asp:Label ID="lbl_job_post_1" runat="server" /></strong> and invite you to appear for a personal interview as under:-
                        </p>
                        <br />
                        <div align="center">
                            <table width="100%" border="1" cellpadding="5" cellspacing="0" style="border-collapse: collapse; border: 1px solid #ccc;" class="colored-table">
                                <tr>
                                    <th align="left" width="20%">Date of Interview</th>
                                    <td width="80%"><strong>
                                        <asp:Label ID="lbl_dt_interview" runat="server" /></strong></td>
                                </tr>
                                <tr>
                                    <th align="left">Reporting Time</th>
                                    <td><strong>
                                        <asp:Label ID="lbl_reporting_time" runat="server" /></strong></td>
                                </tr>
                                <tr>
                                    <th align="left">Venue</th>
                                    <td>
                                        <p>
                                            <asp:Label ID="lbl_venue" runat="server" />,
                                            <asp:Label ID="lbl_City" runat="server" />,
                                            <asp:Label ID="lbl_venue_address_1" runat="server" />,
                                            <asp:Label ID="lbl_venue_address_2" runat="server" />,
                                            <asp:Label ID="lbl_venue_address_3" runat="server" />,
                                            <asp:Label ID="lbl_venue_address_4" runat="server" /></p>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <br />

                        <ol type="1">
                            <li>MDL is at a walking distance from Dockyard Road Railway Station [3rd Station from Chhatrapati Shivaji Terminus (CST) Railway Station] on Harbour railway line.</li>
                            <li>You are requested to bring the following documents in <b><u>ORIGINAL</u></b> and a <b><u>self-attested photocopy</u></b> of each for verification at the time of interview:-
                                <ol type="a">
                                    <li>Professional Degree/ Post Graduate Degree/ Provisional Certificate and Mark sheets.</li>
                                    <li>Certificate for proof of Date of Birth [high school or higher secondary school certificate or school leaving certificate] OR Birth Certificate as recorded in Municipal Records/ Records mentioned for Registering birth as per Death/Birth/Marriage Registration Act 1986 OR Baptism Certificate.</li>
                                    <li>Certificate of disability/ Caste Certificate. (If applicable)</li>
                                    <li>For previous employment, certificates of <u>relevant (post-qualification) work experience (other than as trainee)</u>.
                                        <br />
                                        For current employment, please ensure to bring letter of appointment and Last Pay Slip, in case you are not in a position to submit experience certificate.
                                    </li>
                                    <li>You will be reimbursed to and fro by the shortest route on production of original tickets only from the place of residence (as given in your application) to Mumbai, subject to you being interviewed.</li>
                                    <li>Candidates who are employed in Govt. / PSU whose application were not forwarded through proper channel will have to produce <strong>NOC</strong> from their present employer at the time of personal interview failing which they will not be interviewed.</li>

                                </ol>
                            </li>
                            <li><strong>As mobile Phones with Camera, Laptop, CD and Pen Drives are not permitted to be brought inside our company premises, you are advised not to carry the same. However you may bring a mobile phone without camera.</strong></li>
                            <li><strong>Please note that you have been called for personal interview based on the information given by you in your application form. If it is found to be otherwise, or you are not able to produce the documents in support of your claim for eligibility as mentioned in our advertisement, your candidature will not be considered and you will not be allowed to attend the interview.</strong></li>
                            <li>Please bring this call letter with you and show it at our Reception centre for entry.</li>
                            <li>Please confirm to us through email at mdlrec@mazagondock.gov.in whether you will be attending the interview or not.</li>
                            <li>You are requested to submit the enclosed format, duly completed on the day of interview.</li>
                        </ol>
                        <br />
                        <div align="right" style="padding-right: 30px;">
                            <p align="right">For MAZAGON DOCK LIMITED</p>
                            <p>&nbsp;</p>
                            <p align="right">General Manager (HR)</p>
                        </div>

                    </td>
                </tr>

                <%-----------%>
                <tr>
                    <td align="center">
                        <strong>PERSONAL INFORMATION SHEET</strong>
                    </td>
                </tr>
                <tr>
                    <td>
                        <p>
                            <strong>Name of the Candidate:&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lblfname" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lblmiddlename" runat="server"></asp:Label>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:Label ID="lbllastname" runat="server"></asp:Label></strong>
                        </p>
                        <p>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            (First Name)&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            (Middle Name)&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            (Surname)
                        </p>
                        <p>
                            Advertisement Reference Number: &nbsp;&nbsp;&nbsp;<strong><asp:Label ID="lbl_advt_no_2" runat="server" /></strong>
                        </p>

                        <p>
                            Registration Number: <strong>
                                <asp:Label ID="lbluniqueRegiNo" runat="server"></asp:Label></strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; MDL_______________________________________
                        </p>
                    </td>
                </tr>


                <tr>
                    <td align="left">
                        <p>
                            <b>Educational Qualification Details:</b>
                        </p>
                        <p>
                            <table width="100%" border="1" cellpadding="5" cellspacing="0" bgcolor="#efefef" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border: 1px solid #ccc; border-collapse: collapse;">
                                <tr>
                                    <td height="30" width="100" align="center" valign="top">
                                        <strong>Exam Passed</strong>
                                    </td>
                                    <td width="100" align="center" valign="top">
                                        <strong>Course</strong>
                                    </td>
                                    <td width="150" align="center" valign="top">
                                        <strong>Name of Institute</strong>
                                    </td>
                                    <td width="100" align="center" valign="top">
                                        <strong>Year of Passing</strong>
                                    </td>
                                    <td width="100" align="center" valign="top">
                                        <strong>Subject</strong>
                                    </td>
                                    <td width="50" align="center" valign="top">
                                        <strong>% Of Marks</strong>
                                    </td>
                                    <td width="50" align="center" valign="top">
                                        <strong>Class/Div&nbsp;&nbsp;&nbsp; </strong>
                                        &nbsp;</td>
                                </tr>
                                <tr id="tr_SSC" runat="server" visible="true">
                                    <td height="30" align="left" valign="top" bgcolor="#FFFFFF">VIII/ SSC/Army Class I or equivalent</td>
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
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_ssc_Class" runat="server" />
                                    </td>
                                </tr>
                                <tr id="tr_HSC" runat="server" visible="true">
                                    <td height="30" align="left" valign="top" bgcolor="#FFFFFF">HSC/12<sup>th</sup></td>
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
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_hsc_Class" runat="server" />
                                    </td>
                                </tr>
                                <tr id="tr_ITI" runat="server" visible="true">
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
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_ITI_Class" runat="server" />
                                    </td>
                                </tr>
                                <tr id="tr_Apprentice" runat="server" visible="true">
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
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_Apprentice_Class" runat="server" />
                                    </td>
                                </tr>
       
                                <tr id="tr_Other" runat="server" visible="true">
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
                                    <td align="left" valign="top" bgcolor="#FFFFFF">
                                        <asp:Label ID="lbl_others_Class" runat="server" />
                                    </td>
                                </tr>
                            </table>

                            <table id="tbl_Diploma" runat="server" visible="false" width="100%" border="1" cellpadding="5" cellspacing="0" bgcolor="#FFFFFF" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border-collapse: collapse; border: 1px solid #ccc;">
                                <tr>
                                    <td><strong>Diploma :</strong>
                                        <asp:Label ID="lbl_Diploma_No_Of_Sem" runat="server"></asp:Label>
                                        Semester
                                    </td>
                                </tr>

                                <tr bgcolor="#efefef">
                                    <th>Diploma Course Name</th>
                                    <th>Institute Name</th>
                                    <th>Year of Passing</th>
                                    <th>Aggregate Percentage</th>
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
                                        <asp:Label ID="lbl_Diploma_Class" runat="server"> </asp:Label>
                                    </td>
                                </tr>

                                <tr>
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
                            </table>
                            <table id="tbl_Degree" visible="false" runat="server" width="100%" border="1" cellpadding="5" cellspacing="0" bgcolor="#FFFFFF" style="font-family: Verdana, Geneva, sans-serif; font-size: 12px; border-collapse: collapse; border: 1px solid #ccc;">
                                <tr>
                                    <td><strong>Degree :</strong>
                                        <asp:Label ID="lbl_Degree_No_Of_Sem" runat="server"></asp:Label>
                                        Semester
                                    </td>
                                </tr>

                                <tr bgcolor="#efefef">
                                    <th>Degree Course Name</th>
                                    <th>Specialization Name</th>
                                    <th>Institute Name</th>
                                    <th>Year of Passing</th>
                                    <th>Aggregate Percentage</th>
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
                                        <asp:Label ID="lbl_Degree_Class" runat="server"> </asp:Label>
                                    </td>
                                </tr>

                                <tr>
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
                        </p>
                        <div id="divAcademic_OtherInfo" runat="server">
                            <p>
                                <b>Additional Information,if any :
                                    <asp:Label ID="lbl_edu_qua_other" runat="server" Text=""></asp:Label></b>
                            </p>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td align="left">
                        <table width="100%" border="0" align="center" cellpadding="0" cellspacing="0" bordercolor="#999999" style="border-collapse: collapse;">

                            <tr>
                                <td>
                                    <p>
                                        <b>Experience Details (In chronological order starting from present employer):-</b>
                                    </p>
                                    <p>
                                        Total Experience as mentioned in the application form :
                                        <asp:Label ID="lblTotalDuration" runat="server"></asp:Label>
                                    </p>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:GridView ID="GvExperienceDetails" runat="server" AutoGenerateColumns="false" CssClass="colored-table" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0" Width="100%">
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
                                                    <asp:Label ID="txtOrganizationName" runat="server" Text='<%# Eval("Company_Name") %>' Width="90%"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Post Held">
                                                <ItemTemplate>
                                                    <asp:Label ID="txtdesignation" runat="server" Text='<%# Eval("Designation") %>' Width="90%"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Working From">
                                                <ItemTemplate>
                                                    <asp:Label ID="txt_From" runat="server" Text='<%# Eval("Working_From") %>' Width="90%"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Working Till">
                                                <ItemTemplate>
                                                    <asp:Label ID="txt_To" runat="server" Text='<%# Eval("Working_till") %>' Width="90%"></asp:Label>

                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Duration">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_period" runat="server" Width="90%" Text='<%#Eval("Duration") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <b style="mso-bidi-font-weight: normal"></b>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <p align="center">
                                        <i>(Attach additional sheets if required)</i>
                                    </p>
                                    <p>
                                        <b>Have you ever attended interview for any post in MDL?</b> <i>(Strike out whichever is not applicable)</i><b>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; YES / NO</b>
                                    </p>
                                    <p>
                                        <b>(If yes, pl. specify)</b>
                                    </p>
                                    <p>
                                        Name of the post:
                                    </p>
                                    <p>
                                        Date when attended:
                                    </p>
                                    <p>
                                        <o:p></o:p>
                                    </p>
                                    <br />
                                    <b>
                                        <table border="0" style="width: 100%;">
                                            <tr>
                                                <td width="60%">Date:</td>
                                                <td width="30%" align="left">Signature of the Candidate:</td>
                                                <td align="center" width="10%">3</td>
                                            </tr>
                                        </table>
                                    </b>
                                </td>
                            </tr>
                        </table>
                    </td>
            </table>
        </div>
    </form>
</body>
</html>
