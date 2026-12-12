using UnityEngine;

// 둥근 방패 모양(볼록한 원판): S23 Bilinear Patch의 (u, v) 격자에서 점 위치 공식을 바꿈
// u = 둘레 각도, v = 중심에서 가장자리까지의 거리
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_WaterCircle_Mesh : MonoBehaviour
{
    void OnEnable()
    {
        int uSegments = 48;   // 둘레 칸 수
        int vSegments = 16;   // 중심~가장자리 칸 수 (물결 고리가 부드럽게 보이도록 넉넉히)
        float radius = 1f;
        float height = 0.3f;

        int uCount = uSegments + 1;
        int vCount = vSegments + 1;

        Vector3[] vertices = new Vector3[uCount * vCount];
        Vector2[] uv = new Vector2[vertices.Length];

        // 점 찍기
        for (int j = 0; j < vCount; j++)
        {
            float v = (float)j / vSegments;
            for (int i = 0; i < uCount; i++)
            {
                float u = (float)i / uSegments;
                int index = j * uCount + i;

                float angle = u * 2 * Mathf.PI;
                float r = v * radius;
                float y = height * Mathf.Sqrt(1 - v * v);   // 납작한 반구: 가운데는 평평, 가장자리는 가파르게 내려감

                vertices[index] = new Vector3(Mathf.Cos(angle) * r, y, Mathf.Sin(angle) * r);
                uv[index] = new Vector2(u, v);    // v = 중심에서의 거리 (셰이더가 물결 계산에 씀)
            }
        }

        // 점 잇기 (윗면이 앞면)
        int[] triangles = new int[uSegments * vSegments * 6];
        int t = 0;
        for (int j = 0; j < vSegments; j++)
        {
            for (int i = 0; i < uSegments; i++)
            {
                int a = j * uCount + i;
                int b = a + 1;
                int c = a + uCount;
                int d = c + 1;

                triangles[t++] = a; triangles[t++] = b; triangles[t++] = c;
                triangles[t++] = b; triangles[t++] = d; triangles[t++] = c;
            }
        }

        Mesh mesh = new Mesh();
        mesh.name = "Shield";
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }
}
