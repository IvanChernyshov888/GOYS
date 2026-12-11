using UnityEditor.XR;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFlashlight : MonoBehaviour
{
    [SerializeField] GameObject flash;
    [SerializeField] Light lig;
    bool isFl;
    bool isOnFl;

    void Start()
    {
        //lig = GetComponent<Light>();
    }
    
    void Update()
    {
        //lig.intensity -= Time.deltaTime;
    }

    public void OnFlash(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            isFl = !isFl;
            flash.SetActive(isFl);
        }
    }
}
