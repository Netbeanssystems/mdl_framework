<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master" AutoEventWireup="true" CodeFile="JoiningFormStep2.aspx.cs" Inherits="MDLJobPortal_control_JoiningFormStep2" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
   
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
    <script type="text/javascript">
        function WebForm_OnSubmit() {
            if (typeof (ValidatorOnSubmit) == "function" && ValidatorOnSubmit() == false) {
                for (var i in Page_Validators) {
                    try {
                        var control = document.getElementById(Page_Validators[i].controltovalidate);
                        if (!Page_Validators[i].isvalid) {
                            control.className = "ErrorControl";
                        } else {
                            control.className = "";
                        }
                    } catch (e) { }
                }
                return false;
            }
            return true;
        }
    </script>

    <div id="main-content-inner">
          <div class="title-grid">Joining Form</div>
        <br />
        <div class="title-grid">Bio-Data Sheet – Executives</div>
        <br />
        <div id="filter_details" runat="server">
           <table>
                <tr>
                    <td>
                        <table border="0" cellspacing="0" cellpadding="0" width="100%">
                            <tbody>
                                <tr>
                                    <td width="6%" rowspan="4" align="center" style="border: 1px solid #000;"><strong>1</strong></td>
                                    <td width="17%" rowspan="4" style="border: 1px solid #000; border-left: none;"><strong>Full    Name of the Executive <span class="star">*</span> </strong>
                                        <br>
                                        (As mentioned in SSC/Xth    Std. Marks Card/ Certificate)<strong></strong></td>
                                    <td width="4%" colspan="20" style="border: 1px solid #000; border-left: none;border-bottom:none;">
                                         <asp:Label ID="lblSalutation" runat="server" type="text" Style="width: 37px;margin:0px 3px;" /> <asp:Label ID="txtName1" runat="server" type="text" class="alpha-name" MaxLength="1" Style="width: 37px" />
                                    </td>
                                 <%--   <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none;">
                                        <asp:TextBox ID="txtName1" runat="server" type="text" class="alpha-name" MaxLength="1" Style="width: 37px" />
                                        <asp:RequiredFieldValidator ID="rfvtxtName1" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtName1" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none;">
                                        <asp:TextBox ID="txtName2" runat="server" type="text" class="alpha-name" MaxLength="1" Style="width: 37px" />
                                        <asp:RequiredFieldValidator ID="rfvtxtName2" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtName2" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td width="4%" colspan="5" style="border: 1px solid #000; border-left: none;">
                                        <asp:TextBox ID="txtName3" runat="server" type="text" class="alpha-name" MaxLength="1" Style="width: 37px" />
                                    </td>
                                    <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none;">
                                        <asp:TextBox ID="txtName4" runat="server" type="text" class="alpha-name" MaxLength="1" Style="width: 37px" />
                                    </td>
                                    <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none;">
                                        <asp:TextBox ID="txtName5" runat="server" type="text" class="alpha-name" MaxLength="1" Style="width: 37px" />
                                    </td>
                                    <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none; border-right: none;">
                                        <asp:TextBox ID="txtName6" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" /></td>--%>
                                    <td width="21%" colspan="12" rowspan="7" valign="top" align="center" style="border: 1px solid #000;"><strong>Verified by<br>
                                    </strong>(office use only)<strong></strong></td>
                                    <td width="18%" colspan="6" rowspan="7" align="center" style="border: 1px solid #000; border-left: none;">  <img id="img_photo" runat="server" height="100" width="100"/></td>
                                </tr>
                                <tr>
                                    <td width="4%" colspan="20" style="border: 1px solid #000; border-left: none; border-top: none;border-bottom:none;">
                                        <%--<asp:TextBox ID="txtName7" runat="server" MaxLength="1" type="text" Style="width: 37px" />--%>
                                    </td>
                                <%--    <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName8" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" /></td>
                                    <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName9" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" /></td>
                                    <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName10" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" /></td>
                                    <td width="4%" colspan="5" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName11" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" /></td>
                                    <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName12" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" /></td>
                                    <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName13" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" /></td>
                                    <td width="4%" style="border: 1px solid #000; border-top: none; border-right: none; border-left: none">
                                        <asp:TextBox ID="txtName14" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" /></td>--%>
                                </tr>
                                <tr>
                                    <td width="4%" colspan="20" style="border: 1px solid #000; border-left: none; border-top: none;border-bottom:none;">
                                        <%--<asp:TextBox ID="txtName15" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" />--%>
                                    </td>
                                  <%--  <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName16" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" /></td>
                                    <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName17" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" /></td>
                                    <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName18" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" /></td>
                                    <td width="4%" colspan="5" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName19" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" /></td>
                                    <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName20" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" /></td>
                                    <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName21" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" /></td>
                                    <td width="4%" style="border: 1px solid #000; border-top: none; border-right: none; border-left: none">
                                        <asp:TextBox ID="txtName22" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" /></td>--%>
                                </tr>
                                <tr>
                                    <td  width="4%" colspan="20"  style="border: 1px solid #000; border-left: none; border-top: none;">
                                     <%--   <asp:TextBox ID="txtName23" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" />--%>
                                    </td>
                                   <%-- <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName24" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" />
                                    </td>
                                    <td width="4%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName25" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" />
                                    </td>
                                    <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName26" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" />
                                    </td>
                                    <td width="4%" colspan="5" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName27" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" />
                                    </td>
                                    <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName28" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" />
                                    </td>
                                    <td width="4%" colspan="3" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtName29" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" />
                                    </td>
                                    <td width="4%" style="border: 1px solid #000; border-top: none; border-right: none; border-left: none">
                                        <asp:TextBox ID="txtName30" runat="server" MaxLength="1" class="alpha-name" type="text" Style="width: 37px" />
                                    </td>--%>
                                </tr>
                                <tr>
                                    <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>2</strong></td>
                                    <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Present scale
                                <br>
                                        and Basic pay <span class="star">*</span> </strong></td>
                                    <td width="19%" colspan="11" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtPresent" runat="server" MaxLength="25" type="text" placeholder="Present scale" ValidationGroup="NEXT" onerror="Abc" Style="width: 200px" />
                                        <asp:RequiredFieldValidator ID="rfvtxtPresent" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPresent" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                    <td width="16%" colspan="9" style="border: 1px solid #000; border-left: none; border-top: none; border-right: none;">
                                        <asp:TextBox ID="txtBasic" runat="server" MaxLength="25" type="text" placeholder="Basic pay" Style="width: 200px" />
                                        <asp:RequiredFieldValidator ID="rfvtxtBasic" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtBasic" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>3</strong></td>
                                    <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Date of
                            <br>
                                        Joining <span class="star">*</span></strong></td>
                                    <td width="4%" colspan="20"  align="left" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtJD1" runat="server" MaxLength="20" placeholder="Date of Joining" CssClass="gvdate" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtJD1" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtJD1" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                         <asp:RegularExpressionValidator ID="revtxt_Tentative_Joining_Date" runat="server" ControlToValidate="txtJD1" ValidationGroup="NEXT"
                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                            Display="Dynamic">*</asp:RegularExpressionValidator>
                                    </td>
                                   <%-- <td width="4%" colspan="2" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtJD2" runat="server" MaxLength="1" type="text" placeholder="d" Style="width: 37px"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers" TargetControlID="txtJD2" />
                                        <asp:RequiredFieldValidator ID="rfvtxtJD2" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtJD2" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td width="4%" colspan="2" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtJM1" runat="server" MaxLength="1" type="text" placeholder="m" Style="width: 37px"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers" TargetControlID="txtJM1" />
                                        <asp:RequiredFieldValidator ID="rfvtxtJM1" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtJM1" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                    <td width="4%" colspan="3" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtJM2" runat="server" MaxLength="1" type="text" placeholder="m" Style="width: 37px"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers" TargetControlID="txtJM2" />
                                        <asp:RequiredFieldValidator ID="rfvtxtJM2" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtJM2" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                    <td width="4%" colspan="5" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtJY1" runat="server" MaxLength="1" type="text" placeholder="y" Style="width: 37px"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers" TargetControlID="txtJY1" />
                                        <asp:RequiredFieldValidator ID="rfvtxtJY1" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtJY1" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                    <td width="4%" colspan="3" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtJY2" runat="server" MaxLength="1" type="text" placeholder="y" Style="width: 37px"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Numbers" TargetControlID="txtJY2" />
                                        <asp:RequiredFieldValidator ID="rfvtxtJY2" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtJY2" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                    <td width="4%" colspan="3" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtJY3" runat="server" MaxLength="1" type="text" placeholder="y" Style="width: 37px"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterType="Numbers" TargetControlID="txtJY3" />
                                        <asp:RequiredFieldValidator ID="rfvtxtJY3" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtJY3" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                    <td width="4%" align="center" style="border: 1px solid #000; border-left: none; border-top: none; border-right: none;">
                                        <asp:TextBox ID="txtJY4" runat="server" MaxLength="1" type="text" placeholder="y" Style="width: 37px"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers" TargetControlID="txtJY4" />
                                        <asp:RequiredFieldValidator ID="rfvtxtJY4" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtJY4" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>--%>
                                </tr>
                                <tr>
                                    <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>4</strong></td>
                                    <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Date of Birth <span class="star">*</span> </strong></td>
                                    <td width="4%" colspan="20" align="left" style="border: 1px solid #000; border-left: none; border-top: none;border-right: none;">
                                        <asp:Label ID="txtDD1" runat="server" MaxLength="1" type="text" placeholder="d" Style="width: 37px"></asp:Label>
                                    </td>
                                  <%--  <td width="4%" colspan="2" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtDD2" runat="server" MaxLength="1" type="text" placeholder="d" Style="width: 37px"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" FilterType="Numbers" TargetControlID="txtDD2" />
                                        <asp:RequiredFieldValidator ID="rfvtxtDD2" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtDD2" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                    <td width="4%" colspan="2" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtDM1" runat="server" MaxLength="1" type="text" placeholder="m" Style="width: 37px"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterType="Numbers" TargetControlID="txtDM1" />
                                    </td>
                                    <td width="4%" colspan="3" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtDM2" runat="server" MaxLength="1" type="text" placeholder="m" Style="width: 37px"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterType="Numbers" TargetControlID="txtDM2" />
                                        <asp:RequiredFieldValidator ID="rfvtxtDM2" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtDM2" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                    <td width="4%" colspan="5" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtDY1" runat="server" MaxLength="1" type="text" placeholder="y" Style="width: 37px"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" FilterType="Numbers" TargetControlID="txtDY1" />
                                        <asp:RequiredFieldValidator ID="rfvtxtDY1" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtDY1" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                    <td width="4%" colspan="3" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtDY2" runat="server" MaxLength="1" type="text" placeholder="y" Style="width: 37px"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" FilterType="Numbers" TargetControlID="txtDY2" />
                                        <asp:RequiredFieldValidator ID="rfvtxtDY2" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtDY2" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                    <td width="4%" colspan="3" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtDY3" runat="server" MaxLength="1" type="text" placeholder="y" Style="width: 37px"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" FilterType="Numbers" TargetControlID="txtDY3" />
                                        <asp:RequiredFieldValidator ID="rfvtxtDY3" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtDY3" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                    <td width="4%" align="center" style="border: 1px solid #000; border-left: none; border-top: none; border-right: none;">
                                        <asp:TextBox ID="txtDY4" runat="server" MaxLength="1" type="text" placeholder="y" Style="width: 37px"></asp:TextBox>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender16" runat="server" FilterType="Numbers" TargetControlID="txtDY4" />
                                        <asp:RequiredFieldValidator ID="rfvtxtDY4" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtDY4" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>--%>
                                </tr>
                                <tr>
                                    <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>5</strong></td>
                                    <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Nationality <span class="star">*</span></strong></td>
                                    <td width="22%" colspan="13" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:Label ID="txtNationality" runat="server" MaxLength="50" type="text" placeholder="Nationality" Style="width: 200px" />
                                        <%--<asp:RequiredFieldValidator ID="rfvtxtNationality" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtNationality" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>--%>

                                    </td>
                                    <td width="29%" colspan="15" align="center" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>State of Domicile <span class="star">*</span></strong></td>
                                    <td width="23%" colspan="10" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtStateofDomicile" runat="server" MaxLength="50" type="text" placeholder="State of Domicile" Style="width: 200px" />
                                        <asp:RequiredFieldValidator ID="rfvtxtStateofDomicile" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtStateofDomicile" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>6</strong></td>
                                    <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Religion <span class="star">*</span></strong></td>
                                    <td width="16%" colspan="6" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:Label ID="txtReligion" runat="server" MaxLength="50" type="text" placeholder="Religion" Style="width: 200px" />
                                        <%--<asp:RequiredFieldValidator ID="rfvtxtReligion" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtReligion" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>--%>

                                    </td>
                                    <td width="5%" colspan="7" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>6.a.</strong></td>
                                    <td width="35%" colspan="10" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Whether SC/ST/OBC/GEN? <span class="star">*</span> </strong></td>
                                    <td width="18%" colspan="15" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:Label ID="txtCategory" runat="server" MaxLength="50" type="text" placeholder="Whether SC/ST/OBC/GEN?" Style="width: 300px" />
                                        <%--<asp:RequiredFieldValidator ID="rfvtxtCategory" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtCategory" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>--%>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>7</strong></td>
                                    <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>PWD (Tick)</strong></td>
                                    <td width="12%" colspan="4" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                    <input id="chkOH" runat="server" type="checkbox" class="chkPWD" name="PWD" value="OH" />
                                        <strong>OH</strong>
                                    </td>
                                    <td width="17%" colspan="13" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                      <input id="chkVH" runat="server" type="checkbox" class="chkPWD" name="PWD" value="VH" />
                                        <strong>VH</strong>
                                    </td>
                                    <td width="17%" colspan="7" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                       <input id="chkHH" runat="server" type="checkbox" class="chkPWD" name="PWD" value="HH" />
                                        <strong>HH</strong>
                                    </td>
                                    <td width="28%" colspan="14" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:CheckBox ID="chkExServiceman" runat="server" Text="Ex-Serviceman" /></td>
                                </tr>
                                <tr>
                                    <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>8</strong></td>
                                    <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Whether Minority</strong></td>
                                    <td width="18%" colspan="9" style="border: 1px solid #000; border-left: none; border-top: none;">

                                        <asp:RadioButtonList ID="rbtnMinority" runat="server" RepeatDirection="Horizontal" Style="margin-left: 46px;">
                                            <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                            <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                    <td width="4%" colspan="5" align="center" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>9</strong></td>
                                    <td width="15%" colspan="7" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Identification Mark</strong></td>
                                    <td width="13%" colspan="6" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtIdentification" runat="server" MaxLength="200" type="text" placeholder="Identification Mark" Style="width: 200px" /></td>
                                    <td width="4%" colspan="4" align="center" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>10</strong></td>
                                    <td width="10%" colspan="5" align="center" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Blood Group</strong> <span class="star">*</span></td>
                                    <td width="8%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtBloodGroup" runat="server" MaxLength="10" type="text" Style="width: 100px;text-transform:uppercase;" /> 
                                        <asp:RequiredFieldValidator ID="rfvtxtBloodGroup" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtBloodGroup" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>10</strong></td>
                                    <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Marital Status (Tick) <span class="star">*</span></strong></td>
                                    <td width="16%" colspan="6" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <input id="chkMarried" runat="server" type="checkbox" class="chkMsts" name="Marital" value="Married" /><strong>Married</strong>
                                    </td>
                                    <td width="25%" colspan="16" style="border: 1px solid #000; border-left: none; border-top: none;">
                                         <input id="chkUnmarried" runat="server" type="checkbox" class="chkMsts" name="Marital" value="Unmarried" />
                                        <strong>Unmarried</strong>
                                    </td>
                                    <td width="16%" colspan="11" style="border: 1px solid #000; border-left: none; border-top: none;">
                                         <input id="chkDivorcee" runat="server" type="checkbox" class="chkMsts" name="Marital" value="Divorcee" />
                                        <strong>Divorcee</strong>
                                    </td>
                                    <td width="17%" colspan="5" style="border: 1px solid #000; border-left: none; border-top: none;">
                                         <input id="chkWidower" runat="server" type="checkbox" class="chkMsts" name="Marital" value="Widower" />
                                        <strong>Widower</strong>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="6%" rowspan="5" align="center" style="border: 1px solid #000; border-top: none;"><strong>11</strong></td>
                                    <td width="17%" rowspan="5" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Permanent Address <span class="star">*</span></strong></td>
                                    <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtPAddressLine1" runat="server" MaxLength="200" type="text" placeholder="Permanent Address" Style="width: 100%" />
                                        <asp:RequiredFieldValidator ID="rfvtxtPAddressLine1" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPAddressLine1" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtPAddressLine2" runat="server" MaxLength="100" type="text" placeholder="Permanent Address" Style="width: 100%" />
                                        <asp:RequiredFieldValidator ID="rfvtxtPAddressLine2" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPAddressLine2" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                </tr>
                                <tr>
                                    <td width="19%" colspan="10" style="border: 1px solid #000; border-left: none; border-top: none;">City:
                                        <asp:TextBox ID="txtPCity" runat="server" MaxLength="50" type="text" placeholder="City" />
                                        <asp:RequiredFieldValidator ID="rfvtxtPCity" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPCity" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                    </td>
                                    <td width="23%" colspan="13" style="border: 1px solid #000; border-left: none; border-top: none;">Pin Code:
                             <asp:TextBox ID="txtPPinCode" runat="server" MaxLength="10" type="text" placeholder="Pin Code" onkeypress="return onlyNumberKey(event)" />
                                        <asp:RequiredFieldValidator ID="rfvtxtPPinCode" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPPinCode" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                    <td width="6%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                    <td width="6%" colspan="5" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                    <td width="3%" colspan="4" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                    <td width="5%" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                    <td width="5%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                    <td width="5%" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                </tr>
                                <tr>
                                    <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">Telephone / Landline:&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="txtPLandline" runat="server" MaxLength="20" type="text" placeholder="Telephone / Landline" Style="width: 400px" />
                                        &nbsp;&nbsp;&nbsp; Mobile :&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="txtPMobile" runat="server" MaxLength="15" type="text" placeholder="Mobile" onkeypress="return onlyNumberKey(event)" />
                                        <asp:RequiredFieldValidator ID="rfvtxtPMobile" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPMobile" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                </tr>
                                <tr>
                                    <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">Residing Since:&nbsp;&nbsp;
                                        <asp:TextBox ID="txtPResidingSince" runat="server" MaxLength="100" type="text" placeholder="Residing Since" />
                                        <asp:RequiredFieldValidator ID="rfvtxtPResidingSince" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPResidingSince" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="6%" rowspan="5" align="center" style="border: 1px solid #000; border-top: none;"><strong>12</strong></td>
                                    <td width="17%" rowspan="5" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Local    Address <span class="star">*</span></strong></td>
                                    <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtLAddressLine1" runat="server" MaxLength="200" type="text" placeholder="Local Address" Style="width: 100%" />
                                         <asp:RequiredFieldValidator ID="rfvtxtLAddressLine1" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtLAddressLine1" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtLAddressLine2" runat="server" MaxLength="100" type="text" placeholder="Local Address" Style="width: 100%" />
                                         <asp:RequiredFieldValidator ID="rfvtxtLAddressLine2" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtLAddressLine2" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                </tr>
                                <tr>
                                    <td width="19%" colspan="10" style="border: 1px solid #000; border-left: none; border-top: none;">City:
                             <asp:TextBox ID="txtLCity" runat="server" MaxLength="50" type="text" placeholder="City" />
                                         <asp:RequiredFieldValidator ID="rfvtxtLCity" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtLCity" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                    <td width="23%" colspan="13" style="border: 1px solid #000; border-left: none; border-top: none;">Pin Code :
                                        <asp:TextBox ID="txtLPinCode" runat="server" MaxLength="10" type="text" placeholder="Pin Code" onkeypress="return onlyNumberKey(event)" />
                                         <asp:RequiredFieldValidator ID="rfvtxtLPinCode" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtLPinCode" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                    <td width="6%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                    <td width="6%" colspan="5" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                    <td width="3%" colspan="4" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                    <td width="5%" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                    <td width="5%" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                    <td width="5%" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;</td>
                                </tr>
                                <tr>
                                    <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">State :&nbsp;&nbsp;
                             <asp:TextBox ID="txtLState" runat="server" MaxLength="50" type="text" placeholder="State" />
                                         <asp:RequiredFieldValidator ID="rfvtxtLState" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtLState" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="75%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">Telephone / Landline:&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="txtLLandline" runat="server" MaxLength="20" type="text" placeholder="Telephone / Landline" Style="width: 400px" />
                                       
                                        &nbsp;&nbsp;&nbsp; Mobile :&nbsp;&nbsp;&nbsp;
                                        <asp:TextBox ID="txtLMobile" runat="server" MaxLength="15" type="text" placeholder="Mobile" onkeypress="return onlyNumberKey(event)"/>
                                         <asp:RequiredFieldValidator ID="rfvtxtLMobile" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtLMobile" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </td>
                                </tr>
                                <tr>
                                    <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>13</strong></td>
                                    <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;"><strong>Personal Email ID <span class="star">*</span></strong></td>
                                    <td width="49%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtPersonal_Email_ID" runat="server" MaxLength="50" type="text" placeholder="Email ID" Style="width: 80%" />
                                         <asp:RequiredFieldValidator ID="rfvtxtPersonal_Email_ID" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPersonal_Email_ID" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revtxtPersonal_Email_ID" runat="server" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ControlToValidate="txtPersonal_Email_ID" ValidationGroup="NEXT" ErrorMessage="Invalid Email Format"></asp:RegularExpressionValidator>

                                    </td>
                                </tr>
                                <tr>
                                    <td width="6%" align="center" style="border: 1px solid #000; border-top: none;"><strong>13.a</strong></td>
                                    <td width="17%" style="border: 1px solid #000; border-left: none; border-top: none;">(repeat in BLOCK letters) <span class="star">*</span></td>
                                    <td width="49%" colspan="38" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtPersonal_Email_ID_BL" runat="server" MaxLength="50" type="text" placeholder="Email ID	(repeat in BLOCK letters)" Style="width: 80%;" onkeyup="ValidateInput(this);"  />
                                         <asp:RequiredFieldValidator ID="rfvtxtPersonal_Email_ID_BL" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPersonal_Email_ID_BL" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revtxtPersonal_Email_ID_BL" runat="server" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ControlToValidate="txtPersonal_Email_ID_BL" ValidationGroup="NEXT" ErrorMessage="Invalid Email Format"></asp:RegularExpressionValidator>


                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Button ID="btnPrevious" runat="server" OnClick="btnPrevious_Click" Text="Previous" CssClass="button1" ValidationGroup="PREV" />
                        <asp:Button ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" Text="Next" CssClass="button1" ValidationGroup="NEXT" />
                    </td>
                </tr>
            </table>
            <asp:HiddenField ID="hfreg_Id" runat="server" />
            <asp:HiddenField ID="hfJobId" runat="server" />
        </div>
    </div>

    <script>
        function ValidatePassKey(tb) {
            $("#ctl00_ContentPlaceHolder1_txtName2").focus();
        }
    </script>

    <style>
        table {
            padding: 0px 5px;
        }

        td {
            padding: 3px 2px;
            border: 0px solid #000000;
            font-size: 13px;
        }

        table.colored-table.tblstructure tbody tr th {
            padding: 0px 3px 2px 10px;
            text-align: center;
        }

        table.colored-table.tblstructure tbody tr td {
            padding: 0px 3px 2px 10px;
            text-align: left;
        }

        .colored-table tr:nth-child(odd) td {
            background: WHITE;
        }

        label {
            padding-left: 5px;
        }

        .alpha-name {
            margin: 0px 0px 0px 7px;
            text-transform: uppercase;
        }

        input.chkMsts {
            margin-left: 57px;
        }
        #main-content {
    background: none;
}
    </style>
   <script>
        //$(document).ready(function () {
        //    $('.chkMsts').change(function () {
        //        $('.chkMsts').not(this).prop('checked', false);
        //    });
        //    $('.chkPWD').click(function () {
        //        $('.chkPWD').not(this).prop('checked', false);
        //    });
        //});

        $('.chkPWD').on('change', function () {
            $('.chkPWD').not(this).prop('checked', false);
        });
        $('.chkMsts').on('change', function () {
            $('.chkMsts').not(this).prop('checked', false);
        });

        function ValidateInput(obj) {
            if (obj.value != "") {
                obj.value = obj.value.toUpperCase();
            }
        }

        function onlyNumberKey(evt) {

            // Only ASCII charactar in that range allowed 
            var ASCIICode = (evt.which) ? evt.which : evt.keyCode
            if (ASCIICode > 31 && (ASCIICode < 48 || ASCIICode > 57))
                return false;
            return true;
        }
    </script>
            <link rel="stylesheet" href="../css/jquery-ui_JE.css">
<script src="../js/jquery-1.12.4_JE.js"></script>
<script src="../js/jquery-ui_JE.js"></script>
</asp:Content>
