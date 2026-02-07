<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="false" CodeFile="financial_information_ren.aspx.cs" Inherits="Publish_MDL_E_Vendor_financial_information_ren" %>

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
     <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script>
    <script src="js/jqueryslidemenu.js" type="text/javascript"></script>

     <script language="JavaScript" type="text/javascript" src="../js/sha512.min.js">  </script>
      <script type="text/javascript" src="../../js/Validation/Validation.js"></script>
    <script language="JavaScript" type="text/javascript">
        function sha512auth() {
            var seed = '<%= Session["rand"] %>';
            var pswd = sha512(document.forms[0].txt_ac_number.value);
            var npswd = sha512(document.forms[0].txt_NEFT_no.value);
            var cpswd = sha512(document.forms[0].txt_RTGS_no.value);
            var cpswd = sha512(document.forms[0].txt_IFS_no.value);
            var hash = sha512(seed + pswd);

            document.forms[0].txt_ac_number.value = '';
            document.forms[0].txt_ac_number.value = pswd;
            // document.forms[0].HDOldPassword.value = pswd;

            document.forms[0].txt_NEFT_no.value = '';
            document.forms[0].txt_NEFT_no.value = npswd;
            //document.forms[0].HDNewPassword.value = npswd;

            document.forms[0].txt_NEFT_no.value = '';
            document.forms[0].txt_NEFT_no.value = cpswd;
            // document.forms[0].HDConfirmPassword.value = cpswd;


            document.forms[0].txt_IFS_no.value = '';
            document.forms[0].txt_IFS_no.value = cpswd;
            // document.forms[0].HDConfirmPassword.value = cpswd;
            return true;
        }
    </script>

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
    <script type="text/javascript">
        $(document).ready(function () {
            $('#txt_pan_no').blur(function () {
                var PAN_Number = $('#txt_pan_no').val();
                var GST_Number = $('#txt_GST_Number').val();

                if (PAN_Number != '' && GST_Number != '') {
                    $.ajax({
                        type: "POST",
                        url: "financial_information.aspx/Check_IS_GST_PAN_VALID",
                        data: "{'PAN_Number': '" + PAN_Number + "',GST_Number:'" + GST_Number + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != '') {
                                alert(msg.d);
                                $('#txt_GST_Number').val('');
                            }
                        },
                        failure: function (msg) {
                            alert(msg.d);
                        }
                    });
                }
            });

        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#txt_GST_Number').blur(function () {
                var PAN_Number = $('#txt_pan_no').val();
                var GST_Number = $('#txt_GST_Number').val();

                if (PAN_Number != '' && GST_Number != '') {
                    $.ajax({
                        type: "POST",
                        url: "financial_information.aspx/Check_IS_GST_PAN_VALID",
                        data: "{'PAN_Number': '" + PAN_Number + "',GST_Number:'" + GST_Number + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != '') {
                                alert(msg.d);
                                $('#txt_GST_Number').val('');
                            }
                        },
                        failure: function (msg) {
                            alert(msg.d);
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
        <!--#include file="inc/Dashboard_Renew_menu.asp" -->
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
                        <li><a href="organization_information_ren.aspx"><span>Step
                        <asp:Label ID="lbl_org" runat="server" Text="1" CssClass="deactive" />
                        </span>Organization Information</a></li>
                        <li><a href="financial_information_ren.aspx" class="current"><span class="active">Step
                        <asp:Label ID="lbl_finance" runat="server" Text="2" CssClass="deactive" /></span>
                            Financial Information</a></li>
                        <li><a href="Vendor_documents_ren.aspx"><span>Step
                        <asp:Label ID="lbl_original" runat="server" Text="3" CssClass="deactive" /></span>
                            Original Documents</a></li>
                    </ul>
                </div>
                <div class="clear">
                </div>
                <div class="content-grid">
                      <p class="fs-2 py-3 mt-3"><span class="danger" aria-hidden="true">*</span> denotes mandatory fields</p>
                    <fieldset id="fieldset_Registration_Details" runat="server" visible="false">
                        <legend><h2>Registration Details</h2> </legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">

                            <tr id="tr_paid_up" runat="server" visible="false">
                                <td align="right" valign="middle">Paid UP/Invested capital<span class="star">*</span>
                                </td>
                                <td align="left" valign="middle">
                                    <asp:TextBox ID="txt_Paid_UP" runat="server" aria-describedby="RequiredFieldValidator15" CssClass="width320"   onkeypress="validateKeypressAllSymbol();" autocomplete="off" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender26" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                        InvalidChars="<>" TargetControlID="txt_Paid_UP" FilterMode="InvalidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    <asp:RequiredFieldValidator ControlToValidate="txt_Paid_UP" ID="RequiredFieldValidator15"
                                        runat="server" ErrorMessage="Paid UP/Invested capital" Display="Dynamic">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr id="tr_pan_no" runat="server" visible="false">
                                <td width="21%" align="right" valign="middle"><label for="txt_pan_no">PAN No</label><span class="star">*</span>
                                </td>
                                <td width="79%" align="left" valign="middle">
                                    <asp:TextBox ID="txt_pan_no" runat="server" CssClass="width320" aria-describedby="rev_txt_pan_no RequiredFieldValidator2"  onkeypress="validateKeypressAllSymbol();" autocomplete="off" MaxLength="10" onkeyup="ValidateInput(this);"></asp:TextBox>
                                    <asp:HiddenField ID="HDpanno" runat="server" />
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers, UppercaseLetters, LowercaseLetters"
                                        TargetControlID="txt_pan_no" />
                                    <asp:RequiredFieldValidator ControlToValidate="txt_pan_no" ID="RequiredFieldValidator2"
                                        runat="server" ErrorMessage="PAN No" Display="Dynamic">*</asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="rev_txt_pan_no" runat="server" ControlToValidate="txt_pan_no"
                                        Display="Dynamic" ErrorMessage="Invalid PAN Card" ValidationExpression="[A-Z]{5}\d{4}[A-Z]{1}"></asp:RegularExpressionValidator>
                                </td>
                            </tr>
                            <tr id="tr_vat" runat="server" visible="false">
                                <td align="right" valign="top"><label for="txt_vat">VAT :</label>
                                    
                                </td>
                                <td align="left" valign="top">
                                    <asp:TextBox ID="txt_vat" runat="server" CssClass="width320" onkeypress="validateKeypressAllSymbol();" aria-describedby="RequiredFieldValidator1" autocomplete="off" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                        InvalidChars="<>" TargetControlID="txt_vat" FilterMode="InvalidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    <%--  <asp:RequiredFieldValidator ControlToValidate="txt_vat" ID="RequiredFieldValidator1"
                                        runat="server" ErrorMessage="VAT" Display="Dynamic">*</asp:RequiredFieldValidator>--%>
                                </td>
                            </tr>
                            <tr id="tr_cst" runat="server" visible="false">
                                <td align="right" valign="top"><label for="txt_cst">CST :</label>
                                  
                                </td>
                                <td align="left" valign="top">
                                    <asp:TextBox ID="txt_cst" runat="server" CssClass="width320" aria-describedby="RequiredFieldValidator3" onkeypress="validateKeypressAllSymbol();" autocomplete="off" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                        InvalidChars="<>" TargetControlID="txt_cst" FilterMode="InvalidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    <%-- <asp:RequiredFieldValidator ControlToValidate="txt_cst" ID="RequiredFieldValidator3"
                                        runat="server" ErrorMessage="CST" Display="Dynamic">*</asp:RequiredFieldValidator>--%>
                                </td>
                            </tr>
                            <tr id="tr_Excise" runat="server" visible="false">
                                <td align="right" valign="top">Excise if applicable :
                                </td>
                                <td align="left" valign="top">
                                    <asp:TextBox ID="txt_Excise" runat="server" CssClass="width320"  onkeypress="validateKeypressAllSymbol();" autocomplete="off" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                        InvalidChars="<>" TargetControlID="txt_Excise" FilterMode="InvalidChars">
                                    </cc1:FilteredTextBoxExtender>
                                </td>
                            </tr>
                            <tr id="tr_service_tax" runat="server" visible="false">
                                <td align="right" valign="top"><label for="txt_Service_Tax">Service Tax :</label><span class="star">*</span>
                                </td>
                                <td align="left" valign="top">
                                    <asp:TextBox ID="txt_Service_Tax" runat="server" CssClass="width320" aria-describedby="RequiredFieldValidator5"  onkeypress="validateKeypressAllSymbol();" autocomplete="off" MaxLength="50"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_Service_Tax" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
                                        InvalidChars="<>" TargetControlID="txt_Service_Tax" FilterMode="InvalidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    <asp:RequiredFieldValidator ControlToValidate="txt_Service_Tax" ID="RequiredFieldValidator5"
                                        runat="server" ErrorMessage="Service Tax" Display="Dynamic">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr id="tr_GST" runat="server">
                                <td align="right" valign="top"><label for="txt_GST_Number">GST</label> <span id="gst_span" runat="server" class="star">*</span>
                                </td>
                                <td align="left" valign="top">

                                    <asp:TextBox ID="txt_GST_Number" runat="server" CssClass="width320" aria-describedby="rfv_txt_GST_Number" MaxLength="15" onkeyup="ValidateInput(this);"></asp:TextBox>

                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterType="Numbers, UppercaseLetters, LowercaseLetters"
                                        TargetControlID="txt_GST_Number" />
                                    <asp:RequiredFieldValidator ControlToValidate="txt_GST_Number" ID="rfv_txt_GST_Number"
                                        runat="server" ErrorMessage="GST Number" Display="Dynamic">*</asp:RequiredFieldValidator>
                                   <%-- <asp:RegularExpressionValidator ID="rev_txt_GST_Number" runat="server" ControlToValidate="txt_GST_Number"
                                        Display="Dynamic" ErrorMessage="Invalid GST Number" ValidationExpression="^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}Z[0-9A-Z]{1}$"></asp:RegularExpressionValidator>--%>
                                </td>
                            </tr>
                            <tr id="tr_Previous_product" runat="server">
                                <td>
                                    <strong>Previous Product Detail.</strong>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" align="center" valign="middle">
                                    <asp:GridView ID="Gv_Vendor_Old_Products" runat="server" AutoGenerateColumns="false"
                                        Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0"
                                        Class="colored-table" Style="border-collapse: collapse;">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Products (HSN) / Services (SAC) Codes">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_product_old_HSN" onkeypress="validateKeypressAllSymbol();" runat="server" Width="90%" Text='<%#Eval("Product_HSN") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Description of Products / Services">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_product_old_SAC_number" onkeypress="validateKeypressAllSymbol();" runat="server" Width="90%" Text='<%#Eval("Product_SAC_Number") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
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
                <asp:Label ID="lbl_Product_HSN" runat="server"
                    AssociatedControlID="txt_Product_HSN"
                    Text="Products (HSN) / Services (SAC) Code"
                    CssClass="visually-hidden"></asp:Label>

                <asp:TextBox ID="txt_Product_HSN" runat="server"
                    Text='<%# Eval("Product_HSN") %>' MaxLength="20"
                    onkeypress="validateKeypressAllSymbol();"
                    Width="90%"></asp:TextBox>
            </ItemTemplate>
            <ItemStyle HorizontalAlign="Center" Width="10%" />
        </asp:TemplateField>
 
        <asp:TemplateField HeaderText="Description of Products / Services">
            <ItemTemplate>
                <asp:Label ID="lbl_Product_Id" runat="server" Visible="false"
                    Text='<%# Eval("Product_Id") %>'></asp:Label>

                <asp:Label ID="lbl_login_vendor_id" runat="server" Visible="false"
                    Text='<%# Eval("login_vendor_id") %>'></asp:Label>

                <asp:Label ID="lbl_Product_SAC_Number" runat="server"
                    AssociatedControlID="txt_Product_SAC_Number"
                    Text="Description of Products / Services"
                    CssClass="visually-hidden"></asp:Label>

                <asp:TextBox ID="txt_Product_SAC_Number" runat="server"
                    Text='<%# Eval("Product_SAC_Number") %>'
                    Width="90%" MaxLength="500"></asp:TextBox>
            </ItemTemplate>
            <ItemStyle HorizontalAlign="Center" Width="10%" />
        </asp:TemplateField>
 
        <asp:TemplateField HeaderText="Remove / Delete">
            <ItemTemplate>
                <asp:ImageButton ID="IbtnRemove" runat="server"
                    ImageUrl="images/delete.png"
                    ToolTip="Remove"
                    CommandArgument='<%# Eval("RowNumber") + "," + Eval("Product_Id") %>'
                    OnClick="IbtnRemove_Click"
                    ValidationGroup="vgProduct" />
            </ItemTemplate>
            <ItemStyle HorizontalAlign="Center" Width="5%" />
            <FooterStyle HorizontalAlign="Right" />
            <FooterTemplate>
                <asp:ImageButton ID="ImgAddNew" runat="server"
                    ImageUrl="images/add1.jpg"
                    CssClass="flRight add"
                    ToolTip="Add new product or service"
                    OnClick="ImgAddNew_Click"
                    ValidationGroup="vgProduct" />
            </FooterTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>

                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <fieldset id="fieldset_Bank_Details" runat="server" visible="false">
                        <legend><h2>Bank Details</h2></legend>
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
                                                <asp:TextBox ID="txt_Bank_Name" runat="server" CssClass="width300" aria-describedby="RequiredFieldValidator6"  onkeypress="validateKeypressAllSymbol();" autocomplete="off" MaxLength="100"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="UppercaseLetters,LowercaseLetters"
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
                                                <asp:TextBox ID="txt_branch" runat="server" CssClass="width200" aria-describedby="RequiredFieldValidator7" onkeypress="validateKeypressAllSymbol();" autocomplete="off" MaxLength="100"></asp:TextBox>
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
                                                <asp:TextBox ID="txt_bank_address" runat="server" aria-describedby="RequiredFieldValidator18"  TextMode="MultiLine" Height="37px"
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
                                                <asp:TextBox ID="txt_ac_number" TextMode="Password" runat="server" aria-describedby="RequiredFieldValidator10" CssClass="width200" MaxLength="50"></asp:TextBox>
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
                                            <td width="40%" align="right" valign="middle"><label for="txt_micr_no">MICR Code No </label><span class="star">*</span>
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
                                                <asp:TextBox ID="txt_RTGS_no" runat="server" TextMode="Password" CssClass="width200" MaxLength="50"></asp:TextBox>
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
                                                <asp:TextBox ID="txt_NEFT_no" runat="server" TextMode="Password"  CssClass="width200" MaxLength="50"></asp:TextBox>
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
                                                <asp:TextBox ID="txt_IFS_no" runat="server" aria-describedby="rfv_txt_IFS_no" TextMode="Password" CssClass="width200" MaxLength="50"></asp:TextBox>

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
                        <legend id="le_turnover" runat="server"><h2>Last 3 years Annual turnover</h2></legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr id="tr_Bank_txt_year_1" runat="server" visible="false">
                                <td align="right" valign="middle"><label for="txt_turnover_1">Year</label>
                                <asp:Label ID="txt_year_1" runat="server" CssClass="width130" MaxLength="12"></asp:Label>
                                    <span class="star">*</span>
                                    <%--   <cc1:FilteredTextBoxExtender ID="Filteredtxt_year_1" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_year_1" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>--%>
                                </td>
                                <td align="left" valign="middle">
                                    <asp:TextBox ID="txt_turnover_1" runat="server" CssClass="width130"  aria-describedby="rfv_txt_turnover_1" MaxLength="10"></asp:TextBox>

                                    <asp:RequiredFieldValidator ID="rfv_txt_turnover_1" ControlToValidate="txt_turnover_1"
                                        runat="server" ErrorMessage="Enter Turnover 1" Display="Dynamic">*</asp:RequiredFieldValidator>

                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_turnover_1" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_turnover_1" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    INR
                                </td>
                            </tr>
                            <tr id="tr_Bank_txt_year_2" runat="server" visible="false">
                                <td align="right" valign="middle"><label for="txt_turnover_2">Year</label>
                                <asp:Label ID="txt_year_2" runat="server" CssClass="width130" MaxLength="12"></asp:Label>
                                    <span class="star">*</span>
                                    <%--  <cc1:FilteredTextBoxExtender ID="Filteredtxt_year_2" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_year_2" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>--%>
                                </td>
                                <td align="left" valign="middle">
                                    <asp:TextBox ID="txt_turnover_2" runat="server" CssClass="width130"  aria-describedby="rfv_txt_turnover_2"  MaxLength="10"></asp:TextBox>

                                    <asp:RequiredFieldValidator ControlToValidate="txt_turnover_2" ID="rfv_txt_turnover_2"
                                        runat="server" ErrorMessage="Enter Turnover 2" Display="Dynamic">*</asp:RequiredFieldValidator>

                                    <cc1:FilteredTextBoxExtender ID="Filteredtxt_turnover_2" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_turnover_2" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>
                                    INR
                                </td>
                            </tr>
                            <tr id="tr_Bank_txt_year_3" runat="server" visible="false">
                                <td width="37%" align="right" valign="middle"><label for="txt_turnover_3">Year</label>
                                <asp:Label ID="txt_year_3" runat="server" CssClass="width130" MaxLength="12"></asp:Label>
                                    <span class="star">*</span>
                                    <%-- <cc1:FilteredTextBoxExtender ID="Filteredtxt_year_3" runat="server" FilterType="Custom"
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

                            <%------%>
                            <tr id="tr_Bank_last2_year_1" runat="server" visible="false">
                                <td width="37%" align="right" valign="middle"><label for="txt_last2_turnover_1">Year</label>
                                <asp:Label ID="txt_last2_year_1" runat="server" CssClass="width130" MaxLength="12"></asp:Label>
                                    <span class="star">*</span>
                                    <%--   <cc1:FilteredTextBoxExtender ID="Filteredtxt_last2_year_1" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_last2_year_1" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>--%>
                                </td>
                                <td width="63%" align="left" valign="middle">
                                    <asp:TextBox ID="txt_last2_turnover_1" runat="server" CssClass="width130" MaxLength="10"></asp:TextBox>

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
                                <td align="right" valign="middle"><label for="txt_last2_turnover_2">Year</label>
                                <asp:Label ID="txt_last2_year_2" runat="server" CssClass="width130" MaxLength="12"></asp:Label>
                                    <span class="star">*</span>
                                    <%-- <cc1:FilteredTextBoxExtender ID="Filteredtxt_last2_year_2" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_last2_year_2" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>--%>
                                </td>
                                <td align="left" valign="middle">
                                    <asp:TextBox ID="txt_last2_turnover_2" runat="server" CssClass="width130" MaxLength="10"></asp:TextBox>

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
                                <td align="right" valign="middle"><label for="txt_last2_turnover_3">Year</label>
                                <asp:Label ID="txt_last2_year_3" runat="server" CssClass="width130" MaxLength="12"></asp:Label>
                                    <span class="star">*</span>
                                    <%--     <cc1:FilteredTextBoxExtender ID="Filteredtxt_last2_year_2" runat="server" FilterType="Custom"
                                        ValidChars="0,1,2,3,4,5,6,7,8,9,-,.," TargetControlID="txt_last2_year_2" FilterMode="ValidChars">
                                    </cc1:FilteredTextBoxExtender>--%>
                                </td>
                                <td align="left" valign="middle">
                                    <asp:TextBox ID="txt_last2_turnover_3" runat="server" CssClass="width130" MaxLength="10"></asp:TextBox>

                                    <asp:RequiredFieldValidator ControlToValidate="txt_last2_turnover_3" ID="rfv_txt_last2_turnover_3"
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
                                <td align="right" valign="top">Losses incurred in LAST 3  FY
                                </td>
                                <td align="left" valign="top">
                                    <asp:CheckBox ID="chk_LossesIncurred" runat="server" onclick="LossClarification()" /><label for="chk_LossesIncurred">if yes specify clarification</label>
                                </td>
                                <td align="right" valign="top"></td>

                            </tr>
                            <tr>
                                <td align="right" valign="top"></td>
                                <td id="td_Clarification" runat="server" style="display: none">
                                    <asp:TextBox ID="txt_losses_incurred" runat="server" CssClass="width320" MaxLength="50"></asp:TextBox>
                                    <asp:RequiredFieldValidator ControlToValidate="txt_losses_incurred" ID="rfv_txt_losses_incurred"
                                        runat="server" ErrorMessage="Enter Clarification" Display="Dynamic">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>

                            <tr id="tr_gross_block" runat="server">
                                <td align="right" valign="top"><label for="txt_gross_block">Gross Block of fixed assets in INR  </label><span class="star">*</span>
                                </td>
                                <td align="left" valign="top">
                                    <asp:TextBox ID="txt_gross_block" runat="server" CssClass="width320" MaxLength="15" AutoPostBack="true" OnTextChanged="txt_gross_block_TextChanged"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterType="Numbers,Custom"
                                        TargetControlID="txt_gross_block" />

                                    <asp:RequiredFieldValidator ControlToValidate="txt_gross_block" ID="rfv_txt_gross_block"
                                        runat="server" ErrorMessage="Gross Block of fixed assets" Display="Dynamic">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                        </table>
                    </fieldset>

                    <fieldset id="fieldset_Digital_Sign_Details" visible="false" runat="server">
                        <legend><h2>Digital Signature Details</h2></legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr id="tr_PKI_Based_Login" visible="false" runat="server">
                                <td width="20%" align="right" valign="middle"><label for="txt_PKI_Based_Login">PKI Based Login</label>
                                </td>
                                <td width="36%" align="left" valign="middle">
                                    <asp:TextBox ID="txt_PKI_Based_Login" runat="server" onkeypress="validateKeypressAllSymbol();" autocomplete="off" CssClass="width200" MaxLength="50"></asp:TextBox>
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
                                    <asp:TextBox ID="txt_DC_serial_no" onkeypress="validateKeypressAllSymbol();" autocomplete="off" runat="server" CssClass="width200" MaxLength="50"></asp:TextBox>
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
                                <asp:Button ID="btn_submit" runat="server" OnClientClick="SubmitsEncry();" Text="Save and Continue" CssClass="button"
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
<script type="text/javascript" src="../js/jquery.min.js"></script>
<script type="text/javascript" src="../../js/aes.js"></script>
<script type="text/javascript">
    function SubmitsEncry() {
        var txtpannumber = document.getElementById("<%=txt_pan_no.ClientID %>").value.trim();

        if (txtpannumber == "") {
            alert('Please enter PAN number');
            return false;
        }
        else if (document.getElementById("txt_pan_no").value.trim().substring(0, 6) == "XXXXXX") {
            return true;
        }
        else {
            $.ajax({
                async: false,
                type: "POST",
                url: "financial_information_ren.aspx/GetKey_data",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    var key = CryptoJS.enc.Utf8.parse(response.d);
                    var iv = CryptoJS.enc.Utf8.parse(response.d);
                    var encryptedpassword = CryptoJS.AES.encrypt(CryptoJS.enc.Utf8.parse(txtpannumber), key,
                        {
                            keySize: 128 / 8,
                            iv: iv,
                            mode: CryptoJS.mode.CBC,
                            padding: CryptoJS.pad.Pkcs7
                        });

                    document.getElementById("<%=HDpanno.ClientID %>").value = encryptedpassword;
                    //document.getElementById("<%=txt_pan_no.ClientID %>").value = encryptedpassword;
                }
            });
        }
    }
</script>