using UnityEngine;

public class RoomGizmos : MonoBehaviour
{
    public Vector2Int roomSize = new Vector2Int(10, 8);
    public Vector2Int firstRoom = new Vector2Int(0, 0);   // bottom-left room to draw
    public Vector2Int roomCount = new Vector2Int(10, 4);   // how many rooms across / up

    //Drawing a gizmos to tell me what the screen size is while I draw the tiles
    void OnDrawGizmos()
    {
        Gizmos.color = Color.magenta;
        for (int x = 0; x < roomCount.x; x++)
            for (int y = 0; y < roomCount.y; y++)
            {
                int rx = firstRoom.x + x, ry = firstRoom.y + y;
                Vector3 center = new Vector3(rx * roomSize.x + roomSize.x / 2f,
                                             ry * roomSize.y + roomSize.y / 2f, 0);
                Gizmos.DrawWireCube(center, new Vector3(roomSize.x, roomSize.y, 0));
            }
    }
}