using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000006 RID: 6
public class Beam : MonoUpdatable, IAbilityComponent
{
	// Token: 0x0600000E RID: 14 RVA: 0x00002406 File Offset: 0x00000606
	public override void Init()
	{
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00002408 File Offset: 0x00000608
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x06000010 RID: 16 RVA: 0x0000240C File Offset: 0x0000060C
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animator = base.GetComponent<SpriteAnimator>();
		this.playerCol = base.GetComponent<PlayerCollision>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.shakeCam = UnityEngine.Object.FindObjectOfType<ShakableCamera>();
		this.hurtbox = base.GetComponent<DPhysicsBox>();
		this.origFixTransOffset = base.GetComponent<FixTransform>().offset;
		this.origExtents = this.hurtbox.CalcExtents();
		this.physics.OnAttachedToGround += this.OnGrounded;
		this.physics.OnNoLongerGrounded += this.OnUngrounded;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x000024D0 File Offset: 0x000006D0
	private void OnUngrounded(Fix prevRotation)
	{
		if (!this.inAir)
		{
			this.relativeStaffDir = Vec2.ComplexMul(this.staffDir, new Vec2(this.body.right.x, -this.body.right.y));
			this.SetFacingDirection(this.staffDir);
		}
	}

	// Token: 0x06000012 RID: 18 RVA: 0x0000252C File Offset: 0x0000072C
	private void OnGrounded(RaycastInformation raycastInfo)
	{
		if (this.inAir)
		{
			this.ExitAbility(new AbilityExitInfo
			{
				justlanded = true
			});
			return;
		}
		this.relativeStaffDir = Vec2.ComplexMul(this.staffDir, new Vec2(this.body.right.x, -this.body.right.y));
		this.SetFacingDirection(this.staffDir);
	}

	// Token: 0x06000013 RID: 19 RVA: 0x000025A0 File Offset: 0x000007A0
	private Vec2 FirePos()
	{
		return this.body.position + this.staffDir * (Fix)2.8 * this.body.fixtrans.Scale;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x000025E0 File Offset: 0x000007E0
	public void OnEnterAbility()
	{
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.handRenderer.material = this.playerInfo.playerMaterial;
		this.playerColor = this.playerInfo.playerMaterial.GetColor("_ShadowColor");
		Vec2 selfImposedVelocity = this.playerInfo.selfImposedVelocity;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hurtbox.UpdatePhysicsPositions();
		this.animator.enabled = true;
		this.beamIndex = -1;
		this.timeSinceBeamStart = Fix.Zero;
		this.timeSinceEnter = Fix.Zero;
		this.onFirstFrame = true;
		this.SetFacingDirection(this.player.AimVector());
		this.playerCol.IgnoreBeamId(base.HierarchyNumber);
		this.timeSinceGlowAppeared = 0f;
		this.currentGround = null;
		this.state = BeamState.enter;
		if (this.playerInfo.isGrounded && this.playerInfo.currentlyAttachedGround != null && !this.playerInfo.currentlyAttachedGround.IsDestroyed)
		{
			this.handRenderer.gameObject.SetActive(true);
			this.body.selfImposedVelocity = selfImposedVelocity;
			this.body.fixtrans.offset = this.origFixTransOffset;
			this.hurtbox.SetExtents(this.origExtents);
			this.inAir = false;
			this.currentGround = this.physics.getAttachedGround();
			StickyRoundedRectangle stickyRoundedRectangle = this.currentGround;
			this.shakablePlatform = ((stickyRoundedRectangle != null) ? stickyRoundedRectangle.GetComponent<ShakablePlatform>() : null);
			this.InitStartDir(this.player.AimVector());
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("enterFrame1"), new Action(this.OnLeftFirstFrame));
			this.animator.StartChildAnimations("enter");
		}
		else
		{
			this.handRenderer.gameObject.SetActive(false);
			this.body.selfImposedVelocity = Vec2.zero;
			this.body.fixtrans.offset = this.hurtBoxOffsetAir;
			this.hurtbox.SetExtents(this.hurtBoxExtentsAir);
			this.inAir = true;
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("enterAir"), new Action(this.StartBeam));
			if (this.player.AimVector() == Vec2.zero)
			{
				this.staffDir = Vec2.down;
				this.relativeStaffDir = Vec2.down;
			}
			else
			{
				this.staffDir = this.player.AimVector();
				this.relativeStaffDir = this.player.AimVector();
			}
			this.beamAimedUp = false;
		}
		AudioManager.Get().PlayRandomWithPrefix("beamSparks", 0f);
		this.loadingSound = AudioManager.Get().PlayInterruptable("beamCharge" + this.player.Id.ToString());
		this.preGlowRen_refl.gameObject.SetActive(false);
		this.preGlowRen.gameObject.SetActive(false);
		this.calcPlayerBeamColor();
		this.sparksAnimator.beginAnimThenDoAction(this.orbAnimData.GetAnimation("sparks"), delegate
		{
			this.sparksAnimator.gameObject.SetActive(false);
		});
		this.sparksAnimator.gameObject.SetActive(true);
		this.sparksAnimator.spriteRen.color = this.playerBeamColor.orange;
		if (this.orbEffect == null)
		{
			this.orbEffect = FixTransform.InstantiateFixed<SpriteAnimator>(this.OrbEffectPrefab, this.FirePos());
			this.orbEFfectPos = this.orbEffect.GetComponent<FixTransform>();
			this.orbAnim = this.orbEffect.GetComponent<OrbAnimation>();
			this.orbHandle = this.orbEffect.GetComponent<DisableIfNotHeld_deter>();
			this.orbAnim.hitbox.ManualInit();
		}
		this.orbAnim.hitbox.enabled = false;
		this.orbHandle.HoldThisFrame(this);
		this.orbAnim.SetColors(this.playerBeamColor);
		this.orbAnim.SetScale((float)this.hurtbox.Scale);
		this.orbAnim.SetOwnerId(this.player.Id);
		this.orbEffect.gameObject.SetActive(true);
		this.StartOrbAnimation();
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00002A58 File Offset: 0x00000C58
	private void InitStartDir(Vec2 aimVector)
	{
		if (aimVector == Vec2.zero)
		{
			aimVector = (this.playerInfo.isFacingRight ? this.body.right : (-this.body.right));
		}
		this.SetStartDir(aimVector);
	}

	// Token: 0x06000016 RID: 22 RVA: 0x00002AA8 File Offset: 0x00000CA8
	private void SetStartDir(Vec2 aimVector)
	{
		this.staffDir = aimVector;
		Fix fix = Vec2.NormalizedVectorAngle(Vec2.ComplexMul(this.staffDir, new Vec2(this.body.right.x, -this.body.right.y)));
		if (fix < Fix.Pi + this.minGroundedAngle || fix > Fix.PiTimes2 - this.minGroundedAngle)
		{
			this.staffDir = new Vec2(fix);
		}
		else if (base.transform.localScale.x >= 0f)
		{
			this.staffDir = new Vec2(Fix.PiTimes2 - this.minGroundedAngle);
		}
		else
		{
			this.staffDir = new Vec2(Fix.Pi + this.minGroundedAngle);
		}
		this.staffDir = Vec2.ComplexMul(this.staffDir, this.body.right);
		this.relativeStaffDir = Vec2.ComplexMul(this.staffDir, new Vec2(this.body.right.x, -this.body.right.y));
		this.beamAimedUp = (Vec2.Dot(this.relativeStaffDir, Vec2.up) > this.upAlignmentUntilUpAnimationIsUsed);
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00002BFC File Offset: 0x00000DFC
	private void OnLeftFirstFrame()
	{
		if (this.beamAimedUp)
		{
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("enterUp"), new Action(this.StartBeam));
			this.animator.StartChildAnimations("enter");
		}
		else
		{
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("enter"), new Action(this.StartBeam));
			this.animator.StartChildAnimations("enter");
		}
		this.SetFacingDirection(this.player.AimVector());
		this.UpdateSim(Fix.Zero);
		this.onFirstFrame = false;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00002CA4 File Offset: 0x00000EA4
	private void SetFacingDirection(Vec2 aimVector)
	{
		if (aimVector == Vec2.zero)
		{
			aimVector = (this.playerInfo.isFacingRight ? this.body.right : (-this.body.right));
		}
		if (Vec2.Dot(aimVector, this.body.right) > 0L)
		{
			base.transform.localScale = new Vector3(1f, base.transform.localScale.y, base.transform.localScale.z);
			return;
		}
		base.transform.localScale = new Vector3(-1f, base.transform.localScale.y, base.transform.localScale.z);
	}

	// Token: 0x06000019 RID: 25 RVA: 0x00002D70 File Offset: 0x00000F70
	private void StartBeam()
	{
		AudioManager.Get().Play("beamFire");
		this.orbAnim.hitbox.enabled = true;
		this.body.fixtrans.offset = this.hurtBoxOffsetAir;
		this.timeSinceBeamStart = Fix.Zero;
		this.state = BeamState.loop;
		if (!this.inAir)
		{
			if (Vec2.Dot(this.staffDir, this.body.right) > 0L)
			{
				base.transform.localScale = new Vector3(1f, base.transform.localScale.y, base.transform.localScale.z);
			}
			else
			{
				base.transform.localScale = new Vector3(-1f, base.transform.localScale.y, base.transform.localScale.z);
			}
		}
		if (this.inAir)
		{
			this.animator.beginAnimation(this.animData.GetAnimation("loopAir"));
			return;
		}
		if (this.beamAimedUp)
		{
			this.staffDir = this.body.right * (this.playerInfo.isFacingRight ? Fix.One : (-Fix.One));
			this.animator.beginAnimation(this.animData.GetAnimation("loopUp"));
			this.animator.StartChildAnimations("loopUp");
			return;
		}
		this.staffDir = this.body.right * (this.playerInfo.isFacingRight ? Fix.One : (-Fix.One));
		this.animator.beginAnimation(this.animData.GetAnimation("loop"));
		this.animator.StartChildAnimations("loop");
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00002F48 File Offset: 0x00001148
	private void StartOrbAnimation()
	{
		this.orbEffect.StartChildAnimations("Enter");
		this.orbEffect.beginAnimThenDoAction(this.inAir ? this.orbAnimDataAir.GetAnimation("whiteEnter") : this.orbAnimData.GetAnimation("whiteEnter"), new Action(this.ContinueOrbAnim));
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00002FA6 File Offset: 0x000011A6
	private void ContinueOrbAnim()
	{
		this.orbEffect.StartChildAnimations("");
		this.orbEffect.beginAnimation(this.orbAnimData.GetAnimation("white"));
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00002FD4 File Offset: 0x000011D4
	private void StopOrbAnim()
	{
		if (this.orbAnim != null && this.orbAnim.hitbox != null && !this.orbAnim.hitbox.IsDestroyed)
		{
			this.orbAnim.hitbox.enabled = false;
			if (this.beamAimedUp)
			{
				this.orbEffect.StartChildAnimations("Exit");
			}
			else
			{
				this.orbEffect.StartChildAnimations("Exit");
			}
			this.orbEffect.beginAnimThenDoAction(this.orbAnimData.GetAnimation("whiteExit"), delegate
			{
				if (this.orbAnim.hitbox != null && !this.orbAnim.hitbox.IsDestroyed)
				{
					Updater.DestroyFix(this.orbEffect.gameObject);
				}
			});
		}
	}

	// Token: 0x0600001D RID: 29 RVA: 0x0000307C File Offset: 0x0000127C
	private void calcPlayerBeamColor()
	{
		int key = 7;
		for (int i = 0; i < this.playerColors.playerColors.Length; i++)
		{
			if (this.playerColors.playerColors[i].playerMaterial.GetColor("_ShadowColor") == this.playerColor)
			{
				key = i;
			}
		}
		this.playerBeamColor = this.playerBeamColors[key];
		if (this.playerBeamColor.red == Color.black)
		{
			this.preGlowRen_refl.color = new Color(0.2f, 0.2f, 0.2f, 1f);
			this.preGlowRen.color = new Color(0.2f, 0.2f, 0.2f, 1f);
			return;
		}
		this.preGlowRen_refl.color = this.playerBeamColor.red;
		this.preGlowRen.color = this.playerBeamColor.red;
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00003170 File Offset: 0x00001370
	private void UpdateBeam(Fix simDeltaTime)
	{
		Vec2 vec = this.FirePos();
		Fix y = Fix.One;
		Fix fix = this.inAir ? this.maxTimeAir : this.maxTime;
		if (this.timeSinceBeamStart + this.exitScaleTime > fix && this.state == BeamState.loop && this.timeSinceBeamStart + this.exitScaleTime > fix)
		{
			Fix t = (this.exitScaleTime - (fix - this.timeSinceBeamStart)) / this.exitScaleTime;
			y = this.exitScaleAnim.Evaluate(t);
		}
		if (vec.y >= Constants.WATER_HEIGHT || Constants.leveltype == LevelType.space)
		{
			this.beamIndex = DetPhysics.Get().AddBeamBody(new DetPhysics.BeamBody
			{
				position = vec + this.staffDir * this.beamOffset,
				direction = this.staffDir,
				scale = this.body.fixtrans.Scale * y,
				colors = this.playerBeamColor,
				timePassed = this.timeSinceBeamStart,
				id = base.HierarchyNumber,
				ownerId = this.player.Id,
				ground = this.currentGround
			});
		}
		else
		{
			this.beamIndex = -1;
		}
		this.timeSinceBeamStart += simDeltaTime;
	}

	// Token: 0x0600001F RID: 31 RVA: 0x000032EC File Offset: 0x000014EC
	private void Update()
	{
		if (this.state == BeamState.enter && !GameTime.IsTimeStoppedFor(this.player.Id))
		{
			this.player.Rumble(Rumble.Big);
		}
		if (this.beamIndex > 0)
		{
			DetPhysics.BeamRole beamRole = DetPhysics.Get().beamRoles[this.beamIndex];
			if ((beamRole == DetPhysics.BeamRole.Child || beamRole == DetPhysics.BeamRole.MaybeChild || beamRole == DetPhysics.BeamRole.ParentAndChild) && this.state == BeamState.loop)
			{
				AudioManager.Get().PlayOrContinueLoop("beamLoopBig");
			}
		}
		if (this.state == BeamState.loop)
		{
			AudioManager.Get().PlayOrContinueLoop("beamLoop");
		}
		if (this.state == BeamState.loop && this.beamMovedThisFrame)
		{
			AudioManager.Get().PlayOrContinueLoop("beamLoopHP");
		}
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00003398 File Offset: 0x00001598
	private void OnDrawGizmos()
	{
		Vector3 a = base.transform.position + (Vector3)this.hurtBoxOffsetAir;
		Vector3 b = base.transform.right * (float)this.hurtBoxExtentsAir.x;
		Vector3 b2 = base.transform.up * (float)this.hurtBoxExtentsAir.y;
		Vector3 vector = a + b + b2;
		Vector3 vector2 = a + b - b2;
		Vector3 vector3 = a - b + b2;
		Vector3 vector4 = a - b - b2;
		Gizmos.color = Color.red;
		Gizmos.DrawLine(vector, vector2);
		Gizmos.DrawLine(vector2, vector4);
		Gizmos.DrawLine(vector4, vector3);
		Gizmos.DrawLine(vector3, vector);
		Gizmos.color = Color.green;
		Gizmos.DrawWireSphere(base.transform.position + 4f * (Vector3)this.staffDir, 0.5f);
	}

	// Token: 0x06000021 RID: 33 RVA: 0x000034A0 File Offset: 0x000016A0
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		this.body.selfImposedVelocity += Vec2.up * this.onExitUpSpeed;
		if (this.loadingSound.timesPlayed == AudioManager.Get().TimesSoundsPlayed(this.loadingSound))
		{
			this.loadingSound.source.Stop();
		}
		this.body.rotation = Fix.Zero;
		exitInfo.groundedSpeed = this.physics.groundedSpeed;
		exitInfo.isGrounded = this.physics.IsGrounded();
		exitInfo.position = this.body.position;
		exitInfo.isFacingRight = this.playerInfo.isFacingRight;
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.externalVelocity = this.body.externalVelocity;
		exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
		if (this.inAir)
		{
			exitInfo.lastSprite = this.exitSprite;
		}
		else
		{
			exitInfo.lastSprite = null;
		}
		if (exitInfo.isGrounded)
		{
			exitInfo.groundedLocalPosition = this.physics.LocalPlatformPos;
		}
		exitInfo.radius = this.physics.radius;
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x06000022 RID: 34 RVA: 0x000035E8 File Offset: 0x000017E8
	private void ExitAbility()
	{
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00003604 File Offset: 0x00001804
	private void MovePlayer(Fix deltaTime)
	{
		Vec2 inputVector = Vec2.zero;
		if (!this.inAir && this.state == BeamState.exit)
		{
			inputVector = this.player.InputVector();
		}
		if (!this.physics.IsGrounded() && this.inAir)
		{
			this.physics.AirealMovement(Fix.Zero, deltaTime);
			bool flag = this.physics.VelocityBasedRaycasts(true, deltaTime);
			if (DetPhysics.Get().circleCastRoundedRect(this.body.position, this.physics.radius, ref this.circleHitBuffer) > 0)
			{
				flag = true;
				this.physics.AttachToGround(this.circleHitBuffer[0].fixTrans.GetComponent<StickyRoundedRectangle>(), this.body.position);
			}
			if (flag)
			{
				AbilityExitInfo exitInfo = default(AbilityExitInfo);
				this.body.rotation = (Fix)0L;
				exitInfo.justlanded = true;
				exitInfo.groundedSpeed = this.physics.groundedSpeed;
				exitInfo.isGrounded = this.physics.IsGrounded();
				exitInfo.position = this.body.position;
				exitInfo.externalVelocity = this.body.externalVelocity;
				exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
				exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
				exitInfo.lastSprite = this.spriteRen.sprite;
				exitInfo.groundedLocalPosition = this.physics.LocalPlatformPos;
				exitInfo.radius = this.physics.radius;
				this.ExitAbility(exitInfo);
				return;
			}
		}
		else
		{
			if (!this.inAir && !this.physics.IsGrounded())
			{
				this.physics.AddGravityFactor();
				this.physics.Move(inputVector, deltaTime, true);
				return;
			}
			this.physics.Move(inputVector, deltaTime, true);
		}
	}

	// Token: 0x06000024 RID: 36 RVA: 0x000037D4 File Offset: 0x000019D4
	private void UpdateGlowEffect(SpriteRenderer ren, Vector2 pos, Vector2 dir, float length)
	{
		ren.transform.position = pos;
		ren.transform.right = dir;
		Vector3 localScale = ren.transform.localScale;
		localScale.x = length / base.transform.localScale.x;
		ren.transform.localScale = localScale;
		float value = this.preGlowAnim.Evaluate(this.timeSinceGlowAppeared);
		ren.material.SetFloat("_Scale", length);
		ren.material.SetFloat("_NoiseFreq", value);
	}

	// Token: 0x06000025 RID: 37 RVA: 0x0000386C File Offset: 0x00001A6C
	private void UpdateGlowEffects()
	{
		Vec2 vec = this.FirePos();
		if (vec.y >= Constants.WATER_HEIGHT || Constants.leveltype == LevelType.space)
		{
			Vec2 vec2 = vec + this.staffDir * this.beamOffset;
			Vec2 vec3 = this.staffDir;
			Fix fix;
			Fix value;
			bool flag = DetPhysics.Get().RaycastBeam(vec2, vec3, out fix, out value);
			this.UpdateGlowEffect(this.preGlowRen, (Vector2)vec2, (Vector2)vec3, (float)fix);
			if (flag)
			{
				Vec2 v = vec2 + vec3 * fix;
				Vec2 vec4 = vec3;
				vec4.y = -vec4.y;
				this.UpdateGlowEffect(this.preGlowRen_refl, (Vector2)v, (Vector2)vec4, (float)value);
				if (!this.preGlowRen_refl.gameObject.activeSelf)
				{
					this.preGlowRen_refl.gameObject.SetActive(true);
				}
			}
		}
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00003958 File Offset: 0x00001B58
	public override void LateUpdateSim(Fix SimDeltaTime)
	{
		if (this.orbEffect != null && !this.orbEffect.IsDestroyed)
		{
			if (this.inAir)
			{
				if (this.state == BeamState.loop)
				{
					this.orbEFfectPos.position = this.FirePos();
				}
				else if (this.state == BeamState.enter && this.animator.getNumberOfPassedSprites() >= 10)
				{
					this.orbEFfectPos.position = this.body.position + this.staffDir * (Fix)3.1 * this.body.fixtrans.Scale;
				}
				else if (this.state == BeamState.enter && this.animator.getNumberOfPassedSprites() >= 9)
				{
					Vec2 vec = new Vec2((Fix)0.1, -(Fix)2L);
					this.orbEFfectPos.position = this.body.position + Vec2.ComplexMul(this.body.right, new Vec2(vec.x * ((base.transform.localScale.x < 0f) ? (-Fix.One) : Fix.One), vec.y)) * this.hurtbox.Scale;
				}
				else if (this.state == BeamState.enter && this.animator.getNumberOfPassedSprites() >= 8)
				{
					Vec2 vec2 = new Vec2((Fix)0.1, -(Fix)2.3);
					this.orbEFfectPos.position = this.body.position + Vec2.ComplexMul(this.body.right, new Vec2(vec2.x * ((base.transform.localScale.x < 0f) ? (-Fix.One) : Fix.One), vec2.y)) * this.hurtbox.Scale;
				}
				else if (this.state == BeamState.enter)
				{
					this.orbEFfectPos.position = this.FirePos();
				}
			}
			else if (this.beamAimedUp)
			{
				if (this.state == BeamState.loop)
				{
					this.orbEFfectPos.position = this.FirePos();
				}
				else if (this.state == BeamState.enter && this.animator.getNumberOfPassedSprites() >= 8)
				{
					this.orbEFfectPos.position = this.body.position + Vec2.ComplexMul(this.body.right, new Vec2((Fix)0.9 * ((base.transform.localScale.x < 0f) ? (-Fix.One) : Fix.One), (Fix)0.6)) * this.hurtbox.Scale;
				}
				else if (this.state == BeamState.enter && this.animator.getNumberOfPassedSprites() >= 7)
				{
					this.orbEFfectPos.position = this.body.position + Vec2.ComplexMul(this.body.right, new Vec2((Fix)1.28 * ((base.transform.localScale.x < 0f) ? (-Fix.One) : Fix.One), (Fix)0.4)) * this.hurtbox.Scale;
				}
				else if (this.state == BeamState.enter)
				{
					this.orbEFfectPos.position = this.body.position + Vec2.ComplexMul(this.body.right, new Vec2((Fix)2.0 * ((base.transform.localScale.x < 0f) ? (-Fix.One) : Fix.One), -(Fix)0.05)) * this.hurtbox.Scale;
				}
			}
			else if (this.state == BeamState.loop)
			{
				this.orbEFfectPos.position = this.FirePos();
			}
			else if (this.state == BeamState.enter && this.animator.getNumberOfPassedSprites() >= 7)
			{
				this.orbEFfectPos.position = this.body.position + Vec2.ComplexMul(this.body.right, new Vec2((Fix)1.28 * ((base.transform.localScale.x < 0f) ? (-Fix.One) : Fix.One), (Fix)0.26)) * this.hurtbox.Scale;
			}
			else if (this.state == BeamState.enter)
			{
				this.orbEFfectPos.position = this.body.position + Vec2.ComplexMul(this.body.right, new Vec2((Fix)2.0 * ((base.transform.localScale.x < 0f) ? (-Fix.One) : Fix.One), -(Fix)0.05)) * this.hurtbox.Scale;
			}
			if (this.state == BeamState.enter)
			{
				this.timeSinceGlowAppeared += (float)GameTime.FixedDeltaTime(this.player.Id, SimDeltaTime);
				this.timeSinceGlowAppeared = Mathf.Min(this.timeSinceGlowAppeared, this.preGlowAnim.Duration());
				if (!this.preGlowRen.gameObject.activeSelf)
				{
					this.preGlowRen.gameObject.SetActive(true);
				}
				this.UpdateGlowEffects();
			}
			else if (this.state == BeamState.loop)
			{
				if (this.preGlowRen.gameObject.activeSelf)
				{
					this.preGlowRen.gameObject.SetActive(false);
				}
				if (this.preGlowRen_refl.gameObject.activeSelf)
				{
					this.preGlowRen_refl.gameObject.SetActive(false);
				}
			}
			else if (this.state == BeamState.exit && this.preGlowRen.gameObject.activeSelf)
			{
				this.timeSinceGlowAppeared -= (float)GameTime.FixedDeltaTime(this.player.Id, SimDeltaTime) * this.glowEffectExitFadeSpeed;
				this.UpdateGlowEffects();
			}
			this.orbEFfectPos.transform.localScale = new Vector3((float)this.body.fixtrans.Scale, (float)this.body.fixtrans.Scale, 1f);
			this.orbEFfectPos.transform.up = base.transform.up;
		}
	}

	// Token: 0x06000027 RID: 39 RVA: 0x000040A8 File Offset: 0x000022A8
	public override void UpdateSim(Fix SimDeltaTime)
	{
		this.orbAnim.SetScale((float)this.hurtbox.Scale);
		if (this.orbHandle != null && !this.orbHandle.IsDestroyed)
		{
			this.orbHandle.HoldThisFrame(this);
		}
		if (GameTime.IsTimeStopped() && !this.player.isProtectedFromTimeStop)
		{
			BeamState beamState = this.state;
			return;
		}
		this.beamMovedThisFrame = false;
		Fix angularIncrement = this.angularAimSpeed * this.angularAimSpeedAnim01.Evaluate(this.timeSinceEnter);
		this.timeSinceEnter += SimDeltaTime;
		if (this.player.AimVector() != Vec2.zero)
		{
			if (this.inAir)
			{
				Vec2 v = Vec2.ApproachNormalizedVector(this.staffDir, this.player.AimVector(), angularIncrement);
				if (v != this.staffDir)
				{
					this.beamMovedThisFrame = true;
				}
				this.relativeStaffDir = v;
				this.staffDir = v;
			}
			else
			{
				if (this.onFirstFrame)
				{
					this.InitStartDir(this.player.AimVector());
				}
				Vec2 u = new Vec2(this.body.right.x, -this.body.right.y);
				Vec2 target = Vec2.ComplexMul(this.player.AimVector(), u);
				Vec2 v2 = Vec2.ApproachNormalizedVector(this.relativeStaffDir, target, angularIncrement);
				Fix x = Vec2.NormalizedVectorAngle(v2);
				if (!(x < Fix.Pi + this.minGroundedAngle) && !(x > Fix.PiTimes2 - this.minGroundedAngle))
				{
					v2 = this.relativeStaffDir;
				}
				if (v2 != this.relativeStaffDir)
				{
					this.beamMovedThisFrame = true;
				}
				this.relativeStaffDir = v2;
			}
		}
		if (!this.inAir)
		{
			this.staffDir = Vec2.ComplexMul(this.body.right, this.relativeStaffDir);
		}
		if (this.inAir)
		{
			if (this.staffDir.y > 1L || this.staffDir.y < -1L)
			{
				this.body.up = Vec2.up;
			}
			else
			{
				this.body.up = -this.staffDir;
			}
		}
		else if (this.beamAimedUp)
		{
			this.handRenderer.transform.right = (Vector3)this.staffDir * (float)((base.transform.localScale.x < 0f) ? -1 : 1);
			this.handRenderer.transform.Rotate(new Vector3(0f, 0f, -this.handBaseRotationUp));
		}
		else
		{
			this.handRenderer.transform.right = (Vector3)this.staffDir * (float)((base.transform.localScale.x < 0f) ? -1 : 1);
			this.handRenderer.transform.Rotate(new Vector3(0f, 0f, -this.handBaseRotation));
		}
		if (this.state == BeamState.enter)
		{
			if (!this.inAir)
			{
				ShakablePlatform shakablePlatform = this.shakablePlatform;
				if (shakablePlatform != null)
				{
					shakablePlatform.AddShake(this.shakeDuration, this.shakeStr, 1, null, null);
				}
			}
			this.shakeCam.AddMinTrauma(this.camShakeStr);
		}
		if ((this.state == BeamState.enter || this.state == BeamState.loop) && !this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012))
		{
			this.Stop();
		}
		this.MovePlayer(SimDeltaTime);
		switch (this.state)
		{
		case BeamState.loop:
			this.UpdateBeam(SimDeltaTime);
			if (this.player.jumpButton_PressedThisFrame())
			{
				this.StopOrbAnim();
				this.ExitAbility(new AbilityExitInfo
				{
					enterJump = true
				});
				return;
			}
			break;
		case BeamState.exit:
			if (this.player.jumpButton_PressedThisFrame())
			{
				this.StopOrbAnim();
				this.ExitAbility(new AbilityExitInfo
				{
					enterJump = true
				});
				return;
			}
			break;
		}
		Fix y = this.inAir ? this.maxTimeAir : this.maxTime;
		if (this.timeSinceBeamStart + this.exitScaleTime > y && this.state == BeamState.loop && this.timeSinceBeamStart > y && this.state == BeamState.loop)
		{
			this.Stop();
		}
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00004514 File Offset: 0x00002714
	private void Stop()
	{
		this.StopOrbAnim();
		this.state = BeamState.exit;
		if (this.inAir)
		{
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("exitAir"), new Action(this.ExitAbility));
			return;
		}
		if (this.beamAimedUp)
		{
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("exitUp"), new Action(this.ExitAbility));
			this.animator.StartChildAnimations("exitUp");
			return;
		}
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("exit"), new Action(this.ExitAbility));
		this.animator.StartChildAnimations("exit");
	}

	// Token: 0x04000015 RID: 21
	[SerializeField]
	private AnimationData animData;

	// Token: 0x04000016 RID: 22
	[SerializeField]
	private AnimationData orbAnimData;

	// Token: 0x04000017 RID: 23
	[SerializeField]
	private AnimationData orbAnimDataAir;

	// Token: 0x04000018 RID: 24
	public SpriteRenderer handRenderer;

	// Token: 0x04000019 RID: 25
	public SpriteAnimator OrbEffectPrefab;

	// Token: 0x0400001A RID: 26
	[SerializeField]
	private SpriteAnimator sparksAnimator;

	// Token: 0x0400001B RID: 27
	[SerializeField]
	private SpriteRenderer preGlowRen;

	// Token: 0x0400001C RID: 28
	[SerializeField]
	private SpriteRenderer preGlowRen_refl;

	// Token: 0x0400001D RID: 29
	private PlayerInfo playerInfo;

	// Token: 0x0400001E RID: 30
	private Player player;

	// Token: 0x0400001F RID: 31
	private Fix timeSinceActivation = (Fix)0L;

	// Token: 0x04000020 RID: 32
	private SpriteAnimator animator;

	// Token: 0x04000021 RID: 33
	private SpriteRenderer spriteRen;

	// Token: 0x04000022 RID: 34
	private PlayerBody body;

	// Token: 0x04000023 RID: 35
	private Ability ability;

	// Token: 0x04000024 RID: 36
	private PlayerPhysics physics;

	// Token: 0x04000025 RID: 37
	private ShakableCamera shakeCam;

	// Token: 0x04000026 RID: 38
	private DPhysicsBox hurtbox;

	// Token: 0x04000027 RID: 39
	private PlayerCollision playerCol;

	// Token: 0x04000028 RID: 40
	private Vec2 origFixTransOffset;

	// Token: 0x04000029 RID: 41
	private Vec2 origExtents;

	// Token: 0x0400002A RID: 42
	private BeamState state;

	// Token: 0x0400002B RID: 43
	private bool inAir;

	// Token: 0x0400002C RID: 44
	private SpriteAnimator orbEffect;

	// Token: 0x0400002D RID: 45
	private FixTransform orbEFfectPos;

	// Token: 0x0400002E RID: 46
	public Fix shakeDuration;

	// Token: 0x0400002F RID: 47
	public Fix shakeStr;

	// Token: 0x04000030 RID: 48
	public float camShakeStr;

	// Token: 0x04000031 RID: 49
	private OrbAnimation orbAnim;

	// Token: 0x04000032 RID: 50
	private DisableIfNotHeld_deter orbHandle;

	// Token: 0x04000033 RID: 51
	private Color playerColor;

	// Token: 0x04000034 RID: 52
	private InterruptableAudio loadingSound;

	// Token: 0x04000035 RID: 53
	private bool beamAimedUp;

	// Token: 0x04000036 RID: 54
	public Fix upAlignmentUntilUpAnimationIsUsed;

	// Token: 0x04000037 RID: 55
	public Fix minGroundedAngle;

	// Token: 0x04000038 RID: 56
	private ShakablePlatform shakablePlatform;

	// Token: 0x04000039 RID: 57
	private StickyRoundedRectangle currentGround;

	// Token: 0x0400003A RID: 58
	public PlayerColors playerColors;

	// Token: 0x0400003B RID: 59
	public BeamColorList playerBeamColors;

	// Token: 0x0400003C RID: 60
	private DetPhysics.BeamColors playerBeamColor;

	// Token: 0x0400003D RID: 61
	private int beamIndex;

	// Token: 0x0400003E RID: 62
	public AnimationCurveFixed exitScaleAnim;

	// Token: 0x0400003F RID: 63
	public Fix beamOffset;

	// Token: 0x04000040 RID: 64
	public Vec2 hurtBoxExtentsAir;

	// Token: 0x04000041 RID: 65
	public Vec2 hurtBoxOffsetAir;

	// Token: 0x04000042 RID: 66
	private Vec2 staffDir;

	// Token: 0x04000043 RID: 67
	private Vec2 relativeStaffDir;

	// Token: 0x04000044 RID: 68
	public Sprite exitSprite;

	// Token: 0x04000045 RID: 69
	private PhysicsParent[] circleHitBuffer = new PhysicsParent[1];

	// Token: 0x04000046 RID: 70
	public Fix angularAimSpeed;

	// Token: 0x04000047 RID: 71
	public AnimationCurveFixed angularAimSpeedAnim01;

	// Token: 0x04000048 RID: 72
	public Fix onExitUpSpeed;

	// Token: 0x04000049 RID: 73
	public Fix maxAngle01;

	// Token: 0x0400004A RID: 74
	private Fix timeSinceBeamStart;

	// Token: 0x0400004B RID: 75
	private Fix timeSinceEnter;

	// Token: 0x0400004C RID: 76
	public float handBaseRotation;

	// Token: 0x0400004D RID: 77
	public float handBaseRotationUp;

	// Token: 0x0400004E RID: 78
	private bool beamMovedThisFrame;

	// Token: 0x0400004F RID: 79
	public Fix maxTime;

	// Token: 0x04000050 RID: 80
	public Fix maxTimeAir;

	// Token: 0x04000051 RID: 81
	public AnimationCurve preGlowAnim;

	// Token: 0x04000052 RID: 82
	private float timeSinceGlowAppeared;

	// Token: 0x04000053 RID: 83
	public float glowEffectExitFadeSpeed;

	// Token: 0x04000054 RID: 84
	public Fix exitScaleTime;

	// Token: 0x04000055 RID: 85
	private bool onFirstFrame;
}
