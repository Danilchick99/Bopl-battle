using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000082 RID: 130
public class SpikeAttack : MonoUpdatable, IPlatformAttachable, ICollisionCallback
{
	// Token: 0x17000063 RID: 99
	// (get) Token: 0x06000507 RID: 1287 RVA: 0x0003BC06 File Offset: 0x00039E06
	// (set) Token: 0x06000508 RID: 1288 RVA: 0x0003BC0E File Offset: 0x00039E0E
	public Fix SurfaceOffset { get; private set; }

	// Token: 0x17000064 RID: 100
	// (get) Token: 0x06000509 RID: 1289 RVA: 0x0003BC17 File Offset: 0x00039E17
	// (set) Token: 0x0600050A RID: 1290 RVA: 0x0003BC1F File Offset: 0x00039E1F
	public Fix LocalPlatformPosition { get; private set; }

	// Token: 0x0600050B RID: 1291 RVA: 0x0003BC28 File Offset: 0x00039E28
	public override void Init()
	{
	}

	// Token: 0x0600050C RID: 1292 RVA: 0x0003BC2A File Offset: 0x00039E2A
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.hitbox = base.GetComponent<DPhysicsBox>();
		this.fixTrans = base.GetComponent<FixTransform>();
		this.timePassed = Fix.Zero;
		this.hitbox.RegisterCollisionCallback(this);
	}

	// Token: 0x0600050D RID: 1293 RVA: 0x0003BC61 File Offset: 0x00039E61
	public DPhysicsBox GetHitbox()
	{
		return this.hitbox;
	}

	// Token: 0x0600050E RID: 1294 RVA: 0x0003BC6C File Offset: 0x00039E6C
	public void Initialize(Vec2 surfacePosition, Fix offset, StickyRoundedRectangle attachedGround, Fix scale, bool updateStartScale = true, bool skipInit = false)
	{
		if (!skipInit)
		{
			this.hitbox.ManualInit();
		}
		attachedGround.UpdateBounds();
		this.LocalPlatformPosition = attachedGround.LocalPlayerPosFromPos(surfacePosition, Fix.Zero);
		this.groundOrientationAtCastTime = attachedGround.GetGroundBody().rotation;
		this.fixedOffset = offset;
		this.SurfaceOffset = offset;
		this.attachedGround = attachedGround;
		if (updateStartScale)
		{
			this.fixTrans.startScale = new Vector3(this.fixTrans.startScale.x / attachedGround.transform.localScale.x, this.fixTrans.startScale.y / attachedGround.transform.localScale.y, 1f);
		}
		DetPhysics.Get().AddBoxToRR(base.gameObject.GetInstanceID(), attachedGround.gameObject.GetInstanceID());
		this.UpdateRelativeOrientation();
		this.UpdatePosition();
		this.hitbox.Scale = scale;
	}

	// Token: 0x0600050F RID: 1295 RVA: 0x0003BD5C File Offset: 0x00039F5C
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.pushedThisFrame = false;
		this.timePassed += simDeltaTime * GameTime.PlayerTimeScale;
		if (this.timePassed <= this.DownThrustAnimation.keys[this.DownThrustAnimation.keys.Length - 1].time && this.attachedGround != null && !this.attachedGround.IsDestroyed && this.attachedGround.gameObject.activeSelf)
		{
			this.UpdatePosition();
		}
	}

	// Token: 0x06000510 RID: 1296 RVA: 0x0003BDF0 File Offset: 0x00039FF0
	public void UpdatePosition()
	{
		Vec2 up = this.fixTrans.up;
		Vec2 v = this.attachedGround.PositionFromLocalPlayerPos(this.LocalPlatformPosition, Fix.Zero);
		Fix x = this.DownThrustAnimation.Evaluate(this.timePassed);
		this.SurfaceOffset = x + this.fixedOffset;
		Vec2 v2 = v + up * this.SurfaceOffset;
		Fix rotation = this.attachedGround.GetGroundBody().rotation;
		Vec2 vec = new Vec2(Fix.PiTimes2 - rotation);
		Vec2 relativePos = Vec2.ComplexMul(vec, v2 - this.attachedGround.GetGroundBody().position);
		Vec2 relativeRightVector = Vec2.ComplexMul(this.fixTrans.right, vec);
		this.hitbox.SetRelativePositionOfChildBody(relativePos, relativeRightVector);
		Debug.DrawLine(Vector3.zero, (Vector3)v2, Color.black);
	}

	// Token: 0x06000511 RID: 1297 RVA: 0x0003BED0 File Offset: 0x0003A0D0
	public void UpdateRelativeOrientation()
	{
		Fix fix = this.fixTrans.rotation - this.groundOrientationAtCastTime;
		this.relativeOrientationRight = new Vec2(fix);
		this.hitbox.SetRelativeOrientationOfChildBody(fix);
	}

	// Token: 0x06000512 RID: 1298 RVA: 0x0003BF0C File Offset: 0x0003A10C
	public void OnCollide(CollisionInformation collision)
	{
		if (this.timePassed < this.pushTime && !GameTime.IsTimeStopped() && collision.colliderPP.monobehaviourCollider != null && !collision.colliderPP.monobehaviourCollider.IsDestroyed && collision.colliderPP.monobehaviourCollider.initHasBeenCalled && collision.colliderPP.instanceId != this.attachedGround.gameObject.GetInstanceID())
		{
			if (collision.layer == LayerMask.NameToLayer("wall"))
			{
				Vec2 v = Vec2.NormalizedSafe(collision.contactPoint - this.fixTrans.position);
				collision.colliderPP.monobehaviourCollider.AddForceAtPosition(v * this.knockAwayWallStr, collision.contactPoint, ForceMode2D.Force);
				if (!this.pushedThisFrame)
				{
					this.hitbox.AddForceAtPosition(-v * this.knockAwayWallStr * this.selfPushMultiplier, collision.contactPoint, ForceMode2D.Force);
					this.pushedThisFrame = true;
					return;
				}
			}
			else
			{
				Vec2 v2 = Vec2.NormalizedSafe(collision.contactPoint - this.fixTrans.position);
				collision.colliderPP.monobehaviourCollider.AddForceAtPosition(v2 * this.knockAwayStr, collision.contactPoint, ForceMode2D.Force);
				if (!this.pushedThisFrame)
				{
					this.hitbox.AddForceAtPosition(-v2 * this.knockAwayStr * this.selfPushMultiplier, collision.contactPoint, ForceMode2D.Force);
					this.pushedThisFrame = true;
				}
			}
		}
	}

	// Token: 0x06000513 RID: 1299 RVA: 0x0003C0A4 File Offset: 0x0003A2A4
	public void RepositionOnParent()
	{
		if (this.attachedGround == null || this.attachedGround.IsDestroyed)
		{
			return;
		}
		Vec2 v = this.attachedGround.PositionFromLocalPlayerPos(this.LocalPlatformPosition, Fix.Zero);
		if (this.hitbox != null && !this.hitbox.IsDestroyed)
		{
			v += this.hitbox.up * this.SurfaceOffset;
			Vec2 vec = new Vec2(Fix.PiTimes2 - this.attachedGround.rr.rotation);
			Vec2 relativePos = Vec2.ComplexMul(vec, v - this.attachedGround.rr.position);
			Vec2 relativeRightVector = Vec2.ComplexMul(this.hitbox.right, vec);
			this.hitbox.SetRelativePositionOfChildBody(relativePos, relativeRightVector);
		}
	}

	// Token: 0x0400065C RID: 1628
	private DPhysicsBox hitbox;

	// Token: 0x0400065D RID: 1629
	private FixTransform fixTrans;

	// Token: 0x0400065E RID: 1630
	[SerializeField]
	private LayerMask layermask;

	// Token: 0x0400065F RID: 1631
	[SerializeField]
	private AnimationCurveFixed DownThrustAnimation;

	// Token: 0x04000662 RID: 1634
	private Fix timePassed;

	// Token: 0x04000663 RID: 1635
	private Fix groundOrientationAtCastTime;

	// Token: 0x04000664 RID: 1636
	private Fix fixedOffset = (Fix)0L;

	// Token: 0x04000665 RID: 1637
	[SerializeField]
	private Fix knockAwayStr = (Fix)50f;

	// Token: 0x04000666 RID: 1638
	[SerializeField]
	private Fix knockAwayWallStr = (Fix)1000f;

	// Token: 0x04000667 RID: 1639
	[SerializeField]
	private Fix selfPushMultiplier = (Fix)0.5f;

	// Token: 0x04000668 RID: 1640
	private StickyRoundedRectangle attachedGround;

	// Token: 0x04000669 RID: 1641
	private Vec2 relativeOrientationRight;

	// Token: 0x0400066A RID: 1642
	[SerializeField]
	private Fix pushTime = (Fix)0.4f;

	// Token: 0x0400066B RID: 1643
	private bool pushedThisFrame;
}
