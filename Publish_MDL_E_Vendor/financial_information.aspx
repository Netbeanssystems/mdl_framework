<%@ Page Language="C#" AutoEventWireup="true" CodeFile="financial_information.aspx.cs"
    ValidateRequest="false" Inherits="financial_information" %>

<%@ Register Src="~/Publish_MDL_E_Vendor/inc/header.ascx" TagPrefix="MDL" TagName="Header" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="~/Publish_MDL_E_Vendor/inc/header.ascx" TagPrefix="uc1" TagName="header" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Financial Information :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/according.css" rel="stylesheet" type="text/css" />
    <link href="css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <link href="images/favicon.gif" rel="shortcut icon" type="image/x-icon" />

    <script type="text/javascript" src="js/jquery.min.js"></script>

    <script src="js/jqueryslidemenu.js" type="text/javascript"></script>

    <script type="text/javascript">
        function TextBoxMaxLength1(strInputText, strDisplayMsg, lngMaxLength) {
            var intMaxLength = new Number(lngMaxLength);
            if (strInputText.value.length > intMaxLength) {
                strInputText.value = strInputText.value.substring(0, intMaxLength);
            }
        }
    </script>

    <!-- according menu -->

    <script type="text/javascript" src="js/according.js"></script>

    <script type="text/javascript" src="js/datepicker.js"></script>

    <script type="text/javascript">  function ValidateInput(obj) {
      if (obj.value != "") {
          obj.value = obj.value.toUpperCase();
      }
  }
    </script>

    <script type="text/javascript">
        function LossClarification() {
            if (chk_LossesIncurred.checked) {
                document.getElementById("td_Clarification").style.display = 'inline';
                ValidatorEnable(document.getElementById("rfv_txt_losses_incurred"), true);
            }
            else {
                document.getElementById("td_Clarification").style.display = 'none';
                ValidatorEnable(document.getElementById("rfv_txt_losses_incurred"), false);
                document.getElementById("txt_losses_incurred").value = "";
            }
        }
    </script>


    <%--//--%>
  <script>
      window.onload = function () {

          //document.getElementById("txt_pan_no").type = "password";
          document.getElementById("<%= txt_pan_no.ClientID %>").type = "password";
          //document.getElementById("txt_GST_Number").type = "password";
          document.getElementById("<%= txt_GST_Number.ClientID %>").type = "password";

      };
  </script>


    <script type="text/javascript">
        $(document).ready(function () {

            var panSelector = '#<%= txt_pan_no.ClientID %>';
        var gstSelector = '#<%= txt_GST_Number.ClientID %>';

        $(panSelector + ',' + gstSelector).blur(function () {

            var GST_Number = $(gstSelector).val();

            if (GST_Number && GST_Number.trim() !== '') {

                $.ajax({
                    type: "POST",
                    url: "financial_information.aspx/Check_IS_GST_PAN_VALID",
                    data: JSON.stringify({
                        GST_Number: GST_Number
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",

                    success: function (response) {

                        if (response.d && response.d !== '') {

                            alert(response.d);

                            $(gstSelector).val('');
                            $(gstSelector).focus();
                        }
                    },

                    error: function () {

                        alert("Error validating GST Number");

                    }
                });
            }

        });

    });
    </script>

    <%--//--%>


    <!-- according menu -->

       <!-- Session Code -->

    <script type="text/javascript">
        function SessionExpireAlert(timeout) {
            var seconds = timeout / 1000;

            document.getElementsByName("seconds").innerHTML = seconds;
            setInterval(function () {
                seconds--;
                document.getElementById("seconds").innerHTML = seconds;

            }, 1000);
            setTimeout(function () {
                //Show Popup before 20 seconds of timeout.
                $find("mpeTimeout").show();
            }, timeout - 20 * 1000);
            setTimeout(function () {
                window.location = "Index.aspx?s=0";
            }, timeout);
        };
    </script>

    <!--Session Code Ends here -->

</head>
<body>
    <MDL:Header ID="header" runat="server" />
    <div id="menu" runat="server">
        <!--#include file="inc/menu.asp" -->
    </div>
    <div id="dashboard_menu" runat="server" visible="false">
        <!--#include file="inc/Dashboard_menu.asp" -->
    </div>
    <form id="form1" runat="server">
        <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
        </cc1:ToolkitScriptManager>
        <div id="main-content">
              <br />
                  <div style="float: right; color: black;">
                            Your Session will expire in&nbsp;<strong><span id="seconds"></span></strong>&nbsp;seconds.<br />
                        </div>
                <br />

            <div id="main-content-inner">
                <div class="valid_box" runat="server" id="success" visible="false">
                    <asp:Label ID="lbl_success" runat="server"></asp:Label>
                </div>
                <div class="error_box" runat="server" id="error" visible="false">
                    <asp:Label ID="lbl_error" runat="server"></asp:Label>
                </div>
                <div class="stepmenu">
                    <ul>
                        <li><a href="organization_information.aspx"><span>Step
                        <asp:Label ID="lbl_org" runat="server" Text="1" CssClass="deactive" />
                        </span>Organization Information</a></li>
                        <li id="legal" runat="server"><a href="legal_information.aspx"><span>Step
                        <asp:Label ID="lbl_legal" runat="server" Text="2" CssClass="deactive" /></span>
                            Legal Information</a></li>
                        <li><a href="financial_information.aspx" class="current"><span class="active">Step
                        <asp:Label ID="lbl_finance" runat="server" Text="3" CssClass="deactive" /></span>
                            Financial Information</a></li>
                        <li><a href="Vendor_documents.aspx"><span>Step
                        <asp:Label ID="lbl_original" runat="server" Text="4" CssClass="deactive" /></span>
                            Original Documents</a></li>
                    </ul>
                </div>
                <div class="clear">
                </div>
                <div class="content-grid">
                  <p class="fs-2 py-3 mt-3"><span class="danger" aria-hidden="true">*</span> denotes mandatory fields</p>

                    <fieldset id="fieldset_Registration_Details" runat="server" visible="false">
                        <legend>Registration Details </legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">

                            <tr id="tr_paid_up" runat="server" visible="false">
                                <td align="right" valign="middle"><label for="txt_Paid_UP">Paid UP/Invested capital</label><span class="star">*</span>
                                </td>
                                <td align="left" valign="middle">
                                    <asp:TextBox ID="txt_Paid_UP" runat="server" CssClass="width320" aria-describedby="RequiredFieldValidator15" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender26" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                        InvalidChars="<>" TargetControlID="txt_Paid_UP" FilterMode="InvalidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    <asp:RequiredFieldValidator ControlToValidate="txt_Paid_UP" ID="RequiredFieldValidator15"
                                        runat="server" ErrorMessage="Paid UP/Invested capital" Display="Dynamic">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr id="tr_pan_no" runat="server" visible="false">

                                <td width="21%" align="right" valign="middle">
                                    <label for="txt_pan_no">PAN No</label>
                                    <span class="star">*</span>
                                </td>
                                <td width="79%" align="left" valign="middle" style="margin-bottom:12px !important">
<%--                                    <asp:TextBox ID="txt_pan_no" runat="server"  ClientIDMode="Static"  width="39%"   aria-describedby=" RequiredFieldValidator2 rev_txt_pan_no" MaxLength="10" onkeyup="ValidateInput(this);"></asp:TextBox>--%>
                                  <asp:TextBox 
    ID="txt_pan_no"
    runat="server"
    TextMode="SingleLine"  width="39%"
    AutoComplete="off"
    MaxLength="10" />
                                   <button type="button" onclick="togglePAN()" 
                                            style="border:none;background:none;cursor:pointer;">
                                        👁
                                   </button>
                                    
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers, UppercaseLetters, LowercaseLetters"
                                        TargetControlID="txt_pan_no" />
                                    <asp:RequiredFieldValidator ControlToValidate="txt_pan_no" ID="RequiredFieldValidator2"
                                        runat="server" ErrorMessage="PAN No" Display="Dynamic">*</asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="rev_txt_pan_no" runat="server" ControlToValidate="txt_pan_no"
                                        Display="Dynamic" ErrorMessage="Invalid PAN Card Number" ValidationExpression="[A-Z]{5}\d{4}[A-Z]{1}"></asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr id="tr_vat" runat="server" visible="false">
                                <td align="right" valign="top"><label for="txt_vat">VAT</label><br />
                                </td>
                                <td align="left" valign="top">
                                    <asp:TextBox ID="txt_vat" runat="server" CssClass="width320" aria-describedby="RequiredFieldValidator1 rev_txt_GST_Number" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                        InvalidChars="<>" TargetControlID="txt_vat" FilterMode="InvalidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    <%--  <asp:RequiredFieldValidator ControlToValidate="txt_vat" ID="RequiredFieldValidator1"
                                        runat="server" ErrorMessage="VAT" Display="Dynamic">*</asp:RequiredFieldValidator>--%>
                                </td>
                            </tr>
                            <tr id="tr_cst" runat="server" visible="false">
                                <td align="right" valign="top"><label for="txt_GST_Number">CST</label><br />
                                </td>
                                <td align="left" valign="top">
                                    <asp:TextBox ID="txt_cst" runat="server" CssClass="width320" aria-describedby="RequiredFieldValidator3" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                        InvalidChars="<>" TargetControlID="txt_cst" FilterMode="InvalidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    <%-- <asp:RequiredFieldValidator ControlToValidate="txt_cst" ID="RequiredFieldValidator3"
                                        runat="server" ErrorMessage="CST" Display="Dynamic">*</asp:RequiredFieldValidator>--%>
                                </td>
                            </tr>
                            <tr id="tr_Excise" runat="server" visible="false">
                                <td align="right" valign="top"><label for="txt_Excise">Excise if applicable</label><br />
                                </td>
                                <td align="left" valign="top">
                                    <asp:TextBox ID="txt_Excise" runat="server"  CssClass="width320" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                        InvalidChars="<>" TargetControlID="txt_Excise" FilterMode="InvalidChars">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                            </tr>
                            <tr id="tr_service_tax" runat="server" visible="false">
                                <td align="right" valign="top"><label for="txt_Service_Tax">Service Tax</label>
                               <span class="star">*</span>
                                </td>
                                <td align="left" valign="top">
                                    <asp:TextBox ID="txt_Service_Tax" runat="server" aria-describedby="RequiredFieldValidator5" CssClass="width320" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_Service_Tax" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                        InvalidChars="<>" TargetControlID="txt_Service_Tax" FilterMode="InvalidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    <asp:RequiredFieldValidator ControlToValidate="txt_Service_Tax" ID="RequiredFieldValidator5"
                                        runat="server" ErrorMessage="Service Tax" Display="Dynamic">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr id="tr_GST" runat="server">
                                <td align="right" valign="top">
                                    <label for="txt_GST_Number">GST</label>
                                    <span id="gst_span" runat="server" class="star">*</span>
                                </td>
                                <td align="left" valign="top">
<%--                                    <asp:TextBox ID="txt_GST_Number" runat="server"  onchange="Val" ClientIDMode="Static" width="39%" aria-describedby="rfv_txt_GST_Number rev_txt_GST_Number" CssClass="width320" MaxLength="15" onkeyup="ValidateInput(this);"></asp:TextBox>--%>
                                    <asp:TextBox 
    ID="txt_GST_Number"
    runat="server"
    TextMode="SingleLine"
    AutoComplete="off"  width="39%"
    MaxLength="15" />
                                     <button type="button" onclick="toggleGST()" style="border:none;background:none;cursor:pointer;">
                                          👁
                                     </button>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterType="Numbers, UppercaseLetters, LowercaseLetters"
                                        TargetControlID="txt_GST_Number" />
                                    <asp:RequiredFieldValidator ControlToValidate="txt_GST_Number" ID="rfv_txt_GST_Number"
                                        runat="server" ErrorMessage="GST Number" Display="Dynamic">*</asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="rev_txt_GST_Number" runat="server" ControlToValidate="txt_GST_Number"
                                        Display="Dynamic" ErrorMessage="Invalid GST Number" ValidationExpression="^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}Z[0-9A-Z]{1}$"></asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr id="tr_new_product" runat="server">
                                <td>
                                    <strong>Add New Product Detail.</strong>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" align="center" valign="middle">
                                 <asp:GridView ID="Gv_Vendor_Products" runat="server" ShowFooter="true" AutoGenerateColumns="false"
    Width="100%" Border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0"
    CssClass="colored-table" Style="border-collapse: collapse;" OnRowDataBound="Gv_Vendor_Products_RowDataBound">

    <Columns>
        <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />

   
     <asp:TemplateField HeaderText="Products (HSN) / Services (SAC) Codes">
    <ItemTemplate>
        <asp:Label ID="lbl_Product_HSN" runat="server" AssociatedControlID="txt_Product_HSN"
            Text="Enter Products (HSN) or Services (SAC) Code" CssClass="visually-hidden"></asp:Label>

        <asp:TextBox ID="txt_Product_HSN" runat="server" 
            Text='<%# Eval("Product_HSN") %>'
            MaxLength="20" Width="90%" 
          >
        </asp:TextBox>
    </ItemTemplate>
    <ItemStyle HorizontalAlign="Center" Width="10%" />
</asp:TemplateField>

 
        <asp:TemplateField HeaderText="Description of Products / Services">
            <ItemTemplate>
                <asp:Label ID="lbl_Product_Id" runat="server" Width="90%" Text='<%#Eval("Product_Id") %>' Visible="false"></asp:Label>
                <asp:Label ID="lbl_login_vendor_id" runat="server" Width="90%" Text='<%#Eval("login_vendor_id") %>' Visible="false"></asp:Label>

                <asp:Label ID="lbl_Product_SAC" runat="server" AssociatedControlID="txt_Product_SAC_Number"
                    Text="Description of Products / Services" CssClass="visually-hidden"></asp:Label>

                <asp:TextBox ID="txt_Product_SAC_Number" runat="server" 
                    Width="90%" 
               
                    Text='<%#Eval("Product_SAC_Number") %>' 
                    MaxLength="500">
                </asp:TextBox>
            </ItemTemplate>
            <ItemStyle HorizontalAlign="Center" Width="10%" />
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Remove/ Delete">
            <ItemTemplate>
                <asp:ImageButton ID="IbtnRemove" runat="server"
                    ImageUrl="images/delete.png"
                    ToolTip="Remove this product entry"
                    CommandArgument='<%#Eval("RowNumber")+ "," + Eval("Product_Id") %>'
                    OnClick="IbtnRemove_Click"
                    ValidationGroup="vgProduct" />
            </ItemTemplate>
            <ItemStyle HorizontalAlign="Center" Width="5%" />
            <FooterStyle HorizontalAlign="Right" />
            <FooterTemplate>
                <asp:ImageButton ID="ImgAddNew" runat="server"
                    ValidationGroup="vgProduct"
                    ImageUrl="images/add1.jpg"
                    CssClass="flRight add"
                    ToolTip="Add new product detail"
                    OnClick="ImgAddNew_Click" />
            </FooterTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>

                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <fieldset id="fieldset_Bank_Details" runat="server" visible="false">
                        <legend>Bank Details</legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="2">
                            <tr>
                                <td width="60%" valign="top" id="tr_Bank_Name" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="top">
                                                <label for="txt_Bank_Name">Bank Name</label>
                                                <span class="star">*</span>
                                            </td>
                                            <td width="60%" align="left" valign="top">
                                                <asp:TextBox ID="txt_Bank_Name" runat="server" CssClass="width300" aria-describedby="RequiredFieldValidator6" MaxLength="100"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5"  runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                    InvalidChars="<>" TargetControlID="txt_Bank_Name" FilterMode="InvalidChars">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txt_Bank_Name" ID="RequiredFieldValidator6"
                                                    runat="server" ErrorMessage="Bank Name" Display="Dynamic">*</asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td width="40%" align="left" valign="top" id="tr_Bank_Branch" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle"><label for="txt_branch">Branch</label><span class="star">*</span>
                                            </td>
                                            <td width="61%" align="left" valign="middle">
                                                <asp:TextBox ID="txt_branch" runat="server" CssClass="width200" aria-describedby="RequiredFieldValidator7" MaxLength="100"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                    InvalidChars="<>" TargetControlID="txt_branch" FilterMode="InvalidChars">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txt_branch" ID="RequiredFieldValidator7"
                                                    runat="server" ErrorMessage="Branch" Display="Dynamic">*</asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="tr_Bank_address" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="top"><label for="txt_bank_address">Address</label><span class="star">*</span>
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:TextBox ID="txt_bank_address" runat="server" TextMode="MultiLine" aria-describedby="RequiredFieldValidator18" Height="37px"
                                                    Width="300px" CssClass="width320" onKeyUp="TextBoxMaxLength1(this, '', 250)"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                    InvalidChars="<>" TargetControlID="txt_bank_address" FilterMode="InvalidChars">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txt_bank_address" ID="RequiredFieldValidator18"
                                                    runat="server" ErrorMessage="Address" Display="Dynamic">*</asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="tr_Bank_phoneno" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle"><label for="txt_bank_ph_no">Phone No</label><span class="star">*</span>
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:TextBox ID="txt_bank_ph_no" runat="server" CssClass="width200" aria-describedby="RequiredFieldValidator8" MaxLength="15"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers,Custom" ValidChars="+-"
                                                    TargetControlID="txt_bank_ph_no" />
                                                <asp:RequiredFieldValidator ControlToValidate="txt_bank_ph_no" ID="RequiredFieldValidator8"
                                                    runat="server" ErrorMessage="Phone No" Display="Dynamic">*</asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="tr_Bank_type_account" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle"><label for="ddl_type_of_account">Type of Account</label>
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:DropDownList ID="ddl_type_of_account" runat="server" CssClass="width206">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="tr_Bank_type_ac_account" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle"><label for="txt_ac_number">A/C Number</label><span class="star">*</span>
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:TextBox ID="txt_ac_number" runat="server" aria-describedby="RequiredFieldValidator10" CssClass="width200" MaxLength="50"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_ac_number" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                    InvalidChars="<>" TargetControlID="txt_ac_number" FilterMode="InvalidChars">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ControlToValidate="txt_ac_number" ID="RequiredFieldValidator10"
                                                    runat="server" ErrorMessage="A/C Number" Display="Dynamic">*</asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="tr_Bank_micr_code" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle"><label for="txt_micr_no">MICR Code No</label> <span class="star">*</span>
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:TextBox ID="txt_micr_no" runat="server" CssClass="width200" aria-describedby="rfv_txt_micr_no" MaxLength="9"></asp:TextBox>

                                                <asp:RequiredFieldValidator ControlToValidate="txt_micr_no" ID="rfv_txt_micr_no"
                                                    runat="server" ErrorMessage="Enter MICR Code No" Display="Dynamic">*</asp:RequiredFieldValidator>

                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterType="Numbers,Custom"
                                                    TargetControlID="txt_micr_no" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="tr_Bank_rtgs_no" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right"><label for="txt_RTGS_no">RTGS No</label>
                                            </td>
                                            <td width="62%">
                                                <asp:TextBox ID="txt_RTGS_no" runat="server" CssClass="width200"   MaxLength="50"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_RTGS_no" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                    InvalidChars="<>" TargetControlID="txt_RTGS_no" FilterMode="InvalidChars">
                                                </cc1:FilteredTextBoxExtender>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                            <tr>
                                <td valign="top" id="tr_Bank_neft_no" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="40%" align="right" valign="middle"><label for="txt_NEFT_no">NEFT No</label>
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:TextBox ID="txt_NEFT_no" runat="server" CssClass="width200" MaxLength="50"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_NEFT_no" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                    InvalidChars="<>" TargetControlID="txt_NEFT_no" FilterMode="InvalidChars">
                                                </cc1:FilteredTextBoxExtender>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td valign="top" id="tr_Bank_IFS_no" runat="server" visible="false">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="3">
                                        <tr>
                                            <td width="38%" align="right" valign="middle"><label for="txt_IFS_no">IFSC No</label> <span class="star">*</span>
                                            </td>
                                            <td width="60%" align="left" valign="middle">
                                                <asp:TextBox ID="txt_IFS_no" runat="server" CssClass="width200" aria-describedby="rfv_txt_IFS_no" MaxLength="50"></asp:TextBox>
                                                <asp:RequiredFieldValidator ControlToValidate="txt_IFS_no" ID="rfv_txt_IFS_no"
                                                    runat="server" ErrorMessage="Enter IFSC No" Display="Dynamic">*</asp:RequiredFieldValidator>

                                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_IFS_no" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                                    InvalidChars="<>" TargetControlID="txt_IFS_no" FilterMode="InvalidChars">
                                                </cc1:FilteredTextBoxExtender>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <fieldset id="fieldsetlast3year" runat="server" visible="true">
                        <legend id="le_turnover" runat="server">Last 3 years Annual turnover</legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr id="tr_Bank_txt_year_1" runat="server" visible="false">
                                <td align="right" valign="middle">
                                    <label for="txt_turnover_1"> Year</label>
                                <asp:Label ID="txt_year_1" runat="server" CssClass="width130" MaxLength="12"></asp:Label>
                                    <span class="star">*</span>

                                    <%--<cc1:FilteredTextBoxExtender ID="Filteredtxt_year_1" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_year_1" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>--%>
                                </td>
                                <td align="left" valign="middle">
                                 
                                    <asp:TextBox ID="txt_turnover_1" runat="server"  CssClass="width130"  aria-describedby="rfv_txt_turnover_1" MaxLength="10" ></asp:TextBox>

                                    <asp:RequiredFieldValidator ControlToValidate="txt_turnover_1"  ID="rfv_txt_turnover_1"
                                        runat="server" ErrorMessage="Enter Turnover 1" Display="Dynamic">*</asp:RequiredFieldValidator>

                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_turnover_1" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_turnover_1" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    INR
                                </td>
                            </tr>
                            <tr id="tr_Bank_txt_year_2" runat="server" visible="false">
                                <td align="right" valign="middle">
                                   <label for="txt_turnover_2">Year</label>

                                <asp:Label ID="txt_year_2" runat="server" CssClass="width130" MaxLength="12"></asp:Label>
                                    <span class="star">*</span>
                                    <%--  <cc1:FilteredTextBoxExtender ID="Filteredtxt_year_2" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_year_2" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>--%>
                                </td>
                                <td align="left" valign="middle">
                                    <asp:TextBox ID="txt_turnover_2" runat="server" CssClass="width130"  aria-describedby="rfv_txt_turnover_2" MaxLength="10"></asp:TextBox>

                                    <asp:RequiredFieldValidator ControlToValidate="txt_turnover_2" ID="rfv_txt_turnover_2" 
                                        runat="server" ErrorMessage="Enter Turnover 2" Display="Dynamic">*</asp:RequiredFieldValidator>
                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_turnover_2" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_turnover_2" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    INR
                                </td>
                            </tr>
                            <tr id="tr_Bank_txt_year_3" runat="server" visible="false">
                                <td width="37%" align="right" valign="middle">
                                    
                                    <label for="txt_turnover_3">Year</label>
                                <!-- <asp:Label ID="txt_year_3" runat="server" CssClass="width130" MaxLength="12"></asp:Label> -->
                                    <span class="star">*</span>
                                    <%--     <cc1:FilteredTextBoxExtender ID="Filteredtxt_year_3" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_year_3" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>--%>
                                </td>
                                <td width="63%" align="left" valign="middle">
                                    <asp:TextBox ID="txt_turnover_3" runat="server" CssClass="width130"  aria-describedby="rfv_txt_turnover_3" MaxLength="10"></asp:TextBox>

                                    <asp:RequiredFieldValidator ControlToValidate="txt_turnover_3" ID="rfv_txt_turnover_3"
                                        runat="server" ErrorMessage="Enter Turnover 3" Display="Dynamic">*</asp:RequiredFieldValidator>

                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_turnover_3" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_turnover_3" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    INR
                                </td>
                            </tr>

                            <%---Foreign Vendor---%>
                            <tr id="tr_Bank_last2_year_1" runat="server" visible="false">
                                <td width="37%" align="right" valign="middle"> <label for="txt_last2_turnover_1">Year</label>
                                <asp:Label ID="txt_last2_year_1" runat="server" CssClass="width130" MaxLength="12"></asp:Label>
                                    <span class="star">*</span>
                                    <%--   <cc1:FilteredTextBoxExtender ID="Filteredtxt_last2_year_1" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_last2_year_1" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>--%>  
                                </td>
                                <td width="63%" align="left" valign="middle">
                                    <asp:TextBox ID="txt_last2_turnover_1" runat="server" CssClass="width130" aria-describedby="rfv_txt_last2_turnover_1" MaxLength="10"></asp:TextBox>

                                    <asp:RequiredFieldValidator ControlToValidate="txt_last2_turnover_1" ID="rfv_txt_last2_turnover_1"
                                        runat="server" ErrorMessage="Enter Turnover 1" Display="Dynamic">*</asp:RequiredFieldValidator>

                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_last2_turnover_1" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_last2_turnover_1"
                                        FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="doller">US$ </span>
                                </td>
                            </tr>
                            <tr id="tr_Bank_last2_year_2" runat="server" visible="false">
                                <td align="right" valign="middle"> <label for="txt_last2_turnover_2">Year</label>
                                <asp:Label ID="txt_last2_year_2" runat="server" CssClass="width130" MaxLength="12"></asp:Label>
                                    <span class="star">*</span>
                                    <%--     <cc1:FilteredTextBoxExtender ID="Filteredtxt_last2_year_2" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_last2_year_2" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>--%>
                                </td>
                                <td align="left" valign="middle">
                                    <asp:TextBox ID="txt_last2_turnover_2" runat="server" aria-describedby="rfv_txt_last2_turnover_2" CssClass="width130" MaxLength="10"></asp:TextBox>
                                    <asp:RequiredFieldValidator ControlToValidate="txt_last2_turnover_2" ID="rfv_txt_last2_turnover_2"
                                        runat="server" ErrorMessage="Enter Turnover 2" Display="Dynamic">*</asp:RequiredFieldValidator>

                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_last2_turnover_2" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_last2_turnover_2"
                                        FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="doller">US$ </span>
                                </td>
                            </tr>
                            <tr id="tr_Bank_last2_year_3" runat="server" visible="false">
                                <td align="right" valign="middle"><label for="txt_turnover_3">Year</label>
                                <asp:Label ID="txt_last2_year_3" runat="server" CssClass="width130" MaxLength="12"></asp:Label>
                                    <span class="star">*</span>
                                    <%--     <cc1:FilteredTextBoxExtender ID="Filteredtxt_last2_year_2" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_last2_year_2" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>--%>
                                </td>
                                <td align="left" valign="middle">
                                    <asp:TextBox ID="txt_last2_turnover_3" runat="server" CssClass="width130" aria-describedby="RequiredFieldValidator1" MaxLength="10"></asp:TextBox>
                                    <asp:RequiredFieldValidator ControlToValidate="txt_last2_turnover_3" ID="RequiredFieldValidator1"
                                        runat="server" ErrorMessage="Enter Turnover 3" Display="Dynamic">*</asp:RequiredFieldValidator>

                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_last2_turnover_3"
                                        FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    <span class="doller">US$ </span>
                                </td>
                            </tr>
                            <%------%>

                            <tr id="tr_LossesIncurred" runat="server">
                                <td align="right" valign="top"><label for="">Losses incurred in LAST 3  FY</label>
                                </td>
                                <td align="left" valign="top">
                                    <asp:CheckBox ID="chk_LossesIncurred" runat="server" onclick="LossClarification()" /><label for="chk_LossesIncurred">if yes specify clarification</label>
                                </td>
                                <td align="right" valign="top"></td>

                            </tr>
                            <tr id="tr_Clarification" runat="server">
                                <td align="right" valign="top"></td>
                                <td id="td_Clarification" runat="server" style="display: none">
                                    <asp:TextBox ID="txt_losses_incurred" runat="server" CssClass="width320" aria-describedby="rfv_txt_losses_incurred" MaxLength="50"></asp:TextBox>
                                    <asp:RequiredFieldValidator ControlToValidate="txt_losses_incurred" ID="rfv_txt_losses_incurred"
                                        runat="server" ErrorMessage="Enter Clarification" Display="Dynamic">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>

                            <tr id="tr_gross_block" runat="server">
                                <td align="right" valign="top"><label for="txt_gross_block">Gross Block of fixed assets in INR</label> <span class="star">*</span>
                                </td>
                                <td align="left" valign="top">
                                    <asp:TextBox ID="txt_gross_block" runat="server" CssClass="width320" MaxLength="15" aria-describedby="rfv_txt_gross_block" AutoPostBack="true" OnTextChanged="txt_gross_block_TextChanged"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterType="Numbers,Custom"
                                        TargetControlID="txt_gross_block" />
                                    <asp:RequiredFieldValidator ControlToValidate="txt_gross_block" ID="rfv_txt_gross_block"
                                        runat="server" ErrorMessage="Gross Block of fixed assets" Display="Dynamic">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                        </table>
                    </fieldset>

                    <fieldset id="fieldset_Digital_Sign_Details" visible="false" runat="server">
                        <legend>Digital Signature Details</legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr id="tr_PKI_Based_Login" visible="false" runat="server">
                                <td width="20%" align="right" valign="middle"><label for="txt_PKI_Based_Login">PKI Based Login</label>
                                </td>
                                <td width="36%" align="left" valign="middle">
                                    <asp:TextBox ID="txt_PKI_Based_Login" runat="server"   CssClass="width200" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender24" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                        InvalidChars="<>" TargetControlID="txt_PKI_Based_Login" FilterMode="InvalidChars">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td width="18%" align="right" valign="middle"><label for="FileUpload_PKI_Signature">PKI Signature</label>
                                </td>
                                <td width="24%" align="left" valign="middle">
                                    <asp:FileUpload ID="FileUpload_PKI_Signature" runat="server" />
                                </td>
                            </tr>
                            <tr id="tr_deg_cert" visible="false" runat="server">
                                <td align="right" valign="middle"><label for="txt_DC_serial_no">Digital Certificate Serial No</label>
                                </td>
                                <td align="left" valign="middle">
                                    <asp:TextBox ID="txt_DC_serial_no" runat="server"  CssClass="width200" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender25" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                        InvalidChars="<>" TargetControlID="txt_DC_serial_no" FilterMode="InvalidChars">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                                <td align="right" valign="middle">
                                    <asp:Label ID="lbl_sign" runat="server"></asp:Label>
                                </td>
                                <td align="left" valign="middle">
                                    <asp:Label ID="lbl_msg" runat="server" ForeColor="Red"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td colspan="2" align="center" valign="middle">
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                    HeaderText="Below fields are mandatory to process your application" ShowSummary="False" />
                                <asp:Button ID="btn_submit" runat="server" Text="Save and Continue" CssClass="button"
                                    OnClick="btn_submit_Click" />
                            </td>
                        </tr>
                    </table>
                    <asp:HiddenField ID="hfManufacture" runat="server" />
                    <asp:HiddenField ID="hfServiceProvider" runat="server" />
                    <asp:HiddenField ID="hfMSME_category" runat="server" />
                    <asp:HiddenField ID="hfFormSubmitted" runat="server" />
                </div>
            </div>
        </div>
    </form>
    <!--#include file="inc/footer.asp" -->

   

</body>

</html>
<script>
    function toggleGST() {
        var gstInput = document.getElementById('txt_GST_Number');
        gstInput.type = gstInput.type === "password" ? "text" : "password";
    }
</script>
<script>
    function togglePAN() {
        var panInput = document.getElementById('txt_pan_no');
        panInput.type = panInput.type === "password" ? "text" : "password";
    }
</script>
<script>
    function ValidateGSTPAN() {
        var gst = $("#<%= txt_GST_Number.ClientID %>").val();

         if (!gst || gst.trim() === "") {
             return;
         }

         $.ajax({
             type: "POST",
             url: "financial_information.aspx/Check_IS_GST_PAN_VALID",
             data: JSON.stringify({
                 GST_Number: gst
             }),
             contentType: "application/json; charset=utf-8",
             dataType: "json",

             success: function (response) {

                 if (response.d && response.d !== "") {

                     alert(response.d);

                     $("#<%= txt_GST_Number.ClientID %>").val("");
                    $("#<%= txt_GST_Number.ClientID %>").focus();
                },

                error: function (xhr, status, error) {

                    console.log(error);
                    alert("Error validating GST Number");

                }
            });
    }

    
</script>

