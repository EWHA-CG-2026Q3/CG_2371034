using UnityEngine;


public class Water_Flow : MonoBehaviour
{
    public Material waterMaterial;
    public Vector2 speed = new Vector2(0.03f, 0.015f);   // 초당 움직이는 양 (천천히)

    void Update()
    {
        waterMaterial.SetTextureOffset("_BaseMap", speed * Time.time);
    }
}
