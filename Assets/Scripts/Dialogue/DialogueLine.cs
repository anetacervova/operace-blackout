using System;
using UnityEngine;

[Serializable]
public class DialogueLine
{
    public string characterName;
    [TextArea(2, 5)]
    public string text;
    public Sprite characterSprite;
}
