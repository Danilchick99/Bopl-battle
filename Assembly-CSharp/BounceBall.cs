using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200005F RID: 95
[RequireComponent(typeof(DPhysicsCircle))]
public class BounceBall : MonoUpdatable, IAbilityComponent, ICollisionCallback
{
	// Token: 0x060003AA RID: 938 RVA: 0x000285C4 File Offset: 0x000267C4
	public override void Init()
	{
	}

	// Token: 0x060003AB RID: 939 RVA: 0x000285C6 File Offset: 0x000267C6
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x060003AC RID: 940 RVA: 0x000285C8 File Offset: 0x000267C8
	public Player getPlayer()
	{
		return this.player;
	}

	// Token: 0x060003AD RID: 941 RVA: 0x000285D0 File Offset: 0x000267D0
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<BoplBody>();
		this.collisionCircle = base.GetComponent<DPhysicsCircle>();
		this.collisionCircle.RegisterCollisionCallback(this);
		this.ability = base.GetComponent<Ability>();
		this.slimeTrail = base.GetComponentsInChildren<SpriteRenderer>(true)[1];
	}

	// Token: 0x060003AE RID: 942 RVA: 0x0002863C File Offset: 0x0002683C
	public void OnEnterAbility()
	{
		if (!this.collisionCircle.initHasBeenCalled)
		{
			this.collisionCircle.ManualInit();
		}
		this.playersKilledThisUse = 0;
		AudioManager.Get().Play("rockBounce");
		this.IsExiting = false;
		this.timeSinceExitStarted = Fix.Zero;
		this.timeSinceActivation = Fix.Zero;
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.ropeBody = this.playerInfo.ropeBody;
		if (this.playerInfo.ropeBody != null)
		{
			this.ropeNumberOnEnter = this.playerInfo.ropeBody.number;
		}
		else
		{
			this.ropeNumberOnEnter = 0U;
		}
		this.topAttachment = this.playerInfo.topAttachment;
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.slimeTrail.material = this.playerInfo.playerMaterial;
		this.body.rotation = Fix.Zero;
		this.scaleSum = Fix.Zero;
		Fix y = (Fix)((Vec2.Dot(Vec2.right, this.playerInfo.selfImposedVelocity) <= 0L) ? 1L : -1L);
		Vec2 vec = this.playerInfo.externalVelocity + this.playerInfo.selfImposedVelocity;
		this.prevPlayerVel = vec;
		if (this.playerInfo.isGrounded)
		{
			Vec2 vec2 = this.playerInfo.currentlyAttachedGround.PositionFromLocalPlayerPos(this.playerInfo.groundedLocalPosition, this.playerInfo.radius) + this.collisionCircle.GetStartRadius() * this.playerInfo.upVector * this.scaleOnEnter.Evaluate(Fix.Zero);
			this.body.position = vec2;
			base.transform.position = (Vector3)vec2;
			this.body.angularVelocity = Vec2.Magnitude(this.playerInfo.externalVelocity + this.playerInfo.selfImposedVelocity) * y * this.collisionCircle.GetStartRadius() * (Fix)0.2f;
			this.body.velocity = vec * (Fix)0.6667f;
		}
		else
		{
			this.body.position = this.playerInfo.position;
			base.transform.position = (Vector3)this.playerInfo.position;
			this.body.velocity = vec;
			this.body.angularVelocity = Vec2.Magnitude(vec) * y * this.collisionCircle.GetStartRadius() * (Fix)0.2f;
		}
		this.body.angularVelocity /= this.player.Scale;
		if (this.ropeBody != null)
		{
			this.body.angularVelocity = Fix.Zero;
			if (this.ropeBody.segmentSeparation * (Fix)((long)this.ropeBody.segmentCount) < this.minRopeLength * this.collisionCircle.Scale)
			{
				this.ropeBody.segmentSeparation = this.collisionCircle.Scale * this.minRopeLength / (Fix)((long)this.ropeBody.segmentCount);
			}
		}
	}

	// Token: 0x060003AF RID: 943 RVA: 0x000289BC File Offset: 0x00026BBC
	public void UpdateRopeAttachment(Fix simDelta)
	{
		if (this.ropeBody != null && this.ropeNumberOnEnter != this.ropeBody.number)
		{
			this.ropeBody = null;
		}
		int num = 0;
		if (this.ropeBody != null)
		{
			num = (this.topAttachment ? 0 : (this.ropeBody.segmentCount - 1));
		}
		if (this.ropeBody != null && this.ropeBody.enabled)
		{
			Player player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
			if (player.Id == (int)this.ropeBody.ownerId && player.jumpButton_PressedThisFrame())
			{
				this.body.velocity = (this.ropeBody.segment[num] - this.ropeBody.segmentPrev[num]) / GameTime.FixedTimeStep;
				this.AttachRope(null, this.topAttachment);
				AudioManager.Get().Play("hookshotLetGo");
			}
		}
		if (this.ropeBody != null && this.ropeBody.enabled)
		{
			this.ropeBody.SetTimeInAir((Fix)100L, this.topAttachment);
			this.ropeBody.SetMass01((this.RopePlayerMass01 == Fix.Zero) ? ((Fix)0.5) : this.RopePlayerMass01, this.topAttachment, this.collisionCircle.Scale);
			this.ropeBody.SetForce(this.body.velocity - this.prevPlayerVel, this.topAttachment);
			this.prevPlayerVel = this.body.velocity;
			int num2 = this.topAttachment ? 0 : (this.ropeBody.segmentCount - 1);
			if (!this.ropeBody.hasBeenDettached)
			{
				this.body.up = -Vec2.NormalizedSafe(this.body.position - this.ropeBody.segment[this.ropeBody.segmentCount - 1 - num2]);
			}
			if (this.ropeBody.hookHasArrived && !GameTime.IsTimeStopped() && !this.ropeBody.hasBeenDettached && this.ropeBody.hookHasArrived)
			{
				Vec2 v = this.body.position - this.ropeBody.segment[num2];
				if (Vec2.SqrMagnitude(v) > this.sqrdMaxRopeSeparation)
				{
					v = Vec2.NormalizedSafe(v) * this.sqrdMaxRopeSeparation;
				}
				this.body.AddForce(v * this.ropePullStr * this.body.Scale, ForceMode2D.Impulse);
				this.ropeBody.segment[num2] = this.body.position;
				return;
			}
			this.ropeBody.segment[num2] = this.body.position;
		}
	}

	// Token: 0x060003B0 RID: 944 RVA: 0x00028CB0 File Offset: 0x00026EB0
	public void AttachRope(RopeBody rope, bool topAttachment)
	{
		if (this.ropeBody != null)
		{
			if (topAttachment)
			{
				this.ropeBody.timeInAir_start = (Fix)100L;
				this.ropeBody.force_start = Vec2.down * DetPhysics.Get().ropeGravity;
			}
			else
			{
				this.ropeBody.timeInAir_end = (Fix)100L;
				this.ropeBody.force_end = Vec2.down * DetPhysics.Get().ropeGravity;
			}
			this.ropeBody.SetMass01((this.RopePlayerMass01 == Fix.Zero) ? ((Fix)0.5) : this.RopePlayerMass01, topAttachment, Fix.One);
		}
		this.ropeBody = rope;
		this.topAttachment = topAttachment;
	}

	// Token: 0x060003B1 RID: 945 RVA: 0x00028D78 File Offset: 0x00026F78
	public void EnterAbilityClearRope()
	{
		this.prevPlayerVel = this.body.velocity;
		this.ropeBody = null;
	}

	// Token: 0x060003B2 RID: 946 RVA: 0x00028D94 File Offset: 0x00026F94
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		this.playersKilledThisUse = 0;
		this.body.Scale = this.exitScale;
		this.body.rotation = Fix.Zero;
		exitInfo.groundedSpeed = Vec2.Magnitude(this.body.velocity);
		exitInfo.isGrounded = false;
		exitInfo.isFacingRight = (this.body.velocity.x >= 0L);
		exitInfo.position = this.body.position;
		exitInfo.selfImposedVelocity = this.body.velocity;
		exitInfo.externalVelocity = Vec2.zero;
		exitInfo.currentlyAttachedGround = null;
		exitInfo.ropeAttachment = this.ropeBody;
		exitInfo.topAttachment = this.topAttachment;
		this.EnterAbilityClearRope();
		base.GetComponentsInChildren<Projectile>(this.projectileChildren);
		for (int i = 0; i < this.projectileChildren.Count; i++)
		{
			Updater.DestroyFix(this.projectileChildren[i].gameObject);
		}
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x060003B3 RID: 947 RVA: 0x00028EA2 File Offset: 0x000270A2
	public override void UpdateSim(Fix SimDeltaTime)
	{
		this.UpdateRopeAttachment(SimDeltaTime);
	}

	// Token: 0x060003B4 RID: 948 RVA: 0x00028EAC File Offset: 0x000270AC
	public override void LateUpdateSim(Fix SimDeltaTime)
	{
		int num = 0;
		if (this.ropeBody != null)
		{
			num = (this.topAttachment ? 0 : (this.ropeBody.segmentCount - 1));
		}
		if (this.ropeBody != null && this.ropeBody.enabled)
		{
			for (int i = 0; i < this.ropeBody.segmentCount - 2; i++)
			{
				if (Vec2.SqrMagnitude(this.ropeBody.segment[i] - this.ropeBody.segment[i + 1]) > DetPhysics.Get().maxStretchLength)
				{
					this.body.velocity = (this.ropeBody.segment[num] - this.ropeBody.segmentPrev[num]) / GameTime.FixedTimeStep;
					this.AttachRope(null, this.topAttachment);
					break;
				}
			}
		}
		if (((!this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012) && this.IsCancellable) || this.timeSinceActivation > this.maxDuration) && !this.IsExiting)
		{
			this.IsExiting = true;
			this.exitScale = this.collisionCircle.Scale - this.scaleSum;
		}
		this.timeSinceActivation += GameTime.FixedDeltaTime(this.playerInfo.playerId, SimDeltaTime);
		if (this.IsExiting)
		{
			this.timeSinceExitStarted += GameTime.FixedDeltaTime(this.playerInfo.playerId, SimDeltaTime);
			if (this.timeSinceExitStarted > this.exitTime)
			{
				this.ExitAbility(default(AbilityExitInfo));
				return;
			}
		}
		if (this.IsExiting)
		{
			Fix y = this.collisionCircle.Scale - this.scaleLastFrame;
			this.exitScale += y;
			Fix fix = this.ScaleOnExit.Evaluate(this.timeSinceExitStarted) * this.exitScale;
			this.collisionCircle.Scale = fix;
		}
		else
		{
			Fix fix = this.scaleOnEnter.Evaluate(this.timeSinceActivation);
			Fix y2 = fix;
			this.collisionCircle.Scale += y2;
			this.scaleSum += y2;
		}
		this.scaleLastFrame = this.collisionCircle.Scale;
	}

	// Token: 0x060003B5 RID: 949 RVA: 0x0002911C File Offset: 0x0002731C
	public void OnCollide(CollisionInformation collision)
	{
		if (this.ropeBody != null)
		{
			return;
		}
		if (collision.layer == LayerMask.NameToLayer("Player"))
		{
			this.body.AddForce(collision.normal * this.playerCollisionBounce, ForceMode2D.Impulse);
			return;
		}
		if (collision.layer == LayerMask.NameToLayer("Projectile"))
		{
			this.body.AddForce(collision.normal * this.playerCollisionBounce * (Fix)0.1f, ForceMode2D.Impulse);
		}
	}

	// Token: 0x040003A0 RID: 928
	private PlayerInfo playerInfo;

	// Token: 0x040003A1 RID: 929
	private SpriteAnimator animator;

	// Token: 0x040003A2 RID: 930
	private SpriteRenderer spriteRen;

	// Token: 0x040003A3 RID: 931
	private BoplBody body;

	// Token: 0x040003A4 RID: 932
	private Ability ability;

	// Token: 0x040003A5 RID: 933
	private SpriteRenderer slimeTrail;

	// Token: 0x040003A6 RID: 934
	private DPhysicsCircle collisionCircle;

	// Token: 0x040003A7 RID: 935
	private Player player;

	// Token: 0x040003A8 RID: 936
	public Fix maxDuration = (Fix)10L;

	// Token: 0x040003A9 RID: 937
	public AnimationCurveFixed scaleOnEnter;

	// Token: 0x040003AA RID: 938
	public bool IsCancellable = true;

	// Token: 0x040003AB RID: 939
	[HideInInspector]
	public int playersKilledThisUse;

	// Token: 0x040003AC RID: 940
	[HideInInspector]
	public RopeBody ropeBody;

	// Token: 0x040003AD RID: 941
	[HideInInspector]
	public bool topAttachment;

	// Token: 0x040003AE RID: 942
	private uint ropeNumberOnEnter;

	// Token: 0x040003AF RID: 943
	public Fix minRopeLength;

	// Token: 0x040003B0 RID: 944
	public Fix ropePullStr;

	// Token: 0x040003B1 RID: 945
	public Fix sqrdMaxRopeSeparation;

	// Token: 0x040003B2 RID: 946
	public Fix RopePlayerMass01 = (Fix)0.5;

	// Token: 0x040003B3 RID: 947
	private Vec2 prevPlayerVel;

	// Token: 0x040003B4 RID: 948
	private List<Projectile> projectileChildren = new List<Projectile>();

	// Token: 0x040003B5 RID: 949
	[NonSerialized]
	public Fix timeSinceActivation;

	// Token: 0x040003B6 RID: 950
	private bool IsExiting;

	// Token: 0x040003B7 RID: 951
	private Fix timeSinceExitStarted = Fix.Zero;

	// Token: 0x040003B8 RID: 952
	public Fix exitTime = (Fix)0.2f;

	// Token: 0x040003B9 RID: 953
	public AnimationCurveFixed ScaleOnExit;

	// Token: 0x040003BA RID: 954
	private Fix scaleSum = Fix.Zero;

	// Token: 0x040003BB RID: 955
	private Fix exitScale = Fix.One;

	// Token: 0x040003BC RID: 956
	private Fix scaleLastFrame = Fix.One;

	// Token: 0x040003BD RID: 957
	public Fix playerCollisionBounce = (Fix)10L;

	// Token: 0x040003BE RID: 958
	public Fix shockwaveForce = (Fix)100L;
}
