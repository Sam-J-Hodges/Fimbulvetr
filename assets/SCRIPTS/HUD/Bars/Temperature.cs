using UnityEngine;
using UnityEngine.UI;

public class BarTriggerController : MonoBehaviour
{
    public Image fillBar;
    public GameObject loseScreen;
    public float fillPerSecond = 0.1f;
    public float drainPerSecond = 0.025f;
    public float nightFreezeDrain = 0.05f;

    private bool hasLost = false;

    private void OnTriggerStay(Collider other)
    {
        if (hasLost) return;

        if (other.CompareTag("Increase"))
        {
            fillBar.fillAmount = Mathf.Clamp01(fillBar.fillAmount + fillPerSecond * Time.deltaTime);
        }
        else if (other.CompareTag("Decrease"))
        {
            fillBar.fillAmount = Mathf.Clamp01(fillBar.fillAmount - drainPerSecond * Time.deltaTime);

            if (fillBar.fillAmount <= 0f)
            {
                TriggerLose();
            }
        }
        else if (other.CompareTag("NightZone"))
        {
            fillBar.fillAmount = Mathf.Clamp01(fillBar.fillAmount - nightFreezeDrain * Time.deltaTime);

            if (fillBar.fillAmount <= 0f)
            {
                TriggerLose();
            }
        }
    }

    private void TriggerLose()
    {
        hasLost = true;
        
        if (loseScreen != null)
        {
            loseScreen.SetActive(true);
        }

        Time.timeScale = 0f;
    }
}