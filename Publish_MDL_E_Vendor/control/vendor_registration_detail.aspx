<%@ Page Title="Vendor Registration List:: Vendor Registration :: Mazagon Dock Limited" Language="C#" MasterPageFile="~/Publish_MDL_E_Vendor/control/MasterPage.master" AutoEventWireup="true" CodeFile="vendor_registration_detail.aspx.cs" Inherits="Publish_MDL_E_Vendor_control_vendor_registration_detail" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Vendor List :: Vendor Registration :: Mazagon Dock Limited</title>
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
        $(document).ready(function () {
            $('#ctl00_ContentPlaceHolder1_txt_reg_to').blur(function () {
                var sel_date = $('#ctl00_ContentPlaceHolder1_txt_reg_to').val();
                var follow_up_date = $('#ctl00_ContentPlaceHolder1_txt_reg_from').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "Vendor_list.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != '') {
                                alert('To date must be greater than from date');
                                $('#ctl00_ContentPlaceHolder1_txt_reg_to').val('');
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
            $('#ctl00_ContentPlaceHolder1_txt_exp_to').blur(function () {
                var sel_date = $('#ctl00_ContentPlaceHolder1_txt_exp_to').val();
                var follow_up_date = $('#ctl00_ContentPlaceHolder1_txt_exp_from').val();

                if (sel_date != '') {
                    $.ajax({
                        type: "POST",
                        url: "Vendor_list.aspx/DateCheck",
                        data: "{'sel_date': '" + sel_date + "',follow_up_date:'" + follow_up_date + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d != '') {
                                alert('To date must be greater than from date');
                                $('#ctl00_ContentPlaceHolder1_txt_exp_to').val('');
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

    <style type="text/css">
        .style1 {
            width: 301px;
        }

        .style2 {
            width: 15%;
        }
    </style>
    <link media="screen" rel="stylesheet" href="colorbox/colorbox.css" />

<%--    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.4.4/jquery.min.js"></script>--%>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.4.4/jquery.min.js" integrity="sha384-4sWHYQI7C0ZkvmEha8XCmcheuKUQ8n6YpszXRw68iKeWkPffjvMg0AR9YOC3ZN7Q" crossorigin="anonymous"></script>

    <script src="colorbox/jquery.colorbox.js"></script>

    <script>
        $(document).ready(function () {
            //Examples of how to assign the ColorBox event to elements
            $("a[rel='example1']").colorbox();
            $("a[rel='example2']").colorbox({ transition: "fade" });
            $("a[rel='example3']").colorbox({ transition: "none", width: "75%", height: "75%" });
            $("a[rel='example4']").colorbox({ slideshow: true });
            $(".example5").colorbox();
            $(".example6").colorbox({ iframe: true, innerWidth: 425, innerHeight: 344 });
            $(".example7").colorbox({ width: "80%", height: "80%", iframe: true });
            $(".example8").colorbox({ width: "50%", inline: true, href: "#inline_example1" });
            $(".example9").colorbox({
                onOpen: function () { alert('onOpen: colorbox is about to open'); },
                onLoad: function () { alert('onLoad: colorbox has started to load the targeted content'); },
                onComplete: function () { alert('onComplete: colorbox has displayed the loaded content'); },
                onCleanup: function () { alert('onCleanup: colorbox has begun the close process'); },
                onClosed: function () { alert('onClosed: colorbox has completely closed'); }
            });

            //Example of preserving a JavaScript event for inline calls.
            $("#click").click(function () {
                $('#click').css({ "background-color": "#f00", "color": "#fff", "cursor": "inherit" }).text("Open this window again and this message will still be here.");
                return false;
            });
        });
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!--#include file="inc/menu_control.asp" -->
    <div id="main-content">
        <div id="main-content-inner">
            <div class="content-grid">
                <div class="valid_box" runat="server" id="success" visible="false">
                    <asp:Label ID="lbl_success" runat="server"></asp:Label>
                </div>
                <fieldset>
                    <legend>Vendor Registration List </legend>
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr>
                            <td colspan="4" align="left" valign="middle"></td>
                        </tr>
                        <tr>
                            <td width="22%" align="right" valign="middle">Search In
                            </td>
                            <td colspan="3" align="left" valign="middle">
                                <asp:DropDownList ID="ddl_search_in" runat="server" class="width206">
                                    <asp:ListItem Value="0" Text="Select" Selected="True"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Vendor Code"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Vendor Name"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="Login Email"></asp:ListItem>
                                </asp:DropDownList>
                                &nbsp;
                                <asp:TextBox ID="txt_search_in" runat="server" onkeypress="validateKeypressemail();" MaxLength="100" autocomplete="off" class="width200"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="Filteredtxt_search_in" runat="server" FilterType="Custom,UppercaseLetters,LowercaseLetters"
                                    InvalidChars="<,>" TargetControlID="txt_search_in" FilterMode="InvalidChars">
                                </cc1:FilteredTextBoxExtender>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle">Vendor Type
                            </td>
                            <td align="left" valign="middle" class="style1">
                                <asp:DropDownList ID="ddl_vendor_type" runat="server" class="width206">
                                </asp:DropDownList>
                            </td>
                            <td align="right" valign="middle" class="style2">Nature of Business
                            </td>
                            <td width="32%" align="left" valign="middle">
                                <asp:DropDownList ID="ddl_nature_business" runat="server" class="width206">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle">Date of Registration
                            </td>
                            <td align="left" valign="middle" class="style1">
                                <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
                                </cc1:ToolkitScriptManager>
                                From
                                <asp:TextBox ID="txt_reg_from" runat="server" class="width88"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txt_reg_from"
                                    PopupButtonID="ImageButton3" Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>
                                <cc1:MaskedEditExtender ID="MaskedEditExtender3" runat="server" Mask="99/99/9999"
                                    MaskType="Date" TargetControlID="txt_reg_from">
                                </cc1:MaskedEditExtender>
                                To
                                <asp:TextBox ID="txt_reg_to" runat="server" class="width88"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_reg_to"
                                    PopupButtonID="ImageButton1" Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>
                                <cc1:MaskedEditExtender ID="MaskedEditExtender1" runat="server" Mask="99/99/9999"
                                    MaskType="Date" TargetControlID="txt_reg_to">
                                </cc1:MaskedEditExtender>
                            </td>
                            <td align="right" valign="middle" class="style2">Expiry Date
                            </td>
                            <td align="left" valign="middle">From
                                <asp:TextBox ID="txt_exp_from" runat="server" class="width88"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txt_exp_from"
                                    PopupButtonID="ImageButton2" Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>
                                <cc1:MaskedEditExtender ID="MaskedEditExtender2" runat="server" Mask="99/99/9999"
                                    MaskType="Date" TargetControlID="txt_exp_from">
                                </cc1:MaskedEditExtender>
                                To
                                <asp:TextBox ID="txt_exp_to" runat="server" class="width88"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalendarExtender4" runat="server" TargetControlID="txt_exp_to"
                                    PopupButtonID="ImageButton4" Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>
                                <cc1:MaskedEditExtender ID="MaskedEditExtender4" runat="server" Mask="99/99/9999"
                                    MaskType="Date" TargetControlID="txt_exp_to">
                                </cc1:MaskedEditExtender>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle">Vendor Status
                            </td>
                            <td align="left" valign="middle" class="style1">
                                <asp:DropDownList ID="ddl_vendor_sts" runat="server" class="width206">
                                </asp:DropDownList>
                            </td>
                            <td align="right" valign="middle" class="style2">&nbsp;
                            </td>
                            <td align="left" valign="middle">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle">&nbsp;
                            </td>
                            <td colspan="3" align="left" valign="middle">
                                <asp:Button ID="btn_search" runat="server" class="button width88" Text="Search" OnClick="btn_search_Click" />
                            </td>
                        </tr>
                    </table>
                </fieldset>

                  <div runat="server" id="divRecordFind" visible="false" style="color: #ff0000">
                </div>
                <br />
                <%--   <div class="flRight table_top_link" >
                    <span class="download">--%>
                <asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click" Visible="false"
                    CausesValidation="false">Download to XLS</asp:LinkButton>
                <%-- </span>
                </div>--%>
                <div class="clear">
                </div>
                <asp:UpdatePanel ID="updatepanel111" runat="server">
                    <ContentTemplate>
                        <div class="error_box" runat="server" id="div_no_records" visible="false">
                            <asp:Label ID="lbl_error" runat="server"></asp:Label>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
                <asp:UpdatePanel ID="updatepanel1" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <asp:GridView ID="Gd_vendor_details" runat="server" Width="100%" CellSpacing="0" OnRowDataBound="Gd_vendor_details_RowDataBound"
                            CellPadding="5" class="table-list" AutoGenerateColumns="False">
                            <EmptyDataTemplate>
                                <asp:Label ID="lbl_NoRecords" runat="server" Text="No records found"></asp:Label>
                            </EmptyDataTemplate>
                            <Columns>
                                <asp:TemplateField HeaderText="Sr.No" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Sr_No" runat="server" Text='<%#Eval("Sr_No") %>' Visible="true"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Vendor Code" HeaderStyle-Width="11%" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Discrepancy_Status" runat="server" Text='<%#Eval("Discrepancy_Status") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_vendor_code" runat="server" Text='<%#Eval("vendor_code") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Login Email" HeaderStyle-Width="11%" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_login_user_name" runat="server" Text='<%#Eval("login_user_name") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Login Password" HeaderStyle-Width="11%" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_login_password" runat="server" Text='<%#Eval("login_password") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor Name" HeaderStyle-Width="23%" HeaderStyle-HorizontalAlign="Center"
                                    HeaderStyle-VerticalAlign="top" ItemStyle-Font-Underline="true">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_login_vendor_id" runat="server" Text='<%#Eval("login_vendor_id") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="login_vendor_company_name" runat="server" Text='<%#Eval("login_vendor_company_name") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor Type" HeaderStyle-Width="9%" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Vendor_type" runat="server" Text='<%#Eval("Vendor_type")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Nature of Business" HeaderStyle-Width="12%" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_NB_name" runat="server" Text='<%#Eval("na_names") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Application Date" HeaderStyle-Width="13%" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_vendor_Application_reg_date" runat="server" Text='<%#Eval("vendor_reg_date") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date of Registration" HeaderStyle-Width="13%" HeaderStyle-HorizontalAlign="Center" Visible="false"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_vendor_reg_date" runat="server" Text='<%#Eval("login_after_reg_date") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Expiry Date" HeaderStyle-Width="8%" HeaderStyle-HorizontalAlign="Center" Visible="false"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_vendor_exp_date" runat="server" Text='<%#Eval("vendor_exp_date") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Appointment Date" HeaderStyle-Width="8%" HeaderStyle-HorizontalAlign="Center" Visible="false"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_AppointmentDate" runat="server" Text='<%#Eval("Appointment_Date") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Status" HeaderStyle-Width="7%" HeaderStyle-HorizontalAlign="Center" Visible="false"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_vendor_status_name" runat="server" Text='<%#Eval("vendor_status_name") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Action" HeaderStyle-Width="6%" HeaderStyle-HorizontalAlign="Center" Visible="false"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_action" runat="server" Text="NA" Visible="false"></asp:Label>
                                        <a id="hrefAction" runat="server" title="Action" target="_blank" class="button">Action</a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <table id="tblPaging" runat="server" visible="false" width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td align="left" valign="top" width="30%">
                                    <br />
                                    <br />
                                </td>
                                <td align="right" valign="middle">
                                    <div class="table_pagination">
                                        <table border="0" cellspacing="0" cellpadding="0">
                                            <tr>
                                                <td>
                                                    <asp:LinkButton ID="lbtnFirst" CssClass="prev" runat="server" CausesValidation="false"
                                                        OnClick="lbtnFirst_Click">First</asp:LinkButton>
                                                    <asp:LinkButton ID="lbtnPrevious" CssClass="prev" runat="server" CausesValidation="false"
                                                        OnClick="lbtnPrevious_Click"> &lt;&lt; </asp:LinkButton>
                                                </td>
                                                <td>
                                                    <asp:DataList ID="dlPaging" runat="server" RepeatDirection="Horizontal" OnItemCommand="dlPaging_ItemCommand"
                                                        OnItemDataBound="dlPaging_ItemDataBound">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkbtnPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>'
                                                                CommandName="Paging" CssClass="active" Text='<%# Eval("PageText") %>'></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:DataList>
                                                </td>
                                                <td>
                                                    <asp:LinkButton ID="lbtnNext" runat="server" CssClass="next" CausesValidation="false"
                                                        OnClick="lbtnNext_Click"> &gt;&gt; </asp:LinkButton>
                                                    <asp:LinkButton ID="lbtnLast" runat="server" CssClass="next" CausesValidation="false"
                                                        OnClick="lbtnLast_Click">Last</asp:LinkButton>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                    <asp:Label ID="lblPageInfo" Visible="false" runat="server"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
</asp:Content>
