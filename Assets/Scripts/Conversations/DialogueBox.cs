using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DialogueBox : MonoBehaviour
{
    public static DialogueBox Instance;

    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text bodyText;
    [SerializeField] TextDatabase textDatabase;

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
    public void StartConversation(string id) {
        //controlling the game state during the dialogues
        GameState.Current = GameState.Mode.Dialogue;
        lines = textDatabase.GetConversation(id);
        if (lines == null) return;
        openedFrame = Time.frameCount;
        panel.SetActive(true);
        ShowLine();
    }
    void ShowLine() {
        bodyText.text = lines[index].text;
    }
    void Update() {
        if (!panel.activeSelf) return;
        if (Time.frameCount == openedFrame) return;
        if (!aAction.WasPressedThisFrame()) return;
        index++;
        if (index < lines.Count) ShowLine();
        else Close();
    }
    void Close() {
        panel.SetActive(false);
        //controlling the game state during the dialogues
        GameState.Current = GameState.Mode.Exploring;
        GameState.dialogueClosedFrame = Time.frameCount;
    }

    [ContextMenu("Test intro")]
    void TestIntro() => StartConversation("intro");
}