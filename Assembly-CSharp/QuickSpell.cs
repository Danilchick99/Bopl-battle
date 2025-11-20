using System;
using BoplFixedMath;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x02000075 RID: 117
public class QuickSpell : MonoUpdatable, IAbilityComponent
{
	// Token: 0x06000478 RID: 1144 RVA: 0x000348B8 File Offset: 0x00032AB8
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x06000479 RID: 1145 RVA: 0x000348BC File Offset: 0x00032ABC
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.smallCollider = base.GetComponent<DPhysicsCircle>();
	}

	// Token: 0x0600047A RID: 1146 RVA: 0x00034918 File Offset: 0x00032B18
	public void OnEnterAbility()
	{
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.smallCollider.UpdatePhysicsPositions();
		this.body.position = this.playerInfo.position + this.EnterAbilityOffset;
		base.transform.position = (Vector3)this.body.position;
		this.physics.UnGround(true, true);
		this.body.selfImposedVelocity = Vec2.zero;
		this.body.externalVelocity = Vec2.zero;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("castAir"), new Action(this.Cast));
		if (!string.IsNullOrEmpty(this.AudioToPlayOnEnter))
		{
			AudioManager.Get().Play(this.AudioToPlayOnEnter);
		}
	}

	// Token: 0x0600047B RID: 1147 RVA: 0x00034A30 File Offset: 0x00032C30
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		this.body.rotation = Fix.Zero;
		this.physics.UnGround(true, false);
		exitInfo.groundedSpeed = this.physics.groundedSpeed;
		exitInfo.isGrounded = this.physics.IsGrounded();
		exitInfo.position = this.body.position + this.ExitAbilityOffset;
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.externalVelocity = this.body.externalVelocity;
		exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
		exitInfo.groundedLocalPosition = this.physics.LocalPlatformPos;
		exitInfo.radius = this.physics.radius;
		exitInfo.lastSprite = null;
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x0600047C RID: 1148 RVA: 0x00034B0C File Offset: 0x00032D0C
	private void Cast()
	{
		GameObject gameObject = null;
		Revive component = base.GetComponent<Revive>();
		if (this.spell != null)
		{
			Vec2 pos = this.body.position + this.shockwaveOffset * this.player.Scale;
			if (component != null)
			{
				Vec2 offset = new Vec2((Fix)2L, (Fix)2L);
				pos = SceneBounds.ClampInsideCameraMaxBounds(pos, offset);
			}
			gameObject = FixTransform.InstantiateFixed(this.spell, pos);
			IPlayerIdHolder component2 = gameObject.GetComponent<IPlayerIdHolder>();
			if (component2 != null)
			{
				component2.SetPlayerId(this.playerInfo.playerId);
			}
			IPhysicsCollider component3 = gameObject.GetComponent<IPhysicsCollider>();
			if (component3 != null && !base.GetComponent<Revive>())
			{
				component3.Scale = this.player.Scale;
			}
			Shockwave component4 = gameObject.GetComponent<Shockwave>();
			if (component4 != null)
			{
				component4.SetScale(this.player.Scale);
			}
		}
		UnityEvent unityEvent = this.spellFunc;
		if (unityEvent != null)
		{
			unityEvent.Invoke();
		}
		if (component != null)
		{
			component.SetReviveFlag(gameObject);
		}
		this.ParticleOnCast = UnityEngine.Object.Instantiate<ParticleSystem>(this.ParticleCastPrefab, base.transform.position + (Vector3)(this.player.Scale * this.shockwaveOffset), Quaternion.identity);
		if (this.ParticleOnCast != null && this.scaleParticleSize)
		{
			this.ParticleOnCast.transform.localScale = this.ParticleCastPrefab.transform.localScale * (float)this.player.Scale;
		}
		if (!string.IsNullOrEmpty(this.AudioToPlayOnCast))
		{
			AudioManager.Get().Play(this.AudioToPlayOnCast);
		}
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("exit"), new Action(this.EmptyExitInfo));
	}

	// Token: 0x0600047D RID: 1149 RVA: 0x00034CE0 File Offset: 0x00032EE0
	private void EmptyExitInfo()
	{
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x0600047E RID: 1150 RVA: 0x00034CFC File Offset: 0x00032EFC
	public override void Init()
	{
	}

	// Token: 0x0600047F RID: 1151 RVA: 0x00034CFE File Offset: 0x00032EFE
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x0400055F RID: 1375
	[SerializeField]
	private AnimationData animData;

	// Token: 0x04000560 RID: 1376
	[SerializeField]
	private GameObject spell;

	// Token: 0x04000561 RID: 1377
	[SerializeField]
	private UnityEvent spellFunc;

	// Token: 0x04000562 RID: 1378
	[SerializeField]
	private Vec2 ExitAbilityOffset;

	// Token: 0x04000563 RID: 1379
	[SerializeField]
	private Vec2 EnterAbilityOffset;

	// Token: 0x04000564 RID: 1380
	[SerializeField]
	private Vec2 shockwaveOffset;

	// Token: 0x04000565 RID: 1381
	[SerializeField]
	private bool offsetParticle;

	// Token: 0x04000566 RID: 1382
	[SerializeField]
	private ParticleSystem ParticleCastPrefab;

	// Token: 0x04000567 RID: 1383
	private ParticleSystem ParticleOnCast;

	// Token: 0x04000568 RID: 1384
	[SerializeField]
	private string AudioToPlayOnCast;

	// Token: 0x04000569 RID: 1385
	[SerializeField]
	private string AudioToPlayOnEnter;

	// Token: 0x0400056A RID: 1386
	private PlayerInfo playerInfo;

	// Token: 0x0400056B RID: 1387
	private SpriteAnimator animator;

	// Token: 0x0400056C RID: 1388
	private SpriteRenderer spriteRen;

	// Token: 0x0400056D RID: 1389
	private PlayerBody body;

	// Token: 0x0400056E RID: 1390
	private Ability ability;

	// Token: 0x0400056F RID: 1391
	private PlayerPhysics physics;

	// Token: 0x04000570 RID: 1392
	private DPhysicsCircle smallCollider;

	// Token: 0x04000571 RID: 1393
	private Player player;

	// Token: 0x04000572 RID: 1394
	public bool scaleParticleSize = true;
}
