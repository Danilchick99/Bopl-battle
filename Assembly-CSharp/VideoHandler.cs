using System;
using UnityEngine;
using UnityEngine.Video;

// Token: 0x02000002 RID: 2
public class VideoHandler : MonoBehaviour
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	private void Awake()
	{
		this.vp = base.GetComponent<VideoPlayer>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.currentClip = 0;
		this.vp.clip = this.clips[0];
		this.GenerateRenderTarget();
		this.vp.targetTexture = this.renderTarget;
		this.vp.Play();
		this.swapVideo = false;
		float time = this.fadeoutAnimation01.keys[this.fadeoutAnimation01.length - 1].time;
		this.timeSinceVideoSwap = time;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x000020E4 File Offset: 0x000002E4
	private void Update()
	{
		float time = this.fadeoutAnimation01.keys[this.fadeoutAnimation01.length - 1].time;
		bool flag = this.swapVideo;
		if (this.swapVideo && this.timeSinceVideoSwap < time)
		{
			this.spriteRen.material.SetFloat("_ColorBlend", this.fadeoutAnimation01.Evaluate(this.timeSinceVideoSwap));
		}
		else if (this.swapVideo && this.vp.isPrepared)
		{
			this.swapVideo = false;
			this.vp.targetTexture = this.renderTarget;
			this.vp.Play();
		}
		if (!this.swapVideo)
		{
			float value = 1f - Mathf.Clamp01(this.fadeoutAnimation01.Evaluate(this.timeSinceVideoSwap - time));
			this.spriteRen.material.SetFloat("_ColorBlend", value);
		}
		this.timeSinceVideoSwap += Time.deltaTime;
	}

	// Token: 0x06000003 RID: 3 RVA: 0x000021DC File Offset: 0x000003DC
	private void GenerateRenderTarget()
	{
		if (this.renderTarget != null)
		{
			UnityEngine.Object obj = this.renderTarget;
			this.renderTarget = null;
			UnityEngine.Object.DestroyImmediate(obj);
		}
		VideoClip videoClip = this.clips[this.currentClip];
		this.renderTarget = new RenderTexture((int)videoClip.width, (int)videoClip.height, 0, RenderTextureFormat.ARGB32)
		{
			filterMode = FilterMode.Bilinear
		};
		this.spriteRen.material.SetTexture("_Tex", this.renderTarget);
	}

	// Token: 0x04000001 RID: 1
	public VideoClip[] clips;

	// Token: 0x04000002 RID: 2
	private int currentClip;

	// Token: 0x04000003 RID: 3
	private VideoPlayer vp;

	// Token: 0x04000004 RID: 4
	private SpriteRenderer spriteRen;

	// Token: 0x04000005 RID: 5
	private RenderTexture renderTarget;

	// Token: 0x04000006 RID: 6
	public AnimationCurve fadeoutAnimation01;

	// Token: 0x04000007 RID: 7
	private float timeSinceVideoSwap;

	// Token: 0x04000008 RID: 8
	private bool swapVideo;
}
