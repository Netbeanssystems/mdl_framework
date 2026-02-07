<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PEME.aspx.cs" Inherits="MDLJobPortal2016_PEME" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
    <head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Job Application :: Job Portal :: Mazagon Dock Limited</title>
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>
    <script type="text/javascript" src="js/jquery.tools.min.js">
      
    </script>
    <link href="css/blockDate.css" rel="stylesheet" type="text/css" />
    <script src="js/Extension.min.js" type="text/javascript"></script>
    </head>
    <body>
    <!--#include file="inc/header.asp" --> 
    <!--#include file="inc/menu.asp" -->
    <div class="container_16">
      <div class="grid_16">
        <form id="form1" runat="server">
          <div id="main-content">
            <div id="main-content-inner">
              <header>
                <div class="logo"> <a href="index.html"><img src="images/logo.jpg" alt=""></a> </div>
              </header>
              <div class="clearfix"></div>
              <div class="head-bott">
                <div class="right-cont">
                  <ul>
                    <li><strong>ANNEXURE - II</strong></li>
                    <li>मभा.स.-स.-अधिकारी भर्तीकभार भत् अननभभाग</li>
                    <li>HR – Executives Recruitment Section</li>
                  </ul>
                </div>
                <div class="clearfix"></div>
                <div class="datefo"><strong>दिनांक : Date</strong> :
                  <input type="text" />
                </div>
              </div>
              <div class="clearfix"></div>
              <div class="chefmediwrap">
                <div class="chefmed-left">
                  <h1>मुख्य चिकित्सा अधिकारी <span>CHIEF MEDICAL OFFICER</span></h1>
                  <div class="middle-cont">
                    <ul>
                      <li><strong>विषय : पूर्वरोजगार चिकित्सा जाँचि</strong></li>
                      <li><strong>Subject : Pre Employment Medical Examination</strong></li>
                    </ul>
                  </div>
                </div>
                <div class="right-cont">
                  <ul>
                    <li>उम्मीदवार अपना पासपोर्ट परिमाण रंगीत छायाचित्र यहाँ चिपकाए</li>
                    <li>Candidate to paste recent passport size colour photograph here</li>
                    <li>मा.सं. अधिकारी द्वारा प्रमाणित</li>
                    <li>Attested by HR Executive</li>
                  </ul>
                </div>
              </div>
              <div class="clearfix"></div>
              <div class="midwrap">
                <ol type="1">
                  <li>
                    <label>विज्ञापन संदर्भ क्र.: Advertisement Reference No.:</label>
                    <input type="text">
                  </li>
                  <li>
                    <label>धिकारी भर्तीिजभापन सिभ क्र.: Advertisement Reference No.:</label>
                    <input type="text">
                  </li>
                  <li>
                    <label>रजिस्ट्रेशन क्र.: Registration No.:</label>
                    <input type="text" />
                  </li>
                  <li>
                    <label>पूरा नाम (बड़े अक्षरों में) : Name in full (in block letters):</label>
                    <input type="text">
                  </li>
                  <li>
                    <label>पिता/ पति का नाम : Father's/ Husband's Name: </label>
                    <input type="text">
                  </li>
                  <li>
                    <label>पता : Address:</label>
                    <input type="text">
                  </li>
                  <li>
                    <label>जन्म दिनांक : Date of Birth:</label>
                    <table cellpadding="0" cellpadding="0" border="0" class="dateformate">
                    <tr>
                      <td><input type="text" placeholder="d"/></td>
                      <td><input type="text" placeholder="d"/></td>
                      <td><input type="text" placeholder="m"/></td>
                      <td><input type="text" placeholder="m"/></td>
                      <td><input type="text" placeholder="y"/></td>
                      <td><input type="text" placeholder="y"/></td>
                      <td><input type="text" placeholder="y"/></td>
                      <td><input type="text" placeholder="y"/></td>
                    </tr>
                    </table>
                  </li>
                  <li>
                    <label>लिंग : Sex :</label>
                    <span class="radiocon">
                    <input type="radio" name="gender" value="male" checked/>
                    पुरुष Male
                    <input type="radio" name="gender" value="female"/>
                    स्त्री female</span></li>
                  <li>
                    <label>Photo Identity verified :</label>
                    <input type="text">
                  </li>
                </ol>
              </div>
              <div class="clearfix"></div>
              <div class="bottsig">
                <div class="sig">
                  <ul>
                    <li>
                      <input type="text" />
                    </li>
                    <li>(उम्मीदवार का हस्ताक्षर)</li>
                    <li>(Signature of Candidate)</li>
                    <li>दिनांक: Date:
                      <input type="text" />
                    </li>
                    <li><input type="text" /></li>
                    <li>(मा.सं. अधिकारी का हस्ताक्षर)</li>
                    <li>(Signature of HR Executive)</li>
                  </ul>
                </div>
              </div>
              <div class="clearfix"></div>
              <div class="medicalhistorywap">
                <h2><strong>चिकित्सा इतिहास घोषणा MEDICAL HISTORY DECLARATION</strong></h2>
                <ol>
                  <li>
                    <label>सुविचारित पद : Post considered for : </label>
                    <input type="text" />
                  </li>
                  <li>
                    <label>रजिस्ट्रेशन क्र .: Registration No .: </label>
                    <input type="text" />
                  </li>
                  <li>
                    <label>पूरा नाम (बड़े अक्षरों में) 3. Name in full (in block letters) : </label>
                    <input type="text" />
                  </li>
                  <li>
                    <label>पिता/ पति का नाम : Father's/ Husband's Name : </label>
                    <input type="text" />
                  </li>
                  <li>
                    <label>जन्म दिनांक : Date of Birth : </label>
                    <input type="text" />
                  </li>
                </ol>
                <div class="clearfix"></div>
                <h3><strong>A. व्यक्तिगत इतिहास PERSONAL HISTORY</strong></h3>
                <p><strong>क्या आपको पहले या अभी निम्नलिखित शिकायतो/ बीमारियो मे से कोई हो तो उसका विवरण दिजीयें ।</strong> Have you ever had or do you now have any of the following complaints/ diseases. If yes, give details:-</p>
                <div class="tabelwrap">
                  <table cellpadding="0" cellpadding="0" border="0">
                  <tr>
                    <th></th>
                    <th></th>
                    <th>हाँ Yes</th>
                    <th>नहीं No</th>
                  </tr>
                  <tr>
                    <td width="2%">1</td>
                    <td width="80%">लगातार सिरदर्द Frequent Headaches/ मूर्छा दौरा Fainting Spells</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">2</td>
                    <td width="80%">कोई दृष्टिगत दोष Any defects in Vision/ कलर विजन Colour Vision</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">3</td>
                    <td width="80%">उच्च रक्तदाब High Blood Pressure</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">4</td>
                    <td width="80%">दिल की बीमारियाँ (इश्चेमिक/ रियूमैटिक/ कोंजेनिटल)<br/>
                      Heart Diseases (Ischemic/ Rheumatic/ Congenital) </td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">5</td>
                    <td width="80%">सिने मे दर्द Chest Pain/ श्वास की कमी Shortness of Breath</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">6</td>
                    <td width="80%">दमा Asthma/ फेफड़े की टी बी TB of Lung</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">7</td>
                    <td width="80%">जोड़ों का दर्द Joint Pains/ आर्थेराइटिस Arthritis/रियूमैटीजम Rheumatism</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">8</td>
                    <td width="80%">हर्निया Hernia/ हायड्रोसिल Hydrocele/ बवासीर Fissure</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">9</td>
                    <td width="80%">श्रवण संक्रमन Ear Infections</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">10</td>
                    <td width="80%">टायफोइड Typhoid/ मलेरिया Malaria/ दस्त Dysentry</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">11</td>
                    <td width="80%">मधुमेह Diabetes/ एंडोक्रिनोलोजिकल बीमारी / Endocrinological Disease</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">12</td>
                    <td width="80%">मूत्र Urinary/ किडनी की बीमारी Kidney Disease</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">13</td>
                    <td width="80%">मूर्छा Fits/ Convulsions</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">14</td>
                    <td width="80%">Chronic Neck Pain/ Low Back ache</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">15</td>
                    <td width="80%">पेपीक अल्सर Peptic Ulcer/ एसिडिटि Acidity</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">16</td>
                    <td width="80%">यौनरोग Venereal Disease</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">17</td>
                    <td width="80%">विगत दुर्घटना Past Accidents</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">18</td>
                    <td width="80%">विगत शल्यक्रिया Past Operations</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">19</td>
                    <td width="80%">मनोवैPsychological/ साईकियाट्रीक डीसआर्डरPsychiatric Disorder</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">20</td>
                    <td width="80%">Skin Disease</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">21</td>
                    <td width="80%">Kidney Stones</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td width="2%">22</td>
                    <td width="80%">Liver Disease – Cirrhosis of the Liver, Jaundice, Hepatitis…</td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                    <td width="9%" align="center"><input type="checkbox" /></td>
                  </tr>
                  <tr>
                    <td colspan="4" style=" border-collapse:collapse; padding:0; border:none;">
                    	<table width="100%" border="0" cellpadding="0" cellspacing="0">
                            <tr>
                                <td>23</td>
                                <td width="100%" class="lastque">Remarks and Additional Information (if any)</td>
                            </tr>
                            <tr>
                            	<td colspan="2"><textarea></textarea></td>
                            </tr>
                    	</table>
                    </td>
                  </tr>
                  </table>
                </div>
              </div>
              <div class="clearfix"></div>
              <div class="third">
              	 <h3>B. FAMILY HISTORY (Mother/ Father/ Brother/ Sister)</h3>
                <p>Any history in the family in respect of Asthma, Diabetes, Heart attacks, Allergies, Cancers, Kidney Stones, Convulsions – If Yes, please give details:</p>
              	<textarea></textarea>
              </div>
              <div class="clearfix"></div>
              <div class="four">
                <p><strong>C .</strong>"I hereby declare that the information furnished as above is true and correct to the best of my knowledge and in the event the same is found to be not true or incorrect or misleading at any point of time later, I shall be liable for strict disciplinary action under the Service Rules applicable to me, which may even result into termination of my employment with the Company."</p>
              </div>
              <div class="clearfix"></div>
              <div class="bottcont">
              	<ul>
                	<li><label>दिनांक Date : </label><input type="text" /></li>
                    <li style="text-align:right;"><label>उम्मीदवार का हस्ताक्षर </label><label>Candidate's Signature :</label><input type="text" /></li>
                </ul>
              </div>
            </div>
          </div>
        </form>
      </div>
    </div>
    <!--#include file="inc/footer.asp" -->
</body>
</html>
