using System;
using UnityEngine;

// Token: 0x02000157 RID: 343
public class reflectiveCamera : MonoBehaviour
{
	// Token: 0x06000BE6 RID: 3046 RVA: 0x0006E43C File Offset: 0x0006C63C
	private void Start()
	{
	}

	// Token: 0x06000BE7 RID: 3047 RVA: 0x0006E43E File Offset: 0x0006C63E
	private void Awake()
	{
		this.GenerateRenderTarget();
	}

	// Token: 0x06000BE8 RID: 3048 RVA: 0x0006E448 File Offset: 0x0006C648
	private void GenerateRenderTarget()
	{
		this.reflCamera = base.GetComponent<Camera>();
		if (this.reflCamera.targetTexture != null)
		{
			UnityEngine.Object targetTexture = this.reflCamera.targetTexture;
			this.reflCamera.targetTexture = null;
			UnityEngine.Object.DestroyImmediate(targetTexture);
		}
		this.reflCamera.targetTexture = new RenderTexture(this.reflCamera.pixelWidth, this.reflCamera.pixelHeight, 24);
		this.reflCamera.targetTexture.filterMode = FilterMode.Bilinear;
		Shader.SetGlobalTexture(reflectiveCamera.globalTextureName, this.reflCamera.targetTexture);
	}

	// Token: 0x04000E5F RID: 3679
	[SerializeField]
	[HideInInspector]
	private Camera reflCamera;

	// Token: 0x04000E60 RID: 3680
	private static string globalTextureName = "_ReflectionRT";
}
