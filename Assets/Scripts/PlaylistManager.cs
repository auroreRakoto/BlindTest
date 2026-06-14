using UnityEngine;
using System.Collections.Generic;

public class PlaylistManager : MonoBehaviour
{
    [SerializeField]
    List<MusicEntry> library;
    Dictionary<MusicEntry, string> playlist;

    bool initialized = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Init()
    {
        Debug.Log("Innit");
        if (initialized)
            return;

        MusicEntry[] musicArray = Resources.LoadAll<MusicEntry>("SO_Musics");

        library = new List<MusicEntry>(musicArray);

        initialized = true;
    }
}
