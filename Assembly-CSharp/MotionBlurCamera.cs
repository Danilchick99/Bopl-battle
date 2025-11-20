using System;
using UnityEngine;

// Token: 0x02000150 RID: 336
public class MotionBlurCamera : MonoBehaviour
{
	// Token: 0x06000BCF RID: 3023 RVA: 0x0006DDBB File Offset: 0x0006BFBB
	private void Start()
	{
		this.blurCam = base.GetComponent<Camera>();
		this.GenerateRenderTarget();
	}

	// Token: 0x06000BD0 RID: 3024 RVA: 0x0006DDD0 File Offset: 0x0006BFD0
	private void GenerateRenderTarget()
	{
		this.blurCam = base.GetComponent<Camera>();
		if (this.blurCam.targetTexture != null)
		{
			UnityEngine.Object targetTexture = this.blurCam.targetTexture;
			this.blurCam.targetTexture = null;
			UnityEngine.Object.DestroyImmediate(targetTexture);
		}
		this.blurCam.targetTexture = new RenderTexture(this.blurCam.pixelWidth, this.blurCam.pixelHeight, 24);
		this.blurCam.targetTexture.filterMode = FilterMode.Point;
		Shader.SetGlobalTexture("_MotionMapRT", this.blurCam.targetTexture);
	}

	// Token: 0x06000BD1 RID: 3025 RVA: 0x0006DE66 File Offset: 0x0006C066
	private void OnRenderObject()
	{
	}

	// Token: 0x04000E46 RID: 3654
	private const string globalTextureName = "_MotionMapRT";

	// Token: 0x04000E47 RID: 3655
	public Shader shader;

	// Token: 0x04000E48 RID: 3656
	private Camera blurCam;
}
