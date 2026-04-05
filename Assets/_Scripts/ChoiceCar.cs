using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ChoiceCar : MonoBehaviour
{
    [SerializeField] public GameObject[] AllCar;

    private void Start()
    {
        for (int i = 0; i < AllCar.Length; i++)
        {
            if (AllCar[i] != null)
                AllCar[i].SetActive(false);
        }

        int currentCarIndex = PlayerPrefs.GetInt("CurrentCar", 0);
        if (currentCarIndex >= 0 && currentCarIndex < AllCar.Length)
        {
            if (AllCar[currentCarIndex] != null)
                AllCar[currentCarIndex].SetActive(true);
        }
    }
}
