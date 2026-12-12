using UnityEngine;


public class Lantern_SetPosition : MonoBehaviour
{
    public Material lanternMaterial;
    public Material[] fogLitMaterials;

    void Update()
    {
        for (int i = 0; i < fogLitMaterials.Length; i++)
        {
            fogLitMaterials[i].SetVector("_LanternPos", transform.position);
            fogLitMaterials[i].SetColor("_LanternColor", lanternMaterial.GetColor("_GlowColor"));
            fogLitMaterials[i].SetFloat("_LanternRange", lanternMaterial.GetFloat("_LanternRange"));
        }
    }
}
