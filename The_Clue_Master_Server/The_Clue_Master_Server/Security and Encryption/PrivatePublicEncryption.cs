using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Xml;

namespace The_Clue_Master_Server
{
    class PrivatePublicEncryption
    {
        private static RSACryptoServiceProvider csp = new RSACryptoServiceProvider(2048);



        private static RSAParameters _privateKey;

        private static RSAParameters _publicKey;

        [Obsolete]
        public static void InitializePrivateKey()
        {
            XmlDocument privateKeyXmlDoc = new XmlDocument();
            privateKeyXmlDoc.Load("C:\\Repo\\XML PrivateKey Publick Key Sensitive\\Master Server Attempt\\Private Key.xml");


            XmlNode privateKey = privateKeyXmlDoc.SelectSingleNode("/RSAParameters");

            csp.FromXmlString(privateKey.OuterXml);

            _publicKey = csp.ExportParameters(false);

            _privateKey = csp.ExportParameters(true);
        }


        public static string Decrypt(string cypher)
        {
            var dataBytes = Convert.FromBase64String(cypher);

            csp.ImportParameters(_privateKey);

            var plainText = csp.Decrypt(dataBytes, false);

            return Encoding.Unicode.GetString(plainText);
        }
    }
}
