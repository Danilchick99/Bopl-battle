using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000175 RID: 373
public class UseOrb : MonoUpdatable, IAbilityComponent
{
	// Token: 0x06000CA5 RID: 3237 RVA: 0x00076494 File Offset: 0x00074694
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.hurtbox = base.GetComponent<DPhysicsBox>();
	}

	// Token: 0x06000CA6 RID: 3238 RVA: 0x000764F0 File Offset: 0x000746F0
	public void OnEnterAbility()
	{
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hurtbox.UpdatePhysicsPositions();
		this.body.selfImposedVelocity *= (Fix)0.1;
		this.UpdateFacing(this.player.AimVector());
		this.player.InSparkShot = true;
		this.hasFired = false;
		this.orbSpawned = false;
		this.enterSound = AudioManager.Get().PlayInterruptable("startAura");
		if (this.orb != null && !this.orb.IsDestroyed && SceneBounds.IsInSceneBounds(this.orb.fixTrans.position))
		{
			this.limitOrbDirections = false;
			this.animator.beginAnimThenPlayAnim(this.animData.GetAnimation("enter"), this.animData.GetAnimation("loop"));
			this.stopOldOrb();
			return;
		}
		this.limitOrbDirections = this.playerInfo.isGrounded;
		if (this.orb != null && !this.orb.IsDestroyed)
		{
			Updater.DestroyFix(this.orb.gameObject);
		}
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("enter"), new Action(this.SpawnOrb));
	}

	// Token: 0x06000CA7 RID: 3239 RVA: 0x0007668D File Offset: 0x0007488D
	private void stopOldOrb()
	{
		this.orb.SetDirection(this.player.AimVector());
		this.orb.Stop();
		this.orbSpawned = true;
	}

	// Token: 0x06000CA8 RID: 3240 RVA: 0x000766B8 File Offset: 0x000748B8
	private void UpdateFacing(Vec2 aimVector)
	{
		int num = (Vec2.Dot(aimVector, this.body.right) <= 0L) ? -1 : 1;
		base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * (float)num, base.transform.localScale.y, base.transform.localScale.z);
	}

	// Token: 0x06000CA9 RID: 3241 RVA: 0x0007672C File Offset: 0x0007492C
	private void SpawnOrb()
	{
		this.orb = FixTransform.InstantiateFixed<Orb>(this.OrbPrefab, this.firePos());
		this.orb.GetComponent<DPhysicsCircle>().Scale = this.body.fixtrans.Scale;
		this.orb.SetDirection(this.player.AimVector());
		this.orb.Initialize(this.player, this.playerInfo.AbilityButtonUsedIndex012);
		this.animator.beginAnim(this.animData.GetAnimation("loop"), null);
		this.orbSpawned = true;
	}

	// Token: 0x06000CAA RID: 3242 RVA: 0x000767C8 File Offset: 0x000749C8
	private void Fire(Vec2 aimVector)
	{
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("exit"), new Action(this.ExitAbility));
		this.hasFired = true;
		AudioManager.Get().PlayWithRandomPitchVariation("fireOrb", 0.2f);
		AudioSource source = this.enterSound.source;
		if (source != null)
		{
			source.Stop();
		}
		if (this.orb != null && !this.orb.IsDestroyed)
		{
			this.orb.Release(aimVector);
		}
	}

	// Token: 0x06000CAB RID: 3243 RVA: 0x00076854 File Offset: 0x00074A54
	public override void Init()
	{
	}

	// Token: 0x06000CAC RID: 3244 RVA: 0x00076856 File Offset: 0x00074A56
	private Vec2 firePos()
	{
		return this.body.position + this.body.up * (Fix)4L * this.body.fixtrans.Scale;
	}

	// Token: 0x06000CAD RID: 3245 RVA: 0x00076894 File Offset: 0x00074A94
	private void Update()
	{
		if (!this.hasFired)
		{
			AudioManager.Get().PlayOrContinueLoop("loopAura");
		}
	}

	// Token: 0x06000CAE RID: 3246 RVA: 0x000768B0 File Offset: 0x00074AB0
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (this.orb != null && !this.orb.IsDestroyed)
		{
			Vec2 direction = this.ComputeAimVector();
			if (!this.hasFired)
			{
				this.orb.SetDirection(direction);
			}
			this.player.CustomAimAbilityPosition = this.orb.fixTrans.position;
		}
		else
		{
			this.player.CustomAimAbilityPosition = this.firePos();
		}
		if (GameTime.IsTimeStoppedFor(this.player.Id))
		{
			return;
		}
		if (!this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012) && !this.hasFired && this.orbSpawned)
		{
			Vec2 aimVector = this.ComputeAimVector();
			this.UpdateFacing(aimVector);
			this.Fire(aimVector);
		}
	}

	// Token: 0x06000CAF RID: 3247 RVA: 0x00076974 File Offset: 0x00074B74
	private Vec2 ComputeAimVector()
	{
		if (this.limitOrbDirections)
		{
			Vec2 vec = this.player.AimVector();
			Vec2 vec2 = Vec2.ComplexMul(this.body.right, new Vec2(this.minAngle_radians_newOrbs));
			Fix x = Vec2.Dot(vec, this.body.up);
			Fix x2 = Vec2.Dot(vec2, this.body.up);
			if (x < -x2)
			{
				if (Vec2.Dot(vec, this.body.right) < 0L)
				{
					vec = -vec2;
				}
				else
				{
					vec2 = Vec2.ComplexMul(this.body.right, new Vec2(-this.minAngle_radians_newOrbs));
					vec = vec2;
				}
			}
			return vec;
		}
		return this.player.AimVector();
	}

	// Token: 0x06000CB0 RID: 3248 RVA: 0x00076A38 File Offset: 0x00074C38
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.externalVelocity = this.body.externalVelocity;
		exitInfo.isFacingRight = (base.transform.localScale.x >= 0f);
		exitInfo.position = this.body.position;
		exitInfo.groundedSpeed = this.physics.groundedSpeed;
		exitInfo.isGrounded = this.physics.IsGrounded();
		exitInfo.justlanded = exitInfo.isGrounded;
		exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
		exitInfo.lastSprite = this.spriteRen.sprite;
		exitInfo.groundedLocalPosition = this.physics.LocalPlatformPos;
		exitInfo.radius = this.physics.radius;
		this.player.InSparkShot = false;
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x06000CB1 RID: 3249 RVA: 0x00076B30 File Offset: 0x00074D30
	private void ExitAbility()
	{
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x06000CB2 RID: 3250 RVA: 0x00076B4C File Offset: 0x00074D4C
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x04000F3E RID: 3902
	public AnimationData animData;

	// Token: 0x04000F3F RID: 3903
	private SpriteAnimator animator;

	// Token: 0x04000F40 RID: 3904
	private SpriteRenderer spriteRen;

	// Token: 0x04000F41 RID: 3905
	private PlayerBody body;

	// Token: 0x04000F42 RID: 3906
	private Ability ability;

	// Token: 0x04000F43 RID: 3907
	private PlayerPhysics physics;

	// Token: 0x04000F44 RID: 3908
	private PlayerInfo playerInfo;

	// Token: 0x04000F45 RID: 3909
	private Player player;

	// Token: 0x04000F46 RID: 3910
	private DPhysicsBox hurtbox;

	// Token: 0x04000F47 RID: 3911
	private Orb orb;

	// Token: 0x04000F48 RID: 3912
	public Orb OrbPrefab;

	// Token: 0x04000F49 RID: 3913
	private InterruptableAudio enterSound;

	// Token: 0x04000F4A RID: 3914
	private bool orbSpawned;

	// Token: 0x04000F4B RID: 3915
	private bool limitOrbDirections;

	// Token: 0x04000F4C RID: 3916
	private bool hasFired;

	// Token: 0x04000F4D RID: 3917
	public Fix minAngle_radians_newOrbs;
}
