using TMPro;
using UnityEngine;

public class DialogueController : MonoBehaviour
{
    public static DialogueController Instance { get; private set; }
    public GameObject dialoguePanel;
    public TMP_Text dialogueText, nameText;
    public GameObject NameImage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
    }
    public void ShowDialogue(bool show) {
        dialoguePanel.SetActive(show);
    }
    public void SetNPCInfo(string npcName) {
        nameText.text = npcName;
    }
    public void SetDialogueText(string text) {
        dialogueText.text = text;
    }
    public void ShowName(bool show) {
        NameImage.SetActive(show);
    }
}
