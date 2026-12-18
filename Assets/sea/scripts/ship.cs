using UnityEngine;
using UnityEngine.InputSystem;

public class ship : MonoBehaviour
{
    public float sp = 0f;
    public float a = 5f;
    public float sr = 2f;
    public float MxS = 25f;
    public float MnS = -15f;
    private Vector3 spawnPosition;

    public InputAction MvAc;
    public Vector2 vt;

    void Start()
    {
        MvAc.Enable();
        spawnPosition = transform.position;
    }

    void Update()
    {
        vt=MvAc.ReadValue<Vector2>();
        if (vt.y!=0 && sp<MxS && sp>MnS) sp+=a*vt.y*Time.deltaTime*5;
        else if (vt.y==0 && sp>1) sp-=a*Time.deltaTime*3;
        else if (vt.y==0 && sp<-1) sp+=a*Time.deltaTime*3;
        else if (vt.y==0 && (1>sp||sp>-1)) sp=0;
        transform.Translate(Vector3.left*Time.deltaTime*sp);
        transform.Rotate(Vector3.forward*Time.deltaTime*vt.x*sp*sr);
    }
    void LateUpdate()
    {
        if (Mathf.Abs(transform.position.x) > 250f || Mathf.Abs(transform.position.z)>250f) transform.position = spawnPosition;
    }
}
