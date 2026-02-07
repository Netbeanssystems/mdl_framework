<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="fill_attestation_form.aspx.cs" Inherits="MDLJobPortal_fill_attestation_form" %>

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
                maxDate: '0',
                yearRange: '1960:2050'
            });

            $('.gvdateDOB').datepicker({
                changeMonth: true,
                changeYear: true,
                maxDate: '0',
                yearRange: '1960:2010'
            });
        }
    </script>
    <div id="main-content-inner">
        <div class="title-grid">Attestation Form</div>
        <br />
        <div id="filter_details" runat="server">
            <table width="80%" cellpadding="10">
                <tr>
                    <td colspan="2">
                        <div style="float: right; border: 1px solid black; padding: 1px 1px 1px 1px;">
                            <img id="img_Photo" runat="server" height="126" width="135" />
                        </div>

                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <strong>Instruction : </strong>
                        <br />
                        <br />
                        1. सत्यापन फार्म में झूठी सूचना देना अथवा किसी तथ्य को छिपाना अपात्रता समझी जाएगी तथा उसके कारण उम्मीदवार को सरकारी नौकरी के लिए अयोग्य समझे जाने की संभावना है।
The furnishing of false information or suppression of any factual information in the Attestation Form would be a disqualification and is likely to render the candidate unfit for employment under the Government.

                    </td>
                </tr>
                <tr>
                    <td colspan="2">2 . इस फार्म को भरने और भेजने के बाद यदि उम्मीदवार को नज़रबन्द, गिरफ्तार किया जाता है, उस पर मुकदमा चलाया जाता है, बन्दी, जुर्माना, दण्डित, विवर्जित, दोषमुक्त आदि किया जाता है, तो उसकी सूचना तत्काल उस अधिकारी को यथास्थिति  भेजी जानी चाहिये, जिसको पहले सत्यापन फार्म भेजा गया है,ऐसा न करने पर यह समझा जायेगा कि वास्तविक सूचना छिपाई गईं है
If detained, arrested, prosecuted, bound down, fined, convicted, debarred, acquitted etc. subsequent to the completion and submission of this form, the details should be communicated immediately to the authorities to whom the attestation form had been sent early, failing which it will be deemed to be a suppression of factual information.

                    </td>
                </tr>
                <tr>
                    <td colspan="2">3.यदि किसी व्यक्ति के सेवाकाल के दौरान यह पता चलता है कि सत्यापन फार्म में झूठी सूचना दी गई है या किसी तथ्य को छिपाया गया है तो उसकी सेवाएं समाप्त की जा सकती है।
If the fact that false information has been suppression of any factual information in the attestation form comes to notice at any time during the service of a person, his/her services would be liable to the terminated.
                        <br />
                        <br />
                    </td>
                </tr>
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
                        <strong>1) पूरा नाम (साफ़ अक्षरों में) उपनामों सहित (यदि आपने अपने नाम या उपनाम में किसी समय कुछ बढ़ाया या घटाया है तो कृपया बताएं)
NAME IN FULL (IN BLOCK CAPITALS) with aliases, if any (please indicate if you have added or dropped in any stage any part of your name or surname)</strong>
                        <span class="star">*</span>
                    </td>
                    <td>
                        <asp:Label ID="txtName" runat="server" TextMode="MultiLine" Width="400px"></asp:Label>
                        <%--<asp:RequiredFieldValidator ID="rfvtxtName" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtName" ValidationGroup="submit"></asp:RequiredFieldValidator>--%>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>2) a) वर्तमान पूरा पता (अर्थात ग्राम, थाना और जिला या मकान नं., गली / सड़क / मार्ग और नगर) Present Residential Address in full (i.e. Village, Thana & District, or House No. / Lane / Street / Road & Town)</strong>
                        <span class="star">*</span>
                    </td>
                    <td>
                        <asp:TextBox ID="txtPresentResidentialAddress" runat="server" TextMode="MultiLine" Width="400px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtPresentResidentialAddress" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPresentResidentialAddress" ValidationGroup="submit"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>2) b) वर्तमान निकटतम पुलिस स्टेशन का पता Address of the present Nearest Police Station</strong>
                        <span class="star">*</span>
                    </td>
                    <td>
                        <asp:TextBox ID="txtPoliceStationNearestAddress" runat="server" TextMode="MultiLine" Width="400px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtPoliceStationNearestAddress" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPoliceStationNearestAddress" ValidationGroup="submit"></asp:RequiredFieldValidator>

                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>2) c) प्राधिकारी का पूरा पता पिन कोड सहित(जैसे एसपी, डीएम, कमिश्नर, आदि)उनके न्यायाधिकार क्षेत्र के अंतर्गत निकटतम पुलिस स्टेशन का नाम जो उपरोक्त 2(बी) के अंतर्गत उल्लेखित 
Complete address with Pin Code of the Authority (e.g. SP, DM, Commissioner, etc.) under whose jurisdiction the nearest police station as mentioned at 2(b) above falls</strong>
                        <span class="star">*</span>
                    </td>
                    <td>
                        <asp:TextBox ID="txtAuthorityCompleteAddress" runat="server" TextMode="MultiLine" Width="400px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtAuthorityCompleteAddress" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtAuthorityCompleteAddress" ValidationGroup="submit"></asp:RequiredFieldValidator>

                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>3) a) घर का पूरा पता (अर्थात ग्राम, थाना और जिला या मकान नं., गली / सड़क / मार्ग और नगर और जिले के मुख्यालय का नाम) Home address (Native Place) in full i.e. Village Thana & District or House No./ Lane / Street Road & Town & Name of District Headquarters) </strong>
                        <span class="star">*</span>
                    </td>
                    <td>
                        <asp:TextBox ID="txtHomeAddress" runat="server" TextMode="MultiLine" Width="400px"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvtxtHomeAddress" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtHomeAddress" ValidationGroup="submit"></asp:RequiredFieldValidator>

                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>3) b) यदि पाकिस्तान का मूल निवासी है तो उस देश  का पता और वहा से भारत संघ में प्रवासन की तिथि
If originally a resident of Pakistan, the address in that country and the date of migration to Indian Union </strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txtROPakAddress" runat="server" TextMode="MultiLine" Width="400px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td valign="top" colspan="2">
                        <strong>4. उन स्थानों का ब्योरा (रहने की अवधियों सहित) जहाँ आप पिछले पांच वर्षों में एक वर्ष से अधिक समय तक रहे हों। यदि विदेश (पाकिस्तान सहित) रहे हों तो उन स्थानों का ब्योरा देना चाहिये जहाँ आप 21वर्ष की आयु होने के बाद एक वर्ष से अधिक समय तक रहे हों।
Particulars of places (with periods of residence) where you have resided for more than ONE YEAR at a time during the preceding FIVE YEARS. In case of stay abroad (including PAKISTAN) particulars of all places where you have resided for more than ONE YEAR after attaining the age of 21 YEARS should be given).
                        </strong>
                    </td>
                </tr>
                <tr>
                    <td valign="top" colspan="2">
                        <asp:UpdatePanel ID="updatepanel1" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="Gv_AttestationAddnAddress" runat="server" ShowFooter="true" AutoGenerateColumns="false"
                                    Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0"
                                    Class="colored-table" Style="border-collapse: collapse;" OnRowDataBound="Gv_AttestationAddnAddress_RowDataBound">
                                    <Columns>
                                        <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />
                                        <asp:TemplateField HeaderText="Sr.No./क्र सं">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                                <asp:Label ID="lblAttenAddnAddressID" runat="server" Width="90%" Text='<%#Eval("AttenAddnAddressID") %>' Visible="false"></asp:Label>
                                                <asp:Label ID="lblApplicantId" runat="server" Width="90%" Text='<%#Eval("ApplicantId") %>' Visible="false"></asp:Label>
                                                <asp:Label ID="lblAttestationID" runat="server" Width="90%" Text='<%#Eval("AttestationID") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="From Date/तिथि से">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txt_Fromdate" runat="server" Width="90%" Text='<%#Eval("FromDate") %>' placeholder="DD/MM/YYYY" CssClass="gvdate" MaxLength="50" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfv_txt_Fromdate" runat="server" ErrorMessage="Please enter from date"
                                                    Display="Dynamic" ControlToValidate="txt_Fromdate" ValidationGroup="submit">*</asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ID="rev_txt_Fromdate" runat="server" ControlToValidate="txt_Fromdate"
                                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="submit"
                                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="To Date/तिथि तक">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txt_Todate" runat="server" Width="90%" Text='<%#Eval("Todate") %>' placeholder="DD/MM/YYYY" CssClass="gvdate" MaxLength="50" onkeyup="validCal(this)" autocomplete="off"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfv_txt_Todate" runat="server" ErrorMessage="Please enter to date" ValidationGroup="submit"
                                                    Display="Dynamic" ControlToValidate="txt_Todate">*</asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ID="rev_txt_Todate" runat="server" ControlToValidate="txt_Todate"
                                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="submit"
                                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Residential Address in full (i.e. Village, Thana & District, or House No. / Lane / Street / Road & Town) / वर्तमान पूरा पता (अर्थात ग्राम, थाना और जिला या मकान नं., गली / सड़क / मार्ग और नगर)">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtResidentialAddress" runat="server" Width="90%" Text='<%#Eval("ResidentialAddress") %>'></asp:TextBox>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Name of the District Headquarters of the Place mentioned in the preceding column / पिछले कॉलम में उल्लेख किएं गएं स्थान के जिला मुख्यालय का नाम">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtDistinctHeadquarters" runat="server" Width="90%" Text='<%#Eval("DistinctHeadquarters") %>'></asp:TextBox>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Remove/Add हटाएं/जोड़ें">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="IbtnRemove_AttestationAddnAddress" ImageUrl="images/delete.png" runat="server"
                                                    ToolTip="remove" CommandArgument='<%#Eval("RowNumber")+ "," + Eval("AttenAddnAddressID") %>'
                                                    OnClick="IbtnRemove_AttestationAddnAddress_Click" ValidationGroup="vgMDL" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            <FooterStyle HorizontalAlign="Right" />
                                            <FooterTemplate>
                                                <asp:ImageButton ID="ImgAddNew_AttestationAddnAddress" runat="server" ValidationGroup="vgMDL" ImageUrl="images/add1.jpg"
                                                    CssClass="flRight add" OnClick="ImgAddNew_AttestationAddnAddress_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td valign="top" colspan="2">
                        <table border="1" cellspacing="0" cellpadding="0" width="100%" style="border-color: #CCCCCC; width: 100%; border-collapse: collapse; border-collapse: collapse;" class="colored-table tblstructure">
                            <tbody>
                                <tr>
                                    <th style="padding: 12px 3px 5px 10px" width="105" align="center" style="border: 1px solid #000; border-left: none;">
                                        <label style="margin: 0px 180px 0px 0px;">5</label>
                                    </th>
                                    <th style="padding: 12px 3px 5px 10px" width="105" align="center" style="border: 1px solid #000; border-left: none;"><strong>नाम</strong><strong>, राष्ट्रीयता (जन्म से और / या अधिवास से) </strong>Name Nationality by Birth &amp; / or by Domicile<strong> </strong></th>
                                    <th style="padding: 12px 3px 5px 10px" width="71" align="center" style="border: 1px solid #000; border-left: none;"><strong>जन्म स्थान </strong>Place of Birth<strong> </strong></th>
                                    <th style="padding: 12px 3px 5px 10px" width="112" align="center" style="border: 1px solid #000; border-left: none;"><strong>व्यवसाय (यदि सेवा    में हो तो पूरा पदनाम और कार्यालय का पूरा पता दिया जाय </strong>Occupation (If employed give designation &amp; Official    Address<strong> </strong></th>
                                    <th style="padding: 12px 3px 5px 10px" width="132" align="center" style="border: 1px solid #000; border-left: none;"><strong>वर्तमान डाक का पता    (यदि मृतक हो तो अंतिम पता) </strong>Present Postal Address    (If dead give last address<strong> </strong></th>
                                    <th style="padding: 12px 3px 5px 10px" width="115" align="center" style="border: 1px solid #000; border-left: none;"><strong>घर का स्थायी पता </strong>Permanent / Native place Home Address<strong> </strong></th>
                                </tr>
                                <tr>
                                    <td width="159" style="border: 1px solid #000; border-top: none;"><strong>पिता का पूरा    नाम उपनामों सहित यदि कोई हो </strong>Father’s Name in full    aliases if any <span class="star">*</span> </td>
                                    <td width="105" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtFName" runat="server" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtFName" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                    <td width="71" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtFBirthPlace" runat="server" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtFBirthPlace" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                    </td>
                                    <td width="112" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtFOccupation" runat="server" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtFOccupation" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                    </td>
                                    <td width="132" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtFPostalAddress" runat="server" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtFPostalAddress" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                    </td>
                                    <td width="115" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtFHomeAddress" runat="server" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtFHomeAddress" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                    </td>
                                </tr>
                                <tr>
                                    <td width="159" style="border: 1px solid #000; border-top: none;"><strong>माता </strong>/ Mother <span class="star">*</span></td>
                                    <td width="105" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtMName" runat="server" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtMName" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                    <td width="71" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtMBirthPlace" runat="server" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtMBirthPlace" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                    </td>
                                    <td width="112" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtMOccupation" runat="server" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtMOccupation" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                    <td width="132" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtMPostalAddress" runat="server" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtMPostalAddress" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                    </td>
                                    <td width="115" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtMHomeAddress" runat="server" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtMHomeAddress" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                    </td>
                                </tr>
                                <tr>
                                    <td width="159" style="border: 1px solid #000; border-top: none;"><strong>पत्नी / पति </strong><strong></strong>
                                        <br>
                                        Wife / Husband </td>
                                    <td width="105" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtWHName" runat="server" TextMode="MultiLine"></asp:TextBox></td>
                                    <td width="71" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtWHSBirthPlace" runat="server" TextMode="MultiLine"></asp:TextBox></td>
                                    <td width="112" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtWHSOccupation" runat="server" TextMode="MultiLine"></asp:TextBox></td>
                                    <td width="132" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtWHSPostalAddress" runat="server" TextMode="MultiLine"></asp:TextBox>
                                    </td>
                                    <td width="115" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtWHSHomeAddress" runat="server" TextMode="MultiLine"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td width="159" style="border: 1px solid #000; border-top: none;"><strong>भाई </strong><strong>/ </strong>Brother (s)<strong> </strong></td>
                                    <td width="105" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtBName" runat="server" TextMode="MultiLine"></asp:TextBox></td>
                                    <td width="71" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtBBirthPlace" runat="server" TextMode="MultiLine"></asp:TextBox></td>
                                    <td width="112" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtBOccupation" runat="server" TextMode="MultiLine"></asp:TextBox></td>
                                    <td width="132" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtBPostalAddress" runat="server" TextMode="MultiLine"></asp:TextBox>
                                    </td>
                                    <td width="115" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtBHomeAddress" runat="server" TextMode="MultiLine"></asp:TextBox></td>
                                </tr>
                                <tr>
                                    <td width="159" style="border: 1px solid #000; border-top: none;"><strong>बहनें</strong><strong> / </strong>Sister (s)<strong> </strong></td>
                                    <td width="105" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtSName" runat="server" TextMode="MultiLine"></asp:TextBox></td>
                                    <td width="71" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtSBirthPlace" runat="server" TextMode="MultiLine"></asp:TextBox></td>
                                    <td width="112" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtSOccupation" runat="server" TextMode="MultiLine"></asp:TextBox></td>
                                    <td width="132" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtSPostalAddress" runat="server" TextMode="MultiLine"></asp:TextBox>
                                    </td>
                                    <td width="115" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtSHomeAddress" runat="server" TextMode="MultiLine"></asp:TextBox></td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>

                <tr>
                    <td colspan="2">
                        <table border="1" cellspacing="0" cellpadding="0" width="100%" style="border-color: #CCCCCC; width: 100%; border-collapse: collapse; border-collapse: collapse;" class="colored-table tblstructure">
                            <tbody>
                                <tr>
                                    <td width="20%" valign="top" align="center" style="border: 1px solid #000; border-top: none;"><strong>5.a) </strong></td>
                                    <td width="80%" colspan="4" valign="top" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <%--<label style="margin: 0px 180px 0px 0px"><strong>राष्ट्रीयता (जन्म    से और / या अधिवास से / Nationality (by birth    and / or by domicile)</strong></label></td>--%>
                                        <label style="margin: 0px 180px 0px 0px">
                                            <strong>Information to be furnished with regard to son(s) and/or duaghter(s) in case they are studying/living in a foreign country<br />
                                                विदेश में पढ़ रहे पुत्र (पुत्रों) और /या पुत्री (पुत्रियों) से सम्बंधित सूचना दी जाए
                                            </strong>
                                        </label>
                                    </td>
                                </tr>
                                <tr>
                                    <th width="20%" valign="top" align="center" style="border: 1px solid #000; border-top: none;"><strong>नाम / </strong>Name<strong> </strong></th>
                                    <th width="20%" valign="top" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><strong>राष्ट्रीयता (जन्म    से और / या अधिवास से / </strong>Nationality (by birth    and / or by domicile)<strong> </strong></th>
                                    <th width="20%" valign="top" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><strong>जन्म का स्थान </strong><strong>/ </strong>Place of birth<strong> </strong></th>
                                    <th width="20%" valign="top" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><strong>देश का नाम जहा पढ़ रहे / रह रहे हैं पूरा पता / </strong>Country in which studying / living with full address<strong> </strong></th>
                                    <th width="20%" valign="top" align="center" style="border: 1px solid #000; border-top: none; border-left: none;"><strong>पिछले कालम में दिए गये देश में जिस तारीख से पढ़ रह रहे हैं / </strong>Date from which studying / living in the country mentioned in previous column<strong> </strong></th>
                                </tr>
                                <tr>
                                    <td width="20%" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">1.
                                        <asp:TextBox ID="txtForeignChildName1" runat="server" TextMode="MultiLine" Width="170px"></asp:TextBox>                                       
                                    </td>
                                    <td width="20%" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtForeignChildNationality1" runat="server" TextMode="MultiLine" Width="200px"></asp:TextBox> 
                                    </td>
                                    <td width="20%" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtForeignChildBirthPlace1" runat="server" TextMode="MultiLine" Width="200px"></asp:TextBox>                                        
                                    </td>
                                    <td width="20%" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtForeignChildCountryStuding1" runat="server" TextMode="MultiLine" Width="200px"></asp:TextBox> 
                                    </td>
                                    <td width="20%" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtForeignChildStudingCountryDate1" runat="server" Width="200px" placeholder="DD/MM/YYYY" onkeyup="validCal(this)" CssClass="gvdate"></asp:TextBox>                                        
                                        <asp:RegularExpressionValidator ID="revtxtForeignChildStudingCountryDate1" runat="server" ControlToValidate="txtForeignChildStudingCountryDate1"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="submit"
                                            Display="Dynamic"></asp:RegularExpressionValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="20%" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">2.&nbsp;&nbsp;
                                        <asp:TextBox ID="txtForeignChildName2" runat="server" TextMode="MultiLine" Width="170px"></asp:TextBox></td>
                                    <td width="20%" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtForeignChildNationality2" runat="server" TextMode="MultiLine" Width="200px"></asp:TextBox></td>
                                    <td width="20%" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtForeignChildBirthPlace2" runat="server" TextMode="MultiLine" Width="200px"></asp:TextBox></td>
                                    <td width="20%" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtForeignChildCountryStuding2" runat="server" TextMode="MultiLine" Width="200px"></asp:TextBox></td>
                                    <td width="20%" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtForeignChildStudingCountryDate2" runat="server" Width="200px" placeholder="DD/MM/YYYY" onkeyup="validCal(this)" CssClass="gvdate"></asp:TextBox></td>
                                    <asp:RegularExpressionValidator ID="revtxtForeignChildStudingCountryDate2" runat="server" ControlToValidate="txtForeignChildStudingCountryDate2"
                                        ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="submit"
                                        Display="Dynamic"></asp:RegularExpressionValidator>
                                </tr>

                            </tbody>
                        </table>
                    </td>

                </tr>

                <tr>
                    <td colspan="2">
                        <table border="0" cellspacing="0" cellpadding="0" width="100%" class="simple-tbl">
                            <tbody>
                                <tr>
                                    <td width="38" valign="top" align="center" style="border: 1px solid #000;">&nbsp;6.</td>
                                    <td width="26" valign="top" align="center" style="border: 1px solid #000; border-left: none;">(क) </td>
                                    <td width="365" valign="top" style="border: 1px solid #000; border-left: none;">राष्ट्रीयता
                                        <br>
                                        Nationality <span class="star">*</span></td>
                                    <td width="239" colspan="4" valign="top" style="border: 1px solid #000; border-left: none;">
                                        <asp:TextBox ID="txtNationality" runat="server" Width="50%"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtNationality" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtNationality" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="38" rowspan="3" valign="top" align="center" style="border: 1px solid #000; border-top: none;">7.</td>
                                    <td width="26" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">(ख)</td>
                                    <td width="364" valign="top" style="border: 1px solid #000; border-top: none; border-left: none;">जन्म की तारीख (इस्वी संवत् में) 
                                        <br>
                                        Date of Birth (in Christian era) <span class="star">*</span></td>
                                    <td width="240" colspan="2" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtDOB" runat="server" Width="50%" onkeyup="validCal(this)" CssClass="gvdateDOB" autocomplete="off" AutoPostBack="true" OnTextChanged="txtDOB_TextChanged"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="revtxtDOB" runat="server" ControlToValidate="txtDOB"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="submit"
                                            Display="Dynamic">
                                        </asp:RegularExpressionValidator>
                                        <asp:RequiredFieldValidator ID="rfvtxtDOB" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtDOB" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="26" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">(ग) </td>
                                    <td width="364" style="border: 1px solid #000; border-top: none; border-left: none;">वर्तमान आयु 
                                        <br>
                                        Present Age <span class="star">*</span></td>
                                    <td width="240" colspan="2" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtPresentAge" runat="server" Width="50%"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtPresentAge" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPresentAge" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>

                                <tr>
                                    <td width="26" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">(घ)</td>
                                    <td width="364" style="border: 1px solid #000; border-top: none; border-left: none;">मैट्रिक के समय आयु
                                        <br>
                                        Age at Matriculation <span class="star">*</span></td>
                                    <td width="240" colspan="2" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtAgeAtMatriculation" runat="server" Width="50%"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtAgeAtMatriculation" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtAgeAtMatriculation" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="38" rowspan="3" valign="top" align="center" style="border: 1px solid #000; border-top: none;">8. </td>
                                    <td width="26" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(क)</td>
                                    <td width="364" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">जन्म स्थान, जिला और राज्य जिसमें यह स्थित हैं 
                                        <br>
                                        Place of Birth, District and State in which situated 
                                        <span class="star">*</span>
                                    </td>
                                    <td width="240" colspan="2" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:TextBox ID="txtPlaceofBirth" runat="server" Width="50%"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtPlaceofBirth" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPlaceofBirth" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>

                                    <td width="26" align="center" style="border: 1px solid #000; border-left: none;">(ख)

                                    </td>
                                    <td width="364" valign="top" style="border: 1px solid #000; border-left: none;">आप किस जिले और राज्य के है 
                                        <br>
                                        District and State to which you belong <span class="star">*</span></td>
                                    <td width="240" colspan="2" style="border: 1px solid #000; border-left: none;">
                                        <asp:TextBox ID="txtDistrictStateToBelong" runat="server" Width="50%"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtDistrictStateToBelong" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtDistrictStateToBelong" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="26" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">(ग)</td>
                                    <td width="364" style="border: 1px solid #000; border-top: none; border-left: none;">आपके पिता मूल रूप से किस जिले और राज्य के हैं  
                                        <br>
                                        District and State to which your father originally belongs
                                        <span class="star">*</span>
                                    </td>
                                    <td width="240" colspan="2" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:TextBox ID="txtDistrictStateToOriginallyBelong" runat="server" Width="50%"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtDistrictStateToOriginallyBelong" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtDistrictStateToOriginallyBelong" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>


                <tr>
                    <td colspan="2">
                        <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin: 10px 0;" class="simple-tbl">
                            <tbody>
                                <tr>
                                    <td width="38" rowspan="6" valign="top" align="center" style="border: 1px solid #000;">9. </td>
                                    <td width="26" align="center" style="border: 1px solid #000; border-left: none;">(क)</td>
                                    <td width="364" valign="top" style="border: 1px solid #000; border-left: none;">आपका धर्मं
                                        <br>
                                        Your religion <span class="star">*</span></td>
                                    <td width="240" colspan="2" style="border: 1px solid #000; border-left: none;">
                                        <asp:TextBox ID="txtReligion" runat="server" Width="50%"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtReligion" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtReligion" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="26" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">(ख)</td>
                                    <td width="364" style="border: 1px solid #000; border-top: none; border-left: none;">क्या आप अनुसूचित जाति/ जनजाति / अन्य पिछड़ी जाति से संबंधित हैं?  उत्तर हां या नहीं के रूप में दें। (यदि हाँ तो प्रासंगिक प्रमाण पत्र संलग्न करें) Are you a member of a Scheduled Caste / Scheduled Tribe / OBC? Answer `Yes or No’ (If yes, attach certificate) <span class="star">*</span></td>
                                    <td width="240" colspan="2" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:DropDownList ID="txtIsMemberOfScheduleCaste" runat="server" Width="50%" Height="35px" AutoPostBack="true" OnSelectedIndexChanged="txtIsMemberOfScheduleCaste_SelectedIndexChanged">
                                            <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                        </asp:DropDownList>

                                        <asp:RequiredFieldValidator ID="rfvtxtIsMemberOfScheduleCaste" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtIsMemberOfScheduleCaste" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="26" align="center" style="border: 1px solid #000; border-top: none; border-left: none;">(ग)</td>
                                    <td width="364" style="border: 1px solid #000; border-top: none; border-left: none;">जाति प्रमाण पत्र
                                        <br />
                                        Caste Certificate<span class="star" id="star_caste" runat="server" visible="false">*</span></td>
                                    <td width="240" colspan="2" style="border: 1px solid #000; border-top: none; border-left: none;">
                                        <asp:FileUpload ID="fu_caste" runat="server" />
                                        <a id="a_caste" runat="server" visible="false" target="_blank">View Caste Certificate</a>
                                        <asp:Label ID="lbl_ErrorMsg" runat="server" Visible="false"></asp:Label>
                                        <asp:RequiredFieldValidator ID="rfvfu_caste" runat="server" ErrorMessage="This Field is Mandatory" Enabled="false" ControlToValidate="fu_caste" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                        <asp:HiddenField ID="hf_file" runat="server" />
                                    </td>
                                </tr>

                            </tbody>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">10. विद्यालयों / महाविद्यालयों में 15 वर्ष की आयु से (अब तक) सभी शिक्षा प्राप्त करने के स्थान को दर्शिते हुए शैक्षिक योग्यता: All Educational qualification showing places of education with years in School and Colleges since 15th year of age (Till date):
                    </td>
                </tr>

                <tr>
                    <td colspan="2">
                        <asp:UpdatePanel ID="updatepanel2" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gvEducationalQualificationAttn" runat="server" ShowFooter="true" AutoGenerateColumns="false"
                                    Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0" Class="colored-table" Style="border-collapse: collapse;" OnRowDataBound="gvEducationalQualificationAttn_RowDataBound">
                                    <Columns>
                                        <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />
                                        <asp:TemplateField HeaderText="Sr.No.">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                                <asp:Label ID="lblEducationalAttnId" runat="server" Width="90%" Text='<%#Eval("EducationalAttnId") %>' Visible="false"></asp:Label>
                                                <asp:Label ID="lblAttestationID" runat="server" Width="90%" Text='<%#Eval("AttestationID") %>' Visible="false"></asp:Label>
                                                <asp:Label ID="lblApplicantId" runat="server" Width="90%" Text='<%#Eval("ApplicantId") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="स्कूल / कॉलज का नाम और पूरा पता /  Name of School / College with full address">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtSchoolNameFullAddress" runat="server" Width="90%" Text='<%#Eval("SchoolNameFullAddress") %>' Visible="true"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvtxtSchoolNameFullAddress" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtSchoolNameFullAddress" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="25%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="प्रवेश की तारीख़ Date of Entering">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEnteringDate" runat="server" Width="90%" Text='<%#Eval("EnteringDate") %>' placeholder="DD/MM/YYYY" CssClass="gvdate" MaxLength="50" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="rev_txt_Fromdate" runat="server" ControlToValidate="txtEnteringDate"
                                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="submit"
                                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                                <asp:RequiredFieldValidator ID="rfvtxtEnteringDate" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtEnteringDate" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="छोड़ने की तारीख़ / Date of Leaving">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtLeavingDate" runat="server" Width="90%" Text='<%#Eval("LeavingDate") %>' placeholder="DD/MM/YYYY" CssClass="gvdate" MaxLength="50" onkeyup="validCal(this)" autocomplete="off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="rev_txt_Todate" runat="server" ControlToValidate="txtLeavingDate"
                                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="submit"
                                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                                <asp:RequiredFieldValidator ID="rfvtxtLeavingDate" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtLeavingDate" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="परीक्षा उत्तीर्ण / सम्मिलित Examination Passed / Appearing">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtExaminationPassedAppearing" runat="server" Width="90%" Text='<%#Eval("ExaminationPassedAppearing") %>'></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvtxtExaminationPassedAppearing" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtExaminationPassedAppearing" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="25%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remove/ Add">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="IbtnRemove_EducationalQualificationAttn" ImageUrl="images/delete.png" runat="server"
                                                    ToolTip="remove" CommandArgument='<%#Eval("RowNumber")+ "," + Eval("EducationalAttnId") %>'
                                                    OnClick="IbtnRemove_EducationalQualificationAttn_Click" ValidationGroup="vgMDL" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                            <FooterStyle HorizontalAlign="Right" />
                                            <FooterTemplate>
                                                <asp:ImageButton ID="ImgAddNew_EducationalQualificationAttn" runat="server" ValidationGroup="vgMDL" ImageUrl="images/add1.jpg"
                                                    CssClass="flRight add" OnClick="ImgAddNew_EducationalQualificationAttn_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>

                <tr>
                    <td colspan="2">11.	(क) क्या आप केंद्रीय सरकार अथवा राज्य सरकार अथवा अर्ध सरकार अथवा अर्ध स्वायत्त निकाय अथवा लोक उपक्रम अथवा निजी प्रतिष्ठान अथवा संस्थान में नियुक्त है अथवा कभी भी नियुक्त हुए? यदि हां नियोजन का तिथि सहित सम्पूर्ण विवरण दें:
Are you holding or have any time held any appointment under the Central or State Government, Semi-Government or a Quasi-Government body or an autonomous body, or a public undertaking or a private firm or institution? If so give full particulars with dates or employments up-to-dates:
                    </td>
                </tr>

                <tr>
                    <td colspan="2">
                        <asp:UpdatePanel ID="updatepanel3" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gvEmploymentDetailsAttn" runat="server" ShowFooter="true" AutoGenerateColumns="false"
                                    Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0" Class="colored-table" Style="border-collapse: collapse;" OnRowDataBound="gvEmploymentDetailsAttn_RowDataBound">
                                    <Columns>
                                        <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />
                                        <asp:TemplateField HeaderText="Sr.No.">
                                            <ItemTemplate>
                                                <%# Container.DataItemIndex + 1 %>
                                                <asp:Label ID="lblEmpAttnId" runat="server" Width="90%" Text='<%#Eval("EmpAttnId") %>' Visible="false"></asp:Label>
                                                <asp:Label ID="lblAttestationID" runat="server" Width="90%" Text='<%#Eval("AttestationID") %>' Visible="false"></asp:Label>
                                                <asp:Label ID="lblApplicantId" runat="server" Width="90%" Text='<%#Eval("ApplicantId") %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="से / From">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEmpFrom" runat="server" Width="90%" Text='<%#Eval("EmpFrom") %>' placeholder="DD/MM/YYYY" CssClass="gvdate" MaxLength="50" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="revtxtEmpFrom" runat="server" ControlToValidate="txtEmpFrom"
                                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="submit"
                                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="तक / To">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEmpTo" runat="server" Width="90%" Text='<%#Eval("EmpTo") %>' placeholder="DD/MM/YYYY" CssClass="gvdate" MaxLength="50" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="revtxtEmpTo" runat="server" ControlToValidate="txtEmpTo"
                                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="submit"
                                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="पद, परलिब्धियाँ तथा रोजगार का स्वरुप Post, employment category">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtPostEmpCategory" runat="server" Width="90%" Text='<%#Eval("PostEmpCategory") %>'></asp:TextBox>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="नियोक्ता का पूरा नाम व पता Name of the Employer & Full Address">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEmpNameAddress" runat="server" Width="90%" Text='<%#Eval("EmpNameAddress") %>'></asp:TextBox>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="पहली नौकरी छोड़ने का कारण Reason for leaving">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEmpReasonLeaving" runat="server" Width="90%" Text='<%#Eval("EmpReasonLeaving") %>'></asp:TextBox>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="20%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Remove/ Add">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="IbtnRemove_EmploymentDetailsAttn" ImageUrl="images/delete.png" runat="server"
                                                    ToolTip="remove" CommandArgument='<%#Eval("RowNumber")+ "," + Eval("EmpAttnId") %>'
                                                    OnClick="IbtnRemove_EmploymentDetailsAttn_Click" ValidationGroup="vgMDL" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                                            <FooterStyle HorizontalAlign="Right" />
                                            <FooterTemplate>
                                                <asp:ImageButton ID="ImgAddNew_EmploymentDetailsAttn" runat="server" ValidationGroup="vgMDL" ImageUrl="images/add1.jpg"
                                                    CssClass="flRight add" OnClick="ImgAddNew_EmploymentDetailsAttn_Click" />
                                            </FooterTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>


                <tr>
                    <td colspan="2">11.	क्या पिछली सेवा भारत सरकार / राज्य सरकार / भारत सरकार या किसी राज्य सरकार के स्वामित्व या संचालित किसी उपक्रम, किसी स्वायत्त निकाय, विश्वविद्यालय / स्थानीय निकाय के अधीन थी, और अपना केन्द्रीय सिविल सेवायें (अस्थायी सेवा) नियम, 1965 के नियम 5 के अधीन या किन्ही, इसी प्रकार के नियमों के अधीन एक महीने का नोटिस देकर सेवा छोड़ी थी तो क्या आपके विरूद्ध कोई अनुशासनिक कार्यवाही की गयी या जब आपकी सेवा को समाप्त करने के लिए नोटिस दिया गया था या बाद में आपकी सेवा के वास्तव में समाप्त होने से पहले तक आपने किसी मामले में आपके आचरण के लिए स्पष्टीकरण माँगा गया था? If the previous employment was under the Government of India / State Government/ an Undertaking owned or controlled by the Govt. of India or State Government / Autonomous body / University / local body and you had left service on giving a month notice under Rule 5 of the Central Civil Services (Temporary Service) Rules, 1965 or any similar corresponding rules where any disciplinary proceedings framed against you or had you been called upon to explain your conduct in any matter at the time you gave notice of termination of service, or at a subsequent date before your services actually terminated?
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin: 10px 0;" class="simple-tbl">
                            <tbody>
                                <tr>
                                    <td width="49" rowspan="11" valign="top" style="border: 1px solid #000;">12.</td>
                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none;">(क)</td>
                                    <td width="398" valign="top" style="border: 1px solid #000; border-left: none;">क्या आप को कभी गिरफ्तार किया गया है?<br />
                                        Have you ever been arrested? <span class="star">*</span> </td>
                                    <td width="118" colspan="2" align="center" style="border: 1px solid #000; border-left: none;">
                                        <asp:RadioButtonList ID="rbtnArrestedSts" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnArrestedSts" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="rbtnArrestedSts" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(ख)</td>
                                    <td width="398" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">क्या आप पर कभी मुकदमा चलाया गया है?<br />
                                        Have you ever been prosecuted? <span class="star">*</span>  </td>
                                    <td width="118" colspan="2" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:RadioButtonList ID="rbtnProsecutedSts" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnProsecutedSts" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="rbtnProsecutedSts" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(ग) </td>
                                    <td width="398" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">क्या आपको कभी नज़रबंद किया गया है?<br>
                                        Have you ever been kept under detention? <span class="star">*</span> </td>
                                    <td width="118" colspan="2" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:RadioButtonList ID="rbtnDetentionSts" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnDetentionSts" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="rbtnDetentionSts" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(घ)</td>
                                    <td width="398" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">क्या आप कभी बंदी बनाए गए है?<br>
                                        Have you ever been bound down?  <span class="star">*</span> </td>
                                    <td width="118" colspan="2" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:RadioButtonList ID="rbtnBoundDownSts" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnBoundDownSts" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="rbtnBoundDownSts" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(ङ)</td>
                                    <td width="398" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">क्या आप पर किसी विधि न्यायालय द्वारा जुर्माना लगाया गया    है?<br>
                                        Have you ever been fined by a Court of Law? <span class="star">*</span> </td>
                                    <td width="118" colspan="2" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:RadioButtonList ID="rbtnFinedByCourtSts" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnFinedByCourtSts" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="rbtnFinedByCourtSts" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(च)</td>
                                    <td width="398" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">क्या आपको किसी अपराध के लिए न्यायालय द्वारा दोषी ठहराया    गया है?<br>
                                        Have you ever been convicted by a Court of    Law for any offence? <span class="star">*</span> </td>
                                    <td width="118" colspan="2" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:RadioButtonList ID="rbtnConvictedCourtOfLawSts" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnConvictedCourtOfLawSts" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="rbtnConvictedCourtOfLawSts" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(छ)</td>
                                    <td width="398" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">क्या आप कभी किसी परीक्षा के लिए विवर्जित ठहराए गए या    किसी विश्वविद्यालय या किसी शैक्षणिक प्राधिकरण/ संस्था द्वारा प्रतिबंधित किया गया है?<br>
                                        Have you ever been debarred from any Examination    or rusticated by any University or any other educational authority/    Institution? <span class="star">*</span></td>
                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:RadioButtonList ID="rbtnDebarredRusticatedSts" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnDebarredRusticatedSts" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="rbtnDebarredRusticatedSts" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                    </td>
                                </tr>
                                <tr>                                   
                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none;">(ज)</td>
                                    <td width="398" valign="top" style="border: 1px solid #000; border-left: none;">क्या आपको कभी सेवा आयोग/ कर्मचारी चयन आयोग द्वारा उसकी किसी परीक्षा में बैठने/ चयन के लिए विवर्जित/ अयोग्य ठहराए गया है?
                                        <br>
                                        Have you ever been debarred/ disqualified by any Public Service Commission/ Staff selection Commission for any of its    examination/ selection? <span class="star">*</span> </td>
                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none;">
                                        <asp:RadioButtonList ID="rbtnDebarredPublicServiceSts" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnDebarredPublicServiceSts" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="rbtnDebarredPublicServiceSts" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                    </td>
                                </tr>
                                <tr>
                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(झ)</td>
                                    <td width="398" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">इस सत्यापन फार्म को भरते समय क्या किसी न्यायालय में    आपके विरुद्ध कोई मामला चल रहा है/ लंबित है?<br>
                                        Is any case pending against you in any court    of law at the time of filling up this Attestation Form? <span class="star">*</span> </td>
                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:RadioButtonList ID="rbtnCasePendingCourtSts" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnCasePendingCourtSts" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="rbtnCasePendingCourtSts" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                    </td>
                                </tr>
                                <tr>
                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(ञ)</td>
                                    <td width="398" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">इस सत्यापन फार्म को भरते समय क्या किसी शैक्षणिक    प्राधिकरण/ संस्था में आपके विरुद्ध कोई मामला चल रहा है?<br>
                                        Is any case pending against you in any University/ or any other educational authority/ Institution at the time of    filling up this Attestation Form? </td>
                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:RadioButtonList ID="rbtnCasePendingAgainstUniversitySts" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="37" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">(ट)</td>
                                    <td width="398" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">क्या सरकार के अधीन/ किसी प्रशिक्षण संस्थान से कार्य    मुक्त/निष्कासित/प्रत्याहत किया गया है?<br>
                                        Whether discharged/ expelled/ withdrawn from    any training institution under the Government or otherwise  <span class="star">*</span></td>
                                    <td width="118" align="center" style="border: 1px solid #000; border-left: none; border-top: none;">
                                        <asp:RadioButtonList ID="rbtnDischargeTrainingInstitutionSts" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnDischargeTrainingInstitutionSts" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="rbtnDischargeTrainingInstitutionSts" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>              

                <tr>
                    <td colspan="2">उपरोक्त किसी भी प्रश्न का उत्तर यदि "हाँ" में हो तो मामला गिरफ्तार/ नजरबंद/ जुर्माना/ अपराधी/ कारावास/ सजा आदि के होने और/या इस फार्म को भरते समय न्यायालय/विश्वविद्यालय/ शैक्षिक प्राधिकरण/ संस्था में चल रहे मुकदमे से संबन्धित पूर्ण विवरण दें। If the answer to any of the above mentioned questions is "YES" give full particulars of the case/ arrest / detention/ fine / conviction / sentence / punishment etc. & or/ nature of the case pending in the Court / University / Educational authority etc. at the time of filling up this form.
                    </td>
                </tr>
                <tr>
                    <td colspan="2"><asp:TextBox TextMode="MultiLine" ID="txtcasedetails" runat="server" style="border: 1px solid #000;" Placeholder="Case Details" Width="100%" Height="100px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <table border="0" cellspacing="0" cellpadding="0" width="100%" class="simple-tbl">
                            <tbody>
                                <tr>
                                    <td width="317" rowspan="2" valign="top" style="border: 1px solid #000;">13. अपने इलाके के दो जिम्मेदार व्यक्तियों के नाम या ऐसे दो व्यक्तियों के नाम दीजिए जो आपको जानते हों।
                                        <br>
                                        Names of two responsible persons of your locality or two references to whom you are know </td>
                                    <td width="316" valign="top" style="border: 1px solid #000; border-left: none;">1.
                                        <asp:TextBox ID="txtResponsiblePerson1" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtResponsiblePerson1" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtResponsiblePerson1" ValidationGroup="submit"></asp:RequiredFieldValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td width="316" valign="top" style="border: 1px solid #000; border-left: none; border-top: none;">2.
                                        <asp:TextBox ID="txtResponsiblePerson2" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtResponsiblePerson2" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtResponsiblePerson2" ValidationGroup="submit"></asp:RequiredFieldValidator>

                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">मैं एतत द्वारा प्रमाणित करता/करती हूँ कि उपर्युक्त सभी सूचनाएँ मेरे ज्ञान एवं विश्वास के आधार पर सही एवं पूर्ण है। मुझे इस तरह की किसी भी परिस्थिति की जानकारी नहीं है जो सरकार के अधीन रोजगार की मेरी उपयुक्तता से क्षति पहुँचती है। I certify that the foregoing information is correct & complete to the best of my knowledge & belief. I am not aware of any circumstances which might impair my fitness or employment under Government.
                    </td>
                </tr>
                <tr>
                    <td>
                    <table>
                        <tr>
                    <td>
                        <strong>टिप्पणी / Note :-</strong>
                    </td>
                    <td>
                       1. कृपया इसका सत्यापन फॉर्म के ऊपर दी गई 'चेतावनी' को भी देखिए। Please also see the warning at the top of this Attestation Form।/Please also see the warning at the top of attestation form.
                    </td>
                            </tr>
                        <tr>
                    <td>                        
                    </td>
                    <td>
                       2. यथास्थिति "हाँ" या "नहीं" को काट कर प्रत्येक प्रश्न का उत्तरा अलग-अलग दिया जाना चाहिए।/Specific answer to each of the questions should be given by striking  out 'Yes' or 'No' as the case maybe.
                    </td>
                </tr>
                        </table>
                        </td>
                </tr>
                
                <tr>
                    <td colspan="2">
                        <table border="0" cellspacing="0" cellpadding="0" width="100%" style="margin-bottom: 10px;">
                            <tr>
                                <td colspan="3"></td>
                                <td valign="top" align="left">
                                    <img id="img_signature" runat="server" height="80" width="175" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3"></td>
                                <td valign="top" align="left">उम्मीदवार का हस्ताक्षर
                                                                <br />
                                    Signature of candidate</td>
                            </tr>
                            <tr>
                                <td colspan="3"></td>
                                <td valign="top" align="left">दिनांक:Date :
                                                    <strong><label type="" name="" style="border: none;" id="lbldate" runat="server"></label></strong>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="3" width="80%"></td>
                                <td valign="top" align="left">स्थान/Place : 
        <strong><label type="" name="" style="border: none;" id="lblPlace" runat="server"></label></strong>
                                   </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <table>
                            <tr>
                                <td>
                                    <div style="margin: 0% 0% 0% 74%">
                            <asp:Button ID="btn_submit" runat="server" class="button" Text="Preview" OnClick="btn_submit_Click"
                                ValidationGroup="submit" />
                        </div>
                                </td>
                            </tr>
                        </table>                        
                    </td>
                </tr>
            </table>
        </div>
    </div>

    <style>
        .master-pages {
            margin-left: 5%;
        }

        .Attntable tbody tr {
            padding: 10%;
        }

        label {
            padding-left: 5px;
        }

        /*td {
            padding-right: 19px;
        }*/

        table.colored-table.tblstructure tbody tr th {
            padding: 12px 3px 5px 10px;
            text-align: center;
        }

        table.colored-table.tblstructure tbody tr td {
            padding: 12px 3px 5px 10px;
            text-align: left;
        }

        table.simple-tbl tbody tr td {
            padding: 10px 14px 11px 18px;
        }

        textarea {
            resize: none;
        }
    </style>

    <asp:HiddenField ID="hfAttn_Id" runat="server" />
    <asp:HiddenField ID="hfApplicant_Id" runat="server" />
</asp:Content>



