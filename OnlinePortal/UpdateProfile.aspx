<%@ Page Title="Edit Profile : Online Portal for Retired Employees" Language="C#" ValidateRequest="false" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="UpdateProfile.aspx.cs" Inherits="OnlinePortal_UpdateProfile" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        //Disable right click script III- 
        //For full source code, visit http://www.dynamicdrive.com
        var message = "";
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if
            (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers) { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>
    <script type="text/javascript">
        function ValidateInput(obj) {
            if (obj.value != "") {
                obj.value = obj.value.toUpperCase();
            }
        }

        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }

        //--
        document.onkeypress = function (event) {
            event = (event || window.event);
            if (event.keyCode == 123) {
                return false;
            }
        }
        document.onmousedown = function (event) {
            event = (event || window.event);
            if (event.keyCode == 123) {
                return false;
            }
        }
        document.onkeydown = function (event) {
            event = (event || window.event);
            if (event.keyCode == 123) {
                return false;
            }
        }
        //--
    </script>
    
    <cc1:ToolkitScriptManager ID="scriptmanager1" runat="server"></cc1:ToolkitScriptManager>
     <br />
    <br />
    <asp:UpdatePanel ID="updatepanel1" runat="server" UpdateMode="Conditional">
    <ContentTemplate>
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">Edit Profile</div>
            <div class="content-grid accordian-wrapper master-pages">
                <div id="ShowMsg" runat="server" style="color: green; font-size: medium; font-weight: bold; margin-bottom: 10px" visible="false"></div>
                <div class="formholder keepmeleft fullwidthwrap" id="RegForm" runat="server"><div>
                <strong>Note:  </strong>
                <label style="font-weight: 100">Clear the browser history, in case you are not able to enter the text.</label>
               
                <br />
                 <p class="p-3"> <span class="text-danger">*</span>denotes mandatory fields</p>
                  <br />
            </div>
                    <ul>
                        <li runat="server" visible="false">
                            <label>Category <span class="star">*</span></label>
                            <asp:DropDownList ID="ddl_category" runat="server">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="Y">Executive</asp:ListItem>
                                <asp:ListItem Value="N">Non Executive</asp:ListItem>
                            </asp:DropDownList>
                        </li>
                       <li>
                            <label>Employee ID</label>
                            <asp:Label ID="txtEmployeeID" runat="server" MaxLength="20" CssClass="txtWidth"></asp:Label>
                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="<br/>Enter Employee ID" ControlToValidate="txtEmployeeID" Display="Dynamic"></asp:RequiredFieldValidator>--%>

                        </li>
                        <li>
                            <label>Salutation </label>
                            <asp:DropDownList ID="ddl_salutation" runat="server">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                                <asp:ListItem Value="Ms.">Ms.</asp:ListItem>
                                <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
                                <asp:ListItem Value="Prof.">Prof.</asp:ListItem>
                                <asp:ListItem Value="Doc">Doc.</asp:ListItem>
                            </asp:DropDownList>
                            <br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="ddl_salutation" InitialValue="0" runat="server" ErrorMessage="Please select Salutation" Display="Dynamic"></asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <label>First Name </label>
                            <asp:TextBox ID="txt_first_name" runat="server" ReadOnly="true" MaxLength="20" CssClass="txtWidth" onkeyup="ValidateInput(this);"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter First Name" ControlToValidate="txt_first_name" Display="Dynamic"></asp:RequiredFieldValidator>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                TargetControlID="txt_first_name" />
                        </li>
                        <li>
                            <label>Middle Name</label>
                            <asp:TextBox ID="txt_middle_name" runat="server" ReadOnly="true" MaxLength="20" onkeyup="ValidateInput(this);" CssClass="txtWidth"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                TargetControlID="txt_middle_name" />
                        </li>
                        <li>
                            <label>Last Name</label>
                            <asp:TextBox ID="txt_last_name" runat="server" ReadOnly="true" MaxLength="20" onkeyup="ValidateInput(this);" CssClass="txtWidth"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Enter Last Name" ControlToValidate="txt_last_name" Display="Dynamic"></asp:RequiredFieldValidator>

                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                TargetControlID="txt_last_name" />
                        </li>
                        <li>
                            <label>Permanent Address</label>
                            <asp:TextBox ID="txtPAddress" runat="server" MaxLength="500" CssClass="txtWidth"></asp:TextBox><br />
                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="<br/>Enter Permanent Address" ControlToValidate="txtPAddress" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                        </li>
                        <li>
                            <label>Correspondence Address</label>
                            <asp:TextBox ID="txtCAddress" runat="server" MaxLength="500" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Landline No.</label>
                            <asp:TextBox ID="txtLandlineNo" runat="server" MaxLength="15" CssClass="txtWidth"></asp:TextBox>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers, Custom"
                                ValidChars="-+ " TargetControlID="txtLandlineNo" />
                        </li>
                        <li>
                            <label>मोबाईल सं / Mobile No <span class="star">*</span></label>
                            <asp:TextBox ID="txt_mobile_no" runat="server" MaxLength="10" CssClass="txtWidth"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Enter Mobile No" ControlToValidate="txt_mobile_no" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_mobile_no" ErrorMessage="Enter valid Mobile Number"
                                ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Numbers"
                                TargetControlID="txt_mobile_no" />
                        </li>
                        <li>
                            <label>Alternate Mobile No</label>
                            <asp:TextBox ID="txt_alternate_mobile_no" runat="server" MaxLength="10" CssClass="txtWidth"></asp:TextBox><br />
                            <asp:RegularExpressionValidator ID="revtxt_alternate_mobile_no" runat="server" ControlToValidate="txt_alternate_mobile_no" ErrorMessage="Enter valid Mobile Number"
                                ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers"
                                TargetControlID="txt_alternate_mobile_no" />
                        </li>
                        <li>
                            <label>मुख्य ईमेल / Primary Email <span class="star">*</span></label>
                            <asp:TextBox ID="txt_primary_email" runat="server" MaxLength="64" CssClass="txtWidth"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidatoremail" runat="server" ErrorMessage="Enter Primary Email" ControlToValidate="txt_primary_email" Display="Dynamic"></asp:RequiredFieldValidator>
                            <%--   <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_primary_email" ErrorMessage="<br/>Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>--%>
                            <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_primary_email" ErrorMessage="<br/>Please Enter Valid Email Id eg. abc@mazdock.com" ValidationExpression="^\w+([-+.']\w+)*@mazdock.com" Display="Dynamic"></asp:RegularExpressionValidator>--%>
                             <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="txt_primary_email" ErrorMessage="<br/>Please Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>

                        </li>
                        <li>
                            <label>वैकल्पिक ईमेल / Altr. Email</label>
                            <asp:TextBox ID="txt_alternate_email"  MaxLength="64" runat="server" CssClass="txtWidth"></asp:TextBox><br />
                            <%--   <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="txt_alternate_email" ErrorMessage="<br/>Please Enter Valid Email Id eg. abc@mazagondock.in"  ValidationExpression="^\w+([-+.']\w+)*@mazagondock.in$" Display="Dynamic"></asp:RegularExpressionValidator>--%>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ControlToValidate="txt_alternate_email" ErrorMessage="<br/>Please Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                            <div id="msg_alt_email" runat="server"></div>
                        </li>

                        <li>
                            <label>जन्मतिथि / Date of Birth </label>
                            <asp:TextBox ID="txt_date_of_birth" runat="server" ReadOnly="true" CssClass="txtWidth"></asp:TextBox>
                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="<br/>Enter Date of Birth" ControlToValidate="txt_date_of_birth" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txt_date_of_birth"
                                ErrorMessage="<br/>Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                Display="Dynamic"></asp:RegularExpressionValidator>
                        </li>

                        <li>
                            <label>लिंग / Gender <span class="star">*</span></label>
                            <asp:DropDownList ID="ddl_gender" runat="server" CssClass="ddlWidth">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="Male">Male</asp:ListItem>
                                <asp:ListItem Value="Female">Female</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_gender" ControlToValidate="ddl_gender" InitialValue="0" runat="server" ErrorMessage="<br/>Please select Gender"></asp:RequiredFieldValidator>
                        </li>


                        <li>
                            <label>Date of Retirement</label>
                            <asp:Label ID="txtDateOfRetirement" runat="server" onkeyup="validCal(this)" CssClass="txtWidth"></asp:Label>
                            <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="<br/>Enter Date of Retirement" ControlToValidate="txtDateOfRetirement" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txtDateOfRetirement"
                                ErrorMessage="<br/>Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                Display="Dynamic"></asp:RegularExpressionValidator>--%>
                        </li>

                        <li id="li_Designation" runat="server">
                            <label>Retired As (Designation)</label>
                            <asp:Label ID="txtDesignation" runat="server" ReadOnly="true" MaxLength="20" CssClass="txtWidth"></asp:Label>
                            <asp:Label ID="lbl_NO_Designation" runat="server" MaxLength="20" CssClass="txtWidth" Visible="false" >NA</asp:Label>
                          <%--  <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="<br/>Enter Designation" ControlToValidate="txtDesignation" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                        </li>

                        <li class="ulfw">
                            <label>Employee Bank Details:</label>                            
                        </li>
                         <li>
                            <label>Employee Bank Name</label>
                            <asp:TextBox ID="txtEmpBankName" onkeypress="validateKeypressAlpha();" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Employee Bank Address</label>
                            <asp:TextBox ID="txtEmpBankAddress" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Employee IFSC Code</label>
                            <asp:TextBox ID="txtEmpIFSCCode" runat="server" MaxLength="11" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Employee MICR Code</label>
                            <asp:TextBox ID="txtEmpMICRCode" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Employee A/c Number</label>
                            <asp:TextBox ID="txtEmpAccountNumber" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>

                        <li>
                            <label>Spouse Name</label>
                            <asp:TextBox ID="txtFamillyMembers" runat="server" onkeypress="validateKeypressAlpha();" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Spouse Mobile Number</label>
                            <asp:TextBox ID="txtSpouseMobile" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtSpouseMobile" ErrorMessage="Enter valid Mobile Number"
                                ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers"
                                TargetControlID="txtSpouseMobile" />
                        </li>
                        <li>
                            <label>Spouse Email ID</label>
                            <asp:TextBox ID="txtSpouseEmailId" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator7" runat="server" ControlToValidate="txtSpouseEmailId" ErrorMessage="<br/>Please Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                        </li>
                        <li class="ulfw">                            
                            <label>Spouse Bank details</label>                           
                        </li>
                        <li>
                            <label>Spouse Bank Name</label>
                            <asp:TextBox ID="txtSpouseBankName" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Spouse Bank Address</label>
                            <asp:TextBox ID="txtSpouseBankAddress" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Spouse IFSC Code</label>
                            <asp:TextBox ID="txtSpouseIFSC" runat="server" MaxLength="11" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Spouse MICR Code</label>
                            <asp:TextBox ID="txtSpouseMICR" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Spouse A/c Number</label>
                            <asp:TextBox ID="txtSpouseAccountNumber" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li>
                            <label>Physically/Mentally Challenged Child Name</label>
                            <asp:TextBox ID="txtphysicallyMentallyChallengedChildName" runat="server" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                        </li>
                        <li runat="server" visible="false">
                            <label>Pension ID</label>
                            <asp:Label ID="txtPensionID" runat="server" MaxLength="20" CssClass="txtWidth"></asp:Label>
                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="<br/>Enter Pension ID" ControlToValidate="txtPensionID" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                        </li>

                        <li  runat="server" visible="false">
                            <label>Corpus Amount</label>
                            <asp:Label ID="txtCorpusAmount" runat="server" MaxLength="20" CssClass="txtWidth"></asp:Label>
                            <%--<cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterType="Numbers"
                                TargetControlID="txtCorpusAmount" />--%>
                        </li>
                        <li  runat="server" visible="false">
                            <label>Annuity Amount</label>
                            <asp:Label ID="txtAnnuityAmount" runat="server" MaxLength="20" CssClass="txtWidth"></asp:Label>
                            <%--<cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterType="Numbers"
                                TargetControlID="txtAnnuityAmount" />--%>
                        </li>
                        <li runat="server" visible="false">
                            <label>Current Rate of Interest</label>
                            <asp:Label ID="txtCurrentRateOfInterest" runat="server" MaxLength="20" CssClass="txtWidth"></asp:Label>
                            <%-- <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" FilterType="Numbers"
                                TargetControlID="txtCurrentRateOfInterest" />--%>
                        </li>
                        <li class="rediobtnclass">
                    <label>Self Expire</label>
                    <asp:RadioButtonList ID="rbtn_Self_Expire" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="rbtn_Self_Expire_SelectedIndexChanged" AutoPostBack="true">
                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                        <asp:ListItem Value="N">No</asp:ListItem>
                    </asp:RadioButtonList>
                   <%-- <asp:RequiredFieldValidator ID="rfvrbtn_Self_Expire" runat="server" ControlToValidate="rbtn_Self_Expire"
                        Display="Dynamic" ErrorMessage="Select Self Expire"></asp:RequiredFieldValidator>--%>
                </li>

                 <li class="rediobtnclass">
                    <label>Spouse Expire  </label>
                     <div class="radio1">
                    <asp:RadioButtonList ID="rbtn_Spouse_Expire" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="rbtn_Spouse_Expire_SelectedIndexChanged" AutoPostBack="true">
                        <asp:ListItem Value="Y">Yes</asp:ListItem>
                        <asp:ListItem Value="N" >No</asp:ListItem>
                    </asp:RadioButtonList>
                         </div>                 
                </li>
                <li>
                    <label>Date Of Surrender(Self)<span class="star" id="span1" runat="server" visible="false">*</span></label>
                    <asp:TextBox ID="txtDateOfSurrenderSelf" runat="server" autocomplete="off" onkeyup="validCal(this)" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_DateOfSurrenderSelf" runat="server" ControlToValidate="txtDateOfSurrenderSelf" Enabled="false" ErrorMessage="Enter Self Surrender Date"></asp:RequiredFieldValidator>
                </li>
                <li>
                    <label>Date Of Surrender(Spouse)<span class="star" id="span2" runat="server" visible="false">*</span></label>
                    <asp:TextBox ID="txtDateOfSurrenderSpouse" runat="server" autocomplete="off" onkeyup="validCal(this)" MaxLength="100" CssClass="txtWidth"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfv_DateOfSurrenderSpouse" runat="server" ControlToValidate="txtDateOfSurrenderSpouse" Enabled="false" ErrorMessage="Enter Enter Spouse Surrender Date"></asp:RequiredFieldValidator>

                </li>
                        

                        <li runat="server" visible="false">
                            <label>list of hospitals </label>
                            <a href="a_PRMS">Click here to view link</a>
                        </li>


                        <li style="display: none;">
                            <div class="tablewrap">
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>
                                        <div>
                                            <asp:Label ID="lblContractsDocuments" runat="server"></asp:Label>
                                        </div>
                                        <asp:GridView ID="GVCOntractDocuments" runat="server" AutoGenerateColumns="false" Visible="false" class="classic-table"
                                            OnRowDataBound="GVCOntractDocuments_RowDataBound">
                                            <Columns>
                                                <asp:TemplateField HeaderText="Title">
                                                    <ItemTemplate>
                                                        <asp:Label ID="txtDocumentTitle" Text='<%#Eval("Document_Name") %>' runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Left" />
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="PRMS ID / Documemt File">
                                                    <ItemTemplate>
                                                        <div class="pdfspoorty">
                                                            <asp:Label ID="lblDocument_PDF" runat="server" Text='<%#Eval("Document_PDF") %>' Visible="false"></asp:Label>
                                                            <a id="a_lblDocument_PDF" target="_blank" runat="server"><%#Eval("Document_PDF") %></a>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Remove" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:ImageButton ID="imgbtndelete" runat="server" CommandArgument='<%# Eval("PRMS_Doc_Id") %>'
                                                            ImageUrl="images/delete.png" OnClientClick="return confirm('Are you sure you want to remove this file?')"
                                                            OnClick="imgbtndelete_Click" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </li>
                        <li class="thefilesupplier" style="display: none;">
                            <label>Enter Numbers of PRMS ID you want to uplaod</label>

                            <asp:TextBox ID="txtNumbers" runat="server" MaxLength="2" />
                            <cc1:FilteredTextBoxExtender ID="fte_txtNumbsers" runat="server" FilterType="Numbers, Custom" TargetControlID="txtNumbers" />
                            <asp:Button ID="btnGenerateRow" runat="server" OnClick="GenerateRows" Text="Generate Rows" />
                            <div class="tablewrap">
                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" class="classic-table">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Document Title">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Documemt File <br/> (Allowed only PDF file)">
                                            <ItemTemplate>
                                                <asp:FileUpload ID="fuTitleFile" runat="server" onchange="validatefile(this.id)" Width="200px" />
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ErrorMessage="Invalid File!"
                                                    ValidationExpression="^[^.]+([.]PDF|[.]pdf)$" ControlToValidate="fuTitleFile"></asp:RegularExpressionValidator>

                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </li>


                        <li class="submitme fuliwrap">
                            <ul>
                                <li class="fuliwrap">
                                    <asp:Button ID="btn_submit" runat="server" OnClick="btn_Submit_Click" Text="Update Request" class="blubtn" style="min-width: 275px !important;" />
                                    <asp:HiddenField ID="hf_UpdateContactRequest" runat="server" />
                                </li>
                            </ul>
                        </li>
                    </ul>
                </div>
            </div>
        </div>
    </div>
        </ContentTemplate>
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="rbtn_Self_Expire" EventName="SelectedIndexChanged"/>  
        <asp:AsyncPostBackTrigger ControlID="rbtn_Spouse_Expire" EventName="SelectedIndexChanged"/>  
    </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript">

        function pageLoad() {
            var cal = $('#<%= txt_date_of_birth.ClientID %>');
            $(cal).datepicker({
                changeMonth: true,
                changeYear: true,
                maxDate: '0',
                yearRange: '1940:2050'
            });

            var dob2 = $('#<%=txtDateOfSurrenderSelf.ClientID %>');
            $(dob2).datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: '1940:2050'
            });

            var dob3 = $('#<%=txtDateOfSurrenderSpouse.ClientID %>');
            $(dob3).datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: '1940:2050'
            });
        }

    </script>
    <asp:HiddenField ID="hf_ddl_gender" runat="server" />
    <asp:HiddenField ID="hf_ddl_salutation" runat="server" />

</asp:Content>

