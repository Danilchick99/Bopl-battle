using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200008C RID: 140
[RequireComponent(typeof(ResizablePlatform))]
public class AnimatePlatformSize : MonoUpdatable
{
	// Token: 0x0600057D RID: 1405 RVA: 0x0003F07D File Offset: 0x0003D27D
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.srr = base.GetComponent<StickyRoundedRectangle>();
		this.resizablePlatform = base.GetComponent<ResizablePlatform>();
	}

	// Token: 0x0600057E RID: 1406 RVA: 0x0003F0A9 File Offset: 0x0003D2A9
	public override void Init()
	{
		this.UpdateSize();
	}

	// Token: 0x0600057F RID: 1407 RVA: 0x0003F0B1 File Offset: 0x0003D2B1
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.timePassed += simDeltaTime * GameTime.PlayerTimeScale;
		this.UpdateSize();
	}

	// Token: 0x06000580 RID: 1408 RVA: 0x0003F0D8 File Offset: 0x0003D2D8
	private void UpdateSize()
	{
		Fix scale = this.srr.GetGroundBody().Scale;
		Fix rHeight = scale * Fix.Max(this.heightCurve.Evaluate(this.timePassed), (Fix)2.5f);
		Fix rWidth = scale * Fix.Max(this.widthCurve.Evaluate(this.timePassed), (Fix)2.5f);
		Fix bevelRadius = scale * Fix.Max(this.radiusCurve.Evaluate(this.timePassed), (Fix)2.5f);
		this.resizablePlatform.ResizePlatform(rHeight, rWidth, bevelRadius, true);
	}

	// Token: 0x040006F3 RID: 1779
	public AnimationCurveFixed heightCurve;

	// Token: 0x040006F4 RID: 1780
	public AnimationCurveFixed widthCurve;

	// Token: 0x040006F5 RID: 1781
	public AnimationCurveFixed radiusCurve;

	// Token: 0x040006F6 RID: 1782
	private ResizablePlatform resizablePlatform;

	// Token: 0x040006F7 RID: 1783
	private StickyRoundedRectangle srr;

	// Token: 0x040006F8 RID: 1784
	private SpriteRenderer spriteRen;

	// Token: 0x040006F9 RID: 1785
	private Fix timePassed;
}
