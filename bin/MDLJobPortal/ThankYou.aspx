<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="ThankYou.aspx.cs" Inherits="MDLJobPortal2016_ThankYou" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
    <style>
        .notes {
            font-size: 15px;
        }
    </style>
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid" id="details_job" runat="server">Jobs</div>
            <div>
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
            </div>
            <div id="divSuccess" runat="server" visible="false">

                <div class="notes">
                    <p>
                        <asp:Label ID="lbl_Job_titleHindi1" runat="server"></asp:Label>
                        पद के लिए आवेदन पत्र जमा करने के लिए धन्यवाद । /
                  Thank you for submitting application form for
                      <asp:Label ID="lbl_Job_title1" runat="server"></asp:Label>.
                    </p>
                    <br />
                   <%-- <p>प्रक्रिया शुल्क के भुगतान के लिए <a id="href_downloadchallan1" target="_blank" runat="server">यहां क्लिक करके </a>एसबीआई चलान डाउनलोड करें। अथवा ऑनलाइन मोड के लिए यहां <a id="href_PayNow1" runat="server">क्लिक करें।</a> / </p>
                    <p>--%>
                    <a id="href_downloadchallan1" target="_blank" runat="server" visible="false">यहां क्लिक करके </a>
                     <p>प्रक्रिया शुल्क के भुगतान के लिए लिए यहां <a id="href_PayNow1" runat="server">क्लिक करें।</a> / </p>
                   <%-- <p>
                        For payment of Processing Fees download SBI Challan by <a id="href_downloadchallan" target="_blank" runat="server">clicking here.</a> OR For Online Mode  <a id="href_PayNow" runat="server">click here.</a>
                    </p>--%>
                     <a id="href_downloadchallan" target="_blank" runat="server" visible="false">clicking here.</a> 
                     <p>
                        For payment of Processing Fees <a id="href_PayNow" runat="server">click here.</a>
                    </p>
                    <br />
                    <p>'एप्लिकेशन सबमिशन स्टेटस' कॉलम के अंतर्गत "होम" पेज पर आपके आवेदन की स्थिति देखी जा सकती है। /</p>
                    <p>Status of your application can be seen on the “Home” page under 'Application Submission Status' column.</p>
                </div>
            </div>

            <div id="divSuccessPH" runat="server" visible="false">
                <div class="notes">
                     <p>  <asp:Label ID="lbl_Job_titleHindi" runat="server"></asp:Label>
                        पद के लिए आवेदन पत्र जमा करने के लिए धन्यवाद । / Thank you for submitting application form for
                        <asp:Label ID="lbl_Job_title" runat="server"></asp:Label>.
                         </p>
                        <br />
                    <p>'एप्लिकेशन सबमिशन स्टेटस' कॉलम के अंतर्गत "होम" पेज पर आपके आवेदन की स्थिति देखी जा सकती है। /</p>
                    <p>Status of your application can be seen on the “Home” page under 'Application Submission Status' column.</p>
                </div>
            </div>
            <div id="div_PaymentSuccess" runat="server" visible="false">
                <div class="notes">
                    <p> <asp:Label ID="lbl_Job_titleHindi2" runat="server"></asp:Label> पद के लिए एसबीआई चलान अपलोड करने के लिए धन्यवाद | /  Thank you for uploading SBI Challan for post
                        <asp:Label ID="lbl_Job_title2" runat="server"></asp:Label>.</p>
                        <br />
                       <p>'एप्लिकेशन सबमिशन स्टेटस' कॉलम के अंतर्गत "होम" पेज पर आपके आवेदन की स्थिति देखी जा सकती है। /</p>
                    <p>Status of your application can be seen on the “Home” page under 'Application Submission Status' column.</p>
                    
                </div>
            </div>
        </div>

    </div>
</asp:Content>

