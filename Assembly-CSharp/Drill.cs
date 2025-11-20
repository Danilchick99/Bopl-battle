using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200000F RID: 15
public class Drill : MonoUpdatable, IAbilityComponent
{
	// Token: 0x06000055 RID: 85 RVA: 0x000050B8 File Offset: 0x000032B8
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.animator = base.GetComponent<SpriteAnimator>();
		this.hurtbox = base.GetComponent<DPhysicsBox>();
		this.hitboxCombo = base.GetComponent<HitboxCombo>();
		this.burrowParticle = UnityEngine.Object.Instantiate<ParticleSystem>(this.particleSystemPrefab, this.particleSystemPrefab.transform.position, Quaternion.identity);
		this.burrowParticle_child = this.burrowParticle.transform.GetChild(0).GetComponent<ParticleSystem>();
		this.burrowParticle_childchild = this.burrowParticle_child.transform.GetChild(0).GetComponent<ParticleSystem>();
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00005174 File Offset: 0x00003374
	public void ExitAbility(AbilityExitInfo info)
	{
		this.hitboxCombo.SetActiveHitboxes(false);
		ParticleSystem particleSystem = this.burrowParticle;
		if (particleSystem != null)
		{
			particleSystem.Stop();
		}
		info.selfImposedVelocity = this.body.selfImposedVelocity;
		info.externalVelocity = this.body.externalVelocity;
		info.isFacingRight = (Vec2.Dot(this.body.Velocity, Vec2.right) >= 0L);
		this.ability.ExitAbility(info);
	}

	// Token: 0x06000057 RID: 87 RVA: 0x000051F1 File Offset: 0x000033F1
	public override void Init()
	{
	}

	// Token: 0x06000058 RID: 88 RVA: 0x000051F4 File Offset: 0x000033F4
	private void Update()
	{
		if (this.burrowParticle != null)
		{
			this.burrowParticle.transform.position = base.transform.position + base.transform.rotation * this.particleSystemPrefab.transform.position * (float)this.player.Scale;
			this.burrowParticle.transform.rotation = base.transform.rotation;
		}
		this.slimeTrail_dark.enabled = this.isUnderground;
		this.slimeTrail_medium.enabled = this.isUnderground;
		this.slimeTrail_light.enabled = this.isUnderground;
		if (!GameTime.IsTimeStopped() || this.player.isProtectedFromTimeStop)
		{
			if (this.isUnderground)
			{
				AudioManager.Get().PlayOrContinueLoop("drill_underground_loop");
				return;
			}
			if (this.isDrilling)
			{
				AudioManager.Get().PlayOrContinueLoop("drill_loop");
			}
		}
	}

	// Token: 0x06000059 RID: 89 RVA: 0x000052F8 File Offset: 0x000034F8
	public void OnEnterAbility()
	{
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.body.rotation = this.playerInfo.rotation;
		AudioManager.Get().Play("drill_start");
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("enter"), new Action(this.startDrill));
		this.isDrilling = false;
		this.timePassed = Fix.Zero;
		this.isUnderground = false;
		this.body.externalVelocity = this.playerInfo.externalVelocity;
		this.body.selfImposedVelocity = this.playerInfo.selfImposedVelocity;
		this.body.position = this.playerInfo.position + Vec2.ComplexMul(this.onEnterOffset * this.player.Scale, Vec2.MulByNegI(this.playerInfo.upVector));
		this.hurtbox.UpdatePhysicsPositions();
		base.transform.position = (Vector3)this.body.position;
		this.hitboxCombo.SpawnHitboxesIfNotYetSpawned(this.playerInfo.playerId);
		this.hitboxCombo.SetActiveHitboxes(false);
		this.hitboxCombo.UpdateHitBoxPositionsAndScale();
		this.hitboxCombo.SyncPhysicsPosition();
	}

	// Token: 0x0600005A RID: 90 RVA: 0x0000547C File Offset: 0x0000367C
	private void OnDrawGizmos()
	{
		float d = (this.player == null) ? 1f : ((float)this.player.Scale);
		Gizmos.DrawWireCube(base.transform.position + (Vector3)this.drillOffset, (Vector3)this.drillHitbox * 2f * d);
		if (this.isUnderground)
		{
			Vec2 externalVelocity = this.body.externalVelocity;
			Debug.DrawLine(base.transform.position, base.transform.position + (Vector3)externalVelocity, Color.magenta);
		}
	}

	// Token: 0x0600005B RID: 91 RVA: 0x00005524 File Offset: 0x00003724
	private void startDrill()
	{
		this.animator.beginAnim(this.animData.GetAnimation("loop"), null);
		this.isDrilling = true;
		this.hitboxCombo.SetActiveHitboxes(true);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x00005558 File Offset: 0x00003758
	public void OnScaleChanged(Fix scaleMultiplier)
	{
		if (this.burrowParticle != null)
		{
			this.burrowParticle.transform.localScale *= (float)scaleMultiplier;
			this.burrowParticle_child.transform.localScale *= (float)scaleMultiplier;
			this.burrowParticle_childchild.transform.localScale *= (float)scaleMultiplier;
		}
	}

	// Token: 0x0600005D RID: 93 RVA: 0x000055DC File Offset: 0x000037DC
	private void spawnDustCloud(Vector3 pos, Vector3 normal)
	{
		ParticleSystem particleSystem = UnityEngine.Object.Instantiate<ParticleSystem>(this.dustCloudParticlePrefab, base.transform.position, base.transform.rotation);
		particleSystem.transform.position = pos;
		particleSystem.transform.up = normal;
		particleSystem.transform.localScale = particleSystem.transform.localScale * (float)this.player.Scale;
		particleSystem.transform.GetChild(0).localScale = particleSystem.transform.GetChild(0).localScale * (float)this.player.Scale;
		particleSystem.transform.GetChild(0).GetChild(0).localScale = particleSystem.transform.GetChild(0).GetChild(0).localScale * (float)this.player.Scale;
		for (int i = 0; i < this.platformDependentColors.Count; i++)
		{
			if (this.currentPlatformType == PlatformType.slime && this.currentPlatform != null && !this.currentPlatform.IsDestroyed)
			{
				Color color = this.currentPlatform.GetSpriteRenderer().color;
				particleSystem.main.startColor = color;
				ParticleSystem component = particleSystem.transform.GetChild(0).GetComponent<ParticleSystem>();
				component.main.startColor = Color.Lerp(color, Color.black, 0.4f);
				component.transform.GetChild(0).GetComponent<ParticleSystem>().main.startColor = color;
			}
			else if (this.platformDependentColors[i].type == this.currentPlatformType)
			{
				particleSystem.main.startColor = this.platformDependentColors[i].light;
				ParticleSystem component2 = particleSystem.transform.GetChild(0).GetComponent<ParticleSystem>();
				component2.main.startColor = this.platformDependentColors[i].dark;
				component2.transform.GetChild(0).GetComponent<ParticleSystem>().main.startColor = this.platformDependentColors[i].light;
				return;
			}
		}
	}

	// Token: 0x0600005E RID: 94 RVA: 0x00005843 File Offset: 0x00003A43
	private void OnEnable()
	{
		if (this.isUnderground && this.isDrilling && this.burrowParticle != null)
		{
			this.burrowParticle.gameObject.SetActive(true);
			this.burrowParticle.Play();
		}
	}

	// Token: 0x0600005F RID: 95 RVA: 0x00005880 File Offset: 0x00003A80
	private void OnDestroy()
	{
		if (this.burrowParticle != null)
		{
			this.burrowParticle.main.stopAction = ParticleSystemStopAction.Destroy;
			this.burrowParticle.Play();
			this.burrowParticle.Stop();
		}
	}

	// Token: 0x06000060 RID: 96 RVA: 0x000058C5 File Offset: 0x00003AC5
	private void OnDisable()
	{
		if (this.burrowParticle != null)
		{
			this.burrowParticle.Play();
			this.burrowParticle.Stop();
		}
	}

	// Token: 0x06000061 RID: 97 RVA: 0x000058EC File Offset: 0x00003AEC
	public override void UpdateSim(Fix SimDeltaTime)
	{
		SimDeltaTime = GameTime.FixedDeltaTime(this.ability.GetPlayerId(), SimDeltaTime);
		if (!base.gameObject.activeSelf)
		{
			return;
		}
		if (!this.hitboxCombo.AreHitboxesActive() && this.isDrilling)
		{
			this.hitboxCombo.SetActiveHitboxes(true);
		}
		if (SimDeltaTime == Fix.Zero)
		{
			this.hitboxCombo.UpdateHitBoxPositionsAndScale();
			return;
		}
		this.timePassed += SimDeltaTime;
		if (this.timePassed > AchievementHandler.timeInDrillBeforeAcheivementIsAwarded && this.player.IsLocalPlayer)
		{
			AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.StayInDrillFormFor10Seconds);
		}
		Box b = new Box
		{
			center = this.body.position + Vec2.ComplexMul(this.drillOffset * this.player.Scale, this.body.right),
			right = this.body.right * this.drillHitbox.x * this.player.Scale,
			up = this.body.up * this.drillHitbox.y * this.player.Scale,
			inverseExtents = new Vec2(Fix.One / (this.drillHitbox.x * this.player.Scale), Fix.One / (this.drillHitbox.y * this.player.Scale)),
			layer = LayerMask.NameToLayer("Player")
		};
		this.stuckInGround = false;
		int num;
		if (this.isDrilling)
		{
			num = DetPhysics.Get().CollideBox(b, ref Drill.collisionBuffer, this.drillables);
		}
		else
		{
			num = DetPhysics.Get().CollideBox(b, ref Drill.collisionBuffer, this.drillables);
			if (num > 0)
			{
				this.stuckInGround = true;
			}
		}
		if (num > 0)
		{
			FixTransform fixTrans = Drill.collisionBuffer[0].fixTrans;
			StickyRoundedRectangle stickyRoundedRectangle = (fixTrans != null) ? fixTrans.GetComponent<StickyRoundedRectangle>() : null;
			if (stickyRoundedRectangle != null)
			{
				this.currentPlatform = stickyRoundedRectangle;
				this.currentPlatformType = stickyRoundedRectangle.platformType;
			}
		}
		this.player.CustomAimAbilityPosition = this.body.position;
		Vec2 vec = this.player.AimVector();
		if (vec != Vec2.zero)
		{
			Fix y = this.SpeedToRotationSpeed01.Evaluate(Vec2.Magnitude(this.body.selfImposedVelocity));
			Fix angularIncrement = this.isUnderground ? (this.rotationSpeedAir * y * SimDeltaTime) : (this.rotationSpeedAir * SimDeltaTime);
			Vec2 v = Vec2.ApproachNormalizedVector(-this.body.up, vec, angularIncrement);
			this.body.up = -v;
		}
		if (this.stuckInGround)
		{
			this.body.selfImposedVelocity = Vec2.zero;
		}
		bool flag = false;
		if (num > 0 && !this.stuckInGround)
		{
			bool flag2 = this.isUnderground;
			this.isUnderground = true;
			if (!flag2 && this.isUnderground)
			{
				if (Drill.collisionBuffer[0].fixTrans != null)
				{
					StickyRoundedRectangle stickyRoundedRectangle2 = this.currentPlatform;
					if (stickyRoundedRectangle2 != null && Vec2.Dot(stickyRoundedRectangle2.currentNormal(this.body), this.body.up) <= 0L)
					{
						this.exitAbility(false);
						return;
					}
				}
				ParticleSystem particleSystem = this.burrowParticle;
				if (particleSystem != null)
				{
					particleSystem.Play();
				}
				if (Vec2.SqrMagnitude(this.body.selfImposedVelocity) < this.minUndergroundSpeed * this.minUndergroundSpeed)
				{
					this.body.selfImposedVelocity = Vec2.NormalizedSafe(this.body.selfImposedVelocity) * this.minUndergroundSpeed;
				}
				this.body.selfImposedVelocity *= this.EnterGroundSpeedMultiplier;
				this.body.externalVelocity = Vec2.zero;
				if (Vec2.SqrMagnitude(this.body.selfImposedVelocity) > this.minSpeedBeforeDustCloudOnEntry)
				{
					Vector3 normal = -base.transform.up;
					Vector3 pos = base.transform.position - base.transform.up * (this.dustCloudParticlePrefab.transform.position.y + this.particleOffsetOnEntry);
					this.spawnDustCloud(pos, normal);
					AudioManager.Get().Play("drill_underground_enter");
					AudioManager.Get().Play("debris");
				}
			}
			this.timeUnderground += SimDeltaTime;
		}
		else
		{
			if (this.isUnderground)
			{
				this.body.selfImposedVelocity *= this.leaveGroundSpeedMultiplier;
				if (Vec2.SqrMagnitude(this.body.selfImposedVelocity) > this.minSpeedBeforeDustCloud)
				{
					Vector3 up = base.transform.up;
					Vector3 pos2 = base.transform.position + base.transform.up * (this.dustCloudParticlePrefab.transform.position.y * (float)this.player.Scale);
					this.spawnDustCloud(pos2, up);
					AudioManager.Get().Play("drill_underground_exit");
					AudioManager.Get().Play("debris");
				}
				flag = true;
			}
			ParticleSystem particleSystem2 = this.burrowParticle;
			if (particleSystem2 != null)
			{
				particleSystem2.Stop();
			}
			this.isUnderground = false;
		}
		if (this.isUnderground)
		{
			this.body.selfImposedVelocity = -this.body.up * Vec2.Magnitude(this.body.selfImposedVelocity);
			this.body.selfImposedVelocity += -this.body.up * this.drillstr * SimDeltaTime;
		}
		else if (this.body.ropeBody == null || !this.body.ropeBody.enabled)
		{
			if (this.timePassed < this.keepStrongGravitySeconds && this.body.selfImposedVelocity.y < this.maxEarlyFallSpeed)
			{
				this.body.selfImposedVelocity += Vec2.down * this.strongGravity * SimDeltaTime;
			}
			else
			{
				this.body.selfImposedVelocity += Vec2.down * this.gravityStr * SimDeltaTime;
			}
		}
		if (num > 0 && this.currentPlatform != null)
		{
			StickyRoundedRectangle stickyRoundedRectangle3 = this.currentPlatform;
			this.body.position += stickyRoundedRectangle3.VelocityAtPos(this.body.position) * SimDeltaTime;
			if (this.burrowParticle != null)
			{
				for (int i = 0; i < this.platformDependentColors.Count; i++)
				{
					if (stickyRoundedRectangle3.platformType == this.platformDependentColors[i].type)
					{
						this.slimeTrail_dark.color = this.platformDependentColors[i].dark;
						this.slimeTrail_medium.color = this.platformDependentColors[i].medium;
						this.slimeTrail_light.color = this.platformDependentColors[i].light;
						this.burrowParticle.main.startColor = this.platformDependentColors[i].light;
						this.burrowParticle_child.main.startColor = this.platformDependentColors[i].light;
						ParticleSystem.MainModule main = this.burrowParticle_childchild.main;
						Color light = this.platformDependentColors[i].light;
						light.a = main.startColor.color.a;
						main.startColor = light;
						break;
					}
					if (stickyRoundedRectangle3.platformType == PlatformType.slime)
					{
						this.slimeTrail_light.color = stickyRoundedRectangle3.GetSpriteRenderer().color;
						this.slimeTrail_medium.color = Color.Lerp(this.slimeTrail_light.color, Color.black, 0.4f);
						this.slimeTrail_dark.color = Color.Lerp(this.slimeTrail_light.color, Color.black, 0.8f);
						this.burrowParticle.main.startColor = this.slimeTrail_light.color;
						this.burrowParticle_child.main.startColor = this.slimeTrail_light.color;
						ParticleSystem.MainModule main2 = this.burrowParticle_childchild.main;
						Color color = this.slimeTrail_medium.color;
						color.a = main2.startColor.color.a;
						main2.startColor = color;
						break;
					}
				}
			}
		}
		if (this.body.ropeBody != null && this.body.ropeBody.enabled && this.isUnderground)
		{
			this.body.AttachRope(null, this.body.topAttachment);
		}
		if (!this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012) && !this.isUnderground && this.isDrilling)
		{
			if (flag)
			{
				this.exitAbility(false);
				return;
			}
			this.isDrilling = false;
			AudioManager.Get().Play("drill_end");
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("exit"), delegate
			{
				this.exitAbility(true);
			});
		}
		this.hitboxCombo.UpdateHitBoxPositionsAndScale();
	}

	// Token: 0x06000062 RID: 98 RVA: 0x000062F4 File Offset: 0x000044F4
	private void exitAbility(bool useOffset)
	{
		AbilityExitInfo info = default(AbilityExitInfo);
		info.position = this.body.position;
		if (useOffset)
		{
			info.position -= Vec2.ComplexMul(this.onEnterOffset * this.player.Scale, Vec2.MulByNegI(this.body.up));
		}
		this.ExitAbility(info);
	}

	// Token: 0x04000089 RID: 137
	public ParticleSystem particleSystemPrefab;

	// Token: 0x0400008A RID: 138
	public List<Drill.PlatformColors> platformDependentColors;

	// Token: 0x0400008B RID: 139
	[SerializeField]
	private SpriteRenderer slimeTrail_dark;

	// Token: 0x0400008C RID: 140
	[SerializeField]
	private SpriteRenderer slimeTrail_medium;

	// Token: 0x0400008D RID: 141
	[SerializeField]
	private SpriteRenderer slimeTrail_light;

	// Token: 0x0400008E RID: 142
	private ParticleSystem burrowParticle;

	// Token: 0x0400008F RID: 143
	private ParticleSystem burrowParticle_child;

	// Token: 0x04000090 RID: 144
	private ParticleSystem burrowParticle_childchild;

	// Token: 0x04000091 RID: 145
	private PlayerInfo playerInfo;

	// Token: 0x04000092 RID: 146
	private Player player;

	// Token: 0x04000093 RID: 147
	private SpriteRenderer spriteRen;

	// Token: 0x04000094 RID: 148
	private PlayerBody body;

	// Token: 0x04000095 RID: 149
	private Ability ability;

	// Token: 0x04000096 RID: 150
	private SpriteAnimator animator;

	// Token: 0x04000097 RID: 151
	private DPhysicsBox hurtbox;

	// Token: 0x04000098 RID: 152
	private HitboxCombo hitboxCombo;

	// Token: 0x04000099 RID: 153
	public ParticleSystem dustCloudParticlePrefab;

	// Token: 0x0400009A RID: 154
	public AnimationData animData;

	// Token: 0x0400009B RID: 155
	public Vec2 drillOffset;

	// Token: 0x0400009C RID: 156
	public Vec2 drillHitbox;

	// Token: 0x0400009D RID: 157
	private bool isDrilling;

	// Token: 0x0400009E RID: 158
	private static PhysicsParent[] collisionBuffer = new PhysicsParent[1];

	// Token: 0x0400009F RID: 159
	public LayerMask drillables;

	// Token: 0x040000A0 RID: 160
	private bool isUnderground;

	// Token: 0x040000A1 RID: 161
	private bool stuckInGround;

	// Token: 0x040000A2 RID: 162
	private Fix timeUnderground;

	// Token: 0x040000A3 RID: 163
	public Fix gravityStr;

	// Token: 0x040000A4 RID: 164
	public Fix drillstr;

	// Token: 0x040000A5 RID: 165
	public Fix rotationSpeed;

	// Token: 0x040000A6 RID: 166
	public Fix rotationSpeedAir;

	// Token: 0x040000A7 RID: 167
	public Fix leaveGroundSpeedMultiplier = Fix.One;

	// Token: 0x040000A8 RID: 168
	public Fix EnterGroundSpeedMultiplier = Fix.One;

	// Token: 0x040000A9 RID: 169
	public AnimationCurveFixed SpeedToRotationSpeed01;

	// Token: 0x040000AA RID: 170
	public Fix minSpeedBeforeDustCloud;

	// Token: 0x040000AB RID: 171
	public Fix minSpeedBeforeDustCloudOnEntry;

	// Token: 0x040000AC RID: 172
	public float particleOffsetOnEntry;

	// Token: 0x040000AD RID: 173
	public Vec2 onEnterOffset;

	// Token: 0x040000AE RID: 174
	public Fix minUndergroundSpeed;

	// Token: 0x040000AF RID: 175
	private PlatformType currentPlatformType;

	// Token: 0x040000B0 RID: 176
	private StickyRoundedRectangle currentPlatform;

	// Token: 0x040000B1 RID: 177
	private Fix timePassed;

	// Token: 0x040000B2 RID: 178
	public Fix keepStrongGravitySeconds;

	// Token: 0x040000B3 RID: 179
	public Fix strongGravity;

	// Token: 0x040000B4 RID: 180
	public Fix maxEarlyFallSpeed;

	// Token: 0x02000179 RID: 377
	[Serializable]
	public struct PlatformColors
	{
		// Token: 0x04000F72 RID: 3954
		public PlatformType type;

		// Token: 0x04000F73 RID: 3955
		public Color dark;

		// Token: 0x04000F74 RID: 3956
		public Color medium;

		// Token: 0x04000F75 RID: 3957
		public Color light;
	}
}
