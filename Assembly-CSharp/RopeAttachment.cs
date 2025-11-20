using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000027 RID: 39
public class RopeAttachment : MonoUpdatable, IPlatformAttachable
{
	// Token: 0x1700000C RID: 12
	// (get) Token: 0x0600011E RID: 286 RVA: 0x0000D214 File Offset: 0x0000B414
	// (set) Token: 0x0600011F RID: 287 RVA: 0x0000D21C File Offset: 0x0000B41C
	public Fix SurfaceOffset { get; set; }

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x06000120 RID: 288 RVA: 0x0000D225 File Offset: 0x0000B425
	// (set) Token: 0x06000121 RID: 289 RVA: 0x0000D22D File Offset: 0x0000B42D
	public Fix LocalPlatformPosition { get; set; }

	// Token: 0x06000122 RID: 290 RVA: 0x0000D236 File Offset: 0x0000B436
	public FixTransform GetFixTrans()
	{
		return this.fixTrans;
	}

	// Token: 0x06000123 RID: 291 RVA: 0x0000D23E File Offset: 0x0000B43E
	public bool IsPlatformAttachment()
	{
		return this.isPlatformAttachment && (this.platform != null && !this.platform.IsDestroyed) && this.platform.gameObject.activeInHierarchy;
	}

	// Token: 0x06000124 RID: 292 RVA: 0x0000D277 File Offset: 0x0000B477
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x06000125 RID: 293 RVA: 0x0000D28B File Offset: 0x0000B48B
	public override void Init()
	{
	}

	// Token: 0x06000126 RID: 294 RVA: 0x0000D290 File Offset: 0x0000B490
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (this.ropeBody == null || !this.ropeBody.enabled)
		{
			Updater.DestroyFix(base.gameObject);
			return;
		}
		if (this.isPlatformAttachment && (this.platform == null || this.platform.IsDestroyed || !this.platform.gameObject.activeInHierarchy))
		{
			this.Deattach();
			return;
		}
		if (!this.isPlatformAttachment && (this.parentObject == null || this.parentObject.IsDestroyed || !this.parentObject.gameObject.activeInHierarchy))
		{
			this.Deattach();
			return;
		}
		int num = this.topAttachment ? 0 : (this.ropeBody.segmentCount - 1);
		int num2 = this.topAttachment ? 1 : (this.ropeBody.segmentCount - 2);
		if (this.ropeBody != null && this.ropeBody.enabled && this.ropeBody.hookHasArrived && !this.ropeBody.hasBeenDettached && !GameTime.IsTimeStopped())
		{
			if (this.body != null)
			{
				Vec2 f = (this.ropeBody.segment[num] - this.ropeBody.segment[num2]) * (this.isPlatformAttachment ? this.effectivePlatformPullStr : this.pullStr);
				this.body.AddForceAtPosition(f, this.fixTrans.position, ForceMode2D.Force);
			}
			if (this.blackHole != null && !this.blackHole.IsDestroyed)
			{
				if (this.blackHole.GetMass() > Fix.Zero)
				{
					this.reelInFrame++;
					if (((this.reelInFrame > 60 && this.reelInFrame % 3 == 0) || (this.reelInFrame <= 60 && this.reelInFrame % 8 == 0) || this.ropeBody.segmentCount < 8) && !this.ropeBody.ReelInSegment(3))
					{
						this.fixTrans.position = this.blackHole.dCircle.position;
						int num3 = this.topAttachment ? (this.ropeBody.segmentCount - 1) : 0;
						this.ropeBody.segment[num3] = this.blackHole.dCircle.position;
					}
				}
				else
				{
					this.blackHole = null;
					this.Deattach();
				}
			}
		}
		if (this.isPlatformAttachment)
		{
			this.ropeBody.SetTimeInAir(Fix.Zero, this.topAttachment);
			this.ropeBody.SetMass01(this.platformMass01, this.topAttachment, this.platformHeavinessScaling / this.body.InverseMass);
			this.ropeBody.SetForce(Vec2.zero, this.topAttachment);
			this.RepositionOnParent();
			num = (this.topAttachment ? 0 : (this.ropeBody.segmentCount - 1));
			this.ropeBody.segment[num] = this.fixTrans.position;
		}
		else
		{
			this.fixTrans.position = this.parentObject.position + this.parentObject.up * this.unscaledParentOffset.y * this.parentObject.Scale + this.parentObject.right * this.unscaledParentOffset.x * this.parentObject.Scale;
		}
		Fix y = this.isPlatformAttachment ? this.stretchBeforeBreak_platform : this.stretchBeforeBreak;
		for (int i = 0; i < this.ropeBody.segmentCount - 2; i++)
		{
			if (Vec2.SqrMagnitude(this.ropeBody.segment[i] - this.ropeBody.segment[i + 1]) > y)
			{
				this.Deattach();
				return;
			}
		}
	}

	// Token: 0x06000127 RID: 295 RVA: 0x0000D694 File Offset: 0x0000B894
	private void Deattach()
	{
		if (this.ropeBody != null)
		{
			this.ropeBody.SetMass01((Fix)0.5, this.topAttachment, Fix.One);
			this.ropeBody.SetTimeInAir((Fix)100L, this.topAttachment);
			this.ropeBody.SetForce(Vec2.zero, this.topAttachment);
			this.ropeBody.Dettach(this.topAttachment);
		}
		Updater.DestroyFix(base.gameObject);
	}

	// Token: 0x06000128 RID: 296 RVA: 0x0000D718 File Offset: 0x0000B918
	public override void LateUpdateSim(Fix SimDeltaTime)
	{
		if (this.isPlatformAttachment)
		{
			this.RepositionOnParent();
		}
		else
		{
			this.fixTrans.position = this.parentObject.position + this.parentObject.up * this.unscaledParentOffset.y * this.parentObject.Scale + this.parentObject.right * this.unscaledParentOffset.x * this.parentObject.Scale;
		}
		int num = this.topAttachment ? 0 : (this.ropeBody.segmentCount - 1);
		this.ropeBody.segment[num] = this.fixTrans.position;
	}

	// Token: 0x06000129 RID: 297 RVA: 0x0000D7E0 File Offset: 0x0000B9E0
	public RopeBody GetInitializedRopeBody()
	{
		return this.ropeBody;
	}

	// Token: 0x0600012A RID: 298 RVA: 0x0000D7E8 File Offset: 0x0000B9E8
	public StickyRoundedRectangle GetPlatformParent()
	{
		return this.platform;
	}

	// Token: 0x0600012B RID: 299 RVA: 0x0000D7F0 File Offset: 0x0000B9F0
	public void AttachToPlatform(Vec2 pos, StickyRoundedRectangle platform, RopeBody ropeBody, bool topAttachment)
	{
		if (platform.CompareTag("boulder"))
		{
			this.effectivePlatformPullStr = this.boulderPullStr;
		}
		else
		{
			this.effectivePlatformPullStr = this.platformPullStr;
		}
		this.LocalPlatformPosition = platform.LocalPlayerPosFromPos(pos, Fix.Zero);
		this.platform = platform;
		this.ropeBody = ropeBody;
		this.topAttachment = topAttachment;
		this.body = platform.GetGroundBody();
		this.RepositionOnParent();
		this.prevVel = this.body.velocity;
		this.isPlatformAttachment = true;
	}

	// Token: 0x0600012C RID: 300 RVA: 0x0000D878 File Offset: 0x0000BA78
	public void AttachToNonPlatform(FixTransform parentObject, Vec2 unScaledOffset, RopeBody ropeBody, bool topAttachment)
	{
		this.effectivePlatformPullStr = this.platformPullStr;
		this.unscaledParentOffset = unScaledOffset;
		this.parentObject = parentObject;
		this.platform = null;
		this.ropeBody = ropeBody;
		this.topAttachment = topAttachment;
		this.isPlatformAttachment = false;
		this.baseUp = parentObject.up;
		this.body = parentObject.GetComponent<BoplBody>();
		ropeBody.SetTimeInAir(Fix.One, topAttachment);
		ropeBody.SetMass01(this.nonPlatformMass, topAttachment, parentObject.Scale);
		ropeBody.SetForce(Vec2.zero, topAttachment);
	}

	// Token: 0x0600012D RID: 301 RVA: 0x0000D904 File Offset: 0x0000BB04
	public void RepositionOnParent()
	{
		if (this.platform == null || this.platform.IsDestroyed || this.platform.GetGroundBody() == null || !this.platform.GetGroundBody().HasBeenInitialized)
		{
			return;
		}
		Vec2 vec = this.platform.PositionFromLocalPlayerPos(this.LocalPlatformPosition, Fix.Zero);
		this.fixTrans.position = vec;
		base.transform.position = (Vector3)vec;
	}

	// Token: 0x040001D5 RID: 469
	private FixTransform fixTrans;

	// Token: 0x040001D6 RID: 470
	private bool isPlatformAttachment;

	// Token: 0x040001D7 RID: 471
	private SpriteRenderer spriteRen;

	// Token: 0x040001D8 RID: 472
	[NonSerialized]
	public BlackHole blackHole;

	// Token: 0x040001D9 RID: 473
	public Fix pullStr;

	// Token: 0x040001DA RID: 474
	public Fix platformPullStr;

	// Token: 0x040001DB RID: 475
	public Fix boulderPullStr;

	// Token: 0x040001DC RID: 476
	public Fix platformHeavinessScaling;

	// Token: 0x040001DD RID: 477
	public Fix stretchBeforeBreak;

	// Token: 0x040001DE RID: 478
	public Fix stretchBeforeBreak_platform;

	// Token: 0x040001DF RID: 479
	private int reelInFrame;

	// Token: 0x040001E0 RID: 480
	private Vec2 prevVel;

	// Token: 0x040001E1 RID: 481
	private BoplBody body;

	// Token: 0x040001E2 RID: 482
	private StickyRoundedRectangle platform;

	// Token: 0x040001E3 RID: 483
	private RopeBody ropeBody;

	// Token: 0x040001E4 RID: 484
	[HideInInspector]
	public bool topAttachment;

	// Token: 0x040001E5 RID: 485
	public Fix platformMass01;

	// Token: 0x040001E6 RID: 486
	private Fix effectivePlatformPullStr;

	// Token: 0x040001E7 RID: 487
	private FixTransform parentObject;

	// Token: 0x040001E8 RID: 488
	private Vec2 unscaledParentOffset;

	// Token: 0x040001E9 RID: 489
	private Vec2 baseUp;

	// Token: 0x040001EA RID: 490
	public Fix nonPlatformMass;
}
