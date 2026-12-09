using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class WinMenu : MonoBehaviour
{
    public GameObject winPanel;
    public GameObject levelCompletePanel;
    public string menuSceneName = "Main Menu";
    public GameObject pauseButton;
    public TMP_Text levelCompleteResult;
    public TMP_Text winResult;

    bool HasNextDataLevel => LevelLoader.Instance != null && LevelLoader.Instance.HasNextLevel;
    bool HasNextScene => SceneManager.GetActiveScene().buildIndex + 1 < SceneManager.sceneCountInBuildSettings;

    public void Finish()
    {
        Finish(-1, 0, false);
    }

    public void FinishWithScore(int score)
    {
        if (LevelTimer.Instance != null) LevelTimer.Instance.Stop();

        int index = LevelCatalog.Get != null ? LevelCatalog.Get.CurrentIndex() : -1;
        int oldBest = index >= 0 ? SaveSystem.BestScore(index) : 0;
        LevelCatalog.CompleteCurrent(score);
        int best = index >= 0 ? SaveSystem.BestScore(index) : score;

        Finish(score, best, score > oldBest);
    }

    public void Finish(int score, int best, bool newBest)
    {
        string result = "";
        if (score >= 0)
        {
            result = Loc.F("score", score) + "\n" + Loc.F("best", best);
            if (newBest) result += "\n" + Loc.T("new_best");
        }
        if (levelCompleteResult != null) Loc.Put(levelCompleteResult, result);
        if (winResult != null) Loc.Put(winResult, result);

        JuiceManager.CancelHitStop();   // the panel stops time itself
        JuiceManager.Win();

        if (HasNextDataLevel || HasNextScene)
        {
            AudioManager.Play(Sfx.LevelComplete);
            ShowLevelComplete();
        }
        else
        {
            AudioManager.Play(Sfx.Win);
            ShowWin();
        }
    }

    public void ShowLevelComplete()
    {
        if (levelCompletePanel == null)
        {
            NextLevel();
            return;
        }

        if (pauseButton != null) pauseButton.SetActive(false);
        FitToScreen(levelCompletePanel);
        levelCompletePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowWin()
    {
        if (pauseButton != null) pauseButton.SetActive(false);

        FitToScreen(winPanel);
        winPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // The panels were laid out for a 2340x1080 phone (anchored to the bottom-left corner).
    // On a tablet the screen is narrower, so the panel slid to the right. Here every panel is
    // centred and, if the screen is narrower than the design, scaled down to fit.
    static void FitToScreen(GameObject panel)
    {
        if (panel == null) return;
        RectTransform rt = panel.transform as RectTransform;
        Canvas canvas = panel.GetComponentInParent<Canvas>(true);
        if (rt == null || canvas == null) return;

        Canvas.ForceUpdateCanvases();
        Vector2 screen = ((RectTransform)canvas.rootCanvas.transform).rect.size;
        if (screen.x < 1f || screen.y < 1f) return;

        if (rt.anchorMin == rt.anchorMax)
        {
            // fixed-size panel: centre it and shrink it if it is wider than the screen
            Vector2 design = rt.sizeDelta;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            if (design.x > 1f && design.y > 1f)
            {
                float s = Mathf.Min(1f, screen.x / design.x, screen.y / design.y);
                rt.localScale = new Vector3(s, s, 1f);
            }
            return;
        }

        // stretched panel: it already follows the screen, only the big board picture may be too wide
        foreach (RectTransform child in rt)
        {
            if (!child.name.EndsWith("Image") || child.name == "Image" || child.GetComponent<Image>() == null) continue;
            Vector2 size = Vector2.Scale(child.rect.size, child.localScale);
            float s = Mathf.Min(1f, screen.x * 0.95f / size.x, screen.y * 0.95f / size.y);
            if (s < 1f) child.localScale = new Vector3(child.localScale.x * s, child.localScale.y * s, child.localScale.z);
        }
    }

    bool leaving;

    // Between two levels is the only place for an interstitial ad (and at most once in 3 minutes).
    public void NextLevel()
    {
        if (leaving) return;   // a double tap must not show two ads
        leaving = true;
        AdsManager.ShowInterstitialThen(GoToNextLevel);
    }

    void GoToNextLevel()
    {
        Time.timeScale = 1f;
        GameSession.StartedFromMenu = true;

        if (HasNextDataLevel)
        {
            GameSession.LevelIndex++;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else if (HasNextScene)
        {
            GameSession.LevelIndex = 0;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        else
        {
            BackToMenu();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}
