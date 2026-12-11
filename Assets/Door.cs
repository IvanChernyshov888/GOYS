using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private Transform[] door;
    public float offset = 3f;       // на сколько отъезжает
    public float speed = 2f; 
    private bool playerInside = false;

    Vector3 closedPos;
    Vector3 openPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        closedPos = door[0].position;
        openPos = closedPos + Vector3.forward * offset;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 target = playerInside ? openPos : closedPos;
        for (int i = 0; i < door.Length; i++)
        {
            door[i].position = Vector3.MoveTowards(door[i].position, target, speed * Time.deltaTime);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
        }
    }
}
