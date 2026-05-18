using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class ShopButtonTests
{
    private GameObject shopButtonObj;
    private ShopButton shopButton;
    private GameObject shopManagerObj;
    private ShopManager shopManager;

    [SetUp]
    public void Setup()
    {
        // Setup YandexGame mock state
        YandexGame.savesData = new SavesYG();
        YandexGame.savesData.unlockedCars = new bool[10];

        // Ensure YandexGame exists
        if (YandexGame.Instance == null)
        {
            GameObject ygObj = new GameObject("YandexGame");
            ygObj.AddComponent<YandexGame>();
        }

        // Mock YG2 environment for GetLocalizedString
        YG2.envir = new YG2.EnvirData();
        YG2.envir.language = "en";

        // Create ShopManager
        shopManagerObj = new GameObject("ShopManagerObj");
        shopManager = shopManagerObj.AddComponent<ShopManager>();

        // Create ShopButton
        shopButtonObj = new GameObject("ShopButtonObj");
        shopButton = shopButtonObj.AddComponent<ShopButton>();
        shopButton.buyButton = shopButtonObj.AddComponent<Button>();
        shopButton.statusText = shopButtonObj.AddComponent<Text>();
        shopButton.price = 100;
        shopButton.carIndex = 1;

        // Set ShopManager
        shopButton.SetManager(shopManager);

        RedefineYG.PlayerPrefs.DeleteAll();
    }

    [TearDown]
    public void Teardown()
    {
        UnityEngine.Object.DestroyImmediate(shopButtonObj);
        UnityEngine.Object.DestroyImmediate(shopManagerObj);

        if (YandexGame.Instance != null)
        {
            UnityEngine.Object.DestroyImmediate(YandexGame.Instance.gameObject);
        }
    }

    [Test]
    public void BuyCar_WithSufficientMoney_DecreasesMoneyAndUnlocksCarAndSetsCurrent()
    {
        // Arrange
        YandexGame.savesData.money = 150;
        shopButton.price = 100;
        shopButton.carIndex = 1;
        YandexGame.savesData.unlockedCars[1] = false;

        // Act
        shopButton.BuyCar();

        // Assert
        Assert.AreEqual(50, YandexGame.savesData.money);
        Assert.IsTrue(YandexGame.savesData.unlockedCars[1]);
        Assert.AreEqual(1, RedefineYG.PlayerPrefs.GetInt("CurrentCar", 0));
    }

    [Test]
    public void BuyCar_WithInsufficientMoney_DoesNotDecreaseMoneyAndDoesNotUnlockCar()
    {
        // Arrange
        YandexGame.savesData.money = 50;
        shopButton.price = 100;
        shopButton.carIndex = 1;
        YandexGame.savesData.unlockedCars[1] = false;

        // Act
        shopButton.BuyCar();

        // Assert
        Assert.AreEqual(50, YandexGame.savesData.money);
        Assert.IsFalse(YandexGame.savesData.unlockedCars[1]);
        Assert.AreNotEqual(1, RedefineYG.PlayerPrefs.GetInt("CurrentCar", 0));
    }

    [Test]
    public void BuyCar_ExactMoney_DecreasesMoneyAndUnlocksCar()
    {
        // Arrange
        YandexGame.savesData.money = 100;
        shopButton.price = 100;
        shopButton.carIndex = 1;
        YandexGame.savesData.unlockedCars[1] = false;

        // Act
        shopButton.BuyCar();

        // Assert
        Assert.AreEqual(0, YandexGame.savesData.money);
        Assert.IsTrue(YandexGame.savesData.unlockedCars[1]);
    }

    [Test]
    public void BuyCar_AlreadyUnlocked_DoesNotDecreaseMoneyButSetsCurrentCar()
    {
        // Arrange
        YandexGame.savesData.money = 150;
        shopButton.price = 100;
        shopButton.carIndex = 1;
        YandexGame.savesData.unlockedCars[1] = true;

        // Act
        shopButton.BuyCar();

        // Assert
        Assert.AreEqual(150, YandexGame.savesData.money); // Money should be unchanged
        Assert.AreEqual(1, RedefineYG.PlayerPrefs.GetInt("CurrentCar", 0));
    }
}
