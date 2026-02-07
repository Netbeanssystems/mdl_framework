<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="PEME_Preview.aspx.cs" Inherits="MDLJobPortal_PEME_Preview" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br/>
    <script src="js/bootstrap.min.js"></script>
    <link href="css/bootstrap.min.css" rel="stylesheet" />
    <div id="main-content">
        <div id="main-content-inner">
               <div class="title-grid">
                    <label>PEME Form Preview</label>
                </div>
            <div id="divPEME" runat="server" visible="true">
                <br />
                <br />
                <div class="div-main">
                    <ul id="myTab" class="nav nav-tabs">
                        <li class="active" id="link1"><a href="#form1" data-toggle="tab"><strong>Form 1</strong> </a></li>
                        <li class="" id="link2"><a href="#form2" data-toggle="tab"><strong>Form 2</strong></a></li>
                        <li class="" id="link3"><a href="#form3" data-toggle="tab"><strong>Form 3</strong></a></li>
                    </ul>
                    <div id="myTabContent" class="tab-content">
                        <div class="tab-pane fade active in" id="form1">
                            <div id="page-1">
                                <table border="1" cellspacing="0" cellpadding="10" width="100%">
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td valign="top" align="center">
                                                        <img src="images/logo.png" /></td>
                                                    <td valign="top" align="center">
                                                        <strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br />
                                                            (भारत सरकार का उपक्रम)<br />
                                                            MAZAGON DOCK SHIPBUILDERS LIMITED<br />
                                                            (A Government of India Undertaking)<br />
                                                            CIN No. U35100MH1934GOI002079<br />
                                                            Contact No. : 022-23764108/ 4174
                                                        </strong>
                                                    </td>
                                                    <td valign="top" align="center">
                                                        <img src="images/logo-makeinindia.png" /></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="right" colspan="3">मा.सं. अधिकारी भर्ती अनुभाग
                            <br />
                                            HR – Executives Recruitment Section
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="right" colspan="3" width="100%">दिनांक:Date:
                    <label id="lblPEME_Doc_Verify_date" runat="server" type="" name="" style="border: none;"></label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="3" align="left" width="100%">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td valign="top" align="left" width="75%">
                                                        <strong>मुख्य चिकित्सा अधिकारी CHIEF MEDICAL OFFICER</strong>
                                                        <table border="0" cellspacing="0" cellpadding="0" width="75%" style="float: right; margin-top: 25px">
                                                            <tr>
                                                                <td valign="top" align="left"><strong>विषय: रोजगार पूर्व चिकित्सा जाँच </strong></td>
                                                            </tr>
                                                        </table>
                                                        <table border="0" cellspacing="0" cellpadding="0" width="75%" style="float: right;">
                                                            <tr>
                                                                <td valign="top" align="left">Subject: Pre Employment Medical Examination</td>
                                                            </tr>
                                                        </table>

                                                    </td>
                                                    <td valign="top" align="right" width="25%">
                                                        <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                            <tr>
                                                                <td valign="top" align="left" style="font-size: 12px" border="0">    <img id="img_photo" runat="server" height="100" width="100" align="right" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" width="3%">1</td>
                                        <td valign="top" align="left" width="50%">विज्ञापन संदर्भ क्र.: Advertisement Reference No.:</td>
                                        <td valign="top" align="left">
                                            <label id="lblAdvertisement_no" runat="server" style="width: 97%; padding: 5px; border: none; border-bottom: 1px solid #ccc; display: block;"></label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left">2</td>
                                        <td valign="top" align="left">निर्धारित पद हेतु: Post considered for:</td>
                                        <td valign="top" align="left">
                                            <label id="lblJob_title" runat="server" style="width: 97%; padding: 5px; border: none; border-bottom: 1px solid #ccc; display: block;"></label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left">3</td>
                                        <td valign="top" align="left">रजिस्ट्रेशन क्र.: Registration No.:</td>
                                        <td valign="top" align="left">
                                            <label id="lblJob_reg_No" runat="server" style="width: 97%; padding: 5px; border: none; border-bottom: 1px solid #ccc; display: block;"></label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left">4</td>
                                        <td valign="top" align="left">पूरा नाम (बड़े अक्षरों में) Name in full (in block letters): </td>
                                        <td valign="top" align="left">
                                            <label id="lblFullName" runat="server" style="width: 97%; padding: 5px; border: none; border-bottom: 1px solid #ccc; display: block;"></label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left">5</td>
                                        <td valign="top" align="left">पिता/ पति का नाम: Father’s/ Husband’s Name:</td>
                                        <td valign="top" align="left">
                                            <label id="lbl_fh_name" runat="server" style="width: 97%; padding: 5px; border: none; border-bottom: 1px solid #ccc; display: block;"></label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left">6</td>
                                        <td valign="top" align="left">पता: Address: </td>
                                        <td valign="top" align="left">
                                            <label id="lbl_address1" runat="server" style="width: 97%; padding: 5px; border: none; display: block;"></label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left">7</td>
                                        <td valign="top" align="left">जन्म तिथी: Date of Birth: </td>
                                        <td valign="top" align="left">
                                            <table border="1" cellspacing="0" cellpadding="0" width="100%" style="padding: 0px;">
                                                <tr>
                                                    <td width="5%" valign="top" align="center" style="border-right: 1px solid #000;">
                                                        <label id="lbl_dob1" runat="server" style="width: 100%; height: 20px; display: block; border: none; text-align: center;"></label>
                                                    </td>
                                                    <td width="5%" valign="top" align="center" style="border-right: 1px solid #000;">
                                                        <label id="lbl_dob2" runat="server" style="width: 100%; height: 20px; display: block; border: none; text-align: center;"></label>
                                                    </td>
                                                    <td width="5%" valign="top" align="center" style="border-right: 1px solid #000;">
                                                        <label id="lbl_dob3" runat="server" style="width: 100%; height: 20px; display: block; border: none; text-align: center;"></label>
                                                    </td>
                                                    <td width="5%" valign="top" align="center" style="border-right: 1px solid #000;">
                                                        <label id="lbl_dob4" runat="server" style="width: 100%; height: 20px; display: block; border: none; text-align: center;"></label>
                                                    </td>
                                                    <td width="5%" valign="top" align="center" style="border-right: 1px solid #000;">
                                                        <label id="lbl_dob5" runat="server" style="width: 100%; height: 20px; display: block; border: none; text-align: center;"></label>
                                                    </td>
                                                    <td width="5%" valign="top" align="center" style="border-right: 1px solid #000;">
                                                        <label id="lbl_dob6" runat="server" style="width: 100%; height: 20px; display: block; border: none; text-align: center;"></label>
                                                    </td>
                                                    <td width="5%" valign="top" align="center" style="border-right: 1px solid #000;">
                                                        <label id="lbl_dob7" runat="server" style="width: 100%; height: 20px; display: block; border: none; text-align: center;"></label>
                                                    </td>
                                                    <td width="5%" valign="top" align="center" style="border-right: 0px solid #000;">
                                                        <label id="lbl_dob8" runat="server" style="width: 100%; height: 20px; display: block; border: none; text-align: center;"></label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left">8</td>
                                        <td valign="top" align="left">लिंग: Sex: </td>
                                        <td valign="top" align="left">
                                            <label id="lblGender" runat="server" style="width: 97%; padding: 5px; border: none; display: block;">पुरुष-Male</label>
                                            <%--  <table border="1" cellspacing="0" cellpadding="0" width="100%" style="padding: 0px;">
                                                <tr>
                                                    <td width="5%" valign="top" align="center" style="border-right: 1px solid #000;">पुरुष Male</td>
                                                    <td width="5%" valign="top" align="center" style="border-right: 1px solid #000;">
                                                        <label id="lbl_gender_m" runat="server" style ="width: 100%; height: 20px; display: block; border: none; text-align: center;">M</label></td>
                                                    <td width="5%" valign="top" align="center" style="border-right: 1px solid #000;">स्त्री Female</td>
                                                    <td width="5%" valign="top" align="center" style="border-right: 0px solid #000;">
                                                        <label id="lbl_gender_f" runat="server" style="width: 100%; height: 20px; display: block; border: none; text-align: center;">F</label></td>
                                                </tr>
                                            </table>--%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left">9</td>
                                        <td valign="top" align="left">पहचान पत्र का सत्यापन किया: Photo Identity verified: </td>
                                        <td valign="top" align="left">
                                            <label id="lblPhotoIdentityVerifiedSts" runat="server" style="width: 97%; padding: 5px; border: none; border-bottom: 1px solid #ccc;" />
                                        </td>
                                    </tr>
                                   <%-- <tr>
                                        <td valign="top" align="right" colspan="3">(उम्मीदवार के हस्ताक्षर)<br />
                                            (Signature of Candidate)
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="right" colspan="3">(मा.सं. अधिकारी का हस्ताक्षर)<br />
                                            (Signature of HR Executive)
                                        </td>
                                    </tr>--%>                                    
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEdit1" runat="server" OnClick="btnEdit_Click" class="button" Text="Edit" />
                                <a href="#form2" data-toggle="tab" class="button" onclick="Tabclick('link2')"><strong>Next</strong> </a>
                            </div>
                        </div>
                        <div class="tab-pane fade" id="form2">
                            <div id="page-2">
                                <table border="1" cellspacing="0" cellpadding="10" width="100%">
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td valign="top" align="center">
                                                        <img src="images/logo.png"></td>
                                                    <td valign="top" align="center"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br />
                                                        (भारत सरकार का उपक्रम)<br />
                                                        MAZAGON DOCK SHIPBUILDERS LIMITED<br />
                                                        (A Government of India Undertaking)<br />
                                                        CIN No. U35100MH1934GOI002079<br />
                                                        Contact No. : 022-23764108/ 4174 </strong></td>
                                                    <td valign="top" align="center">
                                                        <img src="images/logo-makeinindia.png"></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="center" colspan="3"><strong>चिकित्सा इतिहास घोषणा MEDICAL HISTORY DECLARATION</strong></td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" width="3%">A</td>
                                        <td valign="top" align="left" width="90%" colspan="2">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td valign="top" align="left"><strong>व्यक्तिगत इतिहास PERSONAL HISTORY</strong><br>
                                                        क्या आपको पहले या अभी निम्नलिखित शिकायतो/ बीमारियो मे से कोई हो तो उसका विवरण दिजीयें । Have you ever had or do you now have any of the following complaints/ diseases. If yes, give details:-</td>
                                                </tr>
                                            </table>
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td width="15" valign="top" align="center">&nbsp;</td>
                                                    <td width="484" valign="top">&nbsp;</td>
                                                    <td width="76" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;"><strong>हाँ</strong> <strong>Yes</strong></td>
                                                    <td width="76" align="center" style="border: 1px solid #000; border-bottom: none;"><strong>नहीं </strong><strong>No</strong></td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">1.</td>
                                                    <td width="484">लगातार सिरदर्द    Frequent    Headaches / मूर्छा    दौरा Fainting Spells</td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-right: none; border-bottom: none;">
                                                        <image id="imgFrequentHeadachesStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgFrequentHeadachesStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">2.</td>
                                                    <td width="484">कोई दृष्टिगत दोष    Any defects in    Vision/ कलर    विजन Colour Vision</td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgAnydefectsInVisionStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgAnydefectsInVisionStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">3.</td>
                                                    <td width="484">उच्च रक्तदाब    High Blood    Pressure </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgHighBloodPressureStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgHighBloodPressureStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">4.</td>
                                                    <td width="484">दिल की बीमारियाँ (इश्चेमिक/    रियूमैटिक/ कोंजेनिटल) Heart Diseases    (Ischemic/ Rheumatic/ Congenital)</td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgHeartDiseasesStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgHeartDiseasesStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">5.</td>
                                                    <td width="484">सीने में दर्द    Chest Pain/ श्वास की कमी    Shortness of    Breath </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgChestPainStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgChestPainStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">6.</td>
                                                    <td width="484">दमा Asthma/    फेफड़े की टी बी    TB of Lung </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgAsthmaStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgAsthmaStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">7.</td>
                                                    <td width="484">जोड़ों का दर्द    Joint Pains/ आर्थेराइटिस    Arthritis/  रियूमैटीजम    Rheumatism     </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgJointPainsStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgJointPainsStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">8.</td>
                                                    <td width="484">हर्निया    Hernia/ हायड्रोसिल    Hydrocele/ फिसर Fissure </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgHerniaStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgHerniaStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">9.</td>
                                                    <td width="484">श्रवण संक्रमण    Ear Infections </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgEarInfectionsStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgEarInfectionsStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">10.</td>
                                                    <td width="484">टायफाईड Typhoid/ मलेरिया    Malaria/ दस्त Dysentery </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgTyphoidStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgTyphoidStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">11.</td>
                                                    <td width="484">मधुमेह Diabetes/ एंडोक्रिनोलोजिकल    बीमारी Endocrinological    Disease</td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgDiabetesStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgDiabetesStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">12.</td>
                                                    <td width="484">मूत्र    Urinary/ किडनी की बीमारी    Kidney Disease </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgUrinaryStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgUrinaryStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">13.</td>
                                                    <td width="484">मूर्छा Fits/ कनवल्सनConvulsions </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgFitsStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgFitsStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">14.</td>
                                                    <td width="484">क्रोनिक नेक पेन    Chronic Neck    Pain/ लो बैक एक Low Back ache </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgChronicNeckPainStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgChronicNeckPainStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">15.</td>
                                                    <td width="484">पेप्टिक अल्सर    Peptic Ulcer/ एसीडीटी    Acidity </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgPepticUlcerStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgPepticUlcerStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">16.</td>
                                                    <td width="484">यौनरोग Venereal Disease </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgVenerealDiseaseStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgVenerealDiseaseStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">17.</td>
                                                    <td width="484">विगत दुर्घटनाए    Past Accidents </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgPastAccidentsStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgPastAccidentsStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">18.</td>
                                                    <td width="484">विगत शल्यक्रिया    Past Operations </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgPastOperationsStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgPastOperationsStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">19.</td>
                                                    <td width="484">मनोवैज्ञानिक Psychological/ साइकैयाट्रीक    डीसआर्डर Psychiatric    Disorder </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgPsychologicalStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgPsychologicalStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">20.</td>
                                                    <td width="484">चर्म रोग    Skin Disease </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgSkinDiseaseStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgSkinDiseaseStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">21.</td>
                                                    <td width="484">किडनी स्टोन    Kidney Stones </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none; border-bottom: none;">
                                                        <image id="imgKidneyStonesStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-bottom: none;">
                                                        <image id="imgKidneyStonesStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td width="15" valign="middel" align="center">22.</td>
                                                    <td width="484">लीवर डिजीज Liver Disease – सिरहोसीस ऑफ    लीवर Cirrhosis    of the Liver, जोंडिस Jaundice, हेपाटाईटीस Hepatitis </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000; border-right: none;">
                                                        <image id="imgLiverDiseaseStsY" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                    <td width="76" valign="top" align="center" style="border: 1px solid #000;">
                                                        <image id="imgLiverDiseaseStsN" runat="server" visible="false" src="images/tickmark-yes.png"></image>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEdit2" runat="server" OnClick="btnEdit_Click" class="button" Text="Edit" />
                                <a href="#form1" data-toggle="tab" class="button" onclick="Tabclick('link1')"><strong>Previous</strong> </a>
                                <a href="#form3" data-toggle="tab" class="button" onclick="Tabclick('link3')"><strong>Next</strong> </a>
                            </div>
                        </div>
                        <div class="tab-pane fade" id="form3">
                            <div id="page-3">
                                <table border="1" cellspacing="0" cellpadding="10" width="100%">
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td valign="top" align="center">
                                                        <img src="images/logo.png"></td>
                                                    <td valign="top" align="center"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड<br />
                                                        (भारत सरकार का उपक्रम)<br />
                                                        MAZAGON DOCK SHIPBUILDERS LIMITED<br />
                                                        (A Government of India Undertaking)<br />
                                                        CIN No. U35100MH1934GOI002079<br />
                                                        Contact No. : 022-23764108/ 4174 </strong></td>
                                                    <td valign="top" align="center">
                                                        <img src="images/logo-makeinindia.png"></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" width="3%">&nbsp;</td>
                                        <td valign="top" align="left" width="90%" colspan="2">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td width="15" valign="top" align="center">23.</td>
                                                    <td width="484">टिपण्णी और अतिरिक्त सूचना (यदि कोई हो)Remarks and Additional Information (if any)
            <label id="lblRemarksAddnInformation" runat="server" style="width: 97%; padding: 7px 5px; border: none; border-bottom: 1px solid #ccc; display: block;"></label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" width="3%">B</td>
                                        <td valign="top" align="left" width="90%" colspan="2">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td width="484" colspan="2">परिवार का इतिहास (माता/पिता/भाई/बहन)FAMILY HISTORY (Mother/ Father/ Brother/ Sister)
            दमा,मधुमेह,दिल का दौरा,एलर्जी,कैंसर,किडनी स्टोन,कन्वल्सन में से कोई बीमारी यदि परिवार में हो तो उसका विवरण दीजिए Any history in the family in respect of Asthma, Diabetes, Heart attacks, Allergies, Cancers, Kidney Stones, Convulsions – If Yes, please give details:
            <label id="lblFamilyHistory" runat="server" style="width: 97%; padding: 7px 5px; border: none; border-bottom: 1px solid #ccc; display: block;"></label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" width="3%">C</td>
                                        <td valign="top" align="left" width="90%" colspan="2">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td width="484" colspan="2">“मैं एततद्वारा घोषणा करता/करती हूँ कि उपरोक्त दी गई सूचना मेरी जानकारी और विश्वास मै सत्य और सही है। यदि भविष्य में यह असत्य अथवा अशुद पाई जाती हैं या किसी समय गलत पाई जाती है तो में लागू सेवा नियमोंके अनुसार कठोर अनुशासनात्मक कारवाई के लिए ज़िम्मेदार रहूँगा/रहूँगी जिसके कारण कंपनी से मेरी नौकरी समाप्त की जा सकती है।” 
            “I hereby declare that the information furnished as above is true and correct to the best of my knowledge and in the event the same is found to be not true or incorrect or misleading at any point of time later, I shall be liable for strict disciplinary action under the Service Rules applicable to me, which may even result into termination of my employment with the Company. </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="right" colspan="3" width="100%">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td colspan="3"></td>
                                                    <td><img id="img_signature" runat="server" height="75" width="150" align="right" /></td>
                                                </tr>
                                                <tr>
                                                    <td valign="bottom" align="left" colspan="3" width="50%">दिनांक:Date:
            <label type="" name="" style="border-bottom: 1px solid #000;" id="lblDate" runat="server"></label>
                                                    </td>
                                                    <td valign="top" align="right" colspan="3" width="50%">( <label id="lblCandidatename" runat="server"></label>)
                                            <br>
                                                        Candidate’s Name
            <label type="" name="" style="border-bottom: 1px solid #000;"></label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEdit3" runat="server" OnClick="btnEdit_Click" class="button" Text="Edit" />
                                <a href="#form2" data-toggle="tab" class="button" onclick="Tabclick('link2')"><strong>Previous</strong> </a>
                                <asp:Button ID="btn_submit" runat="server" class="button" Text="Submit" OnClick="btn_submit_Click" ValidationGroup="submit" OnClientClick="return confirm('Do you want to submit PEME Form?');" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <div id="divPEMESucessmsg" runat="server" visible="false" style="margin: 30px 0px 0px 115px;">
                <asp:Label ID="lblmsg" runat="server" Font-Size="Medium" ForeColor="Green" Font-Bold="true">test</asp:Label>
            </div>
        </div>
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

        div#page-1 {
            padding: 2% 5% 9% 5%;
        }

        div#page-2 {
            padding: 2% 5% 9% 5%;
        }

        div#page-3 {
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
    </style>
</asp:Content>

