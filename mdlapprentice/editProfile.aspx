<%@ Page Language="C#" MasterPageFile="~/MDLApprentice/User.master" AutoEventWireup="true" CodeFile="editProfile.aspx.cs" Inherits="MDLJobPortal2016_editProfile" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
  <!--  <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script> -->
    <link rel="stylesheet" href="css/jquery.fancybox.css">
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>


    <script type="text/javascript" language="javascript">
        //Disable right click script III- 
        //For full source code, visit http://www.dynamicdrive.com

        var message = "";
        ///////////////////////////////////
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if 
        (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers)
        { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>
    <script src="js/jquery.fancybox.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
   <!-- <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script> -->

    <script type="text/javascript">
        function pageLoad() {
            //  var dob = document.getElementById("txt_date_of_birth");
            var dob = $('#<%= txt_date_of_birth.ClientID %>');
            $(dob).datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: '1940:2050'
            });
        }
    </script>
    <script type="text/javascript">  function ValidateInput(obj) {

      if (obj.value != "") {
          obj.value = obj.value.toUpperCase();
      }

  }
    </script>

    <script type="text/JavaScript">
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>

    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div>
         <div class="mid-content contracts">
			<div class="container">
			  <title>Edit Profile::Job Application Status:: Apprentice Portal :: Mazagon Dock Limited</title>
        <div id="main-content-inner">
            <div class="title-grid">Edit Profile</div>
                <p class="p-3 float-right"> <span class="text-danger">*</span> denotes mandatory fields </p>
            <div class="content-grid accordian-wrapper master-pages">
                <div id="ShowMsg" runat="server" style="color: green"></div>
                <div class="formholder keepmeleft" id="RegForm" runat="server">
                    <div class="formrow">
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_ddl_salutation">Salutation <span class="star">*</span></label>
                            <asp:DropDownList ID="ddl_salutation" aria-describedby="ContentPlaceHolder1RequiredFieldValidator1" runat="server" Enabled="false">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="Mr.">Mr.</asp:ListItem>
                                <asp:ListItem Value="Ms.">Ms.</asp:ListItem>
                                <asp:ListItem Value="Mrs.">Mrs.</asp:ListItem>
                                <asp:ListItem Value="Prof.">Prof.</asp:ListItem>
                                <asp:ListItem Value="Doc">Doc.</asp:ListItem>
                            </asp:DropDownList>
                            <br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="ddl_salutation" InitialValue="0" runat="server" ErrorMessage="Please select Salutation" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        <div class="inDiv">
                            <label  for="ContentPlaceHolder1_txt_first_name">First Name <span class="star">*</span></label>
                            <asp:TextBox ID="txt_first_name" runat="server" MaxLength="32" aria-describedby="ContentPlaceHolder1_RequiredFieldValidator2" onkeyup="ValidateInput(this);"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter First Name" ControlToValidate="txt_first_name" Display="Dynamic"></asp:RequiredFieldValidator>
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                TargetControlID="txt_first_name" />
                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_txt_middle_name">Middle Name <span class="star"></span></label>
                            <asp:TextBox ID="txt_middle_name" runat="server" aria-describedby="ContentPlaceHolder1_RegularExpressionValidator4" MaxLength="32" onkeyup="ValidateInput(this);"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txt_middle_name"
                                ValidationExpression="[a-zA-Z ]*$" ErrorMessage="*Allow Only Valid characters: Alphabets and space." Display="Dynamic" />
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                TargetControlID="txt_middle_name" />
                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_txt_last_name">Last Name <span class="star">*</span></label>
                            <asp:TextBox ID="txt_last_name" runat="server" aria-describedby="ContentPlaceHolder1_RequiredFieldValidator3 ContentPlaceHolder1_RegularExpressionValidator5" MaxLength="32" onkeyup="ValidateInput(this);"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Enter Last Name"
                                ControlToValidate="txt_last_name" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="txt_last_name"
                                ValidationExpression="[a-zA-Z ]*$" ErrorMessage="*Allow Only Valid characters: Alphabets and space." Display="Dynamic" />
                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                TargetControlID="txt_last_name" />
                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_txt_date_of_birth">Date of Birth <span class="star">*</span></label>
                            <asp:TextBox ID="txt_date_of_birth" aria-describedby="ContentPlaceHolder1_RequiredFieldValidator5 ContentPlaceHolder1_RegularExpressionValidator9" runat="server" Enabled="false" onkeyup="validCal(this)"></asp:TextBox>

                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Enter Date of Birth" ControlToValidate="txt_date_of_birth" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txt_date_of_birth"
                                ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                Display="Dynamic"></asp:RegularExpressionValidator>
                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_ddl_gender">Gender <span class="star">*</span></label>
                            <asp:DropDownList ID="ddl_gender" Enabled="false" runat="server">
                                <asp:ListItem Value="0">--Select--</asp:ListItem>
                                <asp:ListItem Value="Male">Male</asp:ListItem>
                                <asp:ListItem Value="Female">Female</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfv_gender" ControlToValidate="ddl_gender" InitialValue="0" runat="server" ErrorMessage="Please select Gender"></asp:RequiredFieldValidator>
                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_txt_primary_email">Primary Email <span class="star">*</span></label>
                            <asp:TextBox ID="txt_primary_email" runat="server" MaxLength="64" Enabled="false"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Enter Email" ControlToValidate="txt_primary_email" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_primary_email" ErrorMessage="Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_txt_alternate_email">Alternate Email</label>
                            <asp:TextBox ID="txt_alternate_email" MaxLength="64" runat="server"></asp:TextBox><br />
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_alternate_email" ErrorMessage="Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                            <div id="msg_alt_email" runat="server"></div>
                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_txt_mobile_no">Mobile No <span class="star">*</span></label>
                            <asp:TextBox ID="txt_mobile_no" runat="server" MaxLength="10"></asp:TextBox><br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="Enter Mobile No" ControlToValidate="txt_mobile_no" Display="Dynamic"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="revtxt_mobile_no" runat="server" Display="Dynamic"
                                ControlToValidate="txt_mobile_no" ErrorMessage="Enter Valid Mobile Number"
                                ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>

                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers"
                                TargetControlID="txt_mobile_no" />

                        </div>
                        <div class="inDiv">
                            <label for="ContentPlaceHolder1_txt_alternate_mobile_no">Alternate Mobile No</label>
                            <asp:TextBox ID="txt_alternate_mobile_no" runat="server" MaxLength="10"></asp:TextBox><br />
                            <asp:RegularExpressionValidator ID="revtxt_alternate_mobile_no" runat="server" Display="Dynamic"
                                ControlToValidate="txt_alternate_mobile_no" ErrorMessage="Enter Valid Mobile Number"
                                ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>

                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers"
                                TargetControlID="txt_alternate_mobile_no" />
                        </div>
                        <div id="msg_alt_mob" runat="server"></div>

                      <div class="inDiv">
    <fieldset>
        <legend>Are You Physical Disabled</legend>
        <asp:RadioButtonList ID="rbtnPhysicalDisable" runat="server" Enabled="false" RepeatDirection="Horizontal">
            <asp:ListItem Value="Y">Yes</asp:ListItem>
            <asp:ListItem Value="N">No</asp:ListItem>
        </asp:RadioButtonList>
        <br />
        <asp:RequiredFieldValidator ID="rfvrbtnPhysicalDisable" runat="server" ControlToValidate="rbtnPhysicalDisable"
            Display="Dynamic" ErrorMessage="Select Physical Disable"></asp:RequiredFieldValidator>
    </fieldset>
</div>
                        <div class="inDiv">
                          <span style="font-size:medium;">   <b> NOTE :</b> All special characters like (>, <, =, $, ;, %, ^, :, &, *, ',', [, ], {, }, +, -, _ ) etc. are not allowed. By any way you try to save it will be removed and then saved.</span> <br/> <br/>
                        </div>
                        <div class="submitme">
                            <div >
                                <div class="inDiv">
                                    <asp:Button ID="btn_update" runat="server" class="button btn-primary" OnClick="btn_Update_Click" Text="Update" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    </div>
    </div>
</asp:Content>


