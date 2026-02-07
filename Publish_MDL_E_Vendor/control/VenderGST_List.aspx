<%@ Page Title="Vendor GST List" Language="C#" MasterPageFile="~/Publish_MDL_E_Vendor/control/MasterPage.master" AutoEventWireup="true" CodeFile="VenderGST_List.aspx.cs" Inherits="Publish_MDL_E_Vendor_control_VenderGST_List" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Dashboard :: Vendor Registration :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/according.css" rel="stylesheet" type="text/css" />
    <link href="../css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../js/jquery.min.js"></script>

    <script src="../js/jqueryslidemenu_control.js" type="text/javascript"></script>

    <!-- according menu --> 
        <script type="text/javascript">
        function SelectAll(id) {
            //get reference of GridView control
            var grid = document.getElementById("<%= gvVenderGSTList.ClientID %>");
            //variable to contain the cell of the grid
            var cell;

            if (grid.rows.length > 0) {
                //loop starts from 1. rows[0] points to the header.
                for (i = 1; i < grid.rows.length; i++) {
                    //get the reference of first column
                    cell = grid.rows[i].cells[0];

                    //loop according to the number of childNodes in the cell
                    for (j = 0; j < cell.childNodes.length; j++) {
                        //if childNode type is CheckBox                 
                        if (cell.childNodes[j].type == "checkbox") {
                            //assign the status of the Select All checkbox to the cell 
                            //checkbox within the grid
                            cell.childNodes[j].checked = document.getElementById(id).checked;
                        }
                    }
                }
            }
        }
    </script>

    <!-- according menu -->
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!--#include file="inc/menu_control.asp" -->
       <div id="main-content">
            <div id="main-content-inner">
                <div class="content-grid">
                    <fieldset>
                        <legend>Search </legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">

                            <tr id="tr_msg1" runat="server">
                                <td align="left" colspan="11">
                                    <div class="error_box" runat="server" id="divError" visible="false">
                                    </div>
                                    <div class="valid_box" runat="server" id="divSuccess" visible="false">
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td height="10" align="left" colspan="6"></td>
                            </tr>
                            <tr>
                                <td width="33%" align="left">
                                    <asp:DropDownList ID="ddlSearch" runat="server" Width="92%" Height="32px">
                                        <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                        <asp:ListItem Value="1" Text="Vendor Code"></asp:ListItem>
                                        <asp:ListItem Value="2" Text="PAN No"></asp:ListItem>
                                        <asp:ListItem Value="3" Text="GST No"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td width="33%" align="left">
                                    <asp:TextBox ID="txtSearch" runat="server" onkeypress="validateKeypressAllSymbol();" MaxLength="100" autocomplete="off" Width="91%" Height="25px"></asp:TextBox>
                                </td>

                                <td width="34%" align="left">
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" OnClick="btnSearch_Click"
                                        Height="35px" Width="206px" />
                                </td>
                            </tr>
                            <tr>
                                <td height="5" align="left" colspan="6"></td>
                            </tr>
                            <tr id="login_dates" runat="server">
                                <td align="right" class="notes">
                                    <asp:Button ID="btnApprove" runat="server" CssClass="button" OnClick="btnApprove_Click" Text="Approve" />
                                    <asp:Button ID="btnBlock" runat="server" CssClass="button" OnClick="btnBlock_Click" Text="Block" />
                                    <asp:Button ID="btnDelete" runat="server" CssClass="button" OnClick="btnDelete_Click" Text="Delete" />
                                    <asp:ImageButton ID="imgExportExcel" runat="server" ImageUrl="../images/excel_icon.png"
                                        ToolTip="Export to Excel" Style="background-color: white !important;" Height="25px" Width="28px" OnClick="imgExportExcel_Click" />
                                </td>
                            </tr>
                        </table>
                    </fieldset>
                    <fieldset>
                        <legend>GST Vendor List</legend>
                        <div class="tablewrap">
                            <asp:GridView ID="gvVenderGSTList" runat="server" CellPadding="0" CellSpacing="0"
                                class="classic-table" AutoGenerateColumns="False" Width="100%" OnRowDataBound="gvVenderGSTList_RowDataBound">
                                <Columns>
                                    <asp:TemplateField HeaderText="#">
                                        <HeaderTemplate>
                                            <itemstyle horizontalalign="Center" />
                                            <asp:CheckBox ID="allchk" runat="server" />
                                        </HeaderTemplate>
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        <ItemTemplate>
                                            <asp:CheckBox ID="selectchk" runat="server" />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Sr. No">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblSrNo" runat="server" Text='<%# Bind("Sr_No") %>'></asp:Label>
                                            <asp:Label ID="lblid" Visible="false" runat="server" Text='<%# Bind("id") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Vendor Code">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblVenderCode" runat="server" Text='<%#Eval("Vender_Code") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Vendor Name">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblVenderName" runat="server" Text='<%#Eval("Vender_Name") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="PAN No">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblPANNo" runat="server" Text='<%#Eval("Permanent_Account_Number") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Address">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" Width="30%" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblAddress" runat="server" Text='<%#Eval("VenderAddress") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="GST No">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblGSTNo" runat="server" Text='<%#Eval("GST_Number") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Date of Updation">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblDateofUpdation" runat="server" Text='<%#Eval("GST_Number_AddedOn") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="File">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblFileName" runat="server" Text='<%#Eval("GST_FileName") %>' Visible="false"></asp:Label>
                                            <asp:ImageButton ID="imgbtnFile" runat="server" ImageUrl="~/control/images/file.jpg"
                                                Width="35px" Height="50px" OnClick="imgbtnFile_Click" CommandArgument='<%#Eval("GST_FileName") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Status">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblStatus" runat="server" Text='<%#Eval("Status") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>


                                    <asp:TemplateField HeaderText="Edit">
                                        <HeaderStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        <ItemTemplate>
                                            <asp:Button ID="btnEdit" runat="server" Text="Edit" OnClick="btnEdit_Click" CommandArgument='<%#Eval("id") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                                <EmptyDataTemplate>
                                    Record Not Found
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                        <br />
                        <div class="table_pagination" runat="server" id="pagging">
                            <asp:LinkButton ID="lbtnFirst" CssClass="pagging" runat="server" CausesValidation="false"
                                OnClick="lbtnFirst_Click">&lt;&lt;</asp:LinkButton>
                            <asp:LinkButton ID="lbtnPrevious" CssClass="pagging" runat="server" CausesValidation="false"
                                OnClick="lbtnPrevious_Click"> &lt; </asp:LinkButton>
                            <asp:DataList ID="dlPaging" runat="server" RepeatDirection="Horizontal" OnItemCommand="dlPaging_ItemCommand"
                                RepeatLayout="Flow" OnItemDataBound="dlPaging_ItemDataBound">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkbtnPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>'
                                        CommandName="Paging" CssClass="pagging" Text='<%# Eval("PageText") %>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:DataList>
                            <asp:LinkButton ID="lbtnNext" runat="server" CssClass="pagging" CausesValidation="false"
                                OnClick="lbtnNext_Click"> &gt; </asp:LinkButton>
                            <asp:LinkButton ID="lbtnLast" runat="server" CssClass="pagging" CausesValidation="false"
                                OnClick="lbtnLast_Click">&gt;&gt;</asp:LinkButton>
                        </div>
                        <asp:Label ID="lblPageInfo" Visible="false" runat="server"></asp:Label>
                    </fieldset>
                </div>
            </div>
        </div>
     
</asp:Content>
