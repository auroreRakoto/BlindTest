using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Networking;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Streame l'audio et les thumbnails depuis le serveur Python local (localhost:5000).
/// Compatible avec le format JSON "entries" de music.json / test.json.
/// </summary>
public class AudioManager : MonoBehaviour
{
    [Header("References")]
    public AudioSource currentMusic;
    public UIManager   uiManager;

    [Header("Serveur")]
    [SerializeField] string serverUrl = "http://localhost:5000";

    [Header("JSON")]
    [SerializeField] TextAsset jsonFile; // glisse ton fichier JSON ici dans l'Inspector

    [Header("Reveal")]
    public UnityEngine.UI.RawImage revealImage; // optionnel : image pour le reveal

    // ── Donnees chargees ──────────────────────────────────────────────────────
    public  List<MusicEntryJ> entries = new();
    private int               currentIndex = 0;

    // ── Etat ──────────────────────────────────────────────────────────────────
    private bool serverReady = false;
    private Coroutine currentLoadCoroutine;

    // =========================================================================
    void Start()
    {
        LoadEntriesFromJson();
        StartCoroutine(PingServer());
    }

    void Update()
    {
        if (!serverReady) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            currentMusic.Pause();
            uiManager?.PauseTimer();
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            currentMusic.UnPause();
            uiManager?.RunTimer();
        }

        if (Keyboard.current.nKey.wasPressedThisFrame)
        {
            NextMusic();
        }

        // Touche V pour afficher le reveal (image + solution)
        if (Keyboard.current.vKey.wasPressedThisFrame)
        {
            Reveal();
        }
    }

    // =========================================================================
    // Chargement JSON
    // =========================================================================

    void LoadEntriesFromJson()
    {
        if (jsonFile == null)
        {
            Debug.LogWarning("[AudioManager] Aucun fichier JSON assigne !");
            return;
        }

        MusicDatabase db = JsonUtility.FromJson<MusicDatabase>(jsonFile.text);

        if (db == null || db.entries == null)
        {
            Debug.LogError("[AudioManager] JSON invalide ou vide.");
            return;
        }

        entries = db.entries;
        Debug.Log($"[AudioManager] {entries.Count} entrees chargees.");
    }

    // =========================================================================
    // Ping serveur
    // =========================================================================

    IEnumerator PingServer()
    {
        string pingUrl = $"{serverUrl}/ping";
        int attempts = 0;

        while (!serverReady && attempts < 10)
        {
            using UnityWebRequest req = UnityWebRequest.Get(pingUrl);
            req.timeout = 2;
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
            {
                serverReady = true;
                Debug.Log("[AudioManager] Serveur Python detecte !");
                PlayMusic(currentIndex);
            }
            else
            {
                attempts++;
                Debug.LogWarning($"[AudioManager] Serveur non disponible ({attempts}/10). Lance serveur.py !");
                yield return new WaitForSeconds(2f);
            }
        }

        if (!serverReady)
            Debug.LogError("[AudioManager] Serveur introuvable. Lance serveur.py avant de jouer !");
    }

    // =========================================================================
    // Lecture
    // =========================================================================

    public void PlayMusic(int index)
    {
        if (entries == null || entries.Count == 0) return;
        if (index < 0 || index >= entries.Count) return;

        // Cache l'image de reveal au debut
        if (revealImage != null)
            revealImage.gameObject.SetActive(false);

        MusicEntryJ entry = entries[index];

        if (string.IsNullOrEmpty(entry.links))
        {
            Debug.LogWarning($"[AudioManager] Pas de lien pour : {entry.musicName}");
            return;
        }

        if (currentLoadCoroutine != null)
            StopCoroutine(currentLoadCoroutine);

        currentLoadCoroutine = StartCoroutine(LoadAndPlayAudio(entry));

        uiManager?.ResetTimer(20f);
        uiManager?.RunTimer();
    }

    public void NextMusic()
    {
        currentIndex = (currentIndex + 1) % entries.Count;
        PlayMusic(currentIndex);
    }

    // =========================================================================
    // Coroutines reseau
    // =========================================================================

    IEnumerator LoadAndPlayAudio(MusicEntryJ entry)
    {
        // Construit l'URL vers le serveur
        string startTime = string.IsNullOrEmpty(entry.startTime) ? "0" : entry.startTime;
        string encodedUrl = UnityWebRequest.EscapeURL(entry.links);
        string audioUrl   = $"{serverUrl}/audio?url={encodedUrl}&start={startTime}";

        Debug.Log($"[AudioManager] Chargement : {entry.musicName} ({entry.source})");

        using UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip(audioUrl, AudioType.MPEG);
        req.timeout = 30;
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"[AudioManager] Erreur audio : {req.error}");
            yield break;
        }

        AudioClip clip = DownloadHandlerAudioClip.GetContent(req);
        if (clip == null)
        {
            Debug.LogError("[AudioManager] AudioClip null apres telechargement.");
            yield break;
        }

        currentMusic.clip = clip;
        currentMusic.Play();
        Debug.Log($"[AudioManager] Lecture : {entry.musicName}");
    }

    IEnumerator LoadThumbnail(MusicEntryJ entry)
    {
        if (revealImage == null) yield break;
        if (string.IsNullOrEmpty(entry.links)) yield break;

        string encodedUrl  = UnityWebRequest.EscapeURL(entry.links);
        string thumbUrl    = $"{serverUrl}/thumbnail?url={encodedUrl}";

        using UnityWebRequest req = UnityWebRequestTexture.GetTexture(thumbUrl);
        req.timeout = 10;
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning($"[AudioManager] Thumbnail introuvable : {req.error}");
            yield break;
        }

        Texture2D tex = DownloadHandlerTexture.GetContent(req);
        revealImage.texture = tex;
        revealImage.gameObject.SetActive(true);
    }

    // =========================================================================
    // Reveal
    // =========================================================================

    public void Reveal()
    {
        if (entries == null || entries.Count == 0) return;

        MusicEntryJ entry = entries[currentIndex];
        Debug.Log($"[REVEAL] {entry.source} — {entry.musicName}");

        StartCoroutine(LoadThumbnail(entry));
    }

    // =========================================================================
    // Helpers publics
    // =========================================================================

    public MusicEntryJ GetCurrentEntry()
    {
        if (entries == null || entries.Count == 0) return null;
        return entries[currentIndex];
    }
}