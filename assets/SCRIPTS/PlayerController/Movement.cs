using UnityEngine;
using UnityEngine.UI;

public class Movement : MonoBehaviour
{
    public float speed = 5f;
    public float jump = 2f;
    public float gravity = -9.81f;
    public float speedMultiplier = 2f;

    [Header("Stamina Settings")]
    public Image stamBar;          
    public float maxStamina = 100f;
    public float staminaDrain = 25f; 
    public float staminaRegen = 15f; 

    [Header("Exhaustion Screen Overlay")]
    public GameObject exhaustedCanvas;
    public Image exhaustedImage;
    public float pulseSpeed = 0.5f;
    public float minAlpha = 0.1f;
    public float maxAlpha = 0.4f;
    
    private float currentStamina;
    private bool isSprinting = false;
    private bool isExhausted = false;

    private CharacterController cc;
    private Vector3 velocity;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        currentStamina = maxStamina;

        if (exhaustedCanvas != null)
        {
            exhaustedCanvas.SetActive(false);
        }
    }

    void Update()
    {
        Vector3 move = transform.right * Input.GetAxis("Horizontal") + transform.forward * Input.GetAxis("Vertical");
        move = Vector3.ClampMagnitude(move, 1f);

        if (!isExhausted && Input.GetKey(KeyCode.LeftShift) && move.magnitude > 0.1f && currentStamina > 0f)
        {
            isSprinting = true;
            currentStamina -= staminaDrain * Time.deltaTime;

            if (currentStamina <= 0f)
            {
                currentStamina = 0f;
                isSprinting = false;
                isExhausted = true;

                if (exhaustedCanvas != null)
                    exhaustedCanvas.SetActive(true);
            }
        }
        else
        {
            isSprinting = false;
            currentStamina += staminaRegen * Time.deltaTime;

            if (currentStamina >= maxStamina)
            {
                currentStamina = maxStamina;
                isExhausted = false;

                if (exhaustedCanvas != null)
                    exhaustedCanvas.SetActive(false);
            }
        }

        if (isExhausted && exhaustedImage != null)
        {
            float alpha = Mathf.Lerp(minAlpha, maxAlpha, Mathf.PingPong(Time.time * pulseSpeed, 1f));
            Color c = exhaustedImage.color;
            c.a = alpha;
            exhaustedImage.color = c;
        }

        if (stamBar != null)
        {
            stamBar.fillAmount = currentStamina / maxStamina;
        }

        float currentSpeed = isSprinting ? speed * speedMultiplier : speed;
        cc.Move(move * currentSpeed * Time.deltaTime);

        if (cc.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        if (Input.GetButtonDown("Jump") && cc.isGrounded)
            velocity.y = Mathf.Sqrt(jump * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;
        cc.Move(velocity * Time.deltaTime);
    }
}
