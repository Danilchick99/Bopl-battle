using System;
using UnityEngine;

// Token: 0x020000E4 RID: 228
public class SlimeTrailCamera : MonoBehaviour
{
	// Token: 0x06000884 RID: 2180 RVA: 0x00056EF0 File Offset: 0x000550F0
	private void Start()
	{
		this.GenerateRenderTarget();
	}

	// Token: 0x06000885 RID: 2181 RVA: 0x00056EF8 File Offset: 0x000550F8
	private void GenerateRenderTarget()
	{
		this.trailCamera = base.GetComponent<Camera>();
		if (this.trailCamera.targetTexture != null)
		{
			UnityEngine.Object targetTexture = this.trailCamera.targetTexture;
			this.trailCamera.targetTexture = null;
			UnityEngine.Object.DestroyImmediate(targetTexture);
		}
		this.trailCamera.targetTexture = new RenderTexture(4096, 2048, 24, RenderTextureFormat.ARGB32);
		this.trailCamera.targetTexture.filterMode = FilterMode.Trilinear;
		Shader.SetGlobalTexture("_SlimeTrailRT", this.trailCamera.targetTexture);
		this.UpdateVolatileShaderGlobals();
	}

	// Token: 0x06000886 RID: 2182 RVA: 0x00056F8C File Offset: 0x0005518C
	private void UpdateVolatileShaderGlobals()
	{
		Shader.SetGlobalVector("_SlimeCameraWorldPosition", this.trailCamera.transform.position);
		Shader.SetGlobalFloat("_SlimeCameraSize", this.trailCamera.orthographicSize);
		Shader.SetGlobalFloat("_MainCameraSize", Camera.main.orthographicSize);
	}

	// Token: 0x06000887 RID: 2183 RVA: 0x00056FE1 File Offset: 0x000551E1
	private void Update()
	{
		this.UpdateVolatileShaderGlobals();
	}

	// Token: 0x04000AB6 RID: 2742
	[SerializeField]
	[HideInInspector]
	private Camera trailCamera;

	// Token: 0x04000AB7 RID: 2743
	private const string globalTextureName = "_SlimeTrailRT";

	// Token: 0x04000AB8 RID: 2744
	private const string globalCameraPosName = "_SlimeCameraWorldPosition";

	// Token: 0x04000AB9 RID: 2745
	private const string slimeCameraSizeName = "_SlimeCameraSize";

	// Token: 0x04000ABA RID: 2746
	private const string mainCameraSizeName = "_MainCameraSize";
}
