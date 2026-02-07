<%@ Page Title="" Language="C#" MasterPageFile="~/control/Admin.master" AutoEventWireup="true" CodeFile="INDNotification_List.aspx.cs" Inherits="control_INDNotification_List" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        function SelectAll(id) {
            //get reference of GridView control
            var grid = document.getElementById("<%= gvProgramtitleList.ClientID %>");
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="aboutSection">
        <div class="container_16">
            <div id="horizontalTab">
                <div class="titlePage">
                    <h2>
                        <asp:Label ID="lblCategoryName" runat="server"></asp:Label>
                    </h2>
                    <div>
                        <ul>
                            <li>
                                <label>
                                    Tender No</label>
                                <asp:TextBox ID="txtTenderNo" MaxLength="6" autocomplete="off" runat="server"></asp:TextBox>
                                <label>
                                    Tender From Date</label>
                                <asp:TextBox ID="txtTenderFrom"  MaxLength="10" autocomplete="off" runat="server"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtTenderFrom"
                                    Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>
                                <label>
                                    Tender To Date</label>
                                <asp:TextBox ID="txtTenderTo" MaxLength="10" autocomplete="off" runat="server"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtTenderTo"
                                    Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>
                                <asp:Button ID="btnSearch" runat="server" Text="Search" class="button" OnClick="btnSearch_Click" />
                            </li>
                        </ul>
                    </div>
                    <div class="toolBar">
                        <asp:Button ID="btnApprove" runat="server" Text="Approve" OnClick="btnApprove_Click" />
                        <asp:Button ID="btnBlock" runat="server" Text="Block" OnClick="btnBlock_Click" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" />
                        <asp:Button ID="btnArchive" runat="server" Text="Archive" class="button" OnClick="btnArchive_Click"
                            Visible="false" />
                        &nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btn_Archive_change" runat="server" Text="Current" class="button"
                            OnClick="btn_Archive_change_Click" />
                    </div>
                    <div class="clear">
                    </div>
                </div>
                <div class="valid_box" runat="server" id="success" visible="false">
                    <asp:Label ID="lbl_success" runat="server"></asp:Label>
                </div>
                <div class="error_box" runat="server" id="error" visible="false">
                    <asp:Label ID="lbl_error" runat="server"></asp:Label>
                </div>
                <div class="container">
                    <fieldset runat="server" id="fieldset_gddetails" style="width: 100%">
                        <asp:HiddenField ID="hdnfieldArch" runat="server" />
                        <div class="tablewrap">
                            <asp:GridView ID="gvProgramtitleList" runat="server" CellPadding="0" CellSpacing="0"
                                class="classic-table" AutoGenerateColumns="False" OnRowDataBound="gvProgramtitleList_RowDataBound">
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
                                    <asp:TemplateField HeaderText="Sr. no">
                                        <HeaderStyle />
                                        <ItemStyle />
                                        <ItemTemplate>
                                            <asp:Label ID="lblSrNo" Text='<%# Eval("rn") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblTender_id" Visible="false" Text='<%# Eval("Tender_id") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tender No">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Tender_No" Text='<%# Eval("Tender_No") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Work Description">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Work_Description" Text='<%# Eval("Work_Description") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Tender Date">
                                        <ItemStyle HorizontalAlign="Center" />
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Tender_Date" Text='<%# Eval("Tender_Date") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Closing Date">
                                        <ItemStyle HorizontalAlign="Center" />
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Closing_Date" Text='<%# Eval("TenderClosingDate") %>' runat="server"></asp:Label>
                                             <asp:Label ID="lblUpdated_Closing_Date" Visible="false" Text='<%# Eval("UpdatedTenderClosingDate") %>'
                                                runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemStyle HorizontalAlign="Center" />
                                        <ItemTemplate>
                                            <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("Status") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:Button ID="btnEdit" runat="server" Text="Edit" OnClick="btnEdit_Click" CommandArgument='<%#Eval("Tender_id") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    Record Not Found
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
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
    </div>
</asp:Content>

