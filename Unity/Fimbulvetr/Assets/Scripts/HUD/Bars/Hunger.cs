using UnityEngine;
using UnityEngine.UI;

public class Hunger : MonoBehaviour
{
    public Image hungerBar;
    public GameObject Death;
    public float ratePerSecond = 0.01f;

    private bool hasLost = false;

    public void AddHunger(float amount)
    {
        if (hasLost || hungerBar == null) return;
        
        hungerBar.fillAmount = Mathf.Clamp01(hungerBar.fillAmount + amount);
    }

    private void Update()
    {
        if (hasLost) return;

        if (hungerBar != null)
        {
            hungerBar.fillAmount = Mathf.Clamp01(hungerBar.fillAmount - ratePerSecond * Time.deltaTime);

            if (hungerBar.fillAmount <= 0f)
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