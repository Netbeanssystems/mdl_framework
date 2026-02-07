<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AppliedJob.aspx.cs" MasterPageFile="~/MDLJobPortal/control/Admin.master" Inherits="MDLJobPortal2016_control_AppliedJob" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <h1>Applied Job List</h1>
    <div>
        <strong>
            <asp:Label ID="lblUsername" runat="server"></asp:Label><label>&nbsp;&nbsp;Registration Number</label>
            <asp:Label ID="lblUnique_Reg_Id" runat="server"></asp:Label></strong>
    </div>
    <div class="tablewrap">
        <asp:GridView ID="gvApplied_Job" runat="server" AutoGenerateColumns="false" CssClass="classic-table"
            OnRowDataBound="gvApplied_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Sr.No" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblSr_No" runat="server" Text='<%#Eval("Sr_No") %>'></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="1%" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Applied Job Post">
                    <ItemTemplate>
                        <asp:Label ID="lbl_reg_id" Text='<%# Eval("reg_Id") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblId" Text='<%# Eval("Id") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_Job_title" Text='<%# Eval("Job_title") %>' runat="server" Visible="true"></asp:Label><br />
                        ( <asp:Label ID="Label1" Text='<%# Eval("Advertisement_no") %>' runat="server" Visible="true"></asp:Label> )
                        <asp:Label ID="lblStage" Text='<%# Eval("Stage") %>' runat="server" Visible="false"></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Job Registration Number">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Left" Width="12%" />
                    <ItemTemplate>
                        <asp:Label ID="lblJob_reg_No" Text='<%# Eval("Job_reg_No") %>' runat="server" Visible="true"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                    <ItemTemplate>
                        <asp:Label ID="lbl_iscompleted" Text='<%# Eval("IsCompleted") %>' runat="server"
                            Visible="false"></asp:Label>
                        <asp:Label ID="lblIsExecutive" Text='<%# Eval("IsExecutive") %>' runat="server" Visible="false"></asp:Label>
                        <a id="hrefdownloadChalaan" runat="server" target="_blank" visible="false"></a>
                        <br />
                        <a id="hrefUploadChalan" runat="server" target="_blank" visible="false"></a>
                        <asp:Label ID="lblStatus" runat="server" Visible="true"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Application Status">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="12%" />
                    <ItemTemplate>
                         <asp:Label ID="lbl_Allow_PI" Text='<%# Eval("Allow_PI") %>' runat="server" Visible="false"></asp:Label>
                          <asp:Label ID="lblFinal_reject_sts" Text='<%# Eval("Final_reject_sts") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblFinal_reject_date" Text='<%# Eval("Final_reject_date") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblwt_date" Text='<%# Eval("wt_date") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPI_date" Text='<%# Eval("PI_date") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPI_marks" Text='<%# Eval("PI_marks") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPEME_Date" Text='<%# Eval("PEME_Date") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPEME_Exam_Attendance" Text='<%# Eval("PEME_Exam_Attendance") %>' runat="server" Visible="false"></asp:Label>

                        <asp:Label ID="lblApp_statuswt" Text='<%# Eval("sh_wt") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblApp_statusPI" Text='<%# Eval("sh_PI") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblsh_final" Text='<%# Eval("sh_final") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPEME_SH_Sts" Text='<%# Eval("PEME_SH_Sts") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblAppointment_Letter" Text='<%# Eval("Appointment_Letter") %>' runat="server" Visible="false"></asp:Label>

                        <asp:Label ID="lblUserSignedAppointment_Letter" Text='<%# Eval("UserSignedAppointment_Letter") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblUploadDateA_L" Text='<%# Eval("UploadDateA_L") %>' runat="server" Visible="false"></asp:Label>

                        <asp:Label ID="lblAppStatus" runat="server" Visible="false"></asp:Label><br />

                        <%-- <asp:LinkButton ID="lbtn_notification" runat="server" Text="View Status"></asp:LinkButton>--%>
                        <asp:Label ID="lbl_roll_no" Text='<%# Eval("roll_no") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_login_id" Text='<%# Eval("login_id") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_password" Text='<%# Eval("password") %>' runat="server" Visible="false"></asp:Label>

                        <asp:Label ID="lblPI_City" Text='<%# Eval("PI_City") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPI_venue" Text='<%# Eval("PI_venue") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPI_street1" Text='<%# Eval("PI_street1") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPEME_File" Text='<%# Eval("PEME_File") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPolice_VerificationFile" Text='<%# Eval("Police_VerificationFile") %>' runat="server" Visible="false"></asp:Label>

                        <asp:Label ID="lblPI_Attendance" Text='<%# Eval("PI_Attendance") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblwt_Attendance" Text='<%# Eval("wt_Attendance") %>' runat="server" Visible="false"></asp:Label>


                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Download / Uplaod">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="23%" />
                    <ItemTemplate>
                        <asp:Label ID="lblDownloadUplaoadSts" runat="server" Text="NA"></asp:Label>
                        <a id="hrefCallletter" target="_blank" runat="server" visible="false">Download Call Letter</a>
                        <a id="hrefUploadSignedAppointment" target="_blank" runat="server" visible="false">Upload Your Signed Appointment Letter</a>
                        <a id="hrefPoliceverification" target="_blank" runat="server" visible="false"></a>
                        <asp:Label ID="lblUploadStatus" runat="server" Visible="false"></asp:Label>

                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Travelling Allowance Claims">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="17%" />
                    <ItemTemplate>
                        <asp:Label ID="lbl_IsAccepted" runat="server" Text='<%#Eval("IsAccepted") %>' Visible="false"></asp:Label>
                        <asp:Label ID="lblTAStatus" runat="server" Text='<%# Eval("TAStatus") %>' Visible="false"></asp:Label>
                        <asp:Label ID="lblTAFileName" runat="server" Text='<%# Eval("TAFileName") %>' Visible="false"></asp:Label>
                        <a id="hrefTAForm" target="_blank" runat="server" visible="false">Download TA Form</a>
                        <asp:Label ID="lblTaUploadSts" runat="server" Visible="false"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="View Form">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                    <ItemTemplate>
                        <a id="hrefFile" runat="server" target="_blank">Click here</a>
                        <asp:Label ID="lblFormSts" runat="server" Visible="false"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Last Date to Apply">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Left" Width="11%" />
                    <ItemTemplate>
                        <asp:Label ID="lblLast_date_apply" Text='<%# Eval("Last_date_apply") %>' runat="server"
                            Visible="true"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</asp:Content>

