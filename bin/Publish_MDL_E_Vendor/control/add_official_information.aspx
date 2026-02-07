<%@ Page Language="C#" MasterPageFile="~/Publish_MDL_E_Vendor/control/MasterPage.master" AutoEventWireup="true"
    ValidateRequest="false" CodeFile="add_official_information.aspx.cs" Inherits="control_add_official_information"
    Title="Add Official Information :: Vendor Registration :: Mazagon Dock Limited" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Add Official Information :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/according.css" rel="stylesheet" type="text/css" />
    <link href="../css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../js/jquery.min.js"></script>

    <script src="../js/jqueryslidemenu_control.js" type="text/javascript"></script>

    <!-- according menu -->

    <script type="text/javascript" src="../js/according.js"></script>

    <script type="text/javascript" src="../js/datepicker.js"></script>

    <!-- according menu -->

    <script type="text/javascript">
        var GB_ROOT_DIR = "./greybox/";
    </script>

    <script type="text/javascript">
        function ChequarSelecciondeTipoModificacion(source, args) {
            var chkListaTipoModificaciones = document.getElementById('<%= chkb_nature_of_Business.ClientID %>');
            var chkLista = chkListaTipoModificaciones.getElementsByTagName("input");
            for (var i = 0; i < chkLista.length; i++) {
                if (chkLista[i].checked) {
                    args.IsValid = true;
                    return;
                }
            }
            args.IsValid = false;
        } 
    </script>

    <script type="text/javascript">
        $(document).ready(function() {
            $('#ctl00_ContentPlaceHolder1_txt_exp_date').blur(function() {
                var sel_date = $('#ctl00_ContentPlaceHolder1_txt_exp_date').val();
                var follow_up_date = $('#ctl00_ContentPlaceHolder1_txt_reg_date').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "add_official_information.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function(msg) {
                            if (msg.d != '') {
                                alert('To date must be greater than from date');
                                $('#ctl00_ContentPlaceHolder1_txt_exp_date').val('');
                            }
                        },
                        failure: function(msg) {

                            alert(msg.d);
                        }
                    });
                }
            });

        });
    </script>

    <script type="text/javascript" src="../greybox/AJS.js"></script>

    <script type="text/javascript">
        function TextBoxMaxLength1(strInputText, strDisplayMsg, lngMaxLength) {
            var intMaxLength = new Number(lngMaxLength);
            if (strInputText.value.length > intMaxLength) {
                strInputText.value = strInputText.value.substring(0, intMaxLength);
            }
        }
    </script>

    <script type="text/javascript" src="../greybox/AJS_fx.js"></script>

    <script type="text/javascript" src="../greybox/gb_scripts.js"></script>

    <link href="../greybox/gb_styles.css" rel="stylesheet" type="text/css" media="all" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <<cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <!--#include file="inc/menu_control.asp" -->
    <div id="main-content">
        <div id="main-content-inner">
            <div class="content-grid">
                <fieldset>
                    <legend>Add Official Information </legend>
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td colspan="4" align="left" valign="middle">
                                &nbsp;
                                <asp:HiddenField ID="hfd_vendor_id" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td width="23%" align="right" valign="middle">
                                Vendor Code :<span class="star">*</span>
                            </td>
                            <td width="24%" align="left" valign="middle">
                                <asp:UpdatePanel ID="updatepanel4" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txt_vendor_code" class="width170" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="Requiredtxt_vendor_code" runat="server" ErrorMessage="Enter Vendor Code"
                                            ControlToValidate="txt_vendor_code">*</asp:RequiredFieldValidator>
                                        <cc1:FilteredTextBoxExtender ID="Filteredtxt_vendor_code" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                            InvalidChars="<>" TargetControlID="txt_vendor_code" FilterMode="InvalidChars">
                                        </cc1:FilteredTextBoxExtender>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddl_vendor_status" EventName="SelectedIndexChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                            <td align="right" valign="middle">
                                Vendor Size:<span class="star">*</span>
                            </td>
                            <td align="left" valign="middle">
                                <asp:DropDownList ID="ddl_vendor_size" runat="server" class="width170">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="Requiredddl_vendor_size" runat="server" ErrorMessage="Select Vendor Size"
                                    InitialValue="0" ControlToValidate="ddl_vendor_size">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle">
                                Nature of Business:<span class="star">*</span>
                            </td>
                            <td align="left" valign="middle">
                                <asp:UpdatePanel ID="updatepanel1" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:CheckBoxList ID="chkb_nature_of_Business" runat="server">
                                        </asp:CheckBoxList>
                                        <asp:CustomValidator ID="CustomValidator1" runat="server" ErrorMessage="Select Nature of Business"
                                            ClientValidationFunction="ChequarSelecciondeTipoModificacion">*</asp:CustomValidator>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="chkb_nature_of_Business" EventName="SelectedIndexChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                            <td align="right" valign="middle">
                                Vendor Status:<span class="star">*</span>
                            </td>
                            <td align="left" valign="middle">
                                <asp:DropDownList ID="ddl_vendor_status" runat="server" class="width170" OnSelectedIndexChanged="ddl_vendor_status_SelectedIndexChanged"
                                    AutoPostBack="True">
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="Req_ddl_vendor_status" runat="server" ErrorMessage="Select Vendor Status"
                                    InitialValue="0" ControlToValidate="ddl_vendor_status">*</asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="5">
                                <asp:UpdatePanel ID="updatepanel3" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                            <div id="tr_reject_remarks" runat="server">
                                                <td align="right" valign="middle">
                                                    Remarks:<span class="star">*</span>
                                                </td>
                                                <td colspan="2" align="left" valign="middle">
                                                    <asp:TextBox ID="txt_reject_remarks" runat="server" cols="50" Rows="2" class="width460"
                                                        Height="50px" onKeyUp="TextBoxMaxLength1(this, '', 1000)" TextMode="MultiLine"></asp:TextBox>
                                                    <cc1:FilteredTextBoxExtender ID="Filtered_txt_Password" runat="server" FilterType="Custom"
                                                        InvalidChars="<>" TargetControlID="txt_reject_remarks" FilterMode="InvalidChars">
                                                    </cc1:FilteredTextBoxExtender>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter Remarks"
                                                        ControlToValidate="txt_reject_remarks">*</asp:RequiredFieldValidator>
                                                </td>
                                                <td align="left" valign="middle">
                                                    &nbsp;
                                                </td>
                                            </div>
                                        </table>
                                        </td>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddl_vendor_status" EventName="SelectedIndexChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                        </tr>
                        <tr>
                            <td align="right" valign="middle">
                                Application for contract type
                            </td>
                            <td align="left" valign="middle">
                                <asp:DropDownList ID="ddl_contract_type" runat="server" class="width170">
                                </asp:DropDownList>
                            </td>
                            <td align="right" valign="middle">
                                DGSD Rate Contract
                            </td>
                            <td align="left" valign="middle">
                                <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal"
                                    Width="94px">
                                    <asp:ListItem Value="Y" Selected="True">Yes</asp:ListItem>
                                    <asp:ListItem Value="N">No</asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle">
                                QUA Accredance
                            </td>
                            <td align="left" valign="middle">
                                <asp:TextBox ID="txt_QUA_Accredance" class="width170" runat="server"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_QUA_Accredance" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                    InvalidChars="<>" TargetControlID="txt_QUA_Accredance" FilterMode="InvalidChars">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                            <td width="26%" align="right" valign="middle">
                                Registration Date:<span class="star">*</span>
                            </td>
                            <td width="27%" align="left" valign="middle">
                                <asp:UpdatePanel ID="update_panel_txt_reg_date" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txt_reg_date" runat="server" class="width170" AutoPostBack="True"
                                            OnTextChanged="txt_reg_date_TextChanged"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="Requiredtxt_reg_date" runat="server" ErrorMessage="Enter Registration Date"
                                            ControlToValidate="txt_reg_date">*</asp:RequiredFieldValidator>
                                        <cc1:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txt_reg_date"
                                            PopupButtonID="ImageButton3" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                        <cc1:MaskedEditExtender ID="MaskedEditExtender3" runat="server" Mask="99/99/9999"
                                            MaskType="Date" TargetControlID="txt_reg_date">
                                        </cc1:MaskedEditExtender>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="ddl_vendor_status" EventName="SelectedIndexChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle">
                                Expiry Date:<span class="star">*</span>
                            </td>
                            <td align="left" valign="middle">
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:TextBox ID="txt_exp_date" runat="server" class="width170"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="Requiredtxt_exp_date" runat="server" ErrorMessage="Enter Expiry Date"
                                            ControlToValidate="txt_exp_date">*</asp:RequiredFieldValidator>
                                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_exp_date"
                                            PopupButtonID="ImageButton1" Format="dd/MM/yyyy">
                                        </cc1:CalendarExtender>
                                        <cc1:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Mask="99/99/9999"
                                            MaskType="Date" TargetControlID="txt_exp_date">
                                        </cc1:MaskedEditExtender>
                                    </ContentTemplate>
                                    <Triggers>
                                        <asp:AsyncPostBackTrigger ControlID="txt_reg_date" EventName="TextChanged" />
                                        <asp:AsyncPostBackTrigger ControlID="ddl_vendor_status" EventName="SelectedIndexChanged" />
                                    </Triggers>
                                </asp:UpdatePanel>
                            </td>
                            <td colspan="2" width="26%" align="right" valign="middle">
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle">
                                &nbsp;
                            </td>
                            <td align="left" valign="middle">
                                &nbsp;
                            </td>
                            <td colspan="2" align="left" valign="middle">
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center" valign="middle">
                                <asp:Button ID="btn_submit" runat="server" class="button width88" Text="Save" OnClick="btn_submit_Click" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center" valign="middle">
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                    HeaderText="Below fields are mandatory to process your application" ShowSummary="False" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </div>
        </div>
    </div>
</asp:Content>
