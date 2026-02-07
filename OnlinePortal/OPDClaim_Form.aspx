<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/OnlinePortal/OnlineUser.master" CodeFile="OPDClaim_Form.aspx.cs" Inherits="OnlinePortal_OPDClaim_Form" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager EnablePartialRendering="true"
        ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <style>
        .Row {
            display: table;
            width: 100%; /*Optional*/
            table-layout: fixed; /*Optional*/
            border-spacing: 10px; /*Optional*/
        }

        .Column {
            display: table-cell;
        }
    </style>

    <asp:UpdatePanel ID="updatepanel1" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <div id="main-content">
                <div id="main-content-inner">
                    <div class="title-grid">OPD Claims</div>
                    <div class="content-grid accordian-wrapper master-pages brdrwrap">
                        <div class="Row">
                            <div id="ShowMsg" runat="server" style="color: green; font-size: medium; font-weight: bold; margin-bottom: 10px; display: block" visible="false" class="Column ShowMsg"  role="status" aria-live="polite" aria-atomic="true">
                            </div>
                            <div id="div_anchor" runat="server" visible="false" style="font-size: medium; font-weight: bold; margin-bottom: 10px" class="Column">
                                <a id="view_OPDClaim" runat="server" target="_parent">To view claim click here.</a>
                            </div>
                        </div>
                        <div id="div_opdform" runat="server">
                            <div>
                                <div>
                                    <div style="font-family: Tahoma,Helvetica,sans-serif; color: #000; text-align: center; line-height: 14px; background: #fff">
                                        <h2>माझगांव डॉक शिपबिल्डर्स लिमिटेड / Mazgaon Dock Shipbuilders Limited</h2>
                                        <br />
                                        <br />
                                        <u style="font-size: 16px;">माझगांव डॉक अधिकारीओ कि सेवानिवृत्त पश्चात चिकित्सा योजना</u><br />
                                        <br />
                                        <u style="font-size: 16px;">Mazagaon Dock Executives Post Retirement Medical Scheme</u><br />
                                        <br />
                                        <b><u style="font-size: 16px;">ओपीडी दावा प्रपत्र (इमडीइपीआरएमएस )-2020 /(MDEPRMS)-2020 OPD-Claim Form</u></b>
                                    </div>
                                </div>
                                <div class="space50">
                                    <div>&nbsp;</div>
                                </div>

                                <div id="div_main" runat="server">
                                    <div class="Row brdrwraprow">
    <div class="Column colw32 paddtop">
        <fieldset>
            <legend>दावा व्यक्ति - कार्यकारी और पति / पत्नी<br />Claim Person – Executive & Spouse</legend>
            <asp:RadioButtonList ID="rbt_claimperson" runat="server" 
                RepeatDirection="Horizontal" 
                OnSelectedIndexChanged="rbt_claimperson_SelectedIndexChanged" 
                AutoPostBack="true">
                <asp:ListItem Value="0" Text="Executive"></asp:ListItem>
                <asp:ListItem Value="1" Text="Spouse"></asp:ListItem>
            </asp:RadioButtonList>
        </fieldset>
    </div>
</div>

                                    <div class="Row brdrwraprow">
                                        <asp:HiddenField ID="HiddenField1" runat="server" />
                                        <div class="Column colw25">
                                            दावे का अवधि CLAIM PERIOD: 
                                        </div>
                                        <div class="Column colw7">
                                           <label for="ContentPlaceHolder1_ddl_periodMonth"> अवधि Period</label>
                                        </div>
                                        <div class="Column colw30">
                                            <asp:DropDownList ID="ddl_periodMonth" aria-describedby="ContentPlaceHolder1_RequiredFieldValidator1"  runat="server" CssClass="datefo width300" OnSelectedIndexChanged="ddl_periodMonth_SelectedIndexChanged" AutoPostBack="true" Enabled="false">
                                                <asp:ListItem Value="0" Text="Select" Selected="True"></asp:ListItem>
                                                <asp:ListItem Value="1" Text="Jan-Jun"></asp:ListItem>
                                                <asp:ListItem Value="2" Text="Jul-Dec"></asp:ListItem>
                                                <asp:ListItem Value="3" Text="Jan-Dec"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddl_periodMonth" ErrorMessage="Please enter period of claim." ForeColor="Red" ValidationGroup="submit" Display="Dynamic" InitialValue="0"></asp:RequiredFieldValidator><br />
                                            <asp:Label ID="lbl_message" runat="server" Visible="false" Style="color: red; font-size: small; font-weight: bold; margin-bottom: 10px; display: block"></asp:Label>
                                        </div>
                                        <div class="Column colw8 txt-right">
                                           
  <label for="ContentPlaceHolder1_RequiredFieldValidator2"> वर्ष Year</label>
                                        </div>
                                        <div class="Column colw30">
                                            <asp:DropDownList ID="ddl_periodYear" aria-describedby="ContentPlaceHolder1_RequiredFieldValidator2" runat="server" CssClass="datefo width300" OnSelectedIndexChanged="ddl_periodYear_SelectedIndexChanged" AutoPostBack="true" Enabled="false">
                                                <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddl_periodYear" ErrorMessage="Please select year of claim." ForeColor="Red" ValidationGroup="submit" Display="Dynamic" InitialValue="0"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="Row brdrwraprow">
                                        <asp:HiddenField ID="hf_retirmentdate" runat="server" />
                                        <asp:HiddenField ID="hf_surrenderdate" runat="server" />
                                        <div class="Column colw25">
                                        </div>
                                        <div class="Column colw7">
                                         <label for="ContentPlaceHolder1_txt_periodfrom">   From/से</label>
                                        </div>
                                        <div class="Column colw30">
                                            <asp:TextBox ID="txt_periodfrom"   runat="server" CssClass="datefo width300" onkeyup="validCal(this)" autocomplete="off" Enabled="false"></asp:TextBox>
                                            <%--<asp:RequiredFieldValidator ID="rf_periodfrom" runat="server" ControlToValidate="txt_periodfrom" ErrorMessage="Please enter date of claim." ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%><br />
                                            (DD/MM/YYYY)
                                        </div>
                                        <div class="Column colw8 txt-right"><label for="ContentPlaceHolder1_txt_periodto">To/तक</label> </div>
                                        <div class="Column colw30">
                                            <asp:TextBox ID="txt_periodto" runat="server" CssClass="datefo width300" onkeyup="validCal(this)" autocomplete="off" Enabled="false"></asp:TextBox>
                                            <%--<asp:RequiredFieldValidator ID="rf_txtperiodto" runat="server" ControlToValidate="txt_periodto" ErrorMessage="Please enter date of claim." ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                (DD/MM/YYYY)
                                        </div>
                                    </div>
                                    <div class="Row brdrwraprow">
                                        <div class="Column colw25">
                                            दावे की रक्कम Claim amount (Rs): 
                                        </div>
                                        <div class="Column colw7">
                                         <label for="ContentPlaceHolder1_txt_claimAmount">claim Amount   &nbsp;</label>
                                        </div>
                                        <div class="Column colw30">
                                            <asp:HiddenField ID="hf_claimAmount" runat="server" />
                                            <asp:TextBox ID="txt_claimAmount" autocomplete="off" MaxLength="10" aria-describedby="ContentPlaceHolder1_rf_claimAmount" onkeypress="validateKeypressAllNumber();" runat="server" CssClass="width300" OnTextChanged="txt_claimAmount_TextChanged" AutoPostBack="true"></asp:TextBox>
                                            <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender19" runat="server" FilterType="Numbers"
                                                TargetControlID="txt_claimAmount">
                                            </cc1:FilteredTextBoxExtender>
                                            <asp:RequiredFieldValidator ID="rf_claimAmount" runat="server" ControlToValidate="txt_claimAmount" ErrorMessage="Please enter claim amount." ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>
                                        </div>
                                        <div class="Column colw8 txt-right"><label for="ContentPlaceHolder1_txt_claimAmount_inwords">In words</label> </div>
                                        <div class="Column colw30">
                                            <asp:TextBox ID="txt_claimAmount_inwords" aria-describedby="ContentPlaceHolder1_rf_claimamountInwords" autocomplete="off" MaxLength="80" onkeypress="validateKeypressAlpha();" runat="server" CssClass="width300"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rf_claimamountInwords" runat="server" ControlToValidate="txt_claimAmount_inwords" ErrorMessage="Please enter claim amount in words." ForeColor="Red" ValidationGroup="submit" Display="Dynamic" SetFocusOnError="true"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="Row brdrwraprow">
                                        <div class="Column" align="center">
                                            <asp:Button ID="btn_Submit" runat="server" Text="Submit" OnClick="btn_Submit_Click" ValidationGroup="submit" class="blubtn" Width="320px" /><br />
                                        </div>
                                    </div>
                                    <div class="Row">
                                        <div style="height: 50px"></div>
                                    </div>
                                </div>

                            </div>
                            <div id="div_OPDclaim" runat="server" visible="false">
                                <div class="Row brdrwraprow">
                                    <div class="Column colw25">
                                        अधिकारी का नाम<br />
                                        NAME OF EXECUTIVE
                                    </div>
                                    <div class="Column">
                                        <asp:Label ID="txt_name" runat="server" ForeColor="Red"></asp:Label>
                                        <asp:Label ID="txt_Mobile" runat="server" Visible="false"></asp:Label>
                                    </div>
                                    <div class="Column">
                                        कर्म.आईडी सं<br />
                                        EMI ID NO
                                    </div>
                                    <div class="Column">
                                        <asp:Label ID="txt_emp_id" runat="server" CssClass="width300" ForeColor="Red"></asp:Label><br />
                                        <%--<asp:RequiredFieldValidator ID="req_emp_id" runat="server" ControlToValidate="txt_emp_id" ErrorMessage="Please Enter Employee Id" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                    </div>
                                </div>
                                <div class="Row brdrwraprow">
                                    <div>
                                        &nbsp;
                                    </div>
                                </div>
                                <div class="Row brdrwraprow">
                                    <div class="Column">
                                        सेवानिवृत्त : दिनांक
                                <br />
                                        DATE OF RETIREMENT
                                    </div>
                                    <div class="Column">
                                        <asp:Label ID="txt_dof_retirement" CssClass="width300" runat="server" ForeColor="Red"></asp:Label>,<br />
                                        <%--<asp:RequiredFieldValidator ID="req_dor" runat="server" ControlToValidate="txt_dof_retirement" ErrorMessage="Please Enter Date of Retirement" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                    </div>

                                    <div class="Column">
                                        RETIRED AS
                                    </div>

                                    <div class="Column">
                                        <asp:Label ID="txt_Designation" CssClass="width300" runat="server" placeholder="Designation" ForeColor="Red"></asp:Label><br />
                                        <%--<asp:RequiredFieldValidator ID="req_Des" runat="server" ControlToValidate="txt_Designation" ErrorMessage="Please Enter Designation" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                    </div>

                                </div>
                                <div>
                                    <div>
                                        &nbsp;
                                    </div>
                                </div>
                                <div class="Row brdrwraprow">
                                    <div class="Column">
                                        पती/पत्नी का नाम
                                <br />
                                        NAME OF SPOUSE
                                    </div>
                                    <div class="Column">
                                        <asp:Label ID="txt_spouse_name" runat="server" CssClass="widthfull" ForeColor="Red"></asp:Label><br />
                                        <%--<asp:RequiredFieldValidator ID="req_spouse_name" runat="server" ControlToValidate="txt_spouse_name" ErrorMessage="Please Enter the Name of Spouse" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                        <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_spouse_name" ValidationExpression="[a-zA-Z ]*$" ErrorMessage="Enter Only Characters in Name Field" ValidationGroup="submit" Display="Dynamic"></asp:RegularExpressionValidator>--%>
                                    </div>
                                </div>
                                <div>
                                    <div>
                                        &nbsp;
                                    </div>
                                </div>
                                <div class="Row brdrwraprow">
                                    <div class="Column">
                                        शारीरिक रूप से विकलांग आश्रित बच्चे  का नाम
                                <br />
                                        NAME OF PHYSICALLY CHALLENGED DEPENDENT CHILD
                                    </div>
                                    <div class="Column">
                                        <asp:Label ID="txt_name_of_child" runat="server" CssClass="widthfull" ForeColor="Red"></asp:Label>
                                        <br />
                                        <%--<asp:RequiredFieldValidator ID="req_name_of_child" runat="server" ControlToValidate="txt_name_of_child" ErrorMessage="Please Enter the Name of Dependant child" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                        <%--<asp:RegularExpressionValidator ID="reg_name_of_child" runat="server" ControlToValidate="txt_name_of_child" ValidationExpression="[a-zA-Z ]*$" ErrorMessage="Enter Only Characters in Name of Depedant child Field" ValidationGroup="submit" Display="Dynamic"></asp:RegularExpressionValidator>--%>
                                    </div>

                                </div>
                                <div>
                                    <div>
                                        &nbsp;
                                    </div>
                                </div>
                                <div>
                                    <div>
                                        &nbsp;
                                    </div>
                                </div>
                                <div>
                                    <div align="left">
                                        मै अधोहस्ताक्षरीत
                                <asp:Label ID="txt_name1" runat="server" placeholder="Name" CssClass="width300" ForeColor="Red"></asp:Label>,

                            <%--<asp:RegularExpressionValidator ID="reg_nameofemp" runat="server" ControlToValidate="txt_name1" ValidationExpression="[a-zA-Z ]*$" ErrorMessage="Enter Only Characters in Name Field" ValidationGroup="submit" Display="Dynamic"></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="req_name_of_emp" runat="server" ControlToValidate="txt_name1" ErrorMessage="Please Enter Name of Employee" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                        <label style="color: cornflowerblue;" id="lbl_spouse1" runat="server">मृतक कर्मचारी की पत्नी/ पति </label>
                                        कर्मचारी आईडी सं
                                <asp:Label ID="txt_emp_id1" runat="server" CssClass="width300" ForeColor="Red"></asp:Label>
                                        <%--<asp:RequiredFieldValidator ID="req_empid" runat="server" ControlToValidate="txt_emp_id1" ErrorMessage="Please Enter Employee ID" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>

                                एमडीएल सेवा से दिनांक 
                                <!--datefo -->
                                        <asp:Label ID="txt_dof_retirement1" runat="server" CssClass="width300" ForeColor="Red"></asp:Label>
                                        <%--<asp:RequiredFieldValidator ID="req_RetirementDate" runat="server" ControlToValidate="txt_dof_retirement1" ErrorMessage="Please Enter Your Retirement Date" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>

                                से
                                    <asp:Label ID="txt_Designation1" runat="server" CssClass="width300" placeholder="Designation" ForeColor="Red"></asp:Label>

                                        पद से सेवानिवृत्त हुआ हूँ|
                                <br />
                                        <br />
                                        मैं एततद्वारा, यह घोषणा करता हूँ कि मैं रु 
                                    <asp:Label ID="txt_Rs_English" runat="server" CssClass="width300" ForeColor="Red"></asp:Label>
                                        <%--<asp:RequiredFieldValidator ID="req_Rs_English" runat="server" ControlToValidate="txt_Rs_English" ErrorMessage="Please Enter the Amount in Rupees" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>

                                    (शब्दो मैं 
                                    <asp:Label ID="txt_Rs_Words" runat="server" CssClass="width300" ForeColor="Red"></asp:Label>) 
                                    <%--<asp:RequiredFieldValidator ID="req_Rs_Hindi" runat="server" ControlToValidate="txt_Rs_Words" ErrorMessage="Please Enter the Amount in Rupees" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>

                                        <br />
                                        <br />
                                        <asp:Label ID="txt_FromPeriod" runat="server" CssClass="width300" onkeyup="validCal(this)" autocomplete="off" ForeColor="Red"></asp:Label>
                                        <%--<asp:RequiredFieldValidator ID="req_period" runat="server" ControlToValidate="txt_FromPeriod" ErrorMessage="Please Enter the Period From" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>

                                    से
                                    <asp:Label ID="txt_ToPeriod" runat="server" CssClass="width300" onkeyup="validCal(this)" autocomplete="off" ForeColor="Red"></asp:Label>
                                        <%--<asp:RequiredFieldValidator ID="req_period_to" runat="server" ControlToValidate="txt_ToPeriod" ErrorMessage="Please Enter Period To" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>

                                    अवधी के लिये स्वयं /पती-पत्नी / आश्रित बच्चो के लिये  चिकित्सा
                                <br />
                                        <br />
                                        उपचार हेतू खर्च किया हूँ| मैं यह भी घोषणा करता हूँ 
                                कि सभी चिकित्सा बिलों  को मैं आयकर विभाग से आने वाले किसी भी प्रश्न के लिये सहेजकर रखूंगा| मैं इसके लिये पूर्णरूप से जिम्मेदार हूँ|<br />
                                        <br />
                                        <asp:Label ID="lbl_declare" runat="server" Text="मैं यह घोषणा करता हूँ कि मैं जिंदा हूँ।" Visible="false"></asp:Label>

                                    </div>
                                </div>
                                <div>
                                    <div>
                                        &nbsp;
                                    </div>
                                </div>
                                <div>
                                    <div>
                                        &nbsp;
                                    </div>
                                </div>
                                <div>
                                    <div align="left">
                                        I Undersigned 
                                <asp:Label ID="txt_name2" runat="server" placeholder="Name" CssClass="width300" ForeColor="Red"></asp:Label>,
                            <%--<asp:RequiredFieldValidator ID="req_I_undersigned" runat="server" ControlToValidate="txt_name2" ErrorMessage="Please Enter Your Name" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                        <label style="color: cornflowerblue;" id="lbl_spouse" runat="server">spouse of deceased </label>
                                        EMP ID NO
                                <asp:Label ID="txt_emp_id2" runat="server" CssClass="width300" ForeColor="Red"></asp:Label>
                                        <%--<asp:RequiredFieldValidator ID="req_emp_id_" runat="server" ControlToValidate="txt_emp_id2" ErrorMessage="Please Enter Employee ID" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>

                                retired from MDL services w.e.f 
                                
                                <asp:Label ID="txt_dof_retirement2" runat="server" CssClass="width300" ForeColor="Red"></asp:Label>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txt_dof_retirement2" ErrorMessage="Please Enter Your Retirement Date" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                as
                            <asp:Label ID="txt_Designation2" runat="server" CssClass="width300" placeholder="Designation" ForeColor="Red"></asp:Label>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txt_Designation2" ErrorMessage="Please Enter Your Designation" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                        <br />
                                        <br />
                                        I hereby, declare that I have incurred sum of Rs 

                                    <asp:Label ID="txt_Rs_English1" runat="server" CssClass="width300" ForeColor="Red"></asp:Label>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txt_Rs_English1" ErrorMessage="Please Enter the Amount in Rupees" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                    (In words 
                                    <asp:Label ID="txt_Rs_Words1" runat="server" CssClass="width300" ForeColor="Red"></asp:Label>) 
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txt_Rs_Words1" ErrorMessage="Please Enter the Amount in Rupees" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                    towards medical treatment of
                                <br />
                                        <br />
                                        Self/Spouse/Dependant child for the period
                                    <asp:Label ID="txt_FromPeriod1" runat="server" CssClass="width300" onkeyup="validCal(this)" autocomplete="off" ForeColor="Red"></asp:Label>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_FromPeriod1" ErrorMessage="Please Enter the Period From" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>

                                    to
                                    <asp:Label ID="txt_ToPeriod1" runat="server" CssClass="width300" onkeyup="validCal(this)" autocomplete="off" ForeColor="Red"></asp:Label>.
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_ToPeriod1" ErrorMessage="Please Enter Period To" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                        <br />
                                        <br />
                                        I also declare that all the medical bills are preserved by me and in the event of any query from the Income Tax Dept.
                                I will be solely responsible.                                
                                <br />
                                        <br />
                                        <asp:Label ID="lbl_declare1" runat="server" Text="I further certify that I am alive." Visible="false"></asp:Label>
                                        <br />
                                    </div>
                                </div>
                                <div>
                                    <div>
                                        &nbsp;
                                    </div>
                                </div>
                                <div class="Row">
                                    <div>
                                        <asp:Button ID="btn_Confirm" runat="server" Text="Confirm" OnClick="btn_Confirm_Click" ValidationGroup="submit" Height="40px" Width="100px" class="blubtn" />
                                    </div>
                                </div>
                                <div>
                                    <div style="height: 50px"></div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="rbt_claimperson" EventName="SelectedIndexChanged" />
            <asp:AsyncPostBackTrigger ControlID="ddl_periodMonth" EventName="SelectedIndexChanged" />
            <asp:AsyncPostBackTrigger ControlID="ddl_periodYear" EventName="SelectedIndexChanged" />
        </Triggers>
    </asp:UpdatePanel>

    <script type="text/javascript">

        function pageLoad() {
            // var cal = $('#<%= txt_periodfrom.ClientID %>');
            $(".datefo").datepicker({
                minDate: new Date($('#<%= txt_periodfrom.ClientID %>').val()),
                maxDate: '0',
                changeMonth: true,
                changeYear: true,
                //yearRange: '1940:2050'
            });
        }
        
    </script>

    <script type="text/JavaScript">
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>
</asp:Content>
