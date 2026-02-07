<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="View_Eligibility.aspx.cs" Inherits="MDLJobPortal2016_View_Eligibility" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">पात्रता / Eligibility</div>
            <div class="mdlcontentborders">
                <div class="divmainpost">
                    <h2>
                        <asp:Label ID="lblJobTitle" runat="server"></asp:Label>
                    </h2>
                    <ul class="listStyle">
                        <li>
                            <label>अनिवार्य शैक्षिक योग्यता / Mandatory Education Qualification: </label>
                            <span>
                                <asp:Label ID="lblQualiRequired" runat="server"></asp:Label>
                            </span></li>
                        <li id="liperc" runat="server">
                            
                            <asp:Label ID="lblminPerc" runat="server" style="width: 26%;"><strong>न्यूनतम प्रतिशत अपेक्षित / Minimum % required:</strong></asp:Label>
                            <span style="width: 26%;">
                                <div id="divMinimumPer" runat="server"></div>
                            </span></li>
                        <li>
                            <label> आवश्यक कार्य अनुभव (<asp:Label ID="lblExpRe1" runat="server"></asp:Label>) तक /  No. of Years of Work Experience Required as on (
                    <asp:Label ID="lblExpRe" runat="server"></asp:Label>
                                ) : </label>
                            <span>
                                <asp:Label ID="lblWorkExp" runat="server"></asp:Label>
                                   <asp:Label ID="lblNoOfYears" runat="server" Visible="false"></asp:Label>
                            </span></li>
                        <li>
                            <label>जॉब की शर्त / Job Requirement: </label>
                            <span>
                                <asp:Label ID="lblJobRequirement" runat="server"></asp:Label>
                            </span></li>
                     <%--   <li>
                            <label>
                              
                            </label>
                            <span>
                             
                            </span></li>--%>


                        <li>
                            <label>
                             अधिकतम आयु सीमा (<asp:Label ID="lblUpperAgeLimitAsOn1" runat="server"></asp:Label>) तक / Upper Age Limit as on (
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
                                        <label>सामान्य उम्मीदवार / General Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblGeneralCandidate" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <div id="divOBC" runat="server" visible="false">
                                    <li>
                                        <label>ओबीसी उम्मीदवार / OBC Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblOBC" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <div id="divsc" runat="server" visible="false">
                                    <li>
                                        <label>एससी उम्मीदवार / SC Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblSC" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <div id="divst" runat="server" visible="false">
                                    <li>
                                        <label>एसटी उम्मीदवार / ST Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblST" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <%------%>
                                <div id="divEws" runat="server" visible="false">
                                    <li>
                                        <label>ईडब्लुएस उम्मीदवार / EWS Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblEWS" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <%------%>
                                <div id="divGenPWD" runat="server" visible="false">
                                    <li>
                                        <label>सामान्य पीडब्लूडी उम्मीदवार / General PWD Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblPWD" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <div id="divOBCPWD" runat="server" visible="false">
                                    <li>
                                        <label>ओबीसी पीडब्लूडी उम्मीदवार / OBC PWD Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblOBCPWD" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <div id="divSCPWD" runat="server" visible="false">
                                    <li>
                                        <label>एससी पीडब्लूडी उम्मीदवार / SC-PWD Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblSCPWD" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <div id="divSTPWD" runat="server" visible="false">
                                    <li>
                                        <label>एसटी पीडब्लूडी उम्मीदवार / ST-PWD Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblSTPWD" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>
                                <div id="divEWSPWD" runat="server" visible="false">
                                    <li>
                                        <label>ईडब्लुएस पीडब्लूडी उम्मीदवार / EWS-PWD Candidates: </label>
                                        <span>
                                            <asp:Label ID="lblEWSPWD" runat="server"></asp:Label>
                                            Years
                                        </span></li>
                                </div>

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
                            <label><a id="a_Advertisement" target="_blank" runat="server">विस्तृत विज्ञापन के लिए यहाँ क्लिक करें / Click here for detailed advertisement</a></label>
                        </li>
                    </ul>
                    <div>
                        <asp:HiddenField ID="hf_idvalue" runat="server" />
                        <asp:HiddenField ID="hfExclusivePwd" runat="server" />
                        <asp:LinkButton CssClass="button" ID="lbtn_apply" runat="server" CommandArgument='<%# Eval("id")%>'
                            CommandName="Apply" OnClick="lbtn_apply_Click">अब आवेदन करें / Apply Now</asp:LinkButton>
                        <strong>
                            <asp:Label ID="lblApplied" runat="server" Text="You have already applied for this Job." Style="color: red" Visible="false"></asp:Label></strong>
                    </div>
                </div>
            </div>
        </div>
    </div>

 
</asp:Content>
