<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="JoiningFormPreview.aspx.cs" Inherits="MDLJobPortal_JoiningFormPreview" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script src="js/bootstrap.min.js"></script>
    <link href="css/bootstrap.min.css" rel="stylesheet" />
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">
                <label>Joining Form Preview</label>
            </div>
            <div id="divJoining" runat="server" visible="true">
                <br />
                <br />
                <div class="div-main">
                    <ul id="myTab" class="nav nav-tabs">
                        <li class="" id="link1" style="display: none;"><a href="#form1" data-toggle="tab"><strong>Step 1</strong> </a></li>
                        <li class="active" id="link2"><a href="#form2" data-toggle="tab"><strong>Step 1</strong></a></li>
                        <li class="" id="link3"><a href="#form3" data-toggle="tab"><strong>Step 2</strong></a></li>
                        <li class="" id="link4"><a href="#form4" data-toggle="tab"><strong>Step 3</strong></a></li>
                        <li class="" id="link5"><a href="#form5" data-toggle="tab"><strong>Step 4</strong></a></li>
                        <li class="" id="link6"><a href="#form6" data-toggle="tab"><strong>Step 5</strong></a></li>
                        <li class="" id="link7"><a href="#form7" data-toggle="tab"><strong>Step 6</strong></a></li>
                        <li class="" id="link8"><a href="#form8" data-toggle="tab"><strong>Step 7</strong></a></li>
                        <li class="" id="link9"><a href="#form9" data-toggle="tab"><strong>Step 8</strong></a></li>
                        <li class="" id="link10"><a href="#form10" data-toggle="tab"><strong>Step 9</strong></a></li>
                        <li class="" id="link11"><a href="#form11" data-toggle="tab"><strong>Step 10</strong></a></li>
                        <li class="" id="link12"><a href="#form12" data-toggle="tab"><strong>Step 11</strong></a></li>
                        <li class="" id="link13"><a href="#form13" data-toggle="tab"><strong>Step 12</strong></a></li>
                    </ul>
                    <div id="myTabContent" class="tab-content">
                        <div class="tab-pane fade" id="form1">
                            <div id="page-1" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tbody>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo.png"></td>
                                                            <td valign="top" align="center"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br>
                                                                (भारत सरकार का उपक्रम)<br>
                                                                MAZAGON DOCK SHIPBUILDERS LIMITED<br>
                                                                (A Government of India Undertaking)<br>
                                                                CIN No. U35100MH1934GOI002079<br>
                                                                Contact No. : 022-23764108/ 4174 </strong></td>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo-makeinindia.png"></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">&nbsp;</td>
                                                            <td valign="top" align="center"><strong>नियुक्ति की जाँच सूची </strong>CHECKLIST FOR JOINING</td>
                                                            <td valign="top" align="center">&nbsp;</td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-top: 10px;">
                                                    <tbody>
                                                        <tr>
                                                            <td><strong>हमारे नियुक्ति  पत्र संख्या</strong>
                                                                <label id="lblAppointment_letter_number1" runat="server" class="dash-text"></label>
                                                                <strong>दिनांक</strong>
                                                                <label id="lblAppointment_letter_date1" runat="server" class="dash-text"></label>
                                                                ,<strong>के अनुसार</strong>
                                                                <label id="lblName1" runat="server" class="dash-text"></label>
                                                                <strong>ने</strong> <strong>दिनांक</strong>
                                                                <label id="lblReported_Joining_date1" runat="server" class="dash-text"></label>
                                                                <strong>को</strong>
                                                                <label id="lblJob_title_Hindi" runat="server" class="dash-text"></label>
                                                                <strong>पद पर नियुक्त  होने हेतु उपस्थित हुए हैं | </strong></td>
                                                        </tr>
                                                        <tr>
                                                            <td>In response to our appointment letter No.
              <label id="lblAppointment_letter_number" runat="server" class="dash-text"></label>
                                                                Dated
               <label id="lblAppointment_letter_date" runat="server" class="dash-text"></label>
                                                                , 
                                                                <label id="lblName" runat="server" class="dash-text"></label>
                                                                has presented himself/ herself for joining on.
              <label id="lblReported_Joining_date" runat="server" class="dash-text"></label>
                                                                for the post of
                  <label id="lblJobTitle" runat="server" class="dash-text"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td><strong>उनके निम्नलिखित दस्तावेज़ सत्यापित किए  गये </strong><strong>|</strong> Following  documents were verified </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>

                                            <td valign="top" align="left" colspan="3">

                                                <table border="0" cellspacing="0" cellpadding="0">
                                                    <tbody>
                                                        <tr>
                                                            <td width="64" align="center" style="border: 1px solid #000;"><strong>क्र.सं.</strong><br>
                                                                Sl. No.<strong> </strong></td>
                                                            <td width="552" align="center" colspan="2" style="border: 1px solid #000; border-left: none;"><strong>विवरण </strong>&nbsp;Details </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="64" align="center" style="border: 1px solid #000; border-top: none;">1</td>
                                                            <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>जन्म तिथि    प्रमाणपत्र</strong> DOB Certificate </td>
                                                            <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblDOB_Certificate_doc" runat="server"></label>
                                                            </td>

                                                        </tr>

                                                        <tr>
                                                            <td width="64" align="center" style="border: 1px solid #000; border-top: none;">2 </td>
                                                            <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>स्नातक प्रमाणपत्र</strong> Graduation    Certificate </td>
                                                            <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblGraduation_Certificate_doc" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="64" align="center" style="border: 1px solid #000; border-top: none;">3 </td>
                                                            <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>स्नातकोत्तर प्रमाणपत्र</strong> Post    Graduation Certificate </td>
                                                            <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPost_Graduation_Certificate_doc" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="64" align="center" style="border: 1px solid #000; border-top: none;">4</td>
                                                            <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>अनुभव प्रमाणपत्र</strong> Experience    certificate </td>
                                                            <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblExperience_certificate_doc" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="64" align="center" style="border: 1px solid #000; border-top: none;">5 </td>
                                                            <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>अनापत्ति प्रमाणपत्र</strong> NOC / <strong>टर्नोवर </strong>Turnover </td>
                                                            <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblTurnover_doc" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="64" align="center" style="border: 1px solid #000; border-top: none;">6 </td>
                                                            <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>अ.जा./ अ.ज.जा.</strong><strong>, नान क्रिमी लेयर (अन्य पिछड़े वर्ग के    मामले में) प्रमाणपत्र</strong> SC/ST, NCL    (in case of OBC) Certificate </td>
                                                            <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblCategory_certificate_doc" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="64" align="center" style="border: 1px solid #000; border-top: none;">7</td>
                                                            <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>`</strong><strong> 500 </strong><strong>का बॉन्ड (प्रशिक्षु अधिकारियों के लिए)</strong>
                                                                <br>
                                                                Rs. 500/- Bond (For ETs) </td>
                                                            <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblFive_HundredBond_doc" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="64" align="center" style="border: 1px solid #000; border-top: none;">8 </td>
                                                            <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>पी वी आर</strong>&nbsp; PVR </td>
                                                            <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPVR_doc" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="64" align="center" style="border: 1px solid #000; border-top: none;">9 </td>
                                                            <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>चिकित्सा जाँच</strong> Medical </td>
                                                            <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblMedical_doc" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="64" align="center" style="border: 1px solid #000; border-top: none;">10 </td>
                                                            <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>पैन कार्ड</strong> Pan Card No. </td>
                                                            <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPan_doc" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="64" align="center" style="border: 1px solid #000; border-top: none;">11 </td>
                                                            <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>आधार कार्ड </strong>Aadhar Card<strong> </strong></td>
                                                            <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblAadhar_doc" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-top: 10px;">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left"><strong>उपरोक्त प्रमाणपत्रों को सत्यापित किया गया और वह ठीक पाये गये | अत: उन्हे नियुक्त करने की अनुमति दे दी जाय | निदेशक के आदेश अनुसार वह
                                                                <label>______________ </label>
                                                                प्रभाग मे नियुक्त होंगे|</strong></td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" align="left">The above certificates were verified and found in order. In view of the above we may allow him/ her to join duty. He/ she may be posted under
                                                                <label>_________________</label>
                                                                as per instructions of Director.</td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" align="right" style="padding-top: 70px;"><strong>प्रबंधक (मा.सं.समवाय</strong> </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>

                            <div class="bottom-button-div">
                                <asp:Button ID="btnEditForm1" runat="server" OnClick="btnEdit1_Click" class="button" Text="Edit" />
                                <a href="#form2" data-toggle="tab" class="button" onclick="Tabclick('link2')"><strong>Next</strong> </a>
                            </div>
                        </div>
                        <div class="tab-pane fade active in" id="form2">
                            <div id="page-2" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tbody>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo.png"></td>
                                                            <td valign="top" align="center"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br>
                                                                (भारत सरकार का उपक्रम)<br>
                                                                MAZAGON DOCK SHIPBUILDERS LIMITED<br>
                                                                (A Government of India Undertaking)<br>
                                                                CIN No. U35100MH1934GOI002079<br>
                                                                Contact No. : 022-23764108/ 4174 </strong></td>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo-makeinindia.png"></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left">&nbsp;</td>
                                                            <td valign="top" align="left">मुख्य प्रबंधक (मा.सं.- समवाय) Chief Manager (HR-CR)
                                                                <br>
                                                                माझगांव डॉक शिपबिल्डर्स लिमिटेड Mazagon Dock Shipbuilders Limited</td>
                                                            <td valign="top" align="left">&nbsp;</td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">&nbsp;</td>
                                                            <td valign="top" align="center">विषय : कंपनी में नियुक्ति |<br>
                                                                Sub: Appointment in the Company.</td>
                                                            <td valign="top" align="center">&nbsp;</td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left">महोदय Sir,</td>
                                                        </tr>

                                                        <tr>
                                                            <td valign="top" align="left">नियुक्ति पत्र संख्या
                                                                <label id="lblAppointment_letter_number2" runat="server" class="dash-text"></label>
                                                                ,
                                                                दिनांक
                                                                <label id="lblAppointment_letter_date2" runat="server" class="dash-text"></label>
                                                                ,के अनुसार मैं
                                                                <label id="lblName2" runat="server" class="dash-text"></label>
                                                                &nbsp; दिनांक
                                                                <label id="lblReported_Joining_date2" runat="server" class="dash-text"></label>
                                                                को
                                                                <label id="lblJob_title_Hindi1" runat="server" class="dash-text"></label>
                                                                पद पर नियुक्त होने हेतु उपस्थित  हुआ/ हुई हूँ | मुझे कृपया इसकी अनुमति दे |</td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" align="left">In response to your appointment letter
                                                                <label id="lblAppointment_letter_number3" runat="server" class="dash-text"></label>
                                                                dated 
                                                                <label id="lblAppointment_letter_date3" runat="server" class="dash-text"></label>
                                                                I 
                                                                <label id="lblName3" runat="server" class="dash-text"></label>
                                                                reported for joining on
                                                                <label id="lblReported_Joining_date3" runat="server" class="dash-text"></label>
                                                                for the post of
                                                                <label id="lblJob_title1" runat="server" class="dash-text"></label>
                                                                Please grant me permission.
                                                            </td>
                                                        </tr>

                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="padding-top: 50px;">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" width="65%">&nbsp;</td>
                                                            <td valign="top" align="center" width="35%">भवदीय  Yours Faithfully</td>
                                                        </tr>

                                                        <tr>
                                                            <td valign="top" align="left" width="65%">&nbsp;</td>
                                                            <td valign="top" align="center" width="35%" style="padding-top: 60px;">हस्ताक्षर Signature</td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="padding-top: 10px;">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" width="60%">&nbsp;</td>
                                                            <td valign="top" align="left" width="10%">दिनांक
                                                                <br>
                                                                Date</td>
                                                            <td valign="bottom" align="left" width="30%">:
                                                                <label>-----------------------------------</label></td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" align="left" width="60%">&nbsp;</td>
                                                            <td valign="top" align="left" width="10%">नाम
                                                                <br>
                                                                Name </td>
                                                            <td valign="bottom" align="left" width="30%">:
                                                                <label>-----------------------------------</label></td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" align="left" width="60%">&nbsp;</td>
                                                            <td valign="top" align="left" width="10%">मोबाइल नंबर
                                                                <br>
                                                                Mobile No.</td>
                                                            <td valign="bottom" align="left" width="30%">:
                                                                <label>-----------------------------------</label></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>

                                    </tbody>
                                </table>
                            </div>

                            <div class="bottom-button-div">
                                <asp:Button ID="btnEditForm2" runat="server" OnClick="btnEdit1_Click" class="button" Text="Edit" />
                                <a href="#form1" style="display: none;" data-toggle="tab" class="button" onclick="Tabclick('link1')"><strong>Previous</strong> </a>
                                <a href="#form3" data-toggle="tab" class="button" onclick="Tabclick('link3')"><strong>Next</strong> </a>
                            </div>
                        </div>

                        <div class="tab-pane fade" id="form3">
                            <div id="page-3" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tbody>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo.png"></td>
                                                            <td valign="top" align="center"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br>
                                                                (भारत सरकार का उपक्रम)<br>
                                                                MAZAGON DOCK SHIPBUILDERS LIMITED<br>
                                                                (A Government of India Undertaking)<br>
                                                                CIN No. U35100MH1934GOI002079<br>
                                                                Contact No. : 022-23764108/ 4174 </strong></td>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo-makeinindia.png"></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">&nbsp;</td>
                                                            <td valign="top" align="center"><strong>BIO-DATA SHEET – EXECUTIVES</strong>
                                                                <br>
                                                                (Please fill the form in BLOCK LETTERS; Fields marked as * are compulsory)</td>
                                                            <td valign="top" align="center">&nbsp;</td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td width="6%" rowspan="4" align="center" style="border: 1px solid #000;"><strong>1</strong></td>
                                                            <td width="17%" rowspan="4" style="border: 1px solid #000; border-left: none;"><strong>Full    Name of the Executive*</strong><br>
                                                                (As mentioned in SSC/Xth    Std. Marks Card/ Certificate)<strong></strong></td>
                                                            <td width="4%" colspan="20" style="border: 1px solid #000; border-left: none; border-bottom: none;">
                                                                <label id="lblsalutation" runat="server"></label>
                                                            </td>
                                                            <%-- <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none;">
                                                                <label id="lbl_Name1" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none;">
                                                                <label id="lbl_Name2" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="5" style="border: 1px solid #000; border-left: none;">
                                                                <label id="lbl_Name3" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none;">
                                                                <label id="lbl_Name4" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none;">
                                                                <label id="lbl_Name5" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none; border-right: none;">
                                                                <label id="lbl_Name6" runat="server"></label>
                                                            </td>--%>
                                                            <td width="21%" colspan="12" rowspan="7" valign="top" align="center" style="border: 1px solid #000;"><strong>Verified by<br />
                                                            </strong>(office use only)<strong></strong></td>
                                                            <td width="18%" colspan="6" rowspan="7" align="center" style="border: 1px solid #000; border-left: none;">
                                                                <img id="img_photo" runat="server" height="100" width="100" /></td>
                                                        </tr>
                                                        <tr>
                                                            <td width="4%" colspan="20" style="border: 1px solid #000; border-left: none; border-top: none; border-bottom: none;">
                                                                <label id="lbl_Name7" runat="server"></label>
                                                            </td>
                                                            <%--  <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name8" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name9" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name10" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="5" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name11" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name12" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name13" runat="server"></label>
                                                            </td>
                                                            <td width="4%" style="border: 1px solid #000; border-top: none; border-right: none; border-left: none">
                                                                <label id="lbl_Name14" runat="server"></label>
                                                            </td>--%>
                                                        </tr>
                                                        <tr>
                                                            <td width="4%" colspan="20" style="border: 1px solid #000; border-left: none; border-top: none; border-bottom: none;">
                                                                <label id="lbl_Name15" runat="server"></label>
                                                            </td>
                                                            <%--  <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name16" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name17" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name18" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="5" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name19" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name20" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name21" runat="server"></label>
                                                            </td>
                                                            <td width="4%" style="border: 1px solid #000; border-top: none; border-right: none; border-left: none">
                                                                <label id="lbl_Name22" runat="server"></label>
                                                            </td>--%>
                                                        </tr>
                                                        <tr>
                                                            <td width="4%" colspan="20" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name23" runat="server"></label>
                                                            </td>
                                                            <%--  <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name24" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name25" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name26" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="5" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name27" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name28" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lbl_Name29" runat="server"></label>
                                                            </td>
                                                            <td width="4%" style="border: 1px solid #000; border-top: none; border-right: none; border-left: none">
                                                                <label id="lbl_Name30" runat="server"></label>
                                                            </td>--%>
                                                        </tr>
                                                        <tr>
                                                            <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>2</strong></td>
                                                            <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Present scale
                                                                <br>
                                                                and Basic pay *</strong></td>
                                                            <td width="19%" colspan="11" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPresent" runat="server"></label>
                                                            </td>
                                                            <td width="16%" colspan="9" style="border: 1px solid #000; border-left: none; border-top: none; border-right: none;">
                                                                <label id="lblBasic" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>3</strong></td>
                                                            <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Date of
                                                                <br>
                                                                Joining *</strong></td>
                                                            <td colspan="20" width="4%" align="left" style="border: 1px solid #000; border-left: none; border-top: none; border-right: none;">
                                                                <label id="lblJD1" runat="server"></label>
                                                            </td>
                                                            <%-- <td width="4%" colspan="2" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblJD2" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="2" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblJM1" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblJM2" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="5" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblJY1" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblJY2" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblJY3" runat="server"></label>
                                                            </td>
                                                            <td width="4%" align="center" style="border: 1px solid #000; border-left: none; border-top: none; border-right: none;">
                                                                <label id="lblJY4" runat="server"></label>
                                                            </td>--%>
                                                        </tr>
                                                        <tr>
                                                            <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>4</strong></td>
                                                            <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Date of Birth *</strong></td>
                                                            <td colspan="20" width="4%" align="left" style="border: 1px solid #000; border-left: none; border-top: none; border-right: none;">
                                                                <label id="lblDD1" runat="server"></label>
                                                            </td>
                                                            <%--  <td width="4%" colspan="2" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblDD2" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="2" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblDM1" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblDM2" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="5" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblDY1" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblDY2" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="3" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblDY3" runat="server"></label>
                                                            </td>
                                                            <td width="4%" align="center" style="border: 1px solid #000; border-left: none; border-top: none; border-right: none;">
                                                                <label id="lblDY4" runat="server"></label>
                                                            </td>--%>
                                                        </tr>
                                                        <tr>
                                                            <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>5</strong></td>
                                                            <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Nationality*</strong></td>
                                                            <td width="22%" colspan="13" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblNationality" runat="server"></label>
                                                            </td>
                                                            <td width="29%" colspan="15" align="center" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>State of Domicile*</strong></td>
                                                            <td width="23%" colspan="10" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblStateofDomicile" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>6</strong></td>
                                                            <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Religion*</strong></td>
                                                            <td width="16%" colspan="6" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblReligion" runat="server"></label>
                                                            </td>
                                                            <td width="5%" colspan="7" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>6.a.</strong></td>
                                                            <td width="35%" colspan="19" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Whether    SC/ST/OBC/GEN?*</strong></td>
                                                            <td width="18%" colspan="6" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblCategory" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>7</strong></td>
                                                            <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>PWD (Tick)</strong></td>
                                                            <td width="12%" colspan="4" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <input id="chkOH" runat="server" type="checkbox" disabled="disabled" />OH</td>
                                                            <td width="17%" colspan="13" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <input id="chkVH" runat="server" type="checkbox" disabled="disabled" />VH</td>
                                                            <td width="17%" colspan="7" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <input id="chkHH" runat="server" type="checkbox" disabled="disabled" />HH</td>
                                                            <td width="28%" colspan="14" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <input id="chkExServiceman" runat="server" type="checkbox" disabled="disabled" />Ex-Serviceman</td>
                                                        </tr>
                                                        <tr>
                                                            <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>8</strong></td>
                                                            <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Whether Minority</strong></td>
                                                            <td width="18%" colspan="9" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblMinority" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="5" align="center" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>9</strong></td>
                                                            <td width="15%" colspan="7" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Identification    Mark</strong></td>
                                                            <td width="13%" colspan="6" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblIdentification" runat="server"></label>
                                                            </td>
                                                            <td width="4%" colspan="4" align="center" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>10</strong></td>
                                                            <td width="10%" colspan="5" align="center" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Blood    Group</strong></td>
                                                            <td width="8%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblBloodGroup" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>10</strong></td>
                                                            <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Marital    Status (Tick)*</strong></td>
                                                            <td width="16%" colspan="6" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <input id="chkMarried" runat="server" type="checkbox" disabled="disabled" />Married</td>
                                                            <td width="25%" colspan="16" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <input id="chkUnmarried" runat="server" type="checkbox" disabled="disabled" />Unmarried</td>
                                                            <td width="16%" colspan="11" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <input id="chkDivorcee" runat="server" type="checkbox" disabled="disabled" />Divorcee</td>
                                                            <td width="17%" colspan="5" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <input id="chkWidower" runat="server" type="checkbox" disabled="disabled" />Widower</td>
                                                        </tr>
                                                        <tr>
                                                            <td width="6%" rowspan="5" align="center" style="border: 1px solid #000; border-top: none;"><strong>11</strong></td>
                                                            <td width="17%" rowspan="5" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Permanent    Address*</strong></td>
                                                            <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPAddressLine1" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPAddressLine2" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="19%" colspan="10" style="border: 1px solid #000; border-left: none; border-top: none;">City:
                                                                <label id="lblPCity" runat="server"></label>
                                                            </td>
                                                            <td width="23%" colspan="13" style="border: 1px solid #000; border-left: none; border-top: none;">Pin Code:
                                                                <label id="lblPPinCode" runat="server"></label>
                                                            </td>
                                                            <td width="6%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;"></td>
                                                            <td width="6%" colspan="5" style="border: 1px solid #000; border-left: none; border-top: none;"></td>
                                                            <td width="3%" colspan="4" style="border: 1px solid #000; border-left: none; border-top: none;"></td>
                                                            <td width="5%" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                                            <td width="5%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                                            <td width="5%" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                                        </tr>
                                                        <tr>
                                                            <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">Telephone / Landline:
                                                                <label id="lblPLandline" runat="server"></label>
                                                                &nbsp;&nbsp;&nbsp; Mobile :&nbsp;&nbsp;&nbsp;
                                                                <label id="lblPMobile" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">Residing Since:&nbsp;&nbsp;
                                                                <label id="lblPResidingSince" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="6%" rowspan="5" align="center" style="border: 1px solid #000; border-top: none;"><strong>12</strong></td>
                                                            <td width="17%" rowspan="5" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Local    Address *</strong></td>
                                                            <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblLAddressLine1" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblLAddressLine2" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="19%" colspan="10" style="border: 1px solid #000; border-left: none; border-top: none;">City:
                                                                <label id="lblLCity" runat="server"></label>
                                                            </td>
                                                            <td width="23%" colspan="13" style="border: 1px solid #000; border-left: none; border-top: none;">Pin Code :
                                                                <label id="lblLPinCode" runat="server"></label>
                                                            </td>
                                                            <td width="6%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                                            <td width="6%" colspan="5" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                                            <td width="3%" colspan="4" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                                            <td width="5%" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                                            <td width="5%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                                            <td width="5%" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                                        </tr>
                                                        <tr>
                                                            <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">State : 
                                                                <label id="lblLState" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">Telephone / Landline: 
                                                                <label id="lblLLandline" runat="server"></label>
                                                                &nbsp;&nbsp;&nbsp; Mobile :&nbsp;&nbsp;&nbsp;Mobile :
                                                                <label id="lblLMobile" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>13</strong></td>
                                                            <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Personal Email ID</strong></td>
                                                            <td width="49%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPersonal_Email_ID" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>13.a</strong></td>
                                                            <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;">(repeat in BLOCK letters)</td>
                                                            <td width="49%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPersonal_Email_ID_BL" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3"></td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEditForm3" runat="server" OnClick="btnEdit2_Click" class="button" Text="Edit" />
                                <a href="#form2" data-toggle="tab" class="button" onclick="Tabclick('link2')"><strong>Previous</strong> </a>
                                <a href="#form4" data-toggle="tab" class="button" onclick="Tabclick('link4')"><strong>Next</strong> </a>

                            </div>
                        </div>
                        <div class="tab-pane fade" id="form4">
                            <div id="page-4" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tbody>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo.png"></td>
                                                            <td valign="top" align="center"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br>
                                                                (भारत सरकार का उपक्रम)<br>
                                                                MAZAGON DOCK SHIPBUILDERS LIMITED<br>
                                                                (A Government of India Undertaking)<br>
                                                                CIN No. U35100MH1934GOI002079<br>
                                                                Contact No. : 022-23764108/ 4174 </strong></td>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo-makeinindia.png"></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td width="4%" rowspan="4" align="center" style="border: 1px solid #000;"><strong>14</strong></td>
                                                            <td width="18%" rowspan="4" style="border: 1px solid #000; border-left: none;"><strong>Name Relationship and address of person to be contacted in case of Emergency *</strong></td>
                                                            <td width="33%" colspan="2" style="border: 1px solid #000; border-left: none;">
                                                                <label id="lblEPersonName" runat="server"></label>
                                                            </td>
                                                            <td width="17%" colspan="3" align="center" style="border: 1px solid #000; border-left: none;"><strong>Relationship</strong></td>
                                                            <td width="26%" colspan="5" style="border: 1px solid #000; border-left: none;">
                                                                <label id="lblERelationship" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="77%" colspan="10" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblEAddressLine1" runat="server"></label>
                                                                <label id="lblEAddressLine2" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="6%" style="border: 1px solid #000; border-left: none; border-top: none;">City</td>
                                                            <td width="22%" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblECity" runat="server"></label>
                                                            </td>
                                                            <td width="16%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">Pin Code</td>
                                                            <td width="6%" colspan="6" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblEPinCode" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="14%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">Telephone / Landline </td>
                                                            <td width="28%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblELandline" runat="server"></label>
                                                            </td>
                                                            <td width="14%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">Mobile </td>
                                                            <td width="14%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblEMobile" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td width="5%" align="center" style="border: 1px solid #000;"><strong>15</strong></td>
                                                            <td width="94%" colspan="24" style="border: 1px solid #000; border-left: none;"><strong>Details of Immediate Family Members*</strong></td>
                                                        </tr>
                                                        <tr>
                                                            <td width="39%" colspan="16" align="center" style="border: 1px solid #000; border-top: none;">Full Name</td>
                                                            <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">Occupation</td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">Net Income    in ` p.m. </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">Staying    with you?</td>
                                                            <td width="27%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">Date of    Birth</td>
                                                        </tr>

                                                        <tr>
                                                            <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Father</td>
                                                            <td width="24%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblFName" runat="server"></label>

                                                            </td>
                                                            <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblFOccupation" runat="server"></label>

                                                            </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblFNetIncome" runat="server"></label>
                                                            </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblFStaying" runat="server"></label>
                                                            </td>
                                                            <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblFBirthDate" runat="server"></label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Mother</td>
                                                            <td width="24%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblMName" runat="server"></label>
                                                            </td>
                                                            <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblMOccupation" runat="server"></label>
                                                            </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblMNetIncome" runat="server"></label>
                                                            </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblMStaying" runat="server"></label>
                                                            </td>
                                                            <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblMBirthDate" runat="server"></label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Spouse</td>
                                                            <td width="24%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSPName" runat="server"></label>
                                                            </td>
                                                            <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSPOccupation" runat="server"></label>
                                                            </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSPNetIncome" runat="server"></label>
                                                            </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSPStaying" runat="server"></label>
                                                            </td>
                                                            <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSPBirthDate" runat="server"></label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Sibling (1)</td>
                                                            <td width="24%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSIName1" runat="server"></label>
                                                            </td>
                                                            <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSPOccupation1" runat="server"></label>
                                                            </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSPNetIncome1" runat="server"></label>
                                                            </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSPStaying1" runat="server"></label>
                                                            </td>
                                                            <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSPBirthDate1" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Sibling (2)</td>
                                                            <td width="24%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSIName2" runat="server"></label>
                                                            </td>
                                                            <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSIOccupation2" runat="server"></label>
                                                            </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSINetIncome2" runat="server"></label>
                                                            </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSIStaying2" runat="server"></label>
                                                            </td>
                                                            <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSIBirthDate2" runat="server"></label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Sibling (3)</td>
                                                            <td width="24%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSIName3" runat="server"></label>
                                                            </td>
                                                            <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSIOccupation3" runat="server"></label>
                                                            </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSINetIncome3" runat="server"></label>
                                                            </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSIStaying3" runat="server"></label>
                                                            </td>
                                                            <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblSIBirthDate3" runat="server"></label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Child 1</td>
                                                            <td width="26%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblCName1" runat="server"></label>
                                                                <br />
                                                                <label id="lblCGender1" runat="server"></label>
                                                            </td>
                                                            <td width="13%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblCOccupation1" runat="server"></label>
                                                            </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblCNetIncome1" runat="server"></label>
                                                            </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblCStaying1" runat="server"></label>
                                                            </td>
                                                            <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblCBirthDate1" runat="server"></label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td width="11%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Child 2</td>
                                                            <td width="13%" colspan="14" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblCName2" runat="server"></label>
                                                                <br />
                                                                <label id="lblCGender2" runat="server"></label>
                                                            </td>
                                                            <td width="13%" style="border: 1px solid #000; border-left: none; border-top: none;" align="center">
                                                                <label id="lblCOccupation2" runat="server"></label>
                                                            </td>
                                                            <td width="9%" style="border: 1px solid #000; border-left: none; border-top: none;" align="center">
                                                                <label id="lblCNetIncome2" runat="server"></label>
                                                            </td>
                                                            <td width="9%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblCStaying2" runat="server"></label>
                                                            </td>
                                                            <td width="24%" colspan="6" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblCBirthDate2" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="center" colspan="3">(Note: Mention the Company Name &amp; Designation if family member is Salaried) </td>

                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" width="100%">Personal Number:
              <table border="0" cellspacing="0" cellpadding="0" align="left" width="100%">
                  <tbody>
                      <tr>
                          <td width="40%">
                              <table border="0" cellspacing="0" cellpadding="0" align="left" width="100%">
                                  <tbody>
                                      <tr>
                                          <td width="45" style="border: 1px solid #000;">1</td>
                                          <td width="45" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                          <td width="45" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                          <td width="45" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                          <td width="45" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                          <td width="45" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                      </tr>
                                  </tbody>
                              </table>
                          </td>
                          <td width="60%">Signature &amp; Date:
                    <label>__________________________________</label></td>
                      </tr>
                  </tbody>
              </table>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEditForm4" runat="server" OnClick="btnEdit3_Click" class="button" Text="Edit" />
                                <a href="#form3" data-toggle="tab" class="button" onclick="Tabclick('link3')"><strong>Previous</strong> </a>
                                <a href="#form5" data-toggle="tab" class="button" onclick="Tabclick('link5')"><strong>Next</strong> </a>
                            </div>
                        </div>


                        <div class="tab-pane fade" id="form5">
                            <div id="page-5" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tbody>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo.png"></td>
                                                            <td valign="top" align="center"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br>
                                                                (भारत सरकार का उपक्रम)<br>
                                                                MAZAGON DOCK SHIPBUILDERS LIMITED<br>
                                                                (A Government of India Undertaking)<br>
                                                                CIN No. U35100MH1934GOI002079<br>
                                                                Contact No. : 022-23764108/ 4174 </strong></td>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo-makeinindia.png"></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3" id="tblLanguages" runat="server"></td>
                                        </tr>

                                        <tr>
                                            <td valign="top" align="left" colspan="3" id="tblEducational" runat="server"></td>
                                        </tr>

                                        <tr>
                                            <td valign="top" align="left" colspan="3" id="tblMembership" runat="server"></td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3" id="tblShortTermCourse" runat="server"></td>
                                        </tr>
                                        <%--  <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td width="7%" align="center" style="border: 1px solid #000;"><strong>19</strong></td>
                                                            <td width="92%" colspan="3" style="border: 1px solid #000; border-left: none;"><strong>Short term Courses attended</strong></td>
                                                        </tr>
                                                        <tr>
                                                            <td width="60%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Course Name</td>
                                                            <td width="19%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">From</td>
                                                            <td width="19%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">To</td>
                                                        </tr>
                                                        <tr>
                                                            <td width="60%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;"><strong>
                                                                <label id="lblSCouseName" runat="server"></label>
                                                            </strong></td>
                                                            <td width="19%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>
                                                                <label id="lblSFromDate" runat="server"></label>
                                                            </strong></td>
                                                            <td width="19%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>
                                                                <label id="lblSTodate" runat="server"></label>
                                                            </strong></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>--%>
                                        <tr>
                                            <td valign="top" align="left" colspan="3" id="tblSportsActivities" runat="server"></td>
                                        </tr>
                                       <%-- <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td width="7%" align="center" style="border: 1px solid #000;"><strong>20</strong></td>
                                                            <td width="92%" colspan="3" style="border: 1px solid #000; border-left: none;"><strong>Sports/ Co-Curricular Activities</strong></td>
                                                        </tr>
                                                        <tr>
                                                            <td width="60%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;">Sports/ Co-Curricular Activities</td>
                                                            <td width="19%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">Level at which represented. (e.g. University, State, National etc.)</td>
                                                            <td width="19%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">Month &amp; Year when represented</td>
                                                        </tr>
                                                        <tr>
                                                            <td width="60%" colspan="2" align="center" style="border: 1px solid #000; border-top: none;"><strong>
                                                                <label id="lblSpSportName" runat="server"></label>
                                                            </strong></td>
                                                            <td width="19%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>
                                                                <label id="lblSpRepresentedLevel" runat="server"></label>
                                                            </strong></td>
                                                            <td width="19%" align="center" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>
                                                                <label id="lblSpRepresntedDate" runat="server"></label>
                                                            </strong></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>--%>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" width="100%">Personal Number:
              <table border="0" cellspacing="0" cellpadding="0" align="left" width="100%">
                  <tbody>
                      <tr>
                          <td width="40%">
                              <table border="0" cellspacing="0" cellpadding="0" align="left" width="100%">
                                  <tbody>
                                      <tr>
                                          <td width="45" style="border: 1px solid #000;">1</td>
                                          <td width="45" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                          <td width="45" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                          <td width="45" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                          <td width="45" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                          <td width="45" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                      </tr>
                                  </tbody>
                              </table>
                          </td>
                          <td width="60%">Signature &amp; Date:
                    <label>__________________________________</label></td>
                      </tr>
                  </tbody>
              </table>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEditForm5" runat="server" OnClick="btnEdit4_Click" class="button" Text="Edit" />
                                <a href="#form4" data-toggle="tab" class="button" onclick="Tabclick('link4')"><strong>Previous</strong> </a>
                                <a href="#form6" data-toggle="tab" class="button" onclick="Tabclick('link6')"><strong>Next</strong> </a>
                            </div>
                        </div>

                        <div class="tab-pane fade" id="form6">
                            <div id="page-6" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tbody>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo.png"></td>
                                                            <td valign="top" align="center"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br>
                                                                (भारत सरकार का उपक्रम)<br>
                                                                MAZAGON DOCK SHIPBUILDERS LIMITED<br>
                                                                (A Government of India Undertaking)<br>
                                                                CIN No. U35100MH1934GOI002079<br>
                                                                Contact No. : 022-23764108/ 4174 </strong></td>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo-makeinindia.png"></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3" id="tblPreviousWorkExp" runat="server"></td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" width="100%">Personal Number:
              <table border="0" cellspacing="0" cellpadding="0" align="left" width="100%">
                  <tbody>
                      <tr>
                          <td width="40%">
                              <table border="0" cellspacing="0" cellpadding="0" align="left" width="100%">
                                  <tbody>
                                      <tr>
                                          <td width="45" style="border: 1px solid #000;">1</td>
                                          <td width="45" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                          <td width="45" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                          <td width="45" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                          <td width="45" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                          <td width="45" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                      </tr>
                                  </tbody>
                              </table>
                          </td>
                          <td width="60%">Signature &amp; Date:
                    <label>__________________________________</label></td>
                      </tr>
                  </tbody>
              </table>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEditform6" runat="server" OnClick="btnEdit4_Click" class="button" Text="Edit" />
                                <a href="#form5" data-toggle="tab" class="button" onclick="Tabclick('link5')"><strong>Previous</strong> </a>
                                <a href="#form7" data-toggle="tab" class="button" onclick="Tabclick('link7')"><strong>Next</strong> </a>
                            </div>
                        </div>

                        <div class="tab-pane fade" id="form7">
                            <div id="page-7" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tbody>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo.png"></td>
                                                            <td valign="top" align="center"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br>
                                                                (भारत सरकार का उपक्रम)<br>
                                                                MAZAGON DOCK SHIPBUILDERS LIMITED<br>
                                                                (A Government of India Undertaking)<br>
                                                                CIN No. U35100MH1934GOI002079<br>
                                                                Contact No. : 022-23764108/ 4174 </strong></td>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo-makeinindia.png"></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">

                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left">I hereby certify that I have been made acquainted with the provision of the <strong>Official Secrets Act, 1923</strong> (19 of 1923) especially Section 5 amended thereafter, and that I understand that I am liable in case of breach of Official trust, to the penalties detailed in the Act and Ordinance.</td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">

                                                    <tbody>
                                                        <tr>
                                                            <td width="50%">Place: Mumbai</td>
                                                            <td width="50%">Signature: _______________________________________<br>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-top: 10px;">

                                                    <tbody>
                                                        <tr>
                                                            <td width="50%">&nbsp;</td>
                                                            <td width="50%">Full Name: _______________________________________</td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-top: 20px;">

                                                    <tbody>
                                                        <tr>
                                                            <td valign="middle" align="left" width="30" height="30px">Date:</td>
                                                            <td valign="top" align="left">
                                                                <table border="0" cellspacing="0" cellpadding="0" align="left" width="80%">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td valign="middle" align="center" width="45" height="30px" style="border: 1px solid #000;">d</td>
                                                                            <td valign="middle" align="center" width="45" style="border: 1px solid #000; border-left: none;">d</td>
                                                                            <td valign="middle" align="center" width="45" style="border: 1px solid #000; border-left: none;">m</td>
                                                                            <td valign="middle" align="center" width="45" style="border: 1px solid #000; border-left: none;">m</td>
                                                                            <td valign="middle" align="center" width="45" style="border: 1px solid #000; border-left: none;">y</td>
                                                                            <td valign="middle" align="center" width="45" style="border: 1px solid #000; border-left: none;">y</td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                            <td valign="middle" align="left" width="30" height="30px">P.N.:</td>
                                                            <td valign="top" align="left">
                                                                <table border="0" cellspacing="0" cellpadding="0" align="left" width="80%">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td valign="middle" align="center" width="45" height="30px" style="border: 1px solid #000;">d</td>
                                                                            <td valign="middle" align="center" width="45" style="border: 1px solid #000; border-left: none;">d</td>
                                                                            <td valign="middle" align="center" width="45" style="border: 1px solid #000; border-left: none;">m</td>
                                                                            <td valign="middle" align="center" width="45" style="border: 1px solid #000; border-left: none;">m</td>
                                                                            <td valign="middle" align="center" width="45" style="border: 1px solid #000; border-left: none;">y</td>
                                                                            <td valign="middle" align="center" width="45" style="border: 1px solid #000; border-left: none;">y</td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="1" cellspacing="0" cellpadding="10" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center" colspan="3" style="color: #17365d; font-size: 20px; padding: 7px 0px; border-bottom: 1px solid #4f81bd">Section 5 of the Official Secrets Act of 1923</td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" align="left">5.</td>
                                                            <td valign="top" align="left" colspan="2">
                                                                <table border="0" cellspacing="0" cellpadding="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td valign="top" align="left">Wrongful communication, etc of information, if any person having in his possession or control any secret official code or pass word or any sketch, plan, model, article, note, document or information which relates to or is used in a prohibited place or relates to anything contravention of this Act, or which has been entrusted in confidence to him by any person holding office under (Government) or which he has obtained or to which he has had access owing to his position as a person who holds or has held office under (Government), or as a person who is or has held such an office or contract:-
                    <table border="0" cellspacing="0" cellpadding="0">
                        <tbody>
                            <tr>
                                <td valign="top" align="right" width="40">(a)</td>
                                <td valign="top" align="left">Willfully communicate the code or password, sketch, plan, model, article, note, document or information to any person other than a person to whom he is authorized to communicate it or a court of Justice or a person to whom it is, in the interests of the State, his duty to communicate it.</td>
                            </tr>
                            <tr>
                                <td valign="top" align="right">OR (b)</td>
                                <td valign="top" align="left">Uses the information in his possession for the benefit of any foreign power or in any other manner prejudicial to the safety of the State.</td>
                            </tr>
                            <tr>
                                <td valign="top" align="right">OR (c)</td>
                                <td valign="top" align="left">Retains the sketch, plan, model, article, note or document in his possession or control when he has no right to retain it, or when it is contrary to his duty to retain it, or willfully fails to comply with all directions issued by lawful authority with regard to the return or disposal thereof;</td>
                            </tr>
                            <tr>
                                <td valign="top" align="right">OR (d)</td>
                                <td valign="top" align="left">Fails to take reasonable care of or so conducts himself as to endanger the safety of the sketch, plan, model, article, note, document, secret official code or password of information; he shall be guilty of an offence under this Section.</td>
                            </tr>
                        </tbody>
                    </table>
                                                                            </td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" align="left">(2)</td>
                                                            <td valign="top" align="left" colspan="2">
                                                                <table border="0" cellspacing="0" cellpadding="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td valign="top" align="left">If any person voluntarily receives any secret official code or password or any sketch, plan, model, article, note, document or information knowing or having reasonable ground to believe at the time when he receives it, that the code, password, sketch, plan, model, article, note, document or information is communicated in contravention of this Act, he shall be guilty of an offence under this Section. </td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" align="left">(3)</td>
                                                            <td valign="top" align="left" colspan="2">
                                                                <table border="0" cellspacing="0" cellpadding="0">
                                                                    <tbody>
                                                                        <tr>
                                                                            <td valign="top" align="left">If any person having in his possession or control any sketch, plan, model, article, note, documents or information, which relates to munitions of war, communicates it, directly or indirectly, to any foreign power or in any other manner prejudicial to the safety or interests of the State, he shall be guilty of an offence under this Section. </td>
                                                                        </tr>
                                                                    </tbody>
                                                                </table>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEditForm7" runat="server" OnClick="btnEdit3_Click" class="button" Text="Edit" Visible="false" />
                                <a href="#form6" data-toggle="tab" class="button" onclick="Tabclick('link6')"><strong>Previous</strong> </a>
                                <a href="#form8" data-toggle="tab" class="button" onclick="Tabclick('link8')"><strong>Next</strong> </a>
                            </div>
                        </div>

                        <div class="tab-pane fade" id="form8">
                            <div id="page-8" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tbody>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo.png"></td>
                                                            <td valign="top" align="center"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br>
                                                                (भारत सरकार का उपक्रम)<br>
                                                                MAZAGON DOCK SHIPBUILDERS LIMITED<br>
                                                                (A Government of India Undertaking)<br>
                                                                CIN No. U35100MH1934GOI002079<br>
                                                                Contact No. : 022-23764108/ 4174 </strong></td>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo-makeinindia.png"></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="right"><strong>APPENDIX-I </strong></td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" align="right"><strong>[Rule 3(l)]</strong></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left">Returns of Assets and Liabilities on First Appointment</td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" align="left">(Under Sec 44 of the Lokpal and Lokayuktas Act, 2013)</td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0">
                                                    <tbody>
                                                        <tr>
                                                            <td width="31" valign="top" style="border: 1px solid #000">l.</td>
                                                            <td width="257" valign="top" style="border: 1px solid #000; border-left: none;">Name of the Public servant in full:
                                                                <br>
                                                                (in block letters)</td>
                                                            <td width="329" valign="top" style="border: 1px solid #000; border-left: none;">
                                                                <label id="lblPublicServantFullName" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="31" valign="top" style="border: 1px solid #000; border-top: none;">2.</td>
                                                            <td width="257" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">(a) Present public position held<br>
                                                                (Designation, name and address
                                                                <br>
                                                                of organisation)</td>
                                                            <td width="329" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPublicServantDesignationAddress" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="31" valign="top" style="border: 1px solid #000; border-top: none;">&nbsp;</td>
                                                            <td width="257" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;(b) Service to which belongs<br>
                                                                (if applicable)</td>
                                                            <td width="329" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPublicServantServiceBelong" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left">Declaration:
                                                                <br>
                                                                I hereby declare that the return enclosed namely, Forms I to IV are complete, true and correct to the best of my knowledge and belief, in respect of information due to the furnished by me under the provisions of section 44 of the Lokpal and Lokayuktas Act, 20l3. </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin: 15px 0 5px">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" width="50%">Date: ........................................ </td>
                                                            <td valign="top" align="left" width="50%">Signature........................................ </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">* In case of first appointment please indicate date of appointment. </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin: 5px 0 3px">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" colspan="3">Note l. This return shall contain particulars of all assets and liabilities of the public servant either in his/ her own name or in the name of any other person. The return should include details in respect of assets/ liabilities of spouse and dependent children as provided in Section 44 (2) of the Lokpal and Lokayuktas Act, 2013.</td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin: 0px  0 3px;">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" colspan="3">(Section 44(2): A public servant shall, within a period of thirty days from the date on which he makes and subscribes on oath or affirmation to enter upon his office, furnish to the competent authority the information relating to - </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin: 0px  0 3px;">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" colspan="3">(a) The assets of which he, his spouse and his dependent children are, jointly or separately, owners or beneficiaries;<br>
                                                                (b) his liabilities and that of his spouse and his dependent children.) </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin: 0px 0 3px">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" colspan="3">Note 2: lf a public servant is a member of Hindu Undivided Family with co-parcenary right in the properties of the family either as a 'Karta' or as a member, he should indicate in the return in Form No. III the value of his share in such property and where it is not possible to indicate the exact value of such share, its approximate value. Suitable explanatory notes may be added wherever necess.ary.</td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin: 0px 0 3px">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" colspan="3">Note 3: "dependent children" means sons and daughters who have no separate means of earning and arc wholly dependent on the public servant for their livelihood. (Explanation below Section 44(3) of Lokpal and Lokayuktas Act, 2013).</td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>

                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEditForm8" runat="server" OnClick="btnEdit5_Click" class="button" Text="Edit" />
                                <a href="#form7" data-toggle="tab" class="button" onclick="Tabclick('link7')"><strong>Previous</strong> </a>
                                <a href="#form9" data-toggle="tab" class="button" onclick="Tabclick('link9')"><strong>Next</strong> </a>
                            </div>
                        </div>

                        <div class="tab-pane fade" id="form9">
                            <div id="page-9" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tbody>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo.png"></td>
                                                            <td valign="top" align="center"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br>
                                                                (भारत सरकार का उपक्रम)<br>
                                                                MAZAGON DOCK SHIPBUILDERS LIMITED<br>
                                                                (A Government of India Undertaking)<br>
                                                                CIN No. U35100MH1934GOI002079<br>
                                                                Contact No. : 022-23764108/ 4174 </strong></td>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo-makeinindia.png"></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="right"><strong>APPENDIX-I </strong></td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" align="right"><strong>[Rule 3(l)]</strong></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left">FORM No. I</td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" align="left"><strong>Details of Public Servant, his/ her spouse and dependent children</strong> </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td width="43" height="50px" align="center" style="border: 1px solid #000">Sl.<br>
                                                                No.</td>
                                                            <td width="125" align="center" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                                            <td width="184" align="center" style="border: 1px solid #000; border-left: none;">Name</td>
                                                            <td width="169" align="center" style="border: 1px solid #000; border-left: none;">Public Position held, if any</td>
                                                            <td width="96" align="center" style="border: 1px solid #000; border-left: none;">Whether return being filed by him/ her separately</td>
                                                        </tr>
                                                        <tr>
                                                            <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">1</td>
                                                            <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Self</td>
                                                            <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPSSelfName" runat="server"></label>
                                                            </td>
                                                            <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPSSelfPositionHeld" runat="server"></label>
                                                            </td>
                                                            <td width="96" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPSSelfIsReturnFiledSeparately" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">2</td>
                                                            <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Spouse</td>
                                                            <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPSSpouseName" runat="server"></label>
                                                            </td>
                                                            <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPSSpousePositionHeld" runat="server"></label>
                                                            </td>
                                                            <td width="96" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPSSpouseIsReturnFiledSeparately" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">3</td>
                                                            <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Dependent-l</td>
                                                            <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPSDependentName1" runat="server"></label>
                                                            </td>
                                                            <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPSDependentPositionHeld1" runat="server"></label>
                                                            </td>
                                                            <td width="96" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPSDependentIsReturnFiledSeparately1" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">4</td>
                                                            <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Dependent-2</td>
                                                            <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPSDependentName2" runat="server"></label>
                                                            </td>
                                                            <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPSDependentPositionHeld2" runat="server"></label>
                                                            </td>
                                                            <td width="96" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPSDependentIsReturnFiledSeparately2" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">5</td>
                                                            <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Dependent-3</td>
                                                            <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPSDependentName3" runat="server"></label>
                                                            </td>
                                                            <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPSDependentPositionHeld3" runat="server"></label>
                                                            </td>
                                                            <td width="96" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPSDependentIsReturnFiledSeparately3" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" style="margin: 25px 0 5px;">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left"><%--Add more rows, if necessary.--%>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin: 25px 0 5px">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" width="50%">Date: ........................................ </td>
                                                            <td valign="top" align="left" width="50%">Signature........................................ </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>

                                    </tbody>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEditForm9" runat="server" OnClick="btnEdit5_Click" class="button" Text="Edit" />
                                <a href="#form8" data-toggle="tab" class="button" onclick="Tabclick('link8')"><strong>Previous</strong> </a>
                                <a href="#form10" data-toggle="tab" class="button" onclick="Tabclick('link10')"><strong>Next</strong> </a>
                            </div>
                        </div>

                        <div class="tab-pane fade" id="form10">
                            <div id="page-10" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tbody>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo.png"></td>
                                                            <td valign="top" align="center"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br>
                                                                (भारत सरकार का उपक्रम)<br>
                                                                MAZAGON DOCK SHIPBUILDERS LIMITED<br>
                                                                (A Government of India Undertaking)<br>
                                                                CIN No. U35100MH1934GOI002079<br>
                                                                Contact No. : 022-23764108/ 4174 </strong></td>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo-makeinindia.png"></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">FORM No. II
                                                                <br>
                                                                <strong>Statement of movable property on first appointment</strong>
                                                                <br>
                                                                (Use separate sheets for self, spouse and each dependent child)<br>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left">Name of public servant /spouse/ dependent child:</td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-bottom: 0px;" class="stmtmov">
                                                    <tbody>
                                                        <tr>
                                                            <td width="43" align="center" style="border: 1px solid #000"><strong>No.</strong></td>
                                                            <td width="425" align="center" style="border: 1px solid #000; border-left: none;"><strong>Description</strong></td>
                                                            <td width="148" align="center" style="border: 1px solid #000; border-left: none;"><strong>Remarks, if any</strong></td>
                                                        </tr>
                                                        <tr>
                                                            <td width="43" align="center" style="border: 1px solid #000; border-top: none;">(i)*</td>
                                                            <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Cash and bank balance:</td>
                                                            <td width="148" align="right" style="border: 1px solid #000; border-top: none; border-left: none;">
                                                                <label id="lblCashRemark" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="43" rowspan="6" al="" style="border: 1px solid #000; border-top: none;" ign="center">(ii)**</td>
                                                            <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Insurance (premium paid):</td>
                                                            <td width="148" align="right" style="border: 1px solid #000; border-top: none; border-left: none;">
                                                                <label id="lblInsuranceRemark" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Fixed / Recurring Deposit(s)</td>
                                                            <td width="148" align="right" style="border: 1px solid #000; border-top: none; border-left: none;">
                                                                <label id="lblFixedRemark" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Share / Bonds:</td>
                                                            <td width="148" style="border: 1px solid #000; border-top: none; border-left: none;">
                                                                <label id="lblShareRemark" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Mutual Fund (s):</td>
                                                            <td width="148" align="right" style="border: 1px solid #000; border-top: none; border-left: none;">
                                                                <label id="lblMutualRemark" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Pension Scheme / Provident Fund</td>
                                                            <td width="148" align="right" style="border: 1px solid #000; border-top: none; border-left: none;">
                                                                <label id="lblPensionSchemeRemark" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Other investments, if any:</td>
                                                            <td width="148" align="right" style="border: 1px solid #000; border-top: none; border-left: none;">
                                                                <label id="lblOtherInvestmentsRemark" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="43" align="center" style="border: 1px solid #000; border-top: none;">( iii)</td>
                                                            <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Personal Loans/ advance given to any person or entity    including firm, company, trust etc, and other receivables from debtors and    the amount (exceeding two months basic pay or Rupees One Lakh, as the case    may be):</td>
                                                            <td width="148" align="right" style="border: 1px solid #000; border-top: none; border-left: none;">
                                                                <label id="lblPersonalLoansRemark" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="43" align="center" style="border: 1px solid #000; border-top: none;">( iv)</td>
                                                            <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Motor Vehicles
                                                                <br>
                                                                (Details of Make, registration number, year of purchase and amount paid):</td>
                                                            <td width="148" align="right" style="border: 1px solid #000; border-top: none; border-left: none;">
                                                                <label id="lblMotorVehiclesRemark" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="43" rowspan="5" al="" style="border: 1px solid #000; border-top: none;" ign="center">(v)</td>
                                                            <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Jewellery<br>
                                                                [Give details of approximate weight (Plus or minus l0 gms.    ln respect of gold and precious stones; plus or minus 100 gms. in respect of    Silver).]</td>
                                                            <td width="148" align="right" style="border: 1px solid #000; border-top: none; border-left: none;">
                                                                <label id="lblJewelleryRemark" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Gold: </td>
                                                            <td width="148" style="border: 1px solid #000; border-top: none; border-left: none;">
                                                                <label id="lblGoldRemark" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Silver: </td>
                                                            <td width="148" align="right" style="border: 1px solid #000; border-top: none; border-left: none;">
                                                                <label id="lblSilverRemark" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Precious metals and precious stones:</td>
                                                            <td width="148" align="right" style="border: 1px solid #000; border-top: none; border-left: none;">
                                                                <label id="lblPreciousMetalsRemark" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Composite items: (indicate approximate value)***</td>
                                                            <td width="148" align="right" style="border: 1px solid #000; border-top: none; border-left: none;">
                                                                <label id="lblCompositeItemsRemark" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="43" align="center" style="border: 1px solid #000; border-top: none;">(vi)</td>
                                                            <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Any other assets [Give details of movable assets not    covered in
                                                                <br>
                                                                (i) to (v) above ]
              <ol style="margin-left: 10px; list-style-type: lower-latin;">
                  <li>Furniture</li>
                  <li>Fixtures</li>
                  <li>Antiques</li>
                  <li>Paintings</li>
                  <li>Electronics equipments</li>
                  <li>Other</li>
              </ol>
                                                                [Indicate the details of an asset, only if the total    current value of any particular asset in any particular category (e.g.    furniture, fixture, electronic equipments, etc.) exceeds two months' basic    pay or Rs. 1.00 Lakh, as the case may be.]</td>
                                                            <td width="148" align="right" style="border: 1px solid #000; border-top: none; border-left: none;">
                                                                <label id="lblAnyOtherAssetsRemark" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" width="60%">Date: ........................................ </td>
                                                            <td valign="top" align="left" width="40%">Signature........................................ </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-top: 0px;">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" width="5%">* </td>
                                                            <td valign="top" align="left" width="95%">Details of deposits in the foreign Bank(s) to be given separately. </td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" align="left" width="5%">** </td>
                                                            <td valign="top" align="left" width="95%">Investments above Rs. 2 lakhs to be reported individually. Investment below Rs. 2 lakhs may be reported together. </td>
                                                        </tr>
                                                        <tr>
                                                            <td valign="top" align="left" width="5%">*** </td>
                                                            <td valign="top" align="left" width="95%">Value indicated in the first return need not be revised in subsequent returns as long as no new composite item had been acquired or no existing items had been disposed of, during the relevant year." </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEditForm10" runat="server" OnClick="btnEdit5_Click" class="button" Text="Edit" />
                                <a href="#form9" data-toggle="tab" class="button" onclick="Tabclick('link9')"><strong>Previous</strong> </a>
                                <a href="#form11" data-toggle="tab" class="button" onclick="Tabclick('link11')"><strong>Next</strong> </a>
                            </div>
                        </div>

                        <div class="tab-pane fade" id="form11">
                            <div id="page-11" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tbody>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo.png"></td>
                                                            <td valign="top" align="center"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br>
                                                                (भारत सरकार का उपक्रम)<br>
                                                                MAZAGON DOCK SHIPBUILDERS LIMITED<br>
                                                                (A Government of India Undertaking)<br>
                                                                CIN No. U35100MH1934GOI002079<br>
                                                                Contact No. : 022-23764108/ 4174 </strong></td>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo-makeinindia.png"></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">FORM  III
                                                                <br>
                                                                <strong>Statement of Immovable Property on first appointment (e.g. Lands House, Shops, other Buildings, etc)</strong>
                                                                <br>
                                                                (Held by Public Servant, his/her spouse and dependent children)</td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left">Name:</td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="974" style="margin-bottom: 25px;" class="stmtmov">
                                                    <tbody>
                                                        <tr>
                                                            <td width="41" align="center" style="border: 1px solid #000">Sl. No.</td>
                                                            <td width="80" align="center" style="border: 1px solid #000; border-left: none;">Description of property (Land/<br>
                                                                House/Flat/Shop/<br>
                                                                Industrial, etc)</td>
                                                            <td width="126" align="center" style="border: 1px solid #000; border-left: none;">Precise location    (Name of District, Division, Taluk &amp; Village in which the property is situated and also its distinctive number, etc)</td>
                                                            <td width="42" align="center" style="border: 1px solid #000; border-left: none;">Area of land (in case    of land &amp; buildings</td>
                                                            <td width="54" align="center" style="border: 1px solid #000; border-left: none;">Nature of land in    case of landed property</td>
                                                            <td width="48" align="center" style="border: 1px solid #000; border-left: none;">Extent of interest</td>
                                                            <td width="102" align="center" style="border: 1px solid #000; border-left: none;">If not in name of    public servant, state in whose name held &amp; his/her relationship, if any, to the public servant</td>
                                                            <td width="60" align="center" style="border: 1px solid #000; border-left: none;">Date of acquisition</td>
                                                            <td width="198" align="center" style="border: 1px solid #000; border-left: none;">How acquired (Whether    by purchase, mortgage, lease, inheritance, gift or otherwise) &amp; name with details of person/persons from whom acquired (address &amp; connection of the Govt servant, if any, with the person(s) concerned) (Please see Note 1 below) &amp; cost of acquisition.</td>
                                                            <td width="66" align="center" style="border: 1px solid #000; border-left: none;">Present value of the property (if exact value not known, approx value may be indicate)</td>
                                                            <td width="48" align="center" style="border: 1px solid #000; border-left: none;">Total annual income from the property</td>
                                                            <td width="109" align="center" style="border: 1px solid #000; border-left: none;">Remarks</td>
                                                        </tr>
                                                        <tr>
                                                            <td width="41" align="center" style="border: 1px solid #000; border-top: none;">1</td>
                                                            <td width="80" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">2</td>
                                                            <td width="126" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">3</td>
                                                            <td width="42" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">4</td>
                                                            <td width="54" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">5</td>
                                                            <td width="48" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">6</td>
                                                            <td width="102" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">7</td>
                                                            <td width="60" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">8</td>
                                                            <td width="198" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">9</td>
                                                            <td width="66" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">10</td>
                                                            <td width="48" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">11</td>
                                                            <td width="109" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">12</td>
                                                        </tr>
                                                        <tr>
                                                            <td width="41" align="center" height="40px" style="border: 1px solid #000; border-top: none;">1.</td>
                                                            <td width="80" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPropertyDescription1" runat="server"></label>
                                                            </td>
                                                            <td width="126" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPreciseLocation1" runat="server"></label>
                                                            </td>
                                                            <td width="42" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblLandArea1" runat="server"></label>
                                                            </td>
                                                            <td width="54" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblNatureOfLand1" runat="server"></label>
                                                            </td>
                                                            <td width="48" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblExtentofInterest1" runat="server"></label>
                                                            </td>
                                                            <td width="102" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPublicServantDesc1" runat="server"></label>
                                                            </td>
                                                            <td width="60" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblDateofAcquisition1" runat="server"></label>
                                                            </td>
                                                            <td width="198" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblHowAcquired1" runat="server"></label>
                                                            </td>
                                                            <td width="66" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPropertyValue1" runat="server"></label>
                                                            </td>
                                                            <td width="48" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblTotalAnnualIncome1" runat="server"></label>
                                                            </td>
                                                            <td width="109" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblIPRemarks1" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="41" align="center" height="40px" style="border: 1px solid #000; border-top: none;">2.</td>
                                                            <td width="80" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPropertyDescription2" runat="server"></label>
                                                            </td>
                                                            <td width="126" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPreciseLocation2" runat="server"></label>
                                                            </td>
                                                            <td width="42" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblLandArea2" runat="server"></label>
                                                            </td>
                                                            <td width="54" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblNatureOfLand2" runat="server"></label>
                                                            </td>
                                                            <td width="48" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblExtentofInterest2" runat="server"></label>
                                                            </td>
                                                            <td width="102" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPublicServantDesc2" runat="server"></label>
                                                            </td>
                                                            <td width="60" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblDateofAcquisition2" runat="server"></label>
                                                            </td>
                                                            <td width="198" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblHowAcquired2" runat="server"></label>
                                                            </td>
                                                            <td width="66" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblPropertyValue2" runat="server"></label>
                                                            </td>
                                                            <td width="48" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblTotalAnnualIncome2" runat="server"></label>
                                                            </td>
                                                            <td width="109" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                                                <label id="lblIPRemarks2" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>

                                            </td>
                                        </tr>

                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" width="70%">Date: ........................................ </td>
                                                            <td valign="top" align="left" width="30%">Signature........................................ </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="96%" style="margin-top: 0px;">
                                                    <tbody>
                                                        <tr>

                                                            <td valign="top" align="left">Note I: For purpose of Column 9, the term “lease” would mean a lease of immovable property from year or for any 
            term exceeding one year or reserving a yearly rent. Where, however, the lease of immovable property is obtained from a person having official 
          dealings with the Government servant such a lease should be shown in this Column irrespective of the term of the lease, whether it is short term or long term, and the periodicity of the payment of rent. </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEditForm11" runat="server" OnClick="btnEdit6_Click" class="button" Text="Edit" />
                                <a href="#form10" data-toggle="tab" class="button" onclick="Tabclick('link10')"><strong>Previous</strong> </a>
                                <a href="#form12" data-toggle="tab" class="button" onclick="Tabclick('link12')"><strong>Next</strong> </a>
                            </div>
                        </div>

                        <div class="tab-pane fade" id="form12">
                            <div id="page-12" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tbody>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo.png"></td>
                                                            <td valign="top" align="center"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br>
                                                                (भारत सरकार का उपक्रम)<br>
                                                                MAZAGON DOCK SHIPBUILDERS LIMITED<br>
                                                                (A Government of India Undertaking)<br>
                                                                CIN No. U35100MH1934GOI002079<br>
                                                                Contact No. : 022-23764108/ 4174 </strong></td>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo-makeinindia.png"></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">FORM No. IV<br>
                                                                <strong>Statement of Debts and Other Liabilities on first appointment</strong>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3" id="tblDebts" runat="server"></td>
                                        </tr>


                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" width="70%">Date: ........................................ </td>
                                                            <td valign="top" align="left" width="30%">Signature........................................ </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="96%" style="margin-top: 20  px;">
                                                    <tbody>
                                                        <tr>

                                                            <td valign="top" align="left">Note I: Individual items of loans not exceeding two months basic pay (where applicable) and Rs. 1.00 lakh in other cases need not be included. </td>
                                                        </tr>
                                                        <tr>

                                                            <td valign="top" align="left">Note II: The statement should include various loans and advances (exceeding the value in Note l) taken from banks, companies, financial institutions, Central / State Government and from individuals." </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEditForm12" runat="server" OnClick="btnEdit6_Click" class="button" Text="Edit" />
                                <a href="#form11" data-toggle="tab" class="button" onclick="Tabclick('link11')"><strong>Previous</strong> </a>
                                <a href="#form13" data-toggle="tab" class="button" onclick="Tabclick('link13')"><strong>Next</strong> </a>
                            </div>
                        </div>
                        <div class="tab-pane fade" id="form13">
                            <div id="page-13" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tbody>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo.png"></td>
                                                            <td valign="top" align="center"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br>
                                                                (भारत सरकार का उपक्रम)<br>
                                                                MAZAGON DOCK SHIPBUILDERS LIMITED<br>
                                                                (A Government of India Undertaking)<br>
                                                                CIN No. U35100MH1934GOI002079<br>
                                                                Contact No. : 022-23764108/ 4174 </strong></td>
                                                            <td valign="top" align="center">
                                                                <img src="images/logo-makeinindia.png"></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="center" style="font-size: 18px; font-weight: bold;"><strong>MAZAGON DOCK OPERATIVES PF TRUST
                                                                <br>
                                                                (FORM OF DECLARATION ON APPOINTMENT) </strong>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin: 40px 0 100px;" class="stmtmov">
                                                    <tbody>
                                                        <tr>
                                                            <td width="27" valign="top" height="30px" align="center">1.</td>
                                                            <td width="330" valign="top" height="30px">Name of the Executive</td>
                                                            <td width="19" align="center" height="30px">:</td>
                                                            <td width="255" valign="top" align="center" height="30px">
                                                                <label id="lblExecutiveName" runat="server"></label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td width="27" valign="top" height="30px" align="center">2.</td>
                                                            <td width="330" valign="top" height="30px">P. No.</td>
                                                            <td width="19" align="center" height="30px">:</td>
                                                            <td width="255" valign="top" align="center" height="30px">
                                                                <label id="lblPNo" runat="server"></label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td width="27" valign="top" align="center" height="30px">3.</td>
                                                            <td width="330" valign="top" height="30px">Designation</td>
                                                            <td width="19" align="center" height="30px">:</td>
                                                            <td width="255" valign="top" align="center" height="30px">
                                                                <label id="lblDesignation" runat="server"></label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td width="27" valign="top" align="center" height="30px">4.</td>
                                                            <td width="330" valign="top" height="30px">Are you a member of employee’s Provident Fund in your previous employments</td>
                                                            <td width="19" align="center" height="30px">:</td>
                                                            <td width="255" height="30px">
                                                                <label id="lblIsEmployeePFSts" runat="server"></label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td width="27" valign="top" align="center" height="30px">&nbsp;</td>
                                                            <td width="330" valign="top" height="30px">i.&nbsp; If yes, Provident Fund A/C No </td>
                                                            <td width="19" align="center" height="30px">:</td>
                                                            <td width="255" valign="top" align="center" height="30px">
                                                                <label id="lblPFAccNo" runat="server"></label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td width="27" valign="top" align="center" height="30px">&nbsp;</td>
                                                            <td width="330" valign="top" height="30px">ii.&nbsp; With whom the PF account is maintained</td>
                                                            <td width="19" align="center" height="30px">:</td>
                                                            <td width="255" height="30px">
                                                                <label id="lblPFAccMaintainedName" runat="server"></label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td width="27" valign="top" align="center" height="30px">&nbsp;</td>
                                                            <td width="330" valign="top" height="30px">iii.&nbsp; Address of RPFC / Exempted  Trust   </td>
                                                            <td width="19" align="center" height="30px">:</td>
                                                            <td width="255" valign="top" align="center" height="30px">
                                                                <label id="lblRPFCAddress" runat="server"></label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td width="27" valign="top" align="center" height="30px">&nbsp;</td>
                                                            <td width="330" valign="top" height="30px">iv.&nbsp; UAN No</td>
                                                            <td width="19" align="center" height="30px">:</td>
                                                            <td width="255" valign="top" align="center" height="30px">
                                                                <label id="lblUANNo" runat="server"></label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td width="27" valign="top" align="center" height="30px">5.</td>
                                                            <td width="330" valign="top" height="30px">Are you a member of Employee’s Pension Scheme,1995</td>
                                                            <td width="19" align="center" height="30px">:</td>
                                                            <td width="255" height="30px">
                                                                <label id="lblIsMEPSSts" runat="server"></label>
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td width="27" valign="top" align="center" height="30px">&nbsp;</td>
                                                            <td width="330" valign="top" height="40px">If yes, Pension A/C No.</td>
                                                            <td width="19" align="center" height="30px">:</td>
                                                            <td width="255" valign="top" align="center" height="30px">
                                                                <label id="lblPensionAccNo" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td width="27" valign="top" align="center" height="30px">6.</td>
                                                            <td width="330" valign="top" height="30px">Would you like to transfer the PF to your MDL PF account</td>
                                                            <td width="19" align="center" height="30px">:</td>
                                                            <td width="255" height="30px">
                                                                <label id="lblTransferPFToMdlSts" runat="server"></label>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top" align="left" colspan="3">
                                                <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                    <tbody>
                                                        <tr>
                                                            <td valign="top" align="left" width="60%">Date: ........................................ </td>
                                                            <td valign="top" align="left" width="40%">(SIGNATURE OF THE EXECUTIVE) </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>

                                    </tbody>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEditForm13" runat="server" OnClick="btnEdit6_Click" class="button" Text="Edit" />
                                <a href="#form12" data-toggle="tab" class="button" onclick="Tabclick('link12')"><strong>Previous</strong> </a>
                                <asp:Button ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" class="button" Text="Submit" OnClientClick="return confirm('Do you want to submit Joining Form?');" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div id="divJoiningSucessmsg" runat="server" visible="false" style="margin: 30px 0px 0px 115px;">
                <asp:Label ID="lblmsg" runat="server" Font-Size="Medium" ForeColor="Green" Font-Bold="true"></asp:Label>
            </div>
        </div>
        <asp:HiddenField ID="hfJob_Id" runat="server" />
        <asp:HiddenField ID="hfApplicant_Id" runat="server" />

    </div>
    <script>
        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href") // activated tab
        });
        function Tabclick(id) {
            $("li").removeClass("active")
            $("#" + id + "").removeClass("").addClass("active");
        }
    </script>
    <style type="text/css">
        .div-main {
            margin: 0px 200px 0px 109px;
        }

        .page-align {
            padding: 2% 5% 9% 5%;
        }

        table {
            padding: 0px 5px;
        }

        td {
            padding: 3px 2px;
            border: 0px solid #000000;
            font-size: 13px;
        }

        #main-content {
            background: none;
        }

        .bottom-button-div {
            margin: -53px -15px 11px 46px;
        }

        .title-grid {
            margin-left: 112px;
        }

        label {
            font-weight: 100;
        }

        .dash-text {
            text-decoration: underline;
            text-decoration-style: dotted;
        }

        .stmtmov tbody tr td label {
            float: left;
        }
    </style>
</asp:Content>


