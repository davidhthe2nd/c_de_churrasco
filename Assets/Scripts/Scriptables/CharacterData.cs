using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Jam/Character")]
public class CharacterData : ScriptableObject
{
    public string id = string.Empty;
    public AudioClip blip;
    public float blipPitch = 1f;
}
