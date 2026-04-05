using UnityEngine;
using UnityEngine.UI;
using YG;

public class Speedometer : MonoBehaviour
{
    public Rigidbody target;
    public float maxSpeed = 0.0f; 

    [Header("UI")]
    public Text speedLabel;

    private float speed = 0.0f;

    private void Update()
    {
        if (target != null)
        {
            speed = target.linearVelocity.magnitude * 3.6f;

            if (speedLabel != null)
            {
                string speedText = "";
                // Use YG2.envir.language for PluginYG2
                if (YG2.envir.language == "ru")
                {
                    speedText = ((int)speed) + " км/ч";
                }
                else if (YG2.envir.language == "tr")
                {
                    speedText = ((int)speed) + " km/s";
                }
                else
                    speedText = ((int)speed) + " km/h";

                speedLabel.text = speedText;
            }
        }
    }
}
