<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CallLetterWrittenTest.aspx.cs" EnableEventValidation="false" Inherits="MDLJobPortal2016_CallLetterWrittenTest" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Written Test Call Letter ::MDL Job Portal :: Mazagon Dock Shipbuilders Limited</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript" language="javascript">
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
            <table border="0" width="100%" cellpadding="0" cellspacing="0">
                <tr>
                    <td width="20%">
                        <%--  <img src="images/mdllogo.png" />--%>
                        <img src="images/mdl.png" height="150" width="150" style="margin-right: 20px" />
                    </td>
                    <td width="80%">
                        <table border="0" width="100%" cellpadding="5" cellspacing="5">
                            <tr>
                                <td>
                                    <strong>मांझगाव डॉक शिपबिल्डर्स लिमिटेड / MAZAGON DOCK SHIPBUILDERS LIMITED </strong>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;(भारत सरकार का उपक्रम)/ ( A Government of India Undertaking ) </strong>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;डॉकयार्ड रोड, मुंबई - 400 010/ Dockyard Road, Mumbai - 400 010 </strong>
                                </td>
                            </tr>

                            <tr>
                                <td>
                                    <strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;लिखित परीक्षा के लिए प्रवेश पत्र </strong>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <strong>&nbsp;&nbsp;&nbsp;CALL LETTER FOR WRITTEN TEST / SKILL TEST FOR RECRUITMENT</strong>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <br />
            <br />
            <table border="0" width="100%" cellpadding="4" cellspacing="4">
                <tr>
                    <td>&nbsp;</td>
                    <%--  <td align="right"><strong>Date :</strong> 16/11/2016<asp:Label ID="lbl_CallLetterDate" Visible="false" runat="server" /></td>--%>
                    <td align="right"><strong>Date :</strong>
                        <asp:Label ID="lbl_CallLetterDate" Visible="true" runat="server" /></td>
                </tr>
                <tr>
                    <td><strong>परीक्षार्थी क्रमांक/ ROLL NO. :<asp:Label ID="lbl_roll_no_1" runat="server" /></strong></td>
                    <td><strong>केन्द्र कोड/ VENUE CODE :</strong><asp:Label ID="lbl_venue_code" runat="server" /></td>
                </tr>
                <tr>

                    <td>
                        <strong>पद/ POST :
                            <asp:Label ID="lbl_job_post" runat="server" /></strong><br />
                        <strong>विज्ञापन संख्या/Advertisement No :</strong>
                        <asp:Label ID="lblAdvertisement_no" runat="server" />
                    </td>

                    <td><strong>परीक्षा केन्द्र/ VENUE OF EXAMINATION : </strong>
                        <br />
                        <asp:Label ID="lblEXAMINATIONAddress" runat="server"> </asp:Label>
                    </td>
                </tr>

            </table>

            <table border="0" width="100%" cellpadding="0" cellspacing="0">
                <tr>
                   <td width="70%" align="left">
                        <table>
                            <tr>
                                <td><strong>श्रेणी/ CATEGORY :</strong><asp:Label ID="lbl_category_1" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <strong>नाम व पता/ NAME AND ADDRESS : </strong>
                                    <asp:Label ID="lbl_candidate_full_name_1" runat="server" /><br />
                                    <asp:Label ID="lblCandidateAddress1" runat="server" />
                                    <br />
                                    <asp:Label ID="lblCandidateAddress2" runat="server" /><br />
                                    <asp:Label ID="lblCandidateAddress3" runat="server" /><br />
                                    <asp:Label ID="lblCandidateAddress4" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td width="20%" align="right">
                        <table border="1" cellpadding="4" cellspacing="4">
                            <tr>
                                <td>
                                   <img id="img_Photo" runat="server" height="126" width="135" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <br />
            <table border="0" width="100%" cellpadding="0" cellspacing="0">
                <tr>
                    <td width="70%" align="left">
                        <table border="1" cellspacing="1" cellpadding="5" style="border-collapse: collapse" width="500">
                            <tr>
                                <td>लागइन आई डी/ Login ID :
                                    <asp:Label ID="lbl_loginid_1" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td>पासवर्ड/ Password :
                                    <asp:Label ID="lbl_password_1" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td>नौकरी पंजीकरण संख्या/JOB REGISTRATION NUMBER :
                                    <asp:Label ID="lblJob_reg_No" runat="server" />
                                </td>
                            </tr>
                        </table>
                        <br />
                        <table border="1" cellspacing="1" cellpadding="5" style="border-collapse: collapse" width="500">
                            <tr>
                                <td>परीक्षा की तिथि/ DATE OF EXAMINATION :
                                    <asp:Label ID="lbl_date_written_test_1" Visible="true" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td>समय/ TIME *:<asp:Label ID="lbl_reporting_time_1" runat="server" />*</td>
                            </tr>
                        </table>
                    </td>
                    <td width="20%" align="right">
                        <table border="1" cellpadding="4" cellspacing="4">
                            <tr>
                                <td>
                                    <div style="height:140px;width:135px;">
                                         कृपया पासपोर्ट आकार का अपना नवीनतम रंगीन फोटो चिपकाएं तथा उस पर आरपार 
                                    हस्ताक्षर करें PLEASE AFFIX YOUR RECENT PASSPORT SIZE COLOUR PHOTOGRAPH &
                                    SIGN ACROSS
                                    </div>
                                   
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <br />
            <p style="text-align: justify; line-height: 18px; margin: 4px 0;">
                <asp:Label ID="lbl_dt_call" runat="server" Visible="false" />
                <asp:Label ID="lbl_advt_no" runat="server" Visible="false" />
                <asp:Label ID="lbl_salutation" runat="server" Visible="false" />
                <asp:Label ID="lbl_Candidate_full_name" runat="server" Visible="false" />
                <asp:Label ID="lbl_roll_no" runat="server" Visible="false" />
                <asp:Label ID="lbl_advt_no_1" runat="server" Visible="false" />
                <asp:Label ID="lbl_job_post_1" runat="server" Visible="false" />
            </p>
            <p style="text-align: justify; line-height: 18px; margin: 4px 0;">
                महोदया/महोदय / Madam / Sir,<br />
                <br />
                उक्त भर्ती के लिए आपके आवेदन के संदर्भ में आपको लिखित परीक्षा के लिए उपर्युक्त तिथि, समय तथा स्थल पर अनंतिम रूप से प्रवेश दिया गया है । 
                <strong>आपके अपने फोटोग्राफ को इस बुलावे-पत्र पर चिपका कर और वर्तमान में वैध फोटो युक्त पहचान का मूल प्रमाण और उसकी एक फोटोकापी साथ लाएं - यह अनिवार्य है । 
                कृपया यह बुलावा-पत्र तथा पहचान के प्रमाणपत्र की फोटो कापी स्टेपल करके पर्यवेक्षक को सौंप दे । वर्तमान में वैध फोटो पहचान प्रमाण हैं-पैनकार्ड/पासपोर्ट/ड्राइविंग लाइसेंस/वोटर्स कार्ड/फोटोग्राफ 
                युक्त बैंक पास बुक/आधिकारिक लेटर हेड पर गजटेड अधिकारी द्वारा जारी फोटो पहचान का प्रमाण/आधिकारिक लेटर हेड पर जन प्रतिनिधि द्वारा जारी  फोटो पहचान का 
                प्रमाण/मान्यता प्राप्त कालेज/यूनिवर्सिटी द्वारा जारी वैध वर्तमान पहचान पत्र/फोटोग्राफ युक्त आधार कार्ड/कर्मचारी पहचान पत्र/फोटोग्राफ  युक्त बार कौंसिल 
                पहचान पत्र । कृपया नोट करें - राशन कार्ड को वैध पहचान-प्रमाण के रूप में स्वीकार नहीं किया जाएगा । </strong>आप इस प्रवेश पत्र पर छपे समय से <strong>30 मिनट </strong>पहले परीक्षा 
                स्थल पर अवश्य उपस्थित हों । ऊपर दर्शाए गए समय के बाद आने वाले उम्मीदवारों को लिखित परीक्षा में उपस्थित होने की अनुमति नहीं दी जाएगी । किसी उम्मीदवार को 
                परीक्षा प्रशासक की अनुमति के बिना परीक्षा हॉल छोड़ने की अनुमति नहीं दी जाएगी ।
                <br />
                <br />
                With reference to your Application for the above recruitment, you are hereby admitted provisionally to the written test 
                on the date and time at the venue mentioned above. <strong>Please bring this call letter with your photograph affixed thereon, currently 
                valid Photo identity proof in original and a photocopy of the same ID proof which you bring in original - THIS IS ESSENTIAL. Please 
                hand over this call-letter alongwith photocopy of photo identity proof duly stapled together to the invigilator. Currently valid photo 
                identity proof may be PAN Card/Passport/Driving Licence/Voter’s Card/Bank Passbook with photograph/Photo Identity proof issued by a 
                Gazetted Officer on official letterhead /Photo Identity proof issued by a People’s Representative on official letterhead/Valid 
                recent Identity Card issued by a recognised College/University/Aadhar Card with a photograph/Employee ID/Bar Council Identity card with 
                photograph. Please Note - Ration Card will NOT be accepted as valid ID proof for this project.</strong> You must report at the examination venue <strong>30 minutes </strong>
                before the time as printed on this call-letter. Candidates reporting later than the time mentioned above will not be allowed to appear for the written test. The candidates will not be allowed to leave the examination hall without the permission of the test administrator.
                <br />
                <br />
                <table border="1" cellpadding="0" cellspacing="0">
                    <tr>
                        <td height="70px">&nbsp;</td>
                        <td height="70px">&nbsp;</td>
                        <td height="70px">&nbsp;</td>
                    </tr>
                    <tr>
                        <td>बायें अंगूठे का चिन्ह /Left Thumb Impression (परीक्षा के समय निरीक्षक के समक्ष स्पष्ट रूप से लगाना है।) 
                             /(should be clearly affixed in the presence of the invigilator at the time of examination)</td>
                        <td>उम्मीदवार के हस्ताक्षर/Candidate’s Signature(परीक्षा के समय निरीक्षक के समक्ष हस्ताक्षर करना है।)/ 
                             (To be signed in the presence of the invigilator at the time of examination).</td>
                        <td>निरीक्षक के हस्ताक्षर/Invigilator’s Signature (उम्मीदवार के हस्ताक्षर और बायें अंगूठे का 
                             चिन्ह अपने समक्ष करवाए तथा फोटो सत्यापित किया) /(Candidate’s signature and Left 
                             thumb impression obtained in my presence and photograph verified by me).</td>
                    </tr>
                </table>
            </p>
            <p style="text-align: justify; line-height: 18px; margin: 4px 0;">
                <strong>उक्त निर्धारित वर्तमान वैध फोटो पहचान पत्र की मूल एवं फोटोकापी के बिना आए अभ्यर्थियों को परीक्षा में बैठने की अनुमति नहीं दी जाएगी। 
                फोटो पहचान पत्र, परीक्षा की तारीख के दिन वैध रहना चाहिए । / Candidates coming without stipulated currently valid photo ID card 
                in original and photocopy of the same ID proof which is brought in original will not be allowed to take the test. 
                Photo ID should be valid as on the day of exam. * देर से आने वाले उम्मीदवारों को परीक्षा के लिए प्रवेश नहीं दिया जाएगा । / 
                Late comers will not be allowed to take the test.</strong>
            </p>
            <p style="text-align: right; line-height: 18px; margin: 4px 0;">
                <br />
                <%--डिप्टी जनरल मैनेजर (एचआर-सीआर)/<strong> Deputy General Manager (HR-CR)</strong>--%>
                अनुभाग प्रमुख (मा. सं. भ. ए) /<strong> HOS (HR-REC NE) </strong>
            </p>
            <br />
        </div>
    </form>
</body>
</html>
