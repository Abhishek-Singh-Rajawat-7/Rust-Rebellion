using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameUI_Manager gameUI_Manager;
    public Character playerCharacter;
    private bool GameIsOver;

    private void Awake()
    {
        playerCharacter = GameObject.FindWithTag("Player").GetComponent<Character>();
    }

    private void GameOver()
    {
       gameUI_Manager.ShowGameOverUI();
    }

    public void GameIsFinished()
    {
        gameUI_Manager.ShowGameIsFinishedUI();
    
    }
    // Update is called once per frame
    void Update()
    {
        if(GameIsOver)
            return;

        if(Input.GetKeyDown(KeyCode.Escape))
        {
            gameUI_Manager.TogglePauseUI();
        }

        if (playerCharacter.CurrentState == Character.CharacterState.Dead)
        {
            GameIsOver = true;
            GameOver();
        }
    }

    public void ReturnToTheMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
