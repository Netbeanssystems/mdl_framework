<%@ Page Language="C#" MasterPageFile="~/Publish_MDL_E_Vendor/control/MasterPage.master" AutoEventWireup="true" ValidateRequest="false"
    CodeFile="vendor_size.aspx.cs" Inherits="control_vendor_size" EnableEventValidation="false"
    Title="Vendor Size :: Vendor Registration :: Mazagon Dock Limited" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Vendor Size :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/according.css" rel="stylesheet" type="text/css" />
    <link href="../css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../../js/Validation/Validation.js"></script>
    <script type="text/javascript" src="../js/jquery.min.js"></script>

    <script src="../js/jqueryslidemenu_control.js" type="text/javascript"></script>

    <!-- according menu -->

    <script type="text/javascript" src="../js/according.js"></script>

    <script type="text/javascript" src="../js/datepicker.js"></script>

    <!-- according menu -->
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!--#include file="inc/menu_control.asp" -->
    <div id="main-content">
    <%--    <asp:UpdatePanel ID="updatepanel4" runat="server" UpdateMode="Conditional">
            <ContentTemplate>--%>
                <div id="main-content-inner">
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
                            <legend>Vendor Size </legend>
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <tr valign="middle">
                                    <td colspan="4" align="center" height="15">
                                    </td>
                                </tr>
                                <tr valign="middle">
                                    <td width="28%" align="right">
                                        Vendor Size&nbsp;
                                    </td>
                                    <td width="35%" align="left">
                                        <asp:TextBox ID="txt_vendor_size" runat="server" onkeypress="validateKeypressAllSymbol();" MaxLength="40" class="width300"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                            InvalidChars="<,>" TargetControlID="txt_vendor_size" FilterMode="InvalidChars">
                                        </cc1:FilteredTextBoxExtender>
                                        <asp:RequiredFieldValidator ID="Req_txt_vendor_size" runat="server" ErrorMessage="Enter Vendor Size"
                                            ControlToValidate="txt_vendor_size">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td width="37%" colspan="2" align="left">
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
                    <%--    <asp:UpdatePanel ID="updatepanel1" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>--%>
                                <asp:GridView ID="Gd_Vendor_Size" runat="server" Width="100%" CellSpacing="0" CellPadding="5"
                                    class="table-list" AutoGenerateColumns="False" OnRowDataBound="Gd_Vendor_Size_RowDataBound">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sr. No." HeaderStyle-Width="4%" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_SRNo" runat="server" Visible="true"></asp:Label>
                                                <asp:Label ID="SRL" runat="server" Text=' <%# Container.DataItemIndex+1 %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Vendor Size" HeaderStyle-Width="15%" HeaderStyle-HorizontalAlign="left"
                                            HeaderStyle-VerticalAlign="top">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Vendor_Size" runat="server" Text='<%#Eval("vendor_size_name") %>'></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top" Width="58%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Action" HeaderStyle-Width="15%" HeaderStyle-HorizontalAlign="left"
                                            HeaderStyle-VerticalAlign="top">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="ibtn_edit" runat="server" Width="15px" CausesValidation="false"
                                                    CommandArgument='<%#Eval("vendor_size_id") %>' ImageUrl="../images/icon_edit.jpg"
                                                    OnClick="ibtn_edit_Click" />
                                                <asp:ImageButton ID="ibtn_delete" runat="server" Width="15px" CausesValidation="false"
                                                    CommandArgument='<%#Eval("vendor_size_id") %>'  ImageUrl="../images/icon_delete.jpg"
                                                    OnClick="ibtn_delete_Click" />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top" Width="3%" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                          <%--  </ContentTemplate>
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="txt_row_start" EventName="TextChanged" />
                                <asp:AsyncPostBackTrigger ControlID="ibtn_next" EventName="click" />
                                <asp:AsyncPostBackTrigger ControlID="ibtn_previous" EventName="click" />
                                <asp:AsyncPostBackTrigger ControlID="ddl_show_rows" EventName="selectedindexchanged" />
                            </Triggers>
                        </asp:UpdatePanel>--%>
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
          <%--  </ContentTemplate>           
        </asp:UpdatePanel>--%>
    </div>
</asp:Content>
