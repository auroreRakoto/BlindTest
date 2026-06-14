using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "PlaylistPrefab",
    menuName = "BlindTest/Playlist Prefab"
)]
public class PlaylistPrefab : ScriptableObject
{
    public List<MusicPrefab> playlist;
}
