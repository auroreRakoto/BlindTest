using UnityEngine;
using System.Collections.Generic;

public enum Category
{
    Anime,
    Film,
    Music, 
    VideoGames
}

[CreateAssetMenu(
    fileName = "MusicEntry",
    menuName = "BlindTest/Music Entry"
)]
public class MusicEntry : ScriptableObject
{
    public string source;

    public Category category;

    public AudioClip audioFile;

    public string links;
    public string musicName;
    public string author;
    public string startTime;
    public string description;
}
