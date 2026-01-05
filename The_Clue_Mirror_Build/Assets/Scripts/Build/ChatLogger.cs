using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChatLogger : MonoBehaviour
{
    public static ChatLogger instance;


    string filename = "";

    private void Awake()
    {
        string[] args = System.Environment.GetCommandLineArgs();
        bool foundArgument = false;
        for (int i = 0; i < args.Length; i++)
        {

            if (args[i] == "-MirrorBuild")
            {
                foundArgument = true;
            }
        }
        if (!foundArgument)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    public void LogChat(string logString)
    {
        if (filename == "")
        {
            string d = System.Environment.GetFolderPath(
                System.Environment.SpecialFolder.Desktop) + "/YOUR_LOGS";
            System.IO.Directory.CreateDirectory(d);
            string dateTimeString = DateTime.Now.ToString();
            filename = d + "/log-" + dateTimeString + ".txt";
        }
        try { System.IO.File.AppendAllText(filename, logString + "\n"); }
        catch { }
    }
}
