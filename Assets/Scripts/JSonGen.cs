using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class JSONGen : MonoBehaviour
{
    [System.Serializable]
    public class Row
    {
        public string source;     // e.g. Ariana Grande
        public string link;
        public string musicName;
        public string author;
        public string category;
    }

    void Start()
    {
        List<Row> rows = GetYourData(); // Replace with your actual data source

        // Group by source
        Dictionary<string, List<Row>> grouped = new Dictionary<string, List<Row>>();

        foreach (var row in rows)
        {
            if (!grouped.ContainsKey(row.source))
                grouped[row.source] = new List<Row>();

            grouped[row.source].Add(row);
        }

        // Build JSON manually
        string json = "{\n";

        foreach (var group in grouped)
        {
            string key = group.Key;
            List<Row> items = group.Value;

            json += $"  \"{key}\": {{\n";
            json += $"    \"entries\": [\n";

            // LINKS
            json += "      {\"links\":[\n";
            for (int i = 0; i < items.Count; i++)
            {
                json += $"        {{\"link\":\"{items[i].link}\"}}";
                if (i < items.Count - 1) json += ",";
                json += "\n";
            }
            json += "      ]},\n";

            // MUSIC NAMES
            json += "      {\"musicName\":[\n";
            for (int i = 0; i < items.Count; i++)
            {
                json += $"        {{\"link\":\"{items[i].musicName}\"}}";
                if (i < items.Count - 1) json += ",";
                json += "\n";
            }
            json += "      ]},\n";

            // AUTHOR
            if (string.IsNullOrEmpty(items[0].author))
            {
                json += "      {\"author\": null},\n";
            }
            else
            {
                json += "      {\"author\":[\n";
                for (int i = 0; i < items.Count; i++)
                {
                    json += $"        {{\"link\":\"{items[i].author}\"}}";
                    if (i < items.Count - 1) json += ",";
                    json += "\n";
                }
                json += "      ]},\n";
            }

            // CATEGORY (take first)
            json += $"      {{\"category\":\"{items[0].category}\"}}\n";

            json += "    ]\n";
            json += "  },\n";
        }

        json = json.TrimEnd(',', '\n') + "\n}";

        // Save file
        string path = Path.Combine(Application.dataPath, "output.json");
        File.WriteAllText(path, json);

        Debug.Log("JSON generated at: " + path);
    }

    // 🔴 REPLACE THIS with your real data input
    List<Row> GetYourData()
    {
        return new List<Row>()
        {
            new Row{ source="Ariana Grande", link="yt link a", musicName="Into You", author="", category="Music"},
            new Row{ source="Ariana Grande", link="b", musicName="music b", author="", category="Music"},
            new Row{ source="Ariana Grande", link="c", musicName="music c", author="", category="Music"},

            new Row{ source="One Piece", link="yt link a", musicName="into u", author="music a", category="Anime"},
            new Row{ source="One Piece", link="b", musicName="music b", author="music b", category="Anime"},
            new Row{ source="One Piece", link="c", musicName="music c", author="music c", category="Anime"},
        };
    }
}