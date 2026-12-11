using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] Transform destination;
    [SerializeField] Vector2 facingOnArrival = Vector2.up;

    RoomCamera roomCamera;
    ScreenFader fader;

    [SerializeField] AudioClip traverseDoor;
    [SerializeField] PlayerHealth player;


    void Awake()
    {
        roomCamera = FindFirstObjectByType<RoomCamera>();
        fader = FindFirstObjectByType<ScreenFader>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"Door hit by {other.name}, tag {other.tag}, mode {GameState.Current}");
        if (!other.CompareTag("Player")) return;
        if (GameState.Current != GameState.Mode.Exploring) return;
        if (player.hasKey == false) return;
        StartCoroutine(GoThrough(other.attachedRigidbody));
    }

    IEnumerator GoThrough(Rigidbody2D player)
    {
        // player stops, input ignored
        GameState.Current = GameState.Mode.Transition;
        AudioDirector.Instance.PlaySfx(traverseDoor);
        yield return fader.FadeOut();

        // move the physics body...
        player.position = destination.position;
        // ...and the transform, same frame
        player.transform.position = destination.position;
        // player.GetComponent<PlayerController>().SetFacing(facingOnArrival);
        roomCamera.SnapTo(roomCamera.RoomOf(destination.position));

        yield return fader.FadeIn();
        GameState.Current = GameState.Mode.Exploring;
    }
}