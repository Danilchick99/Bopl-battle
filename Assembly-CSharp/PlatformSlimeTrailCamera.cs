using System;
using UnityEngine;

// Token: 0x020000CC RID: 204
public class PlatformSlimeTrailCamera : MonoBehaviour
{
	// Token: 0x0600071C RID: 1820 RVA: 0x0004EC18 File Offset: 0x0004CE18
	private void Awake()
	{
		this.slimeCamera = base.GetComponent<Camera>();
		this.groundRenderer = base.GetComponentInParent<SpriteRenderer>();
		Bounds bounds = this.groundRenderer.sprite.bounds;
		this.slimeCamera.aspect = bounds.size.x / bounds.size.y;
		this.slimeCamera.orthographicSize = bounds.extents.y;
		this.mainCamera = Camera.main;
		this.GenerateRenderTarget();
	}

	// Token: 0x0600071D RID: 1821 RVA: 0x0004EC9C File Offset: 0x0004CE9C
	private void Update()
	{
		if (this.groundRenderer != null && this.groundRenderer.transform.localScale.x != this.scale)
		{
			this.scale = this.groundRenderer.transform.localScale.x;
			this.slimeCamera.orthographicSize = this.groundRenderer.sprite.bounds.extents.y * this.scale;
		}
	}

	// Token: 0x0600071E RID: 1822 RVA: 0x0004ED20 File Offset: 0x0004CF20
	private void GenerateRenderTarget()
	{
		if (this.slimeCamera.targetTexture != null)
		{
			UnityEngine.Object targetTexture = this.slimeCamera.targetTexture;
			this.slimeCamera.targetTexture = null;
			UnityEngine.Object.DestroyImmediate(targetTexture);
		}
		this.slimeCamera.targetTexture = new RenderTexture((int)((float)this.groundRenderer.sprite.texture.width * this.ScaleTexture), (int)((float)this.groundRenderer.sprite.texture.height * this.ScaleTexture), 0, RenderTextureFormat.ARGB32)
		{
			filterMode = FilterMode.Bilinear
		};
		Vector4 value = default(Vector4);
		value.x = (float)(this.groundRenderer.flipX ? 1 : 0);
		value.y = (float)(this.groundRenderer.flipY ? 1 : 0);
		this.groundRenderer.material.SetVector("_Flip01", value);
		this.groundRenderer.material.SetTexture("_SlimeRT", this.slimeCamera.targetTexture);
	}

	// Token: 0x04000961 RID: 2401
	[SerializeField]
	[HideInInspector]
	private Camera slimeCamera;

	// Token: 0x04000962 RID: 2402
	private Camera mainCamera;

	// Token: 0x04000963 RID: 2403
	private SpriteRenderer groundRenderer;

	// Token: 0x04000964 RID: 2404
	[SerializeField]
	private float ScaleTexture = 1f;

	// Token: 0x04000965 RID: 2405
	private const string TrailTextureName = "_SlimeRT";

	// Token: 0x04000966 RID: 2406
	private const string CameraPosName = "_SlimeCamera_WorldPosition";

	// Token: 0x04000967 RID: 2407
	private const string slimeCameraSizeName = "_SlimeCamera_Size";

	// Token: 0x04000968 RID: 2408
	private const string mainCameraSizeName = "_MainCamera_Size";

	// Token: 0x04000969 RID: 2409
	private const string spriteRendererFlippedName = "_Flip01";

	// Token: 0x0400096A RID: 2410
	private float scale = 1f;
}
