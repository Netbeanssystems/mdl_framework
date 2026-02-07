<%@ Page Language="C#" AutoEventWireup="true" CodeFile="IdentityCertificate.aspx.cs" Inherits="MDLJobPortal_IdentityCertificate" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>IdentityCertificate</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript">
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
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div style="margin:0% 0% 5% 77%;padding-top: 24px;">
                <div style="padding: 0px 10px">
                    <asp:Button ID="btnDownloadpdf" runat="server" Text="Print Form" OnClientClick="return CallPrint('divIdentityCertificate');" CssClass="button" />
                </div>
            </div>
            <div id="divIdentityCertificateDisplay">
                <div id="divIdentityCertificate">
                    <div id="page-7">
                        <table border="1" cellspacing="0" cellpadding="10" width="100%">
                            <tbody>
                                <tr>
                                    <td valign="top" align="left" colspan="3">
                                        <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                            <tbody>
                                                <tr>
                                                    <td valign="top" align="center"><strong>पहचान प्रमाण पत्र/ IDENTITY CERTIFICATE</strong></td>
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
                                                    <td valign="top" align="center"><strong>प्रमाण पत्र निम्नलिखित में से किसी एक के द्वारा हस्ताक्षरित किए जाने के लिए<br>
                                                        Certificate to be signed by any one of the following</strong></td>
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
                                                    <td valign="top" align="left" width="20px">1.</td>
                                                    <td valign="top" align="left">केंद्रीय या राज्य सरकार के राजपत्रित अधिकारी / Gazetted Officers of Central or State Government.</td>
                                                </tr>
                                                <tr>
                                                    <td valign="top" align="left" width="20px">2.</td>
                                                    <td valign="top" align="left">जिस निर्वाचन क्षेत्र के उम्मीदवार अथवा उसके माता-पिता/ संरक्षक सामन्यत: निवास करते है, वहाँ से संसद सदस्य अथवा राज्य विधान मण्डल के सदस्य / Members of Parliament or State Legislature belonging to the constituency of the candidate or his parent/ guardian/ officer. </td>
                                                </tr>
                                                <tr>
                                                    <td valign="top" align="left" width="20px">3.</td>
                                                    <td valign="top" align="left">सब डिविजनल मैजिस्ट्रेट / अधिकारी; Sub-Divisional Magistrates/ Officer</td>
                                                </tr>
                                                <tr>
                                                    <td valign="top" align="left" width="20px">4.</td>
                                                    <td valign="top" align="left">4.  तहसीलदार अथवा नयाब/ उप तहसीलदार, जो कि मैजिस्ट्रेट की शक्तियाँ प्रयोग करने हेतु प्राधिकृत है/ Tehsildars or Naib/ Deputy Tehsildars authorized to exercise magisterial powers.</td>
                                                </tr>
                                                <tr>
                                                    <td valign="top" align="left" width="20px">5.</td>
                                                    <td valign="top" align="left">उस मान्यता प्राप्त विद्यालय/ महाविद्यालय/ संस्थान के प्रधानाचार्य/ मुख्य अध्यापक, जहां से उम्मीदवार ने अंत में शिक्षा प्राप्त की है। Principal/Head-Master of the recognized School/College/Institution where the candidate studied last.</td>
                                                </tr>
                                                <tr>
                                                    <td valign="top" align="left" width="20px">6.</td>
                                                    <td valign="top" align="left">ब्लॉक विकास अधिकारी / Block Development Officer</td>
                                                </tr>
                                                <tr>
                                                    <td valign="top" align="left" width="20px">7.</td>
                                                    <td valign="top" align="left">पंचायत निरीक्षक / Panchayat Inspector</td>
                                                </tr>
                                            </tbody>
                                        </table>
                                    </td>
                                </tr>
                                <tr>

                                    <td valign="top" align="left" colspan="3">प्रमाणित किया जाता है कि श्री/ श्रीमती/ कुमारी
    <label>............................................................................................</label>
                                        पुत्र/पुत्री श्री
    <label>.................................................................................</label>
                                        को पिछले
    <label>......... </label>
                                        वर्षों
    <label>.......... </label>
                                        महीनों से जानता हूँ और जहां तक मुझे पता है और विश्वास है कि उसने जो ब्योरा दिए हैं वह सही हैं।<br>
                                        Certified that I have known Shri/ Smt. /Kum
      <label>
          ....................................................Son/ Daughter of Shri ..................................................................For last .......... years .............months &amp; that to the best of my knowledge &amp; belief the particulars furnished by him/ her are correct.
      </label>
                                    </td>

                                </tr>

                                <tr>
                                    <td valign="top" align="left" colspan="3">
                                        <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-bottom: 10px;">
                                            <tbody>
                                                <tr>
                                                    <td valign="top" align="left" width="35%">
                                                        <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                                            <tbody>
                                                                <tr>
                                                                    <td valign="top" align="left" colspan="3" width="100%">दिनांक:<br>
                                                                        Date:
                      <label type="" name="" style="border: none;">22/09/1988</label></td>
                                                                </tr>
                                                                <tr>
                                                                    <td valign="top" align="left" colspan="3" width="100%">स्थान:<br>
                                                                        Place:
                      <label type="" name="" style="border: none;">Pune</label></td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </td>
                                                    <td valign="top" align="left" width="65%">
                                                        <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-bottom: 10px;">
                                                            <tbody>
                                                                <tr>
                                                                    <td valign="top" align="left" colspan="3">हस्ताक्षर/ Signature
                        <label type="" name="" style="border: none;">-----------</label></td>
                                                                </tr>
                                                                <tr>
                                                                    <td valign="top" align="left" colspan="3" width="80%">पदनाम या पदवी और मुहर
                                                                        <br>
                                                                        Designation or Status &amp; Seal
                        <label type="" name="" style="border: none;">-----------</label></td>
                                                                </tr>
                                                                <tr>
                                                                    <td valign="top" align="left" colspan="3" width="100%">पता Address
                        <label type="" name="" style="border: none;">------------------------</label></td>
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
                                        <table border="0" cellspacing="0" cellpadding="0" width="100%">
                                            <tbody>
                                                <tr>
                                                    <td valign="top" align="center"><strong>कार्यालय द्वारा भरा जाने के लिए  /  TO BE FILLED BY THE OFFICE</strong></td>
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
                                                    <td valign="top" align="left" width="20px">1.</td>
                                                    <td valign="top" align="left">नियुक्ति प्राधिकरण का नाम, पदनाम तथा पूरा पता
                                                        <br>
                                                        Name, Designation &amp; Full Address of the appointing authority<br>
                                                        अध्यक्ष एवं प्रबंध निदेशक Chairman &amp; Managing Director<br>
                                                        माझगांव डॉक शिपबिल्डर्स लिमिटेड Mazagon Dock Shipbuilders Limited<br>
                                                        डॉकयार्ड रोड, माझगांव  Dockyard Road, Mazagon<br>
                                                        मुंबई  Mumbai 400010
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td valign="top" align="left" width="20px">2.</td>
                                                    <td valign="top" align="left">पद जिसके लिए उम्मीदवार के संबंध में विचार किया जा रहा है Post for which the candidate is being considered
            <label style="display: block;">---------------------------------------------------------------------------------</label>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td valign="top" align="left" width="20px">3.</td>
                                                    <td valign="top" align="left">पी.सं. P.No.
                                                        <label>-------------------------------------</label></td>
                                                </tr>

                                            </tbody>
                                        </table>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>
        <style>
            div#page-7 {
    margin: -2% 15% 10% 15%;
}
              td {
            padding: 5px 14px;
            border: 0px solid #000000;
            font-size: 13px;
        }
        </style>
    </form>
</body>
    
</html>
 
