using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PenicoGame : MonoBehaviour
{
    public static PenicoGame Instance;

    public int totalPenicos = 5;
    public float timeLimit = 30f;
    public TMP_Text timerText;        // optional
    public string nextScene;          // scene to load when the player wins
    public float endDelay = 1.5f;

    int penicosDone;
    float timeLeft;
    bool finished;

    void Awake() => Instance = this;

    void Start() => timeLeft = timeLimit;

    void Update()
    {
        if (finished) return;

        timeLeft -= Time.deltaTime;
        if (timerText != null) timerText.text = Mathf.CeilToInt(Mathf.Max(timeLeft, 0)).ToString();

        if (timeLeft <= 0) Lose();
    }

    public void PenicoDone()
    {
        if (finished) return;
        penicosDone++;
        if (penicosDone >= totalPenicos) Win();
    }

    void Win()
    {
        finished = true;
        Invoke(nameof(LoadNext), endDelay);
    }

    void Lose()
    {
        finished = true;
        Invoke(nameof(Retry), endDelay);
    }

    void LoadNext() => SceneManager.LoadScene(nextScene);
    void Retry() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}