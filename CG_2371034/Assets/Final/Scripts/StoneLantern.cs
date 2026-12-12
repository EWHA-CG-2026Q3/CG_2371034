using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class StoneLantern : MonoBehaviour
{
    [Range(3, 12)] public int sides = 6;   // 각 수 (6이면 육각 석등)

    Mesh mesh;

    void OnEnable()
    {
        mesh = new Mesh();
        mesh.name = "StoneLantern";
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    void Update()
    {
        BuildMesh();
    }

    void BuildMesh()
    {
        //                     기둥   중대석  화사석  지붕   보주
        float[] heights =      { 0.5f,  0.1f,  0.28f, 0.15f, 0.12f };
        float[] bottomRadius = { 0.12f, 0.22f, 0.2f,  0.45f, 0.1f };
        float[] topRadius =    { 0.12f, 0.3f,  0.2f,  0.12f, 0f   };
        int firePart = 2;   // 화사석 번호


        //                아래   위     왼쪽   오른쪽
        float[] rx0 = { 0f,    0f,    0f,    0.7f };
        float[] rx1 = { 1f,    1f,    0.3f,  1f   };
        float[] ry0 = { 0f,    0.75f, 0.3f,  0.3f };
        float[] ry1 = { 0.3f,  1f,    0.75f, 0.75f };

        int partCount = heights.Length;


        Vector3[] vertices = new Vector3[(partCount - 1) * sides * 10 + sides * 32];
        Vector2[] uv = new Vector2[vertices.Length];
        int[] triangles = new int[(partCount - 1) * sides * 12 + sides * 48];

        int vi = 0;   
        int ti = 0;   /
        float y0 = 0;

        for (int p = 0; p < partCount; p++)
        {
            float y1 = y0 + heights[p];
            float rb = bottomRadius[p];
            float rt = topRadius[p];

            // 한 면의 아래 폭, 위 폭
            float wb = 2 * rb * Mathf.Sin(Mathf.PI / sides);
            float wt = 2 * rt * Mathf.Sin(Mathf.PI / sides);

            for (int s = 0; s < sides; s++)
            {
                float a0 = (float)s / sides * 2 * Mathf.PI;
                float a1 = (float)(s + 1) / sides * 2 * Mathf.PI;

                Vector3 b0 = new Vector3(Mathf.Cos(a0) * rb, y0, Mathf.Sin(a0) * rb);
                Vector3 b1 = new Vector3(Mathf.Cos(a1) * rb, y0, Mathf.Sin(a1) * rb);
                Vector3 t0 = new Vector3(Mathf.Cos(a0) * rt, y1, Mathf.Sin(a0) * rt);
                Vector3 t1 = new Vector3(Mathf.Cos(a1) * rt, y1, Mathf.Sin(a1) * rt);

                if (p == firePart)
                {
                    // 창 둘레 사각형 4개. 윗면, 아랫면은 없음 -> 속이 빔
                    for (int k = 0; k < 4; k++)
                    {
    
                        Vector3 q0 = Vector3.Lerp(b0, b1, rx0[k]) + Vector3.up * (ry0[k] * heights[p]);
                        Vector3 q1 = Vector3.Lerp(b0, b1, rx1[k]) + Vector3.up * (ry0[k] * heights[p]);
                        Vector3 q2 = Vector3.Lerp(b0, b1, rx0[k]) + Vector3.up * (ry1[k] * heights[p]);
                        Vector3 q3 = Vector3.Lerp(b0, b1, rx1[k]) + Vector3.up * (ry1[k] * heights[p]);

                        Vector2 u0 = new Vector2(rx0[k] * wb, q0.y);
                        Vector2 u1 = new Vector2(rx1[k] * wb, q1.y);
                        Vector2 u2 = new Vector2(rx0[k] * wb, q2.y);
                        Vector2 u3 = new Vector2(rx1[k] * wb, q3.y);

                        // 바깥면
                        vertices[vi] = q0; vertices[vi + 1] = q1; vertices[vi + 2] = q2; vertices[vi + 3] = q3;
                        uv[vi] = u0; uv[vi + 1] = u1; uv[vi + 2] = u2; uv[vi + 3] = u3;
                        triangles[ti++] = vi;     triangles[ti++] = vi + 2; triangles[ti++] = vi + 1;
                        triangles[ti++] = vi + 1; triangles[ti++] = vi + 2; triangles[ti++] = vi + 3;
                        vi += 4;

                        // 안쪽면
                        vertices[vi] = q0; vertices[vi + 1] = q1; vertices[vi + 2] = q2; vertices[vi + 3] = q3;
                        uv[vi] = u0; uv[vi + 1] = u1; uv[vi + 2] = u2; uv[vi + 3] = u3;
                        triangles[ti++] = vi;     triangles[ti++] = vi + 1; triangles[ti++] = vi + 2;
                        triangles[ti++] = vi + 1; triangles[ti++] = vi + 3; triangles[ti++] = vi + 2;
                        vi += 4;
                    }
                    continue;
                }

                Vector3 topCenter = new Vector3(0, y1, 0);
                Vector3 bottomCenter = new Vector3(0, y0, 0);

                // 옆면
                vertices[vi] = b0;     uv[vi] = new Vector2(0, y0);
                vertices[vi + 1] = b1; uv[vi + 1] = new Vector2(wb, y0);
                vertices[vi + 2] = t0; uv[vi + 2] = new Vector2((wb - wt) / 2, y1);
                vertices[vi + 3] = t1; uv[vi + 3] = new Vector2((wb + wt) / 2, y1);
                triangles[ti++] = vi;     triangles[ti++] = vi + 2; triangles[ti++] = vi + 1;
                triangles[ti++] = vi + 1; triangles[ti++] = vi + 2; triangles[ti++] = vi + 3;
                vi += 4;

                // 윗면 조각
                vertices[vi] = topCenter; uv[vi] = new Vector2(0, 0);
                vertices[vi + 1] = t1;    uv[vi + 1] = new Vector2(t1.x, t1.z);
                vertices[vi + 2] = t0;    uv[vi + 2] = new Vector2(t0.x, t0.z);
                triangles[ti++] = vi; triangles[ti++] = vi + 1; triangles[ti++] = vi + 2;
                vi += 3;

                // 아랫면 조각
                vertices[vi] = bottomCenter; uv[vi] = new Vector2(0, 0);
                vertices[vi + 1] = b0;       uv[vi + 1] = new Vector2(b0.x, b0.z);
                vertices[vi + 2] = b1;       uv[vi + 2] = new Vector2(b1.x, b1.z);
                triangles[ti++] = vi; triangles[ti++] = vi + 1; triangles[ti++] = vi + 2;
                vi += 3;
            }

            y0 = y1;   // 다음 부품은 이 부품 위에 쌓음
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();   // Normal Map이 제대로 보이려면 필요
        mesh.RecalculateBounds();
    }
}
