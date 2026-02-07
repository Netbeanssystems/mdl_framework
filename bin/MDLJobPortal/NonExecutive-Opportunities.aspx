<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="NonExecutive-Opportunities.aspx.cs" Inherits="MDLJobPortal2016_NonExecutive_Opportunities" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
        function CheckOtherIsCheckedByGVID(spanChk) {
            var IsChecked = spanChk.checked;
            if (IsChecked) {
                spanChk.parentElement.parentElement.style.backgroundColor = '#EAEAEA';
                spanChk.parentElement.parentElement.style.color = 'green';
            }

            var CurrentRdbID = spanChk.id;
            var Chk = spanChk;
            Parent = document.getElementById("<%=gd_viewjob_list.ClientID%>");
            var items = Parent.getElementsByTagName('input');

            for (i = 0; i < items.length; i++) {

                if (items[i].id != CurrentRdbID && items[i].type == "radio") {
                    if (items[i].checked) {
                        items[i].checked = false;
                        items[i].parentElement.parentElement.style.backgroundColor = 'grey'
                        items[i].parentElement.parentElement.style.color = 'black';
                    }

                }

            }

        }
    </script>



    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">Non - Executive Online Recruitment System
                  <div class="dashsearch">
            <asp:TextBox ID="txtSearch" runat="server" width="200px" Height="20px" ></asp:TextBox>
                    <asp:Button ID="btnSearch" runat="server" Text="Search"   CssClass="button"  OnClick="btnSearch_Click" />
        </div>

            </div><span style="float:right;text-decoration:underline;display:none;"><strong><a href="Login.aspx?msg=n">Back</a></strong></span>
            <div>
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
            </div>
            <div>
                <asp:GridView ID="gd_viewjob_list" Width="100%" class="joblist colored-table" Style="border-color: #ccc;"
                    CellPadding="8" runat="server" AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd">
                    <Columns>
                        <asp:TemplateField HeaderText="#" HeaderStyle-HorizontalAlign="Center">
                            <ItemStyle HorizontalAlign="Center" />
                            <ItemTemplate>
                                <asp:RadioButton ID="rbtnSelect" runat="server" onclick="javascript:CheckOtherIsCheckedByGVID(this);" />
                                <asp:Label ID="lblJobId" runat="server" Text='<%#Eval("Id") %>' Visible="false"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Name of the Post">
                            <ItemStyle HorizontalAlign="Center" />
                            <ItemTemplate>
                                <asp:Label ID="lblJobName" runat="server" Text='<%#Eval("Job_title") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Adv Ref No">
                            <ItemStyle HorizontalAlign="Center" />
                            <ItemTemplate>
                                <asp:Label ID="lblAdvertisement_no" runat="server" Text='<%#Eval("Advertisement_no") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Last Date of Application">
                            <ItemStyle HorizontalAlign="Center" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_last_date" runat="server" Text='<%# string.Format("{0:dd MMM yyyy} upto {1:HH:mm}",Eval("Last_date_apply"),Eval("Last_date_apply")) %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <div class="clear"></div>
                <div id="paging" runat="server">
                    <div class="table_pagination">
                        <div style="float: left;">
                            <asp:Button ID="btn_Eligibility" runat="server" class="button" Text="View Eligibility Criteria" OnClick="btn_Eligibility_Click" />&nbsp;&nbsp;&nbsp;
                        </div>
                        <asp:LinkButton ID="lbtnFirst" CssClass="prev" runat="server" CausesValidation="false"
                            OnClick="lbtnFirst_Click">First</asp:LinkButton>
                        <asp:LinkButton ID="lbtnPrevious" CssClass="prev" runat="server" CausesValidation="false"
                            OnClick="lbtnPrevious_Click"> &lt;&lt; </asp:LinkButton>
                        <asp:DataList ID="dlPaging" runat="server" RepeatDirection="Horizontal" OnItemCommand="dlPaging_ItemCommand"
                            OnItemDataBound="dlPaging_ItemDataBound">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkbtnPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>'
                                    CommandName="Paging" CssClass="active" Text='<%# Eval("PageText") %>'></asp:LinkButton>
                            </ItemTemplate>
                        </asp:DataList>
                        <asp:LinkButton ID="lbtnNext" runat="server" CssClass="next" CausesValidation="false"
                            OnClick="lbtnNext_Click"> &gt;&gt; </asp:LinkButton>
                        <asp:LinkButton ID="lbtnLast" runat="server" CssClass="next" CausesValidation="false"
                            OnClick="lbtnLast_Click">Last</asp:LinkButton>
                    </div>
                    <br />
                    <asp:Label ID="lblPageInfo" Visible="false" runat="server"></asp:Label>
                </div>

                <div class="clear"></div>


            </div>
        </div>
    </div>
</asp:Content>

