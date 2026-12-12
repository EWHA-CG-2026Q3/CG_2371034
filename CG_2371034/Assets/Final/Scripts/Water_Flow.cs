using UnityEngine;


public class Water_Flow : MonoBehaviour
{
    public Material waterMaterial;
    public Vector2 flowSpeed = new Vector2(0.1f, 0.05f);   // 초당 움직이는 양

    void Update()
    {
        waterMaterial.SetTextureOffset("_BaseMap", flowSpeed * Time.time);
    }
}
