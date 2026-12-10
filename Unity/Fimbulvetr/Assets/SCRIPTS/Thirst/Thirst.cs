using UnityEngine;
using UnityEngine.UI;

public class Thirst : MonoBehaviour
{
    public Image thirstBar;
    public GameObject Death;
    public float ratePerSecond = 0.01f;

    private bool hasLost = false;

    public void AddThirst(float amount)
    {
        if (hasLost || thirstBar == null) return;
        
        thirstBar.fillAmount = Mathf.Clamp01(thirstBar.fillAmount + amount);
    }

    private void Update()
    {
        if (hasLost) return;

        if (thirstBar != null)
        {
            thirstBar.fillAmount = Mathf.Clamp01(thirstBar.fillAmount - ratePerSecond * Time.deltaTime);

            if (thirstBar.fillAmount <= 0f)
            {
                TriggerLose();
            }
        }
    }

    private void TriggerLose()
    {
        hasLost = true;

        if (Death != null)
        {
            Death.SetActive(true);
        }

        Time.timeScale = 0f;
    }
}

