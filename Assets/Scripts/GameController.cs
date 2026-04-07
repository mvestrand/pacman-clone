using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

using UnityEngine.Events;
using Sirenix.Serialization;
using Sirenix.OdinInspector;


using UnityEngine.Audio;
using mvlib;

public class GameController : SerializedMonoBehaviour {

    //public event Action onPlayerDeath;

    //public event Action onGameOver;





    [OdinSerialize] private Dictionary<int,GameObject> scorePrefabs;

    [SerializeField] private DynamicGameEvent AddScoreGhost;
    [SerializeField] private DynamicGameEvent AddScoreWithText;
    [SerializeField] private IntEvent AddScore;
    [SerializeField] private GameEvent PlayerDeath;
    [SerializeField] private GameEvent GameOver;
    [SerializeField] private GameEvent ResetStage;
    [SerializeField] private GameEvent ResetGame;
    [SerializeField] private GameEvent LevelComplete;

    [SerializeField] private FloatEvent PowerStart;
    [SerializeField] private GameEvent PowerWarning;
    [SerializeField] private GameEvent PowerEnd;
    [SerializeField] private GameEvent ItemCollected;

    [SerializeField] private BoolVariable Paused;

    [SerializeField] private IntVariable Score;
    [SerializeField] private IntVariable Lives;
    [SerializeField] private IntReference StartingLives;
    [SerializeField] private IntReference GhostMultiplier;
    [SerializeField] private IntReference MaxGhostMultiplier;
    [SerializeField] private GameObjectVariable LevelRoot;

    [SerializeField] private AudioClip LevelStartClip;

    [SerializeField] private float pauseTimeAfterDeath = 2;
    [SerializeField] private float stageRestartTime = 2;
    [SerializeField] private float stageStartTime = 2;
    [SerializeField] private float gameOverTime = 3; 
    [SerializeField] private float stageClearWaitTime = 2;

    private static GameController _instance;

    public static GameController Instance { get { return _instance;}}

    [SerializeField] private List<GameLevel> levels;


    public GameLevel currentLevel;
    [SerializeField] private float powerWarningTime = 1f;

    [SerializeField] private int _levelNumber;
    private float powerRemaining = 0f;
    private bool haveWarnedAboutPower = false;

    public int LevelNumber { get {return _levelNumber;} set {_levelNumber=value; SetLevel(value);}}



    void OnEnable() {
        AddScore?.Register(OnAddScore);
        AddScoreWithText?.Register<int,Vector2>(OnAddScoreWithText);
        AddScoreGhost.Register<int,Vector2>(OnAddScoreGhost);
        PlayerDeath?.Register(OnPlayerDeath);
        PowerStart?.Register(OnPowerUp);
        PowerEnd?.Register(OnPowerEnd);
        ItemCollected?.Register(OnItemCollected);
        LevelComplete?.Register(OnLevelClear);

    }

    void OnDisable() {
        AddScore?.Deregister(OnAddScore);
        AddScoreWithText?.Deregister<int,Vector2>(OnAddScoreWithText);
        AddScoreGhost.Deregister<int,Vector2>(OnAddScoreGhost);
        PlayerDeath?.Deregister(OnPlayerDeath);
        PowerStart?.Deregister(OnPowerUp);
        PowerEnd?.Deregister(OnPowerEnd);
        ItemCollected?.Deregister(OnItemCollected);
        LevelComplete?.Deregister(OnLevelClear);
    }


    public void StartGame() {
        Score.Value = 0;
        LevelNumber = 0;
        Lives.Value = StartingLives.Value;

        StartLevel();
    }

    private void SetLevel(int level) {
        // Destroy the old level if there was one
        if (currentLevel != null) {
            currentLevel.DestroyLevel();
            currentLevel.enabled = false;
        }

        // Initialize the new level
        int i = level % levels.Count;
        currentLevel = levels[i];
        currentLevel.enabled = true;
        currentLevel.InitLevel(_levelNumber);
    }

    public void StartLevel() {
        StartCoroutine(StageStartSequence());
    }

    void Awake() {
        if (_instance != null && _instance != this) {
            Destroy(this.gameObject);
        } else {
            _instance = this;
            DontDestroyOnLoad(this);
        }
    }

    void Start() {
        StartGame();
    }

    void Update() {
        if (Paused.Value)
            return;
        UpdatePowerUp();
    }


    public void OnAddScore(int score) {
        Score.Value += score;
    }

    public void OnAddScoreWithText(int points, Vector2 pos) {
        Score.Value += points;
        SpawnScoreText(points, pos);
    }

    public void OnAddScoreGhost(int baseScore, Vector2 pos) {
        int scaledPoints = baseScore * GhostMultiplier.Value;
        OnAddScoreWithText(scaledPoints, pos);
        if (GhostMultiplier.Value < MaxGhostMultiplier.Value) {
            GhostMultiplier.Value *= 2;
            if (GhostMultiplier.Value > MaxGhostMultiplier.Value)
                GhostMultiplier.Value = MaxGhostMultiplier.Value;
        }

    }

    public void OnPlayerDeath() {
        StartCoroutine(PlayerDeathSequence());
    }

    IEnumerator PlayerDeathSequence() {
        Paused.Value = true;
        yield return new WaitForSeconds(pauseTimeAfterDeath);
        if (Lives.Value > 0) {
            Lives.Value--;
            yield return StageResetSequence();
        } else {
            yield return GameOverSequence();
        }
    }

    IEnumerator StageResetSequence() {

        ResetStage.Raise();
        yield return new WaitForSeconds(stageRestartTime);
        Paused.Value = false;
    }


    IEnumerator StageStartSequence() {
        Paused.Value = true;
        GetComponent<AudioSource>()?.PlayOneShot(LevelStartClip);
        yield return new WaitForSeconds(stageStartTime);
        Paused.Value = false;
    }

    IEnumerator StageClearSequence() {
        Paused.Value = true;
        yield return new WaitForSeconds(stageClearWaitTime);
        LevelNumber++;
        yield return StageStartSequence();
    }

    IEnumerator GameOverSequence() {
        Paused.Value = true;
        yield return new WaitForSeconds(gameOverTime);
        yield return ScoreBoardSequence();
    }

    IEnumerator ScoreBoardSequence() {
        Paused.Value = false;
        yield break;
        //yield return new WaitForSeconds(scoreboardWaitTime);
    }

    public void OnLevelClear() {
        StartCoroutine(StageClearSequence());
    }

    private void SpawnScoreText(int points, Vector2 pos) {
        if (scorePrefabs != null) {
            GameObject scorePrefab = null;
            if (scorePrefabs.TryGetValue(points, out scorePrefab)) {
                if (scorePrefab != null) {
                    Instantiate(scorePrefab, new Vector3(pos.x, pos.y, 0), Quaternion.identity, LevelRoot?.Value.transform);
                }
            }
        }

    }


    private void OnItemCollected() {
        currentLevel.CheckForLevelComplete();
    }

    private void OnPowerUp(float duration) {
        powerRemaining += duration;
        haveWarnedAboutPower = false;
    }

    private void OnPowerEnd() {
        GhostMultiplier.Value = 1;
        powerRemaining = 0;
    }

    private void UpdatePowerUp() {
        if (powerRemaining > 0) {
            powerRemaining = Mathf.MoveTowards(powerRemaining, 0f, Time.deltaTime);
            if (!haveWarnedAboutPower && powerRemaining <= powerWarningTime) {
                PowerWarning?.Raise();
                haveWarnedAboutPower = true;
            }
            if (powerRemaining <= 0)
                PowerEnd?.Raise();
        }
    }
}
