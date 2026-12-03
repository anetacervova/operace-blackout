
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewDialogue", menuName = "Operace Blackout/Dialogue")]
public class DialogueData : ActivityData
{
    public List<DialogueLine> lines = new List<DialogueLine>();
}
