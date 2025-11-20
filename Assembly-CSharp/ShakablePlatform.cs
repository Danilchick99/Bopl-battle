using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000E1 RID: 225
[RequireComponent(typeof(StickyRoundedRectangle))]
public class ShakablePlatform : MonoUpdatable
{
	// Token: 0x06000837 RID: 2103 RVA: 0x00053C8C File Offset: 0x00051E8C
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.rr = base.GetComponent<DPhysicsRoundedRect>();
		this.surface = base.GetComponent<StickyRoundedRectangle>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.originalMaterial = base.GetComponent<SpriteRenderer>().material;
		this.spriteMask = base.GetComponent<SpriteMask>();
		this.body = base.GetComponent<BoplBody>();
	}

	// Token: 0x06000838 RID: 2104 RVA: 0x00053CEC File Offset: 0x00051EEC
	public Material Original()
	{
		return this.originalMaterial;
	}

	// Token: 0x170000BA RID: 186
	// (get) Token: 0x06000839 RID: 2105 RVA: 0x00053CF4 File Offset: 0x00051EF4
	public Fix CurrentShakePriority
	{
		get
		{
			return (Fix)((long)this.currentShakePriority);
		}
	}

	// Token: 0x0600083A RID: 2106 RVA: 0x00053D04 File Offset: 0x00051F04
	public void AddShake(Fix duration, Fix shakeAmount, int shakePriority = 1, Material newMaterialDuringShake = null, AnimationCurveFixed shakeCurve = null)
	{
		this.duration = duration;
		this.t = Fix.Zero;
		this.currentShakePriority = shakePriority;
		this.shakeCurve = shakeCurve;
		this.shakeAmount = shakeAmount;
		if (newMaterialDuringShake != null)
		{
			this.spriteRen.material = newMaterialDuringShake;
		}
	}

	// Token: 0x0600083B RID: 2107 RVA: 0x00053D50 File Offset: 0x00051F50
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (this.t < this.duration)
		{
			this.t += simDeltaTime * GameTime.PlayerTimeScale;
			if (this.shakeCurve == null)
			{
				this.shake(this.shakeAmount);
			}
			else
			{
				this.shake(this.shakeCurve.Evaluate(this.t) * this.shakeAmount);
			}
			if (this.t >= this.duration)
			{
				this.currentShakePriority = 0;
				this.spriteRen.material = this.originalMaterial;
				this.t = Fix.Zero;
				this.duration = Fix.Zero;
				this.shakeAmount = Fix.Zero;
				this.shakeCurve = null;
			}
		}
	}

	// Token: 0x0600083C RID: 2108 RVA: 0x00053E1A File Offset: 0x0005201A
	public void SetHomePosition(Vec2 newHomePosition)
	{
		this.homePosition = newHomePosition;
	}

	// Token: 0x0600083D RID: 2109 RVA: 0x00053E24 File Offset: 0x00052024
	public override void Init()
	{
		if (this.IsInitialized)
		{
			return;
		}
		this.originalPosition = this.body.position;
		this.homePosition = this.originalPosition;
		this.surface = base.GetComponent<StickyRoundedRectangle>();
		StickyRoundedRectangle stickyRoundedRectangle = this.surface;
		if (stickyRoundedRectangle != null)
		{
			stickyRoundedRectangle.UpdateBounds();
		}
		this.currentShakePriority = 0;
		this.IsInitialized = true;
	}

	// Token: 0x0600083E RID: 2110 RVA: 0x00053E84 File Offset: 0x00052084
	private void shake(Fix burningShake)
	{
		Vec2 u = Updater.RandomInsideUnitCircle() * burningShake;
		this.body.position = this.body.position - this.prevRandVector + u;
		this.prevRandVector = u;
	}

	// Token: 0x04000A5C RID: 2652
	private StickyRoundedRectangle surface;

	// Token: 0x04000A5D RID: 2653
	private Material originalMaterial;

	// Token: 0x04000A5E RID: 2654
	private SpriteRenderer spriteRen;

	// Token: 0x04000A5F RID: 2655
	private SpriteMask spriteMask;

	// Token: 0x04000A60 RID: 2656
	private DPhysicsRoundedRect rr;

	// Token: 0x04000A61 RID: 2657
	private Fix overshootMagnitude;

	// Token: 0x04000A62 RID: 2658
	public Fix basicShakeStr = (Fix)1f;

	// Token: 0x04000A63 RID: 2659
	private Vec2 originalPosition;

	// Token: 0x04000A64 RID: 2660
	private Vec2 homePosition;

	// Token: 0x04000A65 RID: 2661
	private BoplBody body;

	// Token: 0x04000A66 RID: 2662
	private Fix extraShake = (Fix)1f;

	// Token: 0x04000A67 RID: 2663
	private int currentShakePriority;

	// Token: 0x04000A68 RID: 2664
	private Fix t = Fix.Zero;

	// Token: 0x04000A69 RID: 2665
	private Fix duration = Fix.Zero;

	// Token: 0x04000A6A RID: 2666
	private Fix shakeAmount = Fix.Zero;

	// Token: 0x04000A6B RID: 2667
	private AnimationCurveFixed shakeCurve;

	// Token: 0x04000A6C RID: 2668
	private bool IsInitialized;

	// Token: 0x04000A6D RID: 2669
	private Vec2 prevRandVector = Vec2.zero;
}
