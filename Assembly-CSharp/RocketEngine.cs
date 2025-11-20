using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000078 RID: 120
public class RocketEngine : MonoUpdatable, IPlatformAttachable
{
	// Token: 0x1700005F RID: 95
	// (get) Token: 0x06000490 RID: 1168 RVA: 0x00035066 File Offset: 0x00033266
	// (set) Token: 0x06000491 RID: 1169 RVA: 0x0003506E File Offset: 0x0003326E
	public Fix SurfaceOffset { get; private set; }

	// Token: 0x17000060 RID: 96
	// (get) Token: 0x06000492 RID: 1170 RVA: 0x00035077 File Offset: 0x00033277
	// (set) Token: 0x06000493 RID: 1171 RVA: 0x0003507F File Offset: 0x0003327F
	public Fix LocalPlatformPosition { get; private set; }

	// Token: 0x06000494 RID: 1172 RVA: 0x00035088 File Offset: 0x00033288
	public override void Init()
	{
	}

	// Token: 0x06000495 RID: 1173 RVA: 0x0003508A File Offset: 0x0003328A
	public bool IsEngineOn()
	{
		return this.isEngineOn;
	}

	// Token: 0x06000496 RID: 1174 RVA: 0x00035092 File Offset: 0x00033292
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
	}

	// Token: 0x06000497 RID: 1175 RVA: 0x0003509C File Offset: 0x0003329C
	private void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(base.transform.position + base.transform.up * (float)this.offset.y + base.transform.right * (float)this.offset.x, (float)this.radius);
	}

	// Token: 0x06000498 RID: 1176 RVA: 0x00035114 File Offset: 0x00033314
	private void BlowUpSmokeTouchingTheFire()
	{
		Vec2 pos = this.fixTrans.position + this.fixTrans.up * (this.offset.y * this.fixTrans.Scale) + this.fixTrans.right * (this.offset.x * this.fixTrans.Scale);
		if (DetPhysics.Get().circleCastCircles(pos, this.radius * this.fixTrans.Scale, this.smokeOnlyLayerMask, ref RocketEngine.scanForSmokeBuffer) > 0 && RocketEngine.scanForSmokeBuffer[0].fixTrans != null && !RocketEngine.scanForSmokeBuffer[0].fixTrans.IsDestroyed)
		{
			FlammableSmoke component = RocketEngine.scanForSmokeBuffer[0].fixTrans.GetComponent<FlammableSmoke>();
			if (component == null)
			{
				return;
			}
			component.Ignite();
		}
	}

	// Token: 0x06000499 RID: 1177 RVA: 0x0003520C File Offset: 0x0003340C
	public void RocketEngineInit(StickyRoundedRectangle srr, Fix surfaceOffset, Vec2 position, Fix scale, int playerId, bool updateStartScale = true, bool skipInit = false)
	{
		this.srr = srr;
		this.groundVel = ((srr != null) ? srr.GetComponent<AnimateVelocity>() : null);
		this.groundBody = ((srr != null) ? srr.GetComponent<BoplBody>() : null);
		this.hitbox = base.GetComponent<DPhysicsBox>();
		this.fixTrans = base.GetComponent<FixTransform>();
		if (!skipInit)
		{
			this.hitbox.ManualInit();
		}
		this.hitbox.Scale = scale;
		srr.UpdateBounds();
		this.LocalPlatformPosition = srr.LocalPlayerPosFromPos(position, Fix.Zero);
		this.SurfaceOffset = surfaceOffset;
		this.childAnimation = base.transform.GetChild(0).GetComponent<SpriteAnimator>();
		this.particleSmoke = base.transform.GetChild(1).GetComponent<ParticleSystem>();
		this.particleSmoke.transform.localScale = (float)scale * new Vector3(1f, 1f, 1f);
		this.ownerId = playerId;
		this.isEngineOn = false;
		this.inStoppingAnimation = false;
		this.childAnimation.enabled = true;
		this.timeSinceEngineStarted = Fix.Zero;
		this.childAnimation.beginAnimThenDoAction(this.FireData.GetAnimation("start"), new Action(this.StartEngine));
		AudioManager.Get().Play("startEngine");
		Fix fix = Fix.Clamp(scale, this.hitbox.MinScale, this.hitbox.MaxScale);
		this.LocalPlatformPosition = srr.LocalPlayerPosFromPos(position, Fix.Zero);
		this.SurfaceOffset = surfaceOffset;
		this.SurfaceOffset *= fix;
		this.hitbox.Scale = fix;
		this.prevScale = fix;
		if (updateStartScale)
		{
			this.fixTrans.startScale = new Vector3(this.fixTrans.startScale.x / srr.transform.localScale.x, this.fixTrans.startScale.y / srr.transform.localScale.y, 1f);
		}
		base.transform.localScale = new Vector3((float)fix / srr.transform.localScale.x, (float)fix / srr.transform.localScale.y, 1f);
		DetPhysics.Get().AddBoxToRR(base.gameObject.GetInstanceID(), srr.gameObject.GetInstanceID());
		this.RepositionOnParent();
	}

	// Token: 0x0600049A RID: 1178 RVA: 0x0003547C File Offset: 0x0003367C
	private void StartEngine()
	{
		this.childAnimation.beginAnimation(this.FireData.GetAnimation("loop"));
		this.inStoppingAnimation = false;
		this.isEngineOn = true;
		this.particleSmoke.Play();
		this.timeSinceEngineStarted = Fix.Zero;
	}

	// Token: 0x0600049B RID: 1179 RVA: 0x000354C8 File Offset: 0x000336C8
	private void TurnOff()
	{
		this.isEngineOn = false;
		this.childAnimation.beginAnimation(new SpriteFrame[1]);
		this.childAnimation.enabled = false;
	}

	// Token: 0x0600049C RID: 1180 RVA: 0x000354F0 File Offset: 0x000336F0
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (this.fixTrans.Scale != this.prevScale)
		{
			Fix y = this.fixTrans.Scale / this.prevScale;
			this.SurfaceOffset *= y;
			this.prevScale = this.fixTrans.Scale;
		}
		if (!this.isEngineOn)
		{
			return;
		}
		this.BlowUpSmokeTouchingTheFire();
		if (GameTime.IsTimeStopped())
		{
			if (!this.particleSmoke.isPaused)
			{
				this.particleSmoke.Pause();
			}
			return;
		}
		if (this.particleSmoke.isPaused)
		{
			this.particleSmoke.Play();
		}
		Vec2 vec = this.srr.PositionFromLocalPlayerPos(this.LocalPlatformPosition, Fix.Zero);
		Vec2 v = this.srr.currentNormal(vec);
		if (!this.inStoppingAnimation && (this.timeSinceEngineStarted > this.ForceAnim.keys[this.ForceAnim.keys.Length - 1].time || vec.y < SceneBounds.WaterHeight))
		{
			this.inStoppingAnimation = true;
			AudioManager.Get().Play("endEngine");
			this.childAnimation.beginAnimThenDoAction(this.FireData.GetAnimation("end"), new Action(this.TurnOff));
			this.particleSmoke.Stop();
			return;
		}
		this.timeSinceEngineStarted += GameTime.FixedDeltaTime(Constants.ENVIRONMENTAL_PLAYER_ID, simDeltaTime);
		Vec2 vec2 = this.ForceAnim.Evaluate(this.timeSinceEngineStarted) * -v * this.hitbox.Scale;
		Tools.Debug_DrawLine_fu(vec, vec + vec2, Color.red);
		this.groundBody.AddForceAtPosition(vec2, vec, ForceMode2D.Force);
		if (this.groundVel != null && this.groundVel.HomeIsMovable)
		{
			this.groundVel.HomePosition = this.groundBody.position;
			if (!this.groundVel.isInRotationMode())
			{
				this.groundVel.homeRotation = this.groundBody.rotation;
			}
		}
	}

	// Token: 0x0600049D RID: 1181 RVA: 0x00035710 File Offset: 0x00033910
	public void RepositionOnParent()
	{
		if (this.groundBody == null || this.groundBody.IsDestroyed)
		{
			return;
		}
		Vec2 v = this.srr.PositionFromLocalPlayerPos(this.LocalPlatformPosition, Fix.Zero);
		if (this.hitbox != null && !this.hitbox.IsDestroyed)
		{
			v += this.hitbox.up * this.SurfaceOffset;
			Vec2 vec = new Vec2(Fix.PiTimes2 - this.srr.rr.rotation);
			Vec2 relativePos = Vec2.ComplexMul(vec, v - this.srr.rr.position);
			Vec2 relativeRightVector = Vec2.ComplexMul(this.hitbox.right, vec);
			this.hitbox.SetRelativePositionOfChildBody(relativePos, relativeRightVector);
		}
	}

	// Token: 0x0600049E RID: 1182 RVA: 0x000357E8 File Offset: 0x000339E8
	private void Update()
	{
		if (this.isEngineOn && !GameTime.IsTimeStopped())
		{
			AudioManager.Get().PlayOrContinueLoop("loopEngine");
		}
	}

	// Token: 0x0400057B RID: 1403
	private AnimateVelocity groundVel;

	// Token: 0x0400057C RID: 1404
	private BoplBody groundBody;

	// Token: 0x0400057D RID: 1405
	private SpriteAnimator childAnimation;

	// Token: 0x0400057E RID: 1406
	private ParticleSystem particleSmoke;

	// Token: 0x0400057F RID: 1407
	private bool isEngineOn;

	// Token: 0x04000580 RID: 1408
	private StickyRoundedRectangle srr;

	// Token: 0x04000581 RID: 1409
	private DPhysicsBox hitbox;

	// Token: 0x04000582 RID: 1410
	private FixTransform fixTrans;

	// Token: 0x04000583 RID: 1411
	public AnimationData FireData;

	// Token: 0x04000584 RID: 1412
	public AnimationCurveFixed ForceAnim;

	// Token: 0x04000587 RID: 1415
	public Vec2 offset;

	// Token: 0x04000588 RID: 1416
	public Fix radius;

	// Token: 0x04000589 RID: 1417
	public LayerMask smokeOnlyLayerMask;

	// Token: 0x0400058A RID: 1418
	private static PhysicsParent[] scanForSmokeBuffer = new PhysicsParent[1];

	// Token: 0x0400058B RID: 1419
	[HideInInspector]
	public int ownerId;

	// Token: 0x0400058C RID: 1420
	private Fix timeSinceEngineStarted;

	// Token: 0x0400058D RID: 1421
	private bool inStoppingAnimation;

	// Token: 0x0400058E RID: 1422
	private Fix prevScale = Fix.One;
}
