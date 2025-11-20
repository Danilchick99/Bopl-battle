using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200013A RID: 314
public class VectorFieldPlatform : MonoUpdatable
{
	// Token: 0x06000AFE RID: 2814 RVA: 0x00069529 File Offset: 0x00067729
	public override void Init()
	{
	}

	// Token: 0x06000AFF RID: 2815 RVA: 0x0006952B File Offset: 0x0006772B
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animVel = base.GetComponent<AnimateVelocity>();
		this.body = base.GetComponent<BoplBody>();
		this.srr = base.GetComponent<StickyRoundedRectangle>();
	}

	// Token: 0x06000B00 RID: 2816 RVA: 0x00069558 File Offset: 0x00067758
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (GameTime.IsTimeStopped() || Updater.SimTimeSinceLevelLoaded < this.DelaySeconds || GameSessionHandler.SuddenDeathInProgress)
		{
			return;
		}
		if (!this.hasStarted)
		{
			this.hasStarted = true;
			Vec2.NormalizedSafe(this.centerPoint - this.body.position);
		}
		Vec2 velocity;
		this.body.position += this.VectorField(this.body.position, this.body.velocity, out velocity);
		this.body.velocity = velocity;
		this.animVel.HomePosition = this.body.position;
	}

	// Token: 0x06000B01 RID: 2817 RVA: 0x00069608 File Offset: 0x00067808
	private Vec2 VectorField(Vec2 p1, Vec2 vel, out Vec2 newVel)
	{
		Fix fix = GameTime.FixedTimeStep * GameTime.PlayerTimeScale;
		Vec2 vec = p1 - this.centerPoint;
		Vec2 v = Vec2.NormalizedSafe(vec);
		Vec2 v2 = Vec2.MulByNegI(v);
		Fix fix2 = Vec2.Dot(v2, vel);
		Fix fix3 = Vec2.Dot(v, vel);
		Vec2 u = v * this.targetRadius + this.centerPoint - p1;
		Fix x = Vec2.Dot(v, u);
		fix3 += x * fix * this.expandSpeed;
		if (Vec2.SqrMagnitude(vec) < this.DeadZoneDist)
		{
			newVel = v * fix3 + v2 * fix2;
			return Vec2.zero;
		}
		fix2 = Fix.Lerp(fix2, this.orbitSpeed, fix * this.OrbitAccelerationMulitplier);
		Fix fix4 = Fix.Zero;
		if (Fix.Sign(fix2) == Fix.Sign(this.orbitSpeed))
		{
			if (Fix.Abs(fix2) >= Fix.Abs(this.orbitSpeed))
			{
				fix4 = fix2 - this.orbitSpeed;
				fix2 -= fix4;
			}
			else
			{
				fix4 = Fix.Zero;
			}
		}
		else
		{
			fix4 = fix2;
			fix2 = Fix.Zero;
		}
		Vec2 u2 = v2 * fix2 * fix;
		Vec2 v3 = Vec2.NormalizedSafe(p1 + u2 - this.centerPoint);
		Vec2 v4 = Vec2.MulByNegI(v3);
		Fix s = Vec2.Magnitude(vec);
		Vec2 v5 = v3 * s;
		newVel = v4 * fix2;
		Vec2 result = v5 - newVel * GameTime.FixedTimeStep - vec;
		newVel += v3 * fix3 * this.normalSpeedFriction + fix4 * v2;
		return result;
	}

	// Token: 0x06000B02 RID: 2818 RVA: 0x000697EA File Offset: 0x000679EA
	private Vec2 GetAnimVelAccel(Vec2 prevPos, Vec2 pos, Vec2 vel)
	{
		return -this.animVel.mu * vel;
	}

	// Token: 0x06000B03 RID: 2819 RVA: 0x00069804 File Offset: 0x00067A04
	private void OnDrawGizmosSelected()
	{
		if (this.animVel == null)
		{
			this.animVel = base.GetComponent<AnimateVelocity>();
		}
		if (this.body == null)
		{
			this.body = base.GetComponent<BoplBody>();
		}
		Gizmos.DrawWireSphere((Vector3)this.centerPoint, Mathf.Sqrt((float)this.DeadZoneDist));
		Gizmos.DrawWireSphere((Vector3)this.centerPoint, (float)this.targetRadius);
		Vec2 vec = (Vec2)base.transform.position;
		Vec2.NormalizedSafe(vec - this.centerPoint);
		Vec2 vec2 = this.body.StartVelocity;
		Fix airFriction = this.body.airFriction01;
		Gizmos.DrawLine((Vector3)vec, (Vector3)(vec + vec2));
		for (int i = 0; i < this.gizmoOrbitIterations; i++)
		{
			Vec2 vec3 = vec;
			Vec2 vec4;
			Vec2 u = this.VectorField(vec, vec2, out vec4);
			Vec2 animVelAccel = this.GetAnimVelAccel(vec3, vec, vec2);
			vec += u;
			vec2 = vec4;
			vec2 += animVelAccel * GameTime.FixedTimeStep;
			vec2 *= airFriction;
			Vec2 vec5 = vec + vec2 * GameTime.FixedTimeStep;
			Gizmos.DrawLine((Vector3)vec3, (Vector3)vec5);
			vec = vec5;
		}
	}

	// Token: 0x04000DB3 RID: 3507
	private AnimateVelocity animVel;

	// Token: 0x04000DB4 RID: 3508
	private BoplBody body;

	// Token: 0x04000DB5 RID: 3509
	private StickyRoundedRectangle srr;

	// Token: 0x04000DB6 RID: 3510
	public Fix DelaySeconds = Fix.Zero;

	// Token: 0x04000DB7 RID: 3511
	public Fix orbitSpeed = (Fix)100L;

	// Token: 0x04000DB8 RID: 3512
	public Fix expandSpeed = (Fix)100L;

	// Token: 0x04000DB9 RID: 3513
	public Vec2 centerPoint;

	// Token: 0x04000DBA RID: 3514
	public Fix normalSpeedFriction = Fix.One;

	// Token: 0x04000DBB RID: 3515
	private bool hasStarted;

	// Token: 0x04000DBC RID: 3516
	public Fix DeadZoneDist = (Fix)1f;

	// Token: 0x04000DBD RID: 3517
	public Fix OrbitAccelerationMulitplier = Fix.One;

	// Token: 0x04000DBE RID: 3518
	public Fix targetRadius = (Fix)5f;

	// Token: 0x04000DBF RID: 3519
	public Fix ovalness01 = Fix.One;

	// Token: 0x04000DC0 RID: 3520
	public int gizmoOrbitIterations = 10;
}
