<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Employee.master" AutoEventWireup="true" CodeFile="Form16.aspx.cs" Inherits="EmployeePortal_Form16" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <asp:UpdatePanel ID="updatemain" runat="server">
        <ContentTemplate>
            <section class="medailsection">
                <div class="main-section">
                    <!-- pavan extra main div -->
                    <div class="main-section_inner">

                        <div class="section-middle">
                            <!-- pavan extra sub-div 2 -->
                            <div class="middlecontent">
                                <div class="heading_sectionm">
                                    <!-- <h5 class="hr">फॉर्म 16 सूची / Form 16 List</h5> -->
                                    <h2 class="hr">फॉर्म 16 सूची / Form 16 List</h2>
                                </div>
                                <div id="divCircularList" runat="server">
                                     <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;" Text="No Data Found"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>
        </ContentTemplate>
    </asp:UpdatePanel>
    <script>
        $(document).ready(function () {
            $(document).on("click", ".document", function () {
                $filename = $(this).attr("data-file");
                $document_name = $(this).attr("data-document");
                window.open(window.location.origin+"/app/EmployeePortal/DocumentHandler.ashx?filename=" + $filename +"&DocumentName="+$document_name);
            })
        })
    </script>
</asp:Content>

