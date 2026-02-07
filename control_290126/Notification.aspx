<%@ Page Title="" Language="C#" MasterPageFile="~/control/Admin.master" AutoEventWireup="true" CodeFile="Notification.aspx.cs" Inherits="control_Notification" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="aboutSection">
        <div class="container_16">

            <div id="horizontalTab">
                <div class="titlePage">
                    <h2>
                        Tender Categories
                    </h2>
                   
                    <div class="clear"></div>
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
                            <asp:GridView ID="gvProgramtitleList" runat="server" CellPadding="0"
                                CellSpacing="0" class="classic-table" AutoGenerateColumns="False">
                                <Columns>

                                    <asp:TemplateField HeaderText="#">

                                        <HeaderStyle />
                                        <ItemStyle />
                                        <ItemTemplate>
                                            <asp:Label ID="lblSrNo" Text='<%# Eval("rn") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblCategory_id" Visible="false" Text='<%# Eval("Category_id") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Category Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Category_Name" Text='<%# Eval("Category_Name") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                     
                                    <asp:TemplateField HeaderText="View List">
                                        <ItemTemplate>
                                            <asp:Button ID="btnView" runat="server" Text="View" OnClick="btnView_Click" CommandArgument='<%#Eval("Category_id") %>' />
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



