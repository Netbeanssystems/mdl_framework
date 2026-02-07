<%@ Page Title="PRP : Online Portal for Retired Employees" Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="PRP.aspx.cs" Inherits="OnlinePortal_PRP" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="div_All" runat="server" visible="true">
        <div class="title-grid">
            PRP
        </div>
        <div class="content-grid accordian-wrapper master-pages">
            <h2 data-id="basic-info" class="accordian-heading">PRP</h2>
            <div class="accordian-content" id="datetails" runat="server">
                <div>
                    <span id="spn_PRP" runat="server" visible="false" class="spn-text"><strong><a id="href_PRP" runat="server" target="_blank">Click Here </a>to View PRP Files.</strong> </span>
                     <span id="spn_doc_not_available" runat="server" visible="false" class="spn-text"><strong>PRP not uploaded. Please contact MDL HR Dept.</strong> </span>
                </div>
            </div>
        </div>
    </div>

    <style>
        span.spn-text {
            font-size: large;
        }
    </style>
</asp:Content>
