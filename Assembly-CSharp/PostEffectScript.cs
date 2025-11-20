using System;
using UnityEngine;

// Token: 0x02000163 RID: 355
[ExecuteInEditMode]
public class PostEffectScript : MonoBehaviour
{
	// Token: 0x06000C43 RID: 3139 RVA: 0x00073EE8 File Offset: 0x000720E8
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		Graphics.Blit(source, destination, this.PPMat);
		this.blurCam.RenderWithShader(this.motionMapShader, "Motionblur");
	}

	// Token: 0x06000C44 RID: 3140 RVA: 0x00073F10 File Offset: 0x00072110
	private void Start()
	{
		MotionBlurCamera motionBlurCamera = UnityEngine.Object.FindObjectOfType<MotionBlurCamera>();
		this.blurCam = motionBlurCamera.gameObject.GetComponent<Camera>();
	}

	// Token: 0x06000C45 RID: 3141 RVA: 0x00073F34 File Offset: 0x00072134
	private void Update()
	{
	}

	// Token: 0x04000EB7 RID: 3767
	public Material PPMat;

	// Token: 0x04000EB8 RID: 3768
	public Shader motionMapShader;

	// Token: 0x04000EB9 RID: 3769
	private Camera blurCam;
}
