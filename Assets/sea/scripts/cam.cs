using UnityEngine;

public class cam : MonoBehaviour
{

    public GameObject ply;  
    // [SerializeField] private float  MxS;
    // [SerializeField] private float  MnS;
    // [SerializeField] private float  a;
    [SerializeField] private float  sp;
    // [SerializeField] private float ms;
    [SerializeField] private float sr;
    // private Vector3 PlI;
    // private Vector3 sv;
    // public Vector2 vt;

    void Start()
    {
        // MxS = GameObject.Find("lodka_wip3").GetComponent<ship>().MxS;
        // MnS = GameObject.Find("lodka_wip3").GetComponent<ship>().MnS;
        // a = GameObject.Find("lodka_wip3").GetComponent<ship>().a;
        // PlI =GameObject.Find("lodka_wip3").GetComponent<Vector3>();
        // sr = GameObject.Find("lodka_wip3").GetComponent<ship>().sr;
    }

    void Update()
    {
        // sp = GameObject.Find("lodka_wip3").GetComponent<ship>().sp;
        // sv = PlI.sv;
        // ms = GameObject.Find("lodka_wip3").GetComponent<ship>().ms;
        // vt = GameObject.Find("lodka_wip3").GetComponent<ship>().vt;
    }

    void LateUpdate()
    {

        // if (vt.y!=0 && sp<MxS-ms && sp>MnS) sp+=a*vt.y*Time.deltaTime*3;
        // else if (vt.y==0 && sp>1) sp-=a*Time.deltaTime*2;
        // else if (vt.y==0 && sp<-1) sp+=a*Time.deltaTime*2;
        // else if (vt.y==0 && (1>sp||sp>-1)) sp=0;
        // transform.Translate(Vector3.forward*Time.deltaTime*sp);
        // transform.eulerAngles +=new Vector3(50f, -90f, 0); 
        // transform.Rotate(Vector3.up*Time.deltaTime*sr);
        transform.position=ply.transform.position+new Vector3(9, 18, 0);
        transform.eulerAngles = new Vector3(50f, -90f, 0);
    }
}
