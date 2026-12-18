using UnityEngine;

public class cam : MonoBehaviour
{
    public GameObject ply;

    void LateUpdate()
    {
        transform.position=ply.transform.position+new Vector3(9, 18, 0);
    }
}
