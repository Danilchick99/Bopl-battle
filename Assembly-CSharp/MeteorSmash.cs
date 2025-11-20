using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000B2 RID: 178
[RequireComponent(typeof(Ability))]
public class MeteorSmash : MonoUpdatable, IAbilityComponent, IPlayerIdHolder
{
	// Token: 0x06000678 RID: 1656 RVA: 0x00044A83 File Offset: 0x00042C83
	public override void Init()
	{
	}

	// Token: 0x06000679 RID: 1657 RVA: 0x00044A85 File Offset: 0x00042C85
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x0600067A RID: 1658 RVA: 0x00044A88 File Offset: 0x00042C88
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.animator = base.GetComponent<SpriteAnimator>();
		this.fixTrans = base.GetComponent<FixTransform>();
		this.hitbox = base.GetComponent<DPhysicsBox>();
		this.smokeParticle = UnityEngine.Object.Instantiate<GameObject>(this.SmokePrefab, base.transform.position, Quaternion.FromToRotation(Vector3.down, Vector3.up)).GetComponentInChildren<ParticleSystem>();
	}

	// Token: 0x0600067B RID: 1659 RVA: 0x00044B1F File Offset: 0x00042D1F
	private void OnDestroy()
	{
		if (this.smokeParticle != null)
		{
			UnityEngine.Object.Destroy(this.smokeParticle.transform.parent.gameObject);
		}
	}

	// Token: 0x0600067C RID: 1660 RVA: 0x00044B4C File Offset: 0x00042D4C
	public void OnEnterAbility()
	{
		this.ability.KillPlayersOnContact = false;
		this.hasEnteredAbility = true;
		this.hitGround = null;
		this.spriteRen.enabled = true;
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hitbox.UpdatePhysicsPositions();
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.body.rotation = (Fix)0L;
		base.transform.rotation = Quaternion.identity;
		this.timePassed = (Fix)0L;
		this.state = State.Anticipation;
		this.prevOffset = Vec2.zero;
		this.body.selfImposedVelocity = Vec2.zero;
		this.body.externalVelocity = Vec2.zero;
		if (this.playerInfo.isGrounded)
		{
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("gEnter"), new Action(this.Jump));
			return;
		}
		this.Jump();
	}

	// Token: 0x0600067D RID: 1661 RVA: 0x00044C7C File Offset: 0x00042E7C
	public void Jump()
	{
		if (!this.playerInfo.isGrounded)
		{
			this.trueMinHoldTime = this.minHoldTime;
			this.Vibrate_fromAirStart();
			return;
		}
		this.trueMinHoldTime = Fix.Zero;
		AudioManager.Get().Play("meteor_jump");
		bool flag = this.physics.IsGrounded();
		this.physics.UnGround(true, false);
		if (flag)
		{
			this.body.position += Vec2.up * this.physics.extraJumpTeleportMultiplier;
		}
		else
		{
			this.body.position += Vec2.up * (Fix)1.75;
		}
		base.transform.position = (Vector3)this.body.position;
		if (this.physics.VelocityBasedRaycasts(true, Updater.standardFixedDeltaTime))
		{
			this.body.selfImposedVelocity = Vec2.zero;
			this.ExitAbilityGrounded();
			return;
		}
		this.fixTrans.position = this.fixTrans.position + Vec2.up * this.physics.extraJumpTeleportMultiplier;
		this.body.selfImposedVelocity = Vec2.up * this.speedCurve.Evaluate(this.timePassed) * this.jumpSpeed;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("air"), new Action(this.Vibrate));
		this.state = State.Jump;
	}

	// Token: 0x0600067E RID: 1662 RVA: 0x00044E0C File Offset: 0x0004300C
	public void Vibrate()
	{
		this.timePassed = (Fix)0L;
		this.animator.beginAnimation(this.animData.GetAnimation("hold"));
		this.state = State.Vibrate;
		this.player.Rumble(Rumble.BuildTension);
	}

	// Token: 0x0600067F RID: 1663 RVA: 0x00044E4C File Offset: 0x0004304C
	public void Vibrate_fromAirStart()
	{
		this.timePassed = (Fix)0L;
		this.animator.beginAnimThenPlayAnim(this.animData.GetAnimation("aStartHold"), this.animData.GetAnimation("hold"));
		this.state = State.Vibrate;
		this.player.Rumble(Rumble.BuildTension);
	}

	// Token: 0x06000680 RID: 1664 RVA: 0x00044EA4 File Offset: 0x000430A4
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		if (this.player.RumbleState == Rumble.BuildTension)
		{
			this.player.RumbleState = Rumble.None;
		}
		this.ability.KillPlayersOnContact = false;
		this.hasEnteredAbility = false;
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x06000681 RID: 1665 RVA: 0x00044EE0 File Offset: 0x000430E0
	private void ExitAbilityGrounded()
	{
		this.ExitAbility(new AbilityExitInfo
		{
			groundedSpeed = (Fix)0L,
			isFacingRight = true,
			selfImposedVelocity = this.body.selfImposedVelocity,
			externalVelocity = this.body.externalVelocity,
			isGrounded = true,
			justlanded = true,
			currentlyAttachedGround = this.physics.getAttachedGround(),
			position = this.body.position,
			radius = this.physics.radius,
			groundedLocalPosition = this.physics.LocalPlatformPos
		});
	}

	// Token: 0x06000682 RID: 1666 RVA: 0x00044F90 File Offset: 0x00043190
	private void ExitAbilityNoGround()
	{
		AbilityExitInfo exitInfo = default(AbilityExitInfo);
		this.ability.KillPlayersOnContact = false;
		exitInfo.groundedSpeed = (Fix)0L;
		exitInfo.isFacingRight = true;
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.externalVelocity = this.body.externalVelocity;
		exitInfo.isGrounded = false;
		exitInfo.justlanded = false;
		exitInfo.currentlyAttachedGround = null;
		exitInfo.position = this.body.position;
		exitInfo.radius = this.physics.radius;
		this.ExitAbility(exitInfo);
	}

	// Token: 0x06000683 RID: 1667 RVA: 0x0004502E File Offset: 0x0004322E
	private void Update()
	{
		if (this.state == State.Vibrate && !GameSessionHandler.GameIsPaused)
		{
			AudioManager.Get().PlayOrContinueLoop("meteor_vibrate");
		}
	}

	// Token: 0x06000684 RID: 1668 RVA: 0x00045050 File Offset: 0x00043250
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.timePassed += GameTime.FixedDeltaTime(this.player.Id, simDeltaTime);
		switch (this.state)
		{
		case State.Anticipation:
			this.physics.Move(Vec2.zero, simDeltaTime, true);
			break;
		case State.Jump:
			this.body.selfImposedVelocity = Vec2.up * this.speedCurve.Evaluate(this.timePassed) * this.jumpSpeed;
			break;
		case State.Vibrate:
		{
			if (this.timePassed > this.maxHoldTime || (this.timePassed > this.trueMinHoldTime && !this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012)))
			{
				this.Dash();
				this.animator.beginAnimation(this.animData.GetAnimation("release"));
				return;
			}
			Vec2 u = Vec2.NormalizedSafe(Updater.RandomInsideUnitCircle()) * this.vibrationStr * Fix.Max(this.timePassed, (Fix)0.5f);
			this.fixTrans.position -= this.prevOffset;
			this.fixTrans.position += u;
			this.prevOffset = u;
			this.body.selfImposedVelocity = Vec2.up * this.holdSpeed;
			this.body.externalVelocity *= (Fix)0.8;
			break;
		}
		case State.Dash:
			this.updatesPassedInDash++;
			if (this.updatesPassedInDash > this.FixedUpdatesInDash)
			{
				if (this.hitGround != null)
				{
					this.fixTrans.position = this.hitGround.PositionFromLocalPlayerPos(this.HitGroundLocalPosition, this.physics.radius);
					this.physics.AttachToGround(this.hitGround, this.fixTrans.position);
					this.ExitAbilityGrounded();
					return;
				}
				this.fixTrans.position = new Vec2(this.fixTrans.position.x, SceneBounds.WaterHeight - (Fix)20L);
			}
			return;
		}
		if (this.physics.VelocityBasedRaycasts(true, simDeltaTime))
		{
			this.ExitAbilityGrounded();
		}
	}

	// Token: 0x06000685 RID: 1669 RVA: 0x000452BC File Offset: 0x000434BC
	private void SpawnSmearEffect(Vec2 from, Vec2 to)
	{
		GameObject gameObject = FixTransform.InstantiateFixed(this.SmearFramePrefab, to);
		SpriteRenderer component = gameObject.GetComponent<SpriteRenderer>();
		DPhysicsBox component2 = gameObject.GetComponent<DPhysicsBox>();
		FixTransform component3 = gameObject.GetComponent<FixTransform>();
		component2.ManualInit();
		this.ability.GetSlimeController().GetPlayerCollision().IgnoreCollider(component2, PlayerCollision.IgnoreColliderInd.meteor);
		this.ability.GetPlayerCollision().IgnoreCollider(component2, PlayerCollision.IgnoreColliderInd.meteor);
		Vec2 v = to - from;
		Vec2 vec = component2.CalcExtents();
		Fix y = vec.y;
		vec.y = Vec2.Magnitude(v) * (Fix)0.5f;
		vec.x *= this.fixTrans.Scale;
		component2.SetExtents(vec);
		Vec2 offset = component3.offset;
		offset.y *= vec.y / y;
		component3.offset = offset;
		float y2 = ((Vector2)v).magnitude / (float)y;
		gameObject.transform.localScale = new Vector3((float)this.fixTrans.Scale, y2, 1f);
		component.material.SetVector("_Scale", new Vector4(1f, gameObject.transform.localScale.y * (float)this.smearScaling, 1f));
		component.material.SetColor("_ShadowColor", this.spriteRen.material.GetColor("_ShadowColor"));
		component.material.SetColor("_MainColor", this.spriteRen.material.GetColor("_MainColor"));
		component.material.SetColor("_ReflectionColour", this.spriteRen.material.GetColor("_ReflectionColour"));
		gameObject.GetComponent<Explosion>().PlayerOwnerId = this.playerInfo.playerId;
	}

	// Token: 0x06000686 RID: 1670 RVA: 0x000454AC File Offset: 0x000436AC
	private void Dash()
	{
		this.ability.KillPlayersOnContact = true;
		Fix fix = Fix.Min(this.timePassed / this.maxHoldTime, Fix.One);
		this.state = State.Dash;
		this.updatesPassedInDash = 0;
		this.body.selfImposedVelocity = Vec2.zero;
		this.body.externalVelocity = Vec2.zero;
		this.spriteRen.enabled = false;
		this.raycastHits.Clear();
		bool flag = DetPhysics.Get().RaycastAll(this.fixTrans.position + Vec2.down * this.physics.radius, Vec2.down, (Fix)1000000L, this.raycastMask, this.raycastHits, this.hitbox.GetPhysicsParent().instanceId);
		Vec2 position = this.body.position;
		if (flag)
		{
			for (int i = 0; i < this.raycastHits.Count; i++)
			{
				Vec2 nearPos = this.raycastHits[i].nearPos;
				if (this.raycastHits[i].layer == LayerMask.NameToLayer("wall"))
				{
					StickyRoundedRectangle component = this.raycastHits[i].pp.fixTrans.GetComponent<StickyRoundedRectangle>();
					Vec2 closestPoint = component.GetClosestPoint(nearPos);
					this.smokeParticle.transform.parent.transform.position = (Vector3)closestPoint;
					this.smokeParticle.Play();
					this.body.position = nearPos;
					this.HitGroundLocalPosition = component.LocalPlayerPosFromPos(closestPoint, this.physics.radius);
					Fix fix2 = (fix + Fix.One) * (Fix)0.5f;
					if (!(closestPoint.x < component.GetGroundBody().position.x))
					{
						-Fix.One;
					}
					else
					{
						Fix one = Fix.One;
					}
					component.GetGroundBody().AddForceAtPosition(Vec2.down * this.groundForce * fix2, nearPos, ForceMode2D.Force);
					StickyRoundedRectangle component2 = component.GetComponent<StickyRoundedRectangle>();
					float num = (1f + (float)fix * 0.4f) * Mathf.Min((float)this.fixTrans.Scale, 1.5f);
					this.smokeParticle.transform.localScale = new Vector3(num, num, 1f);
					this.smokeParticle.transform.GetChild(0).localScale = new Vector3(num, num, 1f);
					if (this.timePassed > this.timeBeforeDrop)
					{
						component2.DropAllAttachedPlayers(this.playerInfo.playerId, this.playerPushForce * this.timePassed);
						ShakablePlatform component3 = component.GetComponent<ShakablePlatform>();
						if (component3 != null)
						{
							component3.AddShake(this.shakeDuration, this.shakeStr, 100, null, this.spinCurve);
						}
					}
					else
					{
						ShakablePlatform component4 = component.GetComponent<ShakablePlatform>();
						if (component4 != null)
						{
							component4.AddShake(this.shakeDuration, this.shakeStr / (Fix)3L, 0, null, this.spinCurve);
						}
					}
					Shockwave shockwave = FixTransform.InstantiateFixed<Shockwave>(this.ShockwavePrefab, nearPos);
					shockwave.SetPlayerId(this.playerInfo.playerId);
					shockwave.AddObjectToIgnore(component.gameObject.GetInstanceID());
					shockwave.platformForce *= fix2;
					shockwave.defaultForce *= fix2;
					this.SpawnSmearEffect(position, nearPos);
					this.body.position = component.PositionFromLocalPlayerPos(this.HitGroundLocalPosition, this.physics.radius);
					this.physics.AttachToGround(component, this.fixTrans.position);
					AudioManager.Get().Play("meteor_dash");
					this.ExitAbilityGrounded();
					return;
				}
				if (this.raycastHits[i].layer == LayerMask.NameToLayer("Water"))
				{
					this.body.position = new Vec2(this.body.position.x, SceneBounds.WaterHeight - (Fix)20f);
					base.transform.position = (Vector3)this.body.position;
					this.SpawnSmearEffect(position, nearPos);
					AudioManager.Get().Play("dash");
					this.ExitAbilityNoGround();
					return;
				}
				this.body.position = nearPos;
				Box physicsBox = this.hitbox.physicsBox;
				physicsBox.center = nearPos;
				CollisionInformation collisionInformation = new CollisionInformation
				{
					collider = physicsBox,
					colliderImpactVelocity = Vec2.down * (Fix)50L,
					colliderPP = this.hitbox.pp,
					contactPoint = nearPos,
					layer = base.gameObject.layer,
					normal = Vec2.up,
					penetration = (Fix)0.1f,
					pp = this.raycastHits[i].pp
				};
				this.raycastHits[i].pp.collisionCallback.OnCollide(collisionInformation);
				Circle circle = new Circle
				{
					center = this.raycastHits[i].nearPos,
					layer = this.raycastHits[i].layer,
					radius = Fix.One
				};
				collisionInformation = new CollisionInformation
				{
					collider = circle,
					colliderImpactVelocity = Vec2.zero,
					colliderPP = this.raycastHits[i].pp,
					contactPoint = nearPos,
					layer = this.raycastHits[i].layer,
					normal = Vec2.up,
					penetration = (Fix)0.1f,
					pp = this.hitbox.pp
				};
				this.hitbox.OnCollide(collisionInformation);
				if (!this.hasEnteredAbility)
				{
					AudioManager.Get().Play("dash");
					this.SpawnSmearEffect(position, nearPos);
					return;
				}
			}
			return;
		}
		this.body.position = new Vec2(this.body.position.x, SceneBounds.WaterHeight - (Fix)10L);
		this.SpawnSmearEffect(position, new Vec2(this.body.position.x, SceneBounds.WaterHeight));
		this.body.selfImposedVelocity = Vec2.zero;
		this.body.externalVelocity = Vec2.zero;
		AudioManager.Get().Play("dash");
		this.ExitAbilityNoGround();
	}

	// Token: 0x06000687 RID: 1671 RVA: 0x00045B6D File Offset: 0x00043D6D
	public void SetPlayerId(int id)
	{
	}

	// Token: 0x06000688 RID: 1672 RVA: 0x00045B6F File Offset: 0x00043D6F
	public int GetPlayerId()
	{
		return this.playerInfo.playerId;
	}

	// Token: 0x06000689 RID: 1673 RVA: 0x00045B7C File Offset: 0x00043D7C
	public Material GetPlayerMaterial()
	{
		return this.playerInfo.playerMaterial;
	}

	// Token: 0x0400082A RID: 2090
	public Fix timeBeforeDrop = (Fix)1L;

	// Token: 0x0400082B RID: 2091
	public Fix jumpSpeed;

	// Token: 0x0400082C RID: 2092
	public Fix holdSpeed;

	// Token: 0x0400082D RID: 2093
	public Fix maxHoldTime = (Fix)2L;

	// Token: 0x0400082E RID: 2094
	public Fix minHoldTime = (Fix)0.5f;

	// Token: 0x0400082F RID: 2095
	public AnimationCurveFixed speedCurve;

	// Token: 0x04000830 RID: 2096
	public AnimationData animData;

	// Token: 0x04000831 RID: 2097
	public GameObject SmokePrefab;

	// Token: 0x04000832 RID: 2098
	public GameObject SmearFramePrefab;

	// Token: 0x04000833 RID: 2099
	public Shockwave ShockwavePrefab;

	// Token: 0x04000834 RID: 2100
	private PlayerInfo playerInfo;

	// Token: 0x04000835 RID: 2101
	private Player player;

	// Token: 0x04000836 RID: 2102
	private State state;

	// Token: 0x04000837 RID: 2103
	private Ability ability;

	// Token: 0x04000838 RID: 2104
	private SpriteRenderer spriteRen;

	// Token: 0x04000839 RID: 2105
	private PlayerBody body;

	// Token: 0x0400083A RID: 2106
	private PlayerPhysics physics;

	// Token: 0x0400083B RID: 2107
	private SpriteAnimator animator;

	// Token: 0x0400083C RID: 2108
	private FixTransform fixTrans;

	// Token: 0x0400083D RID: 2109
	private DPhysicsBox hitbox;

	// Token: 0x0400083E RID: 2110
	private Fix trueMinHoldTime;

	// Token: 0x0400083F RID: 2111
	private Fix timePassed = (Fix)0L;

	// Token: 0x04000840 RID: 2112
	private bool hasEnteredAbility;

	// Token: 0x04000841 RID: 2113
	private Vec2 prevOffset;

	// Token: 0x04000842 RID: 2114
	public Fix vibrationStr = (Fix)1L;

	// Token: 0x04000843 RID: 2115
	private int updatesPassedInDash;

	// Token: 0x04000844 RID: 2116
	public int FixedUpdatesInDash = 5;

	// Token: 0x04000845 RID: 2117
	public Fix smearScaling = (Fix)0.5f;

	// Token: 0x04000846 RID: 2118
	public Fix groundForce = (Fix)30f;

	// Token: 0x04000847 RID: 2119
	public Fix spinSpeed = (Fix)100L;

	// Token: 0x04000848 RID: 2120
	public AnimationCurveFixed spinCurve;

	// Token: 0x04000849 RID: 2121
	public Fix playerPushForce = (Fix)30L;

	// Token: 0x0400084A RID: 2122
	private StickyRoundedRectangle hitGround;

	// Token: 0x0400084B RID: 2123
	private Fix HitGroundLocalPosition;

	// Token: 0x0400084C RID: 2124
	public LayerMask raycastMask;

	// Token: 0x0400084D RID: 2125
	private List<RaycastInformation> raycastHits = new List<RaycastInformation>();

	// Token: 0x0400084E RID: 2126
	public Fix shakeStr = (Fix)30L;

	// Token: 0x0400084F RID: 2127
	public Fix shakeDuration = Fix.One;

	// Token: 0x04000850 RID: 2128
	public Fix rotationStr = Fix.One;

	// Token: 0x04000851 RID: 2129
	private RaycastHit2D[] rayCastHits = new RaycastHit2D[1];

	// Token: 0x04000852 RID: 2130
	private ParticleSystem smokeParticle;
}
