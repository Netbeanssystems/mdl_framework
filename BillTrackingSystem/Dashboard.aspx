<%@ Page Title="" Language="C#" MasterPageFile="~/BillTrackingSystem/User.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="BillTrackingSystem_Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div style="margin-left: 87%;">
        <a id="btnViewForm" href="javascript:void(0)" onclick="return CallPrint('divprint')">
            <img src="images/1.png" alt="Print" height="40" /></a>
    </div>
    <div class="container">
        <div class="content-grid accordian-wrapper master-pages">
        <div id="divprint">
            <div style="width: 100%">
                <div align="center">
                    <h2><label>Online Bill Tracking System – Vendor Report</label></h2>
                </div>
                <div>
                    <table width="100%" border="0" role="presentation">
                        <tr width="100%" >
                            <td width="20%">
                                <strong>
                                    <label>Vendor Code </label>
                                </strong>
                            </td>
                            <td width="80%" align="left">:<asp:Label ID="lbl_Vendor_Code" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <strong>
                                    <label>Vendor Name </label>
                                </strong>
                            </td>
                            <td>:<asp:Label ID="lbl_Vendor_Name" runat="server"></asp:Label></td>
                        </tr>
                        <tr runat="server" visible="false">
                            <td>
                                <strong>
                                    <label>PAN No </label>
                                </strong>
                            </td>
                            <td>:<asp:Label ID="lbl_PAN_No" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <strong>
                                    <label>Vendor Email Id</label></strong>
                            </td>
                            <td>:<asp:Label ID="lbl_VendorEmailId" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <strong>
                                    <label>Total No of Bills </label>
                                </strong>
                            </td>
                            <td>:<asp:Label ID="lbl_TotalNo_Bills" runat="server"></asp:Label></td>
                        </tr>
                    </table>
                </div>
                <br />
                <div>
                    <asp:GridView ID="gv_list" runat="server" PageSize="1000"
                        Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0" Class="colored-table" Style="border-collapse: collapse;"  AlternatingRowStyle-CssClass="odd" AutoGenerateColumns="false">
                        <EmptyDataRowStyle Font-Bold="true" ForeColor="Red" />
                        <EmptyDataTemplate>
                            <div id="divgridError" runat="server" visible="true">
                                <p id="error">
                                    <span>
                                        <asp:Label ID="lbl_divError" runat="server" Text="No Record Found....."></asp:Label>
                                    </span>
                                </p>
                            </div>
                        </EmptyDataTemplate>
                        <Columns>
                            <asp:TemplateField HeaderText="SN.">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_rn" runat="server" Text='<%# Eval("rn")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                <ItemStyle HorizontalAlign="Center" Width="3%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Discipline">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Discipline" runat="server" Text='<%# Eval("Discipline")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="9%" />
                                <ItemStyle HorizontalAlign="Left" Width="9%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Vendor Invoice Date">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Invoice_Date" runat="server" Text='<%# Eval("Invoice_Date")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="9%" />
                                <ItemStyle HorizontalAlign="Left" Width="9%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Vendor Invoice Number">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Invoice_Number" runat="server" Text='<%#Eval("Invoice_Number") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="14%" />
                                <ItemStyle HorizontalAlign="Left" Width="14%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Purchase Order Number">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_PurchaseOrderNumber" runat="server" Text='<%#Eval("PurchaseOrderNumber") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="10%" />
                                <ItemStyle HorizontalAlign="Left" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="SAP Invoice Number">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_SAP_InvoiceNumber" runat="server" Text='<%#Eval("SAP_InvoiceNumber") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="11%" />
                                <ItemStyle HorizontalAlign="Left" Width="11%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Receipt Date">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Receipt_Date" runat="server" Text='<%#Eval("Receipt_Date") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="9%" />
                                <ItemStyle HorizontalAlign="Left" Width="9%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Payment Document Number">
                                <ItemTemplate>
                                    <asp:Label ID="payment_Document_Number" runat="server" Text='<%#Eval("payment_Document_Number") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="10%" />
                                <ItemStyle HorizontalAlign="Left" Width="10%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Payment Date">
                                <ItemTemplate>
                                    <asp:Label ID="Payment_Date" runat="server" Text='<%#Eval("Payment_Date") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="9%" />
                                <ItemStyle HorizontalAlign="Left" Width="9%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Paid Amount (INR)">
                                <ItemTemplate>
                                    <asp:Label ID="Paid_Amount" runat="server" Text='<%#Eval("Paid_Amount") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="8%" />
                                <ItemStyle HorizontalAlign="Left" Width="8%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Paid Status">
                                <ItemTemplate>
                                    <asp:Label ID="Paid_Status" runat="server" Text='<%#Eval("Paid_Status") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" Width="8%" />
                                <ItemStyle HorizontalAlign="Left" Width="8%" />
                            </asp:TemplateField>
                        </Columns>
                        <AlternatingRowStyle CssClass="odd" />
                    </asp:GridView>
                    <table role="presentation" width="100%" border="0" cellspacing="0" cellpadding="0">
                        <tr>
                            <td align="left" valign="top" width="35%"></td>
                            <td align="right" valign="middle">
                                <div class="table_pagination">
                                    <table role="presenation" border="0" cellspacing="0" cellpadding="0">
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
                </div>
                <div> 
				<ol>
                    <strong>Note : </strong><li style="margin-left: 5%"> 1.) In case of discrepancy please contact respective Commercial Executives.</li>
                    <li style="margin-left: 5%"> 2.) Bill status of 
						<ol> 
							<li style="margin-left: 7%">(i) All Unpaid Bills,</li> 
							<li style="margin-left: 7%">(ii) Paid Bills from 01 st April 2016 onwards can be viewed here.</li>
						</ol>
					</li>
                    <li style="margin-left: 5%"> 3.) All the Date format in DD.MM.YYYY</li>					
				</ol>
                </div>
            </div>
        </div>
    </div>
    </div>
    <script type="text/javascript">
        function CallPrint(strid) {
            var prtContent = document.getElementById(strid);
            var WinPrint = window.open('', '', 'left=0,top=0,width=1000,height=1000,toolbar=1,scrollbars=1,status=0');
            WinPrint.document.write(prtContent.innerHTML);
            WinPrint.document.close();
            WinPrint.focus();
            WinPrint.print();
            WinPrint.close();
        }
    </script>
</asp:Content>