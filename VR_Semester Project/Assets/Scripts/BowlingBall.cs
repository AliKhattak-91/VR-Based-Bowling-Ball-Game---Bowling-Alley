using UnityEngine;

public class BowlingBall : MonoBehaviour
{
   private Rigidbody rb;
   private Vector3 startPos;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPos = transform.position;
    }

    public void ResetBall()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = startPos;
        // gameObject.SetActive(false);
    }
}
