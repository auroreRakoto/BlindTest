using UnityEngine;

[CreateAssetMenu(
    fileName = "MusicPrefab",
    menuName = "BlindTest/Music Prefab"
)]
public class MusicPrefab : ScriptableObject
{
    public Sprite image;
    public AudioClip music;
    public string solution;
    public string description;
    public int playlist;
}
