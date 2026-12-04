using UnityEngine;

public class HazardAndCrystal : MonoBehaviour
{
    public bool isCrystal = false;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (isCrystal)
        {
            transform.Rotate(Vector3.up * 70f * Time.deltaTime, Space.World);
            transform.position = startPos + new Vector3(0f, Mathf.Sin(Time.time * 2.2f) * 0.12f, 0f);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (isCrystal)
        {
            GameManager.Instance.CollectCrystal();
            gameObject.SetActive(false);
        }
        else
        {
            GameManager.Instance.LoseLife();
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (isCrystal && other.CompareTag("Player"))
        {
            GameManager.Instance.CollectCrystal();
            gameObject.SetActive(false);
        }
    }
}
