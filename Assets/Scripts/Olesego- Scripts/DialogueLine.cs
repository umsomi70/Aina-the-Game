 using System;
using UnityEngine;

[Serializable]
public class DialogueLine
{
    public string npcName;
    [TextArea(2, 5)]
    public string text;
}