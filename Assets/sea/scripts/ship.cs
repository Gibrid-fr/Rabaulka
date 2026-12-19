using UnityEngine;
using UnityEngine.InputSystem;

public class ship : MonoBehaviour
{
    [SerializeField] private float sp; //
    public float a = 5f;
    public float ar = 2f;
    [SerializeField] private float sr;
    public float MxS = 25f;
    public float MnS = -15f;
    public float MxSr = 5f;
    public int mxhp = 5;
    public int hp = 5;
    private Vector3 spawnPosition;
    public int ms = 0;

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
        if (vt.y!=0 && sp<MxS-ms && sp>MnS+ms) sp+=(a*vt.y*Time.deltaTime*5);
        else if (sp>1) sp-=a*Time.deltaTime*3;
        else if (sp<-1) sp+=a*Time.deltaTime*3;
        else if (1>Mathf.Abs(sp)) sp=0;

        if (vt.x!=0 && Mathf.Abs(sr)<MxSr) sr+=ar*vt.x*Time.deltaTime*5;
        else if (vt.x==0 && sr>1) sr-=ar*Time.deltaTime*3;
        else if (vt.x==0 && sr<-1) sr+=ar*Time.deltaTime*3;
        else if (vt.x==0 && (1>Mathf.Abs(sr))) sr=0;

        transform.Translate(Vector3.left*Time.deltaTime*sp);
        transform.Rotate(Vector3.forward*Time.deltaTime*sp*sr);
    }
    void LateUpdate()
    {
        if (Mathf.Abs(transform.position.x) > 250f || Mathf.Abs(transform.position.z)>250f) transform.position = spawnPosition;
    }
}
