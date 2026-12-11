using UnityEngine;

public class FlaLig : MonoBehaviour
{
    [SerializeField] Light lighh;
    void Start()
    {
        lighh = GetComponent<Light>();
    }

    // Update is called once per frame
    void Update()
    {
        lighh.intensity -= Time.deltaTime;
    }
}
