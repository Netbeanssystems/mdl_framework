<%@ Page Title="" Language="C#" MasterPageFile="~/MDLApprentice/User.master" AutoEventWireup="true" CodeFile="View_Eligibility.aspx.cs" Inherits="MDLJobPortal2016_View_Eligibility" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<style type="text/css">
    div#ctl00_ContentPlaceHolder1_divEducationPercentage {
    margin-top: 20px;
}
</style>
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">Eligibility</div>
            <div class="mdlcontentborders">
                <div class="divmainpost">
                    <h2>
                        <asp:Label ID="lblJobTitle" runat="server"></asp:Label>
                    </h2>
                    <ul class="listStyle">
                        <li>
                            <label>Mandatory Education Qualification: </label>
                            <span>
                                <asp:Label ID="lblQualiRequired" runat="server"></asp:Label>
                            </span>
                        </li>
                        <li>
                            <label>Minimum Percentage: </label>
                            <span>
                                <div id="divEducationPercentage" runat="server"></div>
                            </span>
                        </li>
                        <li>
                            <label>Trades Available:</label>
                            <span>
                                <div id="divTrades" runat="server"></div>
                            </span>
                        </li>

                        <li>
                            <label>Stipend to be paid:</label>
                            <span>
                                <asp:Label ID="lblStipend" runat="server"></asp:Label>
                            </span>
                        </li> 
                        <li>
                            <label>Job Requirement: </label>
                            <span>
                                <asp:Label ID="lblJobRequirement" runat="server"></asp:Label>
                            </span></li>
                        <li>
                            <label>
                                Upper Age Limit as on (
                    <asp:Label ID="lblUpperAgeLimitAsOn" runat="server"></asp:Label>
                                ) :
                            </label>
                            <span>
                                <asp:Label ID="lblUpperAgeLimit" runat="server" Visible="false"></asp:Label>
                            </span></li>
                        <li class="nobg">
                            <ul>
                                <div id="divGeneral" runat="server" visible="false">
                                    <li>
                                        <label>General Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblGeneralCandidate" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <div id="divOBCCL" runat="server" visible="false">
                                    <li>
                                        <label>OBC Candidates (CL): </label>
                                        <span>
                                            <asp:Label ID="lblobccl" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>

                                <div id="divOBCNCL" runat="server" visible="false">
                                    <li>
                                        <label>OBC Candidates (NCL): </label>
                                        <span>
                                            <asp:Label ID="lblobcncl" runat="server"></asp:Label>
                                            Years
                                        </span>
                                    </li>
                                </div>

                                <div id="divsc" runat="server" visible="false">
                                    <li>
                                        <label>SC Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblSC" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <div id="divst" runat="server" visible="false">
                                    <li>
                                        <label>ST Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblST" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>

                                <%------%>
                                  <div id="divEWS" runat="server" visible="false">
                                    <li>
                                        <label>EWS Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblEWS" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                  <div id="divSEBC" runat="server" visible="false">
                                    <li>
                                        <label>SEBC Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblSEBC" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <%------%>

                                <div id="divGenPWD" runat="server" visible="false">
                                    <li>
                                        <label>General PWD Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblPWD" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <div id="divOBCPWDCL" runat="server" visible="false">
                                    <li>
                                        <label>OBC PWD Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblOBCPWDCL" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>

                                <div id="divOBCPWDNCL" runat="server" visible="false">
                                    <li>
                                        <label>OBC PWD Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblOBCPWDNCL" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>

                                <div id="divSCPWD" runat="server" visible="false">
                                    <li>
                                        <label>SC-PWD Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblSCPWD" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <div id="divSTPWD" runat="server" visible="false">
                                    <li>
                                        <label>ST-PWD Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblSTPWD" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <%------%>
                                  <div id="divEWSPWD" runat="server" visible="false">
                                    <li>
                                        <label>EWS-PWD Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblEWSPWD" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                  <div id="divSEBCPWD" runat="server" visible="false">
                                    <li>
                                        <label>SEBC-PWD Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblSEBCPWD" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <%------%>

                                <div id="divExclusivepwd" runat="server" visible="false">
                                    <li>
                                        <strong>
                                            <asp:Label ID="lblExclusivepwd" runat="server" Text="11"></asp:Label></strong>
                                    </li>
                                </div>

                            </ul>
                        </li>
                    </ul>
                    <ul class="pdf">
                        <li>
                            <label><a id="a_Advertisement" target="_blank" runat="server">Click here for detailed advertisement</a></label>
                        </li>
                    </ul>
                    <div>
                        <asp:HiddenField ID="hf_idvalue" runat="server" />
                        <asp:HiddenField ID="hfExclusivePwd" runat="server" />
                        <asp:LinkButton CssClass="button" ID="lbtn_apply" runat="server" CommandArgument='<%# Eval("id")%>'
                            CommandName="Apply" OnClick="lbtn_apply_Click">Apply Now</asp:LinkButton>
                        <strong>
                            <asp:Label ID="lblApplied" runat="server" Text="You have already applied for this Job." Style="color: red" Visible="false"></asp:Label></strong>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
