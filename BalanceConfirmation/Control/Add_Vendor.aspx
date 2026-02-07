<%@ Page Title="" Language="C#" MasterPageFile="~/BalanceConfirmation/Control/Admin.master" AutoEventWireup="true" CodeFile="Add_Vendor.aspx.cs" Inherits="BalanceConfirmation_Control_Add_Vendor" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" src="../../js/Validation/Validation.js"></script>

        <script language="JavaScript" type="text/javascript" src="../../js/sha512.min.js">  </script>
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].ContentPlaceHolder1_txtPanNumber.value);
            var hash = sha512(seed + pswd);

           // document.forms[0].ContentPlaceHolder1_txt_old_pass.value = '';
            document.forms[0].ContentPlaceHolder1_txtPanNumber.value = 'AAAAA0000A';
            document.forms[0].ContentPlaceHolder1_HDOldPassword.value = pswd;
           
            return true;
        }
    </script>


     <cc1:ToolkitScriptManager ID="scriptmanager1" runat="server"></cc1:ToolkitScriptManager>
    <div class="title-grid">
        <asp:Label ID="lbl_pagename" runat="server">Add Vendor</asp:Label> 
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div style="float:right">
        <a href="Dashboard.aspx" class="button" style="float: right">Back</a>
    </div>
    <br />
    <br />
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading"> <asp:Label ID="lbl_pagename1" runat="server">Add Vendor</asp:Label> </h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top" width="30%">
                        <strong>Vendor Code: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txtVendorCode" runat="server" onkeypress="validateKeypressAllNumber();" MaxLength="20" Width="70%" autocomplete="off"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_txtVendorCode" ControlToValidate="txtVendorCode" ValidationGroup="submit" runat="server" ErrorMessage="Enter Vendor Code"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Vendor Name: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_VendorName" runat="server" MaxLength="50" onkeypress="validateKeypressAllSymbol();" Width="70%" autocomplete="off"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_txt_VendorName" ControlToValidate="txt_VendorName" ValidationGroup="submit" runat="server" ErrorMessage="Enter Vendor Name"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%">
                        <strong>Password: <span class="star">*</span></strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txtPanNumber" onkeyup="ValidateInput(this);" TextMode="Password" MaxLength="10" runat="server" Width="70%" autocomplete="off"></asp:TextBox>
                         <asp:HiddenField ID="HDOldPassword" runat="server" />
                        <asp:RequiredFieldValidator ID="rfv_txtPanNumber" ControlToValidate="txtPanNumber" ValidationGroup="submit" runat="server" Display="Dynamic" ErrorMessage="Enter Password"></asp:RequiredFieldValidator>
                         <asp:RegularExpressionValidator ID="rev_txtPanNumber" runat="server" ValidationGroup="submit" ControlToValidate="txtPanNumber" Display="Dynamic" ErrorMessage="Invalid Password" ValidationExpression="[A-Z]{5}\d{4}[A-Z]{1}"></asp:RegularExpressionValidator>  
                    </td>
                </tr>
                  <tr>
                    <td valign="top" width="30%">
                        <strong>MDL Vendor Email ID <span class="star">*</span>:</strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Mdl_VendorEmailID" runat="server" MaxLength="64" Width="70%" autocomplete="off"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfv_txt_Mdl_VendorEmailID" Display="Dynamic" ControlToValidate="txt_Mdl_VendorEmailID" ValidationGroup="submit" runat="server" ErrorMessage="Enter MDL Vendor Email ID"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="rev_txt_Mdl_VendorEmailID" runat="server" ControlToValidate="txt_Mdl_VendorEmailID" ValidationGroup="submit" ErrorMessage="Please Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                    </td>
                </tr>
                  <tr>
                    <td valign="top" width="30%">
                        <strong>Vendor Email ID:</strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txtEmailID" runat="server" Width="70%" MaxLength="64" autocomplete="off"></asp:TextBox>
                        <%--<asp:RequiredFieldValidator ID="rfv_txtEmailID" Display="Dynamic"    ControlToValidate="txtEmailID" ValidationGroup="submit" runat="server" ErrorMessage="Enter Vendor Email ID"></asp:RequiredFieldValidator>--%>
                        <asp:RegularExpressionValidator ID="rev_txtEmailID" runat="server" ControlToValidate="txtEmailID" ValidationGroup="submit" ErrorMessage="Please Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                    </td>
                </tr>
                  <tr>
                    <td valign="top" width="30%">
                        <strong>Mobile Number:</strong>
                    </td>
                    <td width="70%">
                        <asp:TextBox ID="txt_Mobile_no" runat="server" MaxLength="10" Width="70%" autocomplete="off"></asp:TextBox>
                        <%--<asp:RequiredFieldValidator ID="rfv_txt_Mobile_no" Display="Dynamic" ControlToValidate="txt_Mobile_no" ValidationGroup="submit" runat="server" ErrorMessage="Enter Mobile Number"></asp:RequiredFieldValidator>--%>
                        <asp:RegularExpressionValidator ID="rev_txt_Mobile_no" runat="server" ControlToValidate="txt_Mobile_no" ErrorMessage="Enter valid Mobile Number" ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
                         <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers" TargetControlID="txt_Mobile_no" />
                    </td>
                </tr>
                <tr>
                    <td valign="top" width="30%"></td>
                    <td width="70%">
                        <asp:Button ID="btnSubmit" runat="server" CssClass="button" ValidationGroup="submit" OnClientClick="return sha512auth();" Text="Submit" OnClick="btnSubmit_Click" />
                    </td>
                </tr>
            </table>
        </div>
    </div>

    <script type="text/javascript">  function ValidateInput(obj) {
      if (obj.value != "") {
          obj.value = obj.value.toUpperCase();
      }
  }
    </script>
</asp:Content>


