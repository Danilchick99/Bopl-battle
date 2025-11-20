using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000061 RID: 97
public class CastSpell : MonoUpdatable, IAbilityComponent
{
	// Token: 0x060003C6 RID: 966 RVA: 0x00029CFF File Offset: 0x00027EFF
	public override void Init()
	{
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x00029D01 File Offset: 0x00027F01
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x060003C8 RID: 968 RVA: 0x00029D04 File Offset: 0x00027F04
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.playerCol = base.GetComponent<PlayerCollision>();
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.bigCollider = base.GetComponent<DPhysicsCircle>();
		this.shakeCam = UnityEngine.Object.FindObjectOfType<ShakableCamera>();
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x060003C9 RID: 969 RVA: 0x00029D84 File Offset: 0x00027F84
	public void OnEnterAbility()
	{
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.bigCollider.UpdatePhysicsPositions();
		this.body.selfImposedVelocity = Vec2.zero;
		this.body.externalVelocity = Vec2.zero;
		this.timeSinceActivation = Fix.Zero;
		this.positionOnEntry = this.fixTrans.position;
		if (this.playerInfo.isGrounded)
		{
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("idleToFall"), new Action(this.BeginChanneling));
		}
		else
		{
			this.BeginChanneling();
		}
		this.hasFired = false;
		this.isCastingSpell = false;
		this.hasStartedUnstable = false;
	}

	// Token: 0x060003CA RID: 970 RVA: 0x00029E7C File Offset: 0x0002807C
	private void BeginChanneling()
	{
		this.physics.UnGround(true, false);
		this.body.rotation = Fix.Zero;
		this.physics.gravity_modifier = Fix.Zero;
		this.Aura.gameObject.SetActive(true);
		this.Aura.RestartEffects();
		this.animator.beginAnimThenPlayAnim(this.animData.GetAnimation("fallToLoop"), this.animData.GetAnimation("loop"));
	}

	// Token: 0x060003CB RID: 971 RVA: 0x00029F00 File Offset: 0x00028100
	private void ExitAbility()
	{
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x060003CC RID: 972 RVA: 0x00029F1C File Offset: 0x0002811C
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		if (this.player.RumbleState == Rumble.BuildTension)
		{
			this.player.Rumble(Rumble.None);
		}
		this.body.rotation = Fix.Zero;
		this.Aura.gameObject.SetActive(false);
		this.physics.UnGround(true, false);
		exitInfo.groundedSpeed = this.physics.groundedSpeed;
		exitInfo.isGrounded = this.physics.IsGrounded();
		exitInfo.position = this.body.position + this.ExitAbilityOffset * this.player.Scale;
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.externalVelocity = Vec2.zero;
		exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
		exitInfo.groundedLocalPosition = this.physics.LocalPlatformPos;
		exitInfo.radius = this.physics.radius;
		exitInfo.lastSprite = null;
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x060003CD RID: 973 RVA: 0x0002A02C File Offset: 0x0002822C
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (this.physics.IsGrounded() && this.physics.getAttachedGround() != null && !this.physics.getAttachedGround().IsDestroyed)
		{
			this.physics.MoveAlongCurrentPlatForm(simDeltaTime);
		}
		else
		{
			if (GameTime.IsTimeStopped() && !this.player.isProtectedFromTimeStop)
			{
				return;
			}
			int num = DetPhysics.Get().CircleCastAll(this.fixTrans.position, this.bigCollider.radius, this.platformPushLayerMask, ref this.circleCastResults);
			if (num > 0)
			{
				for (int i = 0; i < num; i++)
				{
					ref PhysicsParent ptr = this.circleCastResults[i];
					DetPhysics detPhysics = DetPhysics.Get();
					if (ptr.monobehaviourCollider.shape == Shape.RoundedRect)
					{
						int num2 = detPhysics.circles.ColliderIndex(this.bigCollider.pp.instanceId);
						int num3 = detPhysics.roundedRects.ColliderIndex(this.circleCastResults[i].instanceId);
						CollisionManifold collisionManifold = default(CollisionManifold);
						if (PhysTools.CollisionTest(detPhysics.circles.colliders[num2], detPhysics.roundedRects.colliders[num3], ref collisionManifold))
						{
							this.body.AddForce(-collisionManifold.normal * collisionManifold.penetration * this.inverseMass);
						}
					}
				}
			}
			num = DetPhysics.Get().CircleCastAll(this.fixTrans.position, this.bigCollider.radius, this.squishLayerMask, ref this.circleCastResults);
			if (num >= 2)
			{
				for (int j = 0; j < num; j++)
				{
					PhysicsParent physicsParent = this.circleCastResults[j];
					DetPhysics detPhysics2 = DetPhysics.Get();
					bool flag = false;
					switch (physicsParent.monobehaviourCollider.shape)
					{
					case Shape.Circle:
						flag = detPhysics2.circles.colliders[detPhysics2.circles.ColliderIndex(physicsParent.instanceId)].OverlapPoint(this.fixTrans.position);
						break;
					case Shape.Box:
						flag = detPhysics2.boxes.colliders[detPhysics2.boxes.ColliderIndex(physicsParent.instanceId)].OverlapPoint(this.fixTrans.position);
						break;
					case Shape.RoundedRect:
						flag = detPhysics2.roundedRects.colliders[detPhysics2.roundedRects.ColliderIndex(physicsParent.instanceId)].OverlapPoint(this.fixTrans.position);
						break;
					}
					if (flag)
					{
						this.playerCol.killPlayer(Constants.ENVIRONMENTAL_PLAYER_ID, true, true, CauseOfDeath.Squished);
						return;
					}
				}
			}
			this.body.selfImposedVelocity *= this.airResistance01;
			this.body.externalVelocity *= this.airResistance01;
			if (Vec2.SqrMagnitude(this.body.Velocity) > (Fix)35L)
			{
				this.body.selfImposedVelocity *= this.airResistance01;
				this.body.externalVelocity *= this.airResistance01;
			}
		}
		this.timeSinceActivation += GameTime.FixedDeltaTime(this.playerInfo.playerId, simDeltaTime);
		if (!this.isCastingSpell && (!this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012) || this.timeSinceActivation > this.castTime))
		{
			this.hasFired = (this.timeSinceActivation > this.castTime);
			if (!this.hasFired)
			{
				this.Aura.CancelEffect();
				this.Aura.gameObject.SetActive(false);
				this.ExitAbility();
				return;
			}
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("castSpell"), new Action(this.Cast));
			this.isCastingSpell = true;
		}
		if (this.timeSinceActivation >= this.castTime - (Fix)2f && !this.hasStartedUnstable)
		{
			this.Aura.StartUnstableAnimation(true);
			this.hasStartedUnstable = true;
			this.player.Rumble(Rumble.BuildTension);
		}
		this.shakeCam.GetTrauma();
		this.shakeCam.AddMinTrauma(this.cameraShake.Evaluate((float)this.timeSinceActivation / (float)this.castTime));
	}

	// Token: 0x060003CE RID: 974 RVA: 0x0002A4B8 File Offset: 0x000286B8
	private void Update()
	{
		if (this.affectMusicVolume)
		{
			AudioManager.Get().FadeOutMusicTick(this.musicFadeStrength);
		}
		if (GameTime.IsTimeStopped() && !this.player.isProtectedFromTimeStop)
		{
			return;
		}
		AudioManager.Get().PlayOrContinueLoop(this.soundLoopOnEntry);
	}

	// Token: 0x060003CF RID: 975 RVA: 0x0002A4F8 File Offset: 0x000286F8
	private void Cast()
	{
		if (this.onlyCastableOnce)
		{
			this.ability.isCastable = false;
		}
		if (this.player.RumbleState == Rumble.BuildTension)
		{
			this.player.Rumble(Rumble.None);
		}
		AudioManager.Get().Play(this.soundEffectOnCast);
		if (this.spell != null)
		{
			GameObject gameObject = FixTransform.InstantiateFixed(this.spell, this.fixTrans.position + this.centerOffset * this.fixTrans.Scale);
			IPlayerIdHolder component = gameObject.GetComponent<IPlayerIdHolder>();
			if (component != null)
			{
				component.SetPlayerId(this.playerInfo.playerId);
			}
			BlackHole component2 = gameObject.GetComponent<BlackHole>();
			if (component2 != null)
			{
				component2.OwnerId = this.playerInfo.playerId;
			}
		}
		this.Aura.ExitEffect();
		this.Aura.gameObject.SetActive(false);
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("easeOutSpellCast"), new Action(this.ExitAbility));
	}

	// Token: 0x040003D8 RID: 984
	[SerializeField]
	private AnimationData animData;

	// Token: 0x040003D9 RID: 985
	[SerializeField]
	private DarknessAura Aura;

	// Token: 0x040003DA RID: 986
	[SerializeField]
	private Fix castTime;

	// Token: 0x040003DB RID: 987
	[SerializeField]
	private GameObject spell;

	// Token: 0x040003DC RID: 988
	[SerializeField]
	private Vec2 centerOffset;

	// Token: 0x040003DD RID: 989
	[SerializeField]
	private Vec2 ExitAbilityOffset;

	// Token: 0x040003DE RID: 990
	[SerializeField]
	private bool affectMusicVolume;

	// Token: 0x040003DF RID: 991
	[SerializeField]
	private Fix timeBeforeMuted;

	// Token: 0x040003E0 RID: 992
	[SerializeField]
	private AnimationCurve cameraShake;

	// Token: 0x040003E1 RID: 993
	[SerializeField]
	private Fix OscillateAmplitude = (Fix)0.2f;

	// Token: 0x040003E2 RID: 994
	[SerializeField]
	private Fix OscillateFrequency = (Fix)3L;

	// Token: 0x040003E3 RID: 995
	[SerializeField]
	private string soundEffectOnCast;

	// Token: 0x040003E4 RID: 996
	[SerializeField]
	private Fix delayBeforeOnCastSoundEffect = Fix.Zero;

	// Token: 0x040003E5 RID: 997
	[SerializeField]
	private string soundLoopOnEntry;

	// Token: 0x040003E6 RID: 998
	[SerializeField]
	private float musicFadeStrength = 0.5f;

	// Token: 0x040003E7 RID: 999
	[SerializeField]
	private Fix delayBeforeMusicFadeIn = Fix.Zero;

	// Token: 0x040003E8 RID: 1000
	[SerializeField]
	private bool onlyCastableOnce;

	// Token: 0x040003E9 RID: 1001
	private PlayerInfo playerInfo;

	// Token: 0x040003EA RID: 1002
	private bool hasFired;

	// Token: 0x040003EB RID: 1003
	private bool isCastingSpell;

	// Token: 0x040003EC RID: 1004
	private Fix timeSinceActivation = Fix.Zero;

	// Token: 0x040003ED RID: 1005
	private SpriteAnimator animator;

	// Token: 0x040003EE RID: 1006
	private SpriteRenderer spriteRen;

	// Token: 0x040003EF RID: 1007
	private PlayerBody body;

	// Token: 0x040003F0 RID: 1008
	private Ability ability;

	// Token: 0x040003F1 RID: 1009
	private PlayerPhysics physics;

	// Token: 0x040003F2 RID: 1010
	private DPhysicsCircle bigCollider;

	// Token: 0x040003F3 RID: 1011
	private ShakableCamera shakeCam;

	// Token: 0x040003F4 RID: 1012
	private FixTransform fixTrans;

	// Token: 0x040003F5 RID: 1013
	private PlayerCollision playerCol;

	// Token: 0x040003F6 RID: 1014
	private Vec2 positionOnEntry;

	// Token: 0x040003F7 RID: 1015
	private bool hasPlayedSound;

	// Token: 0x040003F8 RID: 1016
	private Player player;

	// Token: 0x040003F9 RID: 1017
	public LayerMask platformPushLayerMask;

	// Token: 0x040003FA RID: 1018
	public LayerMask squishLayerMask;

	// Token: 0x040003FB RID: 1019
	public Fix pushOutOfPlatformsSpeed = Fix.One;

	// Token: 0x040003FC RID: 1020
	public Fix airResistance01 = Fix.One;

	// Token: 0x040003FD RID: 1021
	private PhysicsParent[] circleCastResults = new PhysicsParent[5];

	// Token: 0x040003FE RID: 1022
	public Fix inverseMass;

	// Token: 0x040003FF RID: 1023
	private bool hasStartedUnstable;
}
