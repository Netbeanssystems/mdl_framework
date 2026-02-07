using System;
using System.Security;
using System.Security.Cryptography;  
using System.Text; 
using System.IO;

namespace Com.MDl.Services
{
	/// <summary>
	/// Summary description for Encryption.
	/// </summary>
	public partial class Encryption1
    {
        private static int encodeMax = 10;
        public Encryption1()
		{
			//
			// TODO: Add constructor logic here
			//
		}

		

        static byte[] Convert2ByteArray(string strInput)
        {

            int intCounter; char[] arrChar;
            arrChar = strInput.ToCharArray();

            byte[] arrByte = new byte[arrChar.Length];

            for (intCounter = 0; intCounter <= arrByte.Length - 1; intCounter++)
                arrByte[intCounter] = Convert.ToByte(arrChar[intCounter]);

            return arrByte;
        }

		#region EncryptData()
		/// <summary>
		/// Method :: EncryptData
		/// To encrypt Password
		/// </summary>
		/// <param name="strKey">Key</param>
		/// <param name="strData">Password</param>
		/// <returns></returns>
        /// 

        public string EncryptData(string strKey, string text)
        {
            string SifreEncoded = "";
            string strchar;
            int charvalue1;
            text = text.Trim();
            text = Microsoft.VisualBasic.Strings.StrReverse(text);
            text = text + Microsoft.VisualBasic.Strings.Space(encodeMax - text.Length);
            for (int i = 0; i < encodeMax; i++)
            {
                charvalue1 = Microsoft.VisualBasic.Strings.Asc(text.Substring(i, 1));
                charvalue1 = charvalue1 * (i + 1) + (i + 1) % 2;
                strchar = Microsoft.VisualBasic.Strings.Space(4 - charvalue1.ToString().Length) + charvalue1.ToString();
                strchar = strchar.Replace(" ", "0");
                SifreEncoded = SifreEncoded + strchar;
                System.Diagnostics.Debug.WriteLine(strchar);
                if ((i + 1) != encodeMax)
                {
                    SifreEncoded = SifreEncoded + "-";
                }
            }
            SifreEncoded = "{" + SifreEncoded + "}";
            return SifreEncoded;
        }     
		
		#endregion


        public string DecryptData(string strKey, string TextEncoded)
        {
            string SifreDecoded = "";
            string strchar;
            string charvalue;
            int charvalue1;
            TextEncoded = TextEncoded.Replace("{", " ");
            TextEncoded = TextEncoded.Replace("}", " ");
            TextEncoded = TextEncoded.Trim();
            for (int i = 0; i < encodeMax; i++)
            {
                charvalue = TextEncoded.Substring(((i + 1) - 1) * 5, 4);
                charvalue1 = Convert.ToInt32(charvalue) - (i + 1) % 2;
                charvalue1 = charvalue1 / (i + 1);
                strchar = new string(Microsoft.VisualBasic.Strings.Chr(charvalue1), 1);
                SifreDecoded = SifreDecoded + strchar;
            }
            SifreDecoded = Microsoft.VisualBasic.Strings.StrReverse(SifreDecoded);
            SifreDecoded = SifreDecoded.Trim();
            return SifreDecoded;
        }  
		
	}
}