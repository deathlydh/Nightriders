using UnityEngine;
using YG;
using UnityEngine.UI;
using PlayerPrefs = RedefineYG.PlayerPrefs;

public class CoinText : MonoBehaviour
{
    public Text coinText;  // <-- Текстовое поле для монет

    public int currentCoins = 0;
    [SerializeField] private Button FirstButtonReward;

    private void Start()
    {
        if (coinText == null)
        {
            Debug.LogError("CoinText: Text component not assigned in the inspector!");
            return;
        }

        currentCoins = PlayerPrefs.GetInt("SavedPoints", 0);
        UpdateCoins(currentCoins);
        
        // Показ межстраничной рекламы при загрузке 
        YG2.InterstitialAdvShow();
        
        FirstButtonReward.onClick.AddListener(delegate { ExampleOpenRewardAd(1); });
        
        if (YG2.isSDKEnabled)
        {
            LoadSaveCloud();
        }
    }

    public void LoadSaveCloud()
    {
        if (coinText != null)
        {
            // Здесь мы закомментировали savesData, так как мы ждем генерации модуля Storage от YG2
            // coinText.text = YG2.saves.coins.ToString(); 
        }
        else
        {
            Debug.LogError("CoinText component not found in the same GameObject or its children!");
        }
    }

    public void UpdateCoins(int coins)
    {
        if (coinText != null)
        {
            coinText.text = coins.ToString();
            MySave();
        }
        else
        {
            Debug.LogError("CoinText component not found in the same GameObject or its children!");
        }
    }

    private void Rewarded(int id)
    {
        if (id == 1)
        {
            AddMoney(2000);
        }
    }

    public void AddMoney(int coins)
    {
        currentCoins += coins;
        PlayerPrefs.SetInt("SavedPoints", currentCoins);
        UpdateCoins(currentCoins);
    }

    private void ExampleOpenRewardAd(int id)
    {
        // Вызов встроенной рекламы YG2
        YG2.RewardedAdvShow(id.ToString());
    }

    private void OnEnable()
    {
        YG2.onRewardAdv += RewardedYG2;
        YG2.onGetSDKData += LoadSaveCloud;
    }

    private void OnDisable()
    {
        YG2.onRewardAdv -= RewardedYG2;
        YG2.onGetSDKData -= LoadSaveCloud;
    }

    private void RewardedYG2(string idString)
    {
        // Адаптер для вызова Reward метода старого плагина
        if (int.TryParse(idString, out int id))
        {
            Rewarded(id);
        }
    }

    private void MySave()
    {
        // Пока мы сохраняем локально, но тут будет облако после сборки Storage
        // YG2.saves.coins = currentCoins;
        YG2.SaveProgress();
    }
}
