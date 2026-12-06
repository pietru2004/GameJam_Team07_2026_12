using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class NPC : MonoBehaviour
{
    public NPCDialogue dialogueData;
    public DialogueController dialogueUI;
    [SerializeField]private GameObject canTalkFlag= null;
    private bool isTyping = false;
    private int index = 0;
    public bool dialogueActive = false;
    public bool isCollectible = false;
    private void Start()
    {
        dialogueUI = DialogueController.Instance;
    }
    public bool CanInteract() {
        return !dialogueActive;
    }
    private bool playerDetected = false;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canTalkFlag.SetActive(true);
            playerDetected = true;
        }
    }

    public void OnTriggerExit(Collider other)
    {
        playerDetected = false;
        canTalkFlag.SetActive(false);
        EndDialogue();

    }
    void Update()
    {
        
        if (playerDetected && Input.GetKeyDown(KeyCode.E)) {
            Interact();
        }
    }    
    public void Interact() {
        if (dialogueData == null) {
            return; 
        }
        if (dialogueActive) {
            NextLine();
        }
        else StartDialogue();
    }
    void StartDialogue()
    {
        dialogueActive = true;
        index = 0;
        dialogueUI.SetNPCInfo(dialogueData.npcName);
        dialogueUI.ShowDialogue(true);
        if (isCollectible) dialogueUI.ShowName(false);
        else dialogueUI.ShowName(true);
        StartCoroutine(TypeLine());
    }
    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueUI.SetDialogueText("");
        foreach (char letter in dialogueData.dialogueLines[index]) {
            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text += letter);
            yield return new WaitForSeconds(dialogueData.delay);
        }
        isTyping = false;
        if (dialogueData.autoProgress.Length > index && dialogueData.autoProgress[index]) { 
        yield return new WaitForSeconds(dialogueData.delay);
         NextLine();
        }
    }

    void NextLine() {
        if (isTyping) {
            StopAllCoroutines();
            dialogueUI.SetDialogueText(dialogueData.dialogueLines[index]);
            isTyping = false;
        }
        else if (++index < dialogueData.dialogueLines.Length) {
            StartCoroutine(TypeLine());
        }
        else EndDialogue();

    }
    public void EndDialogue() {
        StopAllCoroutines();
        index = 0;
        dialogueActive = false;
        dialogueUI.SetDialogueText("");
        dialogueUI.ShowDialogue(false);
    }
}
