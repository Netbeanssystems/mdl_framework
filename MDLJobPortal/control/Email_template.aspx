<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master" ValidateRequest="true" CodeFile="Email_template.aspx.cs" Inherits="Email_template" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <script language="javascript" type="text/javascript">
        function SelectAllCheckboxes(spanChk) {
            var oItem = spanChk.children;
            var theBox = (spanChk.type == "checkbox") ? spanChk : spanChk.children.item[0];
            xState = theBox.checked;
            elm = theBox.form.elements;

            for (i = 0; i < elm.length; i++)
                if (elm[i].type == "checkbox" &&
              elm[i].id != theBox.id) {
                    if (elm[i].checked != xState)
                        elm[i].click();
                }
        }
    </script>
    <div class="templatediscription">
    <div class="title-grid">ईमेल टेम्पलेट / Email Template</div>
        <div class="dataForm">
            
           
            <div align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                <br />
                <div class="notification msgerror" runat="server" id="divError" visible="false">
                </div>
            </div>
            <div class="formRow " style="display: none">
                <label class="formLabel" for="normal">
                    Year
                </label>
                <asp:DropDownList ID="ddl_degree" runat="server" data-placeholder="Select" TabIndex="2"
                    CssClass="select normalText">
                    <asp:ListItem Text="Select" />
                </asp:DropDownList>
            </div>
            <div class="formRow " style="display: none">
                <label class="formLabel" for="normal">
                    <span class="star">*</span>Post Jobs
                </label>
                <asp:DropDownList ID="DropDownList1" runat="server" data-placeholder="Select" TabIndex="2"
                    CssClass="select normalText">
                    <asp:ListItem Text="Select" />
                </asp:DropDownList>
            </div>

            <div class="formRow formRowFull">
                <label class="formLabel" for="normal">
                    टेम्पलेट का चयन करे / Select Template
                </label>
                <asp:DropDownList ID="ddlTemplate" runat="server" CssClass="select normalText " Width="200">
                </asp:DropDownList>
                <asp:RequiredFieldValidator ID="rfv1" runat="server" ControlToValidate="ddlTemplate"
                    ForeColor="Red" ErrorMessage="Select Template">*</asp:RequiredFieldValidator>
                <asp:Button ID="btn_Show" runat="server" class="button" Text="दिखाए / Show" OnClick="btn_Show_Click" />
                <asp:ValidationSummary ID="vs1" runat="server" ShowMessageBox="true" ShowSummary="false" />
            </div>
            <div runat="server" visible="false" id="divData">
                <div class="formRow formRowFull">
                    <label class="formLabel" for="normal">
                        विषय / Subject
                    </label>
                    <asp:TextBox ID="txt_Subject" runat="server" CssClass="input normalText" Width="250"></asp:TextBox>
                </div>
                <div class="formRow formRowFull">
                    <label class="formLabel" for="normal">
                        लिंक भेजें /Send link
                    </label>
                    <asp:CheckBox ID="chkyesno" runat="server"></asp:CheckBox>
                </div>
                <div class="formRow formRowFull">
                    <label class="formLabel" for="normal">
                        डिफ़ॉल्ट टेम्पलेट के रूप में सेट करें / Set as default template
                    </label>
                    <asp:RadioButtonList ID="rbldefault" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                        <asp:ListItem Value="N" Selected="True">No</asp:ListItem>
                    </asp:RadioButtonList>
                </div>
                <div class="formRow formRowFull">
                    <label class="formLabel thespotsa" for="normal">
                        संपादक में कीवर्ड का उपयोग करें / Use Keywords in editor<br />
                    </label>
                    <table>
                        <tr>
                            <td>Advertisement No:</td>
                            <td><strong>@ADVERTISEMENTNO@</strong></td>
                            <td>Registration Number:</td>
                            <td><strong>@REGINOCOMESHERE@</strong></td>
                            <td>Candidate Name:</td>
                            <td><strong>@USERNAMECOMESHERE@</strong></td>
                        </tr>
                        <tr>
                            <td>Job Post Name:</td>
                            <td><strong>@JOBTITLE@</strong></td>
                            <td>Job Post Name (हिन्दी) :</td>
                            <td><strong>@JOBTITLE_HINDI@</strong></td>
                            <td>Candidate Address:</td>
                            <td><strong>@CANDIDATEADDRESS@</strong></td>
                        </tr>
                        <tr>
                            <td>Venuewt</td>
                            <td><strong>@VENUEWT@</strong></td>
                            <td>Datewt:</td>
                            <td><strong>@DATEWT@</strong></td>
                            <td>Reporting Timewt:</td>
                            <td><strong>@REPORTING_TIMEWT@</strong></td>
                        </tr>
                        <tr>
                            <td>Wt Marks:</td>
                            <td><strong>@WTMARKS@</strong></td>
                            <td>VenuePI</td>
                            <td><strong>@VENUEPI@</strong></td>
                            <td>DatePI</td>
                            <td><strong>@DATEPI@</strong></td>
                        </tr>
                        <tr>
                            <td>Reporting TimePI:</td>
                            <td><strong>@REPORTING_TIMEPI@</strong></td>
                            <td>PI MARKS:</td>
                            <td><strong>@PIMARKS@</strong></td>
                            <td>Today date:</td>
                            <td><strong>@TODAYDATE@</strong></td>
                        </tr>
                        <tr>

                            <td>Roll No:</td>
                            <td><strong>@ROLLNO@</strong></td>
                            <td>Login ID:</td>
                            <td><strong>@LOGINID@</strong></td>
                            <td>Password:</td>
                            <td><strong>@PASSWORD@</strong></td>
                        </tr>

                        <tr>
                            <td>Categary:</td>
                            <td><strong>@CATEGARY@</strong></td>
                            <td>Date Of Birth :</td>
                            <td><strong>@DATEOFBIRTH@</strong></td>
                            <td>Degree</td>
                            <td><strong>@DEGREE@</strong></td>
                        </tr>
                        <tr>
                            <td>Institute</td>
                            <td><strong>@INSTITUTE@</strong></td>
                            <td>Year of Passing</td>
                            <td><strong>@YEAROFPASSING@</strong></td>
                            <td>Company Name</td>
                            <td><strong>@COMPANYNAME@</strong></td>
                        </tr>
                        <tr>
                            <td>Designation</td>
                            <td><strong>@DESIGNATION@</strong></td>
                            <td>From</td>
                            <td><strong>@FROM@</strong></td>
                            <td>To</td>
                            <td><strong>@TO@</strong></td>
                        </tr>
                        <tr>
                            <td>Job Profile</td>
                            <td><strong>@JOBPROFILE@</strong></td>
                            <td>Candidate Confirm:</td>
                            <td><strong>@LINKCOMESHERE@</strong></td>
                        </tr>
                    </table>
                </div>
                <br />
                <br />
                <div class="formRow formRowFull">
                    <label class="formLabel" for="normal">
                        ईमेल बॉडी / Email Body
                    </label>
                </div>
                <div class="ritchtxtbx">
                    <FCKeditorV2:FCKeditor ID="txt_EmailTemplate" runat="server" Height="600px" Width="75%"  BasePath="~/control/fckeditor/" ></FCKeditorV2:FCKeditor>
                </div>
                <div class="formRow formRowFull">
                    <div align="center">
                        <asp:Button ID="btn_SendMail" runat="server" class="button" Text="सेव टेम्पलेट / Save Template"
                            OnClick="btn_SendMail_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

