using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Pause menu (game scenes only). A "Pause (Esc)" button under Cards and Help opens a menu with Resume, Main menu and
// Quit game. Pausing stops time, so the shake, the ten-count and every timer hold where they are, and the
// tower does not move until play resumes. Built at Play, like the match-over "Main menu" button, so the
// saved scenes don't need rebuilding.
public partial class QuakerPlay
{
    GameObject pausePanel;
    Button pauseButton;
    float timeScaleBeforePause = 1f;
    bool paused;   // a flag, not the panel's state: the panel may already be gone when the scene unloads

    public bool Paused => paused;

    void BuildPauseMenu()
    {
        if (canvasRoot == null || menuScene || pausePanel != null) return;
        Transform root = canvasRoot.transform;

        // Third in the top-right column under Cards and Help. The prompt text runs to 240 px from the right
        // edge, so this column is the only free space; the three buttons are a little shorter so all of them
        // fit above the Current Block panel.
        Vector2 size = new Vector2(180, 48);
        string[] column = { "CardsButton", "HelpButton" };
        for (int i = 0; i < column.Length; i++)
        {
            Transform t = root.Find(column[i]);
            if (t != null) B6Place((RectTransform)t, new Vector2(1, 1), new Vector2(-110, -38 - 58 * i), size);
        }
        pauseButton = B6Button(root, "PauseButton", "Pause (Esc)", new Vector2(1, 1), new Vector2(-110, -38 - 58 * 2), size);
        pauseButton.onClick.AddListener(Pause);

        pausePanel = B6Panel(root, "PausePanel");   // the dim background also stops clicks reaching the tower
        GameObject box = B6Box(pausePanel.transform, "Box", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(520, 500));
        Image boxImage = box.GetComponent<Image>();
        if (boxImage != null) { Color bc = boxImage.color; bc.a = 0.97f; boxImage.color = bc; }   // the tower shouldn't show through
        TMP_Text title = B6Text(box.transform, "Title", "Paused", 52, FontStyles.Bold, TextAlignmentOptions.Center, Color.white);
        B6Place(title.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -70), new Vector2(480, 70));

        Button resume = B6Button(box.transform, "ResumeButton", "Resume", new Vector2(0.5f, 1), new Vector2(0, -170), new Vector2(340, 70));
        Button menu = B6Button(box.transform, "MainMenuButton", "Main menu", new Vector2(0.5f, 1), new Vector2(0, -260), new Vector2(340, 70));
        Button quit = B6Button(box.transform, "QuitButton", "Quit game", new Vector2(0.5f, 1), new Vector2(0, -350), new Vector2(340, 70));
        TMP_Text note = B6Text(box.transform, "Note", "Leaving ends this match.", 20, FontStyles.Italic, TextAlignmentOptions.Center, new Color(1, 1, 1, 0.75f));
        B6Place(note.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(480, 30));

        resume.onClick.AddListener(Resume);
        menu.onClick.AddListener(() => { Resume(); LoadScene(menuSceneName); });
        quit.onClick.AddListener(() => { Resume(); QuitGame(); });
        pausePanel.SetActive(false);
    }

    // Called first thing in Update. Returns true while paused, so the rest of Update (aiming, placing,
    // rotating, the camera) does nothing.
    bool UpdatePause()
    {
#if ENABLE_INPUT_SYSTEM
        bool esc = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        // Esc closes a zoomed card first. CardZoom may have closed it earlier this same frame, so check that too.
        bool zoomOpen = CardZoom.Instance != null && (CardZoom.Instance.IsOpen || CardZoom.Instance.ClosedFrame == Time.frameCount);
        if (esc && !zoomOpen && pausePanel != null)
        {
            if (Paused) Resume(); else Pause();
        }
#endif
        return Paused;
    }

    void Pause()
    {
        if (pausePanel == null || Paused || gameTestRunning) return;   // the game tests drive time themselves
        paused = true;
        timeScaleBeforePause = Time.timeScale;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        pausePanel.transform.SetAsLastSibling();   // over the banner, the Ready box and the tower panel
        pausePanel.SetActive(true);
        SetGhost(null);
    }

    void Resume()
    {
        if (!paused) return;
        paused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = timeScaleBeforePause;
        AudioListener.pause = false;
    }
}
