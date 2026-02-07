<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/notificationMaster.master" CodeFile="notification.aspx.cs" Inherits="MDLJobPortal2016_notification" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

   <script type="text/javascript" src="js/jquery-1.5.1.min.js"></script>
    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(function () {
            $('.date').datepicker(
            {
                changeMonth: true,
                changeYear: true,
                minDate: '0',
                yearRange: '2017:2020'
            });
        });
    </script>
    <h1>Job Notification</h1>
    <div>
        <strong>
            <label>Welcome</label>
            <asp:Label ID="lblUsername" runat="server"></asp:Label><label>&nbsp;&nbsp;Registration Number</label>
            <asp:Label ID="lblUnique_Reg_Id" runat="server"></asp:Label></strong>
    </div>
    <div class="tablewrap">
        <asp:GridView ID="gvApplied_Job" runat="server" AutoGenerateColumns="false" CssClass="classic-table" OnRowDataBound="gvApplied_RowDataBound" OnRowCommand="gvApplied_RowCommand">
            <Columns>
                <asp:TemplateField HeaderText="Applied Job Post">
                    <ItemTemplate>
                        <asp:Label ID="lbl_reg_id" Text='<%# Eval("reg_Id") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblId" Text='<%# Eval("Id") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_Job_title" Text='<%# Eval("Job_title") %>' runat="server" Visible="true"></asp:Label>&nbsp;&nbsp;(                   
                    <asp:Label ID="Label1" Text='<%# Eval("Advertisement_no") %>' runat="server" Visible="true"></asp:Label>)
                    <asp:Label ID="lblStage" Text='<%# Eval("Stage") %>' runat="server" Visible="false"></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Left" Width="10%" />
                </asp:TemplateField>


                <asp:TemplateField HeaderText="Job Registration Number">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Left" Width="5%" />
                    <ItemTemplate>
                        <asp:Label ID="lblJob_reg_No" Text='<%# Eval("Job_reg_No") %>' runat="server" Visible="true"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Status" Visible="false">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Left" Width="5%" />
                    <ItemTemplate>
                        <asp:Label ID="lbl_iscompleted" Text='<%# Eval("IsCompleted") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblIsExecutive" Text='<%# Eval("IsExecutive") %>' runat="server" Visible="false"></asp:Label>

                        <a id="hrefdownloadChalaan" runat="server" target="_blank" visible="false"></a>
                        <br />
                        <a id="hrefUploadChalan" runat="server" target="_blank" visible="false"></a>
                        <asp:Label ID="lblStatus" runat="server" Visible="true"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Application Status">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Left" Width="5%" />
                    <ItemTemplate>
                        <asp:Label ID="lblAppSts" runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_PInotification_sts" runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_PEMEnotification_sts" runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_Finalnotification_sts" runat="server" Visible="false"></asp:Label>

                        <asp:Label ID="lblApp_statuswt" Text='<%# Eval("sh_wt") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblApp_statusPI" Text='<%# Eval("sh_PI") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblAppStatus" runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPEME_SH_Sts" Text='<%# Eval("PEME_SH_Sts") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPEME_Exam_Attendance" Text='<%# Eval("PEME_Exam_Attendance") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblAppointment_Letter" Text='<%# Eval("Appointment_Letter") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblFinalShSts" runat="server" Visible="false"></asp:Label>

                        <%-- <asp:LinkButton ID="lbtn_notification" runat="server" Text="View Status"></asp:LinkButton>--%>
                        <asp:Label ID="lbl_roll_no" Text='<%# Eval("roll_no") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_login_id" Text='<%# Eval("login_id") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_password" Text='<%# Eval("password") %>' runat="server" Visible="false"></asp:Label>

                        <asp:Label ID="lblWT_Notification" Text='<%# Eval("WT_Notification") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPI_Notification" Text='<%# Eval("PI_Notification") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblJoining_Notification" Text='<%# Eval("Joining_Notification") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblFinalSh_Notification" Text='<%# Eval("FinalSh_Notification") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblsh_final" Text='<%# Eval("sh_final") %>' runat="server" Visible="false"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Download / Uplaod Document">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Left" Width="5%" />
                    <ItemTemplate>
                       
                        <a id="hrefWtCallletter" style="margin-bottom:5px" target="_blank" runat="server" class="button1" visible="false">Download Written Test Call Letter</a>
                        <a id="hrefPICallletter" style="margin-bottom:5px" target="_blank" runat="server" class="button1" visible="false">Download Personal Interview Call Letter</a>
                        <a id="hrefPEMEForm" style="margin-bottom:5px" target="_blank" runat="server" visible="false"></a>
                        <a id="hrefPoliceverification" style="margin-bottom:5px" target="_blank" runat="server" visible="false"></a>
                        <a id="hrefUploadForm" style="margin-bottom:5px" target="_blank" runat="server" visible="false" class="button">Upload PEME Form</a>
                        <a id="hrefApointmentCallletter" style="margin-bottom:5px" target="_blank" runat="server" visible="false">Download Appointment Letter</a>
                          <asp:Label ID="lblPEME_Re_Invite_Count" Text='<%# Eval("PEME_Re_Invite_Count") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblRe_Invite_PEME_Sts" Text='<%# Eval("Re_Invite_PEME_Sts") %>' runat="server" Visible="false"></asp:Label>
                        <asp:TextBox ID="txt_PEMEDate" placeholder="PEME Re-Appearance Date" runat="server" Class="date" Visible="false"></asp:TextBox>
                      
                        <asp:RegularExpressionValidator ID="revtxtPEMEExamDate" runat="server" ControlToValidate="txt_PEMEDate" ValidationGroup="ReInvite"
                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                            Display="Dynamic">*</asp:RegularExpressionValidator>

                       <asp:Label ID="lblDownloadUplaoadSts" runat="server" Text="NA"></asp:Label>
                        <asp:Button ID="btn_UpdatePEMEDate" ValidationGroup="ReInvite" runat="server" CommandName="PEME_Date" CommandArgument='<%#Eval("Job_reg_No") %>' class="button1" Text="Update PEME Re-Appearance Date" Visible="false"></asp:Button>

                          <a id="href_Wt_Instruction_File_name" style="margin-bottom:5px" runat="server" target="_blank" class="button1" visible="false"></a>
                         <a id="hrefInstruction_File_name" style="margin-bottom:5px" runat="server" target="_blank" class="button1" visible="false"></a>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Travelling Allowance Claims" Visible="false">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Left" Width="5%" />
                    <ItemTemplate>
                        <asp:Label ID="lblTA_Notification" Text='<%# Eval("TA_Notification") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblTAStatus" runat="server" Text='<%# Eval("TAStatus") %>' Visible="true"></asp:Label>
                        <asp:Label ID="lbl_Instruction_File_name" Text='<%# Eval("Instruction_File_name") %>' runat="server" Visible="false"></asp:Label>
                          <asp:Label ID="lbl_WT_Instruction_File_name" Text='<%# Eval("WT_Instruction_File_name") %>' runat="server" Visible="false"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="View Form" Visible="false">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Left" Width="5%" />
                    <ItemTemplate>
                        <a id="hrefFile" runat="server" target="_blank">Click here</a>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Last Date to Apply" Visible="false">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Left" Width="5%" />
                    <ItemTemplate>
                        <asp:Label ID="lblLast_date_apply" Text='<%# Eval("Last_date_apply") %>' runat="server" Visible="true"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>
        </asp:GridView>

           <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                    ValidationGroup="ReInvite" ShowSummary="false" HeaderText="Please fill data in correct format" />
    </div>

</asp:Content>

