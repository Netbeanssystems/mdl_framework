<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master" AutoEventWireup="true" CodeFile="JoiningForm.aspx.cs" Inherits="MDLJobPortal_control_JoiningForm" %>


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
        <div class="title-grid">Joining Form</div>
        <br />
        <div id="filter_details" runat="server">
            <table width="80%" cellpadding="10">
                <tr>
                    <td>
                        <strong>Job Reg No.</strong>
                    </td>
                    <td>
                        <asp:Label ID="lblJob_reg_No" runat="server"></asp:Label>
                    </td>
                </tr>

                <tr>
                    <td>
                        <strong>Candidate Name </strong>
                    </td>
                    <td>
                        <asp:Label ID="lblName" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <strong>Job Title</strong>
                    </td>
                    <td>
                        <asp:Label ID="lblJobTitle" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <strong>Appointment Letter Number </strong><span class="star">*</span>
                    </td>
                    <td>
                        <asp:TextBox ID="txtAppointment_letter_number" runat="server" MaxLength="25" placeholder="Appointment Letter No." autocomplete="off"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtAppointment_letter_number" runat="server" ErrorMessage="Enter Appointment Letter Number" Display="Dynamic" ControlToValidate="txtAppointment_letter_number" ValidationGroup="NEXT"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        <strong>Appointment Letter Date </strong><span class="star">*</span>
                    </td>
                    <td>
                        <asp:TextBox ID="txtAppointment_letter_date" runat="server" CssClass="gvdate" onkeyup="validCal(this)" placeholder="Appointment Letter Date" autocomplete="off"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtAppointment_letter_date" runat="server" ErrorMessage="Enter Appointment Letter Date" Display="Dynamic" ControlToValidate="txtAppointment_letter_date" ValidationGroup="NEXT"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        <strong>Reported Joining Date </strong><span class="star">*</span>
                    </td>
                    <td>
                        <asp:TextBox ID="txtReported_Joining_date" runat="server" CssClass="gvdate" onkeyup="validCal(this)" placeholder="Reported Joining Date" autocomplete="off"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtReported_Joining_date" runat="server" ErrorMessage="Enter Reported Joining Date" Display="Dynamic" ControlToValidate="txtReported_Joining_date" ValidationGroup="NEXT"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <br />
                        <label>Please Tick Mark the Following documents which were verified</label>
                        <br />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <table border="1" cellspacing="0" cellpadding="0" width="100%" style="border-color: #CCCCCC; width: 100%; border-collapse: collapse; border-collapse: collapse;" class="colored-table tblstructure">
                            <tbody>
                                <tr>
                                    <td width="64" align="center" style="border: 1px solid #000;"><strong>क्र.सं.</strong><br>
                                        Sl. No.<strong> </strong></td>
                                    <td width="552" align="center" colspan="2" style="border: 1px solid #000; border-left: none;"><strong>विवरण </strong>&nbsp;Details </td>
                                </tr>
                                <tr>
                                    <td width="64" align="center" style="border: 1px solid #000; border-top: none;">1</td>
                                    <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>जन्म तिथि प्रमाणपत्र</strong> DOB Certificate<span class="star">*</span> </td>
                                    <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;

                                        <asp:RadioButtonList ID="rbtnDOB_Certificate_doc" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnDOB_Certificate_doc" runat="server" ErrorMessage="Select DOB Certificate Document." Display="Dynamic" ControlToValidate="rbtnDOB_Certificate_doc" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                    </td>

                                </tr>

                                <tr>
                                    <td width="64" align="center" style="border: 1px solid #000; border-top: none;">2 </td>
                                    <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>स्नातक प्रमाणपत्र</strong> Graduation Certificate <span class="star">*</span></td>
                                    <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;

                                         <asp:RadioButtonList ID="rbtnGraduation_Certificate_doc" runat="server" RepeatDirection="Horizontal">
                                             <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                             <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                         </asp:RadioButtonList>

                                        <asp:RequiredFieldValidator ID="rfvrbtnGraduation_Certificate_doc" runat="server" ErrorMessage="Select Graduation Certificate." Display="Dynamic" ControlToValidate="rbtnGraduation_Certificate_doc" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                    </td>
                                </tr>
                                <tr>
                                    <td width="64" align="center" style="border: 1px solid #000; border-top: none;">3 </td>
                                    <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>स्नातकोत्तर प्रमाणपत्र</strong> Post    Graduation Certificate <span class="star">*</span></td>
                                    <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;
                                         <asp:RadioButtonList ID="rbtnPost_Graduation_Certificate_doc" runat="server" RepeatDirection="Horizontal">
                                             <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                             <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                         </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnPost_Graduation_Certificate_doc" runat="server" ErrorMessage="Select Post Graduation Certificate." Display="Dynamic" ControlToValidate="rbtnPost_Graduation_Certificate_doc" ValidationGroup="NEXT"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="64" align="center" style="border: 1px solid #000; border-top: none;">4</td>
                                    <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>अनुभव प्रमाणपत्र</strong> Experience    certificate <span class="star">*</span></td>
                                    <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;
                                          <asp:RadioButtonList ID="rbtnExperience_certificate_doc" runat="server" RepeatDirection="Horizontal">
                                              <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                              <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                          </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnExperience_certificate_doc" runat="server" ErrorMessage="Select Experience Certificate." Display="Dynamic" ControlToValidate="rbtnExperience_certificate_doc" ValidationGroup="NEXT"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="64" align="center" style="border: 1px solid #000; border-top: none;">5 </td>
                                    <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>अनापत्ति प्रमाणपत्र</strong> NOC / <strong>टर्नोवर </strong>Turnover<span class="star">*</span> </td>
                                    <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;
                                         <asp:RadioButtonList ID="rbtnTurnover_doc" runat="server" RepeatDirection="Horizontal">
                                             <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                             <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                         </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnTurnover_doc" runat="server" ErrorMessage="Select Turnover." Display="Dynamic" ControlToValidate="rbtnTurnover_doc" ValidationGroup="NEXT"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="64" align="center" style="border: 1px solid #000; border-top: none;">6 </td>
                                    <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>अ.जा./ अ.ज.जा.</strong><strong>, नान क्रिमी लेयर (अन्य पिछड़े वर्ग के    मामले में) प्रमाणपत्र</strong> SC/ST, NCL    (in case of OBC) Certificate <span class="star">*</span></td>
                                    <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;
                                         <asp:RadioButtonList ID="rbtnCategory_certificate_doc" runat="server" RepeatDirection="Horizontal">
                                             <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                             <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                         </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnCategory_certificate_doc" runat="server" ErrorMessage="Select SC/ST, NCL (in case of OBC) Certificate." Display="Dynamic" ControlToValidate="rbtnCategory_certificate_doc" ValidationGroup="NEXT"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="64" align="center" style="border: 1px solid #000; border-top: none;">7</td>
                                    <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>500 </strong><strong>का बॉन्ड (प्रशिक्षु अधिकारियों के लिए)</strong>
                                        <br>
                                        Rs. 500/- Bond (For ETs) <span class="star">*</span></td>
                                    <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;
                                          <asp:RadioButtonList ID="rbtnFive_HundredBond_doc" runat="server" RepeatDirection="Horizontal">
                                              <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                              <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                          </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnFive_HundredBond_doc" runat="server" ErrorMessage="Select Rs. 500/- Bond (For ETs)." Display="Dynamic" ControlToValidate="rbtnFive_HundredBond_doc" ValidationGroup="NEXT"></asp:RequiredFieldValidator>

                                    </td>
                                </tr>
                                <tr>
                                    <td width="64" align="center" style="border: 1px solid #000; border-top: none;">8 </td>
                                    <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>पी वी आर</strong>&nbsp; PVR <span class="star">*</span></td>
                                    <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;
                                          <asp:RadioButtonList ID="rbtnPVR_doc" runat="server" RepeatDirection="Horizontal">
                                              <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                              <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                          </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnPVR_doc" runat="server" ErrorMessage="Select PVR Document." Display="Dynamic" ControlToValidate="rbtnPVR_doc" ValidationGroup="NEXT"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="64" align="center" style="border: 1px solid #000; border-top: none;">9 </td>
                                    <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>चिकित्सा जाँच</strong> Medical <span class="star">*</span></td>
                                    <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;
                                          <asp:RadioButtonList ID="rbtnMedical_doc" runat="server" RepeatDirection="Horizontal">
                                              <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                              <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                          </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnMedical_doc" runat="server" ErrorMessage="Select Medical Document." Display="Dynamic" ControlToValidate="rbtnMedical_doc" ValidationGroup="NEXT"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="64" align="center" style="border: 1px solid #000; border-top: none;">10 </td>
                                    <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>पैन कार्ड</strong> Pan Card No.<span class="star">*</span> </td>
                                    <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;
                                          <asp:RadioButtonList ID="rbtnPan_doc" runat="server" RepeatDirection="Horizontal">
                                              <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                              <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                          </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnPan_doc" runat="server" ErrorMessage="Select Pan Card No Document." Display="Dynamic" ControlToValidate="rbtnPan_doc" ValidationGroup="NEXT"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="64" align="center" style="border: 1px solid #000; border-top: none;">11 </td>
                                    <td width="360" style="padding-left: 7px; border: 1px solid #000; border-left: none; border-top: none;"><strong>आधार कार्ड </strong>Aadhar Card <span class="star">*</span></td>
                                    <td width="192" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">&nbsp;
                                          <asp:RadioButtonList ID="rbtnAadhar_doc" runat="server" RepeatDirection="Horizontal">
                                              <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                              <asp:ListItem Text="NO" Value="N"></asp:ListItem>
                                          </asp:RadioButtonList>

                                        <asp:RequiredFieldValidator ID="rfvrbtnAadhar_doc" runat="server" ErrorMessage="Select Aadhar Card Documrnt." Display="Dynamic" ControlToValidate="rbtnAadhar_doc" ValidationGroup="NEXT"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
            </table>

            <br />
            <div>
                <span style="margin-left: 38%;">
                    <asp:Button ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" Text="Next" CssClass="button1" ValidationGroup="NEXT" />
                    <asp:Button ID="btnPreview" runat="server" OnClick="btnPreview_Click" Text="Preview" CssClass="button1" ValidationGroup="PREV" />
                </span>
            </div>
            <br />
            <asp:HiddenField ID="hfJoining_Id" runat="server" />
            <asp:HiddenField ID="hfApplicant_Id" runat="server" />
        </div>
    </div>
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

        #main-content {
            background: none;
        }
    </style>
</asp:Content>
