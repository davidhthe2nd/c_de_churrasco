using UnityEngine;

public static class GameState
{
    public enum Mode { 
        Exploring,
        Dialogue,
        Transition,
        Darkness,
        Ending
    }

    public static Mode Current;
    public static int dialogueClosedFrame;
}
