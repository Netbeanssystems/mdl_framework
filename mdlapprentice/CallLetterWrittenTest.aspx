<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CallLetterWrittenTest.aspx.cs" EnableEventValidation="false" Inherits="MDLJobPortal2016_CallLetterWrittenTest" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Apprentice Job Application :: Job Portal :: Mazagon Dock Shipbuilders Limited</title>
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
            padding: 0 18px;
            /*font-size: 12px;*/
        }

        h3 {
            margin-top: 12.0pt;
            margin-right: 0in;
            margin-bottom: 3.0pt;
            margin-left: 0in;
            page-break-after: avoid;
            font-size: 12.0pt;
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
                        <img src="images/mdl.png" height="150" width="150" style="margin-right: 20px" />
                    </td>
                    <td width="80%">
                        <table border="0" width="100%" cellpadding="2" cellspacing="2">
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
                                    <strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;  
                                        वर्ष  <label id="lbl_year1" runat="server"></label> के प्रशिक्षु चयन की ऑनलाइनपरीक्षाकेलिएप्रवेशपत्र / हॉल टिकिट </strong>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <strong>&nbsp;&nbsp;&nbsp;Admit Card / Hall Ticket for Online Examination for Selection of Trade Apprentices, Year
                                        <label id="lbl_year2" runat="server"></label>
                                    </strong>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <table border="0" width="100%" cellpadding="2" cellspacing="2" style="font-size:12px">
                <tr>
                    <td width="30%">&nbsp;</td>
                    <td width="70%" align="right" style="display:none;"><strong>Date :</strong>
                        <asp:Label ID="lbl_CallLetterDate" Visible="true" runat="server" /></td>
                </tr>
            </table>
            <table border="0" width="100%" cellpadding="4" cellspacing="4" style="font-size:12px">
                <tr>
                    <td width="60%"><strong>परीक्षार्थी क्रमांक/ ROLL NO. : </strong>
                        <asp:Label ID="lbl_roll_no_1" runat="server" /></td>
                    <td width="40%"><strong>केन्द्र कोड/ VENUE CODE : </strong>
                        <asp:Label ID="lbl_venue_code" runat="server" /></td>
                </tr>
                <tr>
                    <td width="60%">
                        <strong>पद/ POST :<asp:Label ID="lbl_job_post" runat="server" /></strong><br />
                        <strong>विज्ञापन संख्या / Advertisement No :</strong>
                        <asp:Label ID="lblAdvertisement_no" runat="server" />
                        <br />
                        <strong>श्रेणी / CATEGORY :</strong><asp:Label ID="lbl_category_1" runat="server" />
                    </td>
                    <td width="40%"><strong>परीक्षा केन्द्र/ VENUE OF EXAMINATION : </strong>
                        <asp:Label ID="lbl_veneue_City" runat="server" /><br />
                        <asp:Label ID="lbl_veneue_address_1_1" runat="server" /><br />
                        <asp:Label ID="lbl_venue_adddress_2_1" runat="server" />
                        <br />
                        <asp:Label ID="lbl_venue_address_3_1" runat="server" /><br />
                        <asp:Label ID="lbl_venue_address_4_1" runat="server" />
                    </td>
                </tr>
            </table>
            <table border="0" width="100%" cellpadding="4" cellspacing="4" style="font-size:12px">
                <tr>
                    <td width="60%">
                        <strong>नाम व पता/ NAME AND ADDRESS : </strong>
                        <asp:Label ID="lbl_candidate_full_name_1" runat="server" /><br />
                        <asp:Label ID="lblCandidateAddress1" runat="server" />
                        <br />
                        <asp:Label ID="lblCandidateAddress2" runat="server" /><br />
                        <asp:Label ID="lblCandidateAddress3" runat="server" /><br />
                        <asp:Label ID="lblCandidateAddress4" runat="server" />
                    </td>
                    <td width="20%" align="right">
                        <table cellpadding="4" cellspacing="4">
                            <tr>
                                <td><img id="img_photo" runat="server" height="150" width="150" align="right" />
                                </td>
                                </tr>
                            </table>
                        </td>
                    <td width="20%" align="right">
                               <table border="1" cellpadding="4" cellspacing="4">
                            <tr>
                                <td>कृपया पासपोर्ट आकार का अपना नवीनतम रंगीन फोटो चिपकाएं तथा उस पर आरपार 
                                    हस्ताक्षर करें PLEASE AFFIX YOUR RECENT PASSPORT SIZE COLOUR PHOTOGRAPH &
                                    SIGN ACROSS
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <table border="0" width="100%" cellpadding="0" cellspacing="0" style="font-size:12px">
                <tr>
                    <td width="50%" align="left">
                        <table border="1" cellspacing="1" cellpadding="5" style="border-collapse: collapse;">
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
                                <td>अर्ज क्रमांक/APPLICATION NUMBER :
                                    <asp:Label ID="lblJob_reg_No" runat="server" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td width="50%" align="right">
                        <table border="1" cellspacing="1" cellpadding="5" style="border-collapse: collapse;">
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

                </tr>
            </table>
            <p style="text-align: justify; line-height: 18px; margin: 4px 0;">
                <asp:Label ID="lbl_dt_call" runat="server" Visible="false" />
                <asp:Label ID="lbl_advt_no" runat="server" Visible="false" />
                <asp:Label ID="lbl_salutation" runat="server" Visible="false" />
                <asp:Label ID="lbl_Candidate_full_name" runat="server" Visible="false" />
                <asp:Label ID="lbl_roll_no" runat="server" Visible="false" />
                <asp:Label ID="lbl_advt_no_1" runat="server" Visible="false" />
                <asp:Label ID="lbl_job_post_1" runat="server" Visible="false" />
            </p>
            <p style="text-align: justify; line-height: 18px; margin: 4px 0; font-size:9px;">
                महोदया/महोदय / Madam / Sir,<br />
                उक्त भर्ती के लिए आपके आवेदन के संदर्भ में आपको ऑनलाइन परीक्षा के लिए उपर्युक्त तिथि, समय तथा स्थल पर अनंतिम रूप से प्रवेश दिया गया है । 
                आपके अपने फोटोग्राफ को इस बुलावे-पत्र पर चिपका कर और वर्तमान में वैध फोटो युक्त पहचान का मूल प्रमाण और उसकी एक फोटोकापी साथ लाएं - यह अनिवार्य है । 
                वर्तमान में वैध फोटो पहचान प्रमाण हैं- पैनकार्ड/पासपोर्ट/ड्राइविंग लाइसेंस/वोटर्स कार्ड/फोटोग्राफ 
                युक्त बैंक पास बुक/आधिकारिक लेटर हेड पर गजटेड अधिकारी द्वारा जारी फोटो पहचान का प्रमाण/आधिकारिक लेटर हेड पर जन प्रतिनिधि द्वारा जारी  फोटो पहचान का 
                प्रमाण/मान्यता प्राप्त कालेज/यूनिवर्सिटी द्वारा जारी वैध वर्तमान पहचान पत्र/फोटोग्राफ युक्त आधार कार्ड/कर्मचारी पहचान पत्र/फोटोग्राफ  युक्त बार कौंसिल 
                पहचान पत्र । कृपया नोट करें - राशन कार्ड को वैध पहचान-प्रमाण के रूप में स्वीकार नहीं किया जाएगा । आप इस प्रवेश पत्र पर छपे समय से 30 मिनट पहले परीक्षा 
                स्थल पर अवश्य उपस्थित हों । ऊपर दर्शाए गए समय के बाद आने वाले उम्मीदवारों को ऑनलाइन परीक्षा में उपस्थित होने की अनुमति नहीं दी जाएगी । किसी उम्मीदवार को 
                परीक्षा प्रशासक की अनुमति के बिना परीक्षा हॉल छोड़ने की अनुमति नहीं दी जाएगी ।
                <br />
                With reference to your Application for the above recruitment, you are hereby admitted provisionally to the online examination 
                on the date and time at the venue mentioned above. Please bring this call letter with your photograph affixed thereon, currently 
                valid Photo identity proof in original and a photocopy of the same ID proof which you bring in original - THIS IS ESSENTIAL. Currently valid photo 
                identity proof may be PAN Card/Passport/Driving Licence/Voter’s Card/Bank Passbook with photograph/Photo Identity proof issued by a 
                Gazetted Officer on official letterhead /Photo Identity proof issued by a People’s Representative on official letterhead/Valid 
                recent Identity Card issued by a recognised College/University/Aadhar Card with a photograph/Employee ID/Bar Council Identity card with 
                photograph. Please Note - Ration Card will NOT be accepted as valid ID proof for this project. You must report at the examination venue 30 minutes 
                before the time as printed on this call-letter. Candidates reporting later than the time mentioned above will not be allowed to appear for the online 
                examination. The candidates will not be allowed to leave the examination hall without the permission of the test administrator.
                </p>
                <table border="1" cellpadding="0" cellspacing="0" style="font-size:9px;">
                    <tr>
                        <td height="70px">&nbsp;</td>
                        <td height="70px">&nbsp;</td>
                    </tr>
                    <tr>
                        <td>उम्मीदवार के हस्ताक्षर / Candidate’s Signature (परीक्षा के समय निरीक्षक के समक्ष हस्ताक्षर करना है।)/ 
                             (To be signed in the presence of the invigilator at the time of examination).</td>
                        <td>निरीक्षक के हस्ताक्षर / Invigilator’s Signature (उम्मीदवार के हस्ताक्षर तथा फोटो सत्यापित किया) / (Candidate’s signature and photograph verified by me).</td>
                    </tr>
                </table>            
            <p style="text-align: justify; line-height: 16px; margin: 4px 0; font-size:9px;">
                <strong>उक्त निर्धारित वर्तमान वैध फोटो पहचान पत्र की मूल एवं फोटोकापी के बिना आए अभ्यर्थियों को परीक्षा में बैठने की अनुमति नहीं दी जाएगी। 
                फोटो पहचान पत्र, परीक्षा की तारीख के दिन वैध रहना चाहिए । / Candidates coming without stipulated currently valid photo ID card 
                in original and photocopy of the same ID proof which is brought in original will not be allowed to take the test. 
                Photo ID should be valid as on the day of exam. * देर से आने वाले उम्मीदवारों को परीक्षा के लिए प्रवेश नहीं दिया जाएगा । / 
                Late comers will not be allowed to take the test.</strong>
            </p>
            <p style="text-align: right; line-height: 16px; margin: 4px 0; font-size:9px;">
                <br />
                ए.जी.एम./ प्रभारी अधिकारी (प्र.प्र.शाला) /<strong>AGM/OIC(ATS)</strong>
            </p>
            <br />
            <div style="text-align: center">
                <strong><u>अनुदेश / INSTRUCTIONS</u></strong>
                <br />
            </div>
            <p style="text-align: justify; line-height: 18px; margin: 4px 0; font-size:9px;">
                1. परीक्षा ऑनलाइन ली जाएगी । ऑनलाइन परीक्षा की साइट में प्रवेश हेतु उम्मीदवार को अपना लागइन आई डी तथा पासवर्ड डालना होगा। 
                   कृपया स्क्रीन पर दिखनेवाले अपने नाम व अन्य जानकारी सुनिश्चित करे । / 
                   The examination will be conducted online. You will be required to enter Login ID and Password to enter the On-Line exam site. 
                   Please ensure that your Name and other details which will subsequently appear on the screen are correct.
                   <br />
                2. <strong>आपके अपने फोटोग्राफ को इस बुलावे-पत्र पर चिपका कर और वर्तमान वैध फोटो युक्त पहचान का मूल प्रमाण और उसकी एक फोटोकापी साथ लाएं। कृपया ध्यान दें 
                   कि बुलावा पत्र पर लिखा गया आपका नाम (जैसा आपने पंजीकरण की प्रक्रिया में दिया है) फोटो पहचान प्रूफ पर दिखते नाम के बिल्कुल अनुरूप होना चाहिए। महिला 
                   उम्मीदवार जिन्होंने शादी के पश्चात अपने पहले/अंतिम/बीच के नाम में परिवर्तन किया हो वे इस पक्ष का विशेष ध्यान दें । बुलावा पत्र पर दिए गए  नाम और फोटो 
                   पहचान प्रूफ यदि जरा भी बेमेल हुआ तो आपको परीक्षा में शामिल होने नहीं दिया जाएगा । / 
                   You are required to bring this call letter along with photo affixed thereon and currently valid photo identity proof in original 
                   and photocopy of the photo identity proof. Please note that your name as appearing on the call letter (provided by you during the 
                   process of registration) should exactly match the name as appearing on the photo identity proof. Female candidates who have changed 
                   first/last/middle name post marriage must take special note of this. If there is any mismatch between the name indicated in the Call 
                   Letter and Photo Identity Proof you will not be allowed to appear for the exam.</strong>
                <br />
                <%--3. परीक्षा माहिती पुस्तिका ई-मेल व्दारा आपको भेजी गई है । कृपया इस पुस्तिका का सावधानीपूर्वक अध्ययन करें। / A handout giving information about the type of examination has been emailed to you. Please study it carefully.
                   <br />--%>
                3. उम्मीदवार को निरीक्षक की उपस्थिति में बुलावा पत्र पर दिए गए संबंधित स्थान पर अपने बाएं अंगूठे का स्पष्ट रूप से निशान लगाना है और हस्ताक्षर करने हैं। / 
                   Candidates should put their Left Thumb Impression clearly and sign in the respective space provided on the call-letter in the presence of the invigilator.
                   <br />
                4. आप अपने साथ एक बाल पॉइंट पेन अवश्य लाए । / You must bring a ball point pen with you.
                   <br />
                5. आपके प्रमाणपत्रों से आयू, योग्यता आदि आपके वैयक्तिक ब्यौरों के <strong>सत्यापन के बिना </strong>आपको ऑनलाइन परीक्षा के लिए बुलाया गया है। 
                   अतः ऑनलाइन परीक्षा में बैठने से पूर्व आपको पूर्ण रूप से सुनिश्चित कर लेना चाहिए कि आप संस्था द्वारा निर्धारित पात्रता के मापदंडों को सभी प्रकार से पूरा करते हैं । / 
                   You are called for the on-line examination <strong>without verifying </strong>your personal details viz age, qualification etc. with your certificates. 
                   Before appearing for the on-line examination, you must ensure that you fulfill the eligibility criteria stipulated by the Organization in all respects.
                   <br />
                6. <strong>सही व गलत उत्तरों के पैटर्न में समानता का पता लगाने के लिए आपके प्रत्युत्तरों का परीक्षा में सम्मिलित अन्य उम्मीदवारों के साथ विश्लेषण किया जायेगा । 
                   यदि निर्धारित प्रक्रिया के अनुसार यह अनुमान लगता/निष्कर्ष निकलता है कि प्रत्युत्तरों में सहभागिता की गर्इ है और प्राप्त अंक वास्तविक/वैध नहीं है तो आपको 
                   अयोग्य ठहराया या उम्मीदवारी रद्द की जा सकती है। / 
                   Your responses (answers) will be analysed with other candidates to detect patterns of similarity of right and wrong answers. 
                   If in the analytical procedure adopted in this regard, it is inferred/concluded that the responses have been shared and scores 
                   obtained are not genuine/valid, your candidature may be cancelled and/or the result withheld.</strong>
                <br />
                7. <strong>उम्मीदवार इस बुलावा पत्र में छपे समय से 30 मिनट पहले परीक्षा स्थान पर अवश्य उपस्थित हों । देरी से आने वाले उम्मीद्वारो को परीक्षा मे सम्मिलित होने की अनुमति नहीं दी जायेगी । / 
                   You must report at the examination venue 30 minutes before the time as printed on this call-letter. Candidates arriving late will 
                   not be permitted to appear for the on-line examination.</strong>
                <br />
                8. इस परीक्षा में पुस्तक, नोटबुक, कैलकुलेटर, वॉच कैलकुलेटर, पेजर, मोबाइल आदि का प्रयोग वर्जित है । उम्मीदवारों को सूचित किया जाता है कि परीक्षा स्थल पर मोबाइल 
                   फोन/पेजर सहित प्रतिबंधित वस्तुएं न लाएं, क्योंकि उन्हें संभाल कर रखने के इंतजाम का आश्वासन नहीं दिया जा सकता है । यदि कोर्इ उम्मीदवार लिखित परीक्षा देते समय किसी 
                   अनुचित साधनों का प्रयोग करते हुए अथवा कदाचार का दोषी या अन्य उम्मीदवारों से/को सहायता प्राप्त करते हुए/देते हुए पाया जायेगा तो उसे अयोग्य घोषित कर दिया जायेगा । 
                   उम्मीदवार को सतर्क रहते हुए यह देखना चाहिए कि दूसरा कोर्इ उम्मीदवार उसके उत्तरों की नकल न कर सके । /
                   Use of books, notebooks, calculators, watch calculators, pagers, mobile phones etc. is not permitted in this examination. 
                   Candidates are advised not to bring any of the banned items including mobile phones/pagers to the venue of examination as safety 
                   arrangement cannot be assured. Any candidate found resorting to any unfair means or malpractice or any misconduct while appearing 
                   for the examination including giving/receiving help to/from any candidate during the examination will be disqualified. The candidate 
                   should be vigilant to ensure that no other candidate is able to copy from his/her answers.
                   <br />
                9. किसी भी पद/तिथि/सत्र/केंद्र/स्थल के बदलाव के अनुरोध पर विचार नहीं किया जायेगा । / 
                    Any request for change of post/date/session/centre/venue will not be entertained.
                    <br />
                10. कृपया नोट करें कि यह बुलावा पत्र संस्था में किसी प्रकार नियुक्ति का प्रस्ताव नहीं है । / 
                    You may please note that this call-letter does not constitute an offer of employment with the Organization.
                    <br />
                11. उम्मीदवारों के प्रति या उनकी ओर से किया जाने वाला कोर्इ भी प्रचार या राजनैतिक दबाव या कोर्इ बाहरी प्रभाव उनके चयन/भर्ती के बारे में गैर अर्हता समझा जाएगा । / 
                    Any canvassing by or on behalf of the candidates or to bring political or other outside influence with regard to their 
                    selection/recruitment shall be considered as DISQUALIFICATION.
                    <br />
                12. परीक्षा के संचालन में किसी समस्या के आने की संभावना को पूरी तरह से नकारा नहीं जा सकता है जिसकी वजह से टेस्ट डिलिवरी और/या रिजल्ट प्रभावित हो सकता है । 
                    ऐसी स्थिति मे समस्या का समाधान करने के लिए हर संभव प्रयत्न किया जाएगा, जिसमे यदि जरुरी हुआ तो फिर से परीक्षा ली जा सकती है । 
                    इस संबंध में परीक्षा संचालन संस्था का निर्णय अंतिम रहेगा । इस तरह के परिवर्तन को स्वीकारने के लिए अनिच्छुक उम्मीदवार की उम्मीदवारी निरस्त हो जाएगी । / 
                    The possibility for occurrences of some problem in the administration of the examination cannot be ruled out completely which may 
                    impact test delivery and/or result from being generated. In that event, every effort will be made to rectify such problem, which may 
                    include the conduct of another examination if considered necessary. Decision of the test conducting body in this regard shall be final. 
                    Candidates not willing to accept such change shall loose his/her candidature for this exam.
                    <br />
                13. परीक्षा की सामग्री या उसकी किसी अन्य जानकारी, पूर्णतया या अंशतः को प्रकट करने, प्रकाशित करने, पुनः प्रस्तुत करने, ट्रांसमिट करने, स्टोर करने या उसके 
                    ट्रांसमिशन और स्टोरेज को सुगम बनाने वाले या परीक्षा कक्ष में दिए गए कागज-पत्र को ले जाने वाले या परीक्षा सामग्री के अनधिकृत कब्जाधारी पर अभियोग चलाया जा सकता है। / 
                    Anyone found to be disclosing, publishing reproducing, transmitting, storing or facilitating transmission and storage of test contents in any 
                    form or any information therein in whole or part thereof or by any means verbal or written, electronic or mechanical or taking away the 
                    papers supplied in the examination hall or found to be in unauthorised possession of test content is likely to be prosecuted.
                <br />
				
	 14. आवेदक को सलाह दी जाती है की वे इस प्रवेश पत्र को भविष्य के संदर्भ के लिए सुरक्षित रखें । /
       Applicant is hereby advised to retain this admit card for future reference. 
	   <br/>
	   
	 15. कृपया अपडेट के लिए नियमित रूप से एमडीएल वैबसाइट https://mazagondock.in/English/career/Career-Apprentice देखें और किसी अन्य जानकारी के  लिए एटीएस (प्र.प्र.शाला) विभाग को ईमेल mdlats@mazdock.com या फोन 022 23764155 पर संपर्क करें। /
       Please check MDL website https://mazagondock.in/English/career/Career-Apprentice for updates regularly and contact ATS office on email - mdlats@mazdock.com or 022 23764155 for further information, if any.
       <br/>	   
                ---------------------------------------------------------------------------------------------------------------X-------------------------------------------------------------------------------------------------------------------------
            </p>
         
        </div>
    </form>
</body>
</html>
