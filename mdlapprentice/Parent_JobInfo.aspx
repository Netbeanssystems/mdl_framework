<%@ Page Title="" Language="C#" MasterPageFile="~/MDLApprentice/User.master" AutoEventWireup="true" CodeFile="Parent_JobInfo.aspx.cs" Inherits="MDLApprentice_Parent_JobInfo" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script>
    <script type="text/javascript">
        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };
    </script>
    <script type="text/javascript">
        function ValidateInput(obj) {

            if (obj.value != "") {
                obj.value = obj.value.toUpperCase();
            }

        }
    </script>
    <div id="main-content">
        <div id="main-content-inner">
            <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
            </cc1:ToolkitScriptManager>
            <div class="title-grid">
                Job Application -
                <asp:Label ID="lblJobName" runat="server"></asp:Label>
            </div>
            <div class="tab-content">
                <ul class="tab-list">
                    <%-- <li class="completed"><a id="ancPI" runat="server">Personal Information</a></li>
                   
                    <li class="completed" id="liEQ" runat="server"><a id="ancEQ" runat="server">Educational Qualification</a></li>

                     <li class="active" id="liPaI" runat="server"><a id="ancPaI" runat="server">Parent Info</a></li>

                    <li id="liPS" runat="server"><a id="ancPS" runat="server">Upload Photo &amp; Signature</a></li>
                    <li id="liUD" runat="server"><a id="ancUD" runat="server">Upload Documents</a></li>--%>

                    <li class="completed"><a id="ancPI" runat="server">Personal Information</a></li>
                    <li class="completed" id="liEQ" runat="server"><a id="ancEQ" runat="server">Educational Qualification</a></li>
                    <li class="active" id="liPaI" runat="server"><a id="ancPaI" runat="server">Parent Info</a></li>
                    <li id="liPS" runat="server"><a id="ancPS" runat="server">Upload Photo &amp; Signature</a></li>
                    <li id="liUD" runat="server"><a id="ancUD" runat="server">Upload Documents</a></li>

                </ul>
                <div class="classlooks">
                    <br /> 
                    <p>                        
                      <h3> Were your parents employed in Mazagon Dock Shipbuilders Ltd.?</h3>
                    </p>
                    <ul>
                        <li>
                            <asp:RadioButtonList ID="rbtnIsEmployee" runat="server" RepeatDirection="Horizontal"
                                OnSelectedIndexChanged="rbtnIsEmployee_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                <asp:ListItem Value="N" Text="No"></asp:ListItem>
                            </asp:RadioButtonList>
                        </li>
                        <li>
                            <asp:CheckBoxList ID="chkFather_Mother" runat="server" RepeatDirection="Vertical"
                                OnSelectedIndexChanged="chkFather_Mother_SelectedIndexChanged" AutoPostBack="true"
                                Visible="false">
                                <asp:ListItem Value="chk_Father" Text="Father"></asp:ListItem>
                                <asp:ListItem Value="chk_Mother" Text="Mother"></asp:ListItem>
                            </asp:CheckBoxList>
                        </li>
                    </ul>
                </div>
                <div class="content-grid accordian-wrapper master-pages" style="padding: 0;" id="divFatherInfo"
                    runat="server" visible="false">
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <table width="100%" border="1" bordercolor="#CCCCCC" cellpadding="10" cellspacing="0"
                            bgcolor="#efefef" class="colored-table" style="border-collapse: collapse;">
                            <tr>
                                <th colspan="7" align="left">Parent Info
                                </th>
                            </tr>
                            <tr>
                                <td align="left" valign="top" bgcolor="#FFFFFF">Father Name
                                    <asp:Label runat="server" ForeColor="Red" ID="label1" Text="*"></asp:Label>
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlFatherSalutation" runat="server" Style="margin-right: 10px;">
                                        <asp:ListItem Value="Select">Select</asp:ListItem>
                                        <asp:ListItem Value="Mr">Mr</asp:ListItem>
                                        <asp:ListItem Value="Prof">Prof</asp:ListItem>
                                        <asp:ListItem Value="Doc">Doc</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ControlToValidate="ddlFatherSalutation"
                                        ErrorMessage="Please Select Father Salutation" ValidationGroup="NEXT" Display="Dynamic"
                                        InitialValue="Select" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                    <asp:TextBox ID="txtFFirstName" runat="server" onkeyup="ValidateInput(this);"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txtFFirstName" />

                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender1" runat="server" TargetControlID="txtFFirstName"
                                        WatermarkText="First Name">
                                    </cc1:TextBoxWatermarkExtender>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtFFirstName"
                                        ErrorMessage="Please Enter Father First Name" ValidationGroup="NEXT" Display="Dynamic"
                                        SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                    <asp:TextBox ID="txtFMiddleName" runat="server" onkeyup="ValidateInput(this);"></asp:TextBox>

                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txtFMiddleName" />

                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender2" runat="server" TargetControlID="txtFMiddleName"
                                        WatermarkText="Middle Name">
                                    </cc1:TextBoxWatermarkExtender>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtFMiddleName"
                                        ErrorMessage="Please Enter Father Middle Name" ValidationGroup="NEXT" Display="Dynamic"
                                        SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                    <asp:TextBox ID="txtFLastName" runat="server" onkeyup="ValidateInput(this);"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txtFLastName" />

                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender3" runat="server" TargetControlID="txtFLastName"
                                        WatermarkText="Lase Name">
                                    </cc1:TextBoxWatermarkExtender>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtFLastName"
                                        ErrorMessage="Please Enter Father Last Name" ValidationGroup="NEXT" Display="Dynamic"
                                        SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" valign="top" bgcolor="#FFFFFF">Department Name
                                    <asp:Label runat="server" ForeColor="Red" ID="label2" Text="*"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtFDepartment" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtFDepartment"
                                        ErrorMessage="Please Enter Father Department Name" ValidationGroup="NEXT" Display="Dynamic"
                                        SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" valign="top" bgcolor="#FFFFFF">Employee No
                                    <asp:Label runat="server" ForeColor="Red" ID="label3" Text="*"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtFEmployeeNo" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtFEmployeeNo"
                                        ErrorMessage="Please Enter Father Employee Number" ValidationGroup="NEXT" Display="Dynamic"
                                        SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" valign="top" bgcolor="#FFFFFF">Post Held
                                    <asp:Label runat="server" ForeColor="Red" ID="label4" Text="*"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtFDesignation" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtFDesignation"
                                        ErrorMessage="Please Enter Father Post Held" ValidationGroup="NEXT" Display="Dynamic"
                                        SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                <div class="content-grid accordian-wrapper master-pages" style="padding: 0;" id="divMotherInfo"
                    runat="server" visible="false">
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <table width="100%" border="1" bordercolor="#CCCCCC" cellpadding="10" cellspacing="0"
                            bgcolor="#efefef" class="colored-table" style="border-collapse: collapse;">
                            <tr id="tr_MotherInfo" runat="server">
                                <th colspan="7" align="left">Parent Info
                                </th>
                            </tr>
                            <tr>
                                <td align="left" valign="top" bgcolor="#FFFFFF">Mother Name
                                    <asp:Label runat="server" ForeColor="Red" ID="label5" Text="*"></asp:Label>
                                </td>
                                <td>
                                    <asp:DropDownList ID="ddlMotherSalutation" runat="server" Style="margin-right: 10px;">
                                        <asp:ListItem Value="Select">Select</asp:ListItem>
                                        <asp:ListItem Value="Ms">Ms</asp:ListItem>
                                        <asp:ListItem Value="Mrs">Mrs</asp:ListItem>
                                        <asp:ListItem Value="Prof">Prof</asp:ListItem>
                                        <asp:ListItem Value="Doc">Doc</asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ControlToValidate="ddlMotherSalutation"
                                        ErrorMessage="Please Select Mother Salutation" ValidationGroup="NEXT" Display="Dynamic"
                                        InitialValue="Select" SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                    <asp:TextBox ID="txtMFirstName" runat="server" onkeyup="ValidateInput(this);"></asp:TextBox>

                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txtMFirstName" />
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender4" runat="server" TargetControlID="txtMFirstName"
                                        WatermarkText="First Name">
                                    </cc1:TextBoxWatermarkExtender>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtMFirstName"
                                        ErrorMessage="Please Enter Mother First Name" ValidationGroup="NEXT" Display="Dynamic"
                                        SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                    <asp:TextBox ID="txtMMiddleName" runat="server" onkeyup="ValidateInput(this);"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txtMMiddleName" />
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender5" runat="server" TargetControlID="txtMMiddleName"
                                        WatermarkText="Middle Name">
                                    </cc1:TextBoxWatermarkExtender>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtMMiddleName"
                                        ErrorMessage="Please Enter Mother Middle Name" ValidationGroup="NEXT" Display="Dynamic"
                                        SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                    <asp:TextBox ID="txtMLastName" runat="server" onkeyup="ValidateInput(this);"></asp:TextBox>
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                        TargetControlID="txtMLastName" />
                                    <cc1:TextBoxWatermarkExtender ID="TextBoxWatermarkExtender6" runat="server" TargetControlID="txtMLastName"
                                        WatermarkText="Lase Name">
                                    </cc1:TextBoxWatermarkExtender>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ControlToValidate="txtMLastName"
                                        ErrorMessage="Please Enter Mother Last Name" ValidationGroup="NEXT" Display="Dynamic"
                                        SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" valign="top" bgcolor="#FFFFFF">Department Name
                                    <asp:Label runat="server" ForeColor="Red" ID="label6" Text="*"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtMDepartment" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="txtMDepartment"
                                        ErrorMessage="Please Enter Mother Department Name" ValidationGroup="NEXT" Display="Dynamic"
                                        SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" valign="top" bgcolor="#FFFFFF">Employee No
                                    <asp:Label runat="server" ForeColor="Red" ID="label7" Text="*"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtMEmployeeNo" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ControlToValidate="txtMEmployeeNo"
                                        ErrorMessage="Please Enter Mother Employee Number" ValidationGroup="NEXT" Display="Dynamic"
                                        SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td align="left" valign="top" bgcolor="#FFFFFF">Post Held
                                    <asp:Label runat="server" ForeColor="Red" ID="label8" Text="*"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtMDesignation" runat="server"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ControlToValidate="txtMDesignation"
                                        ErrorMessage="Please Enter Mother Post Held" ValidationGroup="NEXT" Display="Dynamic"
                                        SetFocusOnError="true">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
                <asp:ValidationSummary ID="ValidationSummary3" ValidationGroup="NEXT" runat="server"
                    ShowMessageBox="True" ShowSummary="False" HeaderText="Below fields are mandatory to process your application" />
                <asp:Button ID="btn_Previous" runat="server" Text="Previous" CssClass="button" OnClick="btn_Previous_Click"
                    Visible="false" />
                <asp:Button ID="btn_next" runat="server" Text="Next" ValidationGroup="NEXT" OnClick="btn_next_Click"
                    CssClass="button" Visible="false" />
                <br />
                <br />
            </div>
        </div>
    </div>
</asp:Content>

