using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using UnityEngine;

public class PasswordEncryption : ClientBehaviour
{
    public static PasswordEncryption instance;


    private  RSACryptoServiceProvider csp = new RSACryptoServiceProvider(2048);


    private RSAParameters _publicKey;
    public override void Awake()
    {
        base.Awake();
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
        }
        else if (instance != this)
        {
            Debug.Log("Instance already exists, destroying object!");
            Destroy(this);
        }


        XmlNode publicKey = GetKeyFromXml();

        csp.FromXmlString(publicKey.OuterXml);

        _publicKey = csp.ExportParameters(false);
    }

    private static XmlNode GetKeyFromXml()
    {
        TextAsset xmlTextAsset = Resources.Load<TextAsset>("Public Key");
        XmlDocument publicKeyXml = new XmlDocument();
        
        publicKeyXml.LoadXml(xmlTextAsset.text);

        XmlNode publicKey = publicKeyXml.SelectSingleNode("/RSAParameters");
        return publicKey;
    }

    public  string EncryptUsingPublicKey(string password)
    {
        csp.ImportParameters(_publicKey);

        var data = Encoding.Unicode.GetBytes(password);

        var cypher = csp.Encrypt(data, false);

        return Convert.ToBase64String(cypher);
    }
}
