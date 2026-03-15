using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum GameMode{
        idle,
        playing,
        levelEnd,
        gameOver
}
public class MissionDemolition : MonoBehaviour
{   
    static private MissionDemolition S;
    [Header("Inscribed")]
    public Text                     uitLevel;
    public Text                     uitShots;
    public Text                     uitWind;
    public UnityEngine.Vector3      castlePOS;
    public GameObject[]             castles;
    [Header("Dynamic")]
    public int                      level;
    public int                      levelMax;
    public int                      shotsTaken;
    public float                    currentWind;
    public GameObject               castle;
    public GameMode                 mode = GameMode.idle;
    public string                   showing = "Show Slingshot";
    private GameObject              gameOverPanel;
    private Text                    gameOverText;
    private Button                  playAgainButton;
    // Start is called before the first frame update
    void Start()
    {   S = this;
        level = 0;
        shotsTaken = 0;
        levelMax = castles.Length;
        BuildGameOverUI();
        StartLevel();
        
    }
    void StartLevel(){
        if (gameOverPanel != null) {
            gameOverPanel.SetActive(false);
        }
        if(castle!=null){
            Destroy(castle);
        }
        Projectile.DESTROY_PROJECTILES();
        castle = Instantiate<GameObject>(castles[level]);
        castle.transform.position=castlePOS;
        Goal.goalMet=false;
        SetWindForLevel();
        UpdateGUI();
        mode=GameMode.playing;
        FollowCam.SWITCH_VIEW(FollowCam.eView.both);
    }
    void UpdateGUI(){
        uitLevel.text="Level:"+(level+1)+" of "+levelMax;
        uitShots.text="Shots Taken: "+shotsTaken;
        if (uitWind != null) {
            uitWind.text = "Wind: " + currentWind.ToString("0.0");
        }
    }

    // Update is called once per frame
    void Update()
    {   UpdateGUI();
        if((mode==GameMode.playing)&&Goal.goalMet){
            mode=GameMode.levelEnd;
            FollowCam.SWITCH_VIEW(FollowCam.eView.both);
            Invoke("NextLevel",2f);
        }
    }
    void NextLevel(){
        level++;
        if(level>=levelMax){
            EndGame();
            return;
        }
        StartLevel();
    }
    void EndGame() {
        mode = GameMode.gameOver;
        if (gameOverPanel != null) {
            gameOverText.text = "Game Over\nAll " + levelMax + " levels complete!\nShots: " + shotsTaken;
            gameOverPanel.SetActive(true);
        }
    }
    void PlayAgain() {
        level = 0;
        shotsTaken = 0;
        StartLevel();
    }
    void SetWindForLevel() {
        float[] windMaxByLevel = { 0.75f, 1.5f, 2.25f, 3.25f };
        int idx = Mathf.Clamp(level, 0, windMaxByLevel.Length - 1);
        currentWind = Random.Range(-windMaxByLevel[idx], windMaxByLevel[idx]);
    }
    void BuildGameOverUI() {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) { return; }

        if (uitWind == null) {
            GameObject windGO = new GameObject("UIText_Wind");
            windGO.transform.SetParent(canvas.transform, false);
            uitWind = windGO.AddComponent<Text>();
            uitWind.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            uitWind.alignment = TextAnchor.UpperLeft;
            uitWind.fontSize = 28;
            uitWind.color = Color.white;
            RectTransform windRT = windGO.GetComponent<RectTransform>();
            windRT.anchorMin = new Vector2(0, 1);
            windRT.anchorMax = new Vector2(0, 1);
            windRT.pivot = new Vector2(0, 1);
            windRT.anchoredPosition = new Vector2(20, -120);
            windRT.sizeDelta = new Vector2(500, 60);
        }

        gameOverPanel = new GameObject("GameOverPanel");
        gameOverPanel.transform.SetParent(canvas.transform, false);
        Image panelImage = gameOverPanel.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.8f);

        RectTransform panelRT = gameOverPanel.GetComponent<RectTransform>();
        panelRT.anchorMin = Vector2.zero;
        panelRT.anchorMax = Vector2.one;
        panelRT.offsetMin = Vector2.zero;
        panelRT.offsetMax = Vector2.zero;

        GameObject titleGO = new GameObject("GameOverText");
        titleGO.transform.SetParent(gameOverPanel.transform, false);
        gameOverText = titleGO.AddComponent<Text>();
        gameOverText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        gameOverText.alignment = TextAnchor.MiddleCenter;
        gameOverText.fontSize = 46;
        gameOverText.color = Color.white;

        RectTransform titleRT = titleGO.GetComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0.5f, 0.6f);
        titleRT.anchorMax = new Vector2(0.5f, 0.6f);
        titleRT.pivot = new Vector2(0.5f, 0.5f);
        titleRT.sizeDelta = new Vector2(900, 240);

        GameObject buttonGO = new GameObject("PlayAgainButton");
        buttonGO.transform.SetParent(gameOverPanel.transform, false);
        Image buttonImage = buttonGO.AddComponent<Image>();
        buttonImage.color = new Color(0.15f, 0.5f, 0.2f, 1f);
        playAgainButton = buttonGO.AddComponent<Button>();
        playAgainButton.onClick.AddListener(PlayAgain);

        RectTransform btnRT = buttonGO.GetComponent<RectTransform>();
        btnRT.anchorMin = new Vector2(0.5f, 0.4f);
        btnRT.anchorMax = new Vector2(0.5f, 0.4f);
        btnRT.pivot = new Vector2(0.5f, 0.5f);
        btnRT.sizeDelta = new Vector2(280, 80);

        GameObject btnTextGO = new GameObject("PlayAgainText");
        btnTextGO.transform.SetParent(buttonGO.transform, false);
        Text btnText = btnTextGO.AddComponent<Text>();
        btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        btnText.text = "Play Again";
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.fontSize = 30;
        btnText.color = Color.white;
        RectTransform btnTextRT = btnTextGO.GetComponent<RectTransform>();
        btnTextRT.anchorMin = Vector2.zero;
        btnTextRT.anchorMax = Vector2.one;
        btnTextRT.offsetMin = Vector2.zero;
        btnTextRT.offsetMax = Vector2.zero;

        gameOverPanel.SetActive(false);
    }
    static public void SHOT_FIRED(){
        S.shotsTaken++;
    }
    static public float WIND {
        get { return S == null ? 0f : S.currentWind; }
    }
    static public GameObject GET_CASTLE(){
        return S.castle;
    }
}
