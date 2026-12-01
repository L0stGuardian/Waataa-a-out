using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    [Header("Instance")]
    public static LevelManager Instance;

    [Header("Counter")]
    [SerializeField] private int _extinguishedFires = 0;
    [SerializeField] private int _burnedOutFires = 0;

    [Header("UI")]
    [SerializeField] private Canvas _finalCanvas;
    [SerializeField] private Sprite _imageVictory;
    [SerializeField] private Sprite _imageFail;
    [SerializeField] private Image _imageRenderer;
    [SerializeField] private TextMeshProUGUI _burnedOutText;
    [SerializeField] private TextMeshProUGUI _extinguishedText;
    [SerializeField] private Button _returnButton;
    [SerializeField] private Button _retryButton;
    private bool _isReady = false;

    private void Awake()
    {
        Instance = this;

        if(Instance == null) { Instance = this; }
        else if (Instance != this) 
        {
            Destroy(this.gameObject); 
        }
        _extinguishedFires = 0;
        _burnedOutFires = 0;

        _finalCanvas.gameObject.SetActive(false);
    }

    private IEnumerator Start()
    {
        yield return null;
        _isReady = true;
    }

    private void OnEnable()
    {
        EventBus.OnExtinguished += CountExtinguishedFires;
        EventBus.OnBurnedOut += AddBurnedOutFires;

        _retryButton.onClick.AddListener(RetryLevel);
        _returnButton.onClick.AddListener(ReturnMainMenu);
    }

    private void OnDisable()
    {
        EventBus.OnExtinguished -= CountExtinguishedFires;
        EventBus.OnBurnedOut -= AddBurnedOutFires;

        _retryButton.onClick.RemoveListener(RetryLevel);
        _returnButton.onClick.RemoveListener(ReturnMainMenu);
    }

    private void CountExtinguishedFires(int quantity)
    {
        _extinguishedFires += quantity;
        CheckWinLoseCondition();
    }

    private void AddBurnedOutFires(int quantity)
    {
        _burnedOutFires += quantity;
        CheckWinLoseCondition();
    }

    private void CheckWinLoseCondition()
    {
        if (!_isReady) { return; } ;
        if(SceneManager.GetActiveScene().name == "Lvl1" || SceneManager.GetActiveScene().name == "Lvl2")
        {
            int totalInactiveFires = _extinguishedFires + _burnedOutFires;

            if (totalInactiveFires >= IIgnitableCount.Instance.IignitableCount)
            {
                if(_extinguishedFires >= _burnedOutFires) { EndGame(true); }
                else { EndGame(false); }
            }
        }
    }

    private void EndGame(bool isVictory)
    {
        _finalCanvas.gameObject.SetActive(true);
        if (isVictory)
        {
            _imageRenderer.sprite = _imageVictory;
            StatsText();
            if(SceneManager.GetActiveScene().name == "Lvl1") 
            { 
                JsonConverter.Instance.PlayerInfo.canAccessSecondLevel = true;
                JsonConverter.Instance.SaveJson();
            }
        }
        else
        {
            _imageRenderer.sprite = _imageFail;
            StatsText();
        }

        Time.timeScale = 0f;
    }

    private void RetryLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f;
    }

    private void ReturnMainMenu()
    {
        Time.timeScale = 1f;
        ScenesManager.Instance.LoadMenu();
    }

    private void StatsText()
    {
        _burnedOutText.text = "Burned Out Fires: " + _burnedOutFires.ToString();
        _burnedOutText.color = Color.red;

        _extinguishedText.text = "Extinguished Fires: " + _extinguishedFires.ToString();
        _extinguishedText.color = Color.blue;
    }

}

