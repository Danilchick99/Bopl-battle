using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200007E RID: 126
public class ShootScaleChange : MonoBehaviour, IGun
{
	// Token: 0x060004CE RID: 1230 RVA: 0x00039674 File Offset: 0x00037874
	private void Awake()
	{
		this.rayParticle = UnityEngine.Object.Instantiate<ParticleSystem>(this.RaycastParticlePrefab);
		this.rayParticleChild = this.rayParticle.transform.GetChild(0).GetComponent<ParticleSystem>();
		this.hitParticle = UnityEngine.Object.Instantiate<ParticleSystem>(this.RaycastParticleHitPrefab);
		this.growthFlare = UnityEngine.Object.Instantiate<GrowthFlare>(this.flarePrefab);
		this.growthFlare.gameObject.SetActive(false);
		this.rayDensity = this.rayParticle.emission.GetBurst(0).count.constant / this.rayParticle.shape.scale.x;
		this.rayDensityChild = this.rayParticleChild.emission.GetBurst(0).count.constant / this.rayParticleChild.shape.scale.x;
	}

	// Token: 0x060004CF RID: 1231 RVA: 0x00039768 File Offset: 0x00037968
	private void OnDestroy()
	{
		if (this.rayParticle != null)
		{
			UnityEngine.Object.Destroy(this.rayParticle.gameObject);
		}
		if (this.hitParticle != null)
		{
			UnityEngine.Object.Destroy(this.hitParticle.gameObject);
		}
		if (this.growthFlare != null)
		{
			UnityEngine.Object.Destroy(this.growthFlare.gameObject);
		}
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x000397D0 File Offset: 0x000379D0
	public void Shoot(Vec2 firepointFIX, Vec2 directionFIX, ref bool hasFired, int playerId, bool alreadyHitWater = false)
	{
		Vec2 vec = firepointFIX;
		Vec2 vec2 = directionFIX;
		AudioManager.Get().Play("fireRaygun");
		Debug.DrawRay((Vector2)vec, (float)this.maxDistance * (Vector2)vec2, new Color(255f, 255f, 0f));
		LayerMask mask = this.collisionMask;
		if (alreadyHitWater)
		{
			mask = this.collisionMaskNoWater;
		}
		RaycastInformation raycastInformation = DetPhysics.Get().PointCheckAllRoundedRects(vec);
		if (!raycastInformation)
		{
			raycastInformation = DetPhysics.Get().RaycastToClosest(vec, vec2, this.maxDistance, mask);
		}
		if ((!alreadyHitWater && firepointFIX.y <= SceneBounds.WaterHeight) || (alreadyHitWater && raycastInformation.layer == LayerMask.NameToLayer("Water")))
		{
			this.rayParticle.Stop();
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.WaterRing);
			AudioManager.Get().Play("waterExplosion");
			gameObject.transform.position = new Vector3(this.WaterRing.transform.position.x + (float)raycastInformation.nearPos.x, this.WaterRing.transform.position.y, this.WaterRing.transform.position.z);
			raycastInformation.layer = LayerMask.NameToLayer("Player");
			raycastInformation.pp = base.GetComponent<DPhysicsBox>().GetPhysicsParent();
			raycastInformation.nearDist = (Fix)0.1;
			raycastInformation.farDist = (Fix)0.1;
			raycastInformation.nearPos = raycastInformation.pp.fixTrans.position;
			raycastInformation.farPos = raycastInformation.pp.fixTrans.position;
			if (!alreadyHitWater)
			{
				vec2 = Vec2.up;
				directionFIX = Vec2.up;
				vec = raycastInformation.nearPos;
				firepointFIX = raycastInformation.nearPos;
			}
		}
		if (raycastInformation)
		{
			Player player = PlayerHandler.Get().GetPlayer(playerId);
			if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.GrowthRayYourself) && this.blackHoleGrowthInverse01 > 0L && raycastInformation.layer == LayerMask.NameToLayer("Player") && raycastInformation.pp.fixTrans.GetComponent<IPlayerIdHolder>().GetPlayerId() == playerId && player != null && player.IsLocalPlayer)
			{
				AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.GrowthRayYourself);
			}
			this.ApplyScaleChange(raycastInformation, vec, vec2, ref hasFired, playerId);
		}
		else
		{
			this.spawnRayCastEffect((Vector2)vec, (Vector2)vec2, (float)this.maxDistance, false, false);
		}
		hasFired = true;
	}

	// Token: 0x060004D1 RID: 1233 RVA: 0x00039A58 File Offset: 0x00037C58
	public void ApplyScaleChange(RaycastInformation hit, Vec2 firepoint, Vec2 direction, ref bool hasFired, int playerId)
	{
		if (hit.layer == LayerMask.NameToLayer("Water"))
		{
			this.spawnRayCastEffect((Vector3)firepoint, (Vector3)direction, (float)hit.nearDist, false, true);
			this.rayParticle.Stop();
			direction = new Vec2(direction.x, direction.y * -Fix.One);
			this.Shoot(hit.nearPos, direction, ref hasFired, playerId, true);
			Debug.DrawRay((Vector2)hit.nearPos, (Vector2)(direction * this.maxDistance), Color.magenta);
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.WaterRing);
			AudioManager.Get().Play("waterExplosion");
			gameObject.transform.position = new Vector3(this.WaterRing.transform.position.x + (float)hit.nearPos.x, this.WaterRing.transform.position.y, this.WaterRing.transform.position.z);
			return;
		}
		if (hit.layer == LayerMask.NameToLayer("RigidBodyAffector"))
		{
			this.spawnRayCastEffect((Vector3)firepoint, (Vector3)direction, (float)hit.nearDist, true, false);
			BlackHole component = hit.pp.fixTrans.gameObject.GetComponent<BlackHole>();
			if (component != null)
			{
				component.Grow(this.blackHoleGrowthInverse01, Fix.Zero);
			}
		}
		else
		{
			this.spawnRayCastEffect((Vector3)firepoint, (Vector3)direction, (float)hit.nearDist, true, false);
			if (hit.layer == LayerMask.NameToLayer("orb"))
			{
				Orb component2 = hit.pp.fixTrans.GetComponent<Orb>();
				bool flag = this.ScaleChangerPrefab.multiplier > Fix.Zero;
				if ((component2.orbType != Orb.OrbType.shrink || flag) && (component2.orbType != Orb.OrbType.grow || !flag))
				{
					component2.SetOrbType(flag ? Orb.OrbType.grow : Orb.OrbType.shrink);
					return;
				}
			}
			GameObject gameObject2 = hit.pp.fixTrans.gameObject;
			ScaleChanger scaleChanger = FixTransform.InstantiateFixed<ScaleChanger>(this.ScaleChangerPrefab, Vec2.zero);
			scaleChanger.victim = hit.pp.monobehaviourCollider;
			if (hit.pp.fixTrans.gameObject.layer == LayerMask.NameToLayer("spell"))
			{
				scaleChanger.spell = hit.pp.fixTrans.GetComponent<ISpell>();
			}
			Ability component3 = gameObject2.GetComponent<Ability>();
			if (component3 != null)
			{
				scaleChanger.player = PlayerHandler.Get().GetPlayer(component3.GetPlayerId());
			}
			SlimeController component4 = gameObject2.GetComponent<SlimeController>();
			if (component4 != null)
			{
				scaleChanger.player = PlayerHandler.Get().GetPlayer(component4.GetPlayerId());
			}
			FixTransform fixTrans = hit.pp.fixTrans;
			SpriteRenderer spriteRenderer = (fixTrans != null) ? fixTrans.GetComponent<SpriteRenderer>() : null;
			if (spriteRenderer != null)
			{
				this.growthFlare.Init(spriteRenderer);
			}
		}
		if (this.blackHoleGrowthInverse01 > 0L)
		{
			AudioManager.Get().Play("grow");
			return;
		}
		AudioManager.Get().Play("shrink");
	}

	// Token: 0x060004D2 RID: 1234 RVA: 0x00039DA4 File Offset: 0x00037FA4
	public void spawnRayCastEffect(Vector2 start, Vector2 dir, float dist, bool didHit, bool reflected = false)
	{
		ParticleSystem.ShapeModule shape = this.rayParticle.shape;
		ParticleSystem.EmissionModule emission = this.rayParticle.emission;
		ParticleSystem.Burst burst = emission.GetBurst(0);
		shape.scale = new Vector3(dist, shape.scale.y, shape.scale.z);
		this.rayParticle.transform.right = dir;
		this.rayParticle.transform.position = start + dir * dist * 0.5f;
		burst.count = dist * this.rayDensity;
		emission.SetBurst(0, burst);
		ParticleSystem.ShapeModule shape2 = this.rayParticleChild.shape;
		ParticleSystem.EmissionModule emission2 = this.rayParticleChild.emission;
		ParticleSystem.Burst burst2 = emission2.GetBurst(0);
		shape2.scale = new Vector3(dist, shape2.scale.y, shape2.scale.z);
		burst2.count = dist * this.rayDensityChild;
		emission2.SetBurst(0, burst2);
		if (reflected)
		{
			this.rayParticle.Simulate(0.16f);
		}
		this.rayParticle.Play();
		if (didHit)
		{
			this.hitParticle.transform.position = start + dir * dist;
			this.hitParticle.Play();
		}
	}

	// Token: 0x04000606 RID: 1542
	private Fix maxDistance = (Fix)100L;

	// Token: 0x04000607 RID: 1543
	public LayerMask collisionMask;

	// Token: 0x04000608 RID: 1544
	public LayerMask collisionMaskNoWater;

	// Token: 0x04000609 RID: 1545
	public float raycastEffectSpacing;

	// Token: 0x0400060A RID: 1546
	public GameObject WaterExplosion;

	// Token: 0x0400060B RID: 1547
	public GameObject WaterRing;

	// Token: 0x0400060C RID: 1548
	public GameObject RayCastEffect;

	// Token: 0x0400060D RID: 1549
	public ScaleChanger ScaleChangerPrefab;

	// Token: 0x0400060E RID: 1550
	public GrowthFlare flarePrefab;

	// Token: 0x0400060F RID: 1551
	public Fix blackHoleGrowthInverse01 = Fix.One;

	// Token: 0x04000610 RID: 1552
	public ParticleSystem RaycastParticlePrefab;

	// Token: 0x04000611 RID: 1553
	public ParticleSystem RaycastParticleHitPrefab;

	// Token: 0x04000612 RID: 1554
	private ParticleSystem rayParticle;

	// Token: 0x04000613 RID: 1555
	private ParticleSystem rayParticleChild;

	// Token: 0x04000614 RID: 1556
	private ParticleSystem hitParticle;

	// Token: 0x04000615 RID: 1557
	private GrowthFlare growthFlare;

	// Token: 0x04000616 RID: 1558
	private float rayDensity;

	// Token: 0x04000617 RID: 1559
	private float rayDensityChild;
}
