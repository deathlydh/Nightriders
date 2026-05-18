using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;
using YG;
using PlayerPrefs = RedefineYG.PlayerPrefs;

public class ShopButton : MonoBehaviour
{
    [FormerlySerializedAs("carPrice")]
    public int price = 100; // Цена машинки
    public Button buyButton; // Кнопка покупки
    public Text statusText; // Текстовое поле для вывода статуса покупки
    public GameObject cars; // Массив доступных машинок
    [FormerlySerializedAs("CarIndex")]
    public int carIndex = 0;

    private ShopManager shopManager;

    private void Start()
    {
        buyButton.onClick.AddListener(BuyCar);

        if (YandexGame.savesData.unlockedCars == null || YandexGame.savesData.unlockedCars.Length == 0)
        {
            YandexGame.savesData.unlockedCars = new bool[50];
        }
        YandexGame.savesData.unlockedCars[0] = true;
        UpdateInfo();
    }

    public void SetManager(ShopManager manager)
    {
        shopManager = manager;
    }

    public void SetCarIndex(int newIndex)
    {
        carIndex = newIndex;
        UpdateInfo();
    }

    public void UpdateInfo()
    {
        int currentCarIndex = PlayerPrefs.GetInt("CurrentCar", 0);

        if (currentCarIndex == carIndex)
        {
            statusText.text = GetLocalizedString("Selected", "Выбрано", "Seçildi");
        }
        else if (YandexGame.savesData.unlockedCars != null && YandexGame.savesData.unlockedCars.Length > carIndex && YandexGame.savesData.unlockedCars[carIndex])
        {
            statusText.text = GetLocalizedString("Purchased", "Куплено", "Satın Alındı");
        }
        else
        {
            string priceText = GetLocalizedString("Price: ", "Цена: ", "Fiyat: ") + price + GetLocalizedString(" coins", " монет", " madeni para");
            statusText.text = priceText;
        }
    }

    private string GetLocalizedString(string defaultText, string russianText, string turkishText)
    {
        string localizedText = defaultText;

        if (YG2.envir.language == "ru")
        {
            localizedText = russianText;
        }
        else if (YG2.envir.language == "tr")
        {
            localizedText = turkishText;
        }

        return localizedText;
    }

    public void BuyCar()
    {
        bool isBought = YandexGame.savesData.unlockedCars != null && YandexGame.savesData.unlockedCars.Length > carIndex && YandexGame.savesData.unlockedCars[carIndex];

        if (!isBought)
        {
            if (YandexGame.savesData.money >= price)
            {
                YandexGame.savesData.money -= price;

                if (YandexGame.savesData.unlockedCars == null || YandexGame.savesData.unlockedCars.Length <= carIndex)
                {
                    bool[] newArr = new bool[Mathf.Max(50, carIndex + 1)];
                    if (YandexGame.savesData.unlockedCars != null)
                    {
                        YandexGame.savesData.unlockedCars.CopyTo(newArr, 0);
                    }
                    YandexGame.savesData.unlockedCars = newArr;
                }

                YandexGame.savesData.unlockedCars[carIndex] = true;
                PlayerPrefs.SetInt("CurrentCar", carIndex);
                YandexGame.SaveProgress();
                UpdateInfo();

                if (shopManager != null)
                {
                    shopManager.UpdateInfoButton();
                }
            }
            else
            {
                Debug.Log("Не хватает денег");
            }
        }
        else
        {
            Debug.Log("Машина уже куплена, назначить основной");
            PlayerPrefs.SetInt("CurrentCar", carIndex);
            UpdateInfo();

            if (shopManager != null)
            {
                shopManager.UpdateInfoButton();
            }
        }
    }
}
