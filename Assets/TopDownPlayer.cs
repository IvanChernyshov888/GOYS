using UnityEngine;
using UnityEngine.InputSystem;

public class TopDownPlayer : MonoBehaviour
{
    [SerializeField] private float speed = 4f;

    private CharacterController con;
    private Vector2 move;

    void Awake()
    {
        con = GetComponent<CharacterController>();
    }
    
    public void OnMove(InputAction.CallbackContext context)
    {
        move = context.canceled ? Vector2.zero : context.ReadValue<Vector2>();
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 dir = new Vector3(move.x, 0f, move.y);
        Vector3 step = dir * speed * Time.deltaTime;
        con.Move(step);
    }
}
