<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="true" CodeFile="Call_letter_written_test.aspx.cs"
    EnableEventValidation="false" Inherits="Call_letter_written_test" %>

    <!DOCTYPE html
        PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
    <html xmlns="http://www.w3.org/1999/xhtml">

    <head runat="server">
        <title>Job Application :: Job Portal :: Mazagon Dock Limited</title>
        <link href="css/mdl.css" rel="stylesheet" type="text/css" />
        <script type="text/javascript" src="js/jquery.min.js"></script>
        <script type="text/javascript" src="js/jquery.tools.min.js"></script>
        <script type="text/javascript" language="javascript">
            //Disable right click script III- 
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
            if (document.layers) { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
            else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
            document.oncontextmenu = new Function("return false")
        </script>
        <style type="text/css">
            body {
                width: 830px;
                text-align: justify;
                margin: 0 auto;
                line-height: 18px;
                padding: 0 20px;
                font-size: 16px;
            }

            h3 {
                margin-top: 12.0pt;
                margin-right: 0in;
                margin-bottom: 3.0pt;
                margin-left: 0in;
                page-break-after: avoid;
                font-size: 13.0pt;
                font-family: "Cambria", "serif";
            }
        </style>
    </head>

    <body style="width: 830px; text-align: justify; margin: 0 auto; line-height: 18px;
    padding: 0 20px;">
        <form id="form1" runat="server">
            <div id="divApplicantData" runat="server">
                <asp:Label ID="lbl_message" runat="server" Visible="true" />
                <br />
                <br />
                <br />
                <br />
                <br />
                <br />
                 
                <table border="0" width="100%" cellpadding="0" cellspacing="0">
                    <tr>
                        <td width="40%">
                            <asp:Label ID="lbl_advt_no" runat="server" />
                        </td>
                        <td align="center">
                        <h1 >Written Test Call Letter</h1>
                        </td>
                        <td align="right" width="40%">Date:
                            <asp:Label ID="lbl_dt_call" runat="server" />
                        </td>
                    </tr>
                </table>
                <p style="text-align: justify; line-height: 18px; margin: 4px 0;">
                    &nbsp;<br />
                    To,
                    <br />
                    <asp:Label ID="lbl_salutation" runat="server" />
                    <asp:Label ID="lbl_Candidate_full_name" runat="server" />
                    <br />
                    Roll No .&nbsp;&nbsp;
                    <asp:Label ID="lbl_roll_no" runat="server" />
                    <br />
                    <br />
                    Dear Sir/ Madam,
                    <br />
                <div style="padding-left: 60px;">
                   <h2> Subject: - Online test for
                    <asp:Label ID="lbl_job_post" runat="server" />
                    post.</h2>
                    <br />
                    Reference: - Advertisement No.
                    <asp:Label ID="lbl_advt_no_1" runat="server" />
                </div>
                <br />
                </p>
                <table border="1" width="100%" cellpadding="5" cellspacing="0">
                    <tbody>
                        <tr>
                            <th width="14%">
                                <strong>

                                    Date of Exam:</strong>
                            </th>
                            <td width="24%">
                                <strong>
                                    <asp:Label ID="lbl_date_written_test_1" runat="server" />
                                </strong>
                            </td>
                            <th width="14%">
                                <strong>

                                    Reporting time:</strong>
                            </th>
                            <td width="24%">
                                <strong>
                                    <asp:Label ID="lbl_reporting_time_1" runat="server" />*
                                </strong>
                            </td>
                            <td rowspan="4" width="24%" style="text-align: center;">
                                &nbsp;<br />
                                PLEASE PASTE YOUR<br />
                                RECENT PASSPORT SIZE PHOTOGRAPH HERE
                            </td>
                        </tr>
                        <tr>
                            <th>
                                <strong>
                                    <%--??? ??--%>
                                        Roll No.:</strong>
                            </th>
                            <td>
                                <asp:Label ID="lbl_roll_no_1" runat="server" />
                            </td>
                            <th>
                                <strong>
                                    <%--??--%>
                                        Post:</strong>
                            </th>
                            <td>
                                <asp:Label ID="lbl_job_post_1" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <th>
                                <strong>
                                    <%--???--%>
                                        Name:</strong>
                            </th>
                            <td>
                                <asp:Label ID="lbl_candidate_full_name_1" runat="server" />
                            </td>
                            <th>
                                <strong>
                                    <%--??????--%>
                                        Category:</strong>
                            </th>
                            <td>
                                <asp:Label ID="lbl_category_1" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <th>
                                <strong>
                                    <%--????? ????--%>
                                        Login ID:</strong>
                            </th>
                            <td>
                                <asp:Label ID="lbl_loginid_1" runat="server" />
                            </td>
                            <th>
                                <strong>
                                    <%--???????--%>
                                        Password:</strong>
                            </th>
                            <td>
                                <asp:Label ID="lbl_password_1" runat="server" />
                            </td>
                        </tr>
                    </tbody>
                </table>
                <table border="1" width="100%" cellpadding="5" cellspacing="0">
                    <tbody>
                        <tr>
                            <td rowspan="2" width="33%" valign="top">
                                <strong>

                                    Venue:</strong>&nbsp;&nbsp;&nbsp; <asp:Label ID="lbl_venue" runat="server">
                                </asp:Label><br /><br />
                                <strong>
                                    City:
                                </strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lbl_city" runat="server" />
                                <br /><br />
                                <strong>
                                    Address: </strong>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lbl_veneue_address_1_1" runat="server" />
                                <br />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lbl_venue_adddress_2_1" runat="server" />
                                <br />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lbl_venue_address_3_1" runat="server" />
                                <br />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Label ID="lbl_venue_address_4_1" runat="server" />

                            </td>
                            <td rowspan="2" width="34%" align="center" valign="bottom">
                                CANDIDATE&#39;S LEFT THUMB IMPRESSION<br />
                                (To be affixed in the presence of invigilator)
                            </td>
                            <td width="33%" align="center" valign="bottom">
                                &nbsp;<br />
                                <br />
                                CANDIDATE&#39;S SIGNATURE<br />
                                (To be signed in the presence of invigilator)
                            </td>
                        </tr>
                        <tr>
                            <td align="center" valign="bottom">
                                &nbsp;<br />
                                <br />
                                INVIGILATOR&#39;S SIGNATURE
                                <br />
                                (candidate signature and left thumb impression obtained in my presence and photograph
                                verified by me)
                            </td>
                        </tr>
                    </tbody>
                </table>
                <p style="text-align: justify; line-height: 18px; margin: 4px 0;">
                    With reference to your Application for the above recruitment, you are hereby admitted
                    provisionally to the online examination on the date and time at the venue mentioned
                    above. <strong><u>Please bring this call letter with your photograph affixed thereon,
                            currently valid Photo identity proof in original and a photocopy of the same ID
                            proof which you bring in original - THIS IS ESSENTIAL. Please hand over this call-letter
                            along with photocopy of photo identity proof duly stapled together to the invigilator.
                            Currently valid photo identity proof may be PAN Card/Passport/Driving License/Voter’s
                            Card/Bank Passbook with photograph/Photo Identity proof issued by a Gazetted Officer
                            on official letterhead /Photo Identity proof issued by a People’s Representative
                            on official letterhead/Valid recent Identity Card issued by a recognised
                            College/University/Aadhar
                            Card with a photograph/Employee ID/ Bar Council Identity card with photograph. Please
                            Note - Ration Card and E-aadhar Card will NOT be accepted as valid ID proof for
                            this examination.</u></strong> You must report at the examination venue
                    before the time as printed on this call-letter. Candidates reporting later than
                    the time mentioned above will not be allowed to appear for the online examination.
                    The candidates will not be allowed to leave the examination hall without the permission
                    of the test administrator.
                    <br /><br />
                    <strong>Important : Candidate coming without stipulated currently valid photo ID in original and
                        photo copy of the same ID proof which is bought in original will not be allowed to take the
                        test. Photo ID should be valid as on the day of exam.
                        *Late comers will not be allowed to take the test.</strong>
                </p>
                <div style="text-align: center">
                    <strong><u>INSTRUCTIONS</u></strong>
                </div>
                <!-- <p style="text-align: justify; line-height: 18px; margin: 4px 0;"> -->
                    <ul>
                    <li>1. The examination will be conducted online. You will be required to enter Login ID and Password
                    given above to enter the On-Line exam site. Please ensure that your Name and other details which
                    will subsequently appear on the screen are correct.</li><br />
                    <li>2. <strong>You are required to bring this call letter along with photo affixed thereon and currently
                        valid photo identity proof in original and photocopy of the photo identity proof. Please note
                        that your name as appearing on the call letter should exactly match the name as appearing on the
                        photo identity proof. Female candidates who have changed first/last/middle name post marriage
                        must take special note of this. If there is any mismatch between the name indicated in the Call
                        Letter and Photo Identity Proof you will not be allowed to appear for the exam. </strong></li>
                    <br />
                   <li> 3. A handout giving information about the type of examination has already been emailed to you on
                    your registered email id. Please read the handout carefully.</li>
                    <br />
                    <li>4. Candidates should put their Left Thumb Impression clearly and sign in the respective space
                    provided on the call-letter in the presence of the invigilator.</li>
                    <br />
                    <li>5. You must bring a ball point pen with you.</li>
                    <br />
                    <li>6. You are called for the on-line examination without verifying your personal details viz age,
                    qualification etc. with your certificates. Before appearing for the on-line examination, you must
                    ensure that you fulfill the eligibility criteria stipulated by the Organization in all respects.</li>
                    <br />
                    <li>7. Your responses (answers) will be analysed with other candidates to detect patterns of similarity
                    of right and wrong answers. If in the analytical procedure adopted in this regard, it is
                    inferred/concluded that the responses have been shared and scores obtained are not genuine/valid,
                    your candidature may be cancelled and/or the result withheld.</li>
                    <br />
                    <li>8. You must report at the examination venue before the time as printed on this call-letter.
                    Candidates arriving late will not be permitted to appear for the on-line examination.</li>
                    <br />
                   <li> 9. Use of books, notebooks, calculators, watch calculators, pagers, mobile phones etc. is not
                    permitted in this examination. Candidates are advised not to bring any of the banned items including
                    mobile phones/pagers to the venue of examination as safety arrangement cannot be assured. Any
                    candidate found resorting to any unfair means or malpractice or any misconduct while appearing for
                    the examination including giving/receiving help to/from any candidate during the examination will be
                    disqualified. The candidate should be vigilant to ensure that no other candidate is able to copy
                    from his/her answers.</li>
                    <br />
                   <li> 10. Any request for change of venue will not be entertained.</li>
                    <br />
                   <li> 11. <strong><u>You may please note that this call-letter does not constitute an offer
                            of employment.</u></strong></li>
                    <br />
                    <li>12. Any canvassing by or on behalf of the candidates or to bring political or other
                    outside influence with regard to their selection/recruitment shall be considered
                    as DISQUALIFICATION.</li>
                    <br />
                    <li>13. The possibility for occurrences of some problem in the administration of the
                    examination cannot be ruled out completely which may impact test delivery and/or
                    result from being generated. In that event, every effort will be made to rectify
                    such problem, which may include the conduct of another examination if considered
                    necessary. Decision of the test conducting body in this regard shall be final. Candidates
                    not willing to accept such change shall loose his/her candidature for this exam.</li>
                    <br />
                    <li>14. Anyone found to be disclosing, publishing, reproducing, transmitting, storing
                    or facilitating transmission and storage of test contents in any form or any information
                    therein in whole or part thereof or by any means verbal or written, electronic or
                    mechanical or taking away the papers supplied in the examination hall or found to
                    be in unauthorised possession of test content is likely to be prosecuted</li>
                    <br />
                    <li>15. Your candidature for this test is provisional and is subject to your fulfilling
                    the prescribed educational and other criteria (like Age, Experience, Percentage
                    of marks, Full time regular course, etc.) for the above post. In case, you are not
                    found to be eligible at a later stage of scrutiny, your candidature is liable to
                    be rejected.</li>
                    <br />
                    <li>16. Travelling Allowance (TA) will not be paid for candidates attending the
                    online written
                    test.</li>
                    <br />
                    <li>17. Candidates shortlisted on the basis of their performance in the written test
                    will be required to appear for a personal interview at MDL-Mumbai. List of shortlisted
                    candidates for Personal Interview will be hosted on MDL website <a
                        href="http://www.mazagondock.gov.in">
                        www.mazagondock.gov.in</a> under the head “Careers-&gt;Executives” on or before 18.04.2016.</li>
                    <br />
                </ul>
                <div style="width: 25%; float: left; text-align: right;">
                    <center>
                        (S. K. Dalal)<br />
                        Chief Manager (HR)
                    </center>
                </div>
            </div>
        </form>
    </body>

    </html>