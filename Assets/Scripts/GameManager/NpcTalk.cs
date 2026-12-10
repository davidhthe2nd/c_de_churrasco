using UnityEngine;

public class NpcTalk : MonoBehaviour, IInteractable
{
    [SerializeField] string conversationId;
    //Conversation used after game advancing event conversation
    [SerializeField] string repeatConversationId;
    //Does it award darkness upon first encounter?
    [SerializeField] int darknessOnFirstTalk = 0;

    bool talkedBefore;
    PlayerHealth health;

    void Awake() => health = FindFirstObjectByType<PlayerHealth>();

    public void Interact(Transform interactor)
    {
        bool first = !talkedBefore;
        talkedBefore = true;

        string id = (first || string.IsNullOrEmpty(repeatConversationId))
            ? conversationId
            : repeatConversationId;

        //checking if the character awards darkness at the start of the conversation then forking the 2 roads
        if (first && darknessOnFirstTalk > 0)
            DialogueBox.Instance.StartConversation(id, () => health.AddDarkness(darknessOnFirstTalk));
        else
            DialogueBox.Instance.StartConversation(id);
    }
}