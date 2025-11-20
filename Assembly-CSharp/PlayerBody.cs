using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000D1 RID: 209
[RequireComponent(typeof(FixTransform))]
public class PlayerBody : MonoUpdatable
{
	// Token: 0x170000AD RID: 173
	// (get) Token: 0x0600079C RID: 1948 RVA: 0x0004FA07 File Offset: 0x0004DC07
	public Vec2 Velocity
	{
		get
		{
			return this.externalVelocity + this.selfImposedVelocity;
		}
	}

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x0600079D RID: 1949 RVA: 0x0004FA1A File Offset: 0x0004DC1A
	// (set) Token: 0x0600079E RID: 1950 RVA: 0x0004FA27 File Offset: 0x0004DC27
	public Vec2 position
	{
		get
		{
			return this.fixTransform.position;
		}
		set
		{
			this.fixTransform.position = value;
		}
	}

	// Token: 0x170000AF RID: 175
	// (get) Token: 0x0600079F RID: 1951 RVA: 0x0004FA35 File Offset: 0x0004DC35
	// (set) Token: 0x060007A0 RID: 1952 RVA: 0x0004FA42 File Offset: 0x0004DC42
	public Fix rotation
	{
		get
		{
			return this.fixTransform.rotation;
		}
		set
		{
			this.fixTransform.rotation = value;
		}
	}

	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x060007A1 RID: 1953 RVA: 0x0004FA50 File Offset: 0x0004DC50
	// (set) Token: 0x060007A2 RID: 1954 RVA: 0x0004FA5D File Offset: 0x0004DC5D
	public Vec2 up
	{
		get
		{
			return this.fixTransform.up;
		}
		set
		{
			this.fixTransform.up = value;
		}
	}

	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x060007A3 RID: 1955 RVA: 0x0004FA6B File Offset: 0x0004DC6B
	// (set) Token: 0x060007A4 RID: 1956 RVA: 0x0004FA78 File Offset: 0x0004DC78
	public Vec2 right
	{
		get
		{
			return this.fixTransform.right;
		}
		set
		{
			this.fixTransform.right = value;
		}
	}

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x060007A5 RID: 1957 RVA: 0x0004FA86 File Offset: 0x0004DC86
	public FixTransform fixtrans
	{
		get
		{
			return this.fixTransform;
		}
	}

	// Token: 0x060007A6 RID: 1958 RVA: 0x0004FA8E File Offset: 0x0004DC8E
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.fixTransform = base.GetComponent<FixTransform>();
		this.idHolder = base.GetComponent<IPlayerIdHolder>();
		this.physics = base.GetComponent<PlayerPhysics>();
	}

	// Token: 0x060007A7 RID: 1959 RVA: 0x0004FABA File Offset: 0x0004DCBA
	public override void Init()
	{
		this.prevPlayerVel = this.Velocity;
		this.prevImposedVel = this.selfImposedVelocity;
		this.prevExternalVel = this.externalVelocity;
	}

	// Token: 0x060007A8 RID: 1960 RVA: 0x0004FAE0 File Offset: 0x0004DCE0
	public override bool IsEnabled()
	{
		return base.IsEnabled() && this.simulated;
	}

	// Token: 0x060007A9 RID: 1961 RVA: 0x0004FAF2 File Offset: 0x0004DCF2
	public void AddForce(Vec2 force)
	{
		this.externalVelocity += force * (Fix)35L;
	}

	// Token: 0x060007AA RID: 1962 RVA: 0x0004FB14 File Offset: 0x0004DD14
	public override void LateUpdateSim(Fix SimDeltaTime)
	{
		if (this.ropeBody != null && !this.ropeBody.enabled)
		{
			this.ropeBody = null;
		}
		else if (this.ropeBody != null && this.ropeBody.enabled)
		{
			for (int i = 0; i < this.ropeBody.segmentCount - 2; i++)
			{
				if (Vec2.SqrMagnitude(this.ropeBody.segment[i] - this.ropeBody.segment[i + 1]) > DetPhysics.Get().maxStretchLength)
				{
					this.AttachRope(null, this.topAttachment);
					break;
				}
			}
		}
		if (this.ropeBody != null && this.ropeBody.enabled)
		{
			Vec2 v = this.selfImposedVelocity - this.prevImposedVel;
			v += Vec2.down * DetPhysics.Get().playerGravity;
			Vec2 u = this.externalVelocity - this.prevExternalVel;
			if (this.ignoreGravityWhenRoped)
			{
				v.y = Fix.Zero;
			}
			this.ropeBody.SetForce(v + u + this.extraSwingForce, this.topAttachment);
			this.extraSwingForce = Vec2.zero;
		}
		this.prevPosition = this.fixtrans.position;
	}

	// Token: 0x060007AB RID: 1963 RVA: 0x0004FC68 File Offset: 0x0004DE68
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (this.ropeBody != null && this.ropeBody.enabled)
		{
			Player player = PlayerHandler.Get().GetPlayer(this.idHolder.GetPlayerId());
			if (player.Id == (int)this.ropeBody.ownerId && ((this.physics != null && !this.physics.IsGrounded() && !this.physics.jumpedThisFrame) || this.physics == null) && player.jumpButton_PressedThisFrame())
			{
				int num = this.topAttachment ? 0 : (this.ropeBody.segmentCount - 1);
				this.selfImposedVelocity = (this.ropeBody.segment[num] - this.ropeBody.segmentPrev[num]) / GameTime.FixedTimeStep;
				this.AttachRope(null, this.topAttachment);
				AudioManager.Get().Play("hookshotLetGo");
			}
		}
		if (this.ropeBody != null && !this.ropeBody.enabled)
		{
			this.ropeBody = null;
		}
		else if (this.ropeBody != null)
		{
			bool enabled = this.ropeBody.enabled;
		}
		if (this.ropeBody != null && this.ropeBody.enabled)
		{
			this.position += this.Velocity * GameTime.FixedDeltaTime(this.idHolder, SimDeltaTime);
			if (this.ropeBody.hasBeenDettached)
			{
				int num2 = this.topAttachment ? 0 : (this.ropeBody.segmentCount - 1);
				this.ropeBody.segment[num2] = this.position;
				this.AttachRope(null, this.topAttachment);
			}
			else if (!this.ropeBody.hookHasArrived)
			{
				int num3 = this.topAttachment ? 0 : (this.ropeBody.segmentCount - 1);
				this.ropeBody.segment[num3] = this.position;
				this.ropeBody.SetTimeInAir(Fix.Zero, this.topAttachment);
				this.ropeBody.SetMass01(Fix.One, this.topAttachment, Fix.One);
				this.ropeBody.SetForce(Vec2.zero, this.topAttachment);
			}
			else if (this.physics != null && this.physics.IsGrounded())
			{
				Fix mass = Fix.Lerp(Fix.One, (Fix)0.9, Fix.Clamp01(this.ropeBody.timeSinceHookArrived));
				this.ropeBody.SetTimeInAir(Fix.Zero, this.topAttachment);
				this.ropeBody.SetMass01(mass, this.topAttachment, Fix.One);
				this.ropeBody.SetForce(Vec2.zero, this.topAttachment);
			}
			else
			{
				int num4 = this.topAttachment ? 0 : (this.ropeBody.segmentCount - 1);
				Fix x;
				if (this.topAttachment)
				{
					this.ropeBody.timeInAir_start += SimDeltaTime;
					x = this.ropeBody.timeInAir_start;
				}
				else
				{
					this.ropeBody.timeInAir_end += SimDeltaTime;
					x = this.ropeBody.timeInAir_end;
				}
				this.ropeBody.SetMass01((this.RopePlayerMass01 == Fix.Zero) ? ((Fix)0.5) : this.RopePlayerMass01, this.topAttachment, Fix.One);
				Fix fix = Fix.Clamp01(x * (Fix)2L);
				if (this.ignoreGravityWhenRoped)
				{
					fix = Fix.One - this.RopePlayerMass01;
				}
				(Fix)0.5;
				Vec2 v = this.ropeBody.segment[num4] - this.position;
				Fix fix2 = Vec2.Magnitude(v);
				if (fix2 != Fix.Zero)
				{
					Fix s = this.ropeBody.segmentSeparation - fix2;
					Vec2 v2 = v / fix2;
					this.ropeBody.segment[num4] += s * v2 * (Fix.One - fix);
					this.position -= s * v2 * fix;
				}
			}
			this.prevPlayerVel = this.Velocity;
			this.prevImposedVel = this.selfImposedVelocity;
			this.prevExternalVel = this.externalVelocity;
		}
		else
		{
			this.position += this.Velocity * GameTime.FixedDeltaTime(this.idHolder, SimDeltaTime);
		}
		this.externalVelocity *= (Fix)0.95;
	}

	// Token: 0x060007AC RID: 1964 RVA: 0x0005014C File Offset: 0x0004E34C
	public void AttachRope(RopeBody rope, bool topAttachment)
	{
		if (this.ropeBody != null)
		{
			this.ropeBody.SetForce(this.ignoreGravityWhenRoped ? Vec2.zero : (Vec2.down * DetPhysics.Get().ropeGravity), topAttachment);
			this.ropeBody.SetTimeInAir((Fix)100L, topAttachment);
			if (rope == null)
			{
				this.ropeBody.Dettach(topAttachment);
			}
			else
			{
				this.ropeBody.SetMass01((this.RopePlayerMass01 == Fix.Zero) ? ((Fix)0.5) : this.RopePlayerMass01, topAttachment, Fix.One);
			}
		}
		this.prevPlayerVel = this.Velocity;
		this.prevImposedVel = this.selfImposedVelocity;
		this.prevExternalVel = this.externalVelocity;
		this.ropeBody = rope;
		this.topAttachment = topAttachment;
	}

	// Token: 0x060007AD RID: 1965 RVA: 0x00050223 File Offset: 0x0004E423
	public void EnterAbilityClearRope()
	{
		this.prevPlayerVel = this.Velocity;
		this.prevImposedVel = this.selfImposedVelocity;
		this.prevExternalVel = this.externalVelocity;
		this.ropeBody = null;
	}

	// Token: 0x040009AF RID: 2479
	public bool simulated = true;

	// Token: 0x040009B0 RID: 2480
	public Vec2 selfImposedVelocity;

	// Token: 0x040009B1 RID: 2481
	public Vec2 externalVelocity;

	// Token: 0x040009B2 RID: 2482
	[HideInInspector]
	public Vec2 prevPosition;

	// Token: 0x040009B3 RID: 2483
	private FixTransform fixTransform;

	// Token: 0x040009B4 RID: 2484
	private IPlayerIdHolder idHolder;

	// Token: 0x040009B5 RID: 2485
	private PlayerPhysics physics;

	// Token: 0x040009B6 RID: 2486
	private Vec2 prevPlayerVel;

	// Token: 0x040009B7 RID: 2487
	private Vec2 prevImposedVel;

	// Token: 0x040009B8 RID: 2488
	private Vec2 prevExternalVel;

	// Token: 0x040009B9 RID: 2489
	[NonSerialized]
	public Vec2 extraSwingForce;

	// Token: 0x040009BA RID: 2490
	public RopeBody ropeBody;

	// Token: 0x040009BB RID: 2491
	public bool topAttachment;

	// Token: 0x040009BC RID: 2492
	public bool ignoreGravityWhenRoped;

	// Token: 0x040009BD RID: 2493
	public Fix RopePlayerMass01 = (Fix)0.5;
}
