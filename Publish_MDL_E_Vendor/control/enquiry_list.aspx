<%@ Page Language="C#" MasterPageFile="~/Publish_MDL_E_Vendor/control/MasterPage.master" AutoEventWireup="true"
    EnableEventValidation="false" ValidateRequest="false" CodeFile="enquiry_list.aspx.cs"
    Inherits="control_enquiry_list" Title="Enquiry List :: Vendor Registration :: Mazagon Dock Limited" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Enquiry List :: Vendor Registration :: Mazagon Dock Limited</title>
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!--#include file="inc/menu_control.asp" -->
    <div id="main-content">
        <div id="main-content-inner">
            <div class="content-grid">
                <div class="valid_box" runat="server" id="success" visible="false">
                    <asp:Label ID="lbl_success" runat="server"></asp:Label>
                </div>
                <div class="error_box" runat="server" id="error" visible="false">
                    <asp:Label ID="lbl_error" runat="server"></asp:Label>
                </div>
                <fieldset id="fieldset_search" runat="server">
                    <legend>Search </legend>
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td colspan="3" align="left" valign="middle">
                                &nbsp;
                                <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
                                </cc1:ToolkitScriptManager>
                            </td>
                        </tr>
                        <tr>
                            <td width="26%" align="right" valign="middle">
                                Search In :<span class="star">*</span>
                            </td>
                            <td width="59%" align="left" valign="middle">
                                <asp:DropDownList ID="ddl_search_by" runat="server" OnSelectedIndexChanged="ddl_search_by_SelectedIndexChanged">
                                    <asp:ListItem>Select</asp:ListItem>
                                    <asp:ListItem>Name</asp:ListItem>
                                    <asp:ListItem>Email</asp:ListItem>
                                    <asp:ListItem>Enquiry Date</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Search In"
                                    InitialValue="Select" ControlToValidate="ddl_search_by" ValidationGroup="search">*</asp:RequiredFieldValidator>
                                &nbsp;
                                <asp:TextBox ID="txt_search_by" onkeypress="validateKeypressemail();" MaxLength="100" autocomplete="off" runat="server" CssClass="width200"></asp:TextBox>
                                &nbsp;
                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_search_by" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                    InvalidChars="<,>" TargetControlID="txt_search_by" FilterMode="InvalidChars">
                                </cc1:FilteredTextBoxExtender>
                                <asp:Button ID="btn_submit" runat="server" Text="Search" CssClass="button width88"
                                    OnClick="btn_submit_Click" ValidationGroup="search" />
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                    HeaderText="Below fields are mandatory to process your application" ShowSummary="False"
                                    ValidationGroup="search" />
                            </td>
                            <td width="15%" align="left" valign="middle">
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <div class="flRight table_top_link">
                    <span class="download" id="Download" runat="server">
                        <asp:LinkButton ID="lbtn_download_excel" runat="server" CausesValidation="false"
                            OnClick="lbtn_download_excel_Click">Download to XLS</asp:LinkButton>
                        <br />
                        <br />
                    </span>
                    <asp:LinkButton ID="LNK_ALL" runat="server" CausesValidation="false" OnClick="LinkButton1_Click"
                        Font-Underline="True" ForeColor="#6666FF">View All Records</asp:LinkButton>
                </div>
                <div class="clear">
                </div>
                <asp:UpdatePanel ID="updatepanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:GridView ID="GridView1" runat="server" Width="100%" border="1" CellSpacing="0"
                            CellPadding="5" CssClass="table-list" AutoGenerateColumns="False" OnRowDataBound="GridView1_RowDataBound"
                            OnRowCommand="GridView1_RowCommand">
                            <Columns>
                                <asp:TemplateField HeaderText="Sr.No" HeaderStyle-Width="3%" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_SRNo" runat="server" Visible="true"></asp:Label>
                                        <asp:Label ID="SRL" runat="server" Text=' <%# Container.DataItemIndex+1 %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Company Name" HeaderStyle-Width="20%" HeaderStyle-HorizontalAlign="left"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_name" runat="server" Text='<%# Eval("login_vendor_company_name") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top" Width="20%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Email" HeaderStyle-Width="15%" HeaderStyle-HorizontalAlign="left"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <a href="mailto:'<%# Eval("login_user_name") %>'" class="link">
                                            <asp:Label ID="lbl_email" runat="server" Text='<%# Eval("login_user_name") %>'></asp:Label></a>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top" Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Query / Feedback" HeaderStyle-Width="45%" HeaderStyle-HorizontalAlign="left"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_query" runat="server" Text='<%# Eval("Enquiry_question") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top" Width="45%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Enquiry Added" HeaderStyle-Width="45%" HeaderStyle-HorizontalAlign="left"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Enquiry_date" runat="server" Text='<%# Eval("Enquiry_date") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top" Width="45%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Action" HeaderStyle-Width="12%" HeaderStyle-HorizontalAlign="left"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <table width="100%">
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lbl_del_sts" runat="server" Visible="false" Text='<%# Eval("Enquiry_del_status") %>'></asp:Label>
                                                    <asp:Label ID="lbl_ans_sts" runat="server" Visible="false" Text='<%# Eval("Enquiry_Ans_Status") %>'></asp:Label>
                                                    <asp:ImageButton ID="ibtn_answer" runat="server" Width="15px" CausesValidation="false"
                                                        CommandArgument='<%#Eval("Enquiry_id") %>' CommandName="Answer" />
                                                </td>
                                                <td>
                                                    <asp:ImageButton ID="ibtn_delete" runat="server" Width="15px" CausesValidation="false"
                                                        CommandArgument='<%#Eval("Enquiry_id") %>' ImageUrl="../images/icon_delete.jpg"
                                                        ToolTip="Delete" OnClick="ibtn_delete_Click" />
                                                </td>
                                            </tr>
                                        </table>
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
                        <asp:AsyncPostBackTrigger ControlID="GridView1" EventName="RowDataBound" />
                    </Triggers>
                </asp:UpdatePanel>
                <div class="ListFooter" id="dv_paging" runat="server">
                    <table cellspacing="0" cellpadding="0" border="0" width="100%">
                        <tbody>
                            <tr>
                                <td align="left" valign="top">
                                </td>
                                <td align="right" valign="middle">
                                    <table cellspacing="0" cellpadding="3" border="0">
                                        <tbody>
                                            <tr>
                                                <td align="left" valign="middle">
                                                    Go to :
                                                </td>
                                                <td align="left" valign="middle">
                                                    <span class="pagination_controls">
                                                        <asp:UpdatePanel ID="updatepanel2" runat="server" UpdateMode="Conditional">
                                                            <ContentTemplate>
                                                                <asp:TextBox ID="txt_row_start" runat="server" Text="1" CssClass="text" AutoPostBack="true"
                                                                    onkeyup="keyUP(event.keyCode)" onkeydown="return isNumeric(event.keyCode);" Width="50px"
                                                                    size="5" OnTextChanged="txt_row_start_TextChanged" MaxLength="3"></asp:TextBox>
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
                                                    </span>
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
                                                    <asp:ImageButton ID="ibtn_previous" runat="server" Width="28" ImageUrl="../images/button_arrow_left.jpg"
                                                        OnClick="ibtn_previous_Click" ToolTip="Previous" />
                                                </td>
                                                <td align="left" valign="middle">
                                                    <asp:UpdatePanel ID="updatepanel4" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <asp:ImageButton ID="ibtn_next" runat="server" Width="28" ImageUrl="../images/button_arrow_right.jpg"
                                                                OnClick="ibtn_next_Click" ToolTip="Next" />
                                                        </ContentTemplate>
                                                        <Triggers>
                                                            <asp:AsyncPostBackTrigger ControlID="txt_row_start" EventName="TextChanged" />
                                                            <asp:AsyncPostBackTrigger ControlID="ibtn_next" EventName="click" />
                                                            <asp:AsyncPostBackTrigger ControlID="ibtn_previous" EventName="click" />
                                                            <asp:AsyncPostBackTrigger ControlID="ddl_show_rows" EventName="selectedindexchanged" />
                                                        </Triggers>
                                                    </asp:UpdatePanel>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
                <asp:GridView ID="Grid_excel" runat="server" Width="100%" border="1" CellSpacing="0"
                    CellPadding="5" CssClass="table-list" AutoGenerateColumns="False" OnRowDataBound="GridView1_RowDataBound"
                    OnRowCommand="GridView1_RowCommand" Visible="false">
                    <Columns>
                        <asp:TemplateField HeaderText="Sr.No" HeaderStyle-Width="3%" HeaderStyle-HorizontalAlign="Center"
                            ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lbl_SRNo" runat="server" Visible="true"></asp:Label>
                                <asp:Label ID="SRL" runat="server" Text=' <%# Container.DataItemIndex+1 %>' Visible="false"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Company Name" HeaderStyle-Width="20%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_name" runat="server" Text='<%# Eval("login_vendor_company_name") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top" Width="20%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Email" HeaderStyle-Width="15%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_email" runat="server" Text='<%# Eval("login_user_name") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top" Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Query / Feedback" HeaderStyle-Width="45%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_query" runat="server" Text='<%# Eval("Enquiry_question") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top" Width="45%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Enquiry Added" HeaderStyle-Width="45%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Enquiry_date" runat="server" Text='<%# Eval("Enquiry_date") %>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top" Width="45%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Action" HeaderStyle-Width="12%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <table width="100%">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lbl_del_sts" runat="server" Visible="false" Text='<%# Eval("Enquiry_del_status") %>'></asp:Label>
                                            <asp:Label ID="lbl_ans_sts" runat="server" Visible="false" Text='<%# Eval("Enquiry_Ans_Status") %>'></asp:Label>
                                            <asp:ImageButton ID="ibtn_answer" runat="server" Width="15px" CausesValidation="false"
                                                CommandArgument='<%#Eval("Enquiry_id") %>' CommandName="Answer" />
                                        </td>
                                        <td>
                                            <asp:ImageButton ID="ibtn_delete" runat="server" Width="15px" CausesValidation="false"
                                                CommandArgument='<%#Eval("Enquiry_id") %>' ImageUrl="~/images/icon_delete.jpg"
                                                OnClick="ibtn_delete_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" VerticalAlign="Top" Width="3%" />
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <div class="clear">
                </div>
            </div>
        </div>
    </div>
</asp:Content>
