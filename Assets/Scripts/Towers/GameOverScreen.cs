using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{

    [SerializeField] TMP_InputField nameInput;
    [SerializeField] GameObject submitButton;
    [SerializeField] ScoreManager scoreManager;
    [SerializeField] TMP_Text leaderboardText;

    bool submitted = false;
    public void ToggleEndScreen(bool toggle)
    {
        gameObject.SetActive(toggle);
        ShowLeaderboard();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnEndScreen()
    {
        SceneManager.LoadSceneAsync(0);
    }

    public void ReloadLevel()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
    }

    // Update is called once per frame
    void Update()

    {

    }

    public void OnSubmitPressed() // linkitä napin OnClick-eventtiin
    {
        if (submitted) return; // estää tuplatallennuksen
        submitted = true;

        string playerName = nameInput.text.Trim();
        if (string.IsNullOrEmpty(playerName)) playerName = "Anonymous";

        HighScoreManager.AddScore(playerName, scoreManager.peakScore);

        submitButton.SetActive(false);
        //nameInput.interactable = false;
        ShowLeaderboard();
    }

    void Start()
    {
        gameObject.SetActive(false);
        nameInput.characterLimit = 12;
    }

    void ShowLeaderboard()
    {
        var sb = new System.Text.StringBuilder();
        int rank = 1;
        foreach (ScoreEntry e in HighScoreManager.Load().entries)
            sb.AppendLine(rank++ + ". " + e.name + " - " + e.score);
        leaderboardText.text = sb.ToString();
    }

}
