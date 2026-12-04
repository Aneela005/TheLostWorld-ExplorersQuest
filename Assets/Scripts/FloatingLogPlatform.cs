using UnityEngine;

/// <summary>
/// Moving wooden log stepping platform across water gaps.
/// Smoothly carries a standing CharacterController player with the platform's motion.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class FloatingLogPlatform : MonoBehaviour
{
    public Vector3 moveAxis = Vector3.right;
    public float moveRange = 2.6f;
    public float moveSpeed = 1.6f;
    public float phaseOffset = 0f;
    public float bobAmplitude = 0.05f;

    private Vector3 startPos;
    private CharacterController activeRider;

    void Start()
    {
        startPos = transform.position;
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        Vector3 oldPos = transform.position;
        float lateral = Mathf.Sin(Time.time * moveSpeed + phaseOffset) * moveRange;
        float bob = Mathf.Sin(Time.time * 2.4f + phaseOffset) * bobAmplitude;
        Vector3 targetPos = startPos + moveAxis.normalized * lateral + new Vector3(0f, bob, 0f);

        transform.position = targetPos;
        Vector3 delta = targetPos - oldPos;

        if (activeRider != null && activeRider.enabled)
        {
            activeRider.Move(delta);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            activeRider = other.GetComponent<CharacterController>();
    }

    void OnTriggerStay(Collider other)
    {
        if (activeRider == null && other.CompareTag("Player"))
            activeRider = other.GetComponent<CharacterController>();
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            activeRider = null;
    }
}
