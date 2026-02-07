<%@ Page Title="Joining Form Step-5 :: Job Portal :: Mazagon Dock Shipbuilders Limited" Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="JoiningFormStep5.aspx.cs" Inherits="MDLJobPortal_JoiningFormStep5" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
    <script type="text/JavaScript">
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>
    <script type="text/javascript">
        function pageLoad() {
            $('.gvdate').datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: '1960:2050'
            });
        }
    </script>
    <div id="main-content-inner">
        <div id="filter_details" runat="server">
             <div class="title-grid">Joining Form</div>
            <br />
            <div style="width: 90%">
                <div>
                    <label style="margin-bottom: 10px; font-size: 16px; font-weight: bold;">APPENDIX-I [Rule 3(l)]</label>
                    <br />
                    <br />

                    <label>Returns of Assets and Liabilities on First Appointment</label>
                    <br />

                    <label>(Under Sec 44 of the Lokpal and Lokayuktas Act, 2013)</label>
                </div>
                <div>
                    <table cellspacing="0" cellpadding="10" rules="all" border="1" style="border-color: #CCCCCC; width: 100%; border-collapse: collapse; border-collapse: collapse;">
                        <tbody>
                            <tr>
                                <td width="31" valign="top" style="border: 1px solid #000">1.</td>
                                <td width="257" valign="top" style="border: 1px solid #000; border-left: none;">Name of the Public servant in full:
                                    <br>
                                    (in block letters)</td>
                                <td width="329" valign="top" style="border: 1px solid #000; border-left: none;">
                                    <asp:Label ID="txtPublicServantFullName" runat="server" Style="width: 100%"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td width="31" valign="top" style="border: 1px solid #000; border-top: none;">2.</td>
                                <td width="257" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">(a) Present public position held<br>
                                    (Designation, name and address <span class="star">*</span>
                                    <br>
                                    of organisation)</td>
                                <td width="329" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPublicServantDesignationAddress" runat="server" Style="width: 100%"></asp:TextBox>
                                     <asp:RequiredFieldValidator ID="rfvtxtPublicServantDesignationAddress" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPublicServantDesignationAddress" ValidationGroup="NEXT"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td width="31" valign="top" style="border: 1px solid #000; border-top: none;"></td>
                                <td width="257" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;(b) Service to which belongs<br>
                                    (if applicable)</td>
                                <td width="329" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPublicServantServiceBelong" runat="server" Style="width: 100%"></asp:TextBox></td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </div>

            <br />

            <div style="width: 90%">
                <div>
                    <label style="margin-bottom: 10px; font-size: 16px; font-weight: bold;">APPENDIX-I [Rule 3(l)]</label>
                    <br />
                    <br />

                    <label>FORM No. I</label>
                    <br />

                    <label>Details of Public Servant, his/ her spouse and dependent children</label>
                </div>
                <div>
                    <table cellspacing="0" cellpadding="10" rules="all" border="1" style="border-color: #CCCCCC; width: 100%; border-collapse: collapse; border-collapse: collapse;">
                        <tbody>
                            <tr>
                                <td width="43" height="50px" align="center" style="border: 1px solid #000">Sl.<br>
                                    No.</td>
                                <td width="125" align="center" style="border: 1px solid #000; border-left: none;">&nbsp;</td>
                                <td width="184" align="center" style="border: 1px solid #000; border-left: none;">Name</td>
                                <td width="169" align="center" style="border: 1px solid #000; border-left: none;">Public Position held, if any</td>
                                <td width="96" align="center" style="border: 1px solid #000; border-left: none;">Whether return being filed by him/ her separately</td>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">1</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Self</td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:Label ID="txtPSSelfName" runat="server" Style="width: 100%"></asp:Label></td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPSSelfPositionHeld" runat="server" Style="width: 100%"></asp:TextBox></td>
                                <td width="96" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPSSelfIsReturnFiledSeparately" runat="server" Style="width: 100%"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">2</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Spouse</td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPSSpouseName" runat="server" Style="width: 100%"></asp:TextBox></td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPSSpousePositionHeld" runat="server" Style="width: 100%"></asp:TextBox></td>
                                <td width="96" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPSSpouseIsReturnFiledSeparately" runat="server" Style="width: 100%"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">3</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Dependent-l</td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPSDependentName1" runat="server" Style="width: 100%"></asp:TextBox></td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPSDependentPositionHeld1" runat="server" Style="width: 100%"></asp:TextBox></td>
                                <td width="96" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPSDependentIsReturnFiledSeparately1" runat="server" Style="width: 100%"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">4</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Dependent-2</td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPSDependentName2" runat="server" Style="width: 100%"></asp:TextBox></td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPSDependentPositionHeld2" runat="server" Style="width: 100%"></asp:TextBox></td>
                                <td width="96" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPSDependentIsReturnFiledSeparately2" runat="server" Style="width: 100%"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td width="43" height="50px" style="border: 1px solid #000; border-top: none;">5</td>
                                <td width="125" style="border: 1px solid #000; border-left: none; border-top: none;">Dependent-3</td>
                                <td width="184" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPSDependentName3" runat="server" Style="width: 100%"></asp:TextBox></td>
                                <td width="169" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPSDependentPositionHeld3" runat="server" Style="width: 100%"></asp:TextBox></td>
                                <td width="96" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <asp:TextBox ID="txtPSDependentIsReturnFiledSeparately3" runat="server" Style="width: 100%"></asp:TextBox></td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </div>
            <br />

            <div style="width: 90%">
                <div>
                    <label style="margin-bottom: 10px; font-size: 16px; font-weight: bold;">FORM No. II</label>
                    <br />
                    <br />

                    <label>Statement of movable property on first appointment
                        <br />
                        (Use separate sheets for self, spouse and each dependent child)</label>
                    <br />

                    <label>Name of public servant /spouse/ dependent child:</label>
                </div>
                <div>
                    <table cellspacing="0" cellpadding="10" rules="all" border="1" style="border-color: #CCCCCC; width: 100%; border-collapse: collapse; border-collapse: collapse;">
                        <tbody>
                            <tr>
                                <td width="43" align="center" style="border: 1px solid #000"><strong>No.</strong></td>
                                <td width="425" align="center" style="border: 1px solid #000; border-left: none;"><strong>Description</strong></td>
                                <td width="148" align="center" style="border: 1px solid #000; border-left: none;"><strong>Remarks, if any</strong></td>
                            </tr>
                            <tr>
                                <td width="43" align="center" style="border: 1px solid #000; border-top: none;">(i) <span class="star">*</span></td>
                                <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Cash and bank balance:</td>
                                <td width="148" align="left" style="border: 1px solid #000; border-top: none; border-left: none;">
                                    <asp:TextBox ID="txtCashRemark" runat="server" Style="width: 100%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtCashRemark" runat="server" Display="Dynamic" ErrorMessage="This Field is Mandatory" ControlToValidate="txtCashRemark" ValidationGroup="NEXT"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td width="43" rowspan="6" al="" style="border: 1px solid #000; border-top: none;" ign="center">(ii) <span class="star">*</span></td>
                                <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Insurance (premium paid):</td>
                                <td width="148" align="left" style="border: 1px solid #000; border-top: none; border-left: none;">
                                    <asp:TextBox ID="txtInsuranceRemark" runat="server" Style="width: 100%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtInsuranceRemark" runat="server" Display="Dynamic" ErrorMessage="This Field is Mandatory" ControlToValidate="txtInsuranceRemark" ValidationGroup="NEXT"></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Fixed / Recurring Deposit(s) </td>
                                <td width="148" align="left" style="border: 1px solid #000; border-top: none; border-left: none;">
                                    <asp:TextBox ID="txtFixedRemark" runat="server" Style="width: 100%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtFixedRemark" runat="server" Display="Dynamic" ErrorMessage="This Field is Mandatory" ControlToValidate="txtFixedRemark" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                </td>
                            </tr>
                            <tr>
                                <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Share / Bonds:</td>
                                <td width="148" style="border: 1px solid #000; border-top: none; border-left: none;">
                                    <asp:TextBox ID="txtShareRemark" runat="server" Style="width: 100%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtShareRemark" runat="server" Display="Dynamic" ErrorMessage="This Field is Mandatory" ControlToValidate="txtShareRemark" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                </td>
                            </tr>
                            <tr>
                                <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Mutual Fund (s):</td>
                                <td width="148" align="left" style="border: 1px solid #000; border-top: none; border-left: none;">
                                    <asp:TextBox ID="txtMutualRemark" runat="server" Style="width: 100%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtMutualRemark" runat="server" Display="Dynamic" ErrorMessage="This Field is Mandatory" ControlToValidate="txtMutualRemark" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                </td>
                            </tr>
                            <tr>
                                <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Pension Scheme / Provident Fund</td>
                                <td width="148" align="left" style="border: 1px solid #000; border-top: none; border-left: none;">
                                    <asp:TextBox ID="txtPensionSchemeRemark" runat="server" Style="width: 100%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtPensionSchemeRemark" runat="server" Display="Dynamic" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPensionSchemeRemark" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                </td>
                            </tr>
                            <tr>
                                <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Other investments, if any:</td>
                                <td width="148" align="left" style="border: 1px solid #000; border-top: none; border-left: none;">
                                    <asp:TextBox ID="txtOtherInvestmentsRemark" runat="server" Style="width: 100%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtOtherInvestmentsRemark" runat="server" Display="Dynamic" ErrorMessage="This Field is Mandatory" ControlToValidate="txtOtherInvestmentsRemark" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                </td>
                            </tr>
                            <tr>
                                <td width="43" align="center" style="border: 1px solid #000; border-top: none;">( iii) <span class="star">*</span></td>
                                <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Personal Loans/ advance given to any person or entity    including firm, company, trust etc, and other receivables from debtors and    the amount (exceeding two months basic pay or Rupees One Lakh, as the case    may be):</td>
                                <td width="148" align="left" style="border: 1px solid #000; border-top: none; border-left: none;">
                                    <asp:TextBox ID="txtPersonalLoansRemark" runat="server" Style="width: 100%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtPersonalLoansRemark" runat="server" Display="Dynamic" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPersonalLoansRemark" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                </td>
                            </tr>
                            <tr>
                                <td width="43" align="center" style="border: 1px solid #000; border-top: none;">( iv) <span class="star">*</span></td>
                                <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Motor Vehicles
                                    <br>
                                    (Details of Make, registration number, year of purchase and amount paid):</td>
                                <td width="148" align="left" style="border: 1px solid #000; border-top: none; border-left: none;">
                                    <asp:TextBox ID="txtMotorVehiclesRemark" runat="server" Style="width: 100%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtMotorVehiclesRemark" runat="server" Display="Dynamic" ErrorMessage="This Field is Mandatory" ControlToValidate="txtMotorVehiclesRemark" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                </td>
                            </tr>
                            <tr>
                                <td width="43" rowspan="5" al="" style="border: 1px solid #000; border-top: none;" ign="center">(v) <span class="star">*</span></td>
                                <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Jewellery<br>
                                    [Give details of approximate weight (Plus or minus l0 gms.    ln respect of gold and precious stones; plus or minus 100 gms. in respect of    Silver).]</td>
                                <td width="148" align="left" style="border: 1px solid #000; border-top: none; border-left: none;">
                                    <asp:TextBox ID="txtJewelleryRemark" runat="server" Style="width: 100%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtJewelleryRemark" runat="server" Display="Dynamic" ErrorMessage="This Field is Mandatory" ControlToValidate="txtJewelleryRemark" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                </td>
                            </tr>
                            <tr>
                                <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Gold: </td>
                                <td width="148" style="border: 1px solid #000; border-top: none; border-left: none;">
                                    <asp:TextBox ID="txtGoldRemark" runat="server" Style="width: 100%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtGoldRemark" runat="server" Display="Dynamic" ErrorMessage="This Field is Mandatory" ControlToValidate="txtGoldRemark" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                </td>
                            </tr>
                            <tr>
                                <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Silver: </td>
                                <td width="148" align="left" style="border: 1px solid #000; border-top: none; border-left: none;">
                                    <asp:TextBox ID="txtSilverRemark" runat="server" Style="width: 100%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtSilverRemark" runat="server" Display="Dynamic" ErrorMessage="This Field is Mandatory" ControlToValidate="txtSilverRemark" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                </td>
                            </tr>
                            <tr>
                                <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Precious metals and precious stones:</td>
                                <td width="148" align="left" style="border: 1px solid #000; border-top: none; border-left: none;">
                                    <asp:TextBox ID="txtPreciousMetalsRemark" runat="server" Style="width: 100%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtPreciousMetalsRemark" runat="server" Display="Dynamic" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPreciousMetalsRemark" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                </td>
                            </tr>
                            <tr>
                                <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Composite items: (indicate approximate value)***</td>
                                <td width="148" align="left" style="border: 1px solid #000; border-top: none; border-left: none;">
                                    <asp:TextBox ID="txtCompositeItemsRemark" runat="server" Style="width: 100%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtCompositeItemsRemark" runat="server" Display="Dynamic" ErrorMessage="This Field is Mandatory" ControlToValidate="txtCompositeItemsRemark" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                </td>
                            </tr>
                            <tr>
                                <td width="43" align="center" style="border: 1px solid #000; border-top: none;">(vi)<span class="star">*</span> </td>
                                <td width="425" style="border: 1px solid #000; border-top: none; border-left: none;">Any other assets [Give details of movable assets not    covered in
                                    <br>
                                    (i) to (v) above ]
              <ol style="margin-left: 10px; list-style-type: lower-latin;">
                  <li>Furniture</li>
                  <li>Fixtures</li>
                  <li>Antiques</li>
                  <li>Paintings</li>
                  <li>Electronics equipments</li>
                  <li>Other</li>
              </ol>
                                    [Indicate the details of an asset, only if the total current value of any particular asset in any particular category (e.g. furniture, fixture, electronic equipments, etc.) exceeds two months' basic    pay or Rs. 1.00 Lakh, as the case may be.]</td>
                                <td width="148" align="left" style="border: 1px solid #000; border-top: none; border-left: none;">
                                    <asp:TextBox ID="txtAnyOtherAssetsRemark" runat="server" Style="width: 100%"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="rfvtxtAnyOtherAssetsRemark" runat="server" Display="Dynamic" ErrorMessage="This Field is Mandatory" ControlToValidate="txtAnyOtherAssetsRemark" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>
            </div>
         
            <br />
              <div>
                <span style="margin-left: 38%;">
                    <asp:Button ID="btnPrevious" runat="server" OnClick="btnPrevious_Click" Text="Previous" CssClass="button1" ValidationGroup="PREV" />
                    <asp:Button ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" Text="Next" CssClass="button1" ValidationGroup="NEXT" />
                </span>
            </div>

        </div>
    </div>
</asp:Content>

 