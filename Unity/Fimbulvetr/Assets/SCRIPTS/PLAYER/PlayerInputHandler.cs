using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    // private float LeftRight;
    // private float BackForth;

    public float speed = 5f;
    public float jump = 2f;
    public float gravity = -9.81f;
    public float speedMultiplier = 2f;

    public Rigidbody rb;
    public CharacterController cc;
    private Vector3 velocity;

    private void Update()
    {
        Vector3 MOVE = transform.right * Input.GetAxis("Right") + transform.forward * Input.GetAxis("Forward");

         
        float currentSpeed = speed * speedMultiplier ;
        cc.Move(MOVE * currentSpeed * Time.deltaTime);
    }

    // private void MovementHandler()
    // {

    // }

    // private void InputHandler()
    // {
    //     if (Input.)
    // }
}
