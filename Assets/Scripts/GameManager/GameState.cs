using UnityEngine;

public static class GameState
{
    public enum Mode { 
        Exploring,
        Dialogue
    }

    public static Mode Current;
    public static int dialogueClosedFrame;
}
