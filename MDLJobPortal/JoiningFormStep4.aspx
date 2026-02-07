<%@ Page Title="Joining Form Step-4 :: Job Portal :: Mazagon Dock Shipbuilders Limited" Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="JoiningFormStep4.aspx.cs" Inherits="MDLJobPortal_JoiningFormStep4" %>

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
            <br />
            <div style="width: 90%">
                <div>
                    <label style="margin-bottom: 10px; font-size: 16px; font-weight: bold;">16  Languages (Tick the radio button)*</label>
                </div>
                <asp:UpdatePanel ID="updatepanel1" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="Gv_LanguageData" runat="server" ShowFooter="true" AutoGenerateColumns="false" Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0"
                            Class="colored-table" Style="border-collapse: collapse;" OnRowDataBound="Gv_LanguageData_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />
                                <asp:TemplateField HeaderText="Sr.No.">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                        <asp:Label ID="lblLanguage_Id" runat="server" Width="90%" Text='<%#Eval("Language_Id") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblApplicantId" runat="server" Width="90%" Text='<%#Eval("ApplicantId") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblJoining_Id" runat="server" Width="90%" Text='<%#Eval("Joining_Id") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Mother tongue">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtLanguage_Name" runat="server" Width="90%" Text='<%#Eval("Language_Name") %>' placeholder="Language Name"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtLanguage_Name" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtLanguage_Name" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="22%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Speak">
                                    <ItemTemplate>
                                        <asp:RadioButtonList ID="rbtnSpeakSts" runat="server" RepeatDirection="Horizontal" CssClass="align-rbtn">
                                            <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                            <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnSpeakSts" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="rbtnSpeakSts" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="17%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Read">
                                    <ItemTemplate>
                                        <asp:RadioButtonList ID="rbtnReadSts" runat="server" RepeatDirection="Horizontal" CssClass="align-rbtn">
                                            <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                            <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnReadSts" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="rbtnReadSts" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="17%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Write">
                                    <ItemTemplate>
                                        <asp:RadioButtonList ID="rbtnWriteSts" runat="server" RepeatDirection="Horizontal" CssClass="align-rbtn">
                                            <asp:ListItem Value="Y" Text="Yes"></asp:ListItem>
                                            <asp:ListItem Value="N" Text="No"></asp:ListItem>
                                        </asp:RadioButtonList>
                                        <asp:RequiredFieldValidator ID="rfvrbtnWriteSts" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="rbtnWriteSts" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="17%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Remove/ Add">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="IbtnRemove_LanguageData" ImageUrl="images/delete.png" runat="server"
                                            ToolTip="remove" CommandArgument='<%#Eval("RowNumber")+ "," + Eval("Language_Id") %>'
                                            OnClick="IbtnRemove_LanguageData_Click" ValidationGroup="langjn" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="12%" />
                                    <FooterStyle HorizontalAlign="Right" />
                                    <FooterTemplate>
                                        <asp:ImageButton ID="ImgAddNew_LanguageData" runat="server" ValidationGroup="langjn" ImageUrl="images/add1.jpg"
                                            CssClass="flRight add" OnClick="ImgAddNew_LanguageData_Click" />
                                    </FooterTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:HiddenField ID="hfLanguageDataRowCount" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
            <br />
            <br />

            <div style="width: 90%">
                <div>
                    <label style="margin-bottom: 10px; font-size: 16px; font-weight: bold;">17  Educational Qualifications *(Including technical/post graduate from matriculation or equivalent onwards)</label>
                </div>
                <asp:UpdatePanel ID="updatepanel2" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="Gv_Educational" runat="server" ShowFooter="true" AutoGenerateColumns="false" Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0"
                            Class="colored-table" Style="border-collapse: collapse;" OnRowDataBound="Gv_Educational_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />
                                <asp:TemplateField HeaderText="Sr.No.">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                        <asp:Label ID="lblEdu_Id" runat="server" Width="90%" Text='<%#Eval("Edu_Id") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblApplicantId" runat="server" Width="90%" Text='<%#Eval("ApplicantId") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblJoining_Id" runat="server" Width="90%" Text='<%#Eval("Joining_Id") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="From Date">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFrom_date" runat="server" Width="90%" Text='<%#Eval("From_date") %>' placeholder="From Date" CssClass="gvdate" MaxLength="50" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>

                                        <asp:RequiredFieldValidator ID="rfvtxtFrom_date" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtFrom_date" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revtxtFrom_date" runat="server" ControlToValidate="txtFrom_date"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                            Display="Dynamic"></asp:RegularExpressionValidator>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="To Date">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtTo_date" runat="server" Width="90%" Text='<%#Eval("To_date") %>' placeholder="To Date" CssClass="gvdate" MaxLength="50" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtTo_date" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtTo_date" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revtxtTo_date" runat="server" ControlToValidate="txtTo_date"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                            Display="Dynamic"></asp:RegularExpressionValidator>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Institution Name">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtInstitution_name" runat="server" Width="90%" Text='<%#Eval("Institution_name") %>' placeholder="Institution Name"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtInstitution_name" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtInstitution_name" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="18%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Exam Passed">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtExam_passed" runat="server" Width="90%" Text='<%#Eval("Exam_passed") %>' placeholder="Exam Passed"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtExam_passed" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtExam_passed" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="18%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Class">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtClass" runat="server" Width="90%" Text='<%#Eval("Class") %>' placeholder="Class"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtClass" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtClass" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Passing Year">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtPassingYear" runat="server" Width="90%" Text='<%#Eval("PassingYear") %>' placeholder="Passing Year"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtPassingYear" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPassingYear" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Remove/ Add">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="IbtnRemove_EducationalData" ImageUrl="images/delete.png" runat="server"
                                            ToolTip="remove" CommandArgument='<%#Eval("RowNumber")+ "," + Eval("Edu_Id") %>'
                                            OnClick="IbtnRemove_EducationalData_Click" ValidationGroup="langjn" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                                    <FooterStyle HorizontalAlign="Right" />
                                    <FooterTemplate>
                                        <asp:ImageButton ID="ImgAddNew_EducationalData" runat="server" ValidationGroup="langjn" ImageUrl="images/add1.jpg"
                                            CssClass="flRight add" OnClick="ImgAddNew_EducationalData_Click" />
                                    </FooterTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:HiddenField ID="hfEducationalDataRowCount" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
            <br />
            <br />
            <div style="width: 90%">
                <div>
                    <label style="margin-bottom: 10px; font-size: 16px; font-weight: bold;">18  Membership of Professional Institutions/ Publications</label>
                </div>
                <asp:UpdatePanel ID="updatepanel4" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="Gv_MembershipInfo" runat="server" ShowFooter="true" AutoGenerateColumns="false" Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0"
                            Class="colored-table" Style="border-collapse: collapse;" OnRowDataBound="Gv_MembershipInfo_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />
                                <asp:TemplateField HeaderText="Sr.No.">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                        <asp:Label ID="lblM_Id" runat="server" Width="90%" Text='<%#Eval("M_Id") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblApplicantId" runat="server" Width="90%" Text='<%#Eval("ApplicantId") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblJoining_Id" runat="server" Width="90%" Text='<%#Eval("Joining_Id") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Institution">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMInstitution" runat="server" Width="90%" Text='<%#Eval("MInstitution") %>' placeholder="Institution" MaxLength="500" autocomplete="off"></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="21%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Class">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMClass" runat="server" Width="90%" Text='<%#Eval("MClass") %>' placeholder="Class" MaxLength="100" autocomplete="off"></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Year Passed">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMPassedYear" runat="server" Width="90%" Text='<%#Eval("MPassedYear") %>' placeholder="Year Passed" MaxLength="100" autocomplete="off"></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Title">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMTitle" runat="server" Width="90%" Text='<%#Eval("MTitle") %>' placeholder="Title" MaxLength="100" autocomplete="off"></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="17%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Name of Periodical Or <br />Publisher and Year">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtMPeriodicalName" runat="server" Width="90%" Text='<%#Eval("MPeriodicalName") %>' placeholder="Name of Periodical"></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="21%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Remove/ Add">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="IbtnRemove_MembershipInfo" ImageUrl="images/delete.png" runat="server"
                                            ToolTip="remove" CommandArgument='<%#Eval("RowNumber")+ "," + Eval("M_Id") %>'
                                            OnClick="IbtnRemove_MembershipInfo_Click"/>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                                    <FooterStyle HorizontalAlign="Right" />
                                    <FooterTemplate>
                                        <asp:ImageButton ID="ImgAddNew_MembershipInfo" runat="server" ImageUrl="images/add1.jpg"
                                            CssClass="flRight add" OnClick="ImgAddNew_MembershipInfo_Click" />
                                    </FooterTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:HiddenField ID="hfMembershipInfoDataRowCount" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>

                <div>


                    <%--   <table cellspacing="0" cellpadding="10" rules="all" border="1" class="colored-table" style="border-color: #CCCCCC; width: 100%; border-collapse: collapse; border-collapse: collapse;">
                        <tbody>
                            <tr>
                                <th width="13%" colspan="2" align="center" style="border: 1px solid #000;">Institution</th>
                                <th width="12%" align="center" style="border: 1px solid #000;">Class</th>
                                <th width="13%" align="center" style="border: 1px solid #000;">Year    Passed</th>
                                <th width="15%" align="center" style="border: 1px solid #000;">Title</th>
                                <th width="44%" align="center" style="border: 1px solid #000;">Name of    Periodical Or Publisher and Year</th>
                            </tr>
                            <tr>
                                <td width="13%" colspan="2" align="center" style="border: 1px solid #000;">
                                    <asp:TextBox ID="txtMInstitution" runat="server"></asp:TextBox></td>
                                <td width="12%" align="center" style="border: 1px solid #000;">
                                    <asp:TextBox ID="txtMClass" runat="server"></asp:TextBox></td>
                                <td width="13%" align="center" style="border: 1px solid #000;">
                                    <asp:TextBox ID="txtMPassedYear" runat="server"></asp:TextBox></td>
                                <td width="15%" align="center" style="border: 1px solid #000;">
                                    <asp:TextBox ID="txtMTitle" runat="server"></asp:TextBox></td>
                                <td width="44%" align="center" style="border: 1px solid #000;">
                                    <asp:TextBox ID="txtMPeriodicalName" runat="server" Width="300px"></asp:TextBox></td>
                            </tr>
                        </tbody>
                    </table>--%>
                </div>
            </div>
            <br />
            <br />

            <div style="width: 90%">
                <div>
                    <label style="margin-bottom: 10px; font-size: 16px; font-weight: bold;">19  Short Term Courses Attended</label>
                </div>
                    <asp:UpdatePanel ID="updatepanel5" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="Gv_ShortTermCourse" runat="server" ShowFooter="true" AutoGenerateColumns="false" Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0"
                            Class="colored-table" Style="border-collapse: collapse;" OnRowDataBound="Gv_ShortTermCourse_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />
                                <asp:TemplateField HeaderText="Sr.No.">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                        <asp:Label ID="lblSc_Id" runat="server" Width="90%" Text='<%#Eval("Sc_Id") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblApplicantId" runat="server" Width="90%" Text='<%#Eval("ApplicantId") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblJoining_Id" runat="server" Width="90%" Text='<%#Eval("Joining_Id") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Course Name">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtSCouseName" runat="server" Width="90%" Text='<%#Eval("SCouseName") %>' placeholder="Course Name" MaxLength="500" autocomplete="off"></asp:TextBox>
                                            
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="41%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="From Date">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtSFromDate" runat="server" Width="90%" Text='<%#Eval("SFromDate") %>' placeholder="From" MaxLength="50" CssClass="gvdate" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                                              <asp:RegularExpressionValidator ID="revtxtSFromDate" runat="server" ControlToValidate="txtSFromDate"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                            Display="Dynamic"></asp:RegularExpressionValidator>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="24%" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="To Date">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtSTodate" runat="server" Width="90%" Text='<%#Eval("STodate") %>' placeholder="To Date" MaxLength="50" CssClass="gvdate" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                                          <asp:RegularExpressionValidator ID="revtxtSTodate" runat="server" ControlToValidate="txtSTodate"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                            Display="Dynamic"></asp:RegularExpressionValidator>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="24%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Remove/ Add">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="IbtnRemove_ShortTermCourse" ImageUrl="images/delete.png" runat="server"
                                            ToolTip="remove" CommandArgument='<%#Eval("RowNumber")+ "," + Eval("Sc_Id") %>'
                                            OnClick="IbtnRemove_ShortTermCourse_Click"/>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                                    <FooterStyle HorizontalAlign="Right" />
                                    <FooterTemplate>
                                        <asp:ImageButton ID="ImgAddNew_ShortTermCourse" runat="server" ImageUrl="images/add1.jpg"
                                            CssClass="flRight add" OnClick="ImgAddNew_ShortTermCourse_Click" />
                                    </FooterTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:HiddenField ID="hfShortTermCourseDataRowCount" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
               <%-- <div>
                    <table cellspacing="0" cellpadding="10" rules="all" border="1" class="colored-table" style="border-color: #CCCCCC; width: 100%; border-collapse: collapse; border-collapse: collapse;">
                        <tbody>
                            <tr>
                                <th width="60%" colspan="2" align="center" style="border: 1px solid #000;">Course Name</th>
                                <th width="19%" align="center" style="border: 1px solid #000;">From</th>
                                <th width="19%" align="center" style="border: 1px solid #000;">To</th>
                            </tr>
                            <tr>
                                <td width="60%" colspan="2" align="left" style="border: 1px solid #000;">
                                    <asp:TextBox ID="txtSCouseName" runat="server" Width="600"></asp:TextBox></td>
                                <td width="19%" align="center" style="border: 1px solid #000;">
                                    <asp:TextBox ID="txtSFromDate" runat="server" CssClass="gvdate" MaxLength="50" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revtxtSFromDate" runat="server" ControlToValidate="txtSFromDate"
                                        ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                        Display="Dynamic"></asp:RegularExpressionValidator>
                                </td>

                                <td width="19%" align="center" style="border: 1px solid #000;">
                                    <asp:TextBox ID="txtSTodate" runat="server" CssClass="gvdate" MaxLength="50" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="revtxtSTodate" runat="server" ControlToValidate="txtSTodate"
                                        ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                        Display="Dynamic"></asp:RegularExpressionValidator>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                </div>--%>
            </div>
            <br />
            <br />
            <div style="width: 90%">
                <div>
                    <label style="margin-bottom: 10px; font-size: 16px; font-weight: bold;">20  Sports/ Co-Curricular Activities</label>
                </div>

                 <asp:UpdatePanel ID="updatepanel6" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="Gv_SportsActivities" runat="server" ShowFooter="true" AutoGenerateColumns="false" Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0"
                            Class="colored-table" Style="border-collapse: collapse;" OnRowDataBound="Gv_SportsActivities_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />
                                <asp:TemplateField HeaderText="Sr.No.">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                        <asp:Label ID="lblSp_Id" runat="server" Width="90%" Text='<%#Eval("Sp_Id") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblApplicantId" runat="server" Width="90%" Text='<%#Eval("ApplicantId") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblJoining_Id" runat="server" Width="90%" Text='<%#Eval("Joining_Id") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Sports/ Co-Curricular Activities">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtSpSportName" runat="server" Width="90%" Text='<%#Eval("SpSportName") %>' placeholder="Sports/ Co-Curricular Activities" MaxLength="500" autocomplete="off"></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="32%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Level at which represented. (e.g. University, State, National etc.)">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtSpRepresentedLevel" runat="server" Width="90%" Text='<%#Eval("SpRepresentedLevel") %>' placeholder="Level at which represented" MaxLength="100" autocomplete="off"></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="32%" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Month & Year when represented">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtSpRepresntedDate" runat="server" Width="90%" Text='<%#Eval("SpRepresntedDate") %>' placeholder="Month & Year when represented" MaxLength="100" autocomplete="off"></asp:TextBox>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="25%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Remove/ Add">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="IbtnRemove_SportsActivities" ImageUrl="images/delete.png" runat="server"
                                            ToolTip="remove" CommandArgument='<%#Eval("RowNumber")+ "," + Eval("Sp_Id") %>'
                                            OnClick="IbtnRemove_SportsActivities_Click"/>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                                    <FooterStyle HorizontalAlign="Right" />
                                    <FooterTemplate>
                                        <asp:ImageButton ID="ImgAddNew_SportsActivities" runat="server" ImageUrl="images/add1.jpg"
                                            CssClass="flRight add" OnClick="ImgAddNew_SportsActivities_Click" />
                                    </FooterTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:HiddenField ID="hfSportsActivitiesRowCount" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
              <%--  <div>
                    <table cellspacing="0" cellpadding="10" rules="all" border="1" class="colored-table" style="border-color: #CCCCCC; width: 100%; border-collapse: collapse; border-collapse: collapse;">
                        <tbody>
                            <tr>
                                <th width="60%" colspan="2" align="center" style="border: 1px solid #000;">Sports/ Co-Curricular Activities</th>
                                <th width="19%" align="center" style="border: 1px solid #000;">Level at which represented. (e.g. University, State, National etc.)</th>
                                <th width="19%" align="center" style="border: 1px solid #000;">Month &amp; Year when represented</th>
                            </tr>
                            <tr>
                                <td width="60%" colspan="2" align="left" style="border: 1px solid #000;">
                                    <asp:TextBox ID="txtSpSportName" runat="server" Width="600px"></asp:TextBox></td>
                                <td width="19%" align="center" style="border: 1px solid #000;">
                                    <asp:TextBox ID="txtSpRepresentedLevel" runat="server"></asp:TextBox></td>
                                <td width="19%" align="center" style="border: 1px solid #000;">
                                    <asp:TextBox ID="txtSpRepresntedDate" runat="server"></asp:TextBox></td>
                            </tr>
                        </tbody>
                    </table>
                </div>--%>
            </div>
            <br />
            <br />

            <div style="width: 90%">
                <div>
                    <label style="margin-bottom: 10px; font-size: 16px; font-weight: bold;">21  Previous Work Experience* (In chronological order, starting with last employment)</label>
                </div>
                <asp:UpdatePanel ID="updatepanel3" runat="server">
                    <ContentTemplate>
                        <asp:GridView ID="Gv_PreviousWorkExperience" runat="server" ShowFooter="true" AutoGenerateColumns="false" Width="100%" border="1" BorderColor="#CCCCCC" CellPadding="10" CellSpacing="0"
                            Class="colored-table" Style="border-collapse: collapse;" OnRowDataBound="Gv_PreviousWorkExperience_RowDataBound">
                            <Columns>
                                <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />
                                <asp:TemplateField HeaderText="Sr.No.">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                        <asp:Label ID="lblPweId" runat="server" Width="90%" Text='<%#Eval("PweId") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblApplicantId" runat="server" Width="90%" Text='<%#Eval("ApplicantId") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lblJoining_Id" runat="server" Width="90%" Text='<%#Eval("Joining_Id") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="From Date">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFrom_date" runat="server" Width="90%" Text='<%#Eval("From_date") %>' placeholder="From Date" CssClass="gvdate" MaxLength="50" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>

                                        <asp:RequiredFieldValidator ID="rfvtxtFrom_date" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtFrom_date" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revtxtFrom_date" runat="server" ControlToValidate="txtFrom_date"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                            Display="Dynamic"></asp:RegularExpressionValidator>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="To Date">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtTo_date" runat="server" Width="90%" Text='<%#Eval("To_date") %>' placeholder="To Date" CssClass="gvdate" MaxLength="50" autocomplete="off" onkeyup="validCal(this)"></asp:TextBox>

                                        <asp:RequiredFieldValidator ID="rfvtxtTo_date" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtTo_date" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revtxtTo_date" runat="server" ControlToValidate="txtTo_date"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$" ValidationGroup="NEXT"
                                            Display="Dynamic"></asp:RegularExpressionValidator>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Organization Name">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtOrganization_name" runat="server" Width="90%" Text='<%#Eval("Organization_name") %>' placeholder="Organization Name"></asp:TextBox>

                                        <asp:RequiredFieldValidator ID="rfvtxtOrganization_name" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtOrganization_name" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="18%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Pvt./Govt./PSU">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtPvtGovtPsu" runat="server" Width="90%" Text='<%#Eval("PvtGovtPsu") %>' placeholder="Exam Passed"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtPvtGovtPsu" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtPvtGovtPsu" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="18%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Last Designation">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtLastDesignation" runat="server" Width="90%" Text='<%#Eval("LastDesignation") %>' placeholder="Last Designation"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtLastDesignation" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtLastDesignation" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Last Net Monthly Salary ( &#8377; ) p.m.">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtLastNMSalary" runat="server" Width="90%" Text='<%#Eval("LastNMSalary") %>' placeholder="Last Net Monthly Salary"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtLastNMSalary" runat="server" ErrorMessage="This Field is Mandatory" ControlToValidate="txtLastNMSalary" ValidationGroup="NEXT">*</asp:RequiredFieldValidator>

                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Remove/ Add">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="IbtnRemove_PreviousWorkExperienceData" ImageUrl="images/delete.png" runat="server"
                                            ToolTip="remove" CommandArgument='<%#Eval("RowNumber")+ "," + Eval("PweId") %>'
                                            OnClick="IbtnRemove_PreviousWorkExperienceData_Click" ValidationGroup="langjn" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="8%" />
                                    <FooterStyle HorizontalAlign="Right" />
                                    <FooterTemplate>
                                        <asp:ImageButton ID="ImgAddNew_PreviousWorkExperienceData" runat="server" ValidationGroup="langjn" ImageUrl="images/add1.jpg"
                                            CssClass="flRight add" OnClick="ImgAddNew_PreviousWorkExperienceData_Click" />
                                    </FooterTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:HiddenField ID="hfPreviousWorkExperienceDataRowCount" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
            <br />
            <br />
            <div>
                <span style="margin-left: 38%;">
                    <asp:Button ID="btnPrevious" runat="server" OnClick="btnPrevious_Click" Text="Previous" CssClass="button1" ValidationGroup="PREV" />
                    <asp:Button ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" Text="Next" CssClass="button1" ValidationGroup="NEXT" />
                </span>
            </div>
        </div>
    </div>
    <asp:HiddenField ID="hfApplicant_Id" runat="server" />

    <style>
        .colored-table tr:nth-child(odd) td {
            background: #FFFFFF;
        }

        .align-rbtn tbody tr td label {
            margin: 0px 4px;
        }
    </style>
</asp:Content>
 
