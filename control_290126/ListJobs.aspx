<%@ Page Title="" Language="C#" MasterPageFile="~/control/Admin.master" AutoEventWireup="true"
    CodeFile="ListJobs.aspx.cs" Inherits="control_ListJobs" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        function SelectAll(id) {
            //get reference of GridView control
            var grid = document.getElementById("<%= gvJobList.ClientID %>");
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
    <div class="container_16">
        <div class="titlePage">
            <h2>
                Jobs List
            </h2>
            <div class="clear">
            </div>
        </div>
        <div id="divSuccess" runat="server" visible="false" class="notification msgsuccess">
        </div>
        <div id="divError" runat="server" visible="false" class="notification msgerror">
        </div>
        <div class="valid_box" runat="server" id="success" visible="false">
            <asp:Label ID="lbl_success" runat="server"></asp:Label>
        </div>
        <div class="error_box" runat="server" id="error" visible="false">
            <asp:Label ID="lbl_error" runat="server"></asp:Label>
        </div>
        <div class="container ">
            <div class="formholder">
                <div class="fullview">
                    <ul>
                        <li>
                            <label class="formLabel" for="normal">
                                <asp:Label ID="lblCategory" runat="server" Text="Select Category"></asp:Label>
                            </label>
                            <asp:DropDownList ID="ddl_Category" runat="server" OnSelectedIndexChanged="ddl_Category_SelectedIndexChanged"
                                AutoPostBack="true">
                            </asp:DropDownList>
                        </li>
                    </ul>
                </div>
                <div class="toolBar">
                    <asp:Button ID="btnApprove" runat="server" OnClick="btnApprove_Click" Text="Approve"
                        Visible="false" />
                    <asp:Button ID="btnBlock" runat="server" OnClick="btnBlock_Click" Text="Block" Visible="false" />
                    <asp:Button ID="btnDelete" runat="server" OnClick="btnDelete_Click" Text="Delete"
                        Visible="false" />
                    <asp:Button ID="btnArchive" runat="server" Text="Current" class="button" OnClick="btnArchive_Click"
                        Visible="false" />
                    &nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btn_Archive_change" runat="server" Text="Archive" class="button"
                        OnClick="btn_Archive_change_Click" Visible="false"/>
                    <asp:HiddenField ID="hdnfieldArch" runat="server" />
                </div>
                <div class="tablewrap">
                    <asp:GridView ID="gvJobList" runat="server" CellPadding="0" CellSpacing="0" class="classic-table"
                        AutoGenerateColumns="False" Width="100%" OnRowDataBound="gvJobList_RowDataBound">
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
                                    <asp:Label ID="lblCareer_Job_ID" Visible="false" runat="server" Text='<%# Bind("Career_Job_ID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Category Name">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                <ItemTemplate>
                                    <asp:Label ID="lblCareer_Cat_Name" runat="server" Text='<%#Eval("Career_Cat_Name") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Date of Posting">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                <ItemTemplate>
                                    <asp:Label ID="lblDate_of_Posting" runat="server" Text='<%#Eval("Date_of_Posting") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Advertisement Reference No">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="20%" />
                                <ItemTemplate>
                                    <asp:Label ID="lblAdvRefNumber" runat="server" Text='<%#Eval("AdvRefNumber") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Post">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="20%" />
                                <ItemTemplate>
                                    <asp:Label ID="lblJob_Post" runat="server" Text='<%#Eval("Job_Post") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Details">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="20%" />
                                <ItemTemplate>
                                    <asp:Label ID="lblJob_Details" runat="server" Text='<%#Eval("Job_Details") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Link">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                <ItemTemplate>
                                    <a id="hrefFile" runat="server" target="_blank">Click here for more details</a>
                                    <asp:LinkButton ID="lnkbtnLink" runat="server" Text='<%#Eval("FileName") %>' Visible="false"></asp:LinkButton>
                                    <asp:Label ID="lbllink" runat="server" Text='<%#Eval("LinkPath") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Status">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                <ItemTemplate>
                                    <asp:Label ID="lblStatus" runat="server" Text='<%#Eval("Status") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Edit">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkEdit" runat="server" Text="Edit" CommandArgument='<%# Bind("Career_Job_ID") %>'
                                        OnClick="lnkEdit_Click"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Delete">
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="10%" />
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkDelete" runat="server" Text="Delete" CommandArgument='<%# Bind("Career_Job_ID") %>'
                                        OnClick="lnkDelete_Click"></asp:LinkButton>
                                </ItemTemplate>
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
            </div>
        </div>
    </div>
</asp:Content>
