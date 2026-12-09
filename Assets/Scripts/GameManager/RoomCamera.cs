using System.Collections;
using UnityEngine;

public class RoomCamera : MonoBehaviour
{
    [SerializeField] Collider2D playerFeet;              
    [SerializeField] Vector2Int roomSize = new(10, 8);

    //Making the GB camera slide effect
    [SerializeField] float slideTime = 0.5f;
    public bool IsSliding { get; private set; }
    public Vector2 SlideDirection { get; private set; }

    Vector2Int currentRoom;

    void Start() => SnapTo(RoomOf(playerFeet.bounds.center));

    public Vector2Int RoomOf(Vector2 pos) =>
        new(Mathf.FloorToInt(pos.x / roomSize.x), Mathf.FloorToInt(pos.y / roomSize.y));

    Vector3 CameraPosFor(Vector2Int room) =>
        new(room.x * roomSize.x + roomSize.x / 2f,
            // half a tile down for the HUD row
            room.y * roomSize.y + roomSize.y / 2f - 0.5f,
            transform.position.z);

    public void SnapTo(Vector2Int room)
    {
        currentRoom = room;
        transform.position = CameraPosFor(room);
    }

    void LateUpdate()
    {
        if (IsSliding || GameState.Current != GameState.Mode.Exploring) return;
        Vector2Int room = RoomOf(playerFeet.bounds.center);
        if (room != currentRoom) StartCoroutine(Slide(room));
    }

    //camera slide
    IEnumerator Slide(Vector2Int to)
    {
        IsSliding = true;
        SlideDirection = to - currentRoom;          // e.g. (1, 0) when going right
        Vector3 from = transform.position;
        Vector3 target = CameraPosFor(to);

        for (float t = 0; t < slideTime; t += Time.deltaTime)
        {
            Vector3 p = Vector3.Lerp(from, target, t / slideTime);
            p.x = Mathf.Round(p.x * 16f) / 16f;     // snap to whole pixels, no shimmer
            p.y = Mathf.Round(p.y * 16f) / 16f;
            transform.position = p;
            yield return null;                      // wait one frame
        }

        SnapTo(to);
        IsSliding = false;
    }
}