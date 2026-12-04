using UnityEngine;

/// <summary>
/// Animates water surface normal map scrolling and subtle shimmer for realistic river flow.
/// </summary>
public class WaterAnimator : MonoBehaviour
{
    public Vector2 flowSpeed = new Vector2(0.06f, 0.025f);
    public Vector2 secondarySpeed = new Vector2(-0.03f, 0.04f);

    private Material waterMat;
    private Vector2 offsetMain;
    private Vector2 offsetDetail;

    void Start()
    {
        Renderer rend = GetComponent<Renderer>();
        if (rend != null)
            waterMat = rend.material;
    }

    void Update()
    {
        if (waterMat == null || Time.timeScale == 0f) return;

        offsetMain += flowSpeed * Time.deltaTime;
        offsetDetail += secondarySpeed * Time.deltaTime;

        waterMat.SetTextureOffset("_MainTex", offsetMain);
        if (waterMat.HasProperty("_BumpMap"))
            waterMat.SetTextureOffset("_BumpMap", offsetDetail);
    }
}
