<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LC.aspx.cs" Inherits="OnlinePortal_Control_LC" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
      <title>Mazagon Dock Shipbuilders Limited :: Life Certificate</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript" src="../js/jquery.tools.min.js"></script>
      <script type="text/javascript">
        $(document).ready(function () {
            window.print();
        });
    </script>

    <style>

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

        @media print {
  @page { margin: 0; }
  body { margin: 1.6cm; }
}


        .watermark { 
    display: block;
    z-index: 99999;
    width: 90%;
    position: absolute;
    text-align: center !important;
    padding: 350px 0px 0px 45px;
}

    .watermark img {
        opacity: 0.2;
        filter: alpha(opacity=15);
    }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div id="printDiv">
        <meta http-equiv="Content-Type" content="text/html; charset=utf-8">
            <table style="font-family: Arial,sans-serif; text-align: center; border: 1px solid #eeeeee" align="center" width="600" cellspacing="0" cellpadding="0" border="0">
                <tbody>
                    <tr>
                        <%--<td colspan="2" style="font-family: Tahoma,Helvetica,sans-serif; color: #000; text-align: center; line-height: 14px; background: #fff">
                            <img src="../images/logo_123.jpg" alt="MAZAGON DOCK SHIPBUILDERS LIMITED" /></td>--%>
                            <td colspan="2" style="font-family: Tahoma,Helvetica,sans-serif; color: #000; text-align: center; line-height: 14px; background: #fff"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड</strong></td>
                    </tr>
                    <tr>
                        <td> <div style="float: left">Ticket No :- <asp:Label ID="lblTicketNo" runat="server"></asp:Label></div></td>
                        <td> <div style="margin-left:25px;">Date :- <asp:Label ID="lblDate" runat="server"></asp:Label></div></td>
                    </tr>
                    <tr>
                        <td colspan="2" style="font-family: Tahoma,Helvetica,sans-serif; color: #000; line-height: 14px; padding: 20px 25px; background: #fff" align="left">
                            <br />
                            <div style="text-align:center"><strong>जीवित प्रमाण पत्र / LIFE CERTIFICATE</strong></div>
                            <br />
                            <p>
                                दिनांक 28/02/2007 के अ/29/2007 के प्रशासनिक निर्देश के अंतर्गत एमडीएल से सेवा निवृत्ती पश्चात चिकित्सा योजना 2007 के अंतर्गत लाभ प्राप्तकर्ता द्वारा प्रतिवर्ष 31 दिसंबर के पहले प्रस्तुत करना आवश्यक है।)
                            </p>
                            <p>
                                (To be submitted before 31st December of every year by the Claimant of benefits under the MDL Post
                                Retirement Medical Scheme 2007 under administrative instruction No.CH/29/2007 dated 28/02/2007).
                            </p>
                            <style type="text/css">
                                .table td, .table th {
                                    border: 1px solid #ccc;
                                    padding: 1px;
                                }
                            </style>
                            <table class="table" style="border: 1px solid #ccc; border-collapse: collapse;">
                                <tbody>
                                    <tr style="border-top: 1px solid #ccc;">
                                        <td width="25%">भूतपूर्व  कर्मचारी नाम/ / Name of the Ex-Employee
                                        </td>
                                        <td width="75%" colspan="3">श्री / श्रीमती / Shri/Smt.
                                            <asp:Label ID="lblEmployeeName" runat="server"></asp:Label></td>
                                    </tr>

                                    <tr style="border-top: 1px solid #ccc;">
                                        <td width="20%">पूर्व पदनाम:/ / Ex-Designation:
                                        </td>
                                        <td  width="30%"></td>
                                        <td  width="20%">पूर्व पी. सं/ टी. सं / Ex. P. No./T. No.</td>
                                        <td  width="30%"><asp:Label ID="lblEmployeeCode" runat="server"></asp:Label></td>
                                    </tr>

                                    <tr>
                                        <td width="25%">पता एवम संपर्क दूरभाषा / मोबाईल सं / Address & Contact Tel No./ Mobile No.
                                        </td>
                                        <td colspan="3" width="75%">  <asp:Label ID="lblAddress" runat="server"></asp:Label><br />  <asp:Label ID="lblMobileNumber" runat="server"></asp:Label> 
                                          
                                           

                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                           <%-- <div class='watermark'><img src="../images/logo_123.jpg" width='150px' height='150px'/></div>--%>
                            <table>
                                <tr>
                                     
                                    <td width="60%">
                                        <p style="font-size: 12px; margin: 0; color: #000000">
                                            भूतपूर्व  कर्मचारी के हस्ताक्षर / अंगुठे का निशान :
                                            <br />
                                            <strong>Signature/ Thumb impression of Ex. Employee:</strong><br />&nbsp; __________________
                                        </p>
                                    </td>

                                     <td width="40%">
                                        <p style="font-size: 12px; margin: 0; color: #000000">
                                            <strong> पती / पत्नी का हस्ताक्षर /  अंगुठे का निशान :</strong> <br />&nbsp;  __________________
                                        </p>
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;</td>
                                </tr>
                                <tr>
                                    <td>&nbsp;</td>
                                </tr>
                                <tr>
                                    <td colspan="4">Signature/ Thumb impression of spouse 
                                          निवृत्ती प्रमाणित किया जाता है कि श्री/श्रीमती ______________________________ और श्री/श्रीमती कि ______________________________ पती/पत्नी जीवित है 
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;</td>
                                </tr>
                                <tr>
                                    <td colspan="4">This is to certify that Shri/Smt.________________________________________________ and Shri/Smt.
                                        _________________________________ spouse of Shri/Smt.__________________________________ is alive.
                                    </td>
                                </tr>

                                <tr>
                                    <td>&nbsp;</td>
                                </tr>
                                <tr>
                                    <td colspan="4">यह प्रमाण पत्र कंपनी की सेवा निवृत्ती पश्चात चिकित्सा योजना के अंतर्गत कर्मचारी के पती/पत्नी का पोस्ट मेडिकल बेनिफिट पॉलिसी हेतू किया जाता है | 
                                        This certificate is issued for renewal of post medical benefits policy of employee and his/her spouse
                                         under company’s post Retirement Medical Scheme.
                                    </td>
                                </tr>

                                 <tr>
                                    <td>&nbsp;</td>
                                </tr>
                                <tr>
                                    <td width="40%">दिनांक / Date :- ______________
                                    </td>
                                    <td width="60%">हस्ताक्षरकर्ता प्राधिकारी/Signing authority ____________</td>

                                </tr>
                                <tr>
                                    <td>&nbsp;</td>
                                </tr>
                                 <tr>
                                    <td>&nbsp;</td>
                                </tr>
                                <tr>
                                    <td colspan="4">स्थान /Place:- _________________ (जैसा की नीचे उल्लिखीत है/As mentioned below)</td>
                                </tr>
                                <tr>
                                    <td>&nbsp;</td>
                                </tr>
                            </table>



                            <p style="text-align: justify;">
                                नोट: १ जीवन प्रमाण पत्र प्रतिवर्ष ३१ दिसंबर तक या पहले मेसर्स माझगांव डॉक शिपबिल्डर्स लिमिटेड ज.नि. (मा.स. एवम क.स. विभाग, चिकित्सा एकक, डॉकयार्ड रोड , मुंबई - 400 010 मैं पहुच जन चाहिए, अन्यथा बीमा कंपनी को बीमा प्रीमियम का भुगतान नही किया जायेगा और आज किसी और आगे किसी भी कार्यवाई पर विचार नही किया जाएगा|)    
                                <br />
                                N.B 1. Life certificate must reach to M/s Mazagon Dock Shipbuilders Limited (HR&ER) department, medical Cell, Dockyard Road, and Mumbai-400010 on or 
                                before 31st December of every year, otherwise Insurance premium will not be paid to the insurance Company and no further correspondence will be entertained.
                            </p>
                            <p style="text-align: justify;">
                                जीवन प्रमाण पत्र को प्रमाणित करने के लिए निम्न प्राधिकारी है
                                <br />
                                Authorities for certification of life Certificate are as under-
                            </p>

                            <p style="text-align: justify;">
                                अ) बँक का शाखा प्रबंधक /Branch manager of Bank  <br />
                                आ) स्कूल का हेड मास्टर / School Head Master  <br />
                                इ) पोस्ट  मास्टर / Post Master  <br />
                                ई) स्थानिक विधायक / संसद का सदस्य /Local MLA/MP  <br />
                                उ) राजपत्रित अधिकारी /Gazetted officer  <br />
                                ऊ) ग्राम पंचायत का सरपंच /Sarpanch of village panchayat.  <br />
                            </p>

                        </td>
                    </tr>
                    <%--<tr>
                        <td style="border: 0; font-family: Arial,Helvetica,sans-serif" align="center" bgcolor="#fff">&nbsp;</td>
                        <td style="border: 0; font-family: Arial,Helvetica,sans-serif" align="right" bgcolor="#fff">मुख्य प्रबंधक (मा.सं.)<br />
                            Chief Manager (HR)</td>
                    </tr>--%>
                </tbody>
            </table>
        </meta>
    </div>
    </form>
</body>
</html>
