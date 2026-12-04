
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameUI_Manager : MonoBehaviour
{
    public GameManager GM;
    public TMPro.TextMeshProUGUI CoinText;
    public Slider HealthSlider;
    public GameObject UI_Pause;
    public GameObject UI_GameOver;
    public GameObject UI_GameIsFinished;

    public float ShakeDuration = 0.2f;
    public float ShakeMagnitude = 5f;

    public float FlashDuration = 0.15f;
    public Color DamageFlashColor = Color.red;

    private RectTransform _healthBarTransform;
    private Vector2 _originalPosition;
    private int _previousHealth;
    private Coroutine _shakeCoroutine;

    private Image _healthFillImage;
    private Color _originalFillColor;
    private Coroutine _flashCoroutine;

    private enum GameUI_State
    {
        GamePlay,
        Pause,
        GameOver,
        GameIsFinished
    }

    GameUI_State CurrentState;

    private void Start()
    {
        _healthBarTransform = HealthSlider.GetComponent<RectTransform>();
        _originalPosition = _healthBarTransform.anchoredPosition;

        _healthFillImage = HealthSlider.fillRect.GetComponent<Image>();
        _originalFillColor = _healthFillImage.color;

        _previousHealth = GM.playerCharacter.GetComponent<Health>().CurrentHealth;

        SwitchUIState(GameUI_State.GamePlay);
    }

    void Update()
    {
        Health playerHealth = GM.playerCharacter.GetComponent<Health>();

        HealthSlider.value = playerHealth.CurrentHealthPercentage;
        CoinText.text = GM.playerCharacter.Coin.ToString();

        if (playerHealth.CurrentHealth < _previousHealth)
        {
            ShakeHealthBar();
            FlashHealthBar();
        }

        _previousHealth = playerHealth.CurrentHealth;
    }

    private void ShakeHealthBar()
    {
        if (_shakeCoroutine != null)
        {
            StopCoroutine(_shakeCoroutine);
        }

        _shakeCoroutine = StartCoroutine(ShakeAnimation());
    }

    IEnumerator ShakeAnimation()
    {
        float elapsedTime = 0f;

        while (elapsedTime < ShakeDuration)
        {
            Vector2 randomOffset = Random.insideUnitCircle * ShakeMagnitude;

            _healthBarTransform.anchoredPosition =
                _originalPosition + randomOffset;

            elapsedTime += Time.unscaledDeltaTime;

            yield return null;
        }

        _healthBarTransform.anchoredPosition = _originalPosition;
        _shakeCoroutine = null;
    }

    private void FlashHealthBar()
    {
        if (_flashCoroutine != null)
        {
            StopCoroutine(_flashCoroutine);
        }

        _flashCoroutine = StartCoroutine(DamageFlashAnimation());
    }

    IEnumerator DamageFlashAnimation()
    {
        _healthFillImage.color = DamageFlashColor;

        yield return new WaitForSecondsRealtime(FlashDuration);

        _healthFillImage.color = _originalFillColor;

        _flashCoroutine = null;
    }

    private void SwitchUIState(GameUI_State state)
    {
        UI_Pause.SetActive(false);
        UI_GameOver.SetActive(false);
        UI_GameIsFinished.SetActive(false);

        Time.timeScale = 1f;

        switch (state)
        {
            case GameUI_State.GamePlay:
                break;

            case GameUI_State.Pause:
                Time.timeScale = 0;
                UI_Pause.SetActive(true);
                break;

            case GameUI_State.GameOver:
                UI_GameOver.SetActive(true);
                break;

            case GameUI_State.GameIsFinished:
                UI_GameIsFinished.SetActive(true);
                break;
        }

        CurrentState = state;
    }

    public void TogglePauseUI()
    {
        if (CurrentState == GameUI_State.GamePlay)
        {
            SwitchUIState(GameUI_State.Pause);
        }
        else if (CurrentState == GameUI_State.Pause)
        {
            SwitchUIState(GameUI_State.GamePlay);
        }
    }

    public void Button_MainMenu()
    {
        GM.ReturnToTheMainMenu();
    }

    public void Button_Restart()
    {
        GM.Restart();
    }

    public void ShowGameOverUI()
    {
        SwitchUIState(GameUI_State.GameOver);
    }

    public void ShowGameIsFinishedUI()
    {
        SwitchUIState(GameUI_State.GameIsFinished);
    }
}
