<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Registration.aspx.cs" Inherits="MDLJobPortal2016_Registration" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Registration :: Job Portal :: Mazagon Dock Limited </title>


    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" href="fancyeffect/css/jquery.fancybox.css">
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
        var message = "";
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
    <script src="fancyeffect/js/jquery.fancybox.js"></script>
    <script type="text/javascript" src="js/jquery-3.6.0.min.js"></script>
  <%--  <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script>--%>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(function () {
            $("#<%=txt_date_of_birth.ClientID %>").datepicker({
                changeMonth: true,
                changeYear: true,
                maxDate: '0',
                yearRange: '1940:<%= DateTime.Now.Year %>'
            });
        }); 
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

    <script>
    $(document).ready(function () {
        $("input").attr("autocomplete", "off");
    });
</script>


</head>
<body>
    <!--#include file="inc/header.asp" -->
    <form id="form1" runat="server">
        <asp:ScriptManager ID="Sc1" runat="server"></asp:ScriptManager>
                <div id="main-content">
                    <div id="main-content-inner">
                        <div class="title-grid"> पंजीकरण / Registration </div>
                        <div class="content-grid accordian-wrapper master-pages">
                            <div id="ShowMsg" runat="server" style="color: green;font-size:large;font-weight:bold;margin-bottom:10px;"></div>
                            <div class="formholder keepmeleft" id="RegForm" runat="server">
                            <span style="font-size:medium;">    पंजीकृत यूजर है ? लॉगिन करने के लिए यहाँ <a href="Login.aspx">क्लिक करे.</a> <br/> <br/>
                                Already registered user? <a href="Login.aspx">Click here to login.</a>
                                </span>
                                <br><br>
                                <ul>
                                    <li>
                                        <label>Salutation <span class="star">*</span></label>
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
                                        <label>First Name <span class="star">*</span></label>
                                        <asp:TextBox ID="txt_first_name" runat="server" MaxLength="20" onkeyup="ValidateInput(this);"></asp:TextBox><br />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Enter First Name" ControlToValidate="txt_first_name" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                            TargetControlID="txt_first_name" />
                                    </li>
                                    <li>
                                        <label>Middle Name <span class="star"></span></label>
                                        <asp:TextBox ID="txt_middle_name" runat="server" MaxLength="20" onkeyup="ValidateInput(this);"></asp:TextBox>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Enter Middle Name" ControlToValidate="txt_middle_name" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                            TargetControlID="txt_middle_name" />
                                    </li>
                                    <li>
                                        <label>Last Name <span class="star">*</span></label>
                                        <asp:TextBox ID="txt_last_name" runat="server" MaxLength="20" onkeyup="ValidateInput(this);"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Enter Last  Name" ControlToValidate="txt_last_name" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="LowercaseLetters, UppercaseLetters"
                                            TargetControlID="txt_last_name" />
                                    </li>
                                    <li>
                                        <label>Date of Birth <span class="star">*</span></label>
                                        <asp:TextBox ID="txt_date_of_birth" runat="server" onkeyup="validCal(this)"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Enter Date of Birth" ControlToValidate="txt_date_of_birth" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ControlToValidate="txt_date_of_birth"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic"></asp:RegularExpressionValidator>
                                    </li>
                                    <li>
                                        <label>Gender <span class="star">*</span></label>
                                        <asp:DropDownList ID="ddl_gender" runat="server">
                                            <asp:ListItem Value="0">--Select--</asp:ListItem>
                                            <asp:ListItem Value="Male">Male</asp:ListItem>
                                            <asp:ListItem Value="Female">Female</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfv_gender" ControlToValidate="ddl_gender" InitialValue="0" runat="server" ErrorMessage="Please select Gender"></asp:RequiredFieldValidator>
                                    </li>



                                    <li>
                                        <label>Primary Email <span class="star">*</span></label>
                                        <asp:TextBox ID="txt_primary_email" runat="server"></asp:TextBox><br />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Enter Email" ControlToValidate="txt_primary_email" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_primary_email" ErrorMessage="Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                                    </li>
                                    <li>
                                        <label>Alternate Email</label>
                                        <asp:TextBox ID="txt_alternate_email" runat="server"></asp:TextBox><br />
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_alternate_email" ErrorMessage="Please Select Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                                        <div id="msg_alt_email" runat="server"></div>
                                    </li>
                                    <li>
                                        <label>Mobile No <span class="star">*</span></label>
                                        <asp:TextBox ID="txt_mobile_no" runat="server" MaxLength="10"></asp:TextBox><br />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="Enter Mobile No" ControlToValidate="txt_mobile_no" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revtxt_mobile_no" runat="server" ControlToValidate="txt_mobile_no" ErrorMessage="Enter valid Mobile Number"
                                            ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers"
                                            TargetControlID="txt_mobile_no" />

                                    </li>
                                    <li>
                                        <label>Alternate Mobile No</label>
                                        <asp:TextBox ID="txt_alternate_mobile_no" runat="server" MaxLength="10"></asp:TextBox><br />
                                        <asp:RegularExpressionValidator ID="revtxt_alternate_mobile_no" runat="server" ControlToValidate="txt_alternate_mobile_no" ErrorMessage="Enter valid Mobile Number"
                                            ValidationExpression="[0-9]{10}"></asp:RegularExpressionValidator>
                                        <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers"
                                            TargetControlID="txt_alternate_mobile_no" />
                                    </li>
                                    <div id="msg_alt_mob" runat="server"></div>
                                    <li>
                                        <label>Are You Physically disabled<span class="star">*</span></label>
                                        <asp:RadioButtonList ID="rbtnPhysicalDisable" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Y">Yes</asp:ListItem>
                                            <asp:ListItem Value="N">No</asp:ListItem>
                                        </asp:RadioButtonList>
                                        <br />
                                        <asp:RequiredFieldValidator ID="rfvrbtnPhysicalDisable" runat="server" ControlToValidate="rbtnPhysicalDisable"
                                            Display="Dynamic" ErrorMessage="Select Phisical Disable"></asp:RequiredFieldValidator>
                                    </li>
                                    <li class="submitme">
                                        <ul>
                                            <li>
                                                <asp:Button ID="btn_submit" runat="server" OnClick="btn_Submit_Click" Text="Submit" />
                                            </li>
                                        </ul>
                                    </li>
                                </ul>
                            </div>
                        </div>
                    </div>
                </div>

           
    </form>
    <!--#include file="inc/footer.asp" -->
</body>
</html>
