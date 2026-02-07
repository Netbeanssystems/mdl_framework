<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="Last_month_salary.aspx.cs" Inherits="OnlinePortal_Last_month_salary" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div id="div_All" runat="server" visible="true">
        <div class="title-grid">
            Last Month Salary
        </div>
        <div class="content-grid accordian-wrapper master-pages">
            <h2 data-id="basic-info" class="accordian-heading">Last Month Salary</h2>
            <div class="accordian-content" id="datetails" runat="server">
                <div>
                    <span id="spn_last_month_salary" runat="server" visible="false" class="spn-text"><strong><a id="href_last_month_salary" runat="server" target="_blank">Click Here </a>to View Last Month Salary Slip.</strong> </span>
                     <span id="spn_doc_not_available" runat="server" visible="false">Last Month Salary Slip not uploaded. Please contact MDL HR Dept.</span>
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
