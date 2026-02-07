<%@ Page Title="PEME :: Job Portal :: Mazagon Dock Shipbuilders Limited" Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="fill_peme_form.aspx.cs" Inherits="MDLJobPortal_fill_peme_form" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
        $(document).ready(function () {
            var dob = $('#<%= txtPEMEExamDate.ClientID %>');
            $(dob).datepicker({
                changeYear: true,
                minDate: $("#" + '<%= hfPEMEShortlistDate.ClientID %>').val(),
                maxDate: $("#" + '<%= hfPEMEShortlist_LastDate.ClientID %>').val(),
            });
        });
    </script>
    <div id="main-content-inner">
        <div class="title-grid">Upload PEME Form</div>
        <br />
        <div id="filter_details" runat="server">
            <table width="60%" cellpadding="10">
                <tr>
                    <td valign="top">
                        <strong>Job Name: </strong>
                    </td>
                    <td>
                        <strong>
                            <asp:Label ID="lblJobTitle" runat="server"></asp:Label></strong>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Job Registration Number:</strong>
                    </td>
                    <td>
                        <strong>
                            <asp:Label ID="lblJob_reg_No" runat="server"></asp:Label></strong>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Name:</strong>
                    </td>
                    <td>
                        <strong>
                            <asp:Label ID="lblName" runat="server"></asp:Label></strong>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>PEME Exam Date: <span class="star">*</span></strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtPEMEExamDate" runat="server" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtPEMEExamDate" runat="server" ErrorMessage="<br/>Enter PEME Exam Date" ValidationGroup="submit" ControlToValidate="txtPEMEExamDate" Display="Dynamic"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="revtxtPEMEExamDate" runat="server" ControlToValidate="txtPEMEExamDate" ValidationGroup="submit"
                            ErrorMessage="<br/>Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                            Display="Dynamic"></asp:RegularExpressionValidator>
                    </td>

                </tr>
                <tr style="display: none;">
                    <td valign="top">
                        <strong>Photo Identity verified : <span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:TextBox ID="txt_PhotoIdentityverified" runat="server"></asp:TextBox>
                        <%--<asp:RequiredFieldValidator ID="rfvtxt_PhotoIdentityverified" runat="server" ControlToValidate="txt_PhotoIdentityverified"
                                            Display="Dynamic" ErrorMessage="<br/>Enter Photo Identity verified" ValidationGroup="submit"></asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <div class="title-grid">
                            <label>PERSONAL HISTORY</label>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">Have you ever had or do you now have any of the following complaints/ diseases. If yes, give details:-
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Frequent Headaches / Fainting Spells<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnFrequentHeadachesSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnFrequentHeadachesSts" runat="server" ControlToValidate="rbtnFrequentHeadachesSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Any defects in Vision / Colour Vision<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnAnydefectsInVisionSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnAnydefectsInVisionSts" runat="server" ControlToValidate="rbtnAnydefectsInVisionSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>High Blood Pressure<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnHighBloodPressureSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnHighBloodPressureSts" runat="server" ControlToValidate="rbtnHighBloodPressureSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Heart Diseases (Ischemic/ Rheumatic/ Congenital)<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnHeartDiseasesSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnHeartDiseasesSts" runat="server" ControlToValidate="rbtnHeartDiseasesSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Chest Pain / Shortness of Breath<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnChestPainSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnChestPainSts" runat="server" ControlToValidate="rbtnChestPainSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Asthma / TB of Lung <span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnAsthmaSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnAsthmaSts" runat="server" ControlToValidate="rbtnAsthmaSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Joint Pains / Arthritis / Rheumatism<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnJointPainsSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnJointPainsSts" runat="server" ControlToValidate="rbtnJointPainsSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Hernia / Hydrocele / Fissure<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnHerniaSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnHerniaSts" runat="server" ControlToValidate="rbtnHerniaSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Ear Infections<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnEarInfectionsSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnEarInfectionsSts" runat="server" ControlToValidate="rbtnEarInfectionsSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Typhoid / Malaria / Dysentery<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnTyphoidSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnTyphoidSts" runat="server" ControlToValidate="rbtnTyphoidSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Diabetes /  Endocrinological Disease<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnDiabetesSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnDiabetesSts" runat="server" ControlToValidate="rbtnDiabetesSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Urinary/ Kidney Disease<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnUrinarySts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnUrinarySts" runat="server" ControlToValidate="rbtnUrinarySts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Fits /  Convulsions<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnFitsSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnFitsSts" runat="server" ControlToValidate="rbtnFitsSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Chronic Neck Pain / Low Back ache<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnChronicNeckPainSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnChronicNeckPainSts" runat="server" ControlToValidate="rbtnChronicNeckPainSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Peptic Ulcer / Acidity<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnPepticUlcerSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnPepticUlcerSts" runat="server" ControlToValidate="rbtnPepticUlcerSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Venereal Disease <span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnVenerealDiseaseSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnVenerealDiseaseSts" runat="server" ControlToValidate="rbtnVenerealDiseaseSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Past Accidents<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnPastAccidentsSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnPastAccidentsSts" runat="server" ControlToValidate="rbtnPastAccidentsSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Past Operations<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnPastOperationsSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnPastOperationsSts" runat="server" ControlToValidate="rbtnPastOperationsSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>


                <tr>
                    <td valign="top">
                        <strong>Psychological / Psychiatric Disorder<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnPsychologicalSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnPsychologicalSts" runat="server" ControlToValidate="rbtnPsychologicalSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td valign="top">
                        <strong>Skin Disease<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnSkinDiseaseSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnSkinDiseaseSts" runat="server" ControlToValidate="rbtnSkinDiseaseSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>Kidney Stones<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnKidneyStonesSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnKidneyStonesSts" runat="server" ControlToValidate="rbtnKidneyStonesSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>

                <tr>
                    <td valign="top">
                        <strong>Liver Disease / Cirrhosis of the Liver / Jaundice / Hepatitis<span class="star">*</span></strong>
                    </td>
                    <td valign="top">
                        <asp:RadioButtonList ID="rbtnLiverDiseaseSts" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                        </asp:RadioButtonList>
                        <asp:RequiredFieldValidator ID="rfvrbtnLiverDiseaseSts" runat="server" ControlToValidate="rbtnLiverDiseaseSts"
                            Display="Dynamic" ErrorMessage="Select Yes / No Type" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
            </table>
            <table width="75%" cellpadding="10">
                <tr>
                    <td valign="top">
                        <strong>Remarks and Additional Information (if any)</strong>
                    </td>
                    <td valign="top">
                        <asp:TextBox ID="txtRemarksAddnInformation" runat="server" TextMode="MultiLine" Width="400px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>FAMILY HISTORY (Mother/ Father/ Brother/ Sister)
                            Any history in the family in respect of Asthma, Diabetes, Heart attacks, Allergies, Cancers, Kidney Stones, Convulsions – If Yes, please give details:
                        </strong>
                    </td>
                    <td valign="top">
                        <asp:TextBox ID="txtFamilyHistory" runat="server" TextMode="MultiLine" Width="400px"></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td></td>
                    <td>
                        <asp:Button ID="btn_submit" runat="server" class="button" Text="Preview" OnClick="btn_submit_Click"
                            ValidationGroup="submit" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <asp:HiddenField ID="hfPEMEShortlistDate" runat="server"></asp:HiddenField>
    <asp:HiddenField ID="hfPEMEShortlist_LastDate" runat="server"></asp:HiddenField>
    <asp:HiddenField ID="hfApplicant_Id" runat="server"></asp:HiddenField>
    <style>
        .master-pages {
            margin-left: 5%;
        }

        .PEMEtable tbody tr {
            padding: 10%;
        }

        label {
            padding-left: 5px;
        }

        td {
            padding-right: 19px;
        }
    </style>
</asp:Content>


