using UnityEngine;

public class Key : MonoBehaviour, IInteractable
{
    [SerializeField] AudioClip pickupSound;
    [SerializeField] string pickupConversationId;

    public void Interact(Transform interactor)
    {
        // Getting the player so we can flag their bool
        var health = interactor.GetComponentInParent<PlayerHealth>();
        if (health == null) return;

        health.hasKey = true;
        AudioDirector.Instance.PlaySfx(pickupSound);

        if (!string.IsNullOrEmpty(pickupConversationId))
            DialogueBox.Instance.StartConversation(pickupConversationId);

        //Despawn the key after we pick it up
        gameObject.SetActive(false);
    }
}