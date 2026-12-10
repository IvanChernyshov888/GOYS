using UnityEngine;

public class Horse : MonoBehaviour
{
    [SerializeField] GameObject destroyObj;
    [SerializeField] GameObject button;
    
    public void ButtonDown()
    {
        Vector3 pos =  button.transform.position;
        pos.y -= 0.02f;
        button.transform.position = pos;
    }

    public void DestroyObject()
    {
        Destroy(destroyObj);
    }
}
