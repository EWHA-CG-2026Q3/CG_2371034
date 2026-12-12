
using UnityEngine;

// Mid의 Swirl에 UV를 더한 버전 (모양은 같음)
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_Swirl : MonoBehaviour
{
    void OnEnable()
    {

        float[] ys =    { 0f, 0f, 0.5f, 1f, 1.5f, 2f, 2.5f, 3f, 3.5f, 4f, 4f };
        float[] sizes = { 0f, 1f, 1f,   1f, 1f,   1f, 1f,   1f, 1f,   1f, 0f };

        int sliceCount = ys.Length;   // 단면 수
        int ringCount = 12;           // 단면 하나의 점 수
        int rowCount = ringCount + 1; // UV 이음매용으로 첫 점과 같은 자리에 점 하나를 더 둠
        float twist = 20f;            // 한 층마다 더 돌리는 각도

        // 꼭짓점 찍기: 단면마다 점 13개 (마지막 점은 360도 = 첫 점과 같은 자리)
        Vector3[] points = new Vector3[sliceCount * rowCount];
        Vector2[] uv = new Vector2[points.Length];
        for (int s = 0; s < sliceCount; s++)
        {
            bool isOut = true;
            for (int j = 0; j < rowCount; j++)
            {
                float radius = 0.75f;
                if (isOut) radius = 1f;
                isOut = !isOut;

                float rad = (j * 30f + s * twist) * Mathf.Deg2Rad;
                float c = Mathf.Cos(rad);
                float sn = Mathf.Sin(rad);

                points[s * rowCount + j] = new Vector3(
                    c * radius * sizes[s],
                    ys[s],
                    sn * radius * sizes[s]);

                // UV: 가로 = 둘레를 따라 0~1, 세로 = 아래에서 위로 0~1
                uv[s * rowCount + j] = new Vector2((float)j / ringCount, (float)s / (sliceCount - 1));
            }
        }

        // 삼각형 잇기
        int[] triangles = new int[(sliceCount - 1) * ringCount * 6];
        int index = 0;
        for (int s = 0; s < sliceCount - 1; s++)
        {
            for (int j = 0; j < ringCount; j++)
            {
                int a = s * rowCount + j;
                int b = a + 1;                 // 마지막 칸도 이음매 점(13번째)과 이어짐
                int c = (s + 1) * rowCount + j;
                int d = c + 1;

                triangles[index++] = a;
                triangles[index++] = c;
                triangles[index++] = d;
                triangles[index++] = a;
                triangles[index++] = d;
                triangles[index++] = b;
            }
        }

        // 메시에 넣기
        Mesh mesh = new Mesh();
        mesh.vertices = points;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        GetComponent<MeshFilter>().sharedMesh = mesh;


        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer.sharedMaterial == null)
            meshRenderer.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Lit"));
    }
}
