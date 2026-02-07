<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/notificationMaster.master" AutoEventWireup="true" CodeFile="PayNow.aspx.cs" Inherits="MDLJobPortal_PayNow" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        var message = "";
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if
            (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers) { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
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
            <div class="title-grid" id="details_job" runat="server">Pay Now</div>
            <div>
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
            </div>
            <div id="divSuccess" runat="server" visible="true">
                <div class="notes">
                    <p>
                        आपने 
                        <asp:Label ID="lbl_JobTitleHindi" runat="server"></asp:Label>
                        के पद के लिए आवेदन किया है। /  You have applied for the post of
                        <asp:Label ID="lbl_JobTitle" runat="server"></asp:Label>.
                    </p>
                    <br />
                    <p>
                      Rs.  <asp:Label ID="lbl_Amount2" runat="server"> </asp:Label>
                        शुल्क को पूरा करने के लिए "भुगतान करें" बटन पर क्लिक करें। / To complete the processing fees
                      Rs. <asp:Label ID="lbl_Amount" runat="server"></asp:Label> click on "Pay Now" button.
                    </p>
                    <br />
                    <p runat="server" visible="false">
                        भुगतान का प्रकार / Payment Mode :
                  
                    <asp:RadioButtonList ID="rbtnPaymentMode" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="rbtnPaymentMode_SelectedIndexChanged" AutoPostBack="true">
                        <asp:ListItem Value="Offline">ऑफलाइन / Offline</asp:ListItem>
                        <asp:ListItem Value="Online">ऑनलाइन / Online</asp:ListItem>
                    </asp:RadioButtonList>
                          </p>

                </div>
            </div>
            <div id="divOffline" runat="server" visible="false">
                <div class="notes">

                    <p>
                        ऑफ़लाइन भुगतान मोड के लिए,<a id="href_downloadchallan1" target="_blank" runat="server"> यहां क्लिक करके</a> एसबीआई चालान डाउनलोड करें। /
                    For Offline Payment Mode , Download SBI Challan by <a id="href_downloadchallan" target="_blank" runat="server">clicking here.</a>
                    </p>
                </div>
            </div>
            <div id="divOnline" runat="server" visible="false">
                <div class="notes">
                    <strong>ऑनलाइन प्रकार / Online Mode :</strong>
                    <div class="table-responsive">
                        <table width="830" border="0" align="center" cellpadding="5" cellspacing="0" bordercolor="#999999"
                            style="font-family: Verdana, Geneva, sans-serif; font-size: 12px;">
                            <tr>
                                <td><strong>पद का नाम / Job Name :</strong></td>
                                <td>
                                    <asp:Label ID="lbl_JobTitleHindi1" runat="server"></asp:Label>
                                    /
                                    <asp:Label ID="lbl_JobTitle1" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td><strong>शुल्क / Amount :</strong></td>
                                <td>
                                  Rs.  <asp:Label ID="lbl_Amount1" runat="server"></asp:Label></td>
                            </tr>
                            </table>
                         <table  border="0" align="center" bordercolor="#999999"
                            style="font-family: Verdana, Geneva, sans-serif; font-size: 12px;"  >
                            <tr style="Text-align: justify;">
                                 <td>   <asp:CheckBox ID="chktransaction" runat="server" value="check" /><strong>After successful payment you have to enter the transaction reference number and date on below boxes and submit to complete the process. else your application will not be considered for further processes.</strong></td>
                                </tr>
                            <tr>
                                <td></td>
                                <td>
                                    <asp:Button ID="btn_pay_Now" runat="server" OnClick="btn_pay_Now_Click" Text="भुगतान करें / Pay Now" class="button"></asp:Button></td>
                            </tr>
                        </table>
                    </div>
                </div>

                <asp:HiddenField ID="hf_Job_reg_No" runat="server" />
                <asp:HiddenField ID="hf_primary_email" runat="server" />
                <asp:HiddenField ID="hf_mobile_no" runat="server" />
            </div>
             <div >
                <div class="notes">
                      <div class="table-responsive">
                        <table  border="0" align="center"   bordercolor="#999999"
                            style="font-family: Verdana, Geneva, sans-serif; font-size: 12px;">
                            <tr>
                                <td>
                                    Transaction Number
                                </td>
                                <td>
                                      <asp:TextBox ID="txttransactionnumber" runat="server" ></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txttransactionnumber"
                                ValidationExpression="[A-Za-z0-9]+$" ErrorMessage="*Allow Only Valid characters: Alphabets and space." Display="Dynamic" />
                     
                                </td>
                                </tr>
                            <tr>
                                <td>
                                    Transaction Date
                                </td>
                                <td>
                            <asp:TextBox ID="txttransactiondate" runat="server" placeHolder="DD/MM/YYYY" ></asp:TextBox>
                   <%--         <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Enter transaction date" ControlToValidate="txttransactiondate" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txttransactiondate"
                                ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                Display="Dynamic"></asp:RegularExpressionValidator>--%>
                       
                                </td>
                                </tr>
                            <tr>
                                <td>
                                   <asp:Button ID="btnsubmit" runat="server" onclick="btnsubmit_Click" Text="Submit"  class="button"></asp:Button>
                                </td>
                               
                            </tr>
                            </table>
                </div>
                </div>
            </div>
        </div>
    </div>
     <script>


		 function validateForm() {
			 document.forms[0].target = "_blank";

			 var chkcheck = $("#ctl00_ContentPlaceHolder1_chkcheck");
			 if (!$(chkcheck).is(':checked')) {
				 alert('You must agree to the terms first.');
				 return false;
			 }
			 else {

			 }
			 var chkcheck1 = $("#ctl00_ContentPlaceHolder1_chktransaction");
			 if (!$(chkcheck1).is(':checked')) {
				 alert('You must agree for the transaction terms.');
				 return false;
			 }
			 else {

			 }

		 };

	 </script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.6.0/jquery.min.js"></script>
</asp:Content>


