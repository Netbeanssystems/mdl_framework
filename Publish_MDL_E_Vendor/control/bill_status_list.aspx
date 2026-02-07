<%@ Page Language="C#" MasterPageFile="~/Publish_MDL_E_Vendor/control/MasterPage.master" AutoEventWireup="true"
    ValidateRequest="false" CodeFile="bill_status_list.aspx.cs" Inherits="control_bill_status_list"
    EnableEventValidation="false" Title="Bill Status :: Vendor Registration :: Mazagon Dock Limited" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Bill Status :: Vendor Registration :: Mazagon Dock Limited</title>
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
                <fieldset>
                    <legend>Search </legend><span class="flRight"><a class="addbtn fr" href="bill_status_add.aspx">
                        &nbsp;</a> </span>
                    <div class="clear">
                    </div>
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td colspan="3" align="left" valign="middle">
                                <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
                                </cc1:ToolkitScriptManager>
                                &nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td width="26%" align="right" valign="middle">
                                Search In :<span class="star">*</span>
                            </td>
                            <td width="59%" align="left" valign="top">
                                <asp:DropDownList ID="ddl_search_by" runat="server" OnSelectedIndexChanged="ddl_search_by_SelectedIndexChanged"
                                    AutoPostBack="True">
                                    <asp:ListItem>Select</asp:ListItem>
                                    <asp:ListItem>Vendor Code</asp:ListItem>
                                    <asp:ListItem>Vendor Invoice No</asp:ListItem>
                                    <asp:ListItem>Purchase Order No</asp:ListItem>
                                    <asp:ListItem>SAP Invoice No</asp:ListItem>
                                    <asp:ListItem>Clearing Document No</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Search In"
                                    InitialValue="Select" ControlToValidate="ddl_search_by" ValidationGroup="search">*</asp:RequiredFieldValidator>
                                &nbsp;
                                <asp:TextBox ID="txt_search_by" onkeypress="validateKeypressemail();" MaxLength="100" autocomplete="off" runat="server" CssClass="width200"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Search criteria"
                                    ControlToValidate="txt_search_by" ValidationGroup="search">*</asp:RequiredFieldValidator>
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
                            <td width="15%" align="left" valign="middle" id="td_download_to_excel" runat="server">
                                <span class="download">
                                    <asp:LinkButton ID="lbtn_downloadExcel" runat="server" OnClick="lbtn_downloadExcel_Click"
                                        CausesValidation="false">Download to XLS</asp:LinkButton></span>
                                <br />
                                <br />
                                <asp:LinkButton ID="LNK_ALL" runat="server" CausesValidation="false" OnClick="LinkButton1_Click"
                                    Font-Underline="True" ForeColor="#6666FF">View All Records</asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <asp:UpdatePanel ID="updatepanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:GridView ID="GridView1" runat="server" Width="100%" border="1" CellSpacing="0"
                            CellPadding="5" CssClass="table-list" AutoGenerateColumns="False" OnRowDataBound="GridView1_RowDataBound"
                            OnSorting="GridView1_Sorting" AllowSorting="true">
                            <Columns>
                                <asp:TemplateField HeaderText="Sr.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_SRNo" runat="server" Visible="true"></asp:Label>
                                        <asp:Label ID="SRL" runat="server" Text=' <%# Container.DataItemIndex+1 %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor Code" HeaderStyle-Width="11%" HeaderStyle-HorizontalAlign="Center"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_vendor_code" runat="server" Text='<%# Eval("Excel_vendor_code") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Section Code" HeaderStyle-Width="23%" HeaderStyle-HorizontalAlign="Center"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_sec_code" runat="server" Text='<%# Eval("Excel_sec_code") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Discipline" HeaderStyle-Width="9%" HeaderStyle-HorizontalAlign="Center"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Discipline" runat="server" Text='<%# Eval("Excel_discipline") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor Invoice No." HeaderStyle-Width="12%" HeaderStyle-HorizontalAlign="Center"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_vendor_invoice_no" runat="server" Text='<%# Eval("Excel_vendor_invoice_no") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor Invoice Date" HeaderStyle-Width="11%" HeaderStyle-HorizontalAlign="Center"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_vendor_invoice_date" runat="server" Text='<%# Eval("Excel_invoice_date") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Purchase Order No." HeaderStyle-Width="13%" HeaderStyle-HorizontalAlign="Center"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_purchase_order_no" runat="server" Text='<%# Eval("Excel_P_O_No") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="SAP Invoice No." HeaderStyle-Width="8%" HeaderStyle-HorizontalAlign="Center"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_sap_invoice_no" runat="server" Text='<%# Eval("Excel_sap_invoice_no") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Receipt Date" HeaderStyle-Width="7%" HeaderStyle-HorizontalAlign="Center"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_receipt_date" runat="server" Text='<%# Eval("Excel_receipt_date") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Clearing Document No." HeaderStyle-Width="6%" HeaderStyle-HorizontalAlign="Center"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_clrng_doc_no" runat="server" Text='<%# Eval("Excel_clrng_doc_no") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Clearing Document Date" HeaderStyle-Width="6%" HeaderStyle-HorizontalAlign="Center"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_clrng_doc_date" runat="server" Text='<%# Eval("Excel_clrng_doc_date") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Paid Amount (INR)" HeaderStyle-Width="6%" HeaderStyle-HorizontalAlign="Center"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_amt" runat="server" Text='<%# Eval("Excel_amount") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Status" HeaderStyle-Width="6%" HeaderStyle-HorizontalAlign="Center"
                                    HeaderStyle-VerticalAlign="top">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_sts" runat="server" Text='<%# Eval("Excel_status") %>'></asp:Label>
                                    </ItemTemplate>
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
                                                <asp:UpdatePanel ID="updatepanel5" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                    <asp:DropDownList ID="ddl_show_rows" runat="server" Width="50px" AutoPostBack="True"
                                                        OnSelectedIndexChanged="ddl_show_rows_SelectedIndexChanged">
                                                        <asp:ListItem Selected="True" Text="10" Value="10"></asp:ListItem>
                                                        <asp:ListItem Text="25" Value="25"></asp:ListItem>
                                                        <asp:ListItem Text="50" Value="50"></asp:ListItem>
                                                        <asp:ListItem Text="100" Value="100"></asp:ListItem>
                                                        <asp:ListItem Text="250" Value="250"></asp:ListItem>
                                                        <asp:ListItem Text="500" Value="500"></asp:ListItem>
                                                        <asp:ListItem Text="1000" Value="1000"></asp:ListItem>
                                                    </asp:DropDownList>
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
                                                 <asp:UpdatePanel ID="updatepanel6" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                    <asp:ImageButton ID="ibtn_previous" runat="server" Width="28" ImageUrl="../images/button_arrow_left.jpg"
                                                        OnClick="ibtn_previous_Click" ToolTip="Previous" />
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
                <asp:GridView ID="Grid_Excel" runat="server" Width="100%" border="1" CellSpacing="0"
                    Visible="false" CellPadding="5" CssClass="table-list" AutoGenerateColumns="False"
                    OnRowDataBound="GridView1_RowDataBound">
                    <Columns>
                        <asp:TemplateField HeaderText="Sr.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lbl_SRNo" runat="server" Visible="true"></asp:Label>
                                <asp:Label ID="SRL" runat="server" Text=' <%# Container.DataItemIndex+1 %>' Visible="false"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Vendor Code" HeaderStyle-Width="11%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_vendor_code" runat="server" Text='<%# Eval("Excel_vendor_code") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Section Code" HeaderStyle-Width="23%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_sec_code" runat="server" Text='<%# Eval("Excel_sec_code") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Discipline" HeaderStyle-Width="9%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Discipline" runat="server" Text='<%# Eval("Excel_discipline") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Vendor Invoice No." HeaderStyle-Width="12%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_vendor_invoice_no" runat="server" Text='<%# Eval("Excel_vendor_invoice_no") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Vendor Invoice Date" HeaderStyle-Width="11%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_vendor_invoice_date" runat="server" Text='<%# Eval("Excel_invoice_date") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Purchase Order No." HeaderStyle-Width="13%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_purchase_order_no" runat="server" Text='<%# Eval("Excel_P_O_No") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="SAP Invoice No." HeaderStyle-Width="8%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_sap_invoice_no" runat="server" Text='<%# Eval("Excel_sap_invoice_no") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Receipt Date" HeaderStyle-Width="7%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_receipt_date" runat="server" Text='<%# Eval("Excel_receipt_date") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Clearing Document No." HeaderStyle-Width="6%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_clrng_doc_no" runat="server" Text='<%# Eval("Excel_clrng_doc_no") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Clearing Document Date" HeaderStyle-Width="6%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_clrng_doc_date" runat="server" Text='<%# Eval("Excel_clrng_doc_date") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Amount" HeaderStyle-Width="6%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_amt" runat="server" Text='<%# Eval("Excel_amount") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Status" HeaderStyle-Width="6%" HeaderStyle-HorizontalAlign="left"
                            HeaderStyle-VerticalAlign="top">
                            <ItemTemplate>
                                <asp:Label ID="lbl_sts" runat="server" Text='<%# Eval("Excel_status") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <div id="dv_norecord" runat="server" visible="false">
                    <asp:Label ID="lbl_norecords" runat="server" Text="No Such Record Found" Font-Bold="True"
                        ForeColor="#6666FF"></asp:Label>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
