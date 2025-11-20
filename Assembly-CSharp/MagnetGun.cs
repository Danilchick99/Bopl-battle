using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200006D RID: 109
[RequireComponent(typeof(Ability))]
public class MagnetGun : MonoUpdatable, IAbilityComponent
{
	// Token: 0x0600041C RID: 1052 RVA: 0x0002E4DC File Offset: 0x0002C6DC
	public static void StaticUpdate()
	{
		for (int i = 0; i < MagnetGun.parryHitboxes.Count; i++)
		{
			for (int j = i + 1; j < MagnetGun.parryHitboxes.Count; j++)
			{
				Circle circle = MagnetGun.parryHitboxes[i].circle;
				Circle circle2 = MagnetGun.parryHitboxes[j].circle;
				MagnetGun magnetGunRef = MagnetGun.parryHitboxes[i].magnetGunRef;
				MagnetGun magnetGunRef2 = MagnetGun.parryHitboxes[j].magnetGunRef;
				if (PhysTools.CollisionTest(circle, circle2) && magnetGunRef != null && !magnetGunRef.IsDestroyed && magnetGunRef2 != null && !magnetGunRef2.IsDestroyed && magnetGunRef2.isActiveAndEnabled && magnetGunRef.isActiveAndEnabled)
				{
					Vec2 vec = Vec2.NormalizedSafe(magnetGunRef.body.position - magnetGunRef2.body.position);
					magnetGunRef.Parry(vec);
					magnetGunRef2.Parry(-vec);
				}
			}
		}
		MagnetGun.parryHitboxes.Clear();
	}

	// Token: 0x0600041D RID: 1053 RVA: 0x0002E5E5 File Offset: 0x0002C7E5
	public void Parry(Vec2 direction)
	{
		if (this.state == MagnetGun.MagnetState.prepulling || this.state == MagnetGun.MagnetState.pulling)
		{
			this.enterPause();
			this.body.AddForce(direction * this.parryPushStr);
		}
	}

	// Token: 0x0600041E RID: 1054 RVA: 0x0002E616 File Offset: 0x0002C816
	public override void Init()
	{
	}

	// Token: 0x0600041F RID: 1055 RVA: 0x0002E618 File Offset: 0x0002C818
	public void OnScaleChanged(Fix scaleMultiplier)
	{
		this.FirepointOffset *= scaleMultiplier;
	}

	// Token: 0x06000420 RID: 1056 RVA: 0x0002E62C File Offset: 0x0002C82C
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.hurtbox = base.GetComponent<DPhysicsBox>();
		this.playerCol = base.GetComponent<PlayerCollision>();
		this.batteryRen = base.transform.GetChild(0).GetComponent<SpriteRenderer>();
		this.magnetRen = base.transform.GetChild(1).GetComponent<SpriteRenderer>();
		this.magnetTOPRen = base.transform.GetChild(2).GetComponent<SpriteRenderer>();
		this.idleSpark = base.transform.GetChild(3).GetComponent<ParticleSystem>();
		this.heldParticle = UnityEngine.Object.Instantiate<HeldMagnetParticle>(this.heldParticlePrefab, this.idleSpark.transform.position, Quaternion.identity);
		this.particle_heldObject = this.heldParticle.particle;
		this.heldParticleShapeSize = this.particle_heldObject.shape.scale.x;
		this.particle_heldObject_child = this.heldParticle.particle_child;
		this.magnetRen.enabled = false;
		this.batteryRen.enabled = false;
		this.magnetTOPRen.enabled = false;
	}

	// Token: 0x06000421 RID: 1057 RVA: 0x0002E77C File Offset: 0x0002C97C
	private void updateParticle(SpriteRenderer heldRenderer)
	{
		bool flag = GameTime.IsTimeStoppedFor(this.playerInfo.playerId);
		if (this.state == MagnetGun.MagnetState.locked)
		{
			if (this.heldItemState == MagnetGun.HeldItemType.blackhole && this.heldBlackHole != null && !this.heldBlackHole.IsDestroyed)
			{
				this.heldParticle.SetScale(this.heldParticleShapeSize / this.heldBlackHole.transform.localScale.x, 5f);
			}
			this.idleSpark.Stop();
			if (heldRenderer != null)
			{
				this.particle_heldObject.shape.spriteRenderer = heldRenderer;
				this.particle_heldObject_child.shape.spriteRenderer = heldRenderer;
			}
			if (this.particle_heldObject.isPaused || this.particle_heldObject.isStopped || !this.particle_heldObject.isPlaying)
			{
				if (this.heldItemState == MagnetGun.HeldItemType.spell)
				{
					return;
				}
				if (!flag)
				{
					this.particle_heldObject.Play();
					this.particle_heldObject_child.Play();
					return;
				}
			}
			else if (flag)
			{
				this.particle_heldObject.Play();
				this.particle_heldObject_child.Play();
				return;
			}
		}
		else
		{
			if (this.state == MagnetGun.MagnetState.exiting || this.state == MagnetGun.MagnetState.paused)
			{
				this.heldParticle.DelayedStop();
				this.idleSpark.Stop();
				return;
			}
			if (this.particle_heldObject.isPaused || this.particle_heldObject.isStopped || !this.particle_heldObject.isPlaying)
			{
				this.heldParticle.DelayedStop();
			}
		}
	}

	// Token: 0x06000422 RID: 1058 RVA: 0x0002E8F8 File Offset: 0x0002CAF8
	public void OnEnterAbility()
	{
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.batteryRen.material = this.playerInfo.playerMaterial;
		this.magnetRen.material = this.playerInfo.playerMaterial;
		this.magnetTOPRen.material = this.playerInfo.playerMaterial;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hurtbox.UpdatePhysicsPositions();
		this.body.rotation = Fix.Zero;
		this.body.externalVelocity = Vec2.zero;
		this.batteryTicks = 0;
		this.magnetTicks = 0;
		this.timeSpentPulling = Fix.Zero;
		this.heldParticle.reset();
		this.heldParticle.SetScale(1f, 1f);
		this.idleSpark.Stop();
		this.state = MagnetGun.MagnetState.entering;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("enter"), new Action(this.enterPrePull));
		if (!this.playerInfo.isGrounded)
		{
			this.physics.gravity_modifier = (Fix)0.03f;
			this.body.selfImposedVelocity = this.playerInfo.selfImposedVelocity * (Fix)0.1f;
			this.body.externalVelocity = this.playerInfo.externalVelocity * (Fix)0.1f;
		}
		this.heldBoulder = null;
		this.heldItem = null;
		this.heldBlackHole = null;
		this.heldItem = null;
		this.heldItemSlimeController = null;
		this.inputVector = this.playerInfo.forwardsVector;
		this.magnetRen.enabled = false;
		this.batteryRen.enabled = false;
		this.magnetTOPRen.enabled = false;
		this.hasFired = false;
		this.body.rotation = Fix.Zero;
		AudioManager.Get().Play("magnetEnter");
	}

	// Token: 0x06000423 RID: 1059 RVA: 0x0002EB21 File Offset: 0x0002CD21
	private void enterPrePull()
	{
		this.state = MagnetGun.MagnetState.prepulling;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("prepull"), new Action(this.enterPull));
	}

	// Token: 0x06000424 RID: 1060 RVA: 0x0002EB54 File Offset: 0x0002CD54
	private void enterPull()
	{
		this.state = MagnetGun.MagnetState.pulling;
		this.animator.beginAnimation(this.animData.GetAnimation("idle"));
		this.magnetRen.enabled = true;
		this.batteryRen.enabled = true;
		this.magnetTOPRen.enabled = true;
	}

	// Token: 0x06000425 RID: 1061 RVA: 0x0002EBA8 File Offset: 0x0002CDA8
	private void enterPause()
	{
		this.state = MagnetGun.MagnetState.paused;
		this.heldItemState = MagnetGun.HeldItemType.nothing;
		this.animator.beginAnimation(this.animData.GetAnimation("idle"));
		this.magnetRen.enabled = true;
		this.batteryRen.enabled = true;
		this.magnetTOPRen.enabled = true;
		this.idleSpark.Stop();
		AudioManager.Get().Play("magnetPause");
	}

	// Token: 0x06000426 RID: 1062 RVA: 0x0002EC1C File Offset: 0x0002CE1C
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		this.body.rotation = Fix.Zero;
		this.physics.UnGround(true, false);
		exitInfo.groundedSpeed = this.physics.groundedSpeed;
		exitInfo.isGrounded = this.physics.IsGrounded();
		exitInfo.isFacingRight = (this.inputVector.x >= 0L);
		exitInfo.position = this.body.position;
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.externalVelocity = this.body.externalVelocity;
		exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
		exitInfo.lastSprite = this.spriteRen.sprite;
		exitInfo.groundedLocalPosition = this.physics.LocalPlatformPos;
		exitInfo.radius = this.physics.radius;
		this.playerCol.IgnoreCollider(null, PlayerCollision.IgnoreColliderInd.magnet);
		this.heldParticle.DelayedStop();
		this.idleSpark.Stop();
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x06000427 RID: 1063 RVA: 0x0002ED30 File Offset: 0x0002CF30
	private void OnDrawGizmos()
	{
		Vector2 v = base.transform.position + (float)(this.FirepointOffset.y + this.extraOffset.y) * base.transform.up + (float)(this.FirepointOffset.x + this.extraOffset.x) * base.transform.right;
		Gizmos.DrawWireSphere(v, 0.3f);
		Gizmos.DrawWireSphere(v, (float)this.pickupRadius * base.transform.localScale.x);
		Gizmos.DrawWireSphere(v, Mathf.Sqrt((float)this.FastPullSqrRadius));
	}

	// Token: 0x06000428 RID: 1064 RVA: 0x0002EE0C File Offset: 0x0002D00C
	private Vec2 CurrentFirePoint()
	{
		return this.body.position + (this.FirepointOffset.y + this.extraOffset.y) * this.body.up + (this.FirepointOffset.x + this.extraOffset.x) * this.body.right;
	}

	// Token: 0x06000429 RID: 1065 RVA: 0x0002EE84 File Offset: 0x0002D084
	private void EmptyExitAbility()
	{
		this.playerCol.IgnoreCollider(null, PlayerCollision.IgnoreColliderInd.magnet);
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x0600042A RID: 1066 RVA: 0x0002EEB0 File Offset: 0x0002D0B0
	private void Fire(Vec2 inputVector)
	{
		this.hasFired = true;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("exit"), new Action(this.EmptyExitAbility));
		Vec2 up = new Vec2(-inputVector.y, inputVector.x);
		this.body.up = up;
		this.CurrentFirePoint();
		inputVector = Vec2.NormalizedSafe(inputVector);
		this.Shoot(inputVector);
		this.physics.gravity_modifier = Fix.One;
		if (this.physics.IsGrounded())
		{
			this.body.selfImposedVelocity = -this.physics.getAttachedGround().currentNormal(this.body) * this.KnockBack;
			this.physics.UnGround(true, false);
		}
		else
		{
			this.body.selfImposedVelocity = -inputVector * this.KnockBack;
		}
		this.state = MagnetGun.MagnetState.exiting;
	}

	// Token: 0x0600042B RID: 1067 RVA: 0x0002EFA8 File Offset: 0x0002D1A8
	private void Shoot(Vec2 dir)
	{
		if (this.state == MagnetGun.MagnetState.locked)
		{
			this.state = MagnetGun.MagnetState.exiting;
			switch (this.heldItemState)
			{
			case MagnetGun.HeldItemType.nothing:
				break;
			case MagnetGun.HeldItemType.item:
			case MagnetGun.HeldItemType.spell:
			{
				Fix fix = this.FireForce;
				if (this.heldItem.gameObject.layer == LayerMask.NameToLayer("Projectile"))
				{
					fix *= (Fix)2L;
				}
				else if (this.heldItem.gameObject.layer == LayerMask.NameToLayer("Player"))
				{
					fix = this.FireRockForce;
				}
				else if (this.heldItem.gameObject.layer == LayerMask.NameToLayer("spell"))
				{
					fix *= this.heldItem.Scale;
				}
				else
				{
					if (this.heldItem.GetComponent<Missile>())
					{
						this.heldItem.up = dir;
						this.heldItem.velocity = this.FireMissileForce * dir;
						this.heldItem = null;
						this.pickedupBounceBall = null;
						return;
					}
					if (this.heldItem.GetComponent<Mine>())
					{
						this.heldItem.velocity = this.FireForceMines * dir;
					}
				}
				if (this.heldBoulder)
				{
					fix = this.FireBoulderForce;
				}
				this.heldItem.AddForce(fix * dir, ForceMode2D.Force);
				this.heldItem = null;
				this.pickedupBounceBall = null;
				return;
			}
			case MagnetGun.HeldItemType.player:
			{
				Vec2 vec = this.FireRagdollForce * dir;
				if (this.heldItemSlimeController.body.ropeBody != null && vec.y > Fix.Zero)
				{
					this.heldItemSlimeController.body.ropeBody.SetTimeInAir(Fix.One / (Fix)10L, this.heldItemSlimeController.body.topAttachment);
				}
				this.heldItemSlimeController.ApplyRagDoll(this.fireRagdollDuration, vec, true, true, null);
				SlimeController slimeController = this.heldItemSlimeController;
				if (slimeController != null)
				{
					slimeController.playerPhysics.VelocityBasedRaycasts(true, (Fix)0.0001);
				}
				this.heldItemSlimeController = null;
				return;
			}
			case MagnetGun.HeldItemType.blackhole:
				this.heldBlackHole.AddForce(this.heldBlackHole.GetMass() * this.FireBlackHoleForce * dir);
				this.heldBlackHole = null;
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x0600042C RID: 1068 RVA: 0x0002F1F4 File Offset: 0x0002D3F4
	private bool TryPullItems()
	{
		Fix fix = this.pullStrMultiplierCurve.Evaluate(this.timeSpentPulling / this.maxPullDuration);
		Vec2 vec = this.CurrentFirePoint();
		DetPhysics detPhysics = DetPhysics.Get();
		Fix fix2 = (Fix)1000L;
		Fix fix3 = this.pullWidth;
		Vec2 vec2 = Vec2.NormalizedSafe(this.inputVector);
		RaycastInformation raycastInformation = detPhysics.RaycastToClosestRoundedRect(vec, vec2, (Fix)10000L);
		if (raycastInformation)
		{
			fix2 = raycastInformation.nearDist / (Fix)2L;
		}
		Tools.Debug_DrawLine_fu(vec, raycastInformation.nearPos, Color.green);
		fix2 = Fix.Max(fix2, (Fix)0.01);
		fix3 = Fix.Max(fix3, (Fix)0.01);
		Box box = new Box
		{
			center = vec,
			right = vec2 * fix2,
			up = Vec2.MulByI(vec2) * fix3,
			inverseExtents = new Vec2(Fix.One / fix2, Fix.One / fix3)
		};
		box.center += box.right;
		int num = detPhysics.CollideBox(box, ref MagnetGun.hitBuffer, this.onlyPull);
		bool result = false;
		int i = 0;
		while (i < num)
		{
			Vec2 position = MagnetGun.hitBuffer[i].fixTrans.position;
			Fix x = Vec2.SqrMagnitude(position - this.FirepointOffset);
			Fix fix4 = fix;
			if (MagnetGun.hitBuffer[i].fixTrans.gameObject.layer == LayerMask.NameToLayer("Projectile"))
			{
				if (x < this.FastPullSqrRadius)
				{
					fix4 *= this.closePullStrMul;
				}
				BoplBody component = MagnetGun.hitBuffer[i].fixTrans.GetComponent<BoplBody>();
				if (component)
				{
					component.AddForce(-this.projectilePullStr * fix4 * vec2, ForceMode2D.Force);
					goto IL_451;
				}
				goto IL_451;
			}
			else if (MagnetGun.hitBuffer[i].fixTrans.gameObject.layer == LayerMask.NameToLayer("wall"))
			{
				if (!this.physics.IsGrounded() || this.physics.getAttachedGround().HierarchyNumber != MagnetGun.hitBuffer[i].fixTrans.GetComponent<StickyRoundedRectangle>().HierarchyNumber)
				{
					Vec2 v = position - this.body.position;
					Vec2 pos = this.body.position + Vec2.Dot(v, vec2) * vec2;
					Tools.Debug_DrawPos_fu(pos, Color.red);
					MagnetGun.hitBuffer[i].fixTrans.GetComponent<BoplBody>().AddForceAtPosition(-this.wallPullStr * fix4 * vec2, pos, ForceMode2D.Force);
					goto IL_451;
				}
			}
			else if (MagnetGun.hitBuffer[i].fixTrans.gameObject.layer == LayerMask.NameToLayer("RigidBodyAffector"))
			{
				BlackHole component2 = MagnetGun.hitBuffer[i].fixTrans.GetComponent<BlackHole>();
				if (component2)
				{
					component2.AddForce(-this.blackHolePullStr * vec2);
					goto IL_451;
				}
				goto IL_451;
			}
			else
			{
				if (x < this.FastPullSqrRadius)
				{
					fix4 *= this.closePullStrMul;
				}
				BoplBody component3 = MagnetGun.hitBuffer[i].fixTrans.GetComponent<BoplBody>();
				if (component3)
				{
					component3.AddForce(-this.pullStr * fix4 * vec2, ForceMode2D.Force);
					goto IL_451;
				}
				PlayerBody component4 = MagnetGun.hitBuffer[i].fixTrans.GetComponent<PlayerBody>();
				MachoThrow2 component5 = MagnetGun.hitBuffer[i].fixTrans.GetComponent<MachoThrow2>();
				if (!(component4 != null))
				{
					goto IL_451;
				}
				if (component5 != null)
				{
					component4.externalVelocity -= this.MachoSlimePullStr * fix4 * vec2;
					goto IL_451;
				}
				component4.externalVelocity -= this.playerPullStr * fix4 * vec2;
				goto IL_451;
			}
			IL_454:
			i++;
			continue;
			IL_451:
			result = true;
			goto IL_454;
		}
		return result;
	}

	// Token: 0x0600042D RID: 1069 RVA: 0x0002F668 File Offset: 0x0002D868
	private bool TryPickupNearbyItems()
	{
		Vec2 vec = this.CurrentFirePoint();
		DetPhysics detPhysics = DetPhysics.Get();
		this.hurtbox.enabled = false;
		int num = detPhysics.CircleCastAll(vec, this.pickupRadius * this.body.fixtrans.Scale, this.onlyPickup, ref MagnetGun.hitBuffer);
		this.hurtbox.enabled = true;
		Fix y = Fix.MaxValue;
		int num2 = -1;
		MagnetGun.parryHitboxes.Add(new MagnetGun.ParryHitbox
		{
			circle = new Circle
			{
				center = vec,
				radius = this.pickupRadius * this.body.fixtrans.Scale
			},
			magnetGunRef = this
		});
		for (int i = 0; i < num; i++)
		{
			if (!(MagnetGun.hitBuffer[i].fixTrans == null) && !MagnetGun.hitBuffer[i].fixTrans.IsDestroyed && MagnetGun.hitBuffer[i].fixTrans.gameObject.activeSelf && (MagnetGun.hitBuffer[i].fixTrans.gameObject.layer != LayerMask.NameToLayer("wall") || MagnetGun.hitBuffer[i].fixTrans.CompareTag("boulder")))
			{
				if (MagnetGun.hitBuffer[i].fixTrans.gameObject.layer == LayerMask.NameToLayer("Player"))
				{
					SlimeController component = MagnetGun.hitBuffer[i].fixTrans.GetComponent<SlimeController>();
					if (component != null && !component.IsDestroyed && !component.HasSpawned)
					{
						goto IL_1E4;
					}
				}
				Fix fix = Vec2.SqrMagnitude(MagnetGun.hitBuffer[i].fixTrans.position - vec);
				if (fix < y)
				{
					y = fix;
					num2 = i;
				}
			}
			IL_1E4:;
		}
		if (num2 != -1)
		{
			this.extraOffset = Vec2.right * (Fix)1.5 * (Fix.Max(MagnetGun.hitBuffer[num2].fixTrans.Scale, Fix.One) - Fix.One);
			this.heldBoulder = null;
			if (this.state == MagnetGun.MagnetState.prepulling)
			{
				this.enterPull();
			}
			if (MagnetGun.hitBuffer[num2].fixTrans.gameObject.layer != LayerMask.NameToLayer("RigidBodyAffector"))
			{
				this.playerCol.IgnoreCollider(MagnetGun.hitBuffer[num2].fixTrans.GetComponent<IPhysicsCollider>(), PlayerCollision.IgnoreColliderInd.magnet);
			}
			if (MagnetGun.hitBuffer[num2].fixTrans.gameObject.layer == LayerMask.NameToLayer("Player"))
			{
				this.pickedupBounceBall = MagnetGun.hitBuffer[num2].fixTrans.GetComponent<BounceBall>();
				if (this.pickedupBounceBall != null && !this.pickedupBounceBall.IsDestroyed)
				{
					this.extraOffset += this.playerRockExtraOffset;
					this.heldItem = MagnetGun.hitBuffer[num2].fixTrans.GetComponent<BoplBody>();
					this.heldItemState = MagnetGun.HeldItemType.item;
					if (!(this.heldItem != null) || this.heldItem.IsDestroyed)
					{
						this.heldItemState = MagnetGun.HeldItemType.nothing;
						return false;
					}
					this.heldItem.angularVelocity = this.angVelOnLockedItem;
					this.body.AddForce(this.heldItem.velocity / (Fix)35L);
					if (this.heldItem.magnetGunHolder != null && !this.heldItem.magnetGunHolder.IsDestroyed)
					{
						this.heldItem.magnetGunHolder.OnItemWasStolen();
					}
					vec = this.CurrentFirePoint();
					this.heldPosition = this.heldItem.position;
				}
				else
				{
					AbilityMonoBehaviour component2 = MagnetGun.hitBuffer[num2].fixTrans.GetComponent<AbilityMonoBehaviour>();
					this.heldItemSlimeController = ((component2 != null) ? component2.GetSlimeController() : null);
					if (component2)
					{
						PlayerBody component3 = component2.GetComponent<PlayerBody>();
						Vec2 v = (component3 != null) ? component3.Velocity : Vec2.zero;
						this.body.AddForce(v / this.playerMass);
						AbilityExitInfo info = default(AbilityExitInfo);
						info.justlanded = false;
						info.groundedSpeed = Fix.Zero;
						info.isGrounded = false;
						info.isFacingRight = true;
						info.position = this.CurrentFirePoint();
						info.externalVelocity = Vec2.zero;
						info.selfImposedVelocity = Vec2.zero;
						info.currentlyAttachedGround = null;
						info.lastSprite = null;
						info.groundedLocalPosition = Fix.Zero;
						this.playerCol.IgnoreCollider(null, PlayerCollision.IgnoreColliderInd.magnet);
						component2.GetComponent<IAbilityComponent>().ExitAbility(info);
					}
					else
					{
						this.heldItemSlimeController = MagnetGun.hitBuffer[num2].fixTrans.GetComponent<SlimeController>();
						this.body.AddForce(this.heldItemSlimeController.body.Velocity / this.playerMass);
					}
					this.heldPosition = this.heldItemSlimeController.body.position;
					this.heldItemSlimeController.MagnetSteal(this);
					this.heldItemSlimeController.playerPhysics.UnGround(true, true);
					this.heldItemSlimeController.playerPhysics.skipNextUpdate = true;
					this.heldItemSlimeController.ApplyRagDoll(this.smallRagdollDuration, Vec2.zero, false, true, this);
					this.heldItemState = MagnetGun.HeldItemType.player;
				}
			}
			else if (MagnetGun.hitBuffer[num2].fixTrans.gameObject.layer == LayerMask.NameToLayer("RigidBodyAffector"))
			{
				BlackHole component4 = MagnetGun.hitBuffer[num2].fixTrans.GetComponent<BlackHole>();
				if (!component4 || component4.IsDestroyed || !(component4.GetMass() > 0L))
				{
					this.heldItemState = MagnetGun.HeldItemType.nothing;
					return false;
				}
				this.heldItemState = MagnetGun.HeldItemType.blackhole;
				this.heldBlackHole = component4;
				MagnetGun magnetGunHolder = this.heldBlackHole.magnetGunHolder;
				if (magnetGunHolder != null)
				{
					magnetGunHolder.OnItemWasStolen();
				}
				this.heldBlackHole.magnetGunHolder = this;
				this.heldBlackHole.Hold(this, 3);
				this.heldPosition = component4.dCircle.position;
				this.body.AddForce(component4.dCircle.velocity / this.playerMass);
			}
			else
			{
				this.heldItem = MagnetGun.hitBuffer[num2].fixTrans.GetComponent<BoplBody>();
				if (MagnetGun.hitBuffer[num2].fixTrans.gameObject.layer == LayerMask.NameToLayer("wall") && MagnetGun.hitBuffer[num2].fixTrans.CompareTag("boulder"))
				{
					this.heldBoulder = MagnetGun.hitBuffer[num2].fixTrans.GetComponent<Boulder>();
					this.extraOffset = this.boulderExtraOffset;
					this.body.AddForce(this.heldItem.velocity / (Fix)35L);
				}
				else
				{
					this.body.AddForce(this.heldItem.velocity / this.playerMass);
				}
				if (MagnetGun.hitBuffer[num2].fixTrans.gameObject.layer == LayerMask.NameToLayer("spell"))
				{
					this.heldItemState = MagnetGun.HeldItemType.spell;
				}
				else
				{
					this.heldItemState = MagnetGun.HeldItemType.item;
				}
				if (!(this.heldItem != null) || this.heldItem.IsDestroyed)
				{
					this.heldItemState = MagnetGun.HeldItemType.nothing;
					return false;
				}
				if (this.heldItem.magnetGunHolder != null && !this.heldItem.magnetGunHolder.IsDestroyed)
				{
					this.heldItem.magnetGunHolder.OnItemWasStolen();
				}
				this.heldPosition = this.heldItem.position;
				this.heldItem.angularVelocity = this.angVelOnLockedItem;
				if (this.heldItem.gameObject.layer == LayerMask.NameToLayer("weapon"))
				{
					this.heldItem.Hold(3L, this, false);
				}
				else
				{
					this.heldItem.Hold(3L, this, true);
				}
				StickyRoundedRectangle attachedGround = this.physics.getAttachedGround();
				if (this.physics.IsGrounded() && attachedGround != null && this.heldBoulder != null && !this.heldBoulder.IsDestroyed)
				{
					this.heldBoulder.Hold();
					if (attachedGround.HierarchyNumber == this.heldBoulder.GetComponent<StickyRoundedRectangle>().HierarchyNumber)
					{
						this.physics.UnGround(true, true);
					}
				}
			}
			this.idleSpark.Play();
			return true;
		}
		this.heldItemState = MagnetGun.HeldItemType.nothing;
		return false;
	}

	// Token: 0x0600042E RID: 1070 RVA: 0x0002FF38 File Offset: 0x0002E138
	public void OnItemWasStolen()
	{
		if (this.state != MagnetGun.MagnetState.exiting)
		{
			this.enterPause();
		}
	}

	// Token: 0x0600042F RID: 1071 RVA: 0x0002FF4C File Offset: 0x0002E14C
	private void SetSpriteFromAnim(SpriteFrame[] anim, SpriteRenderer spriteRen, int ticks)
	{
		int num = 0;
		for (int i = 0; i < anim.Length; i++)
		{
			num += anim[i].frameDuration;
		}
		ticks %= num;
		if (ticks < 0)
		{
			ticks = num + ticks;
		}
		int num2 = 0;
		int num3 = anim[num2].frameDuration;
		while (ticks > 0)
		{
			if (num3 == 0)
			{
				num2++;
				num3 += anim[num2].frameDuration;
			}
			else
			{
				num3--;
				ticks--;
			}
			if (num3 == 0)
			{
				num2++;
				num3 += anim[num2].frameDuration;
			}
		}
		spriteRen.sprite = anim[num2].sprite;
	}

	// Token: 0x06000430 RID: 1072 RVA: 0x0002FFE4 File Offset: 0x0002E1E4
	private void UpdateMagnetBatteryVisual()
	{
		if (this.state == MagnetGun.MagnetState.entering || this.state == MagnetGun.MagnetState.exiting || this.state == MagnetGun.MagnetState.prepulling || this.state == MagnetGun.MagnetState.paused)
		{
			this.batteryRen.enabled = false;
			this.magnetRen.enabled = false;
			this.magnetTOPRen.enabled = false;
			if (this.idleSpark.isPlaying)
			{
				this.idleSpark.Stop();
			}
		}
		else if (this.idleSpark.isStopped || this.idleSpark.isPaused)
		{
			this.idleSpark.Play();
		}
		Color color = this.spriteRen.color;
		this.batteryRen.color = color;
		this.magnetRen.color = color;
		this.magnetTOPRen.color = color;
		if (this.state == MagnetGun.MagnetState.pulling)
		{
			this.batteryRen.enabled = true;
			this.magnetRen.enabled = true;
			this.magnetTOPRen.enabled = true;
			SpriteFrame[] animation = this.animData.GetAnimation("magnet");
			SpriteFrame[] animation2 = this.animData.GetAnimation("battery");
			this.SetSpriteFromAnim(animation, this.magnetRen, this.magnetTicks);
			this.SetSpriteFromAnim(animation2, this.batteryRen, this.batteryTicks);
			SpriteFrame[] animation3 = this.animData.GetAnimation("magnetTOP");
			this.SetSpriteFromAnim(animation3, this.magnetTOPRen, this.magnetTicks);
			return;
		}
		if (this.state == MagnetGun.MagnetState.locked)
		{
			this.batteryRen.enabled = true;
			this.magnetRen.enabled = true;
			this.magnetTOPRen.enabled = true;
			SpriteFrame[] animation4 = this.animData.GetAnimation("magnet");
			SpriteFrame[] animation5 = this.animData.GetAnimation("battery");
			this.SetSpriteFromAnim(animation4, this.magnetRen, this.magnetTicks);
			this.SetSpriteFromAnim(animation5, this.batteryRen, this.batteryTicks);
			SpriteFrame[] animation6 = this.animData.GetAnimation("magnetTOP");
			this.SetSpriteFromAnim(animation6, this.magnetTOPRen, this.magnetTicks);
			return;
		}
		if (this.state == MagnetGun.MagnetState.paused)
		{
			this.batteryRen.enabled = true;
			this.magnetRen.enabled = true;
			this.magnetTOPRen.enabled = true;
			SpriteFrame[] animation7 = this.animData.GetAnimation("magnet");
			SpriteFrame[] animation8 = this.animData.GetAnimation("battery");
			this.SetSpriteFromAnim(animation7, this.magnetRen, this.magnetTicks);
			this.SetSpriteFromAnim(animation8, this.batteryRen, this.batteryTicks);
			SpriteFrame[] animation9 = this.animData.GetAnimation("magnetTOP");
			this.SetSpriteFromAnim(animation9, this.magnetTOPRen, this.magnetTicks);
		}
	}

	// Token: 0x06000431 RID: 1073 RVA: 0x0003028C File Offset: 0x0002E48C
	public override void LateUpdateSim(Fix SimDeltaTime)
	{
		this.nullItemTypeIfDropped();
		if (this.state == MagnetGun.MagnetState.locked)
		{
			switch (this.heldItemState)
			{
			case MagnetGun.HeldItemType.nothing:
			case MagnetGun.HeldItemType.item:
			case MagnetGun.HeldItemType.blackhole:
			case MagnetGun.HeldItemType.spell:
				break;
			case MagnetGun.HeldItemType.player:
			{
				if (this.heldItemSlimeController.playerPhysics.IsGrounded())
				{
					this.heldItemSlimeController.playerPhysics.UnGround(false, false);
					this.heldItemSlimeController.body.position = this.CurrentFirePoint();
				}
				RopeBody ropeBody = this.heldItemSlimeController.body.ropeBody;
				if (ropeBody != null && ropeBody.enabled)
				{
					int num = this.heldItemSlimeController.body.topAttachment ? 0 : (ropeBody.segmentCount - 1);
					ropeBody.segment[num] = this.heldPosition;
				}
				break;
			}
			default:
				return;
			}
		}
	}

	// Token: 0x06000432 RID: 1074 RVA: 0x00030354 File Offset: 0x0002E554
	private void nullItemTypeIfDropped()
	{
		if (this.state == MagnetGun.MagnetState.locked)
		{
			switch (this.heldItemState)
			{
			case MagnetGun.HeldItemType.nothing:
				break;
			case MagnetGun.HeldItemType.item:
			case MagnetGun.HeldItemType.spell:
				if (this.heldItem == null || this.heldItem.IsDestroyed || !this.heldItem.gameObject.activeInHierarchy)
				{
					this.heldItem = null;
					this.heldBoulder = null;
					this.heldItemState = MagnetGun.HeldItemType.nothing;
					this.heldParticle.DelayedStop();
					this.heldParticle.SetRenderer(null);
					this.heldParticle.Update();
					return;
				}
				break;
			case MagnetGun.HeldItemType.player:
				if (this.heldItemSlimeController == null || this.heldItemSlimeController.IsDestroyed || !this.heldItemSlimeController.gameObject.activeInHierarchy)
				{
					this.heldItemSlimeController = null;
					this.heldItemState = MagnetGun.HeldItemType.nothing;
					this.heldParticle.DelayedStop();
					this.heldParticle.SetRenderer(null);
					this.heldParticle.Update();
					return;
				}
				break;
			case MagnetGun.HeldItemType.blackhole:
				if (this.heldBlackHole == null || this.heldBlackHole.IsDestroyed || !this.heldBlackHole.gameObject.activeInHierarchy)
				{
					this.heldBlackHole = null;
					this.heldItemState = MagnetGun.HeldItemType.nothing;
					this.heldParticle.DelayedStop();
					this.heldParticle.SetRenderer(null);
					this.heldParticle.Update();
				}
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x06000433 RID: 1075 RVA: 0x000304B8 File Offset: 0x0002E6B8
	private Fix interpolationWallRaycast(Vec2 origin, Vec2 dir, Fix distance)
	{
		RaycastInformation raycastInformation = DetPhysics.Get().RaycastToClosestRoundedRect(origin, dir, (Fix)1000L);
		Tools.Debug_DrawLine_fu(origin, raycastInformation.nearPos, Color.red);
		if (raycastInformation && raycastInformation.nearDist < distance)
		{
			return raycastInformation.nearDist;
		}
		return distance;
	}

	// Token: 0x06000434 RID: 1076 RVA: 0x0003050C File Offset: 0x0002E70C
	private Vec2 RaycastForWalls(Vec2 dir, Vec2 fp)
	{
		Fix fix = this.extraOffset.x + this.FirepointOffset.x;
		Fix fix2 = fix;
		Fix distance = fix2 + (Fix)1000L;
		Vec2 vec = fp - this.body.right * fix2;
		Tools.Debug_DrawPos_fu(vec, Color.yellow);
		Vec2 vec2 = this.body.fixtrans.Scale * this.raycastOffset;
		Vec2 vec3 = vec + dir * vec2.x + Vec2.MulByI(dir) * vec2.y;
		Vec2 vec4 = vec + dir * vec2.x + Vec2.MulByNegI(dir) * vec2.y;
		DetPhysics detPhysics = DetPhysics.Get();
		RaycastInformation raycastInformation = detPhysics.RaycastToClosestRoundedRect(this.body.position, dir, distance);
		RaycastInformation raycastInformation2 = detPhysics.RaycastToClosestRoundedRect(vec3, dir, distance);
		RaycastInformation raycastInformation3 = detPhysics.RaycastToClosestRoundedRect(vec4, dir, distance);
		Tools.Debug_DrawLine_fu(vec, raycastInformation.nearPos, Color.red);
		Tools.Debug_DrawLine_fu(vec3, raycastInformation2.nearPos, Color.green);
		Tools.Debug_DrawLine_fu(vec4, raycastInformation3.nearPos, Color.blue);
		if (raycastInformation2)
		{
			raycastInformation2.nearDist += vec2.x;
		}
		if (raycastInformation3)
		{
			raycastInformation3.nearDist += vec2.x;
		}
		if (raycastInformation)
		{
			fix2 = raycastInformation.nearDist;
		}
		if (raycastInformation2 && raycastInformation3)
		{
			fix2 = Fix.Min(Fix.Max(raycastInformation2.nearDist, raycastInformation3.nearDist), raycastInformation.nearDist);
		}
		if (fix2 < fix)
		{
			fp = vec + fix2 * this.inputVector;
		}
		return fp;
	}

	// Token: 0x06000435 RID: 1077 RVA: 0x000306F9 File Offset: 0x0002E8F9
	private void UpdateHeldPosition_old(Vec2 firepoint)
	{
		this.heldPosition = Vec2.Lerp(this.heldPosition, firepoint, this.heldPosLerpFactor01);
		this.heldItem.position = this.heldPosition;
	}

	// Token: 0x06000436 RID: 1078 RVA: 0x00030724 File Offset: 0x0002E924
	private void UpdateHeldPosition(Vec2 firepoint, bool raycastWalls = true)
	{
		Vec2 v = this.heldPosition - this.body.position;
		Fix a = Vec2.Magnitude(v);
		Vec2 v2 = Vec2.NormalizedSafe(v);
		Vec2 v3 = firepoint - this.body.position;
		Fix b = Vec2.Magnitude(v3);
		Vec2 u = Vec2.NormalizedSafe(v3);
		Fix fix = Fix.Lerp(a, b, this.heldPosLerpFactor01);
		Vec2 vec = Vec2.Slerp(v2, u, this.heldPosLerpFactor01);
		if (raycastWalls)
		{
			if (this.heldItemState == MagnetGun.HeldItemType.item)
			{
				BoplBody boplBody = this.heldItem;
				if (boplBody != null)
				{
					boplBody.gameObject.SetActive(false);
				}
				fix = this.interpolationWallRaycast(this.body.position, vec, fix);
				BoplBody boplBody2 = this.heldItem;
				if (boplBody2 != null)
				{
					boplBody2.gameObject.SetActive(true);
				}
			}
			else if (this.heldItemState != MagnetGun.HeldItemType.spell)
			{
				fix = this.interpolationWallRaycast(this.body.position, vec, fix);
			}
		}
		this.heldPosition = this.body.position + vec * fix;
	}

	// Token: 0x06000437 RID: 1079 RVA: 0x0003081A File Offset: 0x0002EA1A
	private void Update()
	{
		if (this.multiplierLastFrame > 4L && this.state == MagnetGun.MagnetState.pulling)
		{
			AudioManager.Get().PlayOrContinueLoop("drill_loop");
		}
	}

	// Token: 0x06000438 RID: 1080 RVA: 0x00030844 File Offset: 0x0002EA44
	public override void UpdateSim(Fix simDeltaTime)
	{
		Vec2 v = this.player.AimVector();
		Fix fix = Vec2.Magnitude(v);
		if (fix > Constants.DEADZONE)
		{
			this.inputVector = v / fix;
		}
		ParticleSystem.MainModule main = this.idleSpark.main;
		ParticleSystem.MinMaxGradient startColor = main.startColor;
		Color color = main.startColor.color;
		color.a = this.spriteRen.color.a;
		main.startColor = color;
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		this.timeSpentPulling += GameTime.FixedDeltaTime(this.player.Id, simDeltaTime);
		if ((this.state == MagnetGun.MagnetState.pulling || this.state == MagnetGun.MagnetState.prepulling || this.state == MagnetGun.MagnetState.locked) && this.timeSpentPulling > this.maxPullDuration)
		{
			this.enterPause();
		}
		bool flag = GameTime.IsTimeStoppedFor(this.playerInfo.playerId);
		Vec2 vec = this.CurrentFirePoint();
		if (!flag && (this.state == MagnetGun.MagnetState.pulling || this.state == MagnetGun.MagnetState.prepulling))
		{
			this.TryPullItems();
			if (this.TryPickupNearbyItems())
			{
				this.state = MagnetGun.MagnetState.locked;
				this.timeSpentPulling = Fix.Zero;
				AudioManager.Get().Play("magnetPickup");
				AudioManager.Get().Play("beamSparks1", 0.1f);
			}
		}
		vec = this.CurrentFirePoint();
		if (this.state == MagnetGun.MagnetState.locked)
		{
			this.nullItemTypeIfDropped();
			switch (this.heldItemState)
			{
			case MagnetGun.HeldItemType.nothing:
				this.enterPause();
				break;
			case MagnetGun.HeldItemType.item:
			{
				BoplBody boplBody = this.heldItem;
				if (boplBody != null)
				{
					boplBody.gameObject.SetActive(false);
				}
				vec = this.RaycastForWalls(this.inputVector, vec);
				BoplBody boplBody2 = this.heldItem;
				if (boplBody2 != null)
				{
					boplBody2.gameObject.SetActive(true);
				}
				if (Vec2.SqrMagnitude(vec - this.heldItem.position) > this.maxLockDist)
				{
					this.heldItem = null;
					this.state = MagnetGun.MagnetState.pulling;
					return;
				}
				this.UpdateHeldPosition(vec, true);
				this.heldItem.position = this.heldPosition;
				this.body.externalVelocity += this.heldItem.velocity / (Fix)10L;
				this.heldItem.velocity = Vec2.zero;
				if (this.pickedupBounceBall && !this.pickedupBounceBall.IsDestroyed)
				{
					this.pickedupBounceBall.timeSinceActivation -= GameTime.FixedDeltaTime(this.playerInfo.playerId, simDeltaTime);
				}
				else
				{
					Grenade component = this.heldItem.GetComponent<Grenade>();
					if (component)
					{
						component.selfDestructDelay += simDeltaTime * GameTime.PlayerTimeScale;
					}
				}
				this.heldItem.Hold(2L, this, true);
				Boulder boulder = this.heldBoulder;
				if (boulder != null)
				{
					boulder.Hold();
				}
				DetPhysics.Get().MoveObjectOutOfWalls(this.heldItem.GetComponent<IPhysicsCollider>());
				break;
			}
			case MagnetGun.HeldItemType.player:
				vec = this.RaycastForWalls(this.inputVector, vec);
				this.UpdateHeldPosition(vec, true);
				this.heldItemSlimeController.body.position = this.heldPosition;
				this.heldItemSlimeController.ApplyRagDoll(this.smallRagdollDuration, Vec2.zero, false, false, null);
				this.heldItemSlimeController.playerPhysics.skipNextUpdate = true;
				break;
			case MagnetGun.HeldItemType.blackhole:
			{
				vec = this.CurrentFirePoint();
				if (this.heldBlackHole.GetMass() > 0L)
				{
					this.UpdateHeldPosition(vec, false);
					this.heldBlackHole.dCircle.position = this.heldPosition;
				}
				else
				{
					this.enterPull();
				}
				BlackHole blackHole = this.heldBlackHole;
				if (blackHole != null)
				{
					blackHole.Hold(this, 3);
				}
				break;
			}
			case MagnetGun.HeldItemType.spell:
			{
				if (Vec2.SqrMagnitude(vec - this.heldItem.position) > this.maxLockDist)
				{
					this.heldItem = null;
					this.state = MagnetGun.MagnetState.pulling;
					return;
				}
				this.UpdateHeldPosition(vec, true);
				this.heldItem.position = this.heldPosition;
				this.body.externalVelocity += this.heldItem.velocity / (Fix)10L;
				this.heldItem.velocity = Vec2.zero;
				this.heldItem.Hold(2L, this, true);
				Boulder boulder2 = this.heldBoulder;
				if (boulder2 != null)
				{
					boulder2.Hold();
				}
				break;
			}
			}
		}
		if (this.state != MagnetGun.MagnetState.locked)
		{
			this.playerCol.IgnoreCollider(null, PlayerCollision.IgnoreColliderInd.magnet);
		}
		if (!flag && !this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012) && !this.hasFired)
		{
			if (this.heldItemState == MagnetGun.HeldItemType.nothing || this.state != MagnetGun.MagnetState.locked)
			{
				AudioManager.Get().Play("magnetCancel");
			}
			else
			{
				AudioManager.Get().Play("magnetShoot");
				AudioManager.Get().PlayRandomWithPrefix("beamSparks", 0f);
			}
			this.Fire(this.inputVector);
		}
		SpriteRenderer heldRenderer = null;
		if (this.state == MagnetGun.MagnetState.locked || this.state == MagnetGun.MagnetState.exiting)
		{
			switch (this.heldItemState)
			{
			case MagnetGun.HeldItemType.item:
			{
				BoplBody boplBody3 = this.heldItem;
				heldRenderer = ((boplBody3 != null) ? boplBody3.GetComponent<SpriteRenderer>() : null);
				break;
			}
			case MagnetGun.HeldItemType.player:
			{
				SlimeController slimeController = this.heldItemSlimeController;
				heldRenderer = ((slimeController != null) ? slimeController.GetComponentInChildren<SpriteRenderer>() : null);
				break;
			}
			case MagnetGun.HeldItemType.blackhole:
			{
				BlackHole blackHole2 = this.heldBlackHole;
				heldRenderer = ((blackHole2 != null) ? blackHole2.GetComponent<SpriteRenderer>() : null);
				break;
			}
			case MagnetGun.HeldItemType.spell:
				heldRenderer = null;
				break;
			}
		}
		if (flag)
		{
			return;
		}
		this.updateParticle(heldRenderer);
		if (this.state == MagnetGun.MagnetState.pulling)
		{
			Fix fix2 = this.pullStrMultiplierCurve.Evaluate(this.timeSpentPulling / this.maxPullDuration);
			if (this.multiplierLastFrame <= 3L && fix2 > 3L)
			{
				AudioManager.Get().Play("drill_start");
			}
			this.multiplierLastFrame = fix2;
			if (fix2 > 3L)
			{
				fix2 *= (Fix)2L;
			}
			this.magnetTicks -= (int)((long)Fix.Ceiling(fix2));
			this.batteryTicks += (int)((long)Fix.Ceiling(fix2));
		}
		else if (this.state == MagnetGun.MagnetState.locked)
		{
			this.batteryTicks -= 4;
		}
		else
		{
			MagnetGun.MagnetState magnetState = this.state;
		}
		this.UpdateMagnetBatteryVisual();
		Debug.DrawRay((Vector3)this.CurrentFirePoint(), ((Vector3)this.inputVector).normalized * 20f);
		if (this.physics.IsGrounded() && (Vec2.SqrMagnitude(this.body.selfImposedVelocity) > (Fix)1E-06f || this.physics.getAttachedGround() == null || !this.physics.getAttachedGround().isActiveAndEnabled))
		{
			this.physics.gravity_modifier = (Fix)0.03f;
			this.physics.UnGround(true, false);
		}
		if (!this.physics.IsGrounded())
		{
			this.physics.AddGravityFactor();
			bool flag2 = this.state == MagnetGun.MagnetState.locked && this.heldBoulder != null && !this.heldBoulder.IsDestroyed;
			if (flag2)
			{
				this.heldBoulder.hitbox.enabled = false;
			}
			bool flag3 = this.physics.VelocityBasedRaycasts(true, simDeltaTime);
			if (flag2)
			{
				this.heldBoulder.hitbox.enabled = true;
			}
			if (flag3 && this.hasFired)
			{
				AbilityExitInfo info = default(AbilityExitInfo);
				this.body.rotation = (Fix)0L;
				info.justlanded = true;
				info.groundedSpeed = this.physics.groundedSpeed;
				info.isGrounded = this.physics.IsGrounded();
				info.isFacingRight = (this.inputVector.x >= 0L);
				info.position = this.body.position;
				info.externalVelocity = this.body.externalVelocity;
				info.selfImposedVelocity = this.body.selfImposedVelocity;
				info.currentlyAttachedGround = this.physics.getAttachedGround();
				info.lastSprite = this.spriteRen.sprite;
				info.groundedLocalPosition = this.physics.LocalPlatformPos;
				info.radius = this.physics.radius;
				base.GetComponent<PlayerCollision>().IgnoreCollider(null, PlayerCollision.IgnoreColliderInd.magnet);
				this.ability.ExitAbility(info);
			}
		}
		if (this.physics.IsGrounded())
		{
			this.physics.Move(Vec2.zero, simDeltaTime, true);
		}
		if (!this.hasFired)
		{
			Vec2 up = new Vec2(-this.inputVector.y, this.inputVector.x);
			this.body.up = up;
			if (Vec2.Magnitude(this.body.selfImposedVelocity) > this.maxSlowMoSpeed)
			{
				this.body.selfImposedVelocity = Vec2.Normalized(this.body.selfImposedVelocity) * this.maxSlowMoSpeed;
			}
		}
		else
		{
			Vec2 selfImposedVelocity = this.body.selfImposedVelocity;
			Fix inputHorz = this.player.HorizontalAxis();
			this.physics.AirealMovement(inputHorz, simDeltaTime);
			Vec2 selfImposedVelocity2 = this.body.selfImposedVelocity;
			this.body.selfImposedVelocity = Vec2.Lerp(selfImposedVelocity, selfImposedVelocity2, this.airealControlBlend);
		}
		if (Vec2.Magnitude(this.body.selfImposedVelocity) > this.physics.Speed)
		{
			this.body.selfImposedVelocity = Vec2.Normalized(this.body.selfImposedVelocity) * this.physics.Speed;
		}
		if (this.physics.IsGrounded())
		{
			this.physics.DropPlatformTest();
		}
	}

	// Token: 0x04000499 RID: 1177
	public static List<MagnetGun.ParryHitbox> parryHitboxes = new List<MagnetGun.ParryHitbox>();

	// Token: 0x0400049A RID: 1178
	public Fix parryPushStr;

	// Token: 0x0400049B RID: 1179
	private MagnetGun.MagnetState state;

	// Token: 0x0400049C RID: 1180
	public AnimationCurveFixed pullStrMultiplierCurve;

	// Token: 0x0400049D RID: 1181
	public Fix airealControlBlend = (Fix)0.5f;

	// Token: 0x0400049E RID: 1182
	public AnimationData animData;

	// Token: 0x0400049F RID: 1183
	public Vec2 FirepointOffset;

	// Token: 0x040004A0 RID: 1184
	public Fix KnockBack = (Fix)0.2;

	// Token: 0x040004A1 RID: 1185
	public HeldMagnetParticle heldParticlePrefab;

	// Token: 0x040004A2 RID: 1186
	private Vec2 inputVector = new Vec2((Fix)0L, (Fix)1L);

	// Token: 0x040004A3 RID: 1187
	private PlayerInfo playerInfo;

	// Token: 0x040004A4 RID: 1188
	private Player player;

	// Token: 0x040004A5 RID: 1189
	private bool hasFired;

	// Token: 0x040004A6 RID: 1190
	private SpriteAnimator animator;

	// Token: 0x040004A7 RID: 1191
	private SpriteRenderer spriteRen;

	// Token: 0x040004A8 RID: 1192
	private PlayerBody body;

	// Token: 0x040004A9 RID: 1193
	private Ability ability;

	// Token: 0x040004AA RID: 1194
	private PlayerPhysics physics;

	// Token: 0x040004AB RID: 1195
	[NonSerialized]
	public DPhysicsBox hurtbox;

	// Token: 0x040004AC RID: 1196
	private PlayerCollision playerCol;

	// Token: 0x040004AD RID: 1197
	private HeldMagnetParticle heldParticle;

	// Token: 0x040004AE RID: 1198
	private ParticleSystem particle_heldObject;

	// Token: 0x040004AF RID: 1199
	private ParticleSystem particle_heldObject_child;

	// Token: 0x040004B0 RID: 1200
	private float heldParticleShapeSize;

	// Token: 0x040004B1 RID: 1201
	private SpriteRenderer batteryRen;

	// Token: 0x040004B2 RID: 1202
	private SpriteRenderer magnetRen;

	// Token: 0x040004B3 RID: 1203
	private SpriteRenderer magnetTOPRen;

	// Token: 0x040004B4 RID: 1204
	private Vec2 extraOffset;

	// Token: 0x040004B5 RID: 1205
	public Vec2 playerRockExtraOffset;

	// Token: 0x040004B6 RID: 1206
	public Vec2 boulderExtraOffset;

	// Token: 0x040004B7 RID: 1207
	private Vec2 heldPosition;

	// Token: 0x040004B8 RID: 1208
	public Fix heldPosLerpFactor01;

	// Token: 0x040004B9 RID: 1209
	public Fix FireForceMines;

	// Token: 0x040004BA RID: 1210
	public Fix FireForce;

	// Token: 0x040004BB RID: 1211
	public Fix FireRagdollForce;

	// Token: 0x040004BC RID: 1212
	public Fix FireBlackHoleForce;

	// Token: 0x040004BD RID: 1213
	public Fix FireRockForce;

	// Token: 0x040004BE RID: 1214
	public Fix FireMissileForce;

	// Token: 0x040004BF RID: 1215
	public Fix FireBoulderForce;

	// Token: 0x040004C0 RID: 1216
	public Fix ropedForceMul;

	// Token: 0x040004C1 RID: 1217
	public Fix maxSlowMoSpeed = (Fix)9f;

	// Token: 0x040004C2 RID: 1218
	public LayerMask onlyPull;

	// Token: 0x040004C3 RID: 1219
	public LayerMask onlyPickup;

	// Token: 0x040004C4 RID: 1220
	public Fix pickupRadius;

	// Token: 0x040004C5 RID: 1221
	public Fix maxLockDist;

	// Token: 0x040004C6 RID: 1222
	private static PhysicsParent[] hitBuffer = new PhysicsParent[100];

	// Token: 0x040004C7 RID: 1223
	public Fix closePullStrMul;

	// Token: 0x040004C8 RID: 1224
	public Fix FastPullSqrRadius;

	// Token: 0x040004C9 RID: 1225
	public Fix pullWidth;

	// Token: 0x040004CA RID: 1226
	public Fix pullStr;

	// Token: 0x040004CB RID: 1227
	public Fix playerPullStr;

	// Token: 0x040004CC RID: 1228
	public Fix projectilePullStr;

	// Token: 0x040004CD RID: 1229
	public Fix wallPullStr;

	// Token: 0x040004CE RID: 1230
	public Fix blackHolePullStr;

	// Token: 0x040004CF RID: 1231
	public Fix MachoSlimePullStr;

	// Token: 0x040004D0 RID: 1232
	public Fix playerMass;

	// Token: 0x040004D1 RID: 1233
	public Fix angVelOnLockedItem;

	// Token: 0x040004D2 RID: 1234
	private int batteryTicks;

	// Token: 0x040004D3 RID: 1235
	private int magnetTicks;

	// Token: 0x040004D4 RID: 1236
	private ParticleSystem idleSpark;

	// Token: 0x040004D5 RID: 1237
	private BounceBall pickedupBounceBall;

	// Token: 0x040004D6 RID: 1238
	private BoplBody heldItem;

	// Token: 0x040004D7 RID: 1239
	private SlimeController heldItemSlimeController;

	// Token: 0x040004D8 RID: 1240
	private MagnetGun.HeldItemType heldItemState;

	// Token: 0x040004D9 RID: 1241
	private BlackHole heldBlackHole;

	// Token: 0x040004DA RID: 1242
	private Boulder heldBoulder;

	// Token: 0x040004DB RID: 1243
	public Fix smallRagdollDuration;

	// Token: 0x040004DC RID: 1244
	public Fix fireRagdollDuration;

	// Token: 0x040004DD RID: 1245
	public LayerMask wallmask;

	// Token: 0x040004DE RID: 1246
	public Vec2 raycastOffset;

	// Token: 0x040004DF RID: 1247
	public Fix maxPullDuration;

	// Token: 0x040004E0 RID: 1248
	private Fix timeSpentPulling;

	// Token: 0x040004E1 RID: 1249
	private Fix multiplierLastFrame;

	// Token: 0x0200018B RID: 395
	public struct ParryHitbox
	{
		// Token: 0x04000FDA RID: 4058
		public Circle circle;

		// Token: 0x04000FDB RID: 4059
		public MagnetGun magnetGunRef;
	}

	// Token: 0x0200018C RID: 396
	public enum HeldItemType
	{
		// Token: 0x04000FDD RID: 4061
		nothing,
		// Token: 0x04000FDE RID: 4062
		item,
		// Token: 0x04000FDF RID: 4063
		player,
		// Token: 0x04000FE0 RID: 4064
		blackhole,
		// Token: 0x04000FE1 RID: 4065
		spell
	}

	// Token: 0x0200018D RID: 397
	public enum MagnetState
	{
		// Token: 0x04000FE3 RID: 4067
		entering,
		// Token: 0x04000FE4 RID: 4068
		prepulling,
		// Token: 0x04000FE5 RID: 4069
		pulling,
		// Token: 0x04000FE6 RID: 4070
		locked,
		// Token: 0x04000FE7 RID: 4071
		paused,
		// Token: 0x04000FE8 RID: 4072
		exiting
	}
}
