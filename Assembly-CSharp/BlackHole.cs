using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200005D RID: 93
public class BlackHole : MonoUpdatable, ICollisionCallback
{
	// Token: 0x1700005E RID: 94
	// (get) Token: 0x06000388 RID: 904 RVA: 0x000269A5 File Offset: 0x00024BA5
	// (set) Token: 0x06000389 RID: 905 RVA: 0x000269AD File Offset: 0x00024BAD
	public int OwnerId
	{
		get
		{
			return this.ownerId;
		}
		set
		{
			this.ownerId = value;
		}
	}

	// Token: 0x0600038A RID: 906 RVA: 0x000269B6 File Offset: 0x00024BB6
	public void Hold(MagnetGun holder, int ticks)
	{
		this.magnetGunHolder = null;
		this.holdForTicks = (long)ticks;
	}

	// Token: 0x0600038B RID: 907 RVA: 0x000269C8 File Offset: 0x00024BC8
	private void Update()
	{
		if (this.forceArrow == null)
		{
			return;
		}
		if (GameTime.IsTimeStopped())
		{
			this.forceArrow.gameObject.SetActive(true);
		}
		if (this.forceArrow.gameObject.activeSelf)
		{
			if (GameTime.IsTimeStopped() && this.dCircle.initHasBeenCalled && !GameSessionHandler.GameIsPaused)
			{
				this.forceArrow.SetForce((Vector2)this.velocity);
				return;
			}
			this.forceArrow.gameObject.SetActive(false);
		}
	}

	// Token: 0x0600038C RID: 908 RVA: 0x00026A54 File Offset: 0x00024C54
	private void Awake()
	{
		if (this.ForceArrowPrefab != null)
		{
			this.forceArrow = UnityEngine.Object.Instantiate<ForceArrow>(this.ForceArrowPrefab, base.transform.position, Quaternion.identity, base.transform);
		}
		Updater.RegisterUpdatable(this);
		this.mass = this.startingMass;
		BlackHole.wallLayer = LayerMask.NameToLayer("wall");
		BlackHole.projectileLayer = LayerMask.NameToLayer("Projectile");
		BlackHole.itemLayer = LayerMask.NameToLayer("item");
		BlackHole.affectorLayer = LayerMask.NameToLayer("RigidBodyAffector");
		BlackHole.playerLayer = LayerMask.NameToLayer("Player");
		BlackHole.abilityLayer = LayerMask.NameToLayer("Ability");
		BlackHole.orbLayer = LayerMask.NameToLayer("orb");
		BlackHole.spellLayer = LayerMask.NameToLayer("spell");
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.dCircle = base.GetComponent<DPhysicsCircle>();
		this.startRadius = this.dCircle.GetStartRadius();
		this.dCircle.RegisterCollisionCallback(this);
	}

	// Token: 0x0600038D RID: 909 RVA: 0x00026B58 File Offset: 0x00024D58
	public override void Init()
	{
		BlackHole.BlackHoleIndex++;
		this.spriteRen.sortingOrder = -1000 + BlackHole.BlackHoleIndex;
		this.prevTargetSize = (Fix)0.1f;
		this.targetSize = (Fix)100L;
		this.updateTargetSize();
		this.timeSinceLastGrowth = Fix.Zero;
		this.UpdateSize();
		this.dCircle.ManualInit();
	}

	// Token: 0x0600038E RID: 910 RVA: 0x00026BC8 File Offset: 0x00024DC8
	public static void OnNewLevel()
	{
		BlackHole.BlackHoleIndex = 0;
	}

	// Token: 0x0600038F RID: 911 RVA: 0x00026BD0 File Offset: 0x00024DD0
	private Fix UnClampedLerp(Fix a, Fix b, Fix t)
	{
		return a * (Fix.One - t) + b * t;
	}

	// Token: 0x06000390 RID: 912 RVA: 0x00026BF0 File Offset: 0x00024DF0
	private bool UpdateSize()
	{
		Fix fix = this.SizeGrowthAnim.Evaluate(this.timeSinceLastGrowth);
		fix = this.UnClampedLerp(this.prevTargetSize, this.targetSize, fix);
		fix = Fix.Max(fix, this.minSize);
		base.transform.localScale = new Vector3((float)fix, (float)fix, 1f);
		Fix y = this.startRadius * (Fix)0.01f;
		if (fix * y < this.minSize)
		{
			return true;
		}
		this.dCircle.radius = Fix.Max(fix * y, this.minSize);
		return false;
	}

	// Token: 0x06000391 RID: 913 RVA: 0x00026C9D File Offset: 0x00024E9D
	private bool TooCloseToCenter(CollisionInformation collision)
	{
		return collision.collider.OverlapPoint(this.dCircle.position);
	}

	// Token: 0x06000392 RID: 914 RVA: 0x00026CB8 File Offset: 0x00024EB8
	public void GrowIncrementally(Fix growth)
	{
		Fix x = this.mass;
		this.mass += growth;
		if (this.mass > 800L)
		{
			AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.CreateAVeryBigBlackHole);
		}
		if (this.mass < 0L)
		{
			AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.CreateAWhiteHole);
		}
		if (this.mass != Fix.Zero)
		{
			this.velocity = Vec2.NormalizedSafe(this.velocity) * Fix.Sqrt(Fix.Abs(x * Vec2.SqrMagnitude(this.velocity) / this.mass));
		}
		this.updateTargetSize();
	}

	// Token: 0x06000393 RID: 915 RVA: 0x00026D62 File Offset: 0x00024F62
	public Fix GetMass()
	{
		return this.mass;
	}

	// Token: 0x06000394 RID: 916 RVA: 0x00026D6C File Offset: 0x00024F6C
	public void SetMass(Fix newMass)
	{
		Fix x = this.mass;
		this.mass = newMass;
		if (this.mass != Fix.Zero)
		{
			this.velocity = Vec2.NormalizedSafe(this.velocity) * Fix.Sqrt(Fix.Abs(x * Vec2.SqrMagnitude(this.velocity) / this.mass));
		}
		this.updateTargetSize();
	}

	// Token: 0x06000395 RID: 917 RVA: 0x00026DDC File Offset: 0x00024FDC
	public void Grow(Fix inverseMass, Fix extra)
	{
		Fix x = Fix.One / inverseMass;
		AudioManager.Get().Play("blackHoleSuck");
		Fix x2 = this.mass;
		this.mass += x + this.baseGrowth + extra;
		if (this.mass > 800L)
		{
			AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.CreateAVeryBigBlackHole);
		}
		if (this.mass < 0L)
		{
			AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.CreateAWhiteHole);
		}
		if (this.mass != Fix.Zero)
		{
			this.velocity = Vec2.NormalizedSafe(this.velocity) * Fix.Sqrt(Fix.Abs(x2 * Vec2.SqrMagnitude(this.velocity) / this.mass));
		}
		this.updateTargetSize();
		this.timeSinceLastGrowth = Fix.Zero;
	}

	// Token: 0x06000396 RID: 918 RVA: 0x00026EBD File Offset: 0x000250BD
	private void updateTargetSize()
	{
		this.prevTargetSize = this.targetSize;
		this.targetSize = (Fix)100L + Fix.Abs(this.mass) * this.growth;
	}

	// Token: 0x06000397 RID: 919 RVA: 0x00026EF4 File Offset: 0x000250F4
	private Fix GravityForce(int layer, Fix inverseMass, FixTransform fixTrans)
	{
		Fix y = Fix.One / inverseMass;
		Fix fix = this.G * y * this.mass;
		if (layer == BlackHole.wallLayer)
		{
			bool flag = false;
			if (fixTrans != null && !fixTrans.IsDestroyed)
			{
				AnimateVelocity component = fixTrans.GetComponent<AnimateVelocity>();
				flag = (component != null && component.isBeingControlled);
			}
			if (flag)
			{
				fix *= this.platformMultiplier;
			}
		}
		return fix;
	}

	// Token: 0x06000398 RID: 920 RVA: 0x00026F6C File Offset: 0x0002516C
	public override void UpdateSim(Fix deltaTime)
	{
		this.timeSinceLastGrowth += (GameTime.IsTimeStopped() ? Fix.Zero : deltaTime);
		this.UpdateSize();
		float b = -Mathf.Clamp((float)this.mass, -1f, 1f);
		this.currentMassDist = Mathf.Lerp(this.currentMassDist, b, (float)deltaTime * this.distortionAnimationSpeed);
		if (this.mass < 0L)
		{
			this.spriteRen.color = this.whiteHoleColor;
			this.spriteRen.material.SetFloat(this.holeBrightnessId, 1f);
			this.spriteRen.material.SetFloat(this.distortionId, this.currentMassDist);
			if (this.OnEatParticle != null && this.OnEatParticle.isPlaying)
			{
				this.OnEatParticle.Stop();
			}
		}
		else
		{
			this.spriteRen.color = this.blackHoleColor;
			this.spriteRen.material.SetFloat(this.holeBrightnessId, 0f);
			this.spriteRen.material.SetFloat(this.distortionId, this.currentMassDist);
		}
		for (int i = this.onEatParticles.Count - 1; i >= 0; i--)
		{
			if (this.onEatParticles[i] == null)
			{
				this.onEatParticles.RemoveAt(i);
			}
			else
			{
				ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = this.onEatParticles[i].velocityOverLifetime;
				Vector2 vector = base.transform.position - this.onEatParticles[i].transform.position;
				velocityOverLifetime.orbitalOffsetX = vector.x / this.onEatParticles[i].transform.localScale.x;
				velocityOverLifetime.orbitalOffsetY = vector.y / this.onEatParticles[i].transform.localScale.y;
			}
		}
		if (GameTime.IsTimeStopped())
		{
			return;
		}
		if (this.magnetGunHolder != null && !this.magnetGunHolder.IsDestroyed)
		{
			this.holdForTicks -= 1L;
			if (this.holdForTicks <= 0L)
			{
				this.magnetGunHolder = null;
			}
		}
		this.dCircle.position += this.velocity * deltaTime;
		this.velocity *= this.drag01;
		DetPhysics detPhysics = DetPhysics.Get();
		for (int j = 0; j < detPhysics.circles.Length; j++)
		{
			IPhysicsCollider monobehaviourCollider = detPhysics.circles.physicsParents[j].monobehaviourCollider;
			if (monobehaviourCollider != null && !monobehaviourCollider.IsDestroyed && DetPhysics.IsActive(detPhysics.circles.physicsParents[j]) && detPhysics.circles.physicsParents[j].instanceId != base.gameObject.GetInstanceID())
			{
				Vec2 v = this.dCircle.position - detPhysics.circles.colliders[j].center;
				Fix fix = Vec2.SqrMagnitude(v);
				Fix s = this.GravityForce(detPhysics.circles.colliders[j].layer, detPhysics.circles.physicsBodies[j].inverseMass, detPhysics.circles.physicsParents[j].fixTrans);
				if (!(fix == 0L))
				{
					fix = Fix.Sqrt(fix);
					if (!(fix >= this.dCircle.radius * this.influenceRadiusMultiplier))
					{
						Fix fix2 = fix * fix * fix;
						if (!(fix2 == 0L))
						{
							Vec2 u = v * s / fix2;
							if (detPhysics.circles.colliders[j].layer == BlackHole.orbLayer)
							{
								Orb.OrbType orbType = detPhysics.circles.physicsParents[j].fixTrans.GetComponent<Orb>().orbType;
								if (orbType == Orb.OrbType.shrink)
								{
									goto IL_482;
								}
								if (orbType == Orb.OrbType.grow)
								{
									goto IL_482;
								}
							}
							else if (detPhysics.circles.colliders[j].layer == BlackHole.spellLayer)
							{
								goto IL_482;
							}
							PhysicsBody[] physicsBodies = detPhysics.circles.physicsBodies;
							int num = j;
							physicsBodies[num].force = physicsBodies[num].force + u;
						}
					}
				}
			}
			IL_482:;
		}
		for (int k = 0; k < detPhysics.boxes.Length; k++)
		{
			IPhysicsCollider monobehaviourCollider2 = detPhysics.boxes.physicsParents[k].monobehaviourCollider;
			if (monobehaviourCollider2 != null && !monobehaviourCollider2.IsDestroyed && DetPhysics.IsActive(detPhysics.boxes.physicsParents[k]))
			{
				Vec2 v2 = this.dCircle.position - detPhysics.boxes.colliders[k].center;
				Fix fix3 = Vec2.SqrMagnitude(v2);
				Fix s2 = this.GravityForce(detPhysics.boxes.colliders[k].layer, detPhysics.boxes.physicsBodies[k].inverseMass, detPhysics.boxes.physicsParents[k].fixTrans);
				if (!(fix3 == 0L))
				{
					fix3 = Fix.Sqrt(fix3);
					if (!(fix3 >= this.dCircle.radius * this.influenceRadiusMultiplier))
					{
						Fix fix4 = fix3 * fix3 * fix3;
						if (!(fix4 == 0L))
						{
							Vec2 vec = v2 * s2 / fix4;
							PhysicsBody[] physicsBodies2 = detPhysics.boxes.physicsBodies;
							int num2 = k;
							physicsBodies2[num2].force = physicsBodies2[num2].force + vec;
							if (detPhysics.boxes.colliders[k].layer == BlackHole.playerLayer || detPhysics.boxes.colliders[k].layer == BlackHole.abilityLayer)
							{
								PlayerPhysics component = detPhysics.boxes.physicsParents[k].fixTrans.GetComponent<PlayerPhysics>();
								if (component != null)
								{
									component.AddForce(-vec * this.playerForce);
								}
								else
								{
									PlayerBody component2 = detPhysics.boxes.physicsParents[k].fixTrans.GetComponent<PlayerBody>();
									if (component2 != null)
									{
										component2.AddForce(-vec * this.playerForce);
									}
								}
							}
						}
					}
				}
			}
		}
		for (int l = 0; l < detPhysics.roundedRects.Length; l++)
		{
			IPhysicsCollider monobehaviourCollider3 = detPhysics.roundedRects.physicsParents[l].monobehaviourCollider;
			if (monobehaviourCollider3 != null && !monobehaviourCollider3.IsDestroyed && DetPhysics.IsActive(detPhysics.roundedRects.physicsParents[l]))
			{
				Vec2 v3 = this.dCircle.position - detPhysics.roundedRects.colliders[l].box.center;
				Fix fix5 = Vec2.SqrMagnitude(v3);
				Fix s3 = this.GravityForce(detPhysics.roundedRects.colliders[l].layer, detPhysics.roundedRects.physicsBodies[l].inverseMass, detPhysics.roundedRects.physicsParents[l].fixTrans);
				if (!(fix5 == 0L) && (!(fix5 >= this.dCircle.radius * this.influenceRadiusMultiplier) || !this.dCircle.gameObject.CompareTag("boulder")))
				{
					fix5 = Fix.Sqrt(fix5);
					Fix fix6 = fix5 * fix5 * fix5;
					if (!(fix6 == 0L))
					{
						Vec2 u2 = v3 * s3 / fix6;
						PhysicsBody[] physicsBodies3 = detPhysics.roundedRects.physicsBodies;
						int num3 = l;
						physicsBodies3[num3].force = physicsBodies3[num3].force + u2;
					}
				}
			}
		}
	}

	// Token: 0x06000399 RID: 921 RVA: 0x000277D7 File Offset: 0x000259D7
	public void AddForce(Vec2 force)
	{
		this.velocity += force / this.mass;
	}

	// Token: 0x0600039A RID: 922 RVA: 0x000277F6 File Offset: 0x000259F6
	public void AddForceLessMassInfluence(Vec2 force)
	{
		this.velocity += (Fix)((long)Fix.Sign2(this.mass)) * force / Fix.Sqrt(Fix.Abs(this.mass));
	}

	// Token: 0x0600039B RID: 923 RVA: 0x00027838 File Offset: 0x00025A38
	public void OnCollide(CollisionInformation collision)
	{
		if (this.mass < 0L)
		{
			return;
		}
		if (collision.layer == BlackHole.affectorLayer)
		{
			BlackHole component = collision.colliderPP.fixTrans.GetComponent<BlackHole>();
			if ((component.mass == this.mass && this.spriteRen.sortingOrder > component.spriteRen.sortingOrder) || this.mass > component.mass)
			{
				this.Grow(collision.colliderPP.monobehaviourCollider.inverseMass, this.ExtraBlackHoleMergeGrowth);
				Updater.DestroyFix(collision.colliderPP.fixTrans.gameObject);
				this.OnEatParticle.Stop();
				return;
			}
		}
		else if (collision.layer == BlackHole.playerLayer)
		{
			PlayerCollision component2 = collision.colliderPP.fixTrans.gameObject.GetComponent<PlayerCollision>();
			this.Grow(collision.colliderPP.monobehaviourCollider.inverseMass, Fix.Zero);
			this.OnEatParticle.Stop();
			SpriteRenderer spriteRenderer;
			if (collision.colliderPP.fixTrans.CompareTag("Player"))
			{
				spriteRenderer = collision.colliderPP.fixTrans.GetComponentInChildren<SlimeController>().GetPlayerSprite();
			}
			else
			{
				spriteRenderer = collision.colliderPP.fixTrans.GetComponent<SpriteRenderer>();
			}
			if (spriteRenderer != null)
			{
				this.SpawnParticle(spriteRenderer);
			}
			if (component2 != null)
			{
				Ability component3 = collision.colliderPP.fixTrans.GetComponent<Ability>();
				if (component3 != null)
				{
					FixTransform component4 = component3.GetComponent<FixTransform>();
					component3.ExitAbility(new AbilityExitInfo
					{
						position = component4.position,
						isDead = true,
						killerId = this.ownerId
					});
					return;
				}
				component2.killPlayer(this.OwnerId, false, true, CauseOfDeath.Other);
				return;
			}
			else
			{
				Ability component5 = collision.colliderPP.fixTrans.gameObject.GetComponent<Ability>();
				if (component5 != null)
				{
					component5.GetComponent<FixTransform>();
				}
				if (component5 != null)
				{
					component5.ExitAbility(new AbilityExitInfo
					{
						position = component5.GetComponent<FixTransform>().position,
						isDead = true,
						killerId = this.OwnerId,
						isGrounded = false
					});
					return;
				}
			}
		}
		else if (collision.layer == LayerMask.NameToLayer("wall"))
		{
			if (this.TooCloseToCenter(collision))
			{
				SpriteRenderer component6 = collision.colliderPP.fixTrans.GetComponent<SpriteRenderer>();
				if (component6 != null)
				{
					if (component6.CompareTag("ResizablePlatform"))
					{
						DPhysicsRoundedRect component7 = component6.GetComponent<DPhysicsRoundedRect>();
						Vec2 vec = component7.CalcExtents();
						ParticleSystem particleSystem = UnityEngine.Object.Instantiate<ParticleSystem>(this.OnEatParticlePrefab, component6.transform.position, Quaternion.identity);
						ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = particleSystem.velocityOverLifetime;
						ParticleSystem.ShapeModule shape = particleSystem.shape;
						shape.shapeType = ParticleSystemShapeType.Rectangle;
						float x = (float)vec.x * 2f + (float)component7.radius * Mathf.Sqrt(2f);
						float y = (float)vec.y * 2f + (float)component7.radius * Mathf.Sqrt(2f);
						shape.scale = new Vector3(x, y, 1f);
						shape.rotation = component6.transform.rotation.eulerAngles;
						Vector2 vector = base.transform.position - particleSystem.transform.position;
						velocityOverLifetime.orbitalOffsetX = vector.x;
						velocityOverLifetime.orbitalOffsetY = vector.y;
					}
					else
					{
						this.SpawnParticle(component6);
					}
				}
				this.Grow(collision.colliderPP.monobehaviourCollider.inverseMass, Fix.Zero);
				Updater.DestroyFix(collision.colliderPP.fixTrans.gameObject);
				this.OnEatParticle.Stop();
				return;
			}
			if (!this.OnEatParticle.isPlaying)
			{
				this.OnEatParticle.Play();
				return;
			}
		}
		else
		{
			if (collision.layer == BlackHole.orbLayer)
			{
				Orb.OrbType orbType = collision.colliderPP.fixTrans.GetComponent<Orb>().orbType;
				if (orbType == Orb.OrbType.shrink || orbType == Orb.OrbType.grow || orbType == Orb.OrbType.blink)
				{
					return;
				}
			}
			if (collision.colliderPP.monobehaviourCollider.inverseMass > Fix.Zero)
			{
				SpriteRenderer component8 = collision.colliderPP.fixTrans.GetComponent<SpriteRenderer>();
				if (component8 != null)
				{
					this.SpawnParticle(component8);
				}
				this.Grow(collision.colliderPP.monobehaviourCollider.inverseMass, Fix.Zero);
				Updater.DestroyFix(collision.colliderPP.fixTrans.gameObject);
				this.OnEatParticle.Stop();
			}
		}
	}

	// Token: 0x0600039C RID: 924 RVA: 0x00027CEC File Offset: 0x00025EEC
	private void SpawnParticle(SpriteRenderer ren)
	{
		float constant = Mathf.Min(4f * ren.sprite.bounds.extents.x * ren.sprite.bounds.extents.y * this.particlesPerArea, 1000f);
		ParticleSystem particleSystem = UnityEngine.Object.Instantiate<ParticleSystem>(this.OnEatParticlePrefab, ren.transform.position, Quaternion.identity);
		particleSystem.transform.localScale = ren.transform.localScale;
		ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = particleSystem.velocityOverLifetime;
		ParticleSystem.ShapeModule shape = particleSystem.shape;
		ParticleSystem.EmissionModule emission = particleSystem.emission;
		ParticleSystem.Burst burst = emission.GetBurst(0);
		burst.count = constant;
		emission.SetBursts(new ParticleSystem.Burst[]
		{
			burst
		});
		shape.sprite = ren.sprite;
		shape.rotation = ren.transform.rotation.eulerAngles;
		Vector2 vector = base.transform.position - particleSystem.transform.position;
		velocityOverLifetime.orbitalOffsetX = vector.x / ren.transform.localScale.x;
		velocityOverLifetime.orbitalOffsetY = vector.y / ren.transform.localScale.y;
		this.onEatParticles.Add(particleSystem);
	}

	// Token: 0x04000365 RID: 869
	public Fix startingMass = (Fix)1L;

	// Token: 0x04000366 RID: 870
	private Fix mass;

	// Token: 0x04000367 RID: 871
	public Fix G = (Fix)1000L;

	// Token: 0x04000368 RID: 872
	public Fix platformMultiplier = (Fix)10L;

	// Token: 0x04000369 RID: 873
	public Fix minDistance = (Fix)0.3f;

	// Token: 0x0400036A RID: 874
	public Fix growth = (Fix)0.3f;

	// Token: 0x0400036B RID: 875
	public Fix baseGrowth = (Fix)3f;

	// Token: 0x0400036C RID: 876
	public Fix SizeGrowthMultiplier = (Fix)2f;

	// Token: 0x0400036D RID: 877
	public Fix ExtraBlackHoleMergeGrowth = (Fix)10L;

	// Token: 0x0400036E RID: 878
	public AnimationCurveFixed SizeGrowthAnim;

	// Token: 0x0400036F RID: 879
	public Color blackHoleColor;

	// Token: 0x04000370 RID: 880
	public Color whiteHoleColor;

	// Token: 0x04000371 RID: 881
	private static int wallLayer;

	// Token: 0x04000372 RID: 882
	private static int projectileLayer;

	// Token: 0x04000373 RID: 883
	private static int itemLayer;

	// Token: 0x04000374 RID: 884
	private static int affectorLayer;

	// Token: 0x04000375 RID: 885
	private static int playerLayer;

	// Token: 0x04000376 RID: 886
	private static int abilityLayer;

	// Token: 0x04000377 RID: 887
	private static int orbLayer;

	// Token: 0x04000378 RID: 888
	private static int spellLayer;

	// Token: 0x04000379 RID: 889
	private Fix targetSize;

	// Token: 0x0400037A RID: 890
	private Fix prevTargetSize;

	// Token: 0x0400037B RID: 891
	private int ownerId = Constants.ENVIRONMENTAL_PLAYER_ID;

	// Token: 0x0400037C RID: 892
	[NonSerialized]
	public DPhysicsCircle dCircle;

	// Token: 0x0400037D RID: 893
	[HideInInspector]
	public SpriteRenderer spriteRen;

	// Token: 0x0400037E RID: 894
	[SerializeField]
	private ParticleSystem OnEatParticle;

	// Token: 0x0400037F RID: 895
	[SerializeField]
	private ParticleSystem OnEatParticlePrefab;

	// Token: 0x04000380 RID: 896
	private Fix startRadius;

	// Token: 0x04000381 RID: 897
	private ForceArrow forceArrow;

	// Token: 0x04000382 RID: 898
	public ForceArrow ForceArrowPrefab;

	// Token: 0x04000383 RID: 899
	[NonSerialized]
	public MagnetGun magnetGunHolder;

	// Token: 0x04000384 RID: 900
	private long holdForTicks;

	// Token: 0x04000385 RID: 901
	private static int BlackHoleIndex;

	// Token: 0x04000386 RID: 902
	private Fix timeSinceLastGrowth;

	// Token: 0x04000387 RID: 903
	public Fix minSize = (Fix)0.01f;

	// Token: 0x04000388 RID: 904
	public Fix drag01 = (Fix)0.99;

	// Token: 0x04000389 RID: 905
	private int holeBrightnessId = Shader.PropertyToID("_HoleBrightness");

	// Token: 0x0400038A RID: 906
	private int distortionId = Shader.PropertyToID("_Distortion");

	// Token: 0x0400038B RID: 907
	private float currentMassDist;

	// Token: 0x0400038C RID: 908
	public float distortionAnimationSpeed = 1f;

	// Token: 0x0400038D RID: 909
	public Fix ropePullStr;

	// Token: 0x0400038E RID: 910
	public Fix playerForce = Fix.One;

	// Token: 0x0400038F RID: 911
	public Fix influenceRadiusMultiplier = (Fix)4L;

	// Token: 0x04000390 RID: 912
	private Vec2 velocity;

	// Token: 0x04000391 RID: 913
	public float particlesPerArea = 100f;

	// Token: 0x04000392 RID: 914
	private const float maxParticles = 1000f;

	// Token: 0x04000393 RID: 915
	private List<ParticleSystem> onEatParticles = new List<ParticleSystem>();
}
