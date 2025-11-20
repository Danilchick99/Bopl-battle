using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200007B RID: 123
public class ShootDuplicator : MonoBehaviour, IGun
{
	// Token: 0x060004B9 RID: 1209 RVA: 0x00036E50 File Offset: 0x00035050
	private void Awake()
	{
		this.rayParticle = UnityEngine.Object.Instantiate<ParticleSystem>(this.RaycastParticlePrefab);
		this.onHitParticle = UnityEngine.Object.Instantiate<ParticleSystem>(this.OnHitParticlePrefab);
		this.onSpawnParticle = new ParticleSystem[10];
		for (int i = 0; i < 10; i++)
		{
			this.onSpawnParticle[i] = UnityEngine.Object.Instantiate<ParticleSystem>(this.onSpawnParticlePrefab);
		}
		this.spawnInParticleScaleX = this.onSpawnParticlePrefab.main.startSizeX.constant;
		this.spawnInParticleScaleY = this.onSpawnParticlePrefab.main.startSizeY.constant;
		this.spawnInParticleRadius = this.onSpawnParticlePrefab.shape.radius;
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x060004BA RID: 1210 RVA: 0x00036F14 File Offset: 0x00035114
	private void OnDestroy()
	{
		if (this.rayParticle != null)
		{
			UnityEngine.Object.Destroy(this.rayParticle.gameObject);
		}
		if (this.onHitParticle != null)
		{
			UnityEngine.Object.Destroy(this.onHitParticle.gameObject);
		}
		for (int i = 0; i < 10; i++)
		{
			if (this.onSpawnParticle[i] != null)
			{
				UnityEngine.Object.Destroy(this.onSpawnParticle[i].gameObject);
			}
		}
		this.onSpawnParticle = null;
	}

	// Token: 0x060004BB RID: 1211 RVA: 0x00036F94 File Offset: 0x00035194
	public static Vec2 PlatformSpawnPos(Vec2 dir, Vec2 r, Vec2 u, Vec2 startPos, StickyRoundedRectangle srr)
	{
		DPhysicsRoundedRect rr = srr.rr;
		Vec2 vec = rr.CalcExtents();
		Fix y = Fix.One / (Fix)20L;
		if (vec.x < y && vec.y < y)
		{
			r = Vec2.right;
			u = Vec2.up;
		}
		Fix value = Vec2.Dot(u, dir);
		Fix value2 = Vec2.Dot(r, dir);
		Vec2 result;
		if (Fix.Abs(value) > Fix.Abs(value2))
		{
			Fix x = (Fix)((long)Fix.Sign(value));
			result = startPos + x * (Fix)2L * u * (rr.radius + vec.y + rr.Scale);
		}
		else
		{
			Fix x2 = (Fix)((long)Fix.Sign(value2));
			result = startPos + x2 * (Fix)2L * r * (rr.radius + vec.x + rr.Scale);
		}
		return result;
	}

	// Token: 0x060004BC RID: 1212 RVA: 0x000370B0 File Offset: 0x000352B0
	public void Shoot(Vec2 firepointFIX, Vec2 directionFIX, ref bool hasFired, int playerId, bool alreadyHitWater = false)
	{
		Vec2 vec = firepointFIX;
		Vec2 vec2 = directionFIX;
		AudioManager.Get().PlayWithRandomPitchVariation("fireRaygun", 0.2f);
		AudioManager.Get().PlayRandomWithPrefix("beamSparks", 0f);
		Debug.DrawRay((Vector2)vec, (float)this.maxDistance * (Vector2)vec2, new Color(255f, 255f, 0f));
		LayerMask mask = this.collisionMask;
		if (alreadyHitWater)
		{
			mask = this.collisionMaskNoWater;
		}
		RaycastInformation raycastInformation = DetPhysics.Get().PointCheckAllRoundedRects(vec);
		if (!alreadyHitWater)
		{
			base.gameObject.SetActive(false);
		}
		if (!raycastInformation)
		{
			raycastInformation = DetPhysics.Get().RaycastToClosestTriple(vec, vec2, this.maxDistance, mask, this.tripleRaycastRadius);
		}
		if (!alreadyHitWater)
		{
			base.gameObject.SetActive(true);
		}
		if ((!alreadyHitWater && firepointFIX.y <= SceneBounds.WaterHeight) || (alreadyHitWater && raycastInformation.layer == LayerMask.NameToLayer("Water")))
		{
			this.rayParticle.Stop();
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.WaterRing);
			AudioManager.Get().Play("waterExplosion");
			gameObject.transform.position = new Vector3(this.WaterRing.transform.position.x + (float)raycastInformation.nearPos.x, this.WaterRing.transform.position.y, this.WaterRing.transform.position.z);
			raycastInformation.layer = LayerMask.NameToLayer("Player");
			raycastInformation.pp = base.GetComponent<DPhysicsBox>().GetPhysicsParent();
			raycastInformation.nearDist = this.f001;
			raycastInformation.farDist = this.f001;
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
			PlayerHandler.Get().GetPlayer(playerId);
			if (raycastInformation.layer == LayerMask.NameToLayer("Water"))
			{
				this.spawnRayCastEffect((Vector3)vec, (Vector3)vec2, (float)raycastInformation.nearDist, false, true);
				this.rayParticle.Stop();
				vec2 = new Vec2(vec2.x, -vec2.y);
				this.Shoot(raycastInformation.nearPos, vec2, ref hasFired, playerId, true);
				Debug.DrawRay((Vector2)raycastInformation.nearPos, (Vector2)(vec2 * this.maxDistance), Color.magenta);
				GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.WaterRing);
				AudioManager.Get().Play("waterExplosion");
				gameObject2.transform.position = new Vector3(this.WaterRing.transform.position.x + (float)raycastInformation.nearPos.x, this.WaterRing.transform.position.y, this.WaterRing.transform.position.z);
				return;
			}
			this.spawnRayCastEffect((Vector3)vec, (Vector3)vec2, (float)raycastInformation.nearDist, true, false);
			hasFired = true;
			Vec2 position = raycastInformation.pp.fixTrans.position;
			Vec2 nearPos = raycastInformation.nearPos;
			GameObject gameObject3 = raycastInformation.pp.fixTrans.gameObject;
			Vec2 dir = vec2;
			int layer = raycastInformation.layer;
			this.ApplyDuplicationEffect(raycastInformation, position, nearPos, gameObject3, dir, firepointFIX, layer, playerId, ref hasFired, false);
		}
		else
		{
			this.spawnRayCastEffect((Vector2)vec, (Vector2)vec2, (float)this.maxDistance, false, false);
		}
		hasFired = true;
	}

	// Token: 0x060004BD RID: 1213 RVA: 0x000374A0 File Offset: 0x000356A0
	public void ApplyDuplicationEffect(RaycastInformation hit, Vec2 objPos, Vec2 hitPos, GameObject obj, Vec2 dir, Vec2 firepointFIX, int layer, int playerId, ref bool hasFired, bool forceSingleClone = false)
	{
		if (layer == LayerMask.NameToLayer("Projectile"))
		{
			BoplBody component = obj.GetComponent<BoplBody>();
			if (!(component != null))
			{
				Vec2.MulByI(dir);
			}
			else
			{
				Vec2.MulByI(Vec2.NormalizedSafe(component.velocity));
			}
			Fix offset = (Fix)7L * component.Scale;
			ForceArrow forceArrowPrefab = component.ForceArrowPrefab;
			component.ForceArrowPrefab = null;
			int num = 4;
			if (forceSingleClone)
			{
				num = 1;
			}
			for (int i = 0; i < num; i++)
			{
				Vec2 vec = this.FanOut(num, dir, objPos, offset, this.f032, i);
				Vec2 vec2 = component.velocity;
				vec2 = Vec2.NormalizedSafe(vec - objPos) * (Vec2.Magnitude(vec2) + (Fix)10L);
				BoplBody boplBody = this.duplicateBoplBody(vec, obj, vec2, i, component.Scale);
				if (forceSingleClone)
				{
					boplBody.velocity = Vec2.MulByNegI(boplBody.StartVelocity) * (Fix)1L;
				}
			}
			component.ForceArrowPrefab = forceArrowPrefab;
			return;
		}
		if (layer == LayerMask.NameToLayer("item") || layer == LayerMask.NameToLayer("Smoke"))
		{
			BoplBody component2 = obj.GetComponent<BoplBody>();
			Item component3 = obj.GetComponent<Item>();
			Vec2 v = Vec2.MulByI(Vec2.NormalizedSafe(component2.velocity));
			Fix fix = component3.duplicate_spacing * component2.Scale;
			Vec2 vec3 = hitPos;
			ForceArrow forceArrowPrefab2 = component2.ForceArrowPrefab;
			component2.ForceArrowPrefab = null;
			int num2 = component3.nrOfClonesWhenDuplicated;
			if (forceSingleClone)
			{
				num2 = 1;
			}
			for (int j = 0; j < num2; j++)
			{
				Vec2 vec4 = component2.velocity;
				if (component3.duplicatePattern == DuplicatePattern.line)
				{
					Fix s = fix * ((Fix)((long)j) + Fix.One);
					if (j % 2 == 0)
					{
						vec3 += v * s;
					}
					else
					{
						vec3 -= v * s;
					}
				}
				else if (component3.duplicatePattern == DuplicatePattern.circle)
				{
					Fix y = (Fix)((long)(j + 1)) / (Fix)((long)num2);
					Fix angleRadians = Fix.PiTimes2 * y;
					vec3 = hit.pp.fixTrans.position + new Vec2(angleRadians) * fix;
				}
				else if (component3.duplicatePattern == DuplicatePattern.randomCircle)
				{
					Vec2 v2 = Updater.RandomUnitVector();
					vec3 = hit.pp.fixTrans.position + v2 * fix;
				}
				else if (component3.duplicatePattern == DuplicatePattern.fan)
				{
					vec3 = this.FanOut(num2, dir, objPos, fix, component3.duplicate_angle, j);
					vec4 = Vec2.NormalizedSafe(vec3 - objPos) * (Vec2.Magnitude(vec4) + (Fix)10L);
				}
				BoplBody boplBody2 = this.duplicateBoplBody(vec3, obj, vec4, j, component2.Scale);
				boplBody2.up = component2.up;
				Item component4 = boplBody2.GetComponent<Item>();
				Grenade component5 = boplBody2.GetComponent<Grenade>();
				if (component5 != null)
				{
					component5.Initialize(null);
					component5.DelayedEnableHurtOwner(Fix.Zero);
					component5.hasBeenThrown = false;
					component5.DetonatesOnOwner = true;
					component5.timedExplosion = false;
					component5.selfDestructDelay = component5.detonationTime - (Fix)((long)(j + 1)) * (Fix)0.1;
				}
				else if (boplBody2.GetComponent<Missile>() != null)
				{
					boplBody2.up = Vec2.NormalizedSafe(vec4);
				}
				if (component4 != null)
				{
					component4.OwnerId = component3.OwnerId;
				}
				if (forceSingleClone)
				{
					boplBody2.velocity = Vec2.MulByNegI(boplBody2.StartVelocity) * (Fix)1L;
				}
			}
			component2.ForceArrowPrefab = forceArrowPrefab2;
			return;
		}
		if (layer == LayerMask.NameToLayer("RigidBodyAffector"))
		{
			BlackHole component6 = obj.GetComponent<BlackHole>();
			if (component6 == null || component6.IsDestroyed)
			{
				return;
			}
			AudioManager.Get().Play("blackholeNoClap");
			Vec2 pos = objPos + dir * component6.dCircle.radius * (Fix)2L;
			BlackHole component7 = this.duplicateObjectWithEffect(pos, obj, 0, component6.dCircle.radius * (Fix)0.75, 480).GetComponent<BlackHole>();
			component7.SetMass(component6.GetMass());
			component7.AddForce(component6.GetMass() * dir * (Fix)6L);
			return;
		}
		else
		{
			if (layer == LayerMask.NameToLayer("weapon"))
			{
				int num3 = 3;
				if (forceSingleClone)
				{
					num3 = 1;
				}
				for (int k = 0; k < num3; k++)
				{
					BoplBody component8 = obj.GetComponent<BoplBody>();
					Fix offset2 = (Fix)2L * component8.Scale;
					Fix angle = (Fix)1L;
					Vec2 vec5 = this.FanOut(num3, dir, objPos, offset2, angle, k);
					Vec2 velocity = Vec2.NormalizedSafe(vec5 - objPos) * (Vec2.Magnitude(component8.velocity) + (Fix)15L);
					BoplBody boplBody3 = this.duplicateBoplBody(vec5, obj, velocity, k, hit.pp.fixTrans.Scale);
					DynamicAbilityPickup component9 = boplBody3.GetComponent<DynamicAbilityPickup>();
					if (component9 != null && !component9.IsDestroyed && !component9.initSelf)
					{
						component9.initSelf = true;
					}
					if (forceSingleClone)
					{
						boplBody3.velocity = Vec2.MulByNegI(boplBody3.StartVelocity) * (Fix)1L;
					}
				}
				return;
			}
			if (layer == LayerMask.NameToLayer("wall"))
			{
				AudioManager.Get().PlayWithRandomPitchVariation("fireDuplicatorOnPlatform", 0.2f);
				StickyRoundedRectangle component10 = obj.GetComponent<StickyRoundedRectangle>();
				this.SpawnWallEffect((Vector3)hitPos, component10);
				if (component10.currentDuplicatePlatformEffect != null && !component10.currentDuplicatePlatformEffect.IsDestroyed)
				{
					component10.currentDuplicatePlatformEffect.SelfDestruct();
				}
				if (this.useOldPlatformBehaviour)
				{
					component10.GetComponent<ShakablePlatform>().AddShake(this.PlatformShakeDuration, this.platformShake, 30, null, null);
					DPhysicsRoundedRect rr = component10.rr;
					Vec2 vec6 = rr.CalcExtents();
					Vec2 right = rr.right;
					Vec2 up = rr.up;
					if (vec6.x < this.f005 && vec6.y < this.f005)
					{
						right = Vec2.right;
						up = Vec2.up;
					}
					Fix value = Vec2.Dot(up, dir);
					Fix value2 = Vec2.Dot(right, dir);
					Vec2 pos2;
					if (Fix.Abs(value) > Fix.Abs(value2))
					{
						Fix x = (Fix)((long)Fix.Sign(value));
						pos2 = rr.position + x * (Fix)2L * up * (rr.radius + vec6.y + rr.Scale);
					}
					else
					{
						Fix x2 = (Fix)((long)Fix.Sign(value2));
						pos2 = rr.position + x2 * (Fix)2L * right * (rr.radius + vec6.x + rr.Scale);
					}
					Tools.Debug_DrawPos(pos2, Color.red, 10f);
					DuplicatePlatformEffect duplicatePlatformEffect = FixTransform.InstantiateFixed<DuplicatePlatformEffect>(this.platformEffect, pos2);
					GunTransform component11 = base.GetComponent<GunTransform>();
					int hierarchyNumber;
					if (component11 != null)
					{
						hierarchyNumber = component11.HierarchyNumber;
					}
					else
					{
						hierarchyNumber = base.GetComponent<Orb>().HierarchyNumber;
					}
					duplicatePlatformEffect.Initialize(component10, dir, this.PlatformShakeDuration, hierarchyNumber);
					return;
				}
				Sprite sprite = this.boulderSprites.GetSprite((int)(component10.platformType % (PlatformType)this.boulderSprites.sprites.Count));
				Color color = component10.GetComponent<SpriteRenderer>().color;
				Vec2 vec7 = hitPos;
				Vec2 v3 = component10.currentNormal(vec7);
				RoundedRect r = DetPhysics.Get().roundedRects.colliders[DetPhysics.Get().roundedRects.ColliderIndex(component10.rr.pp.instanceId)];
				Fix s2 = (Fix)1000000L;
				Fix fix2 = (Fix)2000000L;
				Vec2 vec8 = firepointFIX - dir * (Fix)100L;
				if (Raycast.RayCastRoundedRect(vec8, dir, r, out s2, out fix2))
				{
					vec7 = vec8 + dir * s2;
					v3 = component10.currentNormal(vec7);
				}
				Boulder boulder = FixTransform.InstantiateFixed<Boulder>(this.boulderPrefab, vec7);
				SpriteRenderer component12 = boulder.GetComponent<SpriteRenderer>();
				component12.sprite = sprite;
				component12.color = color;
				FixTransform component13 = boulder.GetComponent<FixTransform>();
				StickyRoundedRectangle component14 = boulder.GetComponent<StickyRoundedRectangle>();
				component14.pickupPlayerFrames = 3;
				component14.platformType = component10.platformType;
				BoplBody component15 = boulder.GetComponent<BoplBody>();
				component15.velocity = v3 * this.boulderSpeed;
				boulder.hitbox.ManualInit();
				boulder.hitbox.Scale = this.fixTrans.Scale;
				if (forceSingleClone)
				{
					component15.velocity = Vec2.MulByNegI(component15.StartVelocity) * (Fix)1L;
				}
				DetPhysics.Get().AddObjectToDeleteList(component13, 1800);
				return;
			}
			else
			{
				if (layer == LayerMask.NameToLayer("LethalTerrain") || layer == LayerMask.NameToLayer("NonLethalTerrain"))
				{
					BoplBody boplBody4 = this.duplicateBoplBody(hitPos, obj, Vec2.zero, -1, hit.pp.fixTrans.Scale);
					RocketEngine component16 = boplBody4.GetComponent<RocketEngine>();
					SpikeAttack spikeAttack = null;
					SimpleSparkNode simpleSparkNode = null;
					Fix x3 = (Fix)7L;
					Fix s3 = Fix.One;
					if (component16 == null)
					{
						spikeAttack = boplBody4.GetComponent<SpikeAttack>();
						x3 = (Fix)7L;
						s3 = -Fix.One;
						if (spikeAttack == null)
						{
							simpleSparkNode = boplBody4.GetComponent<SimpleSparkNode>();
							x3 = (Fix)5L;
							s3 = Fix.One;
							if (simpleSparkNode == null)
							{
								BoplBody component17 = hit.pp.fixTrans.GetComponent<BoplBody>();
								hasFired = true;
								if (component17 != null)
								{
									Explosion component18 = boplBody4.GetComponent<Explosion>();
									Explosion component19 = component17.GetComponent<Explosion>();
									if (component19 != null && !component19.IsDestroyed && component18 != null && !component18.IsDestroyed)
									{
										component18.PlayerOwnerId = component19.PlayerOwnerId;
									}
									boplBody4.position = objPos + dir * (Fix)4L * component17.Scale;
									boplBody4.velocity = Vec2.NormalizedSafe(boplBody4.position - objPos) * (Vec2.Magnitude(component17.velocity) + (Fix)15L);
									this.onSpawnParticle[0].transform.localScale = this.onSpawnParticlePrefab.transform.localScale * (float)component17.Scale;
									this.onSpawnParticle[0].transform.position = (Vector3)boplBody4.position;
									this.onSpawnParticle[0].Play();
								}
								return;
							}
						}
					}
					StickyRoundedRectangle component20 = obj.transform.parent.GetComponent<StickyRoundedRectangle>();
					FixTransform component21 = obj.GetComponent<FixTransform>();
					boplBody4.GetFixTransform().startScale = component21.startScale;
					boplBody4.GetFixTransform().offset = component21.offset;
					Fix scale = hit.pp.fixTrans.Scale;
					Fix y2 = (Fix)((long)Fix.Sign2(Vec2.Dot(hit.pp.fixTrans.right * s3, dir)));
					Fix fix3 = component20.LocalPlayerPosFromPos(hit.pp.fixTrans.position, Fix.Zero);
					Fix y3 = component20.Circumference();
					Fix y4 = x3 * y2 / y3;
					fix3 = (fix3 + y4 + (Fix)1000L) % Fix.One;
					Vec2 vec9 = component20.PositionFromLocalPlayerPos(fix3, Fix.Zero);
					boplBody4.up = s3 * component20.currentNormal(vec9);
					boplBody4.transform.parent = component20.transform;
					Fix fix4 = Fix.Zero;
					if (spikeAttack != null)
					{
						fix4 = (Fix)0.75;
						spikeAttack.Initialize(vec9, fix4, component20, scale, false, false);
					}
					else if (component16 != null)
					{
						fix4 = this.f03;
						component16.RocketEngineInit(component20, fix4, vec9, scale, playerId, false, false);
					}
					else if (simpleSparkNode != null)
					{
						fix4 = (Fix)2.2;
						simpleSparkNode.Initialize(playerId, null, fix4, fix3, component20, scale, false);
					}
					this.onSpawnParticle[0].transform.localScale = this.onSpawnParticlePrefab.transform.localScale * (float)scale;
					this.onSpawnParticle[0].transform.position = (Vector3)(vec9 + boplBody4.up * fix4);
					this.onSpawnParticle[0].Play();
					return;
				}
				if (layer != LayerMask.NameToLayer("Player"))
				{
					if (layer == LayerMask.NameToLayer("orb"))
					{
						Orb component22 = obj.GetComponent<Orb>();
						if (component22 == null)
						{
							return;
						}
						component22.SetOrbType(Orb.OrbType.duplicator);
					}
					return;
				}
				SlimeController slimeController = obj.GetComponent<SlimeController>();
				AbilityMonoBehaviour component23 = obj.GetComponent<AbilityMonoBehaviour>();
				int playerId2 = obj.GetComponent<IPlayerIdHolder>().GetPlayerId();
				if (component23 != null)
				{
					slimeController = component23.GetSlimeController();
					if (obj.GetComponent<BounceBall>() != null)
					{
						BoplBody component24 = hit.pp.fixTrans.GetComponent<BoplBody>();
						hasFired = true;
						if (component24 != null)
						{
							BoplBody boplBody5 = FixTransform.InstantiateFixed<BoplBody>(this.bounceBallPrefab, objPos, hit.pp.fixTrans.rotation);
							boplBody5.position = objPos + dir * (Fix)4L * component24.Scale;
							boplBody5.velocity = Vec2.NormalizedSafe(boplBody5.position - objPos) * (Vec2.Magnitude(component24.velocity) + (Fix)15L);
							boplBody5.Scale = component24.Scale;
							DetPhysics.Get().AddObjectToDeleteList(boplBody5.GetFixTransform(), 1800);
							boplBody5.GetComponent<SpriteRenderer>().material = component24.GetComponent<SpriteRenderer>().material;
							boplBody5.GetComponent<Explosion>().PlayerOwnerId = slimeController.GetPlayerId();
							this.onSpawnParticle[0].transform.localScale = this.onSpawnParticlePrefab.transform.localScale * (float)component24.Scale;
							this.onSpawnParticle[0].transform.position = (Vector3)boplBody5.position;
							this.onSpawnParticle[0].Play();
						}
						return;
					}
				}
				if (slimeController == null)
				{
					hasFired = true;
					return;
				}
				PlayerCollision playerCollision = slimeController.GetActivePlayerCollision();
				if (playerCollision == null)
				{
					playerCollision = slimeController.GetPlayerCollision();
				}
				Player player = PlayerHandler.Get().GetPlayer(playerId2);
				SlimeController slimeController2 = playerCollision.SpawnAbilityLessClone(player, slimeController, objPos);
				if (slimeController2 == null)
				{
					hasFired = true;
					return;
				}
				slimeController2.isAbilitylessClone = true;
				slimeController2.ReSpawn(objPos);
				slimeController2.Spawn();
				Vec2 u = slimeController.CurrentNormal();
				Vec2 dir2 = (dir == u) ? dir : Vec2.Slerp(dir, u, this.f03);
				slimeController2.PopIntoAir(dir2);
				return;
			}
		}
	}

	// Token: 0x060004BE RID: 1214 RVA: 0x0003844C File Offset: 0x0003664C
	private Vec2 FanOut(int cloneCount, Vec2 direction, Vec2 pos, Fix offset, Fix angle, int i)
	{
		Vec2 v = direction;
		switch (cloneCount)
		{
		case 1:
			pos + direction * offset;
			break;
		case 2:
			if (i != 0)
			{
				if (i == 1)
				{
					v = Vec2.ComplexMul(direction, new Vec2(-angle));
				}
			}
			else
			{
				v = Vec2.ComplexMul(direction, new Vec2(angle));
			}
			break;
		case 3:
			switch (i)
			{
			case 1:
				v = Vec2.ComplexMul(direction, new Vec2(angle));
				break;
			case 2:
				v = Vec2.ComplexMul(direction, new Vec2(-angle));
				break;
			}
			break;
		case 4:
			switch (i)
			{
			case 0:
				v = Vec2.ComplexMul(direction, new Vec2(angle));
				break;
			case 1:
				v = Vec2.ComplexMul(direction, new Vec2(-angle));
				break;
			case 2:
				v = Vec2.ComplexMul(direction, new Vec2(angle * (Fix)3L));
				break;
			case 3:
				v = Vec2.ComplexMul(direction, new Vec2(-angle * (Fix)3L));
				break;
			}
			break;
		}
		return pos + v * offset;
	}

	// Token: 0x060004BF RID: 1215 RVA: 0x0003858C File Offset: 0x0003678C
	private void SpawnWallEffect(Vector3 pos, StickyRoundedRectangle srr)
	{
		SpriteRenderer spriteRenderer = srr.GetSpriteRenderer();
		ParticleSystem particleSystem = UnityEngine.Object.Instantiate<ParticleSystem>(this.wallSparkParticlePrefab, pos, Quaternion.identity);
		Vector2 one = Vector2.one;
		bool flag = srr.CompareTag("ResizablePlatform");
		float num = 1f;
		if (flag)
		{
			one = new Vector2(1f / srr.transform.localScale.x, 1f / srr.transform.localScale.y);
			Vec2 vec = srr.rr.CalcExtents();
			vec += new Vec2(srr.rr.radius, srr.rr.radius);
			num = (float)vec.x / (float)vec.y;
		}
		ParticleSystem.ShapeModule shape = particleSystem.shape;
		shape.spriteRenderer = spriteRenderer;
		shape.shapeType = ParticleSystemShapeType.SpriteRenderer;
		ParticleSystem.MainModule main = particleSystem.main;
		main.duration = (float)this.PlatformShakeDuration;
		main.loop = false;
		main.startSizeX = main.startSizeX.constant * one.x;
		main.startSizeY = main.startSizeY.constant * one.y;
		if (flag)
		{
			Vector3 scale = shape.scale;
			if (num > 1f)
			{
				scale.y /= num;
			}
			else
			{
				scale.x *= num;
			}
			shape.scale = scale;
		}
		ParticleSystem component = particleSystem.transform.GetChild(0).GetComponent<ParticleSystem>();
		ParticleSystem.ShapeModule shape2 = component.shape;
		shape2.spriteRenderer = spriteRenderer;
		shape2.shapeType = ParticleSystemShapeType.SpriteRenderer;
		ParticleSystem.MainModule main2 = component.main;
		main2.duration = (float)this.PlatformShakeDuration;
		main2.loop = false;
		main2.startSizeX = main2.startSizeX.constant * one.x;
		main2.startSizeY = main2.startSizeY.constant * one.y;
		if (flag)
		{
			Vector3 scale2 = shape2.scale;
			if (num > 1f)
			{
				scale2.y /= num;
			}
			else
			{
				scale2.x *= num;
			}
			shape2.scale = scale2;
		}
		particleSystem.Play();
	}

	// Token: 0x060004C0 RID: 1216 RVA: 0x000387D8 File Offset: 0x000369D8
	private BoplBody duplicateBoplBody(Vec2 pos, GameObject original, Vec2 velocity, int index, Fix scale)
	{
		if (index >= 0)
		{
			this.onSpawnParticle[index].transform.localScale = this.onSpawnParticlePrefab.transform.localScale * (float)scale;
			this.onSpawnParticle[index].transform.position = (Vector3)pos;
			this.onSpawnParticle[index].Play();
		}
		GameObject gameObject = ShootDuplicator.DuplicateObject(pos, original, 1800, false, -1);
		BoplBody component = gameObject.GetComponent<BoplBody>();
		DPhysicsCircle component2 = gameObject.GetComponent<DPhysicsCircle>();
		DPhysicsBox component3 = gameObject.GetComponent<DPhysicsBox>();
		if (component2 != null)
		{
			DPhysicsCircle component4 = original.GetComponent<DPhysicsCircle>();
			component2.radius = component4.radius / component4.Scale;
		}
		else if (component3 != null)
		{
			DPhysicsBox component5 = original.GetComponent<DPhysicsBox>();
			Vec2 v = component5.CalcExtents();
			component3.SetExtents(v / component5.Scale);
		}
		component.velocity = velocity;
		component.Scale = scale;
		component.rotation = original.GetComponent<BoplBody>().rotation;
		return component;
	}

	// Token: 0x060004C1 RID: 1217 RVA: 0x000388DC File Offset: 0x00036ADC
	private GameObject duplicateObjectWithEffect(Vec2 pos, GameObject obj, int index, Fix scale, int lifespan = 1800)
	{
		this.onSpawnParticle[index].transform.localScale = this.onSpawnParticlePrefab.transform.localScale * (float)scale;
		this.onSpawnParticle[index].transform.position = (Vector3)pos;
		this.onSpawnParticle[index].Play();
		return ShootDuplicator.DuplicateObject(pos, obj, lifespan, false, -1);
	}

	// Token: 0x060004C2 RID: 1218 RVA: 0x00038948 File Offset: 0x00036B48
	public static GameObject DuplicateObject(Vec2 pos, GameObject obj, int lifespan = 1800, bool allowOnlyASingleCopyWithInifinteLifespan = false, int spawnerHierarchyNumber = -1)
	{
		MonoUpdatable[] componentsInChildren = obj.GetComponentsInChildren<MonoUpdatable>();
		Array.Sort<MonoUpdatable>(componentsInChildren, Updater.updateComparer);
		int num = 1;
		foreach (MonoUpdatable monoUpdatable in componentsInChildren)
		{
			ShootDuplicator.updatableIdBuffer.Add(monoUpdatable.HierarchyNumber);
			monoUpdatable.HierarchyNumber = num;
			num++;
		}
		ForceArrow forceArrowPrefab = null;
		BoplBody component = obj.GetComponent<BoplBody>();
		if (component != null)
		{
			forceArrowPrefab = component.ForceArrowPrefab;
			component.ForceArrowPrefab = null;
		}
		GameObject gameObject = FixTransform.InstantiateFixed(obj, pos);
		if (component != null)
		{
			component.ForceArrowPrefab = forceArrowPrefab;
			gameObject.GetComponent<BoplBody>().ForceArrowPrefab = forceArrowPrefab;
		}
		Vector3 startScale = obj.GetComponent<FixTransform>().startScale;
		FixTransform component2 = gameObject.GetComponent<FixTransform>();
		component2.startScale = startScale;
		if (component2 != null)
		{
			if (allowOnlyASingleCopyWithInifinteLifespan)
			{
				DetPhysics.Get().AddObjectToDeleteList_lifespanUntilCalledAgain(component2, spawnerHierarchyNumber);
			}
			else
			{
				DetPhysics.Get().AddObjectToDeleteList(component2, lifespan);
			}
		}
		num = 0;
		MonoUpdatable[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].HierarchyNumber = ShootDuplicator.updatableIdBuffer[num];
			num++;
		}
		ShootDuplicator.updatableIdBuffer.Clear();
		return gameObject;
	}

	// Token: 0x060004C3 RID: 1219 RVA: 0x00038A70 File Offset: 0x00036C70
	public void spawnRayCastEffect(Vector2 start, Vector2 dir, float dist, bool didHit, bool reflected = false)
	{
		ParticleSystem.ShapeModule shape = this.rayParticle.shape;
		ParticleSystem.EmissionModule emission = this.rayParticle.emission;
		ParticleSystem.Burst burst = emission.GetBurst(0);
		shape.radius = (dist + this.trailEffectOffset) * 0.5f;
		this.rayParticle.transform.position = start + dir * dist * 0.5f;
		this.rayParticle.transform.right = dir;
		burst.count = Mathf.Max(dist * 0.5f, 2f);
		emission.SetBurst(0, burst);
		this.onHitParticle.transform.position = start + dir * dist;
		if (reflected)
		{
			this.rayParticle.Simulate(0.11f);
		}
		this.rayParticle.Play();
		this.onHitParticle.Play();
	}

	// Token: 0x040005C7 RID: 1479
	private Fix maxDistance = (Fix)100L;

	// Token: 0x040005C8 RID: 1480
	public Fix tripleRaycastRadius;

	// Token: 0x040005C9 RID: 1481
	public LayerMask collisionMask;

	// Token: 0x040005CA RID: 1482
	public LayerMask collisionMaskNoWater;

	// Token: 0x040005CB RID: 1483
	public float raycastEffectSpacing;

	// Token: 0x040005CC RID: 1484
	public GameObject WaterExplosion;

	// Token: 0x040005CD RID: 1485
	public GameObject WaterRing;

	// Token: 0x040005CE RID: 1486
	private ParticleSystem rayParticle;

	// Token: 0x040005CF RID: 1487
	private ParticleSystem onHitParticle;

	// Token: 0x040005D0 RID: 1488
	private const int MaxSpawnParticles = 10;

	// Token: 0x040005D1 RID: 1489
	private ParticleSystem[] onSpawnParticle;

	// Token: 0x040005D2 RID: 1490
	public ParticleSystem RaycastParticlePrefab;

	// Token: 0x040005D3 RID: 1491
	public ParticleSystem OnHitParticlePrefab;

	// Token: 0x040005D4 RID: 1492
	public ParticleSystem onSpawnParticlePrefab;

	// Token: 0x040005D5 RID: 1493
	public BoplBody bounceBallPrefab;

	// Token: 0x040005D6 RID: 1494
	private float spawnInParticleScaleX;

	// Token: 0x040005D7 RID: 1495
	private float spawnInParticleScaleY;

	// Token: 0x040005D8 RID: 1496
	private float spawnInParticleRadius;

	// Token: 0x040005D9 RID: 1497
	private FixTransform fixTrans;

	// Token: 0x040005DA RID: 1498
	public Fix f005 = (Fix)0.05;

	// Token: 0x040005DB RID: 1499
	public Fix f032 = (Fix)0.32;

	// Token: 0x040005DC RID: 1500
	public Fix f001 = (Fix)0.01;

	// Token: 0x040005DD RID: 1501
	public Fix f03 = (Fix)0.3;

	// Token: 0x040005DE RID: 1502
	public Fix f022 = (Fix)0.22;

	// Token: 0x040005DF RID: 1503
	public bool useOldPlatformBehaviour;

	// Token: 0x040005E0 RID: 1504
	public Boulder boulderPrefab;

	// Token: 0x040005E1 RID: 1505
	public NamedSpriteList boulderSprites;

	// Token: 0x040005E2 RID: 1506
	public Fix boulderSpeed;

	// Token: 0x040005E3 RID: 1507
	public ParticleSystem wallSparkParticlePrefab;

	// Token: 0x040005E4 RID: 1508
	public Fix PlatformShakeDuration;

	// Token: 0x040005E5 RID: 1509
	public Fix platformShake;

	// Token: 0x040005E6 RID: 1510
	public DuplicatePlatformEffect platformEffect;

	// Token: 0x040005E7 RID: 1511
	private static List<int> updatableIdBuffer = new List<int>(32);

	// Token: 0x040005E8 RID: 1512
	public const int lifespanFrames = 1800;

	// Token: 0x040005E9 RID: 1513
	public float trailEffectOffset = 1.5f;
}
