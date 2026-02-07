<%@ Page Language="C#" MasterPageFile="~/Publish_MDL_E_Vendor/control/MasterPage.master" AutoEventWireup="true"
    ValidateRequest="false" CodeFile="industry_type.aspx.cs" Inherits="control_industry_type"
    EnableEventValidation="false" Title="Industry Type :: Vendor Registration :: Mazagon Dock Limited" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Industry Type :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/according.css" rel="stylesheet" type="text/css" />
    <link href="../css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../js/jquery.min.js"></script>

    <script src="../js/jqueryslidemenu_control.js" type="text/javascript"></script>

    <!-- according menu -->

    <script type="text/javascript" src="../js/according.js"></script>

    <script type="text/javascript" src="../js/datepicker.js"></script>

    <script type="text/javascript">
        function ChequarSelecciondeTipoModificacion(source, args) {
            var chkListaTipoModificaciones = document.getElementById('<%= chk_vendor_list.ClientID %>');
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

    <!-- according menu -->
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!--#include file="inc/menu_control.asp" -->
    <div id="main-content">
        <div id="main-content-inner">
            <div class="content-grid">
                <div class="content-grid">
                    <div class="valid_box" runat="server" id="success" visible="false">
                        <asp:Label ID="lbl_success" runat="server"></asp:Label>
                    </div>
                    <div class="error_box" runat="server" id="error" visible="false">
                        <asp:Label ID="lbl_error" runat="server"></asp:Label>
                    </div>
                    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
                    </cc1:ToolkitScriptManager>
                    <fieldset>
                        <legend>Industry Type</legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr valign="middle">
                                <td colspan="4" align="center" height="15">
                                </td>
                            </tr>
                            <tr>
                                <td width="30%" align="right" valign="top">
                                    Type of Vendor
                                    <asp:CustomValidator ID="CustomValidator1" runat="server" ErrorMessage="Select Type of Vendor"
                                        ClientValidationFunction="ChequarSelecciondeTipoModificacion">*</asp:CustomValidator>
                                </td>
                                <td colspan="2" align="left" valign="top">
                                    <asp:CheckBoxList ID="chk_vendor_list" runat="server">
                                    </asp:CheckBoxList>
                                </td>
                                <td width="25%" align="right" valign="middle">
                                </td>
                            </tr>
                            <tr valign="middle">
                                <td width="30%" align="right" valign="middle">
                                    Type of Industry
                                </td>
                                <td width="35%" align="left" valign="middle">
                                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                        <tr>
                                            <td>
                                                <asp:TextBox ID="txt_type_industry" onkeypress="validateKeypressAllSymbol();" MaxLength="50" runat="server" class="width300"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_txt_type_industry" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                                    InvalidChars="<,>" TargetControlID="txt_type_industry" FilterMode="InvalidChars">
                                                </cc1:FilteredTextBoxExtender>
                                                <asp:RequiredFieldValidator ID="Req_txt_type_industry" runat="server" ErrorMessage="Enter Type of Industry"
                                                    ControlToValidate="txt_type_industry">*</asp:RequiredFieldValidator>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td colspan="2" align="left" valign="middle">
                                    <asp:Button ID="btn_submit" runat="server" class="button width88" Text="Add" OnClick="btn_submit_Click" />
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <div class="flRight table_top_link">
                        <span class="download">
                            <asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click"
                                CausesValidation="false">Download to XLS</asp:LinkButton>
                        </span>
                    </div>
                    <div class="clear">
                    </div>
                    <asp:UpdatePanel ID="updatepanel1" runat="server" UpdateMode="Conditional">
                        <ContentTemplate>
                            <asp:GridView ID="Gd_Industry_Type" runat="server" Width="100%" CellSpacing="0" CellPadding="5"
                                class="table-list" AutoGenerateColumns="False" OnRowDataBound="Gd_Industry_Type_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr. No" HeaderStyle-Width="3%" HeaderStyle-HorizontalAlign="Center"
                                        ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_SRNo" runat="server" Visible="true"></asp:Label>
                                            <asp:Label ID="SRL" runat="server" Text=' <%# Container.DataItemIndex+1 %>' Visible="false"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Type of Industry" HeaderStyle-Width="11%" HeaderStyle-HorizontalAlign="left"
                                        HeaderStyle-VerticalAlign="top">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Type_of_Industry" runat="server" Text='<%#Eval("industry_type_name") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top" Width="11%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Action" HeaderStyle-Width="3%" HeaderStyle-HorizontalAlign="left"
                                        HeaderStyle-VerticalAlign="top">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="ibtn_edit" runat="server" Width="15px" CausesValidation="false"
                                                CommandArgument='<%#Eval("industry_type_id") %>' ImageUrl="../images/icon_edit.jpg"
                                                OnClick="ibtn_edit_Click" />
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top" Width="3%" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="txt_row_start" EventName="TextChanged" />
                            <asp:AsyncPostBackTrigger ControlID="ibtn_next" EventName="click" />
                            <asp:AsyncPostBackTrigger ControlID="ibtn_previous" EventName="click" />
                            <asp:AsyncPostBackTrigger ControlID="ddl_show_rows" EventName="selectedindexchanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                    <div id="paging" runat="server">
                        <table cellspacing="0" cellpadding="3" border="0" align="right">
                            <tbody>
                                <tr>
                                    <td align="left" valign="middle">
                                        Go to :
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:UpdatePanel ID="updatepanel2" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:TextBox ID="txt_row_start" runat="server" Text="1" CssClass="text" AutoPostBack="true"
                                                    Width="50px" MaxLength="3" OnTextChanged="txt_row_start_TextChanged"></asp:TextBox>
                                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers"
                                                    TargetControlID="txt_row_start">
                                                </cc1:FilteredTextBoxExtender>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="txt_row_start" EventName="TextChanged" />
                                                <asp:AsyncPostBackTrigger ControlID="ibtn_next" EventName="click" />
                                                <asp:AsyncPostBackTrigger ControlID="ibtn_previous" EventName="click" />
                                                <asp:AsyncPostBackTrigger ControlID="ddl_show_rows" EventName="selectedindexchanged" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td align="left" valign="middle">
                                        Show rows:
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:DropDownList ID="ddl_show_rows" runat="server" Width="50px" AutoPostBack="True"
                                            OnSelectedIndexChanged="ddl_show_rows_SelectedIndexChanged">
                                            <asp:ListItem Selected="True" Text="10" Value="10"></asp:ListItem>
                                            <asp:ListItem Text="25" Value="25"></asp:ListItem>
                                            <asp:ListItem Text="50" Value="50"></asp:ListItem>
                                            <asp:ListItem Text="100" Value="100"></asp:ListItem>
                                            <asp:ListItem Text="250" Value="250"></asp:ListItem>
                                            <asp:ListItem Text="500" Value="500"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:UpdatePanel ID="updatepanel3" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <asp:Label ID="lbl_pageindex" runat="server" Text="1"></asp:Label>
                                                -
                                                <asp:Label ID="lbl_pagesize" runat="server" Text="10"></asp:Label>
                                                <asp:Label ID="lbl_total_records" runat="server" Text="of 83"></asp:Label>
                                            </ContentTemplate>
                                            <Triggers>
                                                <asp:AsyncPostBackTrigger ControlID="txt_row_start" EventName="TextChanged" />
                                                <asp:AsyncPostBackTrigger ControlID="ibtn_next" EventName="click" />
                                                <asp:AsyncPostBackTrigger ControlID="ibtn_previous" EventName="click" />
                                                <asp:AsyncPostBackTrigger ControlID="ddl_show_rows" EventName="selectedindexchanged" />
                                            </Triggers>
                                        </asp:UpdatePanel>
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:ImageButton ID="ibtn_previous" runat="server" CausesValidation="false" Width="28"
                                            ImageUrl="../images/button_arrow_left.jpg" OnClick="ibtn_previous_Click" />
                                    </td>
                                    <td align="left" valign="middle">
                                        <asp:ImageButton ID="ibtn_next" runat="server" Width="28" CausesValidation="false"
                                            ImageUrl="../images/button_arrow_right.jpg" OnClick="ibtn_next_Click" />
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                    <div class="clear">
                    </div>
                </div>
                <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="True"
                    ShowSummary="False" />
            </div>
        </div>
</asp:Content>
