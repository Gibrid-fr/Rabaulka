using UnityEngine;

public class cam : MonoBehaviour
{

    public GameObject ply;  
    [SerializeField] private float  sp;
    [SerializeField] private float sr;

    void Start()
    {
    }

    void Update()
    {
    }

    void LateUpdate()
    {
        transform.position=ply.transform.position+new Vector3(9, 18, 0);
        transform.eulerAngles = new Vector3(50f, -90f, 0);
    }
}
