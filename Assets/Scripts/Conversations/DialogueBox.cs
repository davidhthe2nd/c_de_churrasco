using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class DialogueBox : MonoBehaviour
{
    public static DialogueBox Instance;

    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text bodyText;
    [SerializeField] TextDatabase textDatabase;
    //typewriter text-like effect
    [SerializeField] float charsPerSecond = 30f;
    Coroutine typingRoutine;
    bool typing;
    int pageEnd;
    //Blinking Continue arrow
    [SerializeField] GameObject continueArrow;
    [SerializeField] float blinkInterval = 0.4f;
    //Typewriter sound
    [SerializeField] CharacterDatabase characterDatabase;
    [SerializeField] AudioSource audioSource;
    [SerializeField] int blipEvery = 2;
    CharacterData currentSpeaker;

    //darkness conversation event
    Action onClosed;

    InputAction aAction;
    List<DialogueLine> lines;
    int index;
    int openedFrame;

    void Awake() { 
        Instance = this;
        index = 0;
        aAction = InputSystem.actions.FindAction("GB/A");
        panel.SetActive(false);
    }
    public void StartConversation(string id, Action onClosed = null) {
        //controlling the game state during the dialogues
        GameState.Current = GameState.Mode.Dialogue;
        this.onClosed = onClosed;
        lines = textDatabase.GetConversation(id);
        if (lines == null) return;
        index = 0;
        openedFrame = Time.frameCount;
        panel.SetActive(true);
        ShowLine();
    }
    void ShowLine() {
        currentSpeaker = characterDatabase.Get(lines[index].speakerId);
        bodyText.text = lines[index].text;
        bodyText.pageToDisplay = 1;
        bodyText.ForceMeshUpdate();
        //calling the typewriter coroutine
        bodyText.maxVisibleCharacters = 0;
        if (typingRoutine != null) StopCoroutine(typingRoutine);
        typingRoutine = StartCoroutine(TypeLine());
    }
    void Update() {
        if (!panel.activeSelf) return;
        continueArrow.SetActive(!typing && Mathf.Repeat(Time.time, blinkInterval * 2) < blinkInterval);
        if (Time.frameCount == openedFrame) return;
        if (!aAction.WasPressedThisFrame()) return;
        if (typing)
        {
            StopCoroutine(typingRoutine);
            bodyText.maxVisibleCharacters = pageEnd;
            typing = false;
            return;
        }
        if (bodyText.pageToDisplay < bodyText.textInfo.pageCount)
        {
            bodyText.pageToDisplay++;
            typingRoutine = StartCoroutine(TypeLine());
            return;
        }
        index++;
        if (index < lines.Count) ShowLine();
        else Close();
    }
    void Close() {
        panel.SetActive(false);
        //controlling the game state during the dialogues
        GameState.Current = GameState.Mode.Exploring;
        GameState.dialogueClosedFrame = Time.frameCount;
        if (typingRoutine != null) StopCoroutine(typingRoutine);
        var callback = onClosed;
        onClosed = null;
        callback?.Invoke();
    }

    IEnumerator TypeLine()
    {
        typing = true;
        var page = bodyText.textInfo.pageInfo[bodyText.pageToDisplay - 1];
        pageEnd = page.lastCharacterIndex + 1;
        bodyText.maxVisibleCharacters = page.firstCharacterIndex;

        for (int i = page.firstCharacterIndex + 1; i <= pageEnd; i++)
        {
            bodyText.maxVisibleCharacters = i;
            if (currentSpeaker != null && currentSpeaker.blip != null && i % blipEvery == 0)
            {
                audioSource.pitch = currentSpeaker.blipPitch;
                audioSource.PlayOneShot(currentSpeaker.blip);
            }
            yield return new WaitForSeconds(1f / charsPerSecond);
        }
        typing = false;
    }

    [ContextMenu("Test intro")]
    void TestIntro() => StartConversation("intro");
}