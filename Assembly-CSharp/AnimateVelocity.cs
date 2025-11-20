using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200013E RID: 318
public class AnimateVelocity : MonoUpdatable
{
	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x06000B16 RID: 2838 RVA: 0x0006A190 File Offset: 0x00068390
	// (set) Token: 0x06000B17 RID: 2839 RVA: 0x0006A198 File Offset: 0x00068398
	public Vec2 HomePosition
	{
		get
		{
			return this.homePosition;
		}
		set
		{
			if (this.HomeIsMovable)
			{
				this.homePosition = value;
			}
		}
	}

	// Token: 0x06000B18 RID: 2840 RVA: 0x0006A1A9 File Offset: 0x000683A9
	public bool isInRotationMode()
	{
		return this.inRotationMode;
	}

	// Token: 0x06000B19 RID: 2841 RVA: 0x0006A1B1 File Offset: 0x000683B1
	public override void Init()
	{
		if (!this.initialized)
		{
			this.Initialize(this.body.position, this.body.rotation);
		}
	}

	// Token: 0x06000B1A RID: 2842 RVA: 0x0006A1D7 File Offset: 0x000683D7
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.body = base.GetComponent<BoplBody>();
	}

	// Token: 0x06000B1B RID: 2843 RVA: 0x0006A1EC File Offset: 0x000683EC
	public void Initialize(Vec2 homePosition, Fix homeRotation)
	{
		this.homePosition = homePosition;
		this.homeRotation = (homeRotation % Fix.PiTimes2 + Fix.PiTimes2) % Fix.PiTimes2;
		this.initialized = true;
		this.isBeingControlled = false;
		this.inSuddenDeath = false;
	}

	// Token: 0x06000B1C RID: 2844 RVA: 0x0006A23A File Offset: 0x0006843A
	public void ActivateRotationMode(Fix speedMultiplier, AnimationCurveFixed spinCurve)
	{
		if (!this.HomeIsMovable)
		{
			return;
		}
		this.inRotationMode = true;
		this.rotationModeSpeed = speedMultiplier;
		this.spinTime = Fix.Zero;
		this.spinCurve = spinCurve;
	}

	// Token: 0x06000B1D RID: 2845 RVA: 0x0006A265 File Offset: 0x00068465
	public void ActivateSuddenDeath(bool activate, Fix SuddenDeathTimeStamp)
	{
		this.HomeIsMovable = activate;
		this.inSuddenDeath = activate;
		if (activate)
		{
			this.SuddenDeathTimeStamp = SuddenDeathTimeStamp;
			this.randomSuddenDeathDelay = Updater.RandomFix(Fix.Zero, this.MaxRandomSuddenDeathDelay);
		}
	}

	// Token: 0x06000B1E RID: 2846 RVA: 0x0006A295 File Offset: 0x00068495
	public void ActAsFloatingPlatformForAFrame()
	{
		this.actAsFloatingPlatformThisFrame = true;
	}

	// Token: 0x06000B1F RID: 2847 RVA: 0x0006A2A0 File Offset: 0x000684A0
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (!this.inSuddenDeath && GameSessionHandler.SuddenDeathInProgress)
		{
			this.ActivateSuddenDeath(true, GameSessionHandler.SuddenDeathTimeStamp);
		}
		simDeltaTime *= GameTime.PlayerTimeScale;
		if (this.inSuddenDeath)
		{
			Fix x = Updater.SimTimeSinceLevelLoaded - this.SuddenDeathTimeStamp;
			int num = Mathf.Min((int)((long)(x * this.SuddenDeathAcceleration)), 5);
			Fix s = this.suddenDeathSpeed * (Fix)(2L << (num & 31));
			this.homePosition += Vec2.down * this.suddenDeathYSpeed.Evaluate(x - this.randomSuddenDeathDelay) * s * simDeltaTime;
			if (this.speed <= Fix.Zero && this.body.gravityScale == Fix.Zero)
			{
				this.body.gravityScale = Fix.One;
				DPhysicsRoundedRect component = this.body.GetComponent<DPhysicsRoundedRect>();
				if (component != null)
				{
					component.SetGravityScale(Fix.One);
				}
			}
		}
		Vec2 v = this.HomePosition - this.body.position;
		Debug.DrawLine((Vector3)this.HomePosition, (Vector3)this.body.position, Color.black);
		Vec2 v2 = this.speed * v - this.mu * this.body.velocity;
		if (this.actAsFloatingPlatformThisFrame)
		{
			v2 = -this.mu * this.body.velocity;
			this.homePosition = this.body.position;
		}
		this.body.AddForce(v2 * simDeltaTime / this.body.InverseMass, ForceMode2D.Impulse);
		Fix x2 = this.homeRotation;
		if (this.inRotationMode)
		{
			Fix y = this.rotationModeSpeed * this.spinCurve.Evaluate(this.spinTime);
			this.homeRotation += GameTime.PlayerTimeScale * simDeltaTime * y / this.rotationResistence;
			this.homeRotation = (this.homeRotation % Fix.PiTimes2 + Fix.PiTimes2) % Fix.PiTimes2;
			this.spinTime += GameTime.PlayerTimeScale * simDeltaTime;
			if (this.spinTime >= this.spinCurve.keys[this.spinCurve.keys.Length - 1].time)
			{
				this.inRotationMode = false;
			}
		}
		if (this.interpolateRotationHome)
		{
			Fix orientation = this.body.PhysicsBody().orientation;
			Fix fix = x2 - orientation;
			if (Fix.Abs(fix) > Fix.Pi)
			{
				fix = -(Fix)((long)Fix.Sign(fix)) * (Fix.PiTimes2 - Fix.Abs(fix));
			}
			Fix x3 = this.body.angularVelocity + fix * this.rotationSpeed * simDeltaTime;
			this.body.angularVelocity = x3 * (Fix.One - this.rotationMu);
		}
		if (this.HomePosition.x > 2500L)
		{
			this.homePosition.x = (Fix)2500L;
		}
		else if (this.HomePosition.x < -2500L)
		{
			this.homePosition.x = -(Fix)2500L;
		}
		if (this.homePosition.y > 2500L)
		{
			this.homePosition.y = (Fix)2500L;
		}
		else if (this.homePosition.y < -2500L)
		{
			this.homePosition.y = -(Fix)2500L;
		}
		this.actAsFloatingPlatformThisFrame = false;
		Debug.DrawLine(base.transform.position, base.transform.position + (Vector3)this.body.PhysicsBody().force * 0.05f, Color.green, 0.02f);
		Debug.DrawLine(base.transform.position, base.transform.position + (Vector3)this.body.velocity * 3f, Color.magenta, 0.02f);
	}

	// Token: 0x06000B20 RID: 2848 RVA: 0x0006A755 File Offset: 0x00068955
	private void OnDrawGizmos()
	{
		Gizmos.color = Color.magenta;
		Gizmos.DrawSphere((Vector2)this.HomePosition, 1f);
		Gizmos.color = Color.black;
	}

	// Token: 0x04000DD3 RID: 3539
	private Vec2 homePosition;

	// Token: 0x04000DD4 RID: 3540
	public bool HomeIsMovable = true;

	// Token: 0x04000DD5 RID: 3541
	public bool interpolateRotationHome = true;

	// Token: 0x04000DD6 RID: 3542
	private BoplBody body;

	// Token: 0x04000DD7 RID: 3543
	private bool initialized;

	// Token: 0x04000DD8 RID: 3544
	private Fix SuddenDeathTimeStamp;

	// Token: 0x04000DD9 RID: 3545
	private bool inRotationMode;

	// Token: 0x04000DDA RID: 3546
	private Fix spinTime = (Fix)100000L;

	// Token: 0x04000DDB RID: 3547
	private AnimationCurveFixed spinCurve;

	// Token: 0x04000DDC RID: 3548
	public bool inSuddenDeath;

	// Token: 0x04000DDD RID: 3549
	public Fix homeRotation;

	// Token: 0x04000DDE RID: 3550
	public Fix rotationSpeed = (Fix)10f;

	// Token: 0x04000DDF RID: 3551
	public Fix rotationMu = (Fix)0.06666667f;

	// Token: 0x04000DE0 RID: 3552
	public Fix speed = (Fix)10L;

	// Token: 0x04000DE1 RID: 3553
	public Fix mu = (Fix)3f;

	// Token: 0x04000DE2 RID: 3554
	public AnimationCurveFixed suddenDeathYSpeed;

	// Token: 0x04000DE3 RID: 3555
	public Fix suddenDeathSpeed = (Fix)1f;

	// Token: 0x04000DE4 RID: 3556
	public Fix MaxRandomSuddenDeathDelay = (Fix)1f;

	// Token: 0x04000DE5 RID: 3557
	public Fix SuddenDeathAcceleration = (Fix)0.1f;

	// Token: 0x04000DE6 RID: 3558
	private Fix randomSuddenDeathDelay = Fix.Zero;

	// Token: 0x04000DE7 RID: 3559
	private Fix rotationModeSpeed = (Fix)360L;

	// Token: 0x04000DE8 RID: 3560
	public Fix rotationResistence = (Fix)1L;

	// Token: 0x04000DE9 RID: 3561
	public bool isBeingControlled;

	// Token: 0x04000DEA RID: 3562
	private bool actAsFloatingPlatformThisFrame;
}
