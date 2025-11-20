using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200007D RID: 125
public class ShootQuantum : MonoBehaviour, IGun
{
	// Token: 0x060004C8 RID: 1224 RVA: 0x00038C68 File Offset: 0x00036E68
	private void Awake()
	{
		this.ability = base.GetComponent<Ability>();
		if (this.ability != null)
		{
			this.baseCD = this.ability.Cooldown;
		}
		this.rayParticle = UnityEngine.Object.Instantiate<ParticleSystem>(this.RaycastParticlePrefab);
		this.hitParticle = UnityEngine.Object.Instantiate<ParticleSystem>(this.RaycastParticleHitPrefab);
		this.rayParticle2 = UnityEngine.Object.Instantiate<ParticleSystem>(this.RaycastParticlePrefab);
		this.rayDensity = this.rayParticle.emission.GetBurst(0).count.constant / this.rayParticle.shape.scale.x;
	}

	// Token: 0x060004C9 RID: 1225 RVA: 0x00038D18 File Offset: 0x00036F18
	public void Shoot(Vec2 firepointFIX, Vec2 directionFIX, ref bool hasFired, int playerId, bool alreadyHitWater = false)
	{
		Vec2 vec = firepointFIX;
		Vec2 vec2 = directionFIX;
		AudioManager.Get().Play("laserShoot");
		Debug.DrawRay((Vector2)vec, (float)this.maxDistance * (Vector2)vec2, new Color(255f, 255f, 0f));
		if (!alreadyHitWater)
		{
			base.gameObject.SetActive(false);
		}
		RaycastInformation raycastInformation = DetPhysics.Get().PointCheckAllRoundedRects(vec);
		if (!raycastInformation)
		{
			raycastInformation = DetPhysics.Get().RaycastToClosest(vec, vec2, this.maxDistance, this.collisionMask);
		}
		if (!alreadyHitWater)
		{
			base.gameObject.SetActive(true);
		}
		if ((!alreadyHitWater && firepointFIX.y <= SceneBounds.WaterHeight) || (alreadyHitWater && raycastInformation.layer == LayerMask.NameToLayer("Water")))
		{
			this.spawnRayCastEffect((Vector3)vec, (Vector3)vec2, (float)raycastInformation.nearDist, false, Vec2.up, true);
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
			Vec2 normal = Vec2.NormalizedSafe(raycastInformation.pp.monobehaviourCollider.NormalAtPoint(raycastInformation.nearPos));
			this.BlinkObject(raycastInformation, vec, vec2, normal, ref hasFired, playerId, alreadyHitWater = false);
		}
		else
		{
			this.spawnRayCastEffect((Vector2)vec, (Vector2)vec2, (float)this.maxDistance, false, Vec2.up, false);
		}
		hasFired = true;
	}

	// Token: 0x060004CA RID: 1226 RVA: 0x00038FA8 File Offset: 0x000371A8
	public void BlinkObject(RaycastInformation hit, Vec2 firepoint, Vec2 direction, Vec2 normal, ref bool hasFired, int playerId, bool alreadyHitWater = false)
	{
		if (hit.layer == LayerMask.NameToLayer("Water") && !alreadyHitWater)
		{
			this.spawnRayCastEffect((Vector3)firepoint, (Vector3)direction, (float)hit.nearDist, false, normal, true);
			this.rayParticle.Stop();
			direction = new Vec2(direction.x, direction.y * -Fix.One);
			this.Shoot(hit.nearPos, direction, ref hasFired, playerId, true);
			Debug.DrawRay((Vector2)hit.nearPos, (Vector2)(direction * this.maxDistance), Color.magenta);
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.WaterRing);
			AudioManager.Get().Play("waterExplosion");
			gameObject.transform.position = new Vector3(this.WaterRing.transform.position.x + (float)hit.nearPos.x, this.WaterRing.transform.position.y, this.WaterRing.transform.position.z);
			return;
		}
		if (hit.layer == LayerMask.NameToLayer("EffectorZone") || hit.layer == LayerMask.NameToLayer("weapon"))
		{
			this.spawnRayCastEffect((Vector2)firepoint, (Vector2)direction, (float)hit.nearDist, true, normal, false);
			GameObject gameObject2 = hit.pp.fixTrans.gameObject;
			QuantumTunnel quantumTunnel = FixTransform.InstantiateFixed<QuantumTunnel>(this.QuantumTunnelPrefab, hit.pp.fixTrans.position);
			if (!hit.pp.fixTrans.gameObject.CompareTag("InvincibilityZone"))
			{
				quantumTunnel.Init(gameObject2, this.WallDuration, null, false);
				return;
			}
		}
		else
		{
			this.spawnRayCastEffect((Vector2)firepoint, (Vector2)direction, (float)hit.nearDist, true, normal, false);
			if (hit.layer == LayerMask.NameToLayer("orb"))
			{
				Orb component = hit.pp.fixTrans.GetComponent<Orb>();
				if (component.orbType != Orb.OrbType.blink)
				{
					component.SetOrbType(Orb.OrbType.blink);
					this.spawnRayCastEffect((Vector2)firepoint, (Vector2)direction, (float)hit.nearDist, true, normal, false);
					return;
				}
			}
			GameObject gameObject3 = hit.pp.fixTrans.gameObject;
			QuantumTunnel quantumTunnel2 = null;
			for (int i = 0; i < ShootQuantum.spawnedQuantumTunnels.Count; i++)
			{
				if (ShootQuantum.spawnedQuantumTunnels[i].Victim.GetInstanceID() == gameObject3.GetInstanceID())
				{
					quantumTunnel2 = ShootQuantum.spawnedQuantumTunnels[i];
				}
			}
			if (quantumTunnel2 == null)
			{
				quantumTunnel2 = FixTransform.InstantiateFixed<QuantumTunnel>(this.QuantumTunnelPrefab, hit.pp.fixTrans.position);
				ShootQuantum.spawnedQuantumTunnels.Add(quantumTunnel2);
			}
			if (this.ability != null)
			{
				this.ability.Cooldown = this.baseCD;
			}
			if (gameObject3.layer == LayerMask.NameToLayer("wall"))
			{
				ShakablePlatform component2 = gameObject3.GetComponent<ShakablePlatform>();
				if (gameObject3.CompareTag("ResizablePlatform"))
				{
					Material material = this.onHitResizableWallMaterail;
					gameObject3.GetComponent<SpriteRenderer>();
					DPhysicsRoundedRect component3 = gameObject3.GetComponent<DPhysicsRoundedRect>();
					material.SetFloat("_Scale", gameObject3.transform.localScale.x);
					material.SetFloat("_BevelRadius", (float)component3.radius);
					Vec2 vec = component3.CalcExtents();
					material.SetFloat("_RHeight", (float)vec.y);
					material.SetFloat("_RWidth", (float)vec.x);
					component2.AddShake(this.WallDelay, this.WallShake, 10, material, null);
					quantumTunnel2.DelayedInit(gameObject3, this.WallDuration, this.WallDelay, this.onDissapearResizableWallMaterail);
					return;
				}
				component2.AddShake(this.WallDelay, this.WallShake, 10, this.onHitWallMaterail, null);
				quantumTunnel2.DelayedInit(gameObject3, this.WallDuration, this.WallDelay, null);
				return;
			}
			else if (gameObject3.layer == LayerMask.NameToLayer("RigidBodyAffector"))
			{
				if (gameObject3.GetComponent<BlackHole>() != null)
				{
					quantumTunnel2.Init(gameObject3, this.WallDuration, this.onHitBlackHoleMaterial, false);
					return;
				}
				quantumTunnel2.Init(gameObject3, this.WallDuration, null, false);
				return;
			}
			else
			{
				if (gameObject3.layer == LayerMask.NameToLayer("Player"))
				{
					if (this.ability != null)
					{
						this.ability.Cooldown = this.onPlayerHitCD;
					}
					IPlayerIdHolder component4 = gameObject3.GetComponent<IPlayerIdHolder>();
					Player player = PlayerHandler.Get().GetPlayer(component4.GetPlayerId());
					if (player != null)
					{
						int timesHitByBlinkgunThisRound = player.timesHitByBlinkgunThisRound;
						Player player2 = player;
						int timesHitByBlinkgunThisRound2 = player2.timesHitByBlinkgunThisRound;
						player2.timesHitByBlinkgunThisRound = timesHitByBlinkgunThisRound2 + 1;
					}
					Fix lifeSpan = Fix.Max(this.minPlayerDuration, (Fix)0.3 * this.WallDuration);
					quantumTunnel2.Init(gameObject3, lifeSpan, null, true);
					return;
				}
				quantumTunnel2.Init(gameObject3, this.WallDuration, null, false);
			}
		}
	}

	// Token: 0x060004CB RID: 1227 RVA: 0x000394B8 File Offset: 0x000376B8
	public void spawnRayCastEffect(Vector2 start, Vector2 dir, float dist, bool didHit, Vec2 normal, bool reflected = false)
	{
		ParticleSystem particleSystem = reflected ? this.rayParticle2 : this.rayParticle;
		ParticleSystem.ShapeModule shape = particleSystem.shape;
		ParticleSystem.EmissionModule emission = particleSystem.emission;
		ParticleSystem.Burst burst = emission.GetBurst(0);
		shape.scale = new Vector3(dist, shape.scale.y, shape.scale.z);
		particleSystem.transform.right = dir;
		particleSystem.transform.position = start + dir * dist * 0.5f;
		burst.count = dist * this.rayDensity;
		emission.SetBurst(0, burst);
		particleSystem.Play();
		if (reflected)
		{
			this.hitParticle.transform.position = start + dir * dist;
			this.hitParticle.transform.up = (Vector3)normal;
			this.hitParticle.Simulate(0.16f);
			this.hitParticle.Play();
		}
		if (didHit)
		{
			this.hitParticle.Stop();
			this.hitParticle.transform.position = start + dir * dist;
			this.hitParticle.transform.up = (Vector3)normal;
			this.hitParticle.Play();
		}
	}

	// Token: 0x040005ED RID: 1517
	private Fix maxDistance = (Fix)100L;

	// Token: 0x040005EE RID: 1518
	public LayerMask collisionMask;

	// Token: 0x040005EF RID: 1519
	public float raycastEffectSpacing;

	// Token: 0x040005F0 RID: 1520
	public GameObject WaterExplosion;

	// Token: 0x040005F1 RID: 1521
	public GameObject WaterRing;

	// Token: 0x040005F2 RID: 1522
	public GameObject RayCastEffect;

	// Token: 0x040005F3 RID: 1523
	public QuantumTunnel QuantumTunnelPrefab;

	// Token: 0x040005F4 RID: 1524
	public ParticleSystem RaycastParticlePrefab;

	// Token: 0x040005F5 RID: 1525
	public ParticleSystem RaycastParticleHitPrefab;

	// Token: 0x040005F6 RID: 1526
	public Fix minPlayerDuration;

	// Token: 0x040005F7 RID: 1527
	public Fix WallDuration = (Fix)3L;

	// Token: 0x040005F8 RID: 1528
	public Fix WallDelay = (Fix)1f;

	// Token: 0x040005F9 RID: 1529
	public Fix WallShake = (Fix)1f;

	// Token: 0x040005FA RID: 1530
	public Material onHitWallMaterail;

	// Token: 0x040005FB RID: 1531
	public Material onHitResizableWallMaterail;

	// Token: 0x040005FC RID: 1532
	public Material onDissapearResizableWallMaterail;

	// Token: 0x040005FD RID: 1533
	public Material onHitBlackHoleMaterial;

	// Token: 0x040005FE RID: 1534
	private static List<QuantumTunnel> spawnedQuantumTunnels = new List<QuantumTunnel>();

	// Token: 0x040005FF RID: 1535
	private ParticleSystem rayParticle;

	// Token: 0x04000600 RID: 1536
	private ParticleSystem hitParticle;

	// Token: 0x04000601 RID: 1537
	private ParticleSystem rayParticle2;

	// Token: 0x04000602 RID: 1538
	private float rayDensity;

	// Token: 0x04000603 RID: 1539
	private Ability ability;

	// Token: 0x04000604 RID: 1540
	private Fix baseCD;

	// Token: 0x04000605 RID: 1541
	public Fix onPlayerHitCD;
}
