using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;
// using System.Linq;
// using System.Text;

[Serializable]
public class MusicDatabase
{
    public List<MusicEntryJ> entries;
}

[Serializable]
public class MusicEntryJ
{
    public string source;

    public Category category;

    public string audioFile;

    public string links;
    public string musicName;
    public string author;
    public string startTime;
    public string description;
}


public class CreateDatabase : MonoBehaviour
{
    [SerializeField]
    string JsonFilePath = "Assets/Resources/Json/test.json";
    [ContextMenu("Generate Music Database")]
    void GenerateDatabase()
    {
        if (!File.Exists(JsonFilePath))
        {
            Debug.LogError("File not found: " + JsonFilePath);
            return;
        }

        string json = File.ReadAllText(JsonFilePath);

        MusicDatabase db = JsonUtility.FromJson<MusicDatabase>(json);
    
        if (db == null)
        {
            Debug.LogError("DB is NULL ❌");
            return;
        }

        if (db.entries == null)
        {
            Debug.LogError("entries is NULL ❌");
            return;
        }

        if (db.entries[0] == null)
        {
            Debug.LogError("source is NULL ❌");
            return;
        }

        // Debug.Log("DB loaded");
        Debug.Log(db);
        Debug.Log(db.entries[1].source);

        Debug.Log("Soon to be music generator");
    }

    // load all existing music entry 
    // create a list of source to check if one entry is new or not

    void ReadOneEntry(/*Json file? How to choose only one entry?*/)
    {
        // take one entry of json
        // check if all necessary entries are here <- could still create them but put warning image in game
        // extract info of the entry
    }

    void AddToDatabase(/*all values of one entry?*/)
    {
        // check if entry already exist
        // if not instantiate a new musicEntry
        // if exist and exact entry is not in the list
        //   add to list
    }

    void RemoveFromDatabase()
    {
        // if only one in the list remove entire instance
        // if more than one remove in the list
    }
}
