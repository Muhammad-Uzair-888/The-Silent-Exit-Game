using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseCanvas;

    bool isPaused = false;
    FirstPersonController player;
    AudioMixerGroup sfxGroup;

    void Start()
    {
        player = FindObjectOfType<FirstPersonController>();

        // pause menu dost ke UI ke upar dikhe
        Canvas c = pauseCanvas.GetComponent<Canvas>();
        if (c != null) c.sortingOrder = 100;

        // main menu wali cheezein game mein nahi chahiye
        HideChild("Background");
        HideChild("GameTitle_Logo");
        HideChild("PlayButton");
        HideChild("MenuMusic");

        // NO dabane par game wapas chalu ho
        Transform noBtn = pauseCanvas.transform.Find("ExitConfirmPanel/NoButton");
        if (noBtn != null)
        {
            Button b = noBtn.GetComponent<Button>();
            if (b != null) b.onClick.AddListener(Resume);
        }

        // SFX slider ko game ki awaazon se jodo
        AudioManager am = pauseCanvas.GetComponentInChildren<AudioManager>(true);
        if (am != null && am.audioMixer != null)
        {
            AudioMixerGroup[] groups = am.audioMixer.FindMatchingGroups("SFX");
            if (groups.Length > 0) sfxGroup = groups[0];

            // sliders ki current value ab hi apply kar do
            if (am.musicSlider != null) am.SetMusicVolume(am.musicSlider.value);
            if (am.sfxSlider != null) am.SetSFXVolume(am.sfxSlider.value);
        }
        InvokeRepeating("RouteSoundsToSFX", 0.1f, 0.3f);

        pauseCanvas.SetActive(false);
    }

    // game ki har AudioSource (monster, player, ambience, throw items) SFX group mein daalta hai
    void RouteSoundsToSFX()
    {
        if (sfxGroup == null) return;

        AudioSource[] all = FindObjectsOfType<AudioSource>();
        for (int i = 0; i < all.Length; i++)
        {
            AudioSource s = all[i];
            if (s.outputAudioMixerGroup == null && !s.transform.IsChildOf(pauseCanvas.transform))
            {
                s.outputAudioMixerGroup = sfxGroup;
            }
        }
    }

    void HideChild(string childName)
    {
        Transform t = pauseCanvas.transform.Find(childName);
        if (t != null) t.gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    void Pause()
    {
        // title screen ya game over par pause na ho
        if (player != null && !player.playerCanMove) return;

        isPaused = true;
        pauseCanvas.SetActive(true);
        Time.timeScale = 0f;

        if (player != null)
        {
            player.playerCanMove = false;
            player.cameraCanMove = false;
            player.lockCursor = false;
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Resume()
    {
        if (!isPaused) return;
        isPaused = false;

        // khule hue panels band karo
        HideChild("newsettingpanelk");
        HideChild("ExitConfirmPanel");
        pauseCanvas.SetActive(false);
        Time.timeScale = 1f;

        if (player != null)
        {
            player.playerCanMove = true;
            player.cameraCanMove = true;
            player.lockCursor = true;
        }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}