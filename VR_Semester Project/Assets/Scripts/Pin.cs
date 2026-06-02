using UnityEngine;

public class Pin : MonoBehaviour {

    public bool isKnockedDown = false;
    public bool isCounted = false;

    private Vector3 startPos;
    private Quaternion startRot;
    private Rigidbody rb;
    private AudioSource audioSource;


    void Start() {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        startPos = transform.position;
        startRot = transform.rotation;
    }

    void Update() {
        if (Vector3.Angle(transform.forward, Vector3.up) > 45f) {
            isKnockedDown = true;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("BowlingBall"))
            audioSource.Play();
    }

    public void ResetPin() {
        transform.position = startPos;
        transform.rotation = startRot;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        isKnockedDown = false;
        isCounted = false;

        gameObject.SetActive(true);
    }
}