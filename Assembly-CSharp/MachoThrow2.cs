using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000020 RID: 32
public class MachoThrow2 : MonoUpdatable, IAbilityComponent
{
	// Token: 0x060000DB RID: 219 RVA: 0x000099F0 File Offset: 0x00007BF0
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.hurtbox = base.GetComponent<DPhysicsBox>();
		this.shakeyCam = Camera.main.transform.parent.gameObject.GetComponent<ShakableCamera>();
		this.playerCol = base.GetComponent<PlayerCollision>();
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00009A76 File Offset: 0x00007C76
	public override void Init()
	{
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00009A78 File Offset: 0x00007C78
	private void UpdateDirection(Vec2 direction)
	{
		StickyRoundedRectangle attachedGround = this.physics.getAttachedGround();
		if (attachedGround == null)
		{
			return;
		}
		Vec2 v = attachedGround.forwardsDirection(this.body);
		Vector3 localScale = base.transform.localScale;
		Fix x = Vec2.Dot(v, direction);
		if (x > 0L)
		{
			this.facingRight = true;
			localScale.x = Mathf.Abs(localScale.x);
			base.transform.localScale = localScale;
			return;
		}
		if (x < 0L)
		{
			this.facingRight = false;
			localScale.x = -Mathf.Abs(localScale.x);
			base.transform.localScale = localScale;
		}
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00009B1C File Offset: 0x00007D1C
	public override void LateUpdateSim(Fix SimDeltaTime)
	{
		int numberOfPassedSprites = this.animator.getNumberOfPassedSprites();
		if (this.state == MachoThrow2.ThrowState.pickup && numberOfPassedSprites < this.dummyPositions.Length)
		{
			this.currentDummyPos = this.dummyPositions[numberOfPassedSprites];
		}
		else if (this.state == MachoThrow2.ThrowState.throwAnticipation && numberOfPassedSprites < this.dummyPositionsPrepareThrow.Length)
		{
			this.currentDummyPos = this.dummyPositionsPrepareThrow[numberOfPassedSprites];
		}
		else
		{
			this.currentDummyPos = this.dummyPositions[this.dummyPositions.Length - 1];
		}
		if (this.heldBoulder != null && this.heldBoulder.HasBeenDropped())
		{
			this.heldBoulder = null;
		}
		this.UpdateHeldBoulder();
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00009BC8 File Offset: 0x00007DC8
	private void Update()
	{
		if (this.body == null || this.body.IsDestroyed)
		{
			return;
		}
		Vec2 vec = this.currentDummyPos * this.body.fixtrans.Scale;
		vec.x = (this.facingRight ? vec.x : (-vec.x));
		this.boulderDummy.transform.position = base.transform.position + (Vector3)Vec2.ComplexMul(this.body.right, vec);
		if (Mathf.Abs(this.boulderDummy.transform.lossyScale.x) < (float)this.boulderPrefab.hitbox.MinScale)
		{
			float num = Mathf.Abs((float)this.boulderPrefab.hitbox.MinScale / base.transform.localScale.x);
			this.boulderDummy.transform.localScale = new Vector3(base.transform.localScale.x * num, num, 1f);
		}
		Vector3 localScale = this.boulderDummy.transform.localScale;
		localScale.x = Mathf.Sign(base.transform.localScale.x) * Mathf.Abs(localScale.x);
		this.boulderDummy.transform.localScale = localScale;
		if (this.smokeEffect != null)
		{
			this.smokeEffect.transform.position = base.transform.position - (float)this.physics.radius * base.transform.up;
		}
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00009D8C File Offset: 0x00007F8C
	private void UpdateHeldBoulder()
	{
		if (this.heldBoulder != null && !this.heldBoulder.IsDestroyed)
		{
			this.heldBoulder.hitbox.position = this.heldPos();
			this.heldBoulder.hitbox.rotation = this.body.rotation;
			Vec2 velocity = this.heldBoulder.hitbox.velocity;
			this.heldBoulder.hitbox.velocity = Vec2.zero;
			this.heldBoulder.hitbox.angularVelocity = Fix.Zero;
			this.physics.AddForce(velocity * this.forceFromBoulder / this.physics.inverseMass01);
		}
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00009E50 File Offset: 0x00008050
	public override void UpdateSim(Fix SimDeltaTime)
	{
		Vec2 inputVector = Vec2.zero;
		Vec2 vec = this.player.InputVector();
		Fix fix = this.physics.InputGroundAlignment(vec);
		bool flag = fix > 0L;
		bool flag2 = Fix.Abs(fix) >= Constants.GROUNDALIGNMENTDEADZONE;
		this.player.CustomAimAbilityPosition = this.heldPos();
		if (!this.HasReleasedFirstAbilityButtonClick && !this.player.AbilityButtonIsDown(this.abilityButtonIndex))
		{
			this.HasReleasedFirstAbilityButtonClick = true;
		}
		if (this.heldBoulder != null && this.heldBoulder.HasBeenDropped())
		{
			this.heldBoulder = null;
		}
		this.UpdateHeldBoulder();
		if (this.heldBoulder != null)
		{
			this.heldBoulder.Hold();
			if (!this.heldBoulder.isActiveAndEnabled && !this.heldBoulder.IsDestroyed)
			{
				this.heldBoulder.Drop();
				this.heldBoulder = null;
			}
			else if (this.heldBoulder.body.magnetGunHolder != null && !this.heldBoulder.IsDestroyed)
			{
				this.heldBoulder.Drop();
				this.heldBoulder = null;
			}
		}
		if (this.state == MachoThrow2.ThrowState.idle || this.state == MachoThrow2.ThrowState.turn || this.state == MachoThrow2.ThrowState.walk)
		{
			if (this.HasReleasedFirstAbilityButtonClick)
			{
				this.state = MachoThrow2.ThrowState.throwAnticipation;
				this.animator.beginAnimThenDoAction(this.animData.GetAnimation("beginThrow"), delegate
				{
					this.UpdateDirection(this.player.AimVector());
					this.Fire(false);
					this.state = MachoThrow2.ThrowState.exit;
					this.animator.beginAnimThenDoAction(this.animData.GetAnimation("exit"), delegate
					{
						this.ExitAbility(default(AbilityExitInfo));
					});
				});
			}
		}
		else if (this.state == MachoThrow2.ThrowState.pickup && this.HasReleasedFirstAbilityButtonClick)
		{
			this.UpdateDirection(this.player.AimVector());
			this.Fire(true);
			this.state = MachoThrow2.ThrowState.exit;
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("exit"), delegate
			{
				this.ExitAbility(default(AbilityExitInfo));
			});
		}
		switch (this.state)
		{
		case MachoThrow2.ThrowState.enter:
		{
			int numberOfPassedSprites = this.animator.getNumberOfPassedSprites();
			if (this.isGrabbingDirt && numberOfPassedSprites > this.framesUntilPlatformShrinks)
			{
				this.shrinkPlatform(SimDeltaTime);
			}
			break;
		}
		case MachoThrow2.ThrowState.idle:
			if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.BuildATowerOfMachoSlime) && this.physics.IsGrounded())
			{
				StickyRoundedRectangle attachedGround = this.physics.getAttachedGround();
				if (attachedGround != null && !attachedGround.IsDestroyed && attachedGround.CompareTag("boulder"))
				{
					Boulder component = attachedGround.GetComponent<Boulder>();
					if (component != null && !component.IsDestroyed && !component.HasBeenDropped())
					{
						AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.BuildATowerOfMachoSlime);
					}
				}
			}
			if (Fix.Abs(fix) >= Constants.DEADZONE)
			{
				this.state = MachoThrow2.ThrowState.walk;
				this.animator.beginAnimThenPlayAnim(this.animData.GetAnimation("idleToWalk"), this.animData.GetAnimation("walk"));
			}
			break;
		case MachoThrow2.ThrowState.walk:
			if (!flag2)
			{
				this.state = MachoThrow2.ThrowState.idle;
				this.animator.beginAnim(this.animData.GetAnimation("idle"), null);
			}
			else if ((flag && !this.facingRight) || (!flag && this.facingRight))
			{
				this.facingRight = !this.facingRight;
				this.state = MachoThrow2.ThrowState.turn;
				this.animator.beginAnimThenDoAction(this.animData.GetAnimation("turn"), delegate
				{
					Vector3 localScale2 = base.transform.localScale;
					localScale2.x *= -1f;
					base.transform.localScale = localScale2;
					this.state = MachoThrow2.ThrowState.walk;
					this.animator.beginAnim(this.animData.GetAnimation("walk"), null);
				});
			}
			inputVector = vec;
			break;
		case MachoThrow2.ThrowState.turn:
			if (!flag2)
			{
				this.state = MachoThrow2.ThrowState.idle;
				Vector3 localScale = base.transform.localScale;
				localScale.x *= -1f;
				base.transform.localScale = localScale;
				this.animator.beginAnim(this.animData.GetAnimation("idle"), null);
			}
			inputVector = vec;
			break;
		case MachoThrow2.ThrowState.exit:
			if (this.animator.getNumberOfPassedSprites() > this.framesBeforeYouCanMoveAfterThrowing)
			{
				inputVector = vec;
			}
			if (this.animator.getNumberOfPassedSprites() > this.framesBeforeYouCanJumpAfterThrowing && this.player.jumpButton_PressedThisFrame())
			{
				this.physics.Jump();
				this.ExitAbility(new AbilityExitInfo
				{
					isGrounded = false
				});
				return;
			}
			break;
		}
		Fix roundedness = Fix.One;
		if (this.physics.getAttachedGround() != null && !this.physics.getAttachedGround().IsDestroyed && this.physics.getAttachedGround().inCorner(this.body.position))
		{
			roundedness = Fix.Min(this.physics.getAttachedGround().rr.radius * this.playerRadiusHack, (Fix)10L) / (Fix)10L;
		}
		this.heldPos();
		if (!this.heldBoulder || this.heldBoulder.IsDestroyed)
		{
			(Fix)0.1;
		}
		else
		{
			Fix radius = this.heldBoulder.hitbox.radius;
		}
		this.physics.MachoMove(inputVector, SimDeltaTime, roundedness);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x0000A344 File Offset: 0x00008544
	public void OnEnterAbility()
	{
		this.pickedUpRope = false;
		this.pickedupAttachable = null;
		this.heldBoulder = null;
		this.boulderDummy.gameObject.SetActive(false);
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.abilityButtonIndex = this.playerInfo.AbilityButtonUsedIndex012;
		this.HasReleasedFirstAbilityButtonClick = false;
		this.spriteRen.material = this.playerInfo.playerMaterial;
		Vec2 selfImposedVelocity = this.playerInfo.selfImposedVelocity;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hurtbox.UpdatePhysicsPositions();
		this.body.selfImposedVelocity = selfImposedVelocity;
		this.state = MachoThrow2.ThrowState.enter;
		this.player.InMachoThrow = true;
		this.slimeTrail.material = this.player.Color;
		this.boulderDummy.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite = null;
		this.boulderDummy.transform.GetChild(0).localScale = Vector3.one;
		StickyRoundedRectangle attachedGround = this.physics.getAttachedGround();
		if (attachedGround != null)
		{
			this.boulderType = attachedGround.platformType;
			this.createdPlatfromColor = attachedGround.GetComponent<SpriteRenderer>().color;
			this.boulderDummy.sprite = this.boulders.sprites[(int)this.boulderType].sprite;
			this.boulderDummy.color = this.createdPlatfromColor;
		}
		this.isGrabbingDirt = false;
		StickyRoundedRectangle ground = this.physics.getAttachedGround();
		if (ground && !ground.IsDestroyed && ground.CompareTag("boulder"))
		{
			ground.rr.angularVelocity *= this.angVelMultiplierOnGround01;
		}
		Action <>9__2;
		Action <>9__1;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("enter"), delegate
		{
			GameObject gameObject = FixTransform.InstantiateFixed(this.smokeEffectPrefab.gameObject, this.body.position - this.body.up * this.physics.radius, this.body.rotation);
			this.smokeEffect = gameObject.GetComponent<SpriteRenderer>();
			this.smokeEffect.transform.localScale = this.transform.localScale;
			AudioManager.Get().Play("pickupBoulder");
			if (this.boulderType == PlatformType.slime)
			{
				this.smokeEffect.color = this.createdPlatfromColor;
			}
			else
			{
				this.smokeEffect.color = this.boulderSmokeColors[(int)this.boulderType];
			}
			if (ground != null && !ground.IsDestroyed)
			{
				this.pickUpNearbyAttachables(ground);
			}
			this.isGrabbingDirt = true;
			SpriteAnimator spriteAnimator = this.animator;
			SpriteFrame[] animation = this.animData.GetAnimation("grab");
			Action action;
			if ((action = <>9__1) == null)
			{
				action = (<>9__1 = delegate()
				{
					this.isGrabbingDirt = false;
					this.state = MachoThrow2.ThrowState.pickup;
					this.boulderDummy.gameObject.SetActive(true);
					SpriteAnimator spriteAnimator2 = this.animator;
					SpriteFrame[] animation2 = this.animData.GetAnimation("pickup");
					Action action2;
					if ((action2 = <>9__2) == null)
					{
						action2 = (<>9__2 = delegate()
						{
							this.state = MachoThrow2.ThrowState.idle;
							this.SpawnBoulder();
							this.boulderDummy.gameObject.SetActive(false);
							this.animator.beginAnimation(this.animData.GetAnimation("idle"));
						});
					}
					spriteAnimator2.beginAnimThenDoAction(animation2, action2);
				});
			}
			spriteAnimator.beginAnimThenDoAction(animation, action);
		});
		this.facingRight = this.playerInfo.isFacingRight;
		float num = (float)(this.facingRight ? 1 : -1);
		base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * num, base.transform.localScale.y, base.transform.localScale.z);
		this.UpdateDirection(this.player.AimVector());
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x0000A5E0 File Offset: 0x000087E0
	private void pickUpNearbyAttachables(StickyRoundedRectangle srr)
	{
		srr.UpdateBounds();
		Fix y = srr.Circumference();
		GameObject gameObject = null;
		Fix y2 = Fix.MaxValue;
		for (int i = 0; i < srr.transform.childCount; i++)
		{
			GameObject gameObject2 = srr.transform.GetChild(i).gameObject;
			if (gameObject2.layer == LayerMask.NameToLayer("LethalTerrain") || gameObject2.layer == LayerMask.NameToLayer("NonLethalTerrain"))
			{
				Fix fix = Fix.Abs(gameObject2.GetComponent<IPlatformAttachable>().LocalPlatformPosition - this.physics.LocalPlatformPos);
				fix = Fix.Min(fix, Fix.One - fix);
				if (fix * y < this.maxDistToPickupAttachable && fix < y2)
				{
					y2 = fix;
					gameObject = gameObject2;
				}
			}
		}
		int num = LayerMask.NameToLayer("Rope");
		this.pickedUpRope = false;
		for (int j = 0; j < Updater.updatables.Count; j++)
		{
			if (Updater.updatables[j].gameObject.layer == num)
			{
				RopeAttachment component = Updater.updatables[j].GetComponent<RopeAttachment>();
				if (component != null && component.IsPlatformAttachment())
				{
					StickyRoundedRectangle platformParent = component.GetPlatformParent();
					StickyRoundedRectangle attachedGround = this.physics.getAttachedGround();
					if (attachedGround != null && !attachedGround.IsDestroyed && platformParent != null && !platformParent.IsDestroyed && platformParent.HierarchyNumber == attachedGround.HierarchyNumber)
					{
						Fix fix2 = Fix.Abs(component.LocalPlatformPosition - this.physics.LocalPlatformPos);
						fix2 = Fix.Min(fix2, Fix.One - fix2);
						if (fix2 * y < this.maxDistToPickupAttachable && fix2 < y2)
						{
							y2 = fix2;
							gameObject = component.gameObject;
							this.pickedUpRope = true;
						}
					}
				}
			}
		}
		if (this.pickedUpRope)
		{
			this.pickedupAttachable = gameObject;
			return;
		}
		if (gameObject != null)
		{
			this.pickedupAttachable = gameObject;
			SimpleSparkNode component2 = gameObject.GetComponent<SimpleSparkNode>();
			SpikeAttack component3 = gameObject.GetComponent<SpikeAttack>();
			RocketEngine component4 = gameObject.GetComponent<RocketEngine>();
			this.pickedupAttachable.transform.parent = null;
			this.pickedupAttachable.SetActive(false);
			this.pickedupAttachable.GetComponent<FixTransform>().startScale = Vector3.one;
			if (component2)
			{
				int instanceId = gameObject.GetComponent<DPhysicsCircle>().GetPhysicsParent().instanceId;
				CompositeBody compositeParent = DetPhysics.Get().circles.physicsBodies[DetPhysics.Get().circles.ColliderIndex(instanceId)].compositeParent;
				DetPhysics.Get().RemoveCircleFromComposite(instanceId, compositeParent);
			}
			else if (component3)
			{
				int instanceId2 = gameObject.GetComponent<DPhysicsBox>().GetPhysicsParent().instanceId;
				CompositeBody compositeParent2 = DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(instanceId2)].compositeParent;
				DetPhysics.Get().RemoveBoxFromComposite(instanceId2, compositeParent2);
			}
			else if (component4)
			{
				int instanceId3 = gameObject.GetComponent<DPhysicsBox>().GetPhysicsParent().instanceId;
				CompositeBody compositeParent3 = DetPhysics.Get().boxes.physicsBodies[DetPhysics.Get().boxes.ColliderIndex(instanceId3)].compositeParent;
				DetPhysics.Get().RemoveBoxFromComposite(instanceId3, compositeParent3);
			}
			Transform child = this.boulderDummy.transform.GetChild(0);
			child.GetComponent<SpriteRenderer>().sprite = this.pickedupAttachable.GetComponent<SpriteRenderer>().sprite;
			child.localScale = (float)this.pickedupAttachable.GetComponent<FixTransform>().Scale / base.transform.localScale.y * Vector3.one;
			if (component2)
			{
				child.transform.rotation = base.transform.rotation;
				child.localPosition = new Vector3(0f, 2.5f + (float)this.pickedupAttachable.GetComponent<IPlatformAttachable>().SurfaceOffset / base.transform.localScale.y, 1f);
				return;
			}
			if (component3)
			{
				child.transform.rotation = Quaternion.Euler(0f, 0f, 180f) * base.transform.rotation;
				child.localPosition = new Vector3(0f, 1.05f + (float)this.pickedupAttachable.GetComponent<IPlatformAttachable>().SurfaceOffset / base.transform.localScale.y, 1f);
				return;
			}
			if (component4)
			{
				if (this.facingRight)
				{
					child.transform.rotation = Quaternion.Euler(0f, 0f, 90f) * base.transform.rotation;
				}
				else
				{
					child.transform.rotation = Quaternion.Euler(0f, 0f, 270f) * base.transform.rotation;
				}
				child.localPosition = new Vector3(-2.5f - (float)this.pickedupAttachable.GetComponent<IPlatformAttachable>().SurfaceOffset / base.transform.localScale.y, 0f, 1f);
			}
		}
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x0000AB57 File Offset: 0x00008D57
	private void DoThrow()
	{
		this.UpdateDirection(this.player.AimVector());
		this.Fire(false);
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x0000AB74 File Offset: 0x00008D74
	private void shrinkPlatform(Fix deltaTime)
	{
		StickyRoundedRectangle attachedGround = this.physics.getAttachedGround();
		if (attachedGround != null && !attachedGround.IsDestroyed)
		{
			Fix y = attachedGround.rr.PlatformArea();
			attachedGround.rr.Scale -= attachedGround.rr.Scale * deltaTime * this.scaleReductionOnGroundPlatform / y;
			if (attachedGround.rr.Scale <= attachedGround.rr.MinScale)
			{
				Updater.DestroyFix(attachedGround.gameObject);
			}
		}
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x0000AC0C File Offset: 0x00008E0C
	private void attachPickupedAttachableToBoulder(StickyRoundedRectangle boulderSrr)
	{
		if (this.pickedupAttachable == null)
		{
			return;
		}
		SimpleSparkNode component = this.pickedupAttachable.GetComponent<SimpleSparkNode>();
		SpikeAttack component2 = this.pickedupAttachable.GetComponent<SpikeAttack>();
		RocketEngine component3 = this.pickedupAttachable.GetComponent<RocketEngine>();
		RopeAttachment component4 = this.pickedupAttachable.GetComponent<RopeAttachment>();
		this.pickedupAttachable.gameObject.SetActive(true);
		if (component4)
		{
			Vec2 pos = component4.GetComponent<FixTransform>().position - this.body.up * (Fix)100L;
			Vec2 position = component4.GetFixTrans().position;
			boulderSrr.UpdateBounds();
			component4.AttachToPlatform(pos, boulderSrr, component4.GetInitializedRopeBody(), component4.topAttachment);
			component4.LocalPlatformPosition = Fix.One / (Fix)2L;
			component4.RepositionOnParent();
			Vec2 position2 = component4.GetFixTrans().position;
			RopeBody initializedRopeBody = component4.GetInitializedRopeBody();
			Vec2 u = position2 - position;
			int segmentCount = initializedRopeBody.segmentCount;
			for (int i = 0; i < initializedRopeBody.segmentCount / 2; i++)
			{
				initializedRopeBody.segment[i] += u;
			}
			for (int j = 0; j < initializedRopeBody.segmentCount; j++)
			{
				initializedRopeBody.segmentPrev[j] = initializedRopeBody.segment[j];
			}
			DetPhysics.Get().SimulateRope(initializedRopeBody, null);
			return;
		}
		if (component)
		{
			component.transform.parent = boulderSrr.transform;
			FixTransform component5 = component.GetComponent<FixTransform>();
			Fix scale = component5.Scale;
			component5.rotation = Fix.Zero;
			int num = DetPhysics.Get().circles.ColliderIndex(component.gameObject.GetInstanceID());
			DetPhysics.Get().circles.physicsBodies[num].orientation = Fix.Zero;
			component.Initialize(component.GetPlayerId(), component.childNode, component.SurfaceOffset / scale, Fix.Zero, boulderSrr, scale, true);
			return;
		}
		if (component2)
		{
			component2.transform.parent = boulderSrr.transform;
			FixTransform component6 = component2.GetComponent<FixTransform>();
			Fix scale2 = component6.Scale;
			component6.rotation = boulderSrr.GetGroundBody().rotation + Fix.Pi;
			component2.Initialize(component6.position - component6.up * (Fix)1000L, component2.SurfaceOffset / scale2, boulderSrr, scale2, true, true);
			return;
		}
		if (component3)
		{
			component3.transform.parent = boulderSrr.transform;
			FixTransform component7 = component3.GetComponent<FixTransform>();
			Fix scale3 = component7.Scale;
			component7.rotation = boulderSrr.GetGroundBody().rotation + Fix.PiOver2 + (this.facingRight ? Fix.Zero : Fix.Pi);
			int num2 = DetPhysics.Get().boxes.ColliderIndex(component3.gameObject.GetInstanceID());
			DetPhysics.Get().boxes.physicsBodies[num2].orientation = component7.rotation;
			component3.RocketEngineInit(boulderSrr, component3.SurfaceOffset / scale3, component7.position + component7.up * (Fix)1000L, scale3, component3.ownerId, true, true);
		}
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x0000AF7C File Offset: 0x0000917C
	private void SpawnBoulder()
	{
		Vec2 pos = this.heldPos();
		this.heldBoulder = FixTransform.InstantiateFixed<Boulder>(this.boulderPrefab, pos);
		this.heldBoulder.hitbox.position = this.heldPos();
		StickyRoundedRectangle component = this.heldBoulder.GetComponent<StickyRoundedRectangle>();
		component.platformType = this.boulderType;
		SpriteRenderer component2 = this.heldBoulder.GetComponent<SpriteRenderer>();
		component2.sprite = this.boulderDummy.sprite;
		component2.color = this.boulderDummy.color;
		this.heldBoulder.hitbox.Scale = this.body.fixtrans.Scale;
		this.ringBuffer.Add(this.heldBoulder);
		this.heldBoulder.hitbox.ManualInit();
		this.attachPickupedAttachableToBoulder(component);
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x0000B044 File Offset: 0x00009244
	private void Fire(bool quickThrow)
	{
		Boulder boulder;
		DPhysicsRoundedRect dphysicsRoundedRect;
		if (quickThrow)
		{
			Vec2 pos = quickThrow ? this.quickThrowFirePos() : this.firePos();
			boulder = FixTransform.InstantiateFixed<Boulder>(this.boulderPrefab, pos);
			dphysicsRoundedRect = boulder.hitbox;
			dphysicsRoundedRect.Scale = this.body.fixtrans.Scale;
			this.ringBuffer.Add(boulder);
			dphysicsRoundedRect.ManualInit();
			dphysicsRoundedRect.Scale = this.body.fixtrans.Scale;
			StickyRoundedRectangle component = dphysicsRoundedRect.GetComponent<StickyRoundedRectangle>();
			component.platformType = this.boulderType;
			SpriteRenderer component2 = dphysicsRoundedRect.GetComponent<SpriteRenderer>();
			component2.sprite = this.boulderDummy.sprite;
			component2.color = this.boulderDummy.color;
			this.attachPickupedAttachableToBoulder(component);
		}
		else
		{
			boulder = this.heldBoulder;
			Boulder boulder2 = this.heldBoulder;
			dphysicsRoundedRect = ((boulder2 != null) ? boulder2.hitbox : null);
		}
		if (boulder == null || !boulder.isActiveAndEnabled)
		{
			return;
		}
		boulder.Drop();
		AudioManager.Get().Play("throwBoulder");
		Vec2 v = quickThrow ? Vec2.right : Vec2.NormalizedSafe(this.minThrowVector);
		Vec2 vec = this.player.AimVector();
		if (vec == Vec2.zero)
		{
			vec = this.body.right * (this.facingRight ? Fix.One : (-Fix.One));
		}
		if (Vec2.Dot(this.body.up, vec) < Vec2.Dot(v, Vec2.up))
		{
			if (Vec2.Dot(this.body.right, vec) < Fix.Zero)
			{
				v.x *= -Fix.One;
				vec = Vec2.ComplexMul(v, this.body.right);
			}
			else
			{
				vec = Vec2.ComplexMul(v, this.body.right);
			}
		}
		Fix s = quickThrow ? (this.quickThrowStr + (Fix)((long)this.animator.getNumberOfPassedSprites()) * this.quickThrowChargeScaling) : this.throwSpeed;
		Fix s2 = (this.hurtbox.Scale + (this.proportionOfExtraStrFromScale - Fix.One)) / this.proportionOfExtraStrFromScale;
		dphysicsRoundedRect.velocity = vec * s * s2 * dphysicsRoundedRect.inverseMass;
		dphysicsRoundedRect.angularVelocity = (this.facingRight ? (-this.rotationVelOnThrow) : this.rotationVelOnThrow);
		this.boulderDummy.gameObject.SetActive(false);
		this.heldBoulder = null;
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x0000B2E0 File Offset: 0x000094E0
	private void OnDrawGizmos()
	{
		Vec2 v = Vec2.NormalizedSafe(this.minThrowVector);
		if (this.player != null)
		{
			Vec2 vec = this.player.AimVector();
			if (Vec2.Dot(this.body.up, vec) < Vec2.Dot(v, Vec2.up))
			{
				if (Vec2.Dot(this.body.right, vec) < Fix.Zero)
				{
					v.x *= -Fix.One;
					vec = Vec2.ComplexMul(v, this.body.right);
				}
				else
				{
					vec = Vec2.ComplexMul(v, this.body.right);
				}
			}
			Debug.DrawLine((Vector3)this.heldPos(), (Vector3)this.heldPos() + (Vector3)vec * 10f);
		}
		for (int i = 0; i < this.dummyPositionsPrepareThrow.Length; i++)
		{
			Gizmos.DrawWireSphere(base.transform.position + (Vector3)this.dummyPositionsPrepareThrow[i], 1.5f);
		}
	}

	// Token: 0x060000EA RID: 234 RVA: 0x0000B408 File Offset: 0x00009608
	private Vec2 firePos()
	{
		Vec2 vec = this.projectileSpawnPos * this.body.fixtrans.Scale;
		vec.x = (this.facingRight ? vec.x : (-vec.x));
		return this.body.position + Vec2.ComplexMul(this.body.right, vec);
	}

	// Token: 0x060000EB RID: 235 RVA: 0x0000B474 File Offset: 0x00009674
	private Vec2 quickThrowFirePos()
	{
		int numberOfPassedSprites = this.animator.getNumberOfPassedSprites();
		Vec2 vec = this.projectileSpawnPos_low * this.body.fixtrans.Scale;
		if (numberOfPassedSprites > this.spritesBeforeWeSwapToDummyPosition)
		{
			vec = this.currentDummyPos;
		}
		vec.x = (this.facingRight ? vec.x : (-vec.x));
		return this.body.position + Vec2.ComplexMul(this.body.right, vec);
	}

	// Token: 0x060000EC RID: 236 RVA: 0x0000B4FC File Offset: 0x000096FC
	private Vec2 heldPos()
	{
		Vec2 vec = this.currentDummyPos * this.body.fixtrans.Scale;
		vec.x = (this.facingRight ? vec.x : (-vec.x));
		if (this.heldBoulder != null)
		{
			vec.y += this.boulderPrefab.hitbox.radius * (this.heldBoulder.hitbox.Scale - Fix.One) + this.distfromGroundToHands * (this.body.fixtrans.Scale - Fix.One);
		}
		return this.body.position + Vec2.ComplexMul(this.body.right, vec);
	}

	// Token: 0x060000ED RID: 237 RVA: 0x0000B5E8 File Offset: 0x000097E8
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		if (this.heldBoulder != null)
		{
			this.heldBoulder.Drop();
		}
		this.player.InMachoThrow = false;
		this.body.rotation = Fix.Zero;
		exitInfo.groundedSpeed = this.physics.groundedSpeed;
		exitInfo.isGrounded = this.physics.IsGrounded();
		exitInfo.position = this.body.position;
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
		exitInfo.lastSprite = this.spriteRen.sprite;
		exitInfo.groundedLocalPosition = this.physics.LocalPlatformPos;
		exitInfo.radius = this.physics.radius;
		exitInfo.isFacingRight = this.facingRight;
		this.UpdateDirection(this.player.InputVector());
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x060000EE RID: 238 RVA: 0x0000B6E4 File Offset: 0x000098E4
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x04000147 RID: 327
	public NamedSpriteList boulders;

	// Token: 0x04000148 RID: 328
	public AnimationData animData;

	// Token: 0x04000149 RID: 329
	private PlayerInfo playerInfo;

	// Token: 0x0400014A RID: 330
	private Player player;

	// Token: 0x0400014B RID: 331
	private DPhysicsBox hurtbox;

	// Token: 0x0400014C RID: 332
	private PlayerCollision playerCol;

	// Token: 0x0400014D RID: 333
	private SpriteAnimator animator;

	// Token: 0x0400014E RID: 334
	private SpriteRenderer spriteRen;

	// Token: 0x0400014F RID: 335
	private PlayerBody body;

	// Token: 0x04000150 RID: 336
	private Ability ability;

	// Token: 0x04000151 RID: 337
	private PlayerPhysics physics;

	// Token: 0x04000152 RID: 338
	private MachoThrow2.ThrowState state;

	// Token: 0x04000153 RID: 339
	private ShakableCamera shakeyCam;

	// Token: 0x04000154 RID: 340
	[SerializeField]
	private SpriteRenderer boulderDummy;

	// Token: 0x04000155 RID: 341
	[SerializeField]
	private SpriteRenderer slimeTrail;

	// Token: 0x04000156 RID: 342
	public Vec2[] dummyPositions;

	// Token: 0x04000157 RID: 343
	public Vec2[] dummyPositionsPrepareThrow;

	// Token: 0x04000158 RID: 344
	private Vec2 currentDummyPos;

	// Token: 0x04000159 RID: 345
	public Color[] boulderSmokeColors;

	// Token: 0x0400015A RID: 346
	public SpriteRenderer smokeEffectPrefab;

	// Token: 0x0400015B RID: 347
	private int abilityButtonIndex;

	// Token: 0x0400015C RID: 348
	public Fix forceFromBoulder;

	// Token: 0x0400015D RID: 349
	private bool HasReleasedFirstAbilityButtonClick;

	// Token: 0x0400015E RID: 350
	private Fix chargeTime = Fix.Zero;

	// Token: 0x0400015F RID: 351
	private bool isGrabbingDirt;

	// Token: 0x04000160 RID: 352
	public Fix playerRadiusHack = Fix.One;

	// Token: 0x04000161 RID: 353
	public int framesBeforeYouCanMoveAfterThrowing = 8;

	// Token: 0x04000162 RID: 354
	public int framesBeforeYouCanJumpAfterThrowing = 8;

	// Token: 0x04000163 RID: 355
	public Fix rotationVelOnThrow = Fix.One;

	// Token: 0x04000164 RID: 356
	private bool facingRight;

	// Token: 0x04000165 RID: 357
	private PlatformType boulderType;

	// Token: 0x04000166 RID: 358
	private Color createdPlatfromColor;

	// Token: 0x04000167 RID: 359
	private SpriteRenderer smokeEffect;

	// Token: 0x04000168 RID: 360
	public Fix angVelMultiplierOnGround01;

	// Token: 0x04000169 RID: 361
	public Fix maxDistToPickupAttachable = Fix.One;

	// Token: 0x0400016A RID: 362
	private bool pickedUpRope;

	// Token: 0x0400016B RID: 363
	private GameObject pickedupAttachable;

	// Token: 0x0400016C RID: 364
	public int framesUntilPlatformShrinks = 5;

	// Token: 0x0400016D RID: 365
	[SerializeField]
	private Boulder boulderPrefab;

	// Token: 0x0400016E RID: 366
	public Vec2 projectileSpawnPos;

	// Token: 0x0400016F RID: 367
	public Vec2 projectileSpawnPos_low;

	// Token: 0x04000170 RID: 368
	public Fix throwSpeed;

	// Token: 0x04000171 RID: 369
	private const int maxRocks = 10;

	// Token: 0x04000172 RID: 370
	private RingBufferSimple<Boulder> ringBuffer = new RingBufferSimple<Boulder>(10);

	// Token: 0x04000173 RID: 371
	private Boulder heldBoulder;

	// Token: 0x04000174 RID: 372
	public Vec2 minThrowVector;

	// Token: 0x04000175 RID: 373
	public Fix proportionOfExtraStrFromScale = Fix.One;

	// Token: 0x04000176 RID: 374
	public Fix quickThrowStr = Fix.One;

	// Token: 0x04000177 RID: 375
	public Fix quickThrowChargeScaling = Fix.One;

	// Token: 0x04000178 RID: 376
	public Fix scaleReductionOnGroundPlatform = Fix.One;

	// Token: 0x04000179 RID: 377
	public Fix distfromGroundToHands;

	// Token: 0x0400017A RID: 378
	public int spritesBeforeWeSwapToDummyPosition = 4;

	// Token: 0x0200017D RID: 381
	public enum ThrowState
	{
		// Token: 0x04000F7A RID: 3962
		enter,
		// Token: 0x04000F7B RID: 3963
		pickup,
		// Token: 0x04000F7C RID: 3964
		idle,
		// Token: 0x04000F7D RID: 3965
		walk,
		// Token: 0x04000F7E RID: 3966
		turn,
		// Token: 0x04000F7F RID: 3967
		throwAnticipation,
		// Token: 0x04000F80 RID: 3968
		exit
	}
}
