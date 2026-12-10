using UnityEngine;

public class Lamp : MonoBehaviour
{
    bool isOn = false;

    [SerializeField] GameObject lamp;
    
    public void Light()
    {
        if (isOn)
        {
            lamp.SetActive(false);
            isOn = false;
        }
        else
        {
            lamp.SetActive(true);
            isOn = true;
        }
    }
}
