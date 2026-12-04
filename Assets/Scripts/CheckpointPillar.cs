using UnityEngine;

/// <summary>
/// Updates GameManager.respawnPoint and illuminates emerald green when Alex passes by.
/// </summary>
public class CheckpointPillar : MonoBehaviour
{
    public string checkpointName = "Checkpoint";
    public Renderer beaconRenderer;
    public Light beaconLight;
    public Material activeMaterial;
    public bool activateOnStart = false;

    private bool activated = false;

    void Start()
    {
        if (activateOnStart)
            ActivateVisualsOnly();
    }

    void OnTriggerEnter(Collider other)
    {
        if (activated || !other.CompareTag("Player")) return;

        activated = true;
        ActivateVisualsOnly();

        if (GameManager.Instance != null)
        {
            Vector3 safePos = transform.position + new Vector3(0f, 0.15f, 0f);
            GameManager.Instance.SetCheckpoint(safePos, checkpointName);
        }
    }

    private void ActivateVisualsOnly()
    {
        activated = true;
        if (beaconRenderer != null && activeMaterial != null)
            beaconRenderer.sharedMaterial = activeMaterial;

        if (beaconLight != null)
        {
            beaconLight.color = new Color(0.18f, 1.0f, 0.40f);
            beaconLight.intensity = 2.6f;
        }
    }
}
