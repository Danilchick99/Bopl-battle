using System;
using Unity.Collections;
using UnityEngine;

// Token: 0x02000047 RID: 71
public class RopeMesh : IDisposable
{
	// Token: 0x060001D9 RID: 473 RVA: 0x0001138A File Offset: 0x0000F58A
	public void Dispose()
	{
		this.vertices.Dispose();
		this.uvs.Dispose();
	}

	// Token: 0x060001DA RID: 474 RVA: 0x000113A4 File Offset: 0x0000F5A4
	public void SetMeshValues(int nrOfSegments)
	{
		int length = nrOfSegments * 2;
		int trianglesLength = (nrOfSegments - 1) * 6;
		this.mesh.Clear();
		this.mesh.SetVertices<Vector3>(this.vertices, 0, length);
		this.mesh.SetUVs<Vector2>(0, this.uvs, 0, length);
		this.mesh.SetTriangles(this.triangles, 0, trianglesLength, 0, true, 0);
	}

	// Token: 0x060001DB RID: 475 RVA: 0x00011404 File Offset: 0x0000F604
	public void UpdateMesh(RopeBody ropeBody, LevelType levelType)
	{
		if (!ropeBody.enabled)
		{
			return;
		}
		int segmentCount = ropeBody.segmentCount;
		Vec2[] segment = ropeBody.segment;
		float d = 0.2f;
		float num = 0.25f;
		int num2 = segmentCount * 2;
		Vector3 b = -ropeBody.transformPos;
		Vector3 normalized = ((Vector3)(segment[1] - segment[0])).normalized;
		this.vertices[0] = new Vector3(normalized.y, -normalized.x) * d + (Vector3)segment[0] + b;
		this.vertices[1] = new Vector3(-normalized.y, normalized.x) * d + (Vector3)segment[0] + b;
		for (int i = 1; i < segmentCount - 1; i++)
		{
			Vector3 normalized2 = ((Vector3)(segment[i] - segment[i - 1])).normalized;
			this.vertices[2 * i] = new Vector3(normalized2.y, -normalized2.x) * d + (Vector3)segment[i] + b;
			this.vertices[2 * i + 1] = new Vector3(-normalized2.y, normalized2.x) * d + (Vector3)segment[i] + b;
		}
		Vector3 normalized3 = ((Vector3)segment[segmentCount - 1] - (Vector3)segment[segmentCount - 3]).normalized;
		this.vertices[2 * (segmentCount - 1)] = new Vector3(normalized3.y, -normalized3.x) * d + (Vector3)segment[segmentCount - 1] + b;
		this.vertices[2 * (segmentCount - 1) + 1] = new Vector3(-normalized3.y, normalized3.x) * d + (Vector3)segment[segmentCount - 1] + b;
		if (levelType != LevelType.space)
		{
			float num3 = (float)Constants.WATER_HEIGHT - ropeBody.transformPos.y;
			for (int j = 0; j < num2; j++)
			{
				Vector3 vector = this.vertices[j];
				vector.y = ((vector.y < num3) ? num3 : vector.y);
				this.vertices[j] = vector;
			}
		}
		for (int k = 0; k < segmentCount - 1; k++)
		{
			this.triangles[k * 6] = 2 * k;
			this.triangles[k * 6 + 1] = 2 * k + 2;
			this.triangles[k * 6 + 2] = 2 * k + 1;
			this.triangles[k * 6 + 3] = 2 * k + 1;
			this.triangles[k * 6 + 4] = 2 * k + 2;
			this.triangles[k * 6 + 5] = 2 * k + 3;
		}
		for (int l = 0; l < segmentCount; l++)
		{
			this.uvs[2 * l] = new Vector2(0f, (float)l * num);
			this.uvs[2 * l + 1] = new Vector2(1f, (float)l * num);
		}
	}

	// Token: 0x04000295 RID: 661
	public NativeArray<Vector3> vertices = new NativeArray<Vector3>(80, Allocator.Persistent, NativeArrayOptions.ClearMemory);

	// Token: 0x04000296 RID: 662
	public NativeArray<Vector2> uvs = new NativeArray<Vector2>(80, Allocator.Persistent, NativeArrayOptions.ClearMemory);

	// Token: 0x04000297 RID: 663
	public int[] triangles = new int[234];

	// Token: 0x04000298 RID: 664
	public Mesh mesh = new Mesh();
}
