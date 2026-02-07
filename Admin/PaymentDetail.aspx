<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.master" AutoEventWireup="true" CodeFile="PaymentDetail.aspx.cs" Inherits="control_PaymentDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <div class="aboutSection">
        <div class="container_16">

            <div id="horizontalTab">
                <div class="titlePage">
                    <h2>
                        Tender Categories
                    </h2>
                   
                    <div class="clear"></div>
                </div>
                <div class="fullview">
                    <ul>
                        <li class="submit thsubtkppr"><strong>Search</strong> &nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:DropDownList ID="ddlformtype" runat="server">
                             <asp:ListItem Text="Please Select" Value="0" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="TENDER" Value="TENDER"></asp:ListItem>
                            <asp:ListItem Text="TOPUP" Value="TOPUP"></asp:ListItem>
                            <asp:ListItem Text="HRPRMS REGISTRATION" Value="HRPRMSREGISTRATION"></asp:ListItem>
                            <asp:ListItem Text="SECURITY PASS FEE" Value="SECURITYPASSFEE"></asp:ListItem>
                             </asp:DropDownList>

                            
                            &nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:TextBox ID="txtfromDate" runat="server" AutoComplete="Off" TextMode="Date" ></asp:TextBox>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                               <asp:TextBox ID="txtToDate" runat="server" AutoComplete="Off" TextMode="Date" ></asp:TextBox>
                               &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnsearch" runat="server" Width="100px" Text="Search" />
                        </li>
                    </ul>

                    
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
                            <asp:GridView ID="GVpayment" runat="server" CellPadding="0"
                                CellSpacing="0" class="classic-table" AutoGenerateColumns="False">
                                <Columns>

                                    <asp:TemplateField HeaderText="Transaction ID">

                                        <HeaderStyle />
                                        <ItemStyle />
                                        <ItemTemplate >
                                       <%--     <asp:Label ID="lblSrNo" Text='<%# Eval("rn") %>' runat="server"></asp:Label>--%>
                                            <asp:Label ID="lblCategory_id"  Text='<%# Eval("PaymentId") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Order ID">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Category_Name" Text='<%# Eval("TransactionId") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                     
                                    <asp:TemplateField HeaderText="Bank Payment Status">
                                        <ItemTemplate>
                                              <asp:Label ID="lblCategory_id"  Text='<%# Eval("Status") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Currency Code">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Category_Name" Text='<%# Eval("CurrencyCode") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Amount">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Category_Name" Text='<%# Eval("Amount") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                     <asp:TemplateField HeaderText="Payment Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Category_Name" Text='<%# Eval("Paymentdate") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                           <asp:TemplateField HeaderText="Payment Type">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Category_Name" Text='<%# Eval("paymenttype") %>' runat="server"></asp:Label>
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
                         <%--   <asp:LinkButton ID="lbtnFirst" CssClass="pagging" runat="server" CausesValidation="false"
                                OnClick="lbtnFirst_Click">&lt;&lt;</asp:LinkButton>
                            <asp:LinkButton ID="lbtnPrevious" CssClass="pagging" runat="server" CausesValidation="false"
                                OnClick="lbtnPrevious_Click"> &lt; </asp:LinkButton>--%>
                     <%--       <asp:DataList ID="dlPaging" runat="server" RepeatDirection="Horizontal" OnItemCommand="dlPaging_ItemCommand"
                                RepeatLayout="Flow" OnItemDataBound="dlPaging_ItemDataBound">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkbtnPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>'
                                        CommandName="Paging" CssClass="pagging" Text='<%# Eval("PageText") %>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:DataList>--%>
                          <%--  <asp:LinkButton ID="lbtnNext" runat="server" CssClass="pagging" CausesValidation="false"
                                OnClick="lbtnNext_Click"> &gt; </asp:LinkButton>
                            <asp:LinkButton ID="lbtnLast" runat="server" CssClass="pagging" CausesValidation="false"
                                OnClick="lbtnLast_Click">&gt;&gt;</asp:LinkButton>--%>
                        </div>
                        <asp:Label ID="lblPageInfo" Visible="false" runat="server"></asp:Label>
                    </fieldset>
                </div>

            </div>

        </div>
    </div>
</asp:Content>

