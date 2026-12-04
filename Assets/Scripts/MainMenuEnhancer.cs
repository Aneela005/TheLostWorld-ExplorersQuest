using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MainMenuEnhancer : MonoBehaviour
{
    private GameObject menuRoot, loadingPanel, howToPanel, settingsPanel, creditsPanel;
    private Slider loadBar, volSlider;
    private Text loadText;

    void Start()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        if (GameManager.Instance != null && GameManager.Instance.mainMenuPanel != null)
            GameManager.Instance.mainMenuPanel.SetActive(false);

        Time.timeScale = 0f;
        BuildMenuUI(canvas.transform);
    }

    void BuildMenuUI(Transform parent)
    {
        menuRoot = MakePanel(parent, new Color(0.05f, 0.12f, 0.09f, 0.96f), new Vector2(1920, 1080));
        MakeText(menuRoot.transform, "THE LOST WORLD", new Vector2(0, 210), 44, new Color(1f, 0.85f, 0.2f));
        MakeText(menuRoot.transform, "THE EXPLORER'S QUEST", new Vector2(0, 160), 22, Color.white);

        MakeBtn(menuRoot.transform, "PLAY", new Vector2(0, 75), new Color(0.15f, 0.6f, 0.3f), OnPlayClicked);
        MakeBtn(menuRoot.transform, "HOW TO PLAY", new Vector2(0, 10), new Color(0.2f, 0.45f, 0.65f), () => howToPanel.SetActive(true));
        MakeBtn(menuRoot.transform, "SETTINGS", new Vector2(0, -55), new Color(0.25f, 0.4f, 0.55f), () => settingsPanel.SetActive(true));
        MakeBtn(menuRoot.transform, "CREDITS", new Vector2(0, -120), new Color(0.35f, 0.35f, 0.5f), () => creditsPanel.SetActive(true));
        MakeBtn(menuRoot.transform, "EXIT", new Vector2(0, -185), new Color(0.65f, 0.2f, 0.2f), () => Application.Quit());

        // How To Play Sub-Panel
        howToPanel = MakePanel(menuRoot.transform, new Color(0.08f, 0.1f, 0.16f, 0.98f), new Vector2(700, 440));
        MakeText(howToPanel.transform, "HOW TO PLAY\n\nWASD / Arrows: Move Alex\nSpace: Jump over gaps & hazards\nE: Inspect Clue Tablets & Talk to NPCs\nEsc: Pause Game\n\nGoal: Solve 5 riddles before 4:00 runs out & collect the Knowledge Crystal!", new Vector2(0, 30), 20, Color.white);
        MakeBtn(howToPanel.transform, "BACK", new Vector2(0, -160), new Color(0.6f, 0.25f, 0.25f), () => howToPanel.SetActive(false));
        howToPanel.SetActive(false);

        // Settings Sub-Panel
        settingsPanel = MakePanel(menuRoot.transform, new Color(0.08f, 0.1f, 0.16f, 0.98f), new Vector2(650, 400));
        MakeText(settingsPanel.transform, "SETTINGS\n\nMaster Volume", new Vector2(0, 90), 24, Color.white);
        GameObject sObj = new GameObject("VolSlider");
        sObj.transform.SetParent(settingsPanel.transform, false);
        volSlider = sObj.AddComponent<Slider>();
        volSlider.value = 1f;
        volSlider.onValueChanged.AddListener(v => AudioListener.volume = v);
        RectTransform srt = sObj.GetComponent<RectTransform>();
        srt.anchoredPosition = new Vector2(0, 10);
        srt.sizeDelta = new Vector2(320, 30);
        Image sBg = sObj.AddComponent<Image>();
        sBg.color = Color.gray;
        MakeBtn(settingsPanel.transform, "BACK", new Vector2(0, -130), new Color(0.6f, 0.25f, 0.25f), () => settingsPanel.SetActive(false));
        settingsPanel.SetActive(false);

        // Credits Sub-Panel
        creditsPanel = MakePanel(menuRoot.transform, new Color(0.08f, 0.1f, 0.16f, 0.98f), new Vector2(650, 400));
        MakeText(creditsPanel.transform, "CREDITS\n\nDeveloped By:\nMoumna & Aneela\n\nGame Design & Development (Unity 3D)", new Vector2(0, 30), 22, Color.cyan);
        MakeBtn(creditsPanel.transform, "BACK", new Vector2(0, -130), new Color(0.6f, 0.25f, 0.25f), () => creditsPanel.SetActive(false));
        creditsPanel.SetActive(false);

        // Loading Screen
        loadingPanel = MakePanel(parent, new Color(0.04f, 0.08f, 0.06f, 1f), new Vector2(1920, 1080));
        MakeText(loadingPanel.transform, "LOADING JUNGLE WORLD...", new Vector2(0, 80), 32, Color.yellow);
        loadText = MakeText(loadingPanel.transform, "0%", new Vector2(0, 20), 26, Color.white);
        MakeText(loadingPanel.transform, "Tip: Approach glowing Clue Stones & NPCs and press [E] to solve riddles!", new Vector2(0, -90), 19, Color.cyan);
        loadingPanel.SetActive(false);
    }

    void OnPlayClicked()
    {
        menuRoot.SetActive(false);
        loadingPanel.SetActive(true);
        StartCoroutine(LoadRoutine());
    }

    IEnumerator LoadRoutine()
    {
        float t = 0f;
        while (t < 2f)
        {
            t += Time.unscaledDeltaTime;
            int pct = Mathf.Clamp(Mathf.RoundToInt((t / 2f) * 100f), 0, 100);
            loadText.text = pct + "%";
            yield return null;
        }
        loadingPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    GameObject MakePanel(Transform p, Color c, Vector2 size)
    {
        GameObject g = new GameObject("Panel");
        g.transform.SetParent(p, false);
        g.AddComponent<Image>().color = c;
        g.GetComponent<RectTransform>().sizeDelta = size;
        return g;
    }

    Text MakeText(Transform p, string msg, Vector2 pos, int sz, Color c)
    {
        GameObject g = new GameObject("Txt");
        g.transform.SetParent(p, false);
        Text t = g.AddComponent<Text>();
        t.text = msg;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = sz;
        t.color = c;
        t.alignment = TextAnchor.MiddleCenter;
          t.raycastTarget = false;
        RectTransform r = g.GetComponent<RectTransform>();
        r.anchoredPosition = pos;
        r.sizeDelta = new Vector2(850, 260);
        return t;
    }

    void MakeBtn(Transform p, string label, Vector2 pos, Color c, UnityEngine.Events.UnityAction act)
    {
        GameObject g = new GameObject(label);
        g.transform.SetParent(p, false);
        g.AddComponent<Image>().color = c;
        Button b = g.AddComponent<Button>();
        b.onClick.AddListener(act);
        RectTransform r = g.GetComponent<RectTransform>();
        r.anchoredPosition = pos;
        r.sizeDelta = new Vector2(260, 48);
        MakeText(g.transform, label, Vector2.zero, 20, Color.white);
    }
}
