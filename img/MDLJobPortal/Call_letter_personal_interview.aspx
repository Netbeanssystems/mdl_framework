<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="true" CodeFile="Call_letter_personal_interview.aspx.cs" EnableEventValidation="false"
    Inherits="Call_letter_personal_interview" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Personal Interview Call Letter :: Mazagon Dock Shipbuilders Limited</title> 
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
    <script type="text/javascript">
        $(document).ready(function () {
            window.print();
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div id="printDiv">
            <meta http-equiv="Content-Type" content="text/html; charset=utf-8">
                <table style="font-family: Arial,sans-serif; text-align: center; border: 1px solid #eeeeee" align="center" width="600" cellspacing="0" cellpadding="0" border="0">
                    <tbody>
                        <tr>
                            <td colspan="2" style="font-family: Tahoma,Helvetica,sans-serif; color: #000; text-align: center; line-height: 14px; background: #fff">
                                <img src="images/logo_123.jpg" alt="MAZAGON DOCK SHIPBUILDERS LIMITED" /></td>
                        </tr>
                        <tr>
                            <td colspan="2" style="font-family: Tahoma,Helvetica,sans-serif; color: #000; text-align: center; line-height: 14px; background: #fff"><strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड</strong></td>
                        </tr>
                        <tr>
                            <td colspan="2" style="font-family: Tahoma,Helvetica,sans-serif; color: #000; text-align: center; line-height: 14px; background: #fff"><strong>साक्षात्कार बुलावा पत्र Interview Call Letter</strong></td>
                        </tr>
                        <tr>
                            <td colspan="2" style="font-family: Tahoma,Helvetica,sans-serif; color: #000; line-height: 14px; padding: 20px 25px; background: #fff" align="left">प्रति To, <div style="float:right">Date :<asp:Label ID="lbl_PI_Call_Letter_Issue_Date" runat="server"></asp:Label></div><br />
                                <br />
                                <asp:Label ID="lbl_CandidateName" runat="server"></asp:Label><br />
                                <br />
                                प्रिय उम्मीदवार Dear Candidate,        
                            <br />
                                <br />
                                <div style="text-align: center; display: block;">
                                    <p>
                                        विषय : 
                                        <asp:Label ID="lbl_Job_title_Hindi1" runat="server"></asp:Label>&nbsp; पद के लिए साक्षात्कार
                                   <br />
                                        Sub: - Interview for
                                        <asp:Label ID="lbl_Job_title1" runat="server"></asp:Label>
                                    </p>
                                    <br />
                                    <p>
                                        संदर्भ: विज्ञापन क्र. 
                                        <asp:Label ID="lbl_Advertisement_no1" runat="server"></asp:Label>
                                    <br />
                                        Ref: - Advertisement No.<asp:Label ID="lbl_Advertisement_no2" runat="server"></asp:Label>
                                    </p>
                                </div>
                                <div style="text-align: center; display: block;">&nbsp;</div>
                                <p>
                                    <asp:Label ID="lbl_Job_title_Hindi2" runat="server"></asp:Label>
                                    &nbsp;&nbsp;पद के लिए हमारे विज्ञापन के प्रत्युत्तर देने के लिए धन्यवाद तथा नीचे लिखे हुए के अनुसार आप को व्यक्तिगत साक्षात्कार के लिए आमंत्रित करते हैं।
                                </p>
                                <p>
                                    We thank you for responding to our advertisement under reference for the post of
                                    <asp:Label ID="lbl_Job_title2" runat="server"></asp:Label>
                                    and invite you to appear for a personal interview as under:-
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
                                            <td>नौकरी पंजीकरण संख्या / Job Registration Number
                                            </td>
                                            <td>
                                                <asp:Label ID="lbl_Job_reg_No" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr style="border-top: 1px solid #ccc;">
                                            <td>साक्षात्कार की तारीख / Date of Interview
                                            </td>
                                            <td>
                                                <asp:Label ID="lbl_PI_date1" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr style="border-top: 1px solid #ccc;">
                                            <td>रिपोर्ट करने का समय / Reporting Time
                                            </td>
                                            <td>
                                                <asp:Label ID="lbl_PI_time1" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td colspan="2"> स्थान/Venue :&nbsp;
                                                <asp:Label ID="lbl_PI_venueAddress1" runat="server"></asp:Label><br />
                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
                                                <asp:Label ID="lbl_PI_venueAddress2" runat="server"></asp:Label><br />
                                                  &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; 
                                                   <asp:Label ID="lbl_PI_venueAddress3" runat="server"></asp:Label> 
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                                <p style="text-align: justify;">एमडीएल हार्बर लाइन पर डॉकयार्ड रोड रेल्वे स्टेशन से पैदल दूरी पर है | &nbsp;[छत्रपति शिवाजी महाराज टर्मिनस (छ शि म ट ) रेल्वे स्टेशन से तिसरा स्टेशन]<br />
                               MDL is at a walking distance from Dockyard Road Railway Station [3rd Station from Chhatrapati Shivaji Maharaj Terminus (CSMT) Railway Station] on Harbour railway line.</p>
                               <p style="text-align: justify;">
                                    व्यक्तिगत साक्षात्कार के लिए सुचना आपके MDL ऑनलाइन एप्लीकेशन सिस्टम में लॉग इन कर डाउनलोड करनी होगी. आप से अनुरोध है की उसे ध्यान से पढ़िए |
                                <br />
                                    Instructions for Personal Interview is required to be downloaded from logging to your MDL Online Application 
System Account. You are requested to read these instructions carefully.
                                </p>
                            </td>
                        </tr>
                        <tr>
                            <td style="border: 0; font-family: Arial,Helvetica,sans-serif" align="center" bgcolor="#fff">&nbsp;</td>
                            <td style="border: 0; font-family: Arial,Helvetica,sans-serif" align="right" bgcolor="#fff">अपर महाप्रबंधक (मा.सं.-समवाय)<br />
                               Addl. General Manager (HR-Corporate)</td>
                        </tr>
                    </tbody>
                </table>
            </meta>
        </div>
    </form>
</body>
</html>
