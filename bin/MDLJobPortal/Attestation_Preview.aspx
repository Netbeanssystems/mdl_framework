<%@ Page Title="Attestation Form Preview : " Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="Attestation_Preview.aspx.cs" Inherits="MDLJobPortal_Attestation_Preview" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <br />
    <script src="js/bootstrap.min.js"></script>
    <link href="css/bootstrap.min.css" rel="stylesheet" />
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">
                <label>Attestation Form Preview</label>
            </div>
            <div id="divAttestation" runat="server" visible="true">
                <br />
                <br />
                <div class="div-main">
                    <ul id="myTab" class="nav nav-tabs">
                        <li class="active" id="link1"><a href="#form1" data-toggle="tab"><strong>Form 1</strong> </a></li>
                        <li class="" id="link2"><a href="#form2" data-toggle="tab"><strong>Form 2</strong></a></li>
                        <li class="" id="link3"><a href="#form3" data-toggle="tab"><strong>Form 3</strong></a></li>
                        <li class="" id="link4"><a href="#form4" data-toggle="tab"><strong>Form 4</strong></a></li>
                        <li class="" id="link5"><a href="#form5" data-toggle="tab"><strong>Form 5</strong></a></li>
                        <li class="" id="link6"><a href="#form6" data-toggle="tab"><strong>Form 6</strong></a></li>
                    </ul>
                    <div id="myTabContent" class="tab-content">
                        <div class="tab-pane fade active in" id="form1">
                            <div id="page-1" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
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
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td valign="top" align="center">&nbsp;</td>
                                                    <td valign="top" align="center"><strong>सत्यापन फार्म / ATTESTATION FORM<br />
                                                        </strong></td>
                                                    <td valign="top" align="center"> 

                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td valign="top" align="center" width="38%"><strong>विस्तृत प्रमाणीकरण
                                                        <br />
                                                        DETAILED VERIFICATION</strong>
                                                        <table border="0" cellspacing="0" cellpadding="0" width="94%" style="margin-top: 25px">
                                                            <tr>
                                                                <td valign="top" align="center" style="font-size: 12px;">
                                                                       <img id="img_photo" runat="server" height="100" width="100"/>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                    <td valign="top" align="left" width="62%">
                                                        <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                            <tr>
                                                                <td valign="top" align="left" width="2%">1.</td>
                                                                <td valign="top" align="left" width="58%">सत्यापन फार्म में झूठी सूचना देना अथवा किसी तथ्य को छिपाना अपात्रता समझी जाएगी तथा उसके कारण उम्मीदवार को सरकारी नौकरी के लिए अयोग्य समझे जाने की संभावना है ।
                    The furnishing of false information or suppression of any factual information in the Attestation Form would be a disqualification and is likely to render the candidate unfit for employment under the Government. </td>
                                                            </tr>
                                                            <tr>
                                                                <td valign="top" align="left" width="2%">2.</td>
                                                                <td valign="top" align="left" width="58%">इस फार्म को भरने और भेजने के बाद यदि उम्मीदवार को नज़रबन्द, गिरफ्तार किया जाता है, उस पर मुकदमा चलाया जाता है, बन्दी, जुर्माना, दण्डित, विवर्जित, दोषमुक्त आदि किया जाता है, तो उसकी सूचना तत्काल उस अधिकारी को यथास्थिति  भेजी जानी चाहिये, जिसको पहले सत्यापन फार्म भेजा गया है, ऐसा न करने पर यह समझा जायेगा कि वास्तविक सूचना छिपाई गईं है
                    If detained, arrested, prosecuted, bound down, fined, convicted, debarred, acquitted etc. subsequent to the completion and submission of this form, the details should be communicated immediately to the authorities to whom the attestation form had been sent early, failing which it will be deemed to be a suppression of factual information.</td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="3">3. यदि किसी व्यक्ति के सेवाकाल के दौरान यह पता चलता है कि सत्यापन फार्म में झूठी सूचना दी गई है या किसी तथ्य को छिपाया गया है तो उसकी सेवाएं समाप्त की जा सकती है। </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="3">If the fact that false information has been suppression of any factual information in the attestation form comes to notice at any time during the service of a person, his/her services would be liable to the terminated. </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-top: 10px;">
                                                <tr>
                                                    <td style="border: 1px solid #000; border-right: none; border-right: none; border-bottom: none;" width="29" rowspan="2" valign="top">1.</td>
                                                    <td style="border: 1px solid #000; border-right: none; border-right: none; border-bottom: none;" width="372" colspan="2" rowspan="2" valign="top">पूरा नाम (साफ़ अक्षरों में) उपनामों सहित (यदि आपने अपने नाम या उपनाम में किसी समय कुछ बढ़ाया या घटाया है तो कृपया    बताएं)
                                                        <br>
                                                        NAME IN FULL (IN BLOCK CAPITALS)  with aliases, if any (please indicate if you have added or dropped in any stage any part of your name or surname) </td>
                                                    <td style="border: 1px solid #000; border-right: none; border-right: none; border-bottom: none;" width="182" align="center"><strong>उपनाम / </strong><strong>Surname</strong></td>
                                                    <td style="border: 1px solid #000; border-bottom: none;" width="117" align="center"><strong>नाम /</strong><strong>Name</strong></td>
                                                </tr>
                                                <tr>
                                                    <td style="border: 1px solid #000; border-bottom: none;" width="299" colspan="2" valign="top">
                                                         <label id="lblName" runat="server" style="margin-left:7px;">  </label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="border: 1px solid #000; border-right: none;" width="29" rowspan="2" valign="top">2.</td>
                                                    <td style="border: 1px solid #000; border-right: none; border-bottom: none;" width="29" valign="top">a)</td>
                                                    <td style="border: 1px solid #000; border-right: none; border-bottom: none;" width="342" valign="top">वर्तमान पूरा पता (अर्थात    ग्राम, थाना और जिला या मकान नं., गली / सड़क / मार्ग और नगर) Present Residential Address in full (i.e. Village, Thana &amp; District, or House No. / Lane / Street / Road &amp; Town) </td>
                                                    <td style="border: 1px solid #000; border-bottom: none;" width="299" colspan="2" valign="top"> <label id="lblPresentResidentialAddress" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>
                                                <tr>
                                                    <td style="border: 1px solid #000; border-right: none; border-right: none;" width="29" valign="top">b)</td>
                                                    <td style="border: 1px solid #000; border-right: none; border-right: none;" width="342" valign="top">वर्तनाम निकटतम पुलिस स्टेशन का    पता
                                                        <br>
                                                        Address of the present Nearest Police Station </td>
                                                    <td style="border: 1px solid #000;" width="299" colspan="2" valign="top"><label id="lblPoliceStationNearestAddress" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEdit1" runat="server" OnClick="btnEdit_Click" class="button" Text="Edit" />
                                <a href="#form2" data-toggle="tab" class="button" onclick="Tabclick('link2')"><strong>Next</strong> </a>
                            </div>
                        </div>

                        <div class="tab-pane fade" id="form2">
                            <div id="page-2" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-top: 10px; margin-bottom: 20px">
                                                <tr>
                                                    <td style="border: 1px solid #000; border-right: none; border-bottom: none;" width="29" rowspan="2" valign="top">&nbsp;</td>
                                                </tr>
                                                <tr>
                                                    <td style="border: 1px solid #000; border-right: none; border-right: none; border-bottom: none;" width="29" valign="top">c)</td>
                                                    <td style="border: 1px solid #000; border-right: none; border-right: none; border-bottom: none;" width="342" valign="top">प्राधिकारी का पूरा पता पिन कोड सहित (जैसे एसपी, डीएम, कमिश्नर, आदि) उनके न्यायाधिकार क्षेत्र के अंतर्गत निकटतम पुलिस स्टेशन का नाम जो उपरोक्त 2 (बी) के अंतर्गत उल्लेखित Complete address with Pin Code of the Authority (e.g. SP, DM, Commissioner, etc.) under whose jurisdiction the nearest police station as mentioned at 2(b) above falls </td>
                                                    <td style="border: 1px solid #000; border-bottom: none;" width="299" colspan="2" valign="top"> <label id="lblAuthorityCompleteAddress" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>
                                                <tr>
                                                    <td style="border: 1px solid #000; border-right: none;" width="29" rowspan="2" valign="top">3.</td>
                                                    <td style="border: 1px solid #000; border-right: none; border-bottom: none;" width="29" valign="top">a)</td>
                                                    <td style="border: 1px solid #000; border-right: none; border-bottom: none;" width="342" valign="top">घर का पूरा पता (अर्थात ग्राम, थाना और जिला या मकान नं., गली / सड़क / मार्ग और नगर और जिले के मुख्यालय का नाम) Home address (Native Place) in full i.e. Village Thana & District or House No./ Lane / Street Road & Town & Name of District Headquarters) </td>
                                                    <td style="border: 1px solid #000; border-bottom: none;" width="299" colspan="2" valign="top"><label id="lblHomeAddress" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>
                                                <tr>
                                                    <td style="border: 1px solid #000; border-right: none; border-right: none;" width="29" valign="top">b)</td>
                                                    <td style="border: 1px solid #000; border-right: none; border-right: none;" width="342" valign="top">यदि पाकिस्तान का मूल निवासी है तो उस देश  का पता और वहा से भारत संघ में प्रवासन की तिथि
              If originally a resident of Pakistan, the address in that country and the date of migration to Indian Union </td>
                                                    <td style="border: 1px solid #000;" width="299" colspan="2" valign="top"><label id="lblROPakAddress" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="2">4.</td>
                                        <td valign="top" align="left">उन स्थानों का ब्योरा (रहने की अवधियों सहित) जहाँ आप पिछले पांच वर्षों में एक वर्ष से अधिक समय तक रहे हों। यदि विदेश (पाकिस्तान सहित) रहे हों तो उन स्थानों का ब्योरा देना चाहिये जहाँ आप 21 वर्ष की आयु होने के बाद एक वर्ष से अधिक समय तक रहे हों।
        Particulars of places (with periods of residence) where you have resided for more than ONE YEAR at a time during the preceding FIVE YEARS. In case of stay abroad (including PAKISTAN) particulars of all places where you have resided for more than ONE YEAR after attaining the age of 21 YEARS should be given). </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-top: 25px;">
                                                <tr>
                                                    <td width="102" align="center" style="border: 1px solid #000;">तिथि से <strong>/ </strong>From<strong> </strong></td>
                                                    <td width="101" align="center" style="border: 1px solid #000; border-left: none;">तक<strong> </strong>/ To<strong> </strong></td>
                                                    <td width="291" style="border: 1px solid #000; border-left: none;">निवास स्थानों के पूरा पता (अर्थात ग्राम, थाना और जिले या मकान नंबर, गली /    सड़क / मार्ग और नगर)<strong> / </strong>Residential address in    full (i.e. Village, Thana and District or House Number, Lane / Street / Road    and Town<strong> </strong></td>
                                                    <td width="180" style="border: 1px solid #000; border-left: none;">पिछले थाने में दिये गये  स्थान के जिले के मुख्यालय का नाम<strong> / </strong>Name of the District    Headquarters of the place mentioned in the preceding column<strong> </strong></td>
                                                </tr>
                                                 <asp:Label ID="lblAttestationAddnAddress" runat="server"></asp:Label>
                                               <%--  <tr>
                                                    <td width="102" valign="top" height="50" style="border: 1px solid #000; border-top: none;">&nbsp;</td>
                                                    <td width="101" valign="top" height="50" style="border: 1px solid #000; border-top: none; border-left: none;">&nbsp;</td>
                                                    <td width="291" valign="top" height="50" style="border: 1px solid #000; border-top: none; border-left: none;">&nbsp;</td>
                                                    <td width="180" valign="top" height="50" style="border: 1px solid #000; border-top: none; border-left: none;">&nbsp;</td>
                                                </tr>--%>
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
                            <div id="page-3" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td width="159" align="center" style="border: 1px solid #000;">5.</td>
                                                    <td width="105" align="center" style="border: 1px solid #000; border-left: none;"><strong>नाम</strong> <strong style="border: 1px solid #000; border-left: none;">, राष्ट्रीयता (जन्म से और / या अधिवास से) </strong>Name Nationality by Birth &amp; / or by Domicile<strong> </strong></td>
                                                    <td width="71" align="center" style="border: 1px solid #000; border-left: none;"><strong>जन्म स्थान </strong>Place of Birth<strong> </strong></td>
                                                    <td width="112" align="center" style="border: 1px solid #000; border-left: none;"><strong>व्यवसाय (यदि सेवा    में हो तो पूरा पदनाम और कार्यालय का पूरा पता दिया जाय </strong>Occupation (If employed give designation &amp; Official    Address<strong> </strong></td>
                                                    <td width="132" align="center" style="border: 1px solid #000; border-left: none;"><strong>वर्तमान डाक का पता    (यदि मृतक हो तो अंतिम पता) </strong>Present Postal Address    (If dead give last address<strong> </strong></td>
                                                    <td width="115" align="center" style="border: 1px solid #000; border-left: none;"><strong>घर का स्थायी पता </strong>Permanent / Native place Home Address<strong> </strong></td>
                                                </tr>
                                                <tr>
                                                    <td width="159" style="border: 1px solid #000; border-top: none;"><strong>पिता का पूरा    नाम उपनामों सहित यदि कोई हो </strong>Father&rsquo;s Name in full    aliases if any<strong> </strong></td>
                                                    <td width="105" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblFName" runat="server" style="margin-left:7px;"></label></td>
                                                    <td width="71" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblFBirthPlace" runat="server" style="margin-left:7px;">  </label></td>
                                                    <td width="112" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblFOccupation" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="132" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblFPostalAddress" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="115" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblFHomeAddress" runat="server" style="margin-left:7px;"> </label></td>
                                                </tr>
                                                <tr>
                                                    <td width="159" style="border: 1px solid #000; border-top: none;"><strong>माता </strong>/ Mother<strong> </strong></td>
                                                    <td width="105" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblMName" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="71" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblMBirthPlace" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="112" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblMOccupation" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="132" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblMPostalAddress" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="115" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblMHomeAddress" runat="server" style="margin-left:7px;"> </label></td>
                                                </tr>
                                                <tr>
                                                    <td width="159" style="border: 1px solid #000; border-top: none;"><strong>पत्नी / पति </strong><strong></strong>
                                                        <br>
                                                        Wife / Husband </td>
                                                    <td width="105" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblWHName" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="71" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblWHSBirthPlace" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="112" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblWHSOccupation" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="132" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblWHSPostalAddress" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="115" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblWHSHomeAddress" runat="server" style="margin-left:7px;"> </label></td>
                                                </tr>
                                                <tr>
                                                    <td width="159" style="border: 1px solid #000; border-top: none;"><strong>भाई </strong><strong>/ </strong>Brother (s)<strong> </strong></td>
                                                    <td width="105" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblBName" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="71" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblBBirthPlace" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="112" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblBOccupation" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="132" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblBPostalAddress" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="115" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblBHomeAddress" runat="server" style="margin-left:7px;"> </label></td>
                                                </tr>
                                                <tr>
                                                    <td width="159" style="border: 1px solid #000; border-top: none;"><strong>बहनें</strong><strong> / </strong>Sister (s)<strong> </strong></td>
                                                    <td width="105" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblSName" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="71" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblSBirthPlace" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="112" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblSOccupation" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="132" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblSPostalAddress" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="115" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblSHomeAddress" runat="server" style="margin-left:7px;"> </label></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin: 10px 0px;">
                                                <tr>
                                                    <td width="43" valign="top" style="border: 1px solid #000;">5.a)</td>
                                                    <td width="636" colspan="5" valign="top" style="border: 1px solid #000; border-left: none;"><strong>विदेश में पढ़ रहे    पुत्र (पुत्रों) और /या पुत्री (पुत्रियों) से सम्बंधित सूचना दी जाए</strong>
                                                        <br>
                                                        Information to be furnished with regard to son(s) and / or daughter(s) in case they are studying / living in a foreign country.</td>
                                                </tr>
                                                <tr>
                                                    <td width="129" colspan="2" valign="top" align="center" style="border: 1px solid #000; border-top: none;"><strong>नाम / </strong>Name<strong> </strong></td>
                                                    <td width="129" valign="top" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><strong>राष्ट्रीयता (जन्म    से और / या अधिवास से / </strong>Nationality (by birth    and / or by domicile)<strong> </strong></td>
                                                    <td width="129" valign="top" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><strong>जन्म का स्थान </strong><strong>/ </strong>Place of birth<strong> </strong></td>
                                                    <td width="129" valign="top" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><strong>देश का नाम जहा पढ़ रहे / रह रहे हैं पूरा पता / </strong>Country in which studying / living with full address<strong> </strong></td>
                                                    <td width="164" valign="top" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><strong>पिछले कालम में दिए गये देश में जिस तारीख से पढ़ रह रहे हैं / </strong>Date from which studying / living in the country mentioned in previous column<strong> </strong></td>
                                                </tr>
                                                <tr>
                                                    <td width="129" colspan="2" align="center" style="border: 1px solid #000; border-top: none;"><label id="lblForeignChildName1" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="129" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblForeignChildNationality1" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="129" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblForeignChildBirthPlace1" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="129" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblForeignChildCountryStuding1" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="164" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblForeignChildStudingCountryDate1" runat="server" style="margin-left:7px;"> </label></td>
                                                </tr>
                                                  <tr>
                                                    <td width="129" colspan="2" align="center" style="border: 1px solid #000; border-top: none;"><label id="lblForeignChildName2" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="129" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblForeignChildNationality2" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="129" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblForeignChildBirthPlace2" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="129" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblForeignChildCountryStuding2" runat="server" style="margin-left:7px;"> </label></td>
                                                    <td width="164" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblForeignChildStudingCountryDate2" runat="server" style="margin-left:7px;"> </label></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td width="38" valign="top" align="center" style="border: 1px solid #000;">6.</td>
                                                    <td width="26" valign="top" align="center" style="border: 1px solid #000; border-left: none;">(क) </td>
                                                    <td width="365" valign="top" style="border: 1px solid #000; border-left: none;">राष्ट्रीयता
                                                        <br>
                                                        Nationality </td>
                                                    <td width="239" valign="top" style="border: 1px solid #000; border-left: none;"><label id="lblNationality" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>
                                                <tr>
                                                    <td width="38" rowspan="3" valign="top" align="center" style="border: 1px solid #000; border-top: none;">7.</td>
                                                    <td width="26" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">(ख)</td>
                                                    <td width="364" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">जन्म की तारीख (इस्वी संवत् में) 
                                                        <br>
                                                        Date of Birth (in Christian era)</td>
                                                    <td width="240" colspan="2" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblDOB" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>
                                                <tr>
                                                    <td width="26" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">(ग) </td>
                                                    <td width="364" style="border: 1px solid #000; border-top: none; border-left: none;">वर्तमान आयु 
                                                        <br>
                                                        Present Age</td>
                                                    <td width="240" colspan="2" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblPresentAge" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>

                                                <tr>
                                                    <td width="26" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">(घ)</td>
                                                    <td width="364" style="border: 1px solid #000; border-top: none; border-left: none;">मैट्रिक के समय आयु
                                                        <br>
                                                        Age at Matriculation</td>
                                                    <td width="240" colspan="2" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblAgeAtMatriculation" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>

                                                <tr>
                                                    <td width="38" rowspan="6" valign="top" align="center" style="border: 1px solid #000; border-top: none;">8. </td>
                                                    <td width="26" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(क)</td>
                                                    <td width="364" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">जन्म स्थान, जिला और राज्य जिसमें यह स्थित हैं  </br>Place of Birth, District and State in which situated </td>
                                                    <td width="240" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;"><label id="lblPlaceofBirth" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>

                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEdit3" runat="server" OnClick="btnEdit_Click" class="button" Text="Edit" />
                                <a href="#form2" data-toggle="tab" class="button" onclick="Tabclick('link2')"><strong>Previous</strong> </a>
                                <a href="#form4" data-toggle="tab" class="button" onclick="Tabclick('link4')"><strong>Next</strong> </a>

                                <%--  <a href="#form2" data-toggle="tab" class="button" onclick="Tabclick('link2')"><strong>Previous</strong> </a>
                                <asp:Button ID="btn_submit" runat="server" class="button" Text="Submit" OnClick="btn_submit_Click" ValidationGroup="submit" OnClientClick="return confirm('Do you want to submit Attestation Form?');" />--%>

                            </div>
                        </div>

                        <%--Form 4--%>
                        <div class="tab-pane fade" id="form4">
                            <div id="page-4" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td width="38" rowspan="6" valign="top" align="center" style="border: 1px solid #000;"></td>
                                                    <td width="26" align="center" style="border: 1px solid #000; border-left: none;">(क)</td>
                                                    <td width="364" valign="top" style="border: 1px solid #000; border-left: none;">आप किस जिले और राज्य के है  </br> District and State to which you belong</td>
                                                    <td width="240" colspan="2" style="border: 1px solid #000; border-left: none;"><label id="lblDistrictStateToBelong" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>

                                                <tr>
                                                    <td width="26" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">(ख)</td>
                                                    <td width="364" style="border: 1px solid #000; border-top: none; border-left: none;">आप किस जिले और राज्य के है </br>District and State to which you belong</td>
                                                    <td width="240" colspan="2" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblDistrictStateToOriginallyBelong" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin: 10px 0;">
                                                <tr>
                                                    <td width="38" rowspan="6" valign="top" align="center" style="border: 1px solid #000;">9. </td>
                                                    <td width="26" align="center" style="border: 1px solid #000; border-left: none;">(क)</td>
                                                    <td width="364" valign="top" style="border: 1px solid #000; border-left: none;">आपका धर्मं </br> Your religion</td>
                                                    <td width="240" colspan="2" style="border: 1px solid #000; border-left: none;"><label id="lblReligion" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>

                                                <tr>
                                                    <td width="26" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">(ख)</td>
                                                    <td width="364" style="border: 1px solid #000; border-top: none; border-left: none;">क्या आप अनुसूचित जाति/ जनजाति / अन्य पिछड़ी जाति से संबंधित हैं?  उत्तर हां या नहीं के रूप में दें। (यदि हाँ तो प्रासंगिक प्रमाण पत्र संलग्न करें) Are you a member of a Scheduled Caste / Scheduled Tribe / OBC? Answer `Yes or No’ (If yes, attach certificate)</td>
                                                    <td width="240" colspan="2" style="border: 1px solid #000; border-top: none; border-left: none;"><label id="lblIsMemberOfScheduleCaste" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>
                                                <tr>
                                    <td width="26" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">(ग)</td>
                                    <td width="364" style="border: 1px solid #000; border-top: none; border-left: none;">जाति प्रमाण पत्र
                                        <br />
                                        Caste Certificate<span class="star" id="star_caste" runat="server" visible="false">*</span></td>
                                    <td width="240" colspan="2" style="border: 1px solid #000; border-top: none; border-left: none;">                                        
                                        <a id="a_caste" runat="server" visible="false" target="_blank">View Caste Certificate</a>     
                                        <asp:Label ID="lbl_caste" runat="server" Visible="false"></asp:Label>                                   
                                    </td>
                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="2">10.</td>
                                        <td valign="top" align="left">विद्यालयों / महाविद्यालयों में 15 वर्ष की आयु से (अब तक) सभी शिक्षा प्राप्त करने के स्थान को दर्शिते हुए शैक्षिक योग्यता: All Educational qualification showing places of education with years in School and Colleges since 15th year of age (Till date): </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin: 10px 0;">
                                                <tr>
                                                    <td width="216" align="center" style="border: 1px solid #000;">स्कूल / कॉलज का नाम और पूरा पता /  Name of School / College with full address</td>
                                                    <td width="120" align="center" style="border: 1px solid #000; border-left: none;">प्रवेश की तारीख़  Date of Entering</td>
                                                    <td width="78" align="center" style="border: 1px solid #000; border-left: none;">छोड़ने की तारीख़ / Date of Leaving</td>
                                                    <td width="225" align="center" style="border: 1px solid #000; border-left: none;">परीक्षा उत्तीर्ण / सम्मिलित Examination Passed / Appearing</td>
                                                </tr>
                                                <asp:Label ID="lblEduQualificationAttn" runat="server"></asp:Label>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="2">11.</td>
                                        <td valign="top" align="left">(क) क्या आप केंद्रीय सरकार अथवा राज्य सरकार अथवा अर्ध सरकार अथवा अर्ध स्वायत्त निकाय अथवा लोक उपक्रम अथवा निजी प्रतिष्ठान अथवा संस्थान में नियुक्त है अथवा कभी भी नियुक्त हुए? यदि हां नियोजन का तिथि सहित सम्पूर्ण विवरण दें:</br>
          Are you holding or have any time held any appointment under the Central or State Government, Semi-Government or a Quasi-Government body or an autonomous body, or a public undertaking or a private firm or institution? If so give full particulars with dates or employments up-to-dates:
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEdit4" runat="server" OnClick="btnEdit_Click" class="button" Text="Edit" />
                                <a href="#form3" data-toggle="tab" class="button" onclick="Tabclick('link3')"><strong>Previous</strong> </a>
                                <a href="#form5" data-toggle="tab" class="button" onclick="Tabclick('link5')"><strong>Next</strong> </a>
                            </div>
                        </div>

                        <%--form 5--%>
                        <div class="tab-pane fade" id="form5">
                            <div id="page-5" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">

                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin: 7px 0;">
                                                <tr>
                                                    <td width="169" colspan="2" align="center" style="border: 1px solid #000;"><strong>अवधि </strong>Period</td>
                                                    <td width="135" rowspan="2" align="center" style="border: 1px solid #000; border-left: none;"><strong>पद, परलिब्धियाँ तथा रोजगार का स्वरुप</strong><br>
                                                        Post, employment category</td>
                                                    <td width="162" rowspan="2" align="center" style="border: 1px solid #000; border-left: none;"><strong>नियोक्ता     का पूरा नाम व पता</strong><br>
                                                        Name of the Employer &amp; Full Address</td>
                                                    <td width="144" rowspan="2" align="center" style="border: 1px solid #000; border-left: none;"><strong>पहली नौकरी     छोड़ने का कारण</strong><br>
                                                        Reason for leaving</td>
                                                </tr>
                                                <tr>
                                                    <td width="85" valign="top" align="center" style="border: 1px solid #000; border-top: none;"><strong>से </strong>From</td>
                                                    <td width="84" valign="top" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><strong>तक </strong>To</td>
                                                </tr>
                                                <asp:Label ID="lblEmploymentDetailsAttn" runat="server"></asp:Label>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="2">11.</td>
                                        <td valign="top" align="left">क्या पिछली सेवा भारत सरकार / राज्य सरकार / भारत सरकार या किसी राज्य सरकार के स्वामित्व या संचालित किसी उपक्रम, किसी स्वायत्त निकाय, विश्वविद्यालय / स्थानीय निकाय के अधीन थी, और अपना केन्द्रीय सिविल सेवायें (अस्थायी सेवा) नियम, 1965 के नियम 5 के अधीन या किन्ही, इसी प्रकार के नियमों के अधीन एक महीने का नोटिस देकर सेवा छोड़ी थी तो क्या आपके विरूद्ध कोई अनुशासनिक कार्यवाही की गयी या जब आपकी सेवा को समाप्त करने के लिए नोटिस दिया गया था या बाद में आपकी सेवा के वास्तव में समाप्त होने से पहले तक आपने किसी मामले में आपके आचरण के लिए स्पष्टीकरण माँगा गया था?
          If the previous employment was under the Government of India / State Government/ an Undertaking owned or controlled by the Govt. of India or State Government / Autonomous body / University / local body and you had left service on giving a month notice under Rule 5 of the Central Civil Services (Temporary Service) Rules, 1965 or any similar corresponding rules where any disciplinary proceedings framed against you or had you been called upon to explain your conduct in any matter at the time you gave notice of termination of service, or at a subsequent date before your services actually terminated?

                                        </td>
                                    </tr>

                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin: 10px 0;">
                                                <tr>
                                                    <td width="49" rowspan="11" valign="top" style="border: 1px solid #000;">12.</td>
                                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none;">(क)</td>
                                                    <td colspan="2" width="322" valign="top" style="border: 1px solid #000; border-left: none;">क्या आप को कभी गिरफ्तार किया गया है?<br>
                                                        Have you ever been arrested? </td>
                                                    <%--<td width="24" align="center" style="border: 1px solid #000; border-left: none;">: </td>--%>
                                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none;"> <label id="lblArrestedSts" runat="server" style="margin-left:7px;"></label> 
                                                         </td>
                                                </tr>
                                                <tr>
                                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(ख)</td>
                                                    <td colspan="2" width="322" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">क्या आप पर कभी मुकदमा चलाया गया है?<br>
                                                        Have you ever been prosecuted? </td>
                                                    <%--<td width="24" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">: </td>--%>
                                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">  <label id="lblProsecutedSts" runat="server" style="margin-left:7px;"></label>  </td>
                                                </tr>
                                                <tr>
                                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(ग) </td>
                                                    <td colspan="2" width="322" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">क्या आपको कभी नज़रबंद किया गया है?<br>
                                                        Have you ever been kept under detention? </td>
                                                  <%--  <td width="24" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">: </td>--%>
                                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">  <label id="lblDetentionSts" runat="server" style="margin-left:7px;"></label> </td>
                                                </tr>
                                                <tr>
                                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(घ)</td>
                                                    <td colspan="2" width="322" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">क्या आप कभी बंदी बनाए गए है?<br>
                                                        Have you ever been bound down? </td>
                                                   <%-- <td width="24" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">: </td>--%>
                                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">  <label id="lblBoundDownSts" runat="server" style="margin-left:7px;"></label>  </td>
                                                </tr>
                                                <tr>
                                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(ङ)</td>
                                                    <td colspan="2" width="322" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">क्या आप पर किसी विधि न्यायालय द्वारा जुर्माना लगाया गया    है?<br>
                                                        Have you ever been fined by a Court of Law? </td>
                                                  <%--  <td width="24" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">: </td>--%>
                                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">  <label id="lblFinedByCourtSts" runat="server" style="margin-left:7px;"></label>  </td>
                                                </tr>
                                                <tr>
                                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(च)</td>
                                                    <td colspan="2" width="322" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">क्या आपको किसी अपराध के लिए न्यायालय द्वारा दोषी ठहराया    गया है?<br>
                                                        Have you ever been convicted by a Court of    Law for any offence? </td>
                                                   <%-- <td width="24" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">: </td>--%>
                                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">  <label id="lblConvictedCourtOfLawSts" runat="server" style="margin-left:7px;"></label>  </td>
                                                </tr>
                                                <tr>
                                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(छ)</td>
                                                    <td colspan="2" width="322" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">क्या आप कभी किसी परीक्षा के लिए विवर्जित ठहराए गए या    किसी विश्वविद्यालय या किसी शैक्षणिक प्राधिकरण/ संस्था द्वारा प्रतिबंधित किया गया है?<br>
                                                        Have you ever been debarred from any Examination    or rusticated by any University or any other educational authority/    Institution? </td>
                                                <%--    <td width="24" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">: </td>--%>
                                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">  <label id="lblDebarredRusticatedSts" runat="server" style="margin-left:7px;"></label>  </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>

                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEdit5" runat="server" OnClick="btnEdit_Click" class="button" Text="Edit" />
                                <a href="#form4" data-toggle="tab" class="button" onclick="Tabclick('link4')"><strong>Previous</strong> </a>
                                <a href="#form6" data-toggle="tab" class="button" onclick="Tabclick('link6')"><strong>Next</strong> </a>
                            </div>
                        </div>
                        <%--form 6--%>
                        <div class="tab-pane fade" id="form6">
                            <div id="page-6" class="page-align">
                                <table border="0" cellspacing="0" cellpadding="10" width="100%">
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-bottom: 10px;">
                                                <tr>
                                                    <td width="49" rowspan="11" valign="top" style="border: 1px solid #000;">&nbsp;</td>
                                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none;">(ज)</td>
                                                    <td colspan="2" width="322" valign="top" style="border: 1px solid #000; border-left: none;">क्या आपको कभी सेवा आयोग/ कर्मचारी चयन आयोग द्वारा उसकी किसी परीक्षा में बैठने/ चयन के लिए विवर्जित/ अयोग्य ठहराए गया है?
                                                        <br>
                                                        Have you ever been debarred/ disqualified by any Public Service Commission/ Staff selection Commission for any of its    examination/ selection? </td>
                                                   <%-- <td width="24" align="center" style="border: 1px solid #000; border-left: none;">: </td>--%>
                                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none;"> <label id="lblDebarredPublicServiceSts" runat="server" style="margin-left:7px;">  </label> </td>
                                                </tr>

                                                <tr>
                                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(झ)</td>
                                                    <td colspan="2" width="322" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">इस सत्यापन फार्म को भरते समय क्या किसी न्यायालय में    आपके विरुद्ध कोई मामला चल रहा है/ लंबित है?<br>
                                                        Is any case pending against you in any court    of law at the time of filling up this Attestation Form? </td>
                                                 <%--   <td width="24" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">: </td>--%>
                                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">  <label id="lblCasePendingCourtSts" runat="server" style="margin-left:7px;">  </label> </td>
                                                </tr>
                                                <tr>
                                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(ञ)</td>
                                                    <td width="398" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">इस सत्यापन फार्म को भरते समय क्या किसी शैक्षणिक    प्राधिकरण/ संस्था में आपके विरुद्ध कोई मामला चल रहा है?<br>
                                                        Is any case pending against you in any    University/ or any other educational authority/ Institution at the time of    filling up this Attestation Form? </td>
                                                    <td width="24" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">: </td>
                                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">  <label id="lblCasePendingAgainstUniversitySts" runat="server" style="margin-left:7px;">  </label> </td>
                                                </tr>
                                                <tr>
                                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(ट)</td>
                                                    <td colspan="2" width="322" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">क्या सरकार के अधीन/ किसी प्रशिक्षण संस्थान से कार्य    मुक्त/निष्कासित/प्रत्याहत किया गया है?<br>
                                                        Whether discharged/ expelled/ withdrawn from    any training institution under the Government or otherwise </td>
                                                   <%-- <td width="24" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">: </td>--%>
                                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none; border-top: none;"> <label id="lblDischargeTrainingInstitutionSts" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="3">उपरोक्त किसी भी प्रश्न का उत्तर यदि "हाँ" में हो तो मामला गिरफ्तार/ नजरबंद/ जुर्माना/ अपराधी/ कारावास/ सजा आदि के होने और/या इस फार्म को भरते समय न्यायालय/विश्वविद्यालय/ शैक्षिक प्राधिकरण/ संस्था में चल रहे मुकदमे से संबन्धित पूर्ण विवरण दें।
        
      If the answer to any of the above mentioned questions is "YES" give full particulars of the case/ arrest / detention/ fine / conviction / sentence / punishment etc. & or/ nature of the case pending in the Court / University / Educational authority etc. at the time of filling up this form.
                                        </td>
                                    </tr>
                                    <tr>
                    <td colspan="2"><asp:Label TextMode="MultiLine" ID="txtcasedetails" runat="server" style="border: 1px solid #000;" Width="100%"></asp:Label>
                    </td>
                </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-bottom: 10px;">
                                                <tr>
                                                    <td valign="top" align="left" width="80px">टिप्पणी/ Note:</td>
                                                    <td valign="top" align="left">1)</td>
                                                    <td valign="top" align="left">कृपया इसका सत्यापन फॉर्म के ऊपर दी गई 'चेतावनी' को भी देखिए। Please also see the warning at the top of this Attestation Form. </td>
                                                </tr>
                                                <tr>
                                                    <td valign="top" align="left">&nbsp;</td>
                                                    <td valign="top" align="left">2)</td>
                                                    <td valign="top" align="left">यथास्थिति "हाँ" या "नहीं" को काट कर प्रत्येक प्रश्न का उत्तरा अलग-अलग दिया जाना चाहिए। Specific answers to each of the questions should be given by striking out 'Yes' or 'NO' as the case may be.</td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                <tr>
                                                    <td width="317" rowspan="2" valign="top" style="border: 1px solid #000;">13. अपने इलाके के दो जिम्मेदार व्यक्तियों के नाम या ऐसे दो व्यक्तियों के नाम दीजिए जो आपको जानते हों।
                                                        <br>
                                                        Names of two responsible persons of your locality or two references to whom you are know </td>
                                                    <td width="316" valign="top" style="border: 1px solid #000; border-left: none;">1. <label id="lblResponsiblePerson1" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>
                                                <tr>
                                                    <td width="316" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">2. <label id="lblResponsiblePerson2" runat="server" style="margin-left:7px;">  </label></td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td valign="top" align="left" colspan="3">मैं एतत द्वारा प्रमाणित करता/करती हूँ कि उपर्युक्त सभी सूचनाएँ मेरे ज्ञान एवं विश्वास के आधार पर सही एवं पूर्ण है। मुझे इस तरह की किसी भी परिस्थिति की जानकारी नहीं है जो सरकार के अधीन रोजगार की मेरी उपयुक्तता से क्षति पहुँचती है।  I certify that the foregoing information is correct & complete to the best of my knowledge & belief. I am not aware of any circumstances which might impair my fitness or employment under Government. 
                                        </td>
                                    </tr>

                                    <tr>
                                        <td valign="top" align="left" colspan="3">
                                            <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-bottom: 10px;">
                                                <td valign="top" align="left" width="52%">&nbsp;</td>
                                                <td valign="top" align="left" width="48%">

                                                    <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-bottom: 10px;">
                                                 <tr>                                                   
                                                    <td valign="top" align="right">
                                                        <img id="img_signature" runat="server" height="80" width="175"/>
                                                    </td>
                                                </tr>
                                                <tr>                                                    
                                                    <td valign="top" align="right">उम्मीदवार का हस्ताक्षर
                                                                <br>
                                                        Signature of candidate</td>
                                                </tr>
                                                <tr>                                                   
                                                    <td valign="top" align="right" width="80%">दिनांक:Date:
        <strong><label type="" id="lbldate" runat="server" name="" style="border: none;"></label></strong>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td valign="top" align="right" width="100%">स्थान/Place
        <strong><label type="" id="lblplace" runat="server" name="" style="border: none;"></label></strong></td>
                                                </tr>
                                            </table>
                                                </td>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <div class="bottom-button-div">
                                <asp:Button ID="btnEdit6" runat="server" OnClick="btnEdit_Click" class="button" Text="Edit" />
                                <a href="#form5" data-toggle="tab" class="button" onclick="Tabclick('link5')"><strong>Previous</strong> </a>
                                <asp:Button ID="Button1" runat="server" class="button" Text="Submit" OnClick="btn_submit_Click" ValidationGroup="submit" OnClientClick="return confirm('Do you want to submit Attestation Form?');" />
                            </div>
                        </div>

                    </div>
                </div>
            </div>
            <div id="divAttestationSucessmsg" runat="server" visible="false" style="margin: 30px 0px 0px 115px;">
                <asp:Label ID="lblmsg" runat="server" Font-Size="Medium" ForeColor="Green" Font-Bold="true"></asp:Label>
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
    </style>
</asp:Content>
