<%@ Page Language="C#" AutoEventWireup="true" CodeFile="job_declaration.aspx.cs" Inherits="MDLJobPortal2016_job_declaration" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="css/bootstrap.min.css" rel="stylesheet" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="js/bootstrap.min.js"></script>

<style type="text/css">
    #main-content {
        margin: 45px auto;
    }
</style>

    <script>
        function Confirm() {
            var value = document.getElementById("<%= chkDaclaration.ClientID %>").checked;
            if (value) {
                $('#myModal').modal('show');
            }
            else {
                alert("Accept Declaration of Candidate!!");
            }
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div id="main-content">
                <div id="main-content-inner">
                    <fieldset>
                        <legend>Declaration</legend>
                        <table width="100%" border="0" cellspacing="0" cellpadding="5">
                            <tr>
                                <td>
                                    <asp:CheckBox ID="chkDaclaration" runat="server" />
                                    I hereby certify that the above information furnished is correct to the best of
                                                    my knowledge and belief. I have not suppressed any material fact or factual information.
                                                    I also declare that if I do not satisfy the eligibility criteria according to the
                                                    advertisement , my candidature will be rejected / services terminated even after
                                                    permanent employment without giving any notice or reasons thereof.
                                                    <br />
                                    <br />
                                    I hereby certify that I am satisfying the eligibility criteria for the post applied
                                                    in terms of the required criteria in respect of age, Educational Qualification,
                                                    Experience, etc.
                                </td>
                            </tr>
                        </table>
                        <div class="instructholds">
                            <ul class="btnhold">
                                <li>
                                    <asp:HiddenField ID="hf_idvalue" runat="server" />
                                    <button id="btnmodel" type="button" class="button-sub" data-toggle="modal" onclick="Confirm()">Accept</button>
                                </li>
                                <li>
                                    <asp:Button ID="btn_decline" runat="server" OnClick="btn_decline_click" CssClass="button-sub" Text="Decline" />
                                </li>
                            </ul>
                        </div>
                    </fieldset>
                </div>
            </div>
        </div>

        <!-- Modal -->
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                    </div>
                    <div class="modal-body">
                        <p>
                            Any modification in the Online Application form will not be possible after this stage.
Click <strong>EDIT</strong>  to modify the Application Form   OR   Click<strong> SUBMIT</strong>  for final submission of the Application Form.
                        </p>
                    </div>
                    <div class="modal-footer">
                        <asp:Button ID="btn_accept" runat="server" OnClick="btn_accept_click" CssClass="button-sub" Text="Submit" />
                        <asp:Button ID="btn_edit" runat="server" OnClick="btn_edit_click" CssClass="button-sub" Text="Edit" />

                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
