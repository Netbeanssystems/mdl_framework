<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="pension-details.aspx.cs" Inherits="OnlinePortal_pension_details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">Pension Details</div>
            <div class="content-grid accordian-wrapper master-pages">
                <div class="boxxx" id="RegForm" runat="server">
                    <ul>
                        <li>
                            <label>Pension ID</label>
                            <asp:Label ID="lblPensionID" runat="server" MaxLength="20" CssClass="txtWidth"></asp:Label>
                        </li>

                        <li runat="server" visible="false">
                            <label>Corpus Amount</label>
                            <asp:Label ID="lblCorpusAmount" runat="server" MaxLength="20" CssClass="txtWidth"></asp:Label>
                        </li>
                        <li runat="server" visible="false">
                            <label>Annuity Amount</label>
                            <asp:Label ID="lblAnnuityAmount" runat="server" MaxLength="20" CssClass="txtWidth"></asp:Label>
                        </li>
                        <li runat="server" visible="false">
                            <label>Current Rate of Interest</label>
                            <asp:Label ID="lblCurrentRateOfInterest" runat="server" MaxLength="20" CssClass="txtWidth"></asp:Label>
                        </li>
                    </ul>
                </div>
            </div>
        </div>
    </div>
</asp:Content>


