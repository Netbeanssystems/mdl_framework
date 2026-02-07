<%@ Page Title="" Language="C#" MasterPageFile="~/control/Admin.master" AutoEventWireup="true" CodeFile="ContractList.aspx.cs" Inherits="control_ContractList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="aboutSection">
        <div class="container_16">

            <div id="horizontalTab">
                <div class="titlePage" >
                    <h2>
                        <asp:Label ID="lblCategoryName" runat="server"></asp:Label>
                    </h2>
                    <div class="toolBar">
                        <asp:Button ID="btnArchive" runat="server" Text="Archive" class="button" OnClick="btnArchive_Click" Visible="false" />
                        &nbsp;&nbsp;&nbsp;
      <asp:Button ID="btn_Archive_change" runat="server" Text="Current" class="button"
          OnClick="btn_Archive_change_Click" />
                    </div>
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
                                            <asp:Label ID="lblContract_id" Visible="false" Text='<%# Eval("Contract_id") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Contract Year">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Contract_year" Text='<%# Eval("Contract_year") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Notes">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Notes" Text='<%# Eval("Notes") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Action">
                                        <ItemTemplate>
                                            <asp:Button ID="btnEdit" runat="server" Text="Edit" OnClick="btnEdit_Click" CommandArgument='<%#Eval("Contract_id") %>' />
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



