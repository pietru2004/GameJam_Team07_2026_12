using UnityEngine;

[CreateAssetMenu (fileName = "NewNPCDialogue", menuName = "NPC Dialogue")]
public class NPCDialogue : ScriptableObject
{
    public string npcName;
    public string[] dialogueLines;    
    public bool[] autoProgress;
    public float typeSpeed = 0.05f;

    public float delay = 1.5f;
}
