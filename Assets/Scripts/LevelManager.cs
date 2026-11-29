using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Level rules and UI. Lives on the "Interface" prefab.
public class LevelManager : MonoBehaviour
{
    [SerializeField] string levelName = "LEVEL";
    [SerializeField] string nextScene = "Menu";

    [SerializeField] TMP_Text infoText;
    [SerializeField] TMP_Text titleText;
    [SerializeField] GameObject victoryPanel;
    [SerializeField] TMP_Text victoryText;
    [SerializeField] TMP_Text nextButtonText;

    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip victorySound;
    [SerializeField] AudioClip fallSound;

    public static LevelManager Instance { get; private set; }

    Player[] players;
    int credits, totalCredits;
    float time, deadTime, wonTime;
    bool dead;

    public bool Won { get; private set; }

    void Awake() => Instance = this;

    void Start()
    {
        players = FindObjectsByType<Player>(FindObjectsSortMode.None);
        titleText.text = levelName;
        victoryPanel.SetActive(false);
    }

    public void Play(AudioClip clip)
    {
        if (clip != null) audioSource.PlayOneShot(clip);
    }

    public void Collect(AudioClip clip)
    {
        credits++;
        Play(clip);
    }

    public void Kill()
    {
        if (dead || Won) return;
        dead = true;
        Play(fallSound);
        foreach (var p in players)
        {
            p.GetComponent<Rigidbody2D>().simulated = false;
            p.transform.localScale = new Vector3(1.15f, 0.5f, 1f);
        }
    }

    void FixedUpdate()
    {
        if (dead || Won) return;
        time += Time.fixedDeltaTime;
        if (players.Length == 2 && Physics2D.Distance(players[0].Collider, players[1].Collider).distance < 0.06f)
            Win();
    }

    void Win()
    {
        Won = true;
        Play(victorySound);
        var middle = (players[0].transform.position + players[1].transform.position) / 2f;

        var fit = Camera.main != null ? Camera.main.GetComponent<CameraFit>() : null;
        if (fit != null) fit.ZoomOn(middle);

        foreach (var p in players)
        {
            p.GetComponent<Rigidbody2D>().simulated = false;
            p.Victory();
        }

        bool last = nextScene == "Menu";
        string text = "<size=28><b>SIUUUUUUUUU!!</b></size>\n" +
                      "Time: " + Clock(time) + " | " +
                      "Credits: " + credits + " / " + totalCredits;
        victoryText.text = text;
        nextButtonText.text = last ? "Menu (Enter)" : "Next (Enter)";
        victoryPanel.SetActive(true);
    }

    void Update()
    {
        infoText.text = "ECTS credits: " + credits + " / " + totalCredits + "\nTime: " + Clock(time);

        if (dead)
        {
            deadTime += Time.deltaTime;
            if (deadTime > 1.2f) Retry();
        }
        if (Won) wonTime += Time.deltaTime;

        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.escapeKey.wasPressedThisFrame) Menu();
        else if (kb.rKey.wasPressedThisFrame) Retry();
    }

    public void Retry() => SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    public void Menu() => SceneManager.LoadScene("Menu");

    static string Clock(float t) => ((int)t / 60).ToString("00") + ":" + ((int)t % 60).ToString("00");
}