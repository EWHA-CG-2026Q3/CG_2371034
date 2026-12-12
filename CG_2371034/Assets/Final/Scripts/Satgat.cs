using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Satgat : MonoBehaviour
{
    void OnEnable()
    {
        int uSegments = 48;   // 둘레 칸 수
        int vSegments = 6;    // 꼭대기~챙 칸 수
        float radius = 1f;
        float height = 0.6f;

        int uCount = uSegments + 1;
        int vCount = vSegments + 1;
        int half = uCount * vCount;   // 바깥면 점 개수. 안쪽면 점은 이 뒤에 저장

        Vector3[] vertices = new Vector3[half * 2];
        Vector2[] uv = new Vector2[half * 2];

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
                float y = height * (1 - v);   // 꼭대기에서 챙까지 곧게 내려가는 원뿔

                Vector3 p = new Vector3(Mathf.Cos(angle) * r, y, Mathf.Sin(angle) * r);

                // 같은 자리에 점을 하나 더 둠 → 안쪽면
                vertices[index] = p;
                vertices[index + half] = p;
                uv[index] = new Vector2(u, v);
                uv[index + half] = new Vector2(u, v);
            }
        }

        // 점 잇기
        int[] triangles = new int[uSegments * vSegments * 12];
        int t = 0;
        for (int j = 0; j < vSegments; j++)
        {
            for (int i = 0; i < uSegments; i++)
            {
                int a = j * uCount + i;
                int b = a + 1;
                int c = a + uCount;
                int d = c + 1;

                // 바깥면
                triangles[t++] = a; triangles[t++] = b; triangles[t++] = c;
                triangles[t++] = b; triangles[t++] = d; triangles[t++] = c;

                // 안쪽면
                triangles[t++] = a + half; triangles[t++] = c + half; triangles[t++] = b + half;
                triangles[t++] = b + half; triangles[t++] = c + half; triangles[t++] = d + half;
            }
        }

        Mesh mesh = new Mesh();

        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }
}
