using UnityEngine;
using UnityEngine.InputSystem;

public class ship2 : MonoBehaviour
{
    public float a;
    private float sp;
    private float sr;
    public float ar;
    public Rigidbody rb;
    public InputAction MvAc;
    public Vector2 vt;


    void Start()
    {
        MvAc.Enable();
        rb= GetComponent<Rigidbody>();
        // ve = rb.linearVelocity;
    }

    void FixedUpdate()
    {
        // velocity = rb.linearVelocity;
        sp = rb.linearVelocity.magnitude;
        sr = rb.angularVelocity.magnitude;
        vt=MvAc.ReadValue<Vector2>();
        if (sp<40) rb.AddRelativeForce(Vector3.left*a*vt.y*Time.deltaTime);
        if (sr<3) rb.AddTorque(Vector3.up*ar*vt.x*Time.deltaTime);
    }
}
