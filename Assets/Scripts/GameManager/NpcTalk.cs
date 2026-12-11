using UnityEngine;
using UnityEngine.Events;

public class NpcTalk : MonoBehaviour, IInteractable
{
    [SerializeField] string conversationId;
    //Conversation used after game advancing event conversation
    [SerializeField] string repeatConversationId;
    //Does it award darkness upon first encounter?
    [SerializeField] int darknessOnFirstTalk = 0;
    //Controls if something happens at the end of the conversation
    [SerializeField] UnityEvent onConversationEnded;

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

        DialogueBox.Instance.StartConversation(id, () => OnConversationClosed(first));
    }

    void OnConversationClosed(bool first)
    {
        if (first && darknessOnFirstTalk > 0)
            health.AddDarkness(darknessOnFirstTalk);

        onConversationEnded?.Invoke();
    }
}