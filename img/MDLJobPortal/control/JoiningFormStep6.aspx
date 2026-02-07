<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master" AutoEventWireup="true" CodeFile="JoiningFormStep6.aspx.cs" Inherits="MDLJobPortal_control_JoiningFormStep6" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div id="main-content-inner">
        <div id="filter_details" runat="server">
            <br />
            <br />
            <div style="width: 90%">
                <div>
                    <label>
                        FORM III
                        <br />
                        <br />
                        Statement of Immovable Property on first appointment (e.g. Lands House, Shops, other Buildings, etc)
                        <br />
                        <br />
                        (Held by Public Servant, his/her spouse and dependent children)</label>
                </div>
                <div>
                    <table cellspacing="0" cellpadding="10" rules="all" border="1" style="border-color: #CCCCCC; width: 100%; border-collapse: collapse; border-collapse: collapse;">
                        <tbody>
                            <tr>
                                <th width="43" height="50px" align="center" style="border: 1px solid #000">Sl.<br>
                                    No.</th>
                                <th width="125" align="center" style="border: 1px solid #000; border-left: none;">Description</th>
                                <th width="184" align="center" style="border: 1px solid #000; border-left: none;">1</th>
                                <th width="169" align="center" style="border: 1px solid #000; border-left: none;">2</th>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">1</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Description of property (Land/House/Flat/Shop/ Industrial, etc)</td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPropertyDescription1" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPropertyDescription2" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">2</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Precise location (Name of District, Division, Taluk & Village in which the property is situated and also its distinctive number, etc)
                                </td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPreciseLocation1" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPreciseLocation2" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">3</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Area of land (in case of land & buildings</td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtLandArea1" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtLandArea2" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">4</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Nature of land in case of landed property</td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtNatureOfLand1" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtNatureOfLand2" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">5</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Extent of interest</td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtExtentofInterest1" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtExtentofInterest2" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">6</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">If not in name of public servant, state in whose name held & his/her relationship, if any, to the public servant</td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPublicServantDesc1" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPublicServantDesc2" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">7</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Date of acquisition</td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtDateofAcquisition1" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtDateofAcquisition2" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">8</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">How acquired (Whether by purchase, mortgage, lease, inheritance, gift or otherwise) & name with details of person/persons from whom acquired (address & connection of the Govt servant, if any, with the person(s) concerned) (Please see Note 1 below) & cost of acquisition.</td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtHowAcquired1" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtHowAcquired2" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">9</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Present value of the property (if exact value not known, approx value may be indicate)</td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPropertyValue1" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPropertyValue2" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">10</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Total annual income from the property</td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtTotalAnnualIncome1" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtTotalAnnualIncome2" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">11</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Remarks</td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtIPRemarks1" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtIPRemarks2" runat="server" Style="width: 100%"></asp:TextBox>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </div>
            <br />
            <br />

            <div style="width: 90%">
                <div>
                    <label style="margin-bottom: 10px; font-size: 16px; font-weight: bold;">
                        FORM No. IV
                        <br />
                        Statement of Debts and Other Liabilities on first appointment.</label>
                </div>
                <asp:UpdatePanel ID="updatepanel2" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="Gv_DebtsStatement" runat="server" ShowFooter="true" AutoGenerateColumns="false" Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0"
                            Class="colored-table" Style="border-collapse: collapse;" OnRowDataBound="Gv_DebtsStatement_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />
                                <asp:TemplateField HeaderText="Sr.No.">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                        <asp:Label ID="lblDebtId" runat="server" Width="90%" Text='<%#Eval("DebtId") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblApplicantId" runat="server" Width="90%" Text='<%#Eval("ApplicantId") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblJoining_Id" runat="server" Width="90%" Text='<%#Eval("Joining_Id") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Debtor (Self/Spouse or dependent children)">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtDebtor" runat="server" Width="90%" Text='<%#Eval("Debtor") %>'></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Name and address of Creditor">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNameAddressCreditor" runat="server" Width="90%" Text='<%#Eval("NameAddressCreditor") %>'></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Nature of Debt/'liability and amount	">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtNatureDebtAmount" runat="server" Width="90%" Text='<%#Eval("NatureDebtAmount") %>'></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="18%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Remarks">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtRemarks" runat="server" Width="90%" Text='<%#Eval("Remarks") %>'></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="18%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Remove/ Add">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="IbtnRemove_DebtsStatementData" ImageUrl="../images/delete.png" runat="server"
                                            ToolTip="remove" CommandArgument='<%#Eval("RowNumber")+ "," + Eval("DebtId") %>'
                                            OnClick="IbtnRemove_DebtsStatementData_Click" ValidationGroup="langjn" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                                    <FooterStyle HorizontalAlign="Right" />
                                    <FooterTemplate>
                                        <asp:ImageButton ID="ImgAddNew_DebtsStatementData" runat="server" ValidationGroup="langjn" ImageUrl="../images/add1.jpg"
                                            CssClass="flRight add" OnClick="ImgAddNew_DebtsStatementData_Click" />
                                    </FooterTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:HiddenField ID="hfDebtsStatementDataRowCount" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
            <br />
            <br />
            <div style="width: 90%">
                <div>
                    <label style="margin-bottom: 10px; font-size: 16px; font-weight: bold;">
                        MAZAGON DOCK OPERATIVES PF TRUST
                        <br />
                        (FORM OF DECLARATION ON APPOINTMENT)</label>
                </div>
                <div>
                    <table cellspacing="0" cellpadding="10" rules="all" border="1" style="border-color: #CCCCCC; width: 100%; border-collapse: collapse; border-collapse: collapse;">
                        <tr>
                            <td style="width: 5%;align-content:center">1</td>
                            <td style="width: 45%">
                                <strong>Name of the Executive </strong>
                            </td>
                            <td style="width: 50%">
                                <asp:TextBox ID="txtExecutiveName" runat="server" Style="width: 100%"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>2</td>
                            <td>
                                <strong>P. No.</strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txtPNo" runat="server" Style="width: 100%"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>3</td>
                            <td>
                                <strong>Designation</strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txtDesignation" runat="server" Style="width: 100%"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>

                            <td>4</td>
                            <td>
                                <strong>Are you a member of employee’s Provident Fund
                                    <br />
                                    in your previous employments</strong>
                            </td>
                            <td>
                                <asp:RadioButtonList ID="rbtnIsEmployeePFSts" runat="server" RepeatDirection="Horizontal">
                                    <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <strong>i.  If yes, Provident Fund A/C No</strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txtPFAccNo" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <strong>ii.  With whom the PF account is maintained</strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txtPFAccMaintainedName" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <strong>iii.  Address of RPFC / Exempted Trust</strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txtRPFCAddress" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <strong>iv.  UAN No</strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txtUANNo" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>5</td>
                            <td>
                                <strong>Are you a member of Employee’s Pension Scheme,1995</strong>
                            </td>
                            <td>
                                <asp:RadioButtonList ID="rbtnIsMEPSSts" runat="server" RepeatDirection="Horizontal">
                                    <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <strong>If yes, Pension A/C No.</strong>
                            </td>
                            <td>
                                <asp:TextBox ID="txtPensionAccNo" runat="server"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>6</td>
                            <td>
                                <strong>Would you like to transfer the PF to your MDL PF account</strong>
                            </td>
                            <td>
                                <asp:RadioButtonList ID="rbtnTransferPFToMdlSts" runat="server" RepeatDirection="Horizontal">
                                    <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                    <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                </asp:RadioButtonList>
                            </td>
                        </tr>
                    </table>
                </div>

            </div>
            <br />
            <br />
            <div>
                <span style="margin-left: 38%;">
                    <asp:Button ID="btnPrevious" runat="server" OnClick="btnPrevious_Click" Text="Previous" CssClass="button1" ValidationGroup="PREV" />
                    <asp:Button ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" Text="Preview" CssClass="button1" ValidationGroup="NEXT" />
                </span>
            </div>
            <asp:HiddenField ID="hfApplicant_Id" runat="server" />
        </div>
    </div>
    <style>
        input[type="radio"] {
            margin-right: 5px;
        }

        .PFTable tr td {
            padding-bottom: 11px;
        }

        #ctl00_ContentPlaceHolder1_rbtnIsEmployeePFSts tbody tr td {
            padding-right: 10px;
        }
          #main-content {
    background:  none;
}
    </style>
</asp:Content>
