using UnityEngine;

public class NpcTalk : MonoBehaviour, IInteractable
{
    [SerializeField] string conversationId;

    public void Interact(Transform interactor)
    {
        DialogueBox.Instance.StartConversation(conversationId);
    }
}