using System;
using UnityEngine;

// Token: 0x020000CA RID: 202
public class ParticleCamera : MonoBehaviour
{
	// Token: 0x0600070F RID: 1807 RVA: 0x0004E6D2 File Offset: 0x0004C8D2
	private void Start()
	{
	}

	// Token: 0x06000710 RID: 1808 RVA: 0x0004E6D4 File Offset: 0x0004C8D4
	private void Awake()
	{
		this.particleCamera = base.GetComponent<Camera>();
		if (this.force18by9)
		{
			this.particleCamera.aspect = 2f;
		}
		this.GenerateRenderTarget();
	}

	// Token: 0x06000711 RID: 1809 RVA: 0x0004E700 File Offset: 0x0004C900
	private void GenerateRenderTarget()
	{
		if (this.particleCamera.targetTexture != null)
		{
			UnityEngine.Object targetTexture = this.particleCamera.targetTexture;
			this.particleCamera.targetTexture = null;
			UnityEngine.Object.DestroyImmediate(targetTexture);
		}
		this.particleCamera.targetTexture = new RenderTexture(this.particleCamera.pixelWidth, this.particleCamera.pixelHeight, 24);
		this.particleCamera.targetTexture.filterMode = FilterMode.Bilinear;
		this.particleCamera.targetTexture.wrapMode = TextureWrapMode.Mirror;
		Shader.SetGlobalTexture(this.globalTextureName, this.particleCamera.targetTexture);
	}

	// Token: 0x04000955 RID: 2389
	[SerializeField]
	[HideInInspector]
	private Camera particleCamera;

	// Token: 0x04000956 RID: 2390
	public string globalTextureName = "_FireParticleRT";

	// Token: 0x04000957 RID: 2391
	public bool force18by9;
}
