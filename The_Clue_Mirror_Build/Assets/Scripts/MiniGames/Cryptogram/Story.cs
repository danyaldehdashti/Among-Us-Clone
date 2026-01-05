using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Story : MonoBehaviour
{
    [Header(("StoryInformation"))]
    public List<TMP_Text> letterShow = new List<TMP_Text>();
    
    public List<string> trueLetter = new List<string>();
    
    public List<Button> buttons = new List<Button>();

    public int numberOfVague = 0;
}
