<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="true" CodeFile="job.aspx.cs" Inherits="job" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
<title>Job :: Job Portal :: Mazagon Dock Limited</title>
<link href="css/mdl.css" rel="stylesheet" type="text/css" />
<script type="text/javascript" src="js/jquery.min.js"></script>
<link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
<script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
<script type="text/javascript" language="javascript">
        //Disable right click script III- By Renigade (renigade@mediaone.net)
        //For full source code, visit http://www.dynamicdrive.com

        var message = "";
        ///////////////////////////////////
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if
        (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers)
        { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>
    <script type="text/javascript">
        //Added a new JavaScript inorder to Land on new pop up window of Terms and condition and called on linkbutton id 'lbtn_apply'
        //Added by Umang Patel in order to resolve issue.(Q)
        function popwin() {
            retVal = window.open("Terms_and_conditions.aspx", 'Show Popup Window', 'height=550,width=650,resizable=yes,modal=yes');
            retVal.focus();
        }
    </script>
<script type="text/javascript" src="js/jquery.tools.min.js"></script>
</head>
<body>
<!--#include file="inc/header.asp" -->
<!--#include file="inc/menu.asp" -->
<div class="container_16">
      <div class="grid_16">
<form id="form1" runat="server">
  <div id="main-content">
    <div id="main-content-inner">
		<div class="title-grid" id="details_job" runat="server"> Jobs</div>
        <div>
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border:1px solid; padding:5px 15px; border-radius:5px; margin-bottom:10px; display:inline-block;"></asp:Label>
        </div>
        <div class="notes">
                <strong>Applicant may experience some difficulties using this application in IE6/ IE7/ IE8/ IE9. It
                    is recommended to use <a href="http://windows.microsoft.com/en-in/internet-explorer/downloads/ie"
                        target="_blank">IE10</a>+,<a href="https://www.google.com/chrome/" target="_blank"> Google
                            Chrome </a>,<a href="http://www.mozilla.org/en-US/firefox/" target="_blank"> Mozilla
                                firefox</a> browsers for better user experience. Allow the Pop-up of the browser by setting Turn Off Pop-up Blocker.</strong>
            </div>
        <div class="notes">
                <strong>Note: Only those applications will be accepted for further recruitment  process whose email id is validated by candidate. The applications with no validation of email id will not be considered for further recruitment  process even if application is submitted online before last date of JOB applied.</strong>
        </br>		
        <strong>      To print / download online submitted JOB Application form, click on Tab "CANDIDATE - FORM REPRINT".
                    JOB Application form can be print / download only on or before Last Date of Applied Job and Only if email is validated.</strong>
            </div>
      
        <div class="content-grid accordian-wrapper master-pages">
        <asp:GridView ID="gd_viewjob_list" Width="100%" class="" runat="server" Cellspacing="0" Cellpadding="0" Border="0" AutoGenerateColumns="False" ShowHeader="False" OnRowCommand="gd_viewjob_list_RowCommand" OnRowDataBound="gd_viewjob_list_RowDataBound">
          <Columns>
          <asp:TemplateField>
            <HeaderTemplate> </HeaderTemplate>
            <ItemTemplate>
              <div class="accordian-content" style="border:0; padding:0; margin-bottom:20px;">
                  <table width="100%" border="1" cellpadding="10" bordercolor="#cccccc" cellspacing="0" class="colored-table" style="border-collapse:collapse;">
                    <tr>
                      <th class="joblistbullet" align="left" colspan="2"><asp:Label ID="Label1" runat="server" Text='<%# Eval("id")%>' Visible="false"></asp:Label>
                        Adv Ref No :
                        <asp:Label ID="lbl_adv_no" runat="server" Text='<%#Eval("Advertisement_no") %>'></asp:Label>
                        . Post :
                        <asp:Label ID="lbl_job_desc" runat="server" Text='<%#Eval("Job_title") %>'></asp:Label>
                      </th>
                    </tr>
                    <tr>
                      <td align="left" colspan="2">&nbsp;&nbsp;
                        <asp:LinkButton ID="lbtn_apply" runat="server" CssClass="button" CommandArgument='<%# Eval("id")%>' CommandName="Apply" OnClientClick = "popwin();"> <!--Called new JavaScript added By Umang Patel -->Apply Now</asp:LinkButton>
                        <asp:Label ID="Advid" runat="server" Text='<%#Eval("Advertisement_no") %>' Visible="false"></asp:Label>
                        <asp:Label ID="Jobtitle" runat="server" Text='<%#Eval("Job_title") %>' Visible="false"></asp:Label>
                        <%-- <a href="job_application.aspx?Advid=<%#Eval("Advertisement_no") %>&Jobtitle=<%#Eval("Job_title") %>&Jobid=<%# Eval("id")%>">
                                                    Apply Now</a>--%>
                      </td>
                    </tr>
                    <tr class="jobdetails">
                      <td class="jobdate" width="50%" align="left" style="background:#f3f3f3;"> Job Post Date :
                         <asp:Label ID="lbl_job_date" runat="server" Text='<%# string.Format("<strong>{0:dd MMM yyyy} from {1:HH:mm}</strong>",Eval("Job_post_date"),Eval("Job_post_date")) %>'></asp:Label>
                      </td>
                      <td class="jobdate" width="50%" align="left"  style="background:#f3f3f3;"> Last Date To Apply :
                        <asp:Label ID="lbl_last_date" runat="server" Text='<%# string.Format("<strong>{0:dd MMM yyyy} upto {1:HH:mm}</strong>",Eval("Last_date_apply"),Eval("Last_date_apply")) %>'></asp:Label>
                      </td>
                    </tr>
                    <tr class="jobdetails">
                      <td class="jobdiscription" width="65%" colspan="2"><asp:Label ID="lbl_desc" runat="server" Text='<%#Eval("Job_overview") %>'></asp:Label>
                      </td>
                    </tr>
                    <tr class="jobdetails">
                      <td class="jobdiscription" width="65%" colspan="2"><a id="href_file" runat="server" target="_blank">
                        <asp:Label ID="lbl_file_name" runat="server" Text='<%#Eval("Upload_file_name") %>'
                                                        Visible="false"></asp:Label>
                        CLICK HERE FOR ADVERTISEMENT DETAILS</a> </td>
                    </tr>
                  </table>
              </div>
            </ItemTemplate>
          </asp:TemplateField>
          </Columns>
        </asp:GridView>
        <div class="clear"> </div>
        <table width="100%" border="0" cellspacing="0" cellpadding="0" id="paging" runat="server">
          <tr>
            <td align="left" valign="top"></td>
            <td align="right" valign="middle"><div class="table_pagination">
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
            </td>
          </tr>
        </table>
        </div>
    </div>
  </div>
</form>
</div>
</div>
<div class="clear"> </div>
<!--#include file="inc/footer.asp" -->
</body>
</html>
