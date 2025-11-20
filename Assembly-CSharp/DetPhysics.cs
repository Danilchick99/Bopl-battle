using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200004A RID: 74
public class DetPhysics : MonoBehaviour
{
	// Token: 0x060001E6 RID: 486 RVA: 0x0001202C File Offset: 0x0001022C
	public static DetPhysics Get()
	{
		return DetPhysics.instance;
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x00012034 File Offset: 0x00010234
	private void Awake()
	{
		DetPhysics.instance = this;
		this.ropes = new RopeBodyList();
		DetPhysics.wallLayer = LayerMask.NameToLayer("wall");
		DetPhysics.affectorLayer = LayerMask.NameToLayer("RigidBodyAffector");
		DetPhysics.playerLayer = LayerMask.NameToLayer("Player");
		DetPhysics.projectileLayer = LayerMask.NameToLayer("Projectile");
		DetPhysics.terrainLayer = LayerMask.NameToLayer("NonLethalTerrain");
		DetPhysics.lethalterrainLayer = LayerMask.NameToLayer("LethalTerrain");
		DetPhysics.orbLayer = LayerMask.NameToLayer("orb");
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x000120BB File Offset: 0x000102BB
	public void OnDestroy()
	{
		this.ropes.Dispose();
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x000120C8 File Offset: 0x000102C8
	public void SimulateRopes_parallel(Fix SimDeltaTime)
	{
		DetPhysics.Get();
		if (SimDeltaTime == Fix.Zero)
		{
			SimDeltaTime = GameTime.FixedTimeStep * (Fix)0.1;
		}
		this.SimDeltaTimeThisFrame = SimDeltaTime;
		Parallel.ForEach<RopeBody>(this.ropes.ropeBodies, new Action<RopeBody, ParallelLoopState>(this.SimulateRope));
	}

	// Token: 0x060001EA RID: 490 RVA: 0x00012128 File Offset: 0x00010328
	public void VeryLateRopeUpdate()
	{
		for (int i = 0; i < this.ropes.ropeBodies.Length; i++)
		{
			this.ropes.ropeBodies[i].disabledThisFrame = false;
		}
	}

	// Token: 0x060001EB RID: 491 RVA: 0x00012160 File Offset: 0x00010360
	public void UpdateRopeMesh_parallell()
	{
		DetPhysics.levelTypeThisFrame = Constants.leveltype;
		Parallel.ForEach<RopeBody>(this.ropes.ropeBodies, new Action<RopeBody>(this.UpdateRopeMesh));
	}

	// Token: 0x060001EC RID: 492 RVA: 0x00012189 File Offset: 0x00010389
	private void UpdateRopeMesh(RopeBody body)
	{
		body.ropeMesh.UpdateMesh(body, DetPhysics.levelTypeThisFrame);
	}

	// Token: 0x060001ED RID: 493 RVA: 0x0001219C File Offset: 0x0001039C
	public void SimulateRope(RopeBody body, ParallelLoopState loopstate)
	{
		if (!body.enabled)
		{
			return;
		}
		Vec2 v;
		Vec2 v2;
		Fix fix;
		Fix fix2;
		if (body.hookHasArrived)
		{
			v = body.force_start;
			v2 = body.force_end;
			fix = body.mass_start;
			fix2 = body.mass_end;
		}
		else
		{
			v = Vec2.zero;
			v2 = Vec2.zero;
			fix = Fix.One;
			fix2 = Fix.One;
		}
		Vec2 v3 = Vec2.down * this.ropeGravity * ((DetPhysics.levelTypeThisFrame == LevelType.space) ? ((Fix)0.5) : Fix.One);
		int num = body.segmentCount - 1;
		Vec2 vec = body.segment[0];
		body.segment[0] = (Fix)2L * body.segment[0] - body.segmentPrev[0] + this.SimDeltaTimeThisFrame * v;
		body.segmentPrev[0] = vec;
		Fix.One / (Fix)((long)num);
		for (int i = 1; i < num; i++)
		{
			Vec2 vec2 = body.segment[i];
			body.segment[i] = (Fix)2L * body.segment[i] - body.segmentPrev[i] + this.SimDeltaTimeThisFrame * v3;
			body.segmentPrev[i] = vec2;
		}
		Vec2 vec3 = body.segment[num];
		body.segment[num] = (Fix)2L * body.segment[num] - body.segmentPrev[num] + this.SimDeltaTimeThisFrame * v2;
		body.segmentPrev[num] = vec3;
		Fix fix3 = (Fix)0.5f;
		for (int j = 0; j < this.ropeRelaxationIterations; j++)
		{
			Vec2 v4 = body.segment[1] - body.segment[0];
			Fix fix4 = Vec2.Magnitude(v4);
			if (!(fix4 == Fix.Zero))
			{
				Fix s = -fix4;
				Vec2 v5 = v4 / fix4;
				body.segment[1] += s * v5 * fix;
				body.segment[0] -= s * v5 * (Fix.One - fix);
				for (int k = 1; k < body.segmentCount - 2; k++)
				{
					v4 = body.segment[k] - body.segment[k + 1];
					fix4 = Vec2.Magnitude(v4);
					if (!(fix4 == Fix.Zero))
					{
						s = body.segmentSeparation - fix4;
						v5 = v4 / fix4;
						body.segment[k] += s * v5 * fix3;
						body.segment[k + 1] -= s * v5 * fix3;
					}
				}
				v4 = body.segment[body.segmentCount - 2] - body.segment[body.segmentCount - 1];
				fix4 = Vec2.Magnitude(v4);
				if (!(fix4 == Fix.Zero))
				{
					s = -fix4;
					v5 = v4 / fix4;
					body.segment[body.segmentCount - 2] += s * v5 * fix2;
					body.segment[body.segmentCount - 1] -= s * v5 * (Fix.One - fix2);
				}
			}
		}
		Fix y = DetPhysics.Get().platformStretchiness / (body.segmentSeparation * body.segmentSeparation);
		for (int l = 0; l < body.nrOfCollidingRects; l++)
		{
			RoundedRect roundedRect = this.roundedRects.colliders[body.collidingRoundedRects[l]];
			for (int m = 1; m < body.segmentCount - 1; m++)
			{
				if (roundedRect.OverlapPoint(body.segment[m]))
				{
					Vec2 closestPoint = roundedRect.GetClosestPoint(body.segment[m]);
					body.segment[m] = closestPoint;
					if (!(body.mass_end == fix3) && !(body.mass_start == fix3))
					{
						Fix t = Fix.Clamp01(Vec2.SqrMagnitude(body.segment[m] - body.segment[m - 1]) * y) * (Fix)0.5;
						body.segment[m] = Vec2.Lerp(body.segment[m], body.segment[m - 1], t);
						closestPoint = roundedRect.GetClosestPoint(body.segment[m]);
						body.segment[m] = closestPoint;
					}
				}
			}
		}
		body.nrOfCollidingRects = 0;
	}

	// Token: 0x060001EE RID: 494 RVA: 0x000127A0 File Offset: 0x000109A0
	public int AddBeamBody(DetPhysics.BeamBody body)
	{
		this.beamBodies[this.beamsThisFrame] = body;
		int num = this.beamsThisFrame;
		this.beamsThisFrame = num + 1;
		return num;
	}

	// Token: 0x060001EF RID: 495 RVA: 0x000127D0 File Offset: 0x000109D0
	public void UpdateBeams()
	{
		for (int i = 0; i < this.totalBeamsLastFrame; i++)
		{
			this.beamRolesLastFrame[i] = this.beamRoles[i];
		}
		Array.Copy(this.lineIdtoInd.keys, this.map_keysLastFrame, this.lineIdtoInd.entryCount);
		Array.Copy(this.lineIdtoInd.values, this.map_ValuesLastFrame, this.lineIdtoInd.entryCount);
		this.keyCountLastFrame = this.lineIdtoInd.entryCount;
		Array.Clear(this.beamWasReflected, 0, this.beamWasReflected.Length);
		this.idReflectedLastFrame.Clear();
		for (int j = 0; j < this.keyCountLastFrame; j++)
		{
			if (this.lineIdtoInd.GetIndex(this.map_keysLastFrame[j]) >= 0 && this.beamIsReflected[(int)this.map_ValuesLastFrame[j]])
			{
				this.idReflectedLastFrame.Add(this.map_keysLastFrame[j]);
			}
		}
		this.lineIdtoInd.Clear();
		Array.Clear(this.beamRoles, 0, this.beamRoles.Length);
		for (int k = 0; k < Math.Max(this.totalBeamsLastFrame, this.beamsThisFrame); k++)
		{
			this.beamParentInd[k] = -1;
		}
		for (int l = 0; l < this.beamsThisFrame; l++)
		{
			this.lineIdtoInd.Add(this.beamBodies[l].id, (short)l);
		}
		this.initialBeamCount = this.beamsThisFrame;
		for (int m = 0; m < this.beamsThisFrame; m++)
		{
			this.RaycastBeam(m);
		}
		for (int n = 0; n < this.idReflectedLastFrame.Count; n++)
		{
			short num;
			if (this.lineIdtoInd.TryGetValue(this.idReflectedLastFrame[n], out num))
			{
				this.beamWasReflected[(int)num] = true;
			}
		}
		for (int num2 = 0; num2 < this.crossingsLastFrameCount; num2++)
		{
			short indA;
			short indB;
			Vec2 distAlongAB;
			if (this.lineIdtoInd.TryGetValue(this.crossingsLastFrame[num2].idA, out indA) && this.lineIdtoInd.TryGetValue(this.crossingsLastFrame[num2].idB, out indB) && this.IntersectBeams((int)indA, (int)indB, out distAlongAB))
			{
				this.crossBeams((int)indA, (int)indB, this.crossingsLastFrame[num2].ageTicks, distAlongAB);
			}
		}
		for (int num3 = 0; num3 < this.initialBeamCount; num3++)
		{
			if (this.beamRoles[num3] == DetPhysics.BeamRole.Single || this.beamRoles[num3] == DetPhysics.BeamRole.MaybeChild)
			{
				int num4 = -1;
				Vec2 vec = new Vec2(Fix.MaxValue, Fix.MaxValue);
				for (int num5 = num3 + 1; num5 < this.initialBeamCount; num5++)
				{
					if (this.beamRoles[num5] == DetPhysics.BeamRole.Single || this.beamRoles[num5] == DetPhysics.BeamRole.MaybeChild)
					{
						short indA2 = (short)num3;
						short num6 = (short)num5;
						Vec2 vec2;
						if (this.IntersectBeams((int)indA2, (int)num6, out vec2) && vec2.x < vec.x)
						{
							vec = vec2;
							num4 = (int)num6;
						}
					}
				}
				if (num4 >= 0)
				{
					this.crossBeams(num3, num4, 0, vec);
					AudioManager.Get().Play("beamsCrossed");
				}
			}
		}
		for (int num7 = 0; num7 < this.crossingsThisFrameCount; num7++)
		{
			this.crossingsLastFrame[num7] = new DetPhysics.BeamCrossingRecord
			{
				ageTicks = this.crossingsThisFrame[num7].ageTicks + 1,
				idA = this.beamBodies[(int)this.crossingsThisFrame[num7].indA].id,
				idB = this.beamBodies[(int)this.crossingsThisFrame[num7].indB].id
			};
		}
		for (int num8 = 0; num8 < this.beamsThisFrame; num8++)
		{
			if (this.beamRoles[num8] == DetPhysics.BeamRole.MaybeChild || this.beamRoles[num8] == DetPhysics.BeamRole.Child)
			{
				for (int num9 = (int)this.beamParentInd[num8]; num9 >= 0; num9 = (int)this.beamParentInd[num9])
				{
					DetPhysics.BeamRole beamRole = this.beamRoles[num9];
					DetPhysics.BeamBody[] array = this.beamBodies;
					int num10 = num9;
					array[num10].scale = array[num10].scale + this.beamBodies[num8].scale;
					if (this.beamRoles[num8] == DetPhysics.BeamRole.MaybeChild)
					{
						this.beamBodies[num9].colors = this.beamBodies[num9].colors.Mix(this.beamBodies[num8].colors);
					}
					if (beamRole != DetPhysics.BeamRole.MaybeChild && beamRole != DetPhysics.BeamRole.Child && beamRole != DetPhysics.BeamRole.ParentAndChild)
					{
						break;
					}
				}
			}
		}
		int num11 = 0;
		for (int num12 = 0; num12 < this.beamsThisFrame; num12++)
		{
			if (this.beamIsReflected[num12])
			{
				if (!this.beamWasReflected[num12])
				{
					AudioManager.Get().PlayRandomWithPrefix("beamSparks", 0f);
				}
				DetPhysics.BeamBody beamBody = this.beamBodies[num12];
				beamBody.position += beamBody.direction * (beamBody.distance - this.beamReflectionDistance[num12]);
				beamBody.distance = this.beamReflectionDistance[num12];
				beamBody.direction = new Vec2(beamBody.direction.x, -beamBody.direction.y);
				beamBody.id = -beamBody.id;
				this.beamBodies[this.beamsThisFrame + num11] = beamBody;
				DetPhysics.BeamBody[] array2 = this.beamBodies;
				int num13 = num12;
				array2[num13].distance = array2[num13].distance - this.beamReflectionDistance[num12];
				this.beamRoles[this.beamsThisFrame + num11] = this.beamRoles[num12];
				this.beamRoles[num12] = ((this.beamRoles[num12] == DetPhysics.BeamRole.Child) ? DetPhysics.BeamRole.Single : this.beamRoles[num12]);
				this.beamRoles[num12] = ((this.beamRoles[num12] == DetPhysics.BeamRole.ParentAndChild) ? DetPhysics.BeamRole.Parent : this.beamRoles[num12]);
				this.beamRoles[num12] = ((this.beamRoles[num12] == DetPhysics.BeamRole.ChildWithEffect) ? DetPhysics.BeamRole.Single : this.beamRoles[num12]);
				this.beamRoles[num12] = ((this.beamRoles[num12] == DetPhysics.BeamRole.MaybeChild) ? DetPhysics.BeamRole.Single : this.beamRoles[num12]);
				this.beamIsReflected[this.beamsThisFrame + num11] = false;
				this.beamRaycastHitRRs[this.beamsThisFrame + num11] = this.beamRaycastHitRRs[num12];
				this.lineIdtoInd.Add(beamBody.id, (short)(this.beamsThisFrame + num11));
				num11++;
			}
		}
		for (int num14 = 0; num14 < this.beamsThisFrame + num11; num14++)
		{
			Debug.DrawLine((Vector2)this.beamBodies[num14].position, (Vector2)this.beamBodies[num14].position + (Vector2)(this.beamBodies[num14].direction * this.beamBodies[num14].distance), Color.magenta, (float)GameTime.FixedTimeStep);
		}
		this.renderBeams(num11);
		this.totalBeamsLastFrame = this.beamsThisFrame;
		this.crossingsLastFrameCount = this.crossingsThisFrameCount;
		this.crossingsThisFrameCount = 0;
		this.beamsThisFrame = 0;
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00012F4C File Offset: 0x0001114C
	private void renderBeams(int reflectedBeamsThisFrame)
	{
		int num = this.beamsThisFrame + reflectedBeamsThisFrame;
		for (int i = 0; i < this.keyCountLastFrame; i++)
		{
			int num2 = (int)this.map_ValuesLastFrame[i];
			if (this.lineIdtoInd.ContainsKey(this.map_keysLastFrame[i]))
			{
				beamAfterEffect beamAfterEffect = UnityEngine.Object.Instantiate<beamAfterEffect>(this.beamAfterEffectPrefab, this.beamObjectPool[num2].transform.position, this.beamObjectPool[num2].transform.rotation);
				beamAfterEffect.transform.localScale = this.beamObjectPool[num2].beamEffect.red.transform.localScale;
				beamAfterEffect.SetColors(this.beamObjectPool[num2].beamEffect.orangeCol, this.beamObjectPool[num2].beamEffect.redCol);
				beamAfterEffect.spriteRen.material.SetFloat("_Scale", this.beamObjectPool[num2].beamEffect.red.transform.localScale.x);
				AudioManager.Get().Play("beamEnd");
				if (this.beamHitEffectPool[num2] != null && this.beamRolesLastFrame[num2] != DetPhysics.BeamRole.MaybeChild && this.beamRolesLastFrame[num2] != DetPhysics.BeamRole.Child && this.beamRolesLastFrame[num2] != DetPhysics.BeamRole.ParentAndChild)
				{
					ParticleSystem particleSystem = UnityEngine.Object.Instantiate<ParticleSystem>(this.beamAfterHitEffectPrefab, this.beamHitEffectPool[num2].transform.position, this.beamHitEffectPool[num2].transform.rotation);
					particleSystem.transform.localScale = this.beamHitEffectPool[num2].transform.localScale;
					ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particleSystem.colorOverLifetime;
					Color color = this.beamHitEffectPool[num2].orange.spriteRen.color;
					Color color2 = this.beamHitEffectPool[num2].red.spriteRen.color;
					color.a = 0.25f;
					color2.a = 0.25f;
					colorOverLifetime.color = new ParticleSystem.MinMaxGradient(color, color2);
				}
			}
		}
		for (int j = 0; j < num; j++)
		{
			if (this.beamObjectPool[j] == null || this.beamObjectPool[j].IsDestroyed)
			{
				DetPhysics.BeamBody beamBody = this.beamBodies[j];
				this.beamObjectPool[j] = FixTransform.InstantiateFixed<BeamObject>(this.beamObjectPrefab, beamBody.position);
				this.beamObjectPool[j].SetDimensions(beamBody.position, this.beamWidth * beamBody.scale, beamBody.direction, beamBody.distance, beamBody.timePassed, this.beamWidthAnim, beamBody.ownerId, beamBody.id);
				this.beamObjectPool[j].beamEffect.SetColors(beamBody.colors);
				this.beamObjectPool[j].Initialize();
			}
			else if (!this.beamObjectPool[j].gameObject.activeSelf)
			{
				this.beamObjectPool[j].gameObject.SetActive(true);
			}
		}
		int num3 = num;
		while (num3 < this.beamObjectPool.Length && this.beamObjectPool[num3] != null && !this.beamObjectPool[num3].IsDestroyed && this.beamObjectPool[num3].gameObject.activeSelf)
		{
			this.beamObjectPool[num3].gameObject.SetActive(false);
			num3++;
		}
		for (int k = 0; k < num; k++)
		{
			DetPhysics.BeamBody beamBody2 = this.beamBodies[k];
			if (this.beamRoles[k] == DetPhysics.BeamRole.Parent || this.beamRoles[k] == DetPhysics.BeamRole.ParentAndChild)
			{
				beamBody2.position += beamBody2.direction * this.beamParentOffset;
				beamBody2.distance -= this.beamParentOffset;
			}
			this.beamObjectPool[k].SetDimensions(beamBody2.position, this.beamWidth * beamBody2.scale, beamBody2.direction, beamBody2.distance, beamBody2.timePassed, this.beamWidthAnim, beamBody2.ownerId, beamBody2.id);
			this.beamObjectPool[k].beamEffect.SetColors(beamBody2.colors);
		}
		for (int l = 0; l < num; l++)
		{
			if (this.beamHitEffectPool[l] == null)
			{
				Vec2 v = this.beamBodies[l].position + this.beamBodies[l].direction * this.beamBodies[l].distance;
				this.beamHitEffectPool[l] = UnityEngine.Object.Instantiate<BeamHitAnim>(this.hitEffectPrefab, (Vector3)v, Quaternion.identity);
			}
			else
			{
				this.beamHitEffectPool[l].gameObject.SetActive(true);
			}
		}
		for (int m = num; m < this.beamHitEffectPool.Length; m++)
		{
			if (this.beamHitEffectPool[m] != null && this.beamHitEffectPool[m].gameObject.activeSelf)
			{
				this.beamHitEffectPool[m].gameObject.SetActive(false);
			}
		}
		for (int n = 0; n < num; n++)
		{
			if (this.beamRoles[n] == DetPhysics.BeamRole.Child || this.beamRoles[n] == DetPhysics.BeamRole.ParentAndChild || this.beamRoles[n] == DetPhysics.BeamRole.MaybeChild)
			{
				this.beamHitEffectPool[n].gameObject.SetActive(false);
			}
		}
		for (int num4 = 0; num4 < num; num4++)
		{
			if (this.beamRoles[num4] != DetPhysics.BeamRole.Child && this.beamRoles[num4] != DetPhysics.BeamRole.ParentAndChild && this.beamRoles[num4] != DetPhysics.BeamRole.MaybeChild)
			{
				Vec2 vec = this.beamBodies[num4].position + this.beamBodies[num4].direction * this.beamBodies[num4].distance;
				Vec2 v2 = this.beamBodies[num4].direction;
				if (this.beamIsReflected[num4] && num4 < this.beamsThisFrame)
				{
					v2 = -Vec2.up;
				}
				else if (this.beamRaycastHitRRs[num4] != null && !this.beamRaycastHitRRs[num4].IsDestroyed && this.beamRoles[num4] != DetPhysics.BeamRole.ChildWithEffect)
				{
					if (this.beamRaycastHitRRs[num4].gameObject.layer == DetPhysics.wallLayer || this.beamRaycastHitRRs[num4].gameObject.layer == DetPhysics.terrainLayer || this.beamRaycastHitRRs[num4].gameObject.layer == DetPhysics.lethalterrainLayer)
					{
						IPhysicsCollider component = this.beamRaycastHitRRs[num4].GetComponent<IPhysicsCollider>();
						if (component != null && !component.IsDestroyed && vec.y > Constants.WATER_HEIGHT + (Fix)1L && !GameTime.IsTimeStoppedFor(this.beamBodies[num4].ownerId))
						{
							Fix s = Fix.Min(this.beamBodies[num4].scale, (Fix)40L);
							component.AddForce(v2 * this.beamPlatformPushForce * s);
							v2 = -component.NormalAtPoint(vec);
						}
					}
					else if (this.beamRaycastHitRRs[num4].gameObject.layer == DetPhysics.orbLayer)
					{
						Orb component2 = this.beamRaycastHitRRs[num4].GetComponent<Orb>();
						if (component2 != null && !component2.IsDestroyed)
						{
							component2.ApplyBeam(this.beamBodies[num4]);
						}
					}
					else if (this.beamRaycastHitRRs[num4].gameObject.layer == DetPhysics.affectorLayer && !GameTime.IsTimeStoppedFor(this.beamBodies[num4].ownerId))
					{
						BlackHole component3 = this.beamRaycastHitRRs[num4].GetComponent<BlackHole>();
						if (component3 != null && !component3.IsDestroyed)
						{
							Fix s2 = Fix.Min(this.beamBodies[num4].scale, (Fix)40L);
							component3.AddForceLessMassInfluence(v2 * this.beamBlackHolePushForce * s2);
						}
					}
					else if (this.beamRaycastHitRRs[num4].gameObject.layer == DetPhysics.playerLayer)
					{
						BoplBody component4 = this.beamRaycastHitRRs[num4].GetComponent<BoplBody>();
						if (component4 != null && !component4.IsDestroyed)
						{
							Fix s3 = Fix.Min(this.beamBodies[num4].scale, (Fix)40L);
							component4.AddForce(v2 * this.beamRigidBodyPushFOrce * s3, ForceMode2D.Force);
						}
					}
				}
				Quaternion rotation = Quaternion.FromToRotation(Vector3.right, (Vector3)v2);
				this.beamHitEffectPool[num4].transform.position = (Vector3)vec;
				this.beamHitEffectPool[num4].transform.rotation = rotation;
				float num5 = (float)this.beamBodies[num4].scale * 0.6f + 0.4f;
				this.beamHitEffectPool[num4].transform.localScale = new Vector3(num5, num5, 1f);
				this.beamHitEffectPool[num4].SetColors(this.beamBodies[num4].colors);
			}
		}
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x000138E8 File Offset: 0x00011AE8
	private bool IntersectBeams(int indA, int indB, out Vec2 distAlongAB)
	{
		Vec2 position = this.beamBodies[indA].position;
		Vec2 direction = this.beamBodies[indA].direction;
		Fix fix = this.beamBodies[indA].distance - (this.beamIsReflected[indA] ? this.beamReflectionDistance[indA] : Fix.Zero);
		Vec2 position2 = this.beamBodies[indB].position;
		Vec2 direction2 = this.beamBodies[indB].direction;
		Fix fix2 = this.beamBodies[indB].distance - (this.beamIsReflected[indB] ? this.beamReflectionDistance[indB] : Fix.Zero);
		bool flag = this.beamWasReflected[indA] && this.beamIsReflected[indA];
		bool flag2 = (this.beamWasReflected[indB] && this.beamIsReflected[indB]) || !flag;
		distAlongAB = Vec2.zero;
		int num = 0;
		Fix y = Fix.MaxValue;
		Vec2 vec = new Vec2(Fix.MaxValue, Fix.MaxValue);
		Vec2 vec2 = new Vec2(Fix.MaxValue, Fix.MaxValue);
		Vec2 vec3 = new Vec2(Fix.MaxValue, Fix.MaxValue);
		Vec2 vec4 = new Vec2(Fix.MaxValue, Fix.MaxValue);
		if (PhysTools.LineToLineIntersection(position, direction, fix, position2, direction2, fix2, out vec))
		{
			num++;
			if (flag2)
			{
				y = vec.x;
				distAlongAB = vec;
			}
			else if (!flag2)
			{
				y = vec.y;
				distAlongAB = vec;
			}
		}
		if (this.beamIsReflected[indA])
		{
			Vec2 posA = position + direction * fix;
			Vec2 dirA = new Vec2(direction.x, -direction.y);
			Fix lengthA = this.beamReflectionDistance[indA];
			if (PhysTools.LineToLineIntersection(posA, dirA, lengthA, position2, direction2, fix2, out vec2))
			{
				vec2.x += fix;
				num++;
				if (flag2 && vec2.x < y)
				{
					y = vec2.x;
					distAlongAB = vec2;
				}
				else if (!flag2 && vec2.y < y)
				{
					y = vec2.y;
					distAlongAB = vec2;
				}
			}
		}
		if (this.beamIsReflected[indB])
		{
			Vec2 posB = position2 + direction2 * fix2;
			Vec2 dirB = new Vec2(direction2.x, -direction2.y);
			Fix lengthB = this.beamReflectionDistance[indB];
			if (PhysTools.LineToLineIntersection(position, direction, fix, posB, dirB, lengthB, out vec3))
			{
				vec3.y += fix2;
				num++;
				if (flag2 && vec3.x < y)
				{
					y = vec3.x;
					distAlongAB = vec3;
				}
				else if (!flag2 && vec.y < y)
				{
					y = vec3.y;
					distAlongAB = vec3;
				}
			}
		}
		if (this.beamIsReflected[indA] && this.beamIsReflected[indB])
		{
			Vec2 posA2 = position + direction * fix;
			Vec2 dirA2 = new Vec2(direction.x, -direction.y);
			Fix lengthA2 = this.beamReflectionDistance[indA];
			Vec2 posB2 = position2 + direction2 * fix2;
			Vec2 dirB2 = new Vec2(direction2.x, -direction2.y);
			Fix lengthB2 = this.beamReflectionDistance[indB];
			if (PhysTools.LineToLineIntersection(posA2, dirA2, lengthA2, posB2, dirB2, lengthB2, out vec4))
			{
				vec4.x += fix;
				vec4.y += fix2;
				num++;
				if (flag2 && vec4.x < y)
				{
					y = vec4.x;
					distAlongAB = vec4;
				}
				else if (!flag2 && vec4.y < y)
				{
					y = vec4.y;
					distAlongAB = vec4;
				}
			}
		}
		return num > 0;
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x00013D20 File Offset: 0x00011F20
	private bool IntersectBeams_minimizedAlongB(int indA, int indB, out Vec2 distAlongAB)
	{
		Vec2 position = this.beamBodies[indA].position;
		Vec2 direction = this.beamBodies[indA].direction;
		Fix fix = this.beamBodies[indA].distance - (this.beamIsReflected[indA] ? this.beamReflectionDistance[indA] : Fix.Zero);
		Vec2 position2 = this.beamBodies[indB].position;
		Vec2 direction2 = this.beamBodies[indB].direction;
		Fix fix2 = this.beamBodies[indB].distance - (this.beamIsReflected[indB] ? this.beamReflectionDistance[indB] : Fix.Zero);
		distAlongAB = Vec2.zero;
		int num = 0;
		Fix y = Fix.MaxValue;
		Vec2 vec = new Vec2(Fix.MaxValue, Fix.MaxValue);
		Vec2 vec2 = new Vec2(Fix.MaxValue, Fix.MaxValue);
		Vec2 vec3 = new Vec2(Fix.MaxValue, Fix.MaxValue);
		Vec2 vec4 = new Vec2(Fix.MaxValue, Fix.MaxValue);
		if (PhysTools.LineToLineIntersection(position, direction, fix, position2, direction2, fix2, out vec))
		{
			num++;
			y = vec.y;
			distAlongAB = vec;
		}
		if (this.beamIsReflected[indA])
		{
			Vec2 posA = position + direction * fix;
			Vec2 dirA = new Vec2(direction.x, -direction.y);
			Fix lengthA = this.beamReflectionDistance[indA];
			if (PhysTools.LineToLineIntersection(posA, dirA, lengthA, position2, direction2, fix2, out vec2))
			{
				vec2.x += fix;
				num++;
				if (vec2.y < y)
				{
					y = vec2.y;
					distAlongAB = vec2;
				}
			}
		}
		if (this.beamIsReflected[indB])
		{
			Vec2 posB = position2 + direction2 * fix2;
			Vec2 dirB = new Vec2(direction2.x, -direction2.y);
			Fix lengthB = this.beamReflectionDistance[indB];
			if (PhysTools.LineToLineIntersection(position, direction, fix, posB, dirB, lengthB, out vec3))
			{
				vec3.y += fix2;
				num++;
				if (vec.y < y)
				{
					y = vec3.y;
					distAlongAB = vec3;
				}
			}
		}
		if (this.beamIsReflected[indA] && this.beamIsReflected[indB])
		{
			Vec2 posA2 = position + direction * fix;
			Vec2 dirA2 = new Vec2(direction.x, -direction.y);
			Fix lengthA2 = this.beamReflectionDistance[indA];
			Vec2 posB2 = position2 + direction2 * fix2;
			Vec2 dirB2 = new Vec2(direction2.x, -direction2.y);
			Fix lengthB2 = this.beamReflectionDistance[indB];
			if (PhysTools.LineToLineIntersection(posA2, dirA2, lengthA2, posB2, dirB2, lengthB2, out vec4))
			{
				vec4.x += fix;
				vec4.y += fix2;
				num++;
				if (vec4.y < y)
				{
					y = vec4.y;
					distAlongAB = vec4;
				}
			}
		}
		return num > 0;
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x00014080 File Offset: 0x00012280
	private void crossBeams(int indA, int indB, int ageTicks, Vec2 distAlongAB)
	{
		this.beamRoles[indA] = DetPhysics.BeamRole.Child;
		this.beamRoles[indB] = DetPhysics.BeamRole.Child;
		DetPhysics.BeamBody beamBody = this.beamBodies[indA];
		DetPhysics.BeamBody beamBody2 = this.beamBodies[indB];
		Fix fix = beamBody.distance - this.beamReflectionDistance[indA];
		Fix y = beamBody2.distance - this.beamReflectionDistance[indB];
		Fix fix2 = distAlongAB.x - fix;
		Fix fix3 = distAlongAB.y - y;
		Fix x = distAlongAB.x;
		Fix y2 = distAlongAB.y;
		Vec2 v = beamBody.direction;
		Vec2 u = beamBody2.direction;
		Vec2 v2;
		Vec2 vec3;
		if (x > fix && y2 > y)
		{
			Vec2 vec = new Vec2(beamBody2.direction.x, -beamBody2.direction.y);
			Vec2 vec2 = new Vec2(beamBody.direction.x, -beamBody.direction.y);
			v2 = beamBody.position + beamBody.direction * fix + vec2 * fix2;
			vec3 = Vec2.nlerp(vec, vec2, (Fix)0.5);
			this.beamReflectionDistance[indA] = fix2;
			this.beamReflectionDistance[indB] = fix3;
			this.beamIsReflected[indA] = true;
			this.beamIsReflected[indB] = true;
			v = vec2;
			u = vec;
		}
		else if (x > fix)
		{
			v2 = beamBody2.position + beamBody2.direction * y2;
			Vec2 vec4 = new Vec2(beamBody.direction.x, -beamBody.direction.y);
			vec3 = Vec2.nlerp(beamBody2.direction, vec4, (Fix)0.5);
			this.beamReflectionDistance[indA] = fix2;
			this.beamReflectionDistance[indB] = Fix.Zero;
			this.beamIsReflected[indA] = true;
			this.beamIsReflected[indB] = false;
			v = vec4;
		}
		else if (y2 > y)
		{
			v2 = beamBody.position + beamBody.direction * x;
			Vec2 vec5 = new Vec2(beamBody2.direction.x, -beamBody2.direction.y);
			vec3 = Vec2.nlerp(beamBody.direction, vec5, (Fix)0.5);
			this.beamReflectionDistance[indA] = Fix.Zero;
			this.beamReflectionDistance[indB] = fix3;
			this.beamIsReflected[indA] = false;
			this.beamIsReflected[indB] = true;
			v = vec5;
		}
		else
		{
			v2 = beamBody2.position + beamBody2.direction * y2;
			vec3 = Vec2.nlerp(beamBody2.direction, beamBody.direction, (Fix)0.5);
			this.beamIsReflected[indA] = false;
			this.beamIsReflected[indB] = false;
			this.beamReflectionDistance[indA] = Fix.Zero;
			this.beamReflectionDistance[indB] = Fix.Zero;
		}
		this.beamBodies[indA].distance = distAlongAB.x;
		this.beamBodies[indB].distance = distAlongAB.y;
		Fix y3 = -(Fix)0.5;
		int num;
		if (Vec2.Dot(v, u) < y3)
		{
			this.crossingsThisFrame[this.crossingsThisFrameCount] = new DetPhysics.BeamCrossing
			{
				ageTicks = ageTicks,
				indA = (short)indA,
				indB = (short)indB
			};
			this.crossingsThisFrameCount++;
			num = indA;
			this.beamRoles[indA] = DetPhysics.BeamRole.ChildWithEffect;
			this.beamRoles[indB] = DetPhysics.BeamRole.ChildWithEffect;
		}
		else
		{
			this.AddBeamBody(new DetPhysics.BeamBody
			{
				scale = Fix.Zero,
				colors = beamBody2.colors.Mix(beamBody.colors),
				position = v2 + vec3 * this.crossBeamOffset,
				timePassed = (Fix)((long)ageTicks) * GameTime.FixedTimeStep,
				distance = this.maxBeamDistance,
				direction = vec3,
				id = int.MaxValue - this.crossingsThisFrameCount - 1,
				ownerId = Constants.ENVIRONMENTAL_PLAYER_ID
			});
			num = this.beamsThisFrame - 1;
			this.lineIdtoInd.Add(this.beamBodies[num].id, (short)num);
			this.crossingsThisFrame[this.crossingsThisFrameCount] = new DetPhysics.BeamCrossing
			{
				ageTicks = ageTicks,
				indA = (short)indA,
				indB = (short)indB
			};
			this.crossingsThisFrameCount++;
			this.beamRoles[num] = DetPhysics.BeamRole.Parent;
			this.RaycastBeam(num);
			this.beamWasReflected[num] = false;
		}
		this.beamParentInd[indA] = (short)num;
		this.beamParentInd[indB] = (short)num;
		for (int i = 0; i < num; i++)
		{
			if (i != indA && i != indB && this.beamRoles[i] != DetPhysics.BeamRole.Single && this.beamRoles[i] != DetPhysics.BeamRole.MaybeChild && this.IntersectBeams_minimizedAlongB(num, i, out distAlongAB))
			{
				fix = this.beamBodies[num].distance - this.beamReflectionDistance[num];
				y = this.beamBodies[i].distance - this.beamReflectionDistance[i];
				fix2 = distAlongAB.x - fix;
				fix3 = distAlongAB.y - y;
				if (distAlongAB.x < this.beamBodies[num].distance)
				{
					this.beamBodies[num].distance = distAlongAB.x;
					this.beamRoles[num] = DetPhysics.BeamRole.ParentAndChild;
					this.beamParentInd[num] = (short)i;
					if (fix2 <= Fix.Zero)
					{
						this.beamIsReflected[num] = false;
						this.beamReflectionDistance[num] = Fix.Zero;
					}
					else
					{
						this.beamIsReflected[num] = true;
						this.beamReflectionDistance[num] = fix2;
					}
				}
			}
		}
		for (int j = 0; j < this.initialBeamCount; j++)
		{
			if ((this.beamRoles[j] == DetPhysics.BeamRole.Single || this.beamRoles[j] == DetPhysics.BeamRole.MaybeChild) && j != indA && j != indB)
			{
				if (this.IntersectBeams_minimizedAlongB(num, j, out distAlongAB))
				{
					fix = this.beamBodies[num].distance - this.beamReflectionDistance[num];
					y = this.beamBodies[j].distance - this.beamReflectionDistance[j];
					fix2 = distAlongAB.x - fix;
					fix3 = distAlongAB.y - y;
					if (distAlongAB.y < this.beamBodies[j].distance)
					{
						this.beamBodies[j].distance = distAlongAB.y;
						this.beamRoles[j] = DetPhysics.BeamRole.MaybeChild;
						this.beamParentInd[j] = (short)num;
						if (fix3 <= Fix.Zero)
						{
							this.beamIsReflected[j] = false;
							this.beamReflectionDistance[j] = Fix.Zero;
						}
						else
						{
							this.beamIsReflected[j] = true;
							this.beamReflectionDistance[j] = fix3;
						}
					}
				}
				if (this.IntersectBeams_minimizedAlongB(indA, j, out distAlongAB))
				{
					fix = this.beamBodies[indA].distance - this.beamReflectionDistance[indA];
					y = this.beamBodies[j].distance - this.beamReflectionDistance[j];
					fix2 = distAlongAB.x - fix;
					fix3 = distAlongAB.y - y;
					if (distAlongAB.y < this.beamBodies[j].distance)
					{
						this.beamBodies[j].distance = distAlongAB.y;
						this.beamParentInd[j] = (short)indA;
						this.beamRoles[j] = DetPhysics.BeamRole.MaybeChild;
						if (fix3 <= Fix.Zero)
						{
							this.beamIsReflected[j] = false;
							this.beamReflectionDistance[j] = Fix.Zero;
						}
						else
						{
							this.beamIsReflected[j] = true;
							this.beamReflectionDistance[j] = fix3;
						}
					}
				}
				if (this.IntersectBeams_minimizedAlongB(indB, j, out distAlongAB))
				{
					fix = this.beamBodies[indB].distance - this.beamReflectionDistance[indB];
					y = this.beamBodies[j].distance - this.beamReflectionDistance[j];
					fix2 = distAlongAB.x - fix;
					fix3 = distAlongAB.y - y;
					if (distAlongAB.y < this.beamBodies[j].distance)
					{
						this.beamBodies[j].distance = distAlongAB.y;
						this.beamRoles[j] = DetPhysics.BeamRole.MaybeChild;
						this.beamParentInd[j] = (short)indB;
						if (fix3 <= Fix.Zero)
						{
							this.beamIsReflected[j] = false;
							this.beamReflectionDistance[j] = Fix.Zero;
						}
						else
						{
							this.beamIsReflected[j] = true;
							this.beamReflectionDistance[j] = fix3;
						}
					}
				}
			}
		}
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x00014A54 File Offset: 0x00012C54
	public bool RaycastBeam(Vec2 pos, Vec2 dir, out Fix beamLength, out Fix beamRefl)
	{
		RaycastInformation raycastInformation = this.RaycastToClosest(pos, dir, this.maxBeamDistance, this.beamHitMask);
		bool flag = raycastInformation;
		if (raycastInformation.nearDist > this.maxBeamDistance)
		{
			raycastInformation.nearDist = this.maxBeamDistance;
		}
		beamRefl = Fix.Zero;
		beamLength = raycastInformation.nearDist;
		if (!flag || raycastInformation.nearPos.y < Constants.WATER_HEIGHT)
		{
			raycastInformation.nearPos = pos + dir * this.maxBeamDistance;
			if (Constants.leveltype != LevelType.space && raycastInformation.nearPos.y < Constants.WATER_HEIGHT)
			{
				Fix y = Constants.WATER_HEIGHT - pos.y;
				Vec2 vec = dir * this.maxBeamDistance;
				if (vec.y == 0L)
				{
					vec.y = (Fix)0.001;
				}
				Vec2 vec2 = new Vec2(vec.x * y / vec.y, y) + pos;
				Vec2 vec3 = dir;
				vec3.y = -vec3.y;
				if (Vec2.Dot(dir, Vec2.down) >= (Fix)0.997)
				{
					beamLength = Vec2.Distance(vec2, pos);
					return false;
				}
				RaycastInformation raycastInformation2 = this.RaycastToClosest(vec2, vec3, this.maxBeamDistance, this.beamHitMask);
				if (raycastInformation2.nearDist > this.maxBeamDistance)
				{
					raycastInformation2.nearDist = this.maxBeamDistance;
				}
				beamLength = Vec2.Distance(vec2, pos);
				beamRefl = raycastInformation2.nearDist;
				return true;
			}
		}
		return false;
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x00014C10 File Offset: 0x00012E10
	private void RaycastBeam(int ind)
	{
		RaycastInformation raycastInformation = this.RaycastToClosest(this.beamBodies[ind].position, this.beamBodies[ind].direction, this.maxBeamDistance, this.beamHitMask);
		bool flag = raycastInformation;
		if (raycastInformation.nearDist > this.maxBeamDistance)
		{
			raycastInformation.nearDist = this.maxBeamDistance;
		}
		this.beamIsReflected[ind] = false;
		this.beamReflectionDistance[ind] = Fix.Zero;
		this.beamRaycastHitRRs[ind] = raycastInformation.pp.fixTrans;
		if (!flag || raycastInformation.nearPos.y < Constants.WATER_HEIGHT)
		{
			raycastInformation.nearPos = this.beamBodies[ind].position + this.beamBodies[ind].direction * this.maxBeamDistance;
			if (Constants.leveltype != LevelType.space && raycastInformation.nearPos.y < Constants.WATER_HEIGHT)
			{
				Fix y = Constants.WATER_HEIGHT - this.beamBodies[ind].position.y;
				Vec2 vec = this.beamBodies[ind].direction * this.maxBeamDistance;
				if (vec.y == 0L)
				{
					vec.y = (Fix)0.001;
				}
				Vec2 vec2 = new Vec2(vec.x * y / vec.y, y) + this.beamBodies[ind].position;
				Vec2 direction = this.beamBodies[ind].direction;
				direction.y *= -Fix.One;
				if (Vec2.Dot(this.beamBodies[ind].direction, Vec2.down) >= (Fix)0.997)
				{
					this.beamBodies[ind].distance = Vec2.Distance(vec2, this.beamBodies[ind].position) + this.beamReflectionDistance[ind];
					return;
				}
				RaycastInformation raycastInformation2 = this.RaycastToClosest(vec2, direction, this.maxBeamDistance, this.beamHitMask);
				if (raycastInformation2.nearDist > this.maxBeamDistance)
				{
					raycastInformation2.nearDist = this.maxBeamDistance;
				}
				this.beamIsReflected[ind] = true;
				this.beamReflectionDistance[ind] = raycastInformation2.nearDist;
				this.beamRaycastHitRRs[ind] = raycastInformation2.pp.fixTrans;
				raycastInformation.nearDist = Vec2.Distance(vec2, this.beamBodies[ind].position) + this.beamReflectionDistance[ind];
			}
		}
		this.beamBodies[ind].distance = raycastInformation.nearDist;
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x00014F04 File Offset: 0x00013104
	public void AddObjectToDeleteList(FixTransform go, int frames)
	{
		this.duplicatedObjects.Add(new DetPhysics.DatedMonoUpdatable
		{
			obj = go,
			lifespanFrames = frames,
			offsetLastFrame = Vec2.zero,
			HierarchyNumberIfPermanent = -1
		});
		go.IsDuplicated = true;
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x00014F50 File Offset: 0x00013150
	public void AddObjectToDeleteList_lifespanUntilCalledAgain(FixTransform go, int HierarchyNumber)
	{
		this.duplicatedObjects.Add(new DetPhysics.DatedMonoUpdatable
		{
			obj = go,
			lifespanFrames = int.MaxValue,
			offsetLastFrame = Vec2.zero,
			HierarchyNumberIfPermanent = HierarchyNumber
		});
		go.IsDuplicated = true;
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x00014FA0 File Offset: 0x000131A0
	public void DeleteObjectFromDuplicateListWithId(int HierarchyNumber, int additionalDelayFrames)
	{
		for (int i = 0; i < this.duplicatedObjects.Count; i++)
		{
			DetPhysics.DatedMonoUpdatable datedMonoUpdatable = this.duplicatedObjects[i];
			if (datedMonoUpdatable.HierarchyNumberIfPermanent == HierarchyNumber && datedMonoUpdatable.lifespanFrames > DetPhysics.framesBeforeDuplicatesStartShaking + additionalDelayFrames)
			{
				datedMonoUpdatable.lifespanFrames = DetPhysics.framesBeforeDuplicatesStartShaking + additionalDelayFrames;
				this.duplicatedObjects[i] = datedMonoUpdatable;
				return;
			}
		}
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x00015004 File Offset: 0x00013204
	private void DeleteDuplicatedObject(DetPhysics.DatedMonoUpdatable dobj)
	{
		AudioManager.Get().PlayWithRandomPitchVariation("spawnOutDuplicate", 0.25f);
		ParticleSystem particleSystem = UnityEngine.Object.Instantiate<ParticleSystem>(this.duplicatorParticlePrefab, (Vector3)dobj.obj.position, Quaternion.identity);
		SpriteRenderer component = dobj.obj.GetComponent<SpriteRenderer>();
		particleSystem.shape.sprite = component.sprite;
		particleSystem.transform.rotation = dobj.obj.transform.rotation;
		Vector2 vector = component.bounds.size;
		if (dobj.obj.CompareTag("ResizablePlatform"))
		{
			DPhysicsRoundedRect component2 = component.GetComponent<DPhysicsRoundedRect>();
			Vector3 scale = (Vector3)(component2.CalcExtents() + new Vec2(component2.radius, component2.radius)) * 2f;
			scale.z = 1f;
			int num = (int)(Mathf.Max(vector.x * vector.y * 0.5f, 2f) * (float)component2.Scale * (float)component2.Scale);
			ParticleSystem component3 = particleSystem.transform.GetChild(0).GetComponent<ParticleSystem>();
			ParticleSystem.ShapeModule shape = component3.shape;
			ParticleSystem.EmissionModule emission = component3.emission;
			shape.shapeType = ParticleSystemShapeType.Rectangle;
			shape.scale = scale;
			ParticleSystem.Burst burst = emission.GetBurst(0);
			burst.count = (float)num;
			emission.SetBurst(0, burst);
			num = (int)(Mathf.Max(vector.x * vector.y * 0.02f, 2f) * (float)component2.Scale * (float)component2.Scale);
			ParticleSystem.ShapeModule shape2 = particleSystem.shape;
			ParticleSystem.EmissionModule emission2 = particleSystem.emission;
			ParticleSystem.Burst burst2 = emission2.GetBurst(0);
			burst2.count = (float)num;
			shape2.shapeType = ParticleSystemShapeType.Rectangle;
			shape2.scale = scale;
			emission2.SetBurst(0, burst2);
		}
		else
		{
			int num2 = (int)Mathf.Max(vector.x * vector.y * 0.5f, 2f);
			ParticleSystem component4 = particleSystem.transform.GetChild(0).GetComponent<ParticleSystem>();
			ParticleSystem.ShapeModule shape3 = component4.shape;
			ParticleSystem.EmissionModule emission3 = component4.emission;
			shape3.scale = new Vector3(shape3.scale.x * (float)dobj.obj.Scale, shape3.scale.y * (float)dobj.obj.Scale, 1f);
			shape3.sprite = component.sprite;
			ParticleSystem.Burst burst3 = emission3.GetBurst(0);
			burst3.count = (float)num2;
			emission3.SetBurst(0, burst3);
			num2 = (int)Mathf.Max(vector.x * vector.y * 0.02f, 2f);
			ParticleSystem.ShapeModule shape4 = particleSystem.shape;
			ParticleSystem.EmissionModule emission4 = particleSystem.emission;
			shape4.sprite = component.sprite;
			shape4.scale = new Vector3(shape4.scale.x * (float)dobj.obj.Scale, shape4.scale.y * (float)dobj.obj.Scale, 1f);
			ParticleSystem.Burst burst4 = emission4.GetBurst(0);
			burst4.count = (float)num2;
			emission4.SetBurst(0, burst4);
		}
		particleSystem.Play();
		Updater.DestroyFix(dobj.obj.gameObject);
	}

	// Token: 0x060001FA RID: 506 RVA: 0x00015388 File Offset: 0x00013588
	public void UpdateDuplicatedObjects()
	{
		for (int i = this.duplicatedObjects.Count - 1; i >= 0; i--)
		{
			if (this.duplicatedObjects[i].obj == null || this.duplicatedObjects[i].obj.IsDestroyed)
			{
				this.duplicatedObjects.RemoveAt(i);
			}
			else
			{
				DetPhysics.DatedMonoUpdatable datedMonoUpdatable = this.duplicatedObjects[i];
				datedMonoUpdatable.lifespanFrames--;
				this.duplicatedObjects[i] = datedMonoUpdatable;
				if (datedMonoUpdatable.lifespanFrames < 0)
				{
					this.DeleteDuplicatedObject(datedMonoUpdatable);
				}
				else if (datedMonoUpdatable.lifespanFrames < DetPhysics.framesBeforeDuplicatesStartShaking)
				{
					Fix s = Fix.One - (Fix)((long)datedMonoUpdatable.lifespanFrames) / (Fix)((long)DetPhysics.framesBeforeDuplicatesStartShaking);
					datedMonoUpdatable.obj.position -= datedMonoUpdatable.offsetLastFrame;
					datedMonoUpdatable.offsetLastFrame = Updater.RandomUnitVector() * s * (Fix)0.25;
					datedMonoUpdatable.obj.position += datedMonoUpdatable.offsetLastFrame;
					this.duplicatedObjects[i] = datedMonoUpdatable;
				}
			}
		}
	}

	// Token: 0x060001FB RID: 507 RVA: 0x000154D4 File Offset: 0x000136D4
	public void AddCircleToRR(int circleId, int roundedRectId)
	{
		int num = this.roundedRects.ColliderIndex(roundedRectId);
		if (this.roundedRects.physicsBodies[num].IsComposite())
		{
			CompositeBody compositeParent = this.roundedRects.physicsBodies[num].compositeParent;
			this.AttachCirleToComposite(circleId, compositeParent);
			return;
		}
		this.AttachCircleToRoundedRect(circleId, roundedRectId);
	}

	// Token: 0x060001FC RID: 508 RVA: 0x00015530 File Offset: 0x00013730
	public void AddBoxToRR(int boxId, int roundedRectId)
	{
		int num = this.roundedRects.ColliderIndex(roundedRectId);
		if (this.roundedRects.physicsBodies[num].IsComposite())
		{
			CompositeBody compositeParent = this.roundedRects.physicsBodies[num].compositeParent;
			this.AttachBoxToComposite(boxId, compositeParent);
			return;
		}
		this.AttachBoxToRoundedRect(boxId, roundedRectId);
	}

	// Token: 0x060001FD RID: 509 RVA: 0x0001558C File Offset: 0x0001378C
	public void RemoveCircleFromComposite(int circleId, CompositeBody b)
	{
		int num = this.circles.ColliderIndex(circleId);
		b.circleIds.Remove(circleId);
		CompositeBody compositeBody = this.CreateMultiComposite(b.circleIds, b.boxIds, b.roundedRectIds);
		if (compositeBody != null)
		{
			compositeBody.combinedBody.angularVelocity = b.combinedBody.angularVelocity;
			compositeBody.combinedBody.velocity = b.combinedBody.velocity;
		}
		b.Reset();
		this.circles.physicsBodies[num].compositeParent = null;
	}

	// Token: 0x060001FE RID: 510 RVA: 0x00015618 File Offset: 0x00013818
	public void RemoveBoxFromComposite(int boxId, CompositeBody b)
	{
		int num = this.boxes.ColliderIndex(boxId);
		b.boxIds.Remove(boxId);
		CompositeBody compositeBody = this.CreateMultiComposite(b.circleIds, b.boxIds, b.roundedRectIds);
		if (compositeBody != null)
		{
			compositeBody.combinedBody.angularVelocity = b.combinedBody.angularVelocity;
			compositeBody.combinedBody.velocity = b.combinedBody.velocity;
		}
		b.Reset();
		this.boxes.physicsBodies[num].compositeParent = null;
	}

	// Token: 0x060001FF RID: 511 RVA: 0x000156A4 File Offset: 0x000138A4
	public void RemoveRoundedRectFromComposite(int rrId, CompositeBody b)
	{
		int num = this.roundedRects.ColliderIndex(rrId);
		b.roundedRectIds.Remove(rrId);
		CompositeBody compositeBody = this.CreateMultiComposite(b.circleIds, b.boxIds, b.roundedRectIds);
		if (compositeBody != null)
		{
			compositeBody.combinedBody.angularVelocity = b.combinedBody.angularVelocity;
			compositeBody.combinedBody.velocity = b.combinedBody.velocity;
		}
		b.Reset();
		this.roundedRects.physicsBodies[num].compositeParent = null;
	}

	// Token: 0x06000200 RID: 512 RVA: 0x00015730 File Offset: 0x00013930
	private CompositeBody CreateMultiComposite(List<int> circleIds, List<int> boxIds, List<int> roundedRectIds)
	{
		int num = circleIds.Count + boxIds.Count + roundedRectIds.Count;
		if (num == 0)
		{
			return null;
		}
		if (num == 1)
		{
			if (circleIds.Count == 1)
			{
				this.circles.physicsBodies[this.circles.ColliderIndex(circleIds[0])].compositeParent = null;
			}
			else if (boxIds.Count == 1)
			{
				this.boxes.physicsBodies[this.boxes.ColliderIndex(boxIds[0])].compositeParent = null;
			}
			else
			{
				this.roundedRects.physicsBodies[this.roundedRects.ColliderIndex(roundedRectIds[0])].compositeParent = null;
			}
			return null;
		}
		CompositeBody compositeBody = CompositeBody.CreateNewComposite(this.composites);
		int num2 = this.roundedRects.ColliderIndex(roundedRectIds[0]);
		compositeBody.combinedBody = this.roundedRects.physicsBodies[num2];
		compositeBody.position = this.roundedRects.colliders[num2].Pos();
		this.roundedRects.physicsBodies[num2].compositeParent = compositeBody;
		compositeBody.roundedRectIds.Add(roundedRectIds[0]);
		for (int i = 0; i < circleIds.Count; i++)
		{
			this.AttachCirleToComposite(circleIds[i], compositeBody);
		}
		for (int j = 0; j < boxIds.Count; j++)
		{
			this.AttachBoxToComposite(boxIds[j], compositeBody);
		}
		return compositeBody;
	}

	// Token: 0x06000201 RID: 513 RVA: 0x000158B0 File Offset: 0x00013AB0
	private void AttachCirleToComposite(int circleId, CompositeBody b2)
	{
		int num = this.circles.ColliderIndex(circleId);
		Vec2 center = this.circles.colliders[num].center;
		Vec2 position = b2.position;
		b2.circleIds.Add(circleId);
		this.circles.physicsBodies[num].compositeParent = b2;
		this.CombineBodies(ref this.circles.physicsBodies[num], ref b2.combinedBody, center, position, b2);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0001592C File Offset: 0x00013B2C
	private void AttachBoxToComposite(int boxId, CompositeBody b2)
	{
		int num = this.boxes.ColliderIndex(boxId);
		Vec2 center = this.boxes.colliders[num].center;
		Vec2 position = b2.position;
		b2.boxIds.Add(boxId);
		this.boxes.physicsBodies[num].compositeParent = b2;
		this.CombineBodies(ref this.boxes.physicsBodies[num], ref b2.combinedBody, center, position, b2);
	}

	// Token: 0x06000203 RID: 515 RVA: 0x000159A8 File Offset: 0x00013BA8
	private void CombineBodies(ref PhysicsBody small, ref PhysicsBody big, Vec2 smallPos, Vec2 bigPos, CompositeBody newComposite)
	{
		Fix fix = Fix.One / small.inverseMass;
		Fix fix2 = Fix.One / big.inverseMass;
		Fix x = Fix.One / small.inverseMomentOfInertia;
		Fix y = Fix.One / big.inverseMomentOfInertia;
		Fix fix3 = Fix.One / (fix + fix2);
		Vec2 u = (smallPos * fix + bigPos * fix2) * fix3;
		Vec2 v = fix * small.velocity;
		Vec2 u2 = fix2 * big.velocity;
		(v + u2) * fix3;
		smallPos - u;
		bigPos - u;
		big.relativeOrientation = Fix.Zero;
		newComposite.combinedBody.orientation = big.orientation;
		small.relativeOrientation = small.orientation - big.orientation;
		big.relativePos = Vec2.zero;
		small.relativePos = Vec2.ComplexMul(smallPos - bigPos, new Vec2(-newComposite.combinedBody.orientation));
		newComposite.position = bigPos;
		Fix inverseMomentOfInertia = Fix.One / (x + y);
		newComposite.combinedBody.force = big.force;
		if (!small.IsComposite())
		{
			small.force = Vec2.zero;
		}
		if (!big.IsComposite())
		{
			big.force = Vec2.zero;
		}
		newComposite.combinedBody.dynamicFriction = big.dynamicFriction;
		newComposite.combinedBody.staticFriction = big.staticFriction;
		newComposite.combinedBody.bounciness = big.bounciness;
		newComposite.combinedBody.inverseMomentOfInertia = inverseMomentOfInertia;
		newComposite.combinedBody.inverseMass = fix3;
		newComposite.combinedBody.gravityScale = big.gravityScale;
		newComposite.combinedBody.airDrag = big.airDrag;
		newComposite.combinedBody.rotationalDrag = big.rotationalDrag;
		newComposite.combinedBody.angularVelocity = big.angularVelocity;
		newComposite.combinedBody.velocity = big.velocity;
		newComposite.combinedBody.compositeParent = null;
	}

	// Token: 0x06000204 RID: 516 RVA: 0x00015BDC File Offset: 0x00013DDC
	private void AttachCircleToRoundedRect(int circleId, int rrId)
	{
		int num = this.circles.ColliderIndex(circleId);
		int num2 = this.roundedRects.ColliderIndex(rrId);
		PhysicsBody physicsBody = this.circles.physicsBodies[num];
		PhysicsBody physicsBody2 = this.roundedRects.physicsBodies[num2];
		if (!physicsBody.IsComposite() || !physicsBody2.IsComposite())
		{
			if (!physicsBody.IsComposite() && !physicsBody2.IsComposite())
			{
				CompositeBody compositeBody = CompositeBody.CreateNewComposite(this.composites);
				this.circles.physicsBodies[num].compositeParent = compositeBody;
				this.roundedRects.physicsBodies[num2].compositeParent = compositeBody;
				Vec2 center = this.circles.colliders[num].center;
				Vec2 center2 = this.roundedRects.colliders[num2].box.center;
				compositeBody.circleIds.Add(circleId);
				compositeBody.roundedRectIds.Add(rrId);
				this.CombineBodies(ref this.circles.physicsBodies[num], ref this.roundedRects.physicsBodies[num2], center, center2, compositeBody);
				return;
			}
			if (!physicsBody.IsComposite() || physicsBody2.IsComposite())
			{
				this.AttachCirleToComposite(circleId, physicsBody2.compositeParent);
			}
		}
	}

	// Token: 0x06000205 RID: 517 RVA: 0x00015D30 File Offset: 0x00013F30
	private void AttachBoxToRoundedRect(int boxId, int rrId)
	{
		int num = this.boxes.ColliderIndex(boxId);
		int num2 = this.roundedRects.ColliderIndex(rrId);
		PhysicsBody physicsBody = this.roundedRects.physicsBodies[num2];
		PhysicsBody physicsBody2 = this.boxes.physicsBodies[num];
		if (!physicsBody.IsComposite() || !physicsBody2.IsComposite())
		{
			if (!physicsBody.IsComposite() && !physicsBody2.IsComposite())
			{
				CompositeBody compositeBody = CompositeBody.CreateNewComposite(this.composites);
				this.boxes.physicsBodies[num].compositeParent = compositeBody;
				this.roundedRects.physicsBodies[num2].compositeParent = compositeBody;
				Vec2 center = this.boxes.colliders[num].center;
				Vec2 center2 = this.roundedRects.colliders[num2].box.center;
				compositeBody.roundedRectIds.Add(rrId);
				compositeBody.boxIds.Add(boxId);
				this.CombineBodies(ref this.boxes.physicsBodies[num], ref this.roundedRects.physicsBodies[num2], center, center2, compositeBody);
				return;
			}
			if (physicsBody.IsComposite() && !physicsBody2.IsComposite())
			{
				this.AttachBoxToComposite(boxId, physicsBody.compositeParent);
			}
		}
	}

	// Token: 0x06000206 RID: 518 RVA: 0x00015E84 File Offset: 0x00014084
	private void AttachCircles(int circleId1, int circleId2)
	{
		int num = this.circles.ColliderIndex(circleId1);
		int num2 = this.circles.ColliderIndex(circleId2);
		PhysicsBody physicsBody = this.circles.physicsBodies[num];
		PhysicsBody physicsBody2 = this.circles.physicsBodies[num2];
		if (!physicsBody.IsComposite() || !physicsBody2.IsComposite())
		{
			if (!physicsBody.IsComposite() && !physicsBody2.IsComposite())
			{
				CompositeBody compositeBody = CompositeBody.CreateNewComposite(this.composites);
				Vec2 center = this.circles.colliders[num].center;
				Vec2 center2 = this.circles.colliders[num2].center;
				compositeBody.circleIds.Add(circleId1);
				compositeBody.circleIds.Add(circleId2);
				this.circles.physicsBodies[num].compositeParent = compositeBody;
				this.circles.physicsBodies[num2].compositeParent = compositeBody;
				this.CombineBodies(ref this.circles.physicsBodies[num], ref this.circles.physicsBodies[num2], center, center2, compositeBody);
				return;
			}
			if (physicsBody.IsComposite() && !physicsBody2.IsComposite())
			{
				this.AttachCirleToComposite(circleId2, physicsBody.compositeParent);
				return;
			}
			this.AttachCirleToComposite(circleId1, physicsBody2.compositeParent);
		}
	}

	// Token: 0x06000207 RID: 519 RVA: 0x00015FE0 File Offset: 0x000141E0
	public void DestroyCircle(PhysicsParent physicsParent)
	{
		int num = this.circles.ColliderIndex(physicsParent.instanceId);
		CompositeBody compositeParent = this.circles.physicsBodies[num].compositeParent;
		if (compositeParent != null && !compositeParent.IsDestroyed)
		{
			this.SynCompositeToFixTransAndRelativeValues(compositeParent);
			this.RemoveCircleFromComposite(physicsParent.instanceId, compositeParent);
		}
		this.circles.RemoveCollider(physicsParent);
	}

	// Token: 0x06000208 RID: 520 RVA: 0x00016044 File Offset: 0x00014244
	public void DestroyBox(PhysicsParent physicsParent)
	{
		int num = this.boxes.ColliderIndex(physicsParent.instanceId);
		CompositeBody compositeParent = this.boxes.physicsBodies[num].compositeParent;
		if (compositeParent != null && !compositeParent.IsDestroyed)
		{
			this.SynCompositeToFixTransAndRelativeValues(compositeParent);
			this.RemoveBoxFromComposite(physicsParent.instanceId, compositeParent);
		}
		this.boxes.RemoveCollider(physicsParent);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x000160A8 File Offset: 0x000142A8
	public void DestroyRoundedRect(PhysicsParent physicsParent)
	{
		int num = this.roundedRects.ColliderIndex(physicsParent.instanceId);
		CompositeBody compositeParent = this.roundedRects.physicsBodies[num].compositeParent;
		if (compositeParent != null && !compositeParent.IsDestroyed)
		{
			for (int i = 0; i < compositeParent.boxIds.Count; i++)
			{
				if (this.boxes.ContainsParent(compositeParent.boxIds[i]))
				{
					int num2 = this.boxes.ColliderIndex(compositeParent.boxIds[i]);
					PhysicsParent obj = this.boxes.physicsParents[num2];
					this.boxes.RemoveCollider(obj);
				}
			}
			for (int j = 0; j < compositeParent.circleIds.Count; j++)
			{
				if (this.circles.ContainsParent(compositeParent.circleIds[j]))
				{
					int num3 = this.circles.ColliderIndex(compositeParent.circleIds[j]);
					PhysicsParent obj2 = this.circles.physicsParents[num3];
					this.circles.RemoveCollider(obj2);
				}
			}
			compositeParent.Reset();
		}
		this.roundedRects.RemoveCollider(physicsParent);
	}

	// Token: 0x0600020A RID: 522 RVA: 0x000161D8 File Offset: 0x000143D8
	private Vec2 IntegrateBody(ref PhysicsBody body, Fix deltaTime)
	{
		body.velocity += deltaTime * new Vec2(Fix.Zero, this.gravityAccel * body.gravityScale) + GameTime.FixedTimeStep * body.force * body.inverseMass;
		body.orientation += deltaTime * body.angularVelocity;
		body.orientation = (body.orientation % Fix.PiTimes2 + Fix.PiTimes2) % Fix.PiTimes2;
		body.velocity *= ((deltaTime == Fix.Zero) ? Fix.One : body.airDrag);
		body.angularVelocity *= ((deltaTime == Fix.Zero) ? Fix.One : body.rotationalDrag);
		body.force = Vec2.zero;
		return deltaTime * body.velocity;
	}

	// Token: 0x0600020B RID: 523 RVA: 0x00016300 File Offset: 0x00014500
	private static void SyncGameObject(IShape shape, ref PhysicsParent pp, ref PhysicsBody body)
	{
		pp.fixTrans.rotation = body.orientation;
		pp.fixTrans.position = shape.Pos() - Vec2.ComplexMul(pp.fixTrans.right, pp.fixTrans.offset);
	}

	// Token: 0x0600020C RID: 524 RVA: 0x0001634F File Offset: 0x0001454F
	public static bool IsActive(PhysicsParent pp)
	{
		return pp.fixTrans != null && pp.fixTrans.gameObject.activeInHierarchy && pp.monobehaviourCollider.enabled;
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00016380 File Offset: 0x00014580
	public int CollideBox(Box b, ref PhysicsParent[] hitObjects, LayerMask mask)
	{
		Vector3 b2 = (Vector3)b.right;
		Vector3 b3 = (Vector3)b.up;
		Vector3 a = (Vector3)b.center;
		Vector3 start = a + b2 + b3;
		Vector3 vector = a - b2 + b3;
		Vector3 vector2 = a + b2 - b3;
		Vector3 end = a - b2 - b3;
		Debug.DrawLine(start, vector, Color.green, (float)GameTime.FixedTimeStep);
		Debug.DrawLine(vector2, end, Color.green, (float)GameTime.FixedTimeStep);
		Debug.DrawLine(vector, end, Color.green, (float)GameTime.FixedTimeStep);
		Debug.DrawLine(start, vector2, Color.green, (float)GameTime.FixedTimeStep);
		int num = hitObjects.Length;
		int num2 = 0;
		for (int i = 0; i < this.circles.Length; i++)
		{
			if ((mask & 1 << this.circles.colliders[i].layer) != 0 && DetPhysics.IsActive(this.circles.physicsParents[i]) && PhysTools.CollisionTest(this.circles.colliders[i], b))
			{
				hitObjects[num2] = this.circles.physicsParents[i];
				num2++;
				if (num2 == hitObjects.Length)
				{
					return num2;
				}
			}
		}
		for (int j = 0; j < this.boxes.Length; j++)
		{
			if ((mask & 1 << this.boxes.colliders[j].layer) != 0 && DetPhysics.IsActive(this.boxes.physicsParents[j]) && PhysTools.CollisionTest(b, this.boxes.colliders[j]))
			{
				hitObjects[num2] = this.boxes.physicsParents[j];
				num2++;
				if (num2 == hitObjects.Length)
				{
					return num2;
				}
			}
		}
		for (int k = 0; k < this.roundedRects.Length; k++)
		{
			if ((mask & 1 << this.roundedRects.colliders[k].layer) != 0 && DetPhysics.IsActive(this.roundedRects.physicsParents[k]) && PhysTools.CollisionTest(b, this.roundedRects.colliders[k]))
			{
				hitObjects[num2] = this.roundedRects.physicsParents[k];
				num2++;
				if (num2 == hitObjects.Length)
				{
					return num2;
				}
			}
		}
		return num2;
	}

	// Token: 0x0600020E RID: 526 RVA: 0x0001663C File Offset: 0x0001483C
	public RaycastInformation RaycastToClosestRoundedRect(Vec2 origin, Vec2 dir, Fix distance)
	{
		this.RemoveDestroyedColliders();
		RaycastInformation result = default(RaycastInformation);
		result.nearDist = Fix.MaxValue;
		Fix y = Fix.MaxValue;
		for (int i = 0; i < this.roundedRects.Length; i++)
		{
			if (DetPhysics.IsActive(this.roundedRects.physicsParents[i]))
			{
				Fix fix = (Fix)1000000L;
				Fix fix2 = (Fix)2000000L;
				if (Raycast.RayCastRoundedRect(origin, dir, this.roundedRects.colliders[i], out fix, out fix2) && fix < y && fix <= distance)
				{
					y = fix;
					result = new RaycastInformation
					{
						nearPos = origin + fix * dir,
						farPos = origin + fix2 * dir,
						nearDist = fix,
						farDist = fix2,
						layer = this.roundedRects.colliders[i].layer,
						pp = this.roundedRects.physicsParents[i]
					};
				}
			}
		}
		return result;
	}

	// Token: 0x0600020F RID: 527 RVA: 0x0001676C File Offset: 0x0001496C
	public RaycastInformation PointCheckAllRoundedRects(Vec2 origin)
	{
		this.RemoveDestroyedColliders();
		RaycastInformation result = default(RaycastInformation);
		result.nearDist = Fix.MaxValue;
		for (int i = 0; i < this.roundedRects.Length; i++)
		{
			if (DetPhysics.IsActive(this.roundedRects.physicsParents[i]) && this.roundedRects.colliders[i].OverlapPoint(origin))
			{
				result = new RaycastInformation
				{
					nearPos = origin,
					farPos = origin,
					nearDist = (Fix)0.001f,
					farDist = (Fix)0.001f,
					layer = this.roundedRects.colliders[i].layer,
					pp = this.roundedRects.physicsParents[i]
				};
			}
		}
		return result;
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00016858 File Offset: 0x00014A58
	public bool CircleCastClosestPlayers(Vec2 pos, Fix radius, Fix circlesMultiplier, int ignoreThisInstanceId, ref PhysicsParent hit)
	{
		this.RemoveDestroyedColliders();
		Circle circle = new Circle
		{
			center = pos,
			radius = radius
		};
		int num = LayerMask.NameToLayer("Player");
		Fix y = (Fix)100000L;
		bool result = false;
		for (int i = 0; i < this.boxes.Length; i++)
		{
			if (num == this.boxes.colliders[i].layer && DetPhysics.IsActive(this.boxes.physicsParents[i]) && this.boxes.physicsParents[i].instanceId != ignoreThisInstanceId && PhysTools.CollisionTest(circle, this.boxes.colliders[i]) && Vec2.SqrMagnitude(this.boxes.colliders[i].center - pos) < y)
			{
				hit = this.boxes.physicsParents[i];
				result = true;
			}
		}
		circle.radius *= circlesMultiplier;
		for (int j = 0; j < this.circles.Length; j++)
		{
			if (this.circles.colliders[j].layer == num && DetPhysics.IsActive(this.circles.physicsParents[j]) && this.circles.physicsParents[j].instanceId != ignoreThisInstanceId && PhysTools.CollisionTest(circle, this.circles.colliders[j]) && Vec2.SqrMagnitude(this.circles.colliders[j].center - pos) < y)
			{
				hit = this.circles.physicsParents[j];
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06000211 RID: 529 RVA: 0x00016A58 File Offset: 0x00014C58
	public int circleCastRoundedRect(Vec2 pos, Fix radius, ref PhysicsParent[] hits)
	{
		this.RemoveDestroyedColliders();
		Circle c = new Circle
		{
			center = pos,
			radius = radius
		};
		int num = 0;
		for (int i = 0; i < this.roundedRects.Length; i++)
		{
			if (DetPhysics.IsActive(this.roundedRects.physicsParents[i]) && PhysTools.CollisionTest(c, this.roundedRects.colliders[i]))
			{
				hits[num] = this.roundedRects.physicsParents[i];
				num++;
				if (num >= hits.Length)
				{
					return num;
				}
			}
		}
		return num;
	}

	// Token: 0x06000212 RID: 530 RVA: 0x00016AF8 File Offset: 0x00014CF8
	public int roundedRectCastRoundedRects(Vec2 pos, RoundedRect rr, ref PhysicsParent[] hits)
	{
		this.RemoveDestroyedColliders();
		rr.box.center = pos;
		int num = 0;
		for (int i = 0; i < this.roundedRects.Length; i++)
		{
			if (DetPhysics.IsActive(this.roundedRects.physicsParents[i]) && PhysTools.CollisionTest(rr, this.roundedRects.colliders[i]))
			{
				hits[num] = this.roundedRects.physicsParents[i];
				num++;
				if (num >= hits.Length)
				{
					return num;
				}
			}
		}
		return num;
	}

	// Token: 0x06000213 RID: 531 RVA: 0x00016B88 File Offset: 0x00014D88
	public int circleCastCircles(Vec2 pos, Fix radius, LayerMask mask, ref PhysicsParent[] hits)
	{
		this.RemoveDestroyedColliders();
		Circle c = new Circle
		{
			center = pos,
			radius = radius
		};
		int num = 0;
		for (int i = 0; i < this.circles.Length; i++)
		{
			if (Tools.LayerMaskContains(mask, this.circles.colliders[i].layer) && DetPhysics.IsActive(this.circles.physicsParents[i]) && PhysTools.CollisionTest(c, this.circles.colliders[i]))
			{
				hits[num] = this.circles.physicsParents[i];
				num++;
				if (num >= hits.Length)
				{
					return num;
				}
			}
		}
		return num;
	}

	// Token: 0x06000214 RID: 532 RVA: 0x00016C48 File Offset: 0x00014E48
	public int CircleCastAll(Vec2 pos, Fix radius, LayerMask mask, ref PhysicsParent[] hits)
	{
		this.RemoveDestroyedColliders();
		Circle circle = new Circle
		{
			center = pos,
			radius = radius
		};
		int num = 0;
		for (int i = 0; i < this.circles.Length; i++)
		{
			if (Tools.LayerMaskContains(mask, this.circles.colliders[i].layer) && DetPhysics.IsActive(this.circles.physicsParents[i]) && PhysTools.CollisionTest(circle, this.circles.colliders[i]))
			{
				hits[num] = this.circles.physicsParents[i];
				num++;
				if (num >= hits.Length)
				{
					return num;
				}
			}
		}
		for (int j = 0; j < this.boxes.Length; j++)
		{
			if (Tools.LayerMaskContains(mask, this.boxes.colliders[j].layer) && DetPhysics.IsActive(this.boxes.physicsParents[j]) && PhysTools.CollisionTest(circle, this.boxes.colliders[j]))
			{
				hits[num] = this.boxes.physicsParents[j];
				num++;
				if (num >= hits.Length)
				{
					return num;
				}
			}
		}
		for (int k = 0; k < this.roundedRects.Length; k++)
		{
			if (Tools.LayerMaskContains(mask, this.roundedRects.colliders[k].layer) && DetPhysics.IsActive(this.roundedRects.physicsParents[k]) && PhysTools.CollisionTest(circle, this.roundedRects.colliders[k]))
			{
				hits[num] = this.roundedRects.physicsParents[k];
				num++;
				if (num >= hits.Length)
				{
					return num;
				}
			}
		}
		return num;
	}

	// Token: 0x06000215 RID: 533 RVA: 0x00016E40 File Offset: 0x00015040
	public RaycastInformation RaycastToClosestTriple(Vec2 origin, Vec2 dir, Fix distance, LayerMask mask, Fix radius)
	{
		RaycastInformation raycastInformation = this.RaycastToClosest(origin, dir, distance, mask);
		RaycastInformation raycastInformation2 = this.RaycastToClosest(origin + Vec2.MulByI(dir) * radius, dir, distance, mask);
		RaycastInformation raycastInformation3 = this.RaycastToClosest(origin + Vec2.MulByNegI(dir) * radius, dir, distance, mask);
		Tools.Debug_DrawLine(origin, raycastInformation.nearPos, Color.red, 5f);
		Tools.Debug_DrawLine(origin + Vec2.MulByI(dir) * radius, raycastInformation2.nearPos, Color.green, 5f);
		Tools.Debug_DrawLine(origin + Vec2.MulByNegI(dir) * radius, raycastInformation3.nearPos, Color.blue, 5f);
		if (raycastInformation.nearDist < raycastInformation2.nearDist && raycastInformation.nearDist < raycastInformation3.nearDist)
		{
			return raycastInformation;
		}
		if (raycastInformation2.nearDist < raycastInformation.nearDist && raycastInformation2.nearDist < raycastInformation3.nearDist)
		{
			return raycastInformation2;
		}
		if (raycastInformation3.nearDist < raycastInformation2.nearDist && raycastInformation3.nearDist < raycastInformation.nearDist)
		{
			return raycastInformation3;
		}
		return raycastInformation;
	}

	// Token: 0x06000216 RID: 534 RVA: 0x00016F74 File Offset: 0x00015174
	public RaycastInformation RaycastToClosest(Vec2 origin, Vec2 dir, Fix distance, LayerMask mask)
	{
		this.RemoveDestroyedColliders();
		RaycastInformation result = default(RaycastInformation);
		result.nearDist = Fix.MaxValue;
		Fix y = Fix.MaxValue;
		for (int i = 0; i < this.roundedRects.Length; i++)
		{
			if (Tools.LayerMaskContains(mask, this.roundedRects.colliders[i].layer) && DetPhysics.IsActive(this.roundedRects.physicsParents[i]))
			{
				Fix fix = (Fix)1000000L;
				Fix fix2 = (Fix)2000000L;
				if (Raycast.RayCastRoundedRect(origin, dir, this.roundedRects.colliders[i], out fix, out fix2) && fix < y && fix <= distance)
				{
					y = fix;
					result = new RaycastInformation
					{
						nearPos = origin + fix * dir,
						farPos = origin + fix2 * dir,
						nearDist = fix,
						farDist = fix2,
						layer = this.roundedRects.colliders[i].layer,
						pp = this.roundedRects.physicsParents[i]
					};
				}
			}
		}
		for (int j = 0; j < this.circles.Length; j++)
		{
			if (Tools.LayerMaskContains(mask, this.circles.colliders[j].layer) && DetPhysics.IsActive(this.circles.physicsParents[j]))
			{
				Fix fix3 = (Fix)1000000L;
				Fix fix4 = (Fix)2000000L;
				if (Raycast.RayCastCircle(origin, dir, this.circles.colliders[j], ref fix3, ref fix4) && fix3 < y && fix3 <= distance)
				{
					y = fix3;
					result = new RaycastInformation
					{
						nearPos = origin + fix3 * dir,
						farPos = origin + fix4 * dir,
						nearDist = fix3,
						farDist = fix4,
						layer = this.circles.colliders[j].layer,
						pp = this.circles.physicsParents[j]
					};
				}
			}
		}
		for (int k = 0; k < this.boxes.Length; k++)
		{
			if (Tools.LayerMaskContains(mask, this.boxes.colliders[k].layer) && DetPhysics.IsActive(this.boxes.physicsParents[k]))
			{
				Fix fix5 = (Fix)1000000L;
				Fix fix6 = (Fix)2000000L;
				if (Raycast.RayCastBox(origin, dir, this.boxes.colliders[k], ref fix5, ref fix6) && fix5 < y && fix5 <= distance)
				{
					y = fix5;
					result = new RaycastInformation
					{
						nearPos = origin + fix5 * dir,
						farPos = origin + fix6 * dir,
						nearDist = fix5,
						farDist = fix6,
						layer = this.boxes.colliders[k].layer,
						pp = this.boxes.physicsParents[k]
					};
				}
			}
		}
		return result;
	}

	// Token: 0x06000217 RID: 535 RVA: 0x00017334 File Offset: 0x00015534
	public bool RaycastAll(Vec2 origin, Vec2 dir, Fix distance, LayerMask mask, List<RaycastInformation> output, int casterInstanceId = 0)
	{
		this.RemoveDestroyedColliders();
		RaycastInformation raycastInformation = default(RaycastInformation);
		raycastInformation.nearDist = Fix.MaxValue;
		for (int i = 0; i < this.roundedRects.Length; i++)
		{
			if (Tools.LayerMaskContains(mask, this.roundedRects.colliders[i].layer) && DetPhysics.IsActive(this.roundedRects.physicsParents[i]) && this.roundedRects.physicsParents[i].instanceId != casterInstanceId)
			{
				Fix fix = (Fix)1000000L;
				Fix fix2 = (Fix)2000000L;
				if (Raycast.RayCastRoundedRect(origin, dir, this.roundedRects.colliders[i], out fix, out fix2) && fix <= distance)
				{
					raycastInformation = new RaycastInformation
					{
						nearPos = origin + fix * dir,
						farPos = origin + fix2 * dir,
						nearDist = fix,
						farDist = fix2,
						layer = this.roundedRects.colliders[i].layer,
						pp = this.roundedRects.physicsParents[i]
					};
					output.Add(raycastInformation);
				}
			}
		}
		for (int j = 0; j < this.circles.Length; j++)
		{
			if (Tools.LayerMaskContains(mask, this.circles.colliders[j].layer) && DetPhysics.IsActive(this.circles.physicsParents[j]) && this.circles.physicsParents[j].instanceId != casterInstanceId)
			{
				Fix fix3 = (Fix)1000000L;
				Fix fix4 = (Fix)2000000L;
				if (Raycast.RayCastCircle(origin, dir, this.circles.colliders[j], ref fix3, ref fix4) && fix3 <= distance)
				{
					raycastInformation = new RaycastInformation
					{
						nearPos = origin + fix3 * dir,
						farPos = origin + fix4 * dir,
						nearDist = fix3,
						farDist = fix4,
						layer = this.circles.colliders[j].layer,
						pp = this.circles.physicsParents[j]
					};
					output.Add(raycastInformation);
				}
			}
		}
		for (int k = 0; k < this.boxes.Length; k++)
		{
			if (Tools.LayerMaskContains(mask, this.boxes.colliders[k].layer) && DetPhysics.IsActive(this.boxes.physicsParents[k]) && this.boxes.physicsParents[k].instanceId != casterInstanceId)
			{
				Fix fix5 = (Fix)1000000L;
				Fix fix6 = (Fix)2000000L;
				if (Raycast.RayCastBox(origin, dir, this.boxes.colliders[k], ref fix5, ref fix6) && fix5 <= distance)
				{
					raycastInformation = new RaycastInformation
					{
						nearPos = origin + fix5 * dir,
						farPos = origin + fix6 * dir,
						nearDist = fix5,
						farDist = fix6,
						layer = this.boxes.colliders[k].layer,
						pp = this.boxes.physicsParents[k]
					};
					output.Add(raycastInformation);
				}
			}
		}
		output.Sort(this.comparer);
		return raycastInformation;
	}

	// Token: 0x06000218 RID: 536 RVA: 0x00017744 File Offset: 0x00015944
	private void SortAndSweepXAxis(int bbCount)
	{
		Array.Sort<AABB>(this.boundingBoxes, 0, bbCount, this.boundingBoxComparerX);
		this.activeIds.Add(0);
		for (int i = 1; i < bbCount; i++)
		{
			int j = 0;
			while (j < this.activeIds.Count)
			{
				if (this.boundingBoxes[this.activeIds[j]].max.x <= this.boundingBoxes[i].min.x)
				{
					this.activeIds.RemoveAt(j);
				}
				else
				{
					if (!Physics2D.GetIgnoreLayerCollision(this.boundingBoxes[this.activeIds[j]].layer, this.boundingBoxes[i].layer) && this.boundingBoxes[this.activeIds[j]].max.y > this.boundingBoxes[i].min.y && this.boundingBoxes[this.activeIds[j]].min.y < this.boundingBoxes[i].max.y)
					{
						switch (this.boundingBoxes[this.activeIds[j]].shape)
						{
						case Shape.Circle:
							switch (this.boundingBoxes[i].shape)
							{
							case Shape.Circle:
								this.potentialColliderIds_CircleCircle.Add(new IdPair(this.boundingBoxes[this.activeIds[j]].id, this.boundingBoxes[i].id));
								break;
							case Shape.Box:
								this.potentialColliderIds_CircleBox.Add(new IdPair(this.boundingBoxes[this.activeIds[j]].id, this.boundingBoxes[i].id));
								break;
							case Shape.RoundedRect:
								this.potentialColliderIds_CircleRR.Add(new IdPair(this.boundingBoxes[this.activeIds[j]].id, this.boundingBoxes[i].id));
								break;
							}
							break;
						case Shape.Box:
							switch (this.boundingBoxes[i].shape)
							{
							case Shape.Circle:
								this.potentialColliderIds_CircleBox.Add(new IdPair(this.boundingBoxes[i].id, this.boundingBoxes[this.activeIds[j]].id));
								break;
							case Shape.Box:
								this.potentialColliderIds_BoxBox.Add(new IdPair(this.boundingBoxes[this.activeIds[j]].id, this.boundingBoxes[i].id));
								break;
							case Shape.RoundedRect:
								this.potentialColliderIds_BoxRR.Add(new IdPair(this.boundingBoxes[this.activeIds[j]].id, this.boundingBoxes[i].id));
								break;
							}
							break;
						case Shape.RoundedRect:
							switch (this.boundingBoxes[i].shape)
							{
							case Shape.Circle:
								this.potentialColliderIds_CircleRR.Add(new IdPair(this.boundingBoxes[i].id, this.boundingBoxes[this.activeIds[j]].id));
								break;
							case Shape.Box:
								this.potentialColliderIds_BoxRR.Add(new IdPair(this.boundingBoxes[i].id, this.boundingBoxes[this.activeIds[j]].id));
								break;
							case Shape.RoundedRect:
								this.potentialColliderIds_RR_RR.Add(new IdPair(this.boundingBoxes[this.activeIds[j]].id, this.boundingBoxes[i].id));
								break;
							}
							break;
						}
					}
					j++;
				}
			}
			this.activeIds.Add(i);
		}
		this.activeIds.Clear();
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00017BB4 File Offset: 0x00015DB4
	private void SortAndSweepYAxis(int bbCount)
	{
		Array.Sort<AABB>(this.boundingBoxes, 0, bbCount, this.boundingBoxComparerY);
		this.activeIds.Add(0);
		for (int i = 1; i < bbCount; i++)
		{
			int j = 0;
			while (j < this.activeIds.Count)
			{
				if (this.boundingBoxes[this.activeIds[j]].max.y <= this.boundingBoxes[i].min.y)
				{
					this.activeIds.RemoveAt(j);
				}
				else
				{
					if (!Physics2D.GetIgnoreLayerCollision(this.boundingBoxes[this.activeIds[j]].layer, this.boundingBoxes[i].layer) && this.boundingBoxes[this.activeIds[j]].max.x > this.boundingBoxes[i].min.x && this.boundingBoxes[this.activeIds[j]].min.x < this.boundingBoxes[i].max.x)
					{
						switch (this.boundingBoxes[this.activeIds[j]].shape)
						{
						case Shape.Circle:
							switch (this.boundingBoxes[i].shape)
							{
							case Shape.Circle:
								this.potentialColliderIds_CircleCircle.Add(new IdPair(this.boundingBoxes[this.activeIds[j]].id, this.boundingBoxes[i].id));
								break;
							case Shape.Box:
								this.potentialColliderIds_CircleBox.Add(new IdPair(this.boundingBoxes[this.activeIds[j]].id, this.boundingBoxes[i].id));
								break;
							case Shape.RoundedRect:
								this.potentialColliderIds_CircleRR.Add(new IdPair(this.boundingBoxes[this.activeIds[j]].id, this.boundingBoxes[i].id));
								break;
							}
							break;
						case Shape.Box:
							switch (this.boundingBoxes[i].shape)
							{
							case Shape.Circle:
								this.potentialColliderIds_CircleBox.Add(new IdPair(this.boundingBoxes[i].id, this.boundingBoxes[this.activeIds[j]].id));
								break;
							case Shape.Box:
								this.potentialColliderIds_BoxBox.Add(new IdPair(this.boundingBoxes[this.activeIds[j]].id, this.boundingBoxes[i].id));
								break;
							case Shape.RoundedRect:
								this.potentialColliderIds_BoxRR.Add(new IdPair(this.boundingBoxes[this.activeIds[j]].id, this.boundingBoxes[i].id));
								break;
							}
							break;
						case Shape.RoundedRect:
							switch (this.boundingBoxes[i].shape)
							{
							case Shape.Circle:
								this.potentialColliderIds_CircleRR.Add(new IdPair(this.boundingBoxes[i].id, this.boundingBoxes[this.activeIds[j]].id));
								break;
							case Shape.Box:
								this.potentialColliderIds_BoxRR.Add(new IdPair(this.boundingBoxes[i].id, this.boundingBoxes[this.activeIds[j]].id));
								break;
							case Shape.RoundedRect:
								this.potentialColliderIds_RR_RR.Add(new IdPair(this.boundingBoxes[this.activeIds[j]].id, this.boundingBoxes[i].id));
								break;
							}
							break;
						}
					}
					j++;
				}
			}
			this.activeIds.Add(i);
		}
		this.activeIds.Clear();
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00018024 File Offset: 0x00016224
	private void SortAndSweepXAxis_ropes(int bbCount)
	{
		Array.Sort<AABB>(this.bb_rope_rr, 0, bbCount, this.boundingBoxComparerX);
		this.activeIds.Add(0);
		for (int i = 1; i < bbCount; i++)
		{
			int j = 0;
			while (j < this.activeIds.Count)
			{
				if (this.bb_rope_rr[this.activeIds[j]].max.x <= this.bb_rope_rr[i].min.x)
				{
					this.activeIds.RemoveAt(j);
				}
				else
				{
					if (this.bb_rope_rr[this.activeIds[j]].max.y > this.bb_rope_rr[i].min.y && this.bb_rope_rr[this.activeIds[j]].min.y < this.bb_rope_rr[i].max.y)
					{
						Shape shape = this.bb_rope_rr[this.activeIds[j]].shape;
						if (shape != Shape.RoundedRect)
						{
							if (shape == Shape.Rope)
							{
								if (this.bb_rope_rr[i].shape == Shape.RoundedRect)
								{
									RopeBody ropeBody = this.ropes.ropeBodies[this.bb_rope_rr[this.activeIds[j]].id];
									if (ropeBody.nrOfCollidingRects < ropeBody.collidingRoundedRects.Length)
									{
										ropeBody.collidingRoundedRects[ropeBody.nrOfCollidingRects] = this.bb_rope_rr[i].id;
										ropeBody.nrOfCollidingRects++;
									}
								}
							}
						}
						else if (this.bb_rope_rr[i].shape == Shape.Rope)
						{
							RopeBody ropeBody2 = this.ropes.ropeBodies[this.bb_rope_rr[i].id];
							if (ropeBody2.nrOfCollidingRects < ropeBody2.collidingRoundedRects.Length)
							{
								ropeBody2.collidingRoundedRects[ropeBody2.nrOfCollidingRects] = this.bb_rope_rr[this.activeIds[j]].id;
								ropeBody2.nrOfCollidingRects++;
							}
						}
					}
					j++;
				}
			}
			this.activeIds.Add(i);
		}
		this.activeIds.Clear();
	}

	// Token: 0x0600021B RID: 539 RVA: 0x00018294 File Offset: 0x00016494
	private void SortAndSweepYAxis_ropes(int bbCount)
	{
		Array.Sort<AABB>(this.bb_rope_rr, 0, bbCount, this.boundingBoxComparerY);
		this.activeIds.Add(0);
		for (int i = 1; i < bbCount; i++)
		{
			int j = 0;
			while (j < this.activeIds.Count)
			{
				if (this.bb_rope_rr[this.activeIds[j]].max.y <= this.bb_rope_rr[i].min.y)
				{
					this.activeIds.RemoveAt(j);
				}
				else
				{
					if (this.bb_rope_rr[this.activeIds[j]].max.x > this.bb_rope_rr[i].min.x && this.bb_rope_rr[this.activeIds[j]].min.x < this.bb_rope_rr[i].max.x)
					{
						Shape shape = this.bb_rope_rr[this.activeIds[j]].shape;
						if (shape != Shape.RoundedRect)
						{
							if (shape == Shape.Rope)
							{
								if (this.bb_rope_rr[i].shape == Shape.RoundedRect)
								{
									RopeBody ropeBody = this.ropes.ropeBodies[this.bb_rope_rr[this.activeIds[j]].id];
									if (ropeBody.nrOfCollidingRects < ropeBody.collidingRoundedRects.Length)
									{
										ropeBody.collidingRoundedRects[ropeBody.nrOfCollidingRects] = this.bb_rope_rr[i].id;
										ropeBody.nrOfCollidingRects++;
									}
								}
							}
						}
						else if (this.bb_rope_rr[i].shape == Shape.Rope)
						{
							RopeBody ropeBody2 = this.ropes.ropeBodies[this.bb_rope_rr[i].id];
							if (ropeBody2.nrOfCollidingRects < ropeBody2.collidingRoundedRects.Length)
							{
								ropeBody2.collidingRoundedRects[ropeBody2.nrOfCollidingRects] = this.bb_rope_rr[this.activeIds[j]].id;
								ropeBody2.nrOfCollidingRects++;
							}
						}
					}
					j++;
				}
			}
			this.activeIds.Add(i);
		}
		this.activeIds.Clear();
	}

	// Token: 0x0600021C RID: 540 RVA: 0x00018504 File Offset: 0x00016704
	public void PrepareCollisionCallBacks(CollisionManifold manifold, IShape shapeA, IShape shapeB, PhysicsParent p1, PhysicsParent p2, Vec2 velA, Vec2 velB)
	{
		if (p1.collisionCallback != null && !p1.collisionCallback.IsDestroyed)
		{
			CollisionInformation item = new CollisionInformation
			{
				collider = shapeB,
				colliderImpactVelocity = velB,
				contactPoint = manifold.contactPoint,
				layer = shapeB.Layer(),
				normal = manifold.normal,
				penetration = manifold.penetration,
				colliderPP = p2,
				pp = p1
			};
			this.ToMakeCallBacks.Add(item);
		}
		if (p2.collisionCallback != null && !p1.collisionCallback.IsDestroyed)
		{
			CollisionInformation item2 = new CollisionInformation
			{
				collider = shapeA,
				colliderImpactVelocity = velA,
				contactPoint = manifold.contactPoint,
				layer = shapeA.Layer(),
				normal = manifold.normal,
				penetration = manifold.penetration,
				colliderPP = p1,
				pp = p2
			};
			this.ToMakeCallBacks.Add(item2);
		}
	}

	// Token: 0x0600021D RID: 541 RVA: 0x0001861C File Offset: 0x0001681C
	public void RemoveDestroyedColliders()
	{
		for (int i = 0; i < this.circles.Length; i++)
		{
			if (this.circles.physicsParents[i].fixTrans == null || this.circles.physicsParents[i].monobehaviourCollider.IsDestroyed)
			{
				this.DestroyCircle(this.circles.physicsParents[i]);
				i--;
			}
		}
		for (int j = 0; j < this.roundedRects.Length; j++)
		{
			if (this.roundedRects.physicsParents[j].fixTrans == null || this.roundedRects.physicsParents[j].monobehaviourCollider.IsDestroyed)
			{
				this.DestroyRoundedRect(this.roundedRects.physicsParents[j]);
				j--;
			}
		}
		for (int k = 0; k < this.boxes.Length; k++)
		{
			if (this.boxes.physicsParents[k].fixTrans == null || this.boxes.physicsParents[k].monobehaviourCollider.IsDestroyed)
			{
				this.DestroyBox(this.boxes.physicsParents[k]);
				k--;
			}
		}
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00018770 File Offset: 0x00016970
	public void SynCompositeToFixTransAndRelativeValues(CompositeBody b)
	{
		if (b.IsDestroyed || b.roundedRectIds.Count < 1)
		{
			return;
		}
		int num = this.roundedRects.ColliderIndex(b.roundedRectIds[0]);
		FixTransform fixTrans = this.roundedRects.physicsParents[num].fixTrans;
		b.position = fixTrans.position;
		b.combinedBody.orientation = fixTrans.rotation;
		this.roundedRects.colliders[num].box.SetRotation(fixTrans.rotation);
		this.roundedRects.colliders[num].box.center = fixTrans.position;
		this.roundedRects.physicsBodies[num].orientation = fixTrans.rotation;
		Vec2 right = fixTrans.right;
		for (int i = 0; i < b.boxIds.Count; i++)
		{
			int num2 = this.boxes.ColliderIndex(b.boxIds[i]);
			Vec2 u = Vec2.ComplexMul(this.boxes.physicsBodies[num2].relativePos, right);
			this.boxes.colliders[num2].center = b.position + u;
			this.boxes.physicsBodies[num2].orientation = fixTrans.rotation + this.boxes.physicsBodies[num2].relativeOrientation;
			this.boxes.colliders[num2].SetRotation(this.boxes.physicsBodies[num2].orientation);
		}
		for (int j = 0; j < b.circleIds.Count; j++)
		{
			int num3 = this.circles.ColliderIndex(b.circleIds[j]);
			Vec2 u2 = Vec2.ComplexMul(this.circles.physicsBodies[num3].relativePos, right);
			this.circles.colliders[num3].center = b.position + u2;
			this.circles.physicsBodies[num3].orientation = fixTrans.rotation + this.circles.physicsBodies[num3].relativeOrientation;
			this.circles.colliders[num3].SetRotation(this.circles.physicsBodies[num3].orientation);
		}
	}

	// Token: 0x0600021F RID: 543 RVA: 0x00018A08 File Offset: 0x00016C08
	private void SyncAllPhysicsObjectsToFixTransformPosition()
	{
		for (int i = 0; i < this.roundedRects.Length; i++)
		{
			if (!this.roundedRects.physicsBodies[i].IsComposite())
			{
				this.roundedRects.colliders[i].box.SetRotation(this.roundedRects.physicsParents[i].fixTrans.rotation);
				this.roundedRects.colliders[i].box.center = this.roundedRects.physicsParents[i].fixTrans.position;
				this.roundedRects.physicsBodies[i].orientation = this.roundedRects.physicsParents[i].fixTrans.rotation;
			}
		}
		for (int j = 0; j < this.circles.Length; j++)
		{
			if (!this.circles.physicsBodies[j].IsComposite())
			{
				this.circles.colliders[j].SetRotation(this.circles.physicsParents[j].fixTrans.rotation);
				this.circles.colliders[j].center = this.circles.physicsParents[j].fixTrans.position + Vec2.ComplexMul(this.circles.physicsParents[j].fixTrans.right, this.circles.physicsParents[j].fixTrans.offset);
				this.circles.physicsBodies[j].orientation = this.circles.physicsParents[j].fixTrans.rotation;
			}
		}
		for (int k = 0; k < this.boxes.Length; k++)
		{
			if (!this.boxes.physicsBodies[k].IsComposite())
			{
				this.boxes.colliders[k].SetRotation(this.boxes.physicsParents[k].fixTrans.rotation);
				this.boxes.colliders[k].center = this.boxes.physicsParents[k].fixTrans.position + Vec2.ComplexMul(this.boxes.physicsParents[k].fixTrans.right, this.boxes.physicsParents[k].fixTrans.offset);
				this.boxes.physicsBodies[k].orientation = this.boxes.physicsParents[k].fixTrans.rotation;
			}
		}
		for (int l = 0; l < this.composites.Count; l++)
		{
			this.SynCompositeToFixTransAndRelativeValues(this.composites[l]);
		}
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00018D28 File Offset: 0x00016F28
	public void MoveObjectOutOfWalls(IPhysicsCollider bodyToMove)
	{
		bodyToMove.UpdatePhysicsPositions();
		switch (bodyToMove.shape)
		{
		case Shape.Circle:
			this.MoveObjectOutOfWalls((DPhysicsCircle)bodyToMove);
			return;
		case Shape.Box:
			this.MoveObjectOutOfWalls((DPhysicsBox)bodyToMove);
			return;
		case Shape.RoundedRect:
			this.MoveObjectOutOfWalls((DPhysicsRoundedRect)bodyToMove);
			return;
		default:
			return;
		}
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00018D7C File Offset: 0x00016F7C
	public void MoveObjectOutOfWalls(DPhysicsCircle bodyToMove)
	{
		this.RemoveDestroyedColliders();
		int instanceId = bodyToMove.GetPhysicsParent().instanceId;
		int num = this.circles.ColliderIndex(instanceId);
		for (int i = 0; i < this.roundedRects.Length; i++)
		{
			if (DetPhysics.IsActive(this.roundedRects.physicsParents[i]))
			{
				CollisionManifold collisionInfo = new CollisionManifold
				{
					colliderIndexA = num,
					colliderIndexB = i
				};
				if (PhysTools.CollisionTest(this.circles.colliders[num], this.roundedRects.colliders[i], ref collisionInfo))
				{
					Vec2Pair vec2Pair = PhysTools.FullPositionalCorrection(collisionInfo, Fix.One, Fix.Zero);
					bodyToMove.position = this.circles.colliders[num].Pos() + vec2Pair.a;
					return;
				}
			}
		}
		int mask = LayerMask.GetMask(new string[]
		{
			"wall",
			"LethalTerrain",
			"NonLethalTerrain"
		});
		for (int j = 0; j < this.circles.Length; j++)
		{
			if ((1 << this.circles.colliders[j].layer & mask) != 0 && DetPhysics.IsActive(this.circles.physicsParents[j]) && j != num)
			{
				CollisionManifold collisionInfo2 = new CollisionManifold
				{
					colliderIndexA = num,
					colliderIndexB = j
				};
				if (PhysTools.CollisionTest(this.circles.colliders[num], this.circles.colliders[j], ref collisionInfo2))
				{
					Vec2Pair vec2Pair2 = PhysTools.FullPositionalCorrection(collisionInfo2, Fix.One, Fix.Zero);
					bodyToMove.position = this.circles.colliders[num].Pos() + vec2Pair2.a;
					return;
				}
			}
		}
		for (int k = 0; k < this.boxes.Length; k++)
		{
			if ((1 << this.boxes.colliders[k].layer & mask) != 0 && DetPhysics.IsActive(this.boxes.physicsParents[k]))
			{
				CollisionManifold collisionInfo3 = new CollisionManifold
				{
					colliderIndexA = num,
					colliderIndexB = k
				};
				if (PhysTools.CollisionTest(this.circles.colliders[num], this.boxes.colliders[k], ref collisionInfo3))
				{
					Vec2Pair vec2Pair3 = PhysTools.FullPositionalCorrection(collisionInfo3, Fix.One, Fix.Zero);
					bodyToMove.position = this.circles.colliders[num].Pos() + vec2Pair3.a;
					return;
				}
			}
		}
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00019058 File Offset: 0x00017258
	public void MoveObjectOutOfWalls(DPhysicsRoundedRect bodyToMove)
	{
		this.RemoveDestroyedColliders();
		int instanceId = bodyToMove.GetPhysicsParent().instanceId;
		int num = this.roundedRects.ColliderIndex(instanceId);
		for (int i = 0; i < this.roundedRects.Length; i++)
		{
			if (DetPhysics.IsActive(this.roundedRects.physicsParents[i]) && i != num)
			{
				CollisionManifold collisionInfo = new CollisionManifold
				{
					colliderIndexA = num,
					colliderIndexB = i
				};
				if (PhysTools.CollisionTest(this.roundedRects.colliders[num], this.roundedRects.colliders[i], ref collisionInfo))
				{
					Vec2Pair vec2Pair = PhysTools.FullPositionalCorrection(collisionInfo, Fix.One, Fix.Zero);
					bodyToMove.position = this.roundedRects.colliders[num].Pos() + vec2Pair.a;
					return;
				}
			}
		}
		int mask = LayerMask.GetMask(new string[]
		{
			"wall",
			"LethalTerrain",
			"NonLethalTerrain"
		});
		for (int j = 0; j < this.circles.Length; j++)
		{
			if ((1 << this.circles.colliders[j].layer & mask) != 0 && DetPhysics.IsActive(this.circles.physicsParents[j]))
			{
				CollisionManifold collisionInfo2 = new CollisionManifold
				{
					colliderIndexA = num,
					colliderIndexB = j
				};
				if (PhysTools.CollisionTest(this.circles.colliders[j], this.roundedRects.colliders[num], ref collisionInfo2))
				{
					Vec2Pair vec2Pair2 = PhysTools.FullPositionalCorrection(collisionInfo2, Fix.One, Fix.Zero);
					bodyToMove.position = this.roundedRects.colliders[num].Pos() + vec2Pair2.a;
					return;
				}
			}
		}
		for (int k = 0; k < this.boxes.Length; k++)
		{
			if ((1 << this.boxes.colliders[k].layer & mask) != 0 && DetPhysics.IsActive(this.boxes.physicsParents[k]))
			{
				CollisionManifold collisionInfo3 = new CollisionManifold
				{
					colliderIndexA = num,
					colliderIndexB = k
				};
				if (PhysTools.CollisionTest(this.boxes.colliders[k], this.roundedRects.colliders[num], ref collisionInfo3))
				{
					Vec2Pair vec2Pair3 = PhysTools.FullPositionalCorrection(collisionInfo3, Fix.One, Fix.Zero);
					bodyToMove.position = this.roundedRects.colliders[num].Pos() + vec2Pair3.a;
					return;
				}
			}
		}
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00019334 File Offset: 0x00017534
	public void MoveObjectOutOfWalls(DPhysicsBox bodyToMove)
	{
		this.RemoveDestroyedColliders();
		int instanceId = bodyToMove.GetPhysicsParent().instanceId;
		int num = this.boxes.ColliderIndex(instanceId);
		for (int i = 0; i < this.roundedRects.Length; i++)
		{
			if (DetPhysics.IsActive(this.roundedRects.physicsParents[i]))
			{
				CollisionManifold collisionInfo = new CollisionManifold
				{
					colliderIndexA = num,
					colliderIndexB = i
				};
				if (PhysTools.CollisionTest(this.boxes.colliders[num], this.roundedRects.colliders[i], ref collisionInfo))
				{
					Vec2Pair vec2Pair = PhysTools.FullPositionalCorrection(collisionInfo, Fix.One, Fix.Zero);
					bodyToMove.position = this.boxes.colliders[num].Pos() + vec2Pair.a;
					return;
				}
			}
		}
		int mask = LayerMask.GetMask(new string[]
		{
			"wall",
			"LethalTerrain",
			"NonLethalTerrain"
		});
		for (int j = 0; j < this.circles.Length; j++)
		{
			if ((1 << this.circles.colliders[j].layer & mask) != 0 && DetPhysics.IsActive(this.circles.physicsParents[j]))
			{
				CollisionManifold collisionInfo2 = new CollisionManifold
				{
					colliderIndexA = num,
					colliderIndexB = j
				};
				if (PhysTools.CollisionTest(this.circles.colliders[j], this.boxes.colliders[num], ref collisionInfo2))
				{
					Vec2Pair vec2Pair2 = PhysTools.FullPositionalCorrection(collisionInfo2, Fix.One, Fix.Zero);
					bodyToMove.position = this.boxes.colliders[num].Pos() + vec2Pair2.a;
					return;
				}
			}
		}
		for (int k = 0; k < this.boxes.Length; k++)
		{
			if ((1 << this.boxes.colliders[k].layer & mask) != 0 && DetPhysics.IsActive(this.boxes.physicsParents[k]) && k != num)
			{
				CollisionManifold collisionInfo3 = new CollisionManifold
				{
					colliderIndexA = num,
					colliderIndexB = k
				};
				if (PhysTools.CollisionTest(this.boxes.colliders[num], this.boxes.colliders[k], ref collisionInfo3))
				{
					Vec2Pair vec2Pair3 = PhysTools.FullPositionalCorrection(collisionInfo3, Fix.One, Fix.Zero);
					bodyToMove.position = this.boxes.colliders[num].Pos() + vec2Pair3.a;
					return;
				}
			}
		}
	}

	// Token: 0x06000224 RID: 548 RVA: 0x00019610 File Offset: 0x00017810
	public void Simulate(Fix deltaTime)
	{
		this.RemoveDestroyedColliders();
		this.ToMakeCallBacks.Clear();
		this.SyncAllPhysicsObjectsToFixTransformPosition();
		if (this.circles.Length + this.boxes.Length + this.roundedRects.Length <= 0)
		{
			return;
		}
		if (GameTime.IsTimeStopped())
		{
			deltaTime = Fix.Zero;
		}
		for (int i = 0; i < this.roundedRects.Length; i++)
		{
			if (DetPhysics.IsActive(this.roundedRects.physicsParents[i]) && !(this.roundedRects.physicsBodies[i].inverseMass <= Fix.Zero) && !this.roundedRects.physicsBodies[i].IsComposite())
			{
				Vec2 pos = this.IntegrateBody(ref this.roundedRects.physicsBodies[i], deltaTime);
				this.roundedRects.colliders[i].Translate(pos);
				this.roundedRects.colliders[i].SetRotation(this.roundedRects.physicsBodies[i].orientation);
			}
		}
		for (int j = 0; j < this.circles.Length; j++)
		{
			if (DetPhysics.IsActive(this.circles.physicsParents[j]) && !(this.circles.physicsBodies[j].inverseMass <= Fix.Zero) && !this.circles.physicsBodies[j].IsComposite())
			{
				Vec2 pos2 = this.IntegrateBody(ref this.circles.physicsBodies[j], deltaTime);
				this.circles.colliders[j].Translate(pos2);
			}
		}
		for (int k = 0; k < this.boxes.Length; k++)
		{
			if (DetPhysics.IsActive(this.boxes.physicsParents[k]) && !(this.boxes.physicsBodies[k].inverseMass <= Fix.Zero) && !this.boxes.physicsBodies[k].IsComposite())
			{
				Vec2 pos3 = this.IntegrateBody(ref this.boxes.physicsBodies[k], deltaTime);
				this.boxes.colliders[k].Translate(pos3);
				this.boxes.colliders[k].SetRotation(this.boxes.physicsBodies[k].orientation);
			}
		}
		for (int l = 0; l < this.composites.Count; l++)
		{
			if (this.composites[l].combinedBody.inverseMass != Fix.Zero && !this.composites[l].IsDestroyed)
			{
				int num = this.roundedRects.ColliderIndex(this.composites[l].roundedRectIds[0]);
				if (DetPhysics.IsActive(this.roundedRects.physicsParents[num]) && !(this.roundedRects.physicsBodies[num].inverseMass <= Fix.Zero))
				{
					for (int m = 0; m < this.composites[l].roundedRectIds.Count; m++)
					{
						int num2 = this.roundedRects.ColliderIndex(this.composites[l].roundedRectIds[m]);
						CompositeBody compositeBody = this.composites[l];
						compositeBody.combinedBody.force = compositeBody.combinedBody.force + this.roundedRects.physicsBodies[num2].force;
						this.roundedRects.physicsBodies[num2].force = Vec2.zero;
					}
					CompositeBody compositeBody2 = this.composites[l];
					compositeBody2.combinedBody.velocity = compositeBody2.combinedBody.velocity + (deltaTime * new Vec2(Fix.Zero, this.gravityAccel * this.composites[l].combinedBody.gravityScale) + GameTime.FixedTimeStep * this.composites[l].combinedBody.force * this.composites[l].combinedBody.inverseMass);
					Vec2 vec = this.composites[l].combinedBody.velocity * deltaTime;
					this.composites[l].combinedBody.force = Vec2.zero;
					this.composites[l].position += vec;
					CompositeBody compositeBody3 = this.composites[l];
					compositeBody3.combinedBody.orientation = compositeBody3.combinedBody.orientation + deltaTime * this.composites[l].combinedBody.angularVelocity;
					this.composites[l].combinedBody.orientation = (this.composites[l].combinedBody.orientation % Fix.PiTimes2 + Fix.PiTimes2) % Fix.PiTimes2;
					CompositeBody compositeBody4 = this.composites[l];
					compositeBody4.combinedBody.velocity = compositeBody4.combinedBody.velocity * ((deltaTime == Fix.Zero) ? Fix.One : this.composites[l].combinedBody.airDrag);
					CompositeBody compositeBody5 = this.composites[l];
					compositeBody5.combinedBody.angularVelocity = compositeBody5.combinedBody.angularVelocity * ((deltaTime == Fix.Zero) ? Fix.One : this.composites[l].combinedBody.rotationalDrag);
					Debug.DrawRay((Vector3)this.composites[l].position, Vector3.up * 0.15f, Color.magenta);
					Debug.DrawRay((Vector3)this.composites[l].position, Vector3.down * 0.15f, Color.magenta);
					Debug.DrawRay((Vector3)this.composites[l].position, Vector3.left * 0.15f, Color.magenta);
					Debug.DrawRay((Vector3)this.composites[l].position, Vector3.right * 0.15f, Color.magenta);
					Vec2 u = new Vec2(this.composites[l].combinedBody.orientation);
					for (int n = 0; n < this.composites[l].roundedRectIds.Count; n++)
					{
						int num3 = this.roundedRects.ColliderIndex(this.composites[l].roundedRectIds[n]);
						this.roundedRects.colliders[num3].Translate(vec);
						this.roundedRects.physicsBodies[num3].orientation = this.composites[l].combinedBody.orientation;
						this.roundedRects.colliders[num3].SetRotation(this.roundedRects.physicsBodies[num3].orientation);
					}
					for (int num4 = 0; num4 < this.composites[l].circleIds.Count; num4++)
					{
						int num5 = this.circles.ColliderIndex(this.composites[l].circleIds[num4]);
						Vec2 u2 = Vec2.ComplexMul(this.circles.physicsBodies[num5].relativePos, u);
						this.circles.colliders[num5].center = this.composites[l].position + u2;
						this.circles.physicsBodies[num5].orientation = this.composites[l].combinedBody.orientation + this.circles.physicsBodies[num5].relativeOrientation;
					}
					for (int num6 = 0; num6 < this.composites[l].boxIds.Count; num6++)
					{
						int num7 = this.boxes.ColliderIndex(this.composites[l].boxIds[num6]);
						Vec2 u3 = Vec2.ComplexMul(this.boxes.physicsBodies[num7].relativePos, u);
						this.boxes.colliders[num7].center = this.composites[l].position + u3;
						this.boxes.physicsBodies[num7].orientation = this.composites[l].combinedBody.orientation + this.boxes.physicsBodies[num7].relativeOrientation;
						this.boxes.colliders[num7].SetRotation(this.boxes.physicsBodies[num7].orientation);
					}
				}
			}
		}
		this.bbCount = 0;
		Vec2 v = default(Vec2);
		for (int num8 = 0; num8 < this.roundedRects.Length; num8++)
		{
			if (DetPhysics.IsActive(this.roundedRects.physicsParents[num8]))
			{
				this.boundingBoxes[this.bbCount] = PhysTools.ComputeBoundingBox(this.roundedRects.colliders[num8], num8);
				this.bb_rope_rr[this.bbCount] = this.boundingBoxes[this.bbCount];
				this.bbCount++;
				v += this.roundedRects.colliders[num8].Pos();
			}
		}
		this.roundedRectangleBBs = this.bbCount;
		for (int num9 = 0; num9 < this.circles.Length; num9++)
		{
			if (DetPhysics.IsActive(this.circles.physicsParents[num9]))
			{
				this.boundingBoxes[this.bbCount] = PhysTools.ComputeBoundingBox(this.circles.colliders[num9], num9);
				this.bbCount++;
				v += this.circles.colliders[num9].Pos();
			}
		}
		for (int num10 = 0; num10 < this.boxes.Length; num10++)
		{
			if (DetPhysics.IsActive(this.boxes.physicsParents[num10]))
			{
				this.boundingBoxes[this.bbCount] = PhysTools.ComputeBoundingBox(this.boxes.colliders[num10], num10);
				this.bbCount++;
				v += this.boxes.colliders[num10].Pos();
			}
		}
		int layer = LayerMask.NameToLayer("effect");
		for (int num11 = 0; num11 < this.ropes.ropeBodies.Length; num11++)
		{
			if (this.ropes.ropeBodies[num11].enabled)
			{
				this.bb_rope_rr[this.roundedRectangleBBs] = PhysTools.ComputeBoundingBox(this.ropes.ropeBodies[num11], layer);
				this.roundedRectangleBBs++;
			}
		}
		if (this.roundedRectangleBBs == 0)
		{
			this.roundedRectangleBBs = 1;
		}
		if (this.bbCount == 0)
		{
			this.bbCount = 1;
		}
		v /= (Fix)((long)this.bbCount);
		Vec2 vec2 = default(Vec2);
		for (int num12 = 0; num12 < this.roundedRects.Length; num12++)
		{
			Vec2 vec3 = v - this.roundedRects.colliders[num12].Pos();
			vec3.x *= vec3.x;
			vec3.y *= vec3.y;
			vec2 += vec3;
		}
		this.sweepX_roundedRectanglesOnly = (vec2.x > vec2.y);
		for (int num13 = 0; num13 < this.circles.Length; num13++)
		{
			Vec2 vec4 = v - this.circles.colliders[num13].Pos();
			vec4.x *= vec4.x;
			vec4.y *= vec4.y;
			vec2 += vec4;
		}
		for (int num14 = 0; num14 < this.boxes.Length; num14++)
		{
			Vec2 vec5 = v - this.boxes.colliders[num14].Pos();
			vec5.x *= vec5.x;
			vec5.y *= vec5.y;
			vec2 += vec5;
		}
		this.potentialColliderIds_BoxBox.Clear();
		this.potentialColliderIds_BoxRR.Clear();
		this.potentialColliderIds_CircleBox.Clear();
		this.potentialColliderIds_CircleCircle.Clear();
		this.potentialColliderIds_CircleRR.Clear();
		this.potentialColliderIds_RR_RR.Clear();
		if (vec2.x > vec2.y)
		{
			this.SortAndSweepXAxis(this.bbCount);
		}
		else
		{
			this.SortAndSweepYAxis(this.bbCount);
		}
		if (this.sweepX_roundedRectanglesOnly)
		{
			this.SortAndSweepXAxis_ropes(this.roundedRectangleBBs);
		}
		else
		{
			this.SortAndSweepYAxis_ropes(this.roundedRectangleBBs);
		}
		this.SimulateRopes_parallel(deltaTime);
		this.UpdateBeams();
		for (int num15 = 0; num15 < this.potentialColliderIds_RR_RR.Count; num15++)
		{
			int id = this.potentialColliderIds_RR_RR[num15].id1;
			int id2 = this.potentialColliderIds_RR_RR[num15].id2;
			if (!this.roundedRects.physicsBodies[id].SameCompositeAs(this.roundedRects.physicsBodies[id2]) && PhysTools.CollisionTest(this.roundedRects.colliders[id], this.roundedRects.colliders[id2], ref this.collisions[this.collisionCount]))
			{
				this.collisions[this.collisionCount].colliderIndexA = id;
				this.collisions[this.collisionCount].colliderIndexB = id2;
				Vector3 start = (Vector3)this.collisions[this.collisionCount].contactPoint;
				Debug.DrawRay(start, Vector3.up * 0.15f, Color.green);
				Debug.DrawRay(start, Vector3.down * 0.15f, Color.green);
				Debug.DrawRay(start, Vector3.left * 0.15f, Color.green);
				Debug.DrawRay(start, Vector3.right * 0.15f, Color.green);
				this.collisionCount++;
			}
		}
		for (int num16 = 0; num16 < this.collisionCount; num16++)
		{
			this.PrepareCollisionCallBacks(this.collisions[num16], this.roundedRects.colliders[this.collisions[num16].colliderIndexA], this.roundedRects.colliders[this.collisions[num16].colliderIndexB], this.roundedRects.physicsParents[this.collisions[num16].colliderIndexA], this.roundedRects.physicsParents[this.collisions[num16].colliderIndexB], this.roundedRects.physicsBodies[this.collisions[num16].colliderIndexA].velocity, this.roundedRects.physicsBodies[this.collisions[num16].colliderIndexB].velocity);
		}
		for (int num17 = 0; num17 < this.collisionCount; num17++)
		{
			if (!this.roundedRects.physicsBodies[this.collisions[num17].colliderIndexA].IsTrigger() && !this.roundedRects.physicsBodies[this.collisions[num17].colliderIndexB].IsTrigger())
			{
				PhysTools.ResolveCollision(this.collisions[num17], ref this.roundedRects.physicsBodies[this.collisions[num17].colliderIndexA], ref this.roundedRects.physicsBodies[this.collisions[num17].colliderIndexB], this.roundedRects.colliders[this.collisions[num17].colliderIndexA].box.center, this.roundedRects.colliders[this.collisions[num17].colliderIndexB].box.center);
				Vec2Pair vec2Pair = PhysTools.PositionalCorrection(this.collisions[num17], this.roundedRects.physicsBodies[this.collisions[num17].colliderIndexA].inverseMass, this.roundedRects.physicsBodies[this.collisions[num17].colliderIndexB].inverseMass);
				RoundedRect[] colliders = this.roundedRects.colliders;
				int colliderIndexA = this.collisions[num17].colliderIndexA;
				colliders[colliderIndexA].box.center = colliders[colliderIndexA].box.center + vec2Pair.a;
				RoundedRect[] colliders2 = this.roundedRects.colliders;
				int colliderIndexB = this.collisions[num17].colliderIndexB;
				colliders2[colliderIndexB].box.center = colliders2[colliderIndexB].box.center + vec2Pair.b;
				if (this.roundedRects.physicsBodies[this.collisions[num17].colliderIndexA].IsComposite())
				{
					this.roundedRects.physicsBodies[this.collisions[num17].colliderIndexA].compositeParent.position += vec2Pair.a;
				}
				if (this.roundedRects.physicsBodies[this.collisions[num17].colliderIndexB].IsComposite())
				{
					this.roundedRects.physicsBodies[this.collisions[num17].colliderIndexB].compositeParent.position += vec2Pair.b;
				}
			}
		}
		this.collisionCount = 0;
		for (int num18 = 0; num18 < this.potentialColliderIds_BoxRR.Count; num18++)
		{
			int id3 = this.potentialColliderIds_BoxRR[num18].id1;
			int id4 = this.potentialColliderIds_BoxRR[num18].id2;
			if (!this.boxes.physicsBodies[id3].SameCompositeAs(this.roundedRects.physicsBodies[id4]) && PhysTools.CollisionTest(this.boxes.colliders[id3], this.roundedRects.colliders[id4], ref this.collisions[this.collisionCount]))
			{
				this.collisions[this.collisionCount].colliderIndexA = id3;
				this.collisions[this.collisionCount].colliderIndexB = id4;
				Vector3 start2 = (Vector3)this.collisions[this.collisionCount].contactPoint;
				Vector3 dir = (Vector3)(this.collisions[this.collisionCount].normal * this.collisions[this.collisionCount].penetration);
				Debug.DrawRay(start2, Vector3.up * 0.15f, Color.green);
				Debug.DrawRay(start2, Vector3.down * 0.15f, Color.green);
				Debug.DrawRay(start2, Vector3.left * 0.15f, Color.green);
				Debug.DrawRay(start2, Vector3.right * 0.15f, Color.green);
				Debug.DrawRay(start2, dir, Color.yellow);
				this.collisionCount++;
			}
		}
		for (int num19 = 0; num19 < this.collisionCount; num19++)
		{
			this.PrepareCollisionCallBacks(this.collisions[num19], this.boxes.colliders[this.collisions[num19].colliderIndexA], this.roundedRects.colliders[this.collisions[num19].colliderIndexB], this.boxes.physicsParents[this.collisions[num19].colliderIndexA], this.roundedRects.physicsParents[this.collisions[num19].colliderIndexB], this.boxes.physicsBodies[this.collisions[num19].colliderIndexA].velocity, this.roundedRects.physicsBodies[this.collisions[num19].colliderIndexB].velocity);
		}
		for (int num20 = 0; num20 < this.collisionCount; num20++)
		{
			if (!this.boxes.physicsBodies[this.collisions[num20].colliderIndexA].IsTrigger() && !this.roundedRects.physicsBodies[this.collisions[num20].colliderIndexB].IsTrigger())
			{
				PhysTools.ResolveCollision(this.collisions[num20], ref this.boxes.physicsBodies[this.collisions[num20].colliderIndexA], ref this.roundedRects.physicsBodies[this.collisions[num20].colliderIndexB], this.boxes.colliders[this.collisions[num20].colliderIndexA].center, this.roundedRects.colliders[this.collisions[num20].colliderIndexB].box.center);
				Vec2Pair vec2Pair2 = PhysTools.PositionalCorrection(this.collisions[num20], this.boxes.physicsBodies[this.collisions[num20].colliderIndexA].inverseMass, this.roundedRects.physicsBodies[this.collisions[num20].colliderIndexB].inverseMass);
				Box[] colliders3 = this.boxes.colliders;
				int colliderIndexA2 = this.collisions[num20].colliderIndexA;
				colliders3[colliderIndexA2].center = colliders3[colliderIndexA2].center + vec2Pair2.a;
				RoundedRect[] colliders4 = this.roundedRects.colliders;
				int colliderIndexB2 = this.collisions[num20].colliderIndexB;
				colliders4[colliderIndexB2].box.center = colliders4[colliderIndexB2].box.center + vec2Pair2.b;
				if (this.boxes.physicsBodies[this.collisions[num20].colliderIndexA].IsComposite())
				{
					this.boxes.physicsBodies[this.collisions[num20].colliderIndexA].compositeParent.position += vec2Pair2.a;
				}
				if (this.roundedRects.physicsBodies[this.collisions[num20].colliderIndexB].IsComposite())
				{
					this.roundedRects.physicsBodies[this.collisions[num20].colliderIndexB].compositeParent.position += vec2Pair2.b;
				}
			}
		}
		this.collisionCount = 0;
		for (int num21 = 0; num21 < this.potentialColliderIds_CircleRR.Count; num21++)
		{
			int id5 = this.potentialColliderIds_CircleRR[num21].id1;
			int id6 = this.potentialColliderIds_CircleRR[num21].id2;
			if (!this.circles.physicsBodies[id5].SameCompositeAs(this.roundedRects.physicsBodies[id6]) && PhysTools.CollisionTest(this.circles.colliders[id5], this.roundedRects.colliders[id6], ref this.collisions[this.collisionCount]))
			{
				this.collisions[this.collisionCount].colliderIndexA = id5;
				this.collisions[this.collisionCount].colliderIndexB = id6;
				Debug.DrawRay((Vector3)this.roundedRects.colliders[id6].box.center, (Vector3)(this.collisions[this.collisionCount].normal * this.collisions[this.collisionCount].penetration), Color.yellow);
				Vec2 contactPoint = this.collisions[this.collisionCount].contactPoint;
				Debug.DrawRay((Vector3)contactPoint, Vector3.up * 0.15f, Color.green);
				Debug.DrawRay((Vector3)contactPoint, Vector3.down * 0.15f, Color.green);
				Debug.DrawRay((Vector3)contactPoint, Vector3.left * 0.15f, Color.green);
				Debug.DrawRay((Vector3)contactPoint, Vector3.right * 0.15f, Color.green);
				this.collisionCount++;
			}
		}
		for (int num22 = 0; num22 < this.collisionCount; num22++)
		{
			this.PrepareCollisionCallBacks(this.collisions[num22], this.circles.colliders[this.collisions[num22].colliderIndexA], this.roundedRects.colliders[this.collisions[num22].colliderIndexB], this.circles.physicsParents[this.collisions[num22].colliderIndexA], this.roundedRects.physicsParents[this.collisions[num22].colliderIndexB], this.circles.physicsBodies[this.collisions[num22].colliderIndexA].velocity, this.roundedRects.physicsBodies[this.collisions[num22].colliderIndexB].velocity);
		}
		for (int num23 = 0; num23 < this.collisionCount; num23++)
		{
			if (!this.circles.physicsBodies[this.collisions[num23].colliderIndexA].IsTrigger() && !this.roundedRects.physicsBodies[this.collisions[num23].colliderIndexB].IsTrigger())
			{
				PhysTools.ResolveCollision(this.collisions[num23], ref this.circles.physicsBodies[this.collisions[num23].colliderIndexA], ref this.roundedRects.physicsBodies[this.collisions[num23].colliderIndexB], this.circles.colliders[this.collisions[num23].colliderIndexA].center, this.roundedRects.colliders[this.collisions[num23].colliderIndexB].box.center);
				Vec2Pair vec2Pair3 = PhysTools.PositionalCorrection(this.collisions[num23], this.circles.physicsBodies[this.collisions[num23].colliderIndexA].inverseMass, this.roundedRects.physicsBodies[this.collisions[num23].colliderIndexB].inverseMass);
				Circle[] colliders5 = this.circles.colliders;
				int colliderIndexA3 = this.collisions[num23].colliderIndexA;
				colliders5[colliderIndexA3].center = colliders5[colliderIndexA3].center + vec2Pair3.a;
				RoundedRect[] colliders6 = this.roundedRects.colliders;
				int colliderIndexB3 = this.collisions[num23].colliderIndexB;
				colliders6[colliderIndexB3].box.center = colliders6[colliderIndexB3].box.center + vec2Pair3.b;
				if (this.circles.physicsBodies[this.collisions[num23].colliderIndexA].IsComposite())
				{
					this.circles.physicsBodies[this.collisions[num23].colliderIndexA].compositeParent.position += vec2Pair3.a;
				}
				if (this.roundedRects.physicsBodies[this.collisions[num23].colliderIndexB].IsComposite())
				{
					this.roundedRects.physicsBodies[this.collisions[num23].colliderIndexB].compositeParent.position += vec2Pair3.b;
				}
			}
		}
		this.collisionCount = 0;
		for (int num24 = 0; num24 < this.potentialColliderIds_CircleCircle.Count; num24++)
		{
			int id7 = this.potentialColliderIds_CircleCircle[num24].id1;
			int id8 = this.potentialColliderIds_CircleCircle[num24].id2;
			if (!this.circles.physicsBodies[id7].SameCompositeAs(this.circles.physicsBodies[id8]) && PhysTools.CollisionTest(this.circles.colliders[id7], this.circles.colliders[id8], ref this.collisions[this.collisionCount]))
			{
				this.collisions[this.collisionCount].colliderIndexA = id7;
				this.collisions[this.collisionCount].colliderIndexB = id8;
				Vector3 start3 = (Vector3)this.collisions[this.collisionCount].contactPoint;
				Debug.DrawRay(start3, Vector3.up * 0.15f, Color.green);
				Debug.DrawRay(start3, Vector3.down * 0.15f, Color.green);
				Debug.DrawRay(start3, Vector3.left * 0.15f, Color.green);
				Debug.DrawRay(start3, Vector3.right * 0.15f, Color.green);
				this.collisionCount++;
			}
		}
		for (int num25 = 0; num25 < this.collisionCount; num25++)
		{
			this.PrepareCollisionCallBacks(this.collisions[num25], this.circles.colliders[this.collisions[num25].colliderIndexA], this.circles.colliders[this.collisions[num25].colliderIndexB], this.circles.physicsParents[this.collisions[num25].colliderIndexA], this.circles.physicsParents[this.collisions[num25].colliderIndexB], this.circles.physicsBodies[this.collisions[num25].colliderIndexA].velocity, this.circles.physicsBodies[this.collisions[num25].colliderIndexB].velocity);
		}
		for (int num26 = 0; num26 < this.collisionCount; num26++)
		{
			if (!this.circles.physicsBodies[this.collisions[num26].colliderIndexA].IsTrigger() && !this.circles.physicsBodies[this.collisions[num26].colliderIndexB].IsTrigger())
			{
				PhysTools.ResolveCollision(this.collisions[num26], ref this.circles.physicsBodies[this.collisions[num26].colliderIndexA], ref this.circles.physicsBodies[this.collisions[num26].colliderIndexB], this.circles.colliders[this.collisions[num26].colliderIndexA].center, this.circles.colliders[this.collisions[num26].colliderIndexB].center);
				Vec2Pair vec2Pair4 = PhysTools.PositionalCorrection(this.collisions[num26], this.circles.physicsBodies[this.collisions[num26].colliderIndexA].inverseMass, this.circles.physicsBodies[this.collisions[num26].colliderIndexB].inverseMass);
				Circle[] colliders7 = this.circles.colliders;
				int colliderIndexA4 = this.collisions[num26].colliderIndexA;
				colliders7[colliderIndexA4].center = colliders7[colliderIndexA4].center + vec2Pair4.a;
				Circle[] colliders8 = this.circles.colliders;
				int colliderIndexB4 = this.collisions[num26].colliderIndexB;
				colliders8[colliderIndexB4].center = colliders8[colliderIndexB4].center + vec2Pair4.b;
				if (this.circles.physicsBodies[this.collisions[num26].colliderIndexA].IsComposite())
				{
					this.circles.physicsBodies[this.collisions[num26].colliderIndexA].compositeParent.position += vec2Pair4.a;
				}
				if (this.circles.physicsBodies[this.collisions[num26].colliderIndexB].IsComposite())
				{
					this.circles.physicsBodies[this.collisions[num26].colliderIndexB].compositeParent.position += vec2Pair4.b;
				}
			}
		}
		this.collisionCount = 0;
		for (int num27 = 0; num27 < this.potentialColliderIds_CircleBox.Count; num27++)
		{
			int id9 = this.potentialColliderIds_CircleBox[num27].id1;
			int id10 = this.potentialColliderIds_CircleBox[num27].id2;
			if (!this.circles.physicsBodies[id9].SameCompositeAs(this.boxes.physicsBodies[id10]) && PhysTools.CollisionTest(this.circles.colliders[id9], this.boxes.colliders[id10], ref this.collisions[this.collisionCount]))
			{
				this.collisions[this.collisionCount].colliderIndexA = id9;
				this.collisions[this.collisionCount].colliderIndexB = id10;
				Debug.DrawRay((Vector3)this.boxes.colliders[id10].center, (Vector3)(this.collisions[this.collisionCount].normal * this.collisions[this.collisionCount].penetration), Color.yellow);
				Vec2 contactPoint2 = this.collisions[this.collisionCount].contactPoint;
				Debug.DrawRay((Vector3)contactPoint2, Vector3.up * 0.15f, Color.green);
				Debug.DrawRay((Vector3)contactPoint2, Vector3.down * 0.15f, Color.green);
				Debug.DrawRay((Vector3)contactPoint2, Vector3.left * 0.15f, Color.green);
				Debug.DrawRay((Vector3)contactPoint2, Vector3.right * 0.15f, Color.green);
				this.collisionCount++;
			}
		}
		for (int num28 = 0; num28 < this.collisionCount; num28++)
		{
			this.PrepareCollisionCallBacks(this.collisions[num28], this.circles.colliders[this.collisions[num28].colliderIndexA], this.boxes.colliders[this.collisions[num28].colliderIndexB], this.circles.physicsParents[this.collisions[num28].colliderIndexA], this.boxes.physicsParents[this.collisions[num28].colliderIndexB], this.circles.physicsBodies[this.collisions[num28].colliderIndexA].velocity, this.boxes.physicsBodies[this.collisions[num28].colliderIndexB].velocity);
		}
		for (int num29 = 0; num29 < this.collisionCount; num29++)
		{
			if (!this.circles.physicsBodies[this.collisions[num29].colliderIndexA].IsTrigger() && !this.boxes.physicsBodies[this.collisions[num29].colliderIndexB].IsTrigger())
			{
				PhysTools.ResolveCollision(this.collisions[num29], ref this.circles.physicsBodies[this.collisions[num29].colliderIndexA], ref this.boxes.physicsBodies[this.collisions[num29].colliderIndexB], this.circles.colliders[this.collisions[num29].colliderIndexA].center, this.boxes.colliders[this.collisions[num29].colliderIndexB].center);
				Vec2Pair vec2Pair5 = PhysTools.PositionalCorrection(this.collisions[num29], this.circles.physicsBodies[this.collisions[num29].colliderIndexA].inverseMass, this.boxes.physicsBodies[this.collisions[num29].colliderIndexB].inverseMass);
				Circle[] colliders9 = this.circles.colliders;
				int colliderIndexA5 = this.collisions[num29].colliderIndexA;
				colliders9[colliderIndexA5].center = colliders9[colliderIndexA5].center + vec2Pair5.a;
				Box[] colliders10 = this.boxes.colliders;
				int colliderIndexB5 = this.collisions[num29].colliderIndexB;
				colliders10[colliderIndexB5].center = colliders10[colliderIndexB5].center + vec2Pair5.b;
				if (this.circles.physicsBodies[this.collisions[num29].colliderIndexA].IsComposite())
				{
					this.circles.physicsBodies[this.collisions[num29].colliderIndexA].compositeParent.position += vec2Pair5.a;
				}
				if (this.boxes.physicsBodies[this.collisions[num29].colliderIndexB].IsComposite())
				{
					this.boxes.physicsBodies[this.collisions[num29].colliderIndexB].compositeParent.position += vec2Pair5.b;
				}
			}
		}
		this.collisionCount = 0;
		for (int num30 = 0; num30 < this.potentialColliderIds_BoxBox.Count; num30++)
		{
			int id11 = this.potentialColliderIds_BoxBox[num30].id1;
			int id12 = this.potentialColliderIds_BoxBox[num30].id2;
			if (!this.boxes.physicsBodies[id11].SameCompositeAs(this.boxes.physicsBodies[id12]) && PhysTools.CollisionTest(this.boxes.colliders[id11], this.boxes.colliders[id12], ref this.collisions[this.collisionCount]))
			{
				this.collisions[this.collisionCount].colliderIndexA = id11;
				this.collisions[this.collisionCount].colliderIndexB = id12;
				Vector3 start4 = (Vector3)this.collisions[this.collisionCount].contactPoint;
				Debug.DrawRay(start4, Vector3.up * 0.15f, Color.green);
				Debug.DrawRay(start4, Vector3.down * 0.15f, Color.green);
				Debug.DrawRay(start4, Vector3.left * 0.15f, Color.green);
				Debug.DrawRay(start4, Vector3.right * 0.15f, Color.green);
				this.collisionCount++;
			}
		}
		for (int num31 = 0; num31 < this.collisionCount; num31++)
		{
			this.PrepareCollisionCallBacks(this.collisions[num31], this.boxes.colliders[this.collisions[num31].colliderIndexA], this.boxes.colliders[this.collisions[num31].colliderIndexB], this.boxes.physicsParents[this.collisions[num31].colliderIndexA], this.boxes.physicsParents[this.collisions[num31].colliderIndexB], this.boxes.physicsBodies[this.collisions[num31].colliderIndexA].velocity, this.boxes.physicsBodies[this.collisions[num31].colliderIndexB].velocity);
		}
		for (int num32 = 0; num32 < this.collisionCount; num32++)
		{
			if (!this.boxes.physicsBodies[this.collisions[num32].colliderIndexA].IsTrigger() && !this.boxes.physicsBodies[this.collisions[num32].colliderIndexB].IsTrigger())
			{
				PhysTools.ResolveCollision(this.collisions[num32], ref this.boxes.physicsBodies[this.collisions[num32].colliderIndexA], ref this.boxes.physicsBodies[this.collisions[num32].colliderIndexB], this.boxes.colliders[this.collisions[num32].colliderIndexA].center, this.boxes.colliders[this.collisions[num32].colliderIndexB].center);
				Vec2Pair vec2Pair6 = PhysTools.PositionalCorrection(this.collisions[num32], this.boxes.physicsBodies[this.collisions[num32].colliderIndexA].inverseMass, this.boxes.physicsBodies[this.collisions[num32].colliderIndexB].inverseMass);
				Box[] colliders11 = this.boxes.colliders;
				int colliderIndexA6 = this.collisions[num32].colliderIndexA;
				colliders11[colliderIndexA6].center = colliders11[colliderIndexA6].center + vec2Pair6.a;
				Box[] colliders12 = this.boxes.colliders;
				int colliderIndexB6 = this.collisions[num32].colliderIndexB;
				colliders12[colliderIndexB6].center = colliders12[colliderIndexB6].center + vec2Pair6.b;
				if (this.boxes.physicsBodies[this.collisions[num32].colliderIndexA].IsComposite())
				{
					this.boxes.physicsBodies[this.collisions[num32].colliderIndexA].compositeParent.position += vec2Pair6.a;
				}
				if (this.boxes.physicsBodies[this.collisions[num32].colliderIndexB].IsComposite())
				{
					this.boxes.physicsBodies[this.collisions[num32].colliderIndexB].compositeParent.position += vec2Pair6.b;
				}
			}
		}
		this.collisionCount = 0;
		for (int num33 = 0; num33 < this.roundedRects.Length; num33++)
		{
			if (!this.roundedRects.physicsBodies[num33].IsTrigger())
			{
				DetPhysics.SyncGameObject(this.roundedRects.colliders[num33], ref this.roundedRects.physicsParents[num33], ref this.roundedRects.physicsBodies[num33]);
			}
		}
		for (int num34 = 0; num34 < this.circles.Length; num34++)
		{
			if (!this.circles.physicsBodies[num34].IsTrigger())
			{
				DetPhysics.SyncGameObject(this.circles.colliders[num34], ref this.circles.physicsParents[num34], ref this.circles.physicsBodies[num34]);
			}
		}
		for (int num35 = 0; num35 < this.boxes.Length; num35++)
		{
			if (!this.boxes.physicsBodies[num35].IsTrigger())
			{
				DetPhysics.SyncGameObject(this.boxes.colliders[num35], ref this.boxes.physicsParents[num35], ref this.boxes.physicsBodies[num35]);
			}
		}
		for (int num36 = 0; num36 < this.ToMakeCallBacks.Count; num36++)
		{
			this.ToMakeCallBacks[num36].pp.collisionCallback.OnCollide(this.ToMakeCallBacks[num36]);
		}
	}

	// Token: 0x040002A9 RID: 681
	private static DetPhysics instance;

	// Token: 0x040002AA RID: 682
	public static int orbLayer;

	// Token: 0x040002AB RID: 683
	public static int wallLayer;

	// Token: 0x040002AC RID: 684
	public static int affectorLayer;

	// Token: 0x040002AD RID: 685
	public static int playerLayer;

	// Token: 0x040002AE RID: 686
	public static int projectileLayer;

	// Token: 0x040002AF RID: 687
	public static int terrainLayer;

	// Token: 0x040002B0 RID: 688
	public static int lethalterrainLayer;

	// Token: 0x040002B1 RID: 689
	public Fix gravityAccel = (Fix)(-9.82);

	// Token: 0x040002B2 RID: 690
	public PhysicsBodyList<Circle> circles = new PhysicsBodyList<Circle>();

	// Token: 0x040002B3 RID: 691
	public PhysicsBodyList<Box> boxes = new PhysicsBodyList<Box>();

	// Token: 0x040002B4 RID: 692
	public PhysicsBodyList<RoundedRect> roundedRects = new PhysicsBodyList<RoundedRect>();

	// Token: 0x040002B5 RID: 693
	public RopeBodyList ropes;

	// Token: 0x040002B6 RID: 694
	private AABB[] boundingBoxes = new AABB[4096];

	// Token: 0x040002B7 RID: 695
	private AABB[] bb_rope_rr = new AABB[1024];

	// Token: 0x040002B8 RID: 696
	private int roundedRectangleBBs;

	// Token: 0x040002B9 RID: 697
	private bool sweepX_roundedRectanglesOnly;

	// Token: 0x040002BA RID: 698
	private List<int> activeIds = new List<int>(4096);

	// Token: 0x040002BB RID: 699
	private AABBXComparer boundingBoxComparerX = new AABBXComparer();

	// Token: 0x040002BC RID: 700
	private AABBYComparer boundingBoxComparerY = new AABBYComparer();

	// Token: 0x040002BD RID: 701
	private List<IdPair> potentialColliderIds_CircleCircle = new List<IdPair>(4096);

	// Token: 0x040002BE RID: 702
	private List<IdPair> potentialColliderIds_CircleBox = new List<IdPair>(4096);

	// Token: 0x040002BF RID: 703
	private List<IdPair> potentialColliderIds_CircleRR = new List<IdPair>(4096);

	// Token: 0x040002C0 RID: 704
	private List<IdPair> potentialColliderIds_BoxBox = new List<IdPair>(4096);

	// Token: 0x040002C1 RID: 705
	private List<IdPair> potentialColliderIds_BoxRR = new List<IdPair>(4096);

	// Token: 0x040002C2 RID: 706
	private List<IdPair> potentialColliderIds_RR_RR = new List<IdPair>(4096);

	// Token: 0x040002C3 RID: 707
	public List<CompositeBody> composites = new List<CompositeBody>(128);

	// Token: 0x040002C4 RID: 708
	public Fix ropeGravity;

	// Token: 0x040002C5 RID: 709
	public int ropeRelaxationIterations;

	// Token: 0x040002C6 RID: 710
	public Fix ropePlayerMass01;

	// Token: 0x040002C7 RID: 711
	public Fix ropeSegmentRadius;

	// Token: 0x040002C8 RID: 712
	public Fix playerGravity;

	// Token: 0x040002C9 RID: 713
	public Fix platformStretchiness;

	// Token: 0x040002CA RID: 714
	public Fix maxStretchLength;

	// Token: 0x040002CB RID: 715
	public Fix groundedPlayerRopeStr;

	// Token: 0x040002CC RID: 716
	[HideInInspector]
	public Fix SimDeltaTimeThisFrame;

	// Token: 0x040002CD RID: 717
	private static LevelType levelTypeThisFrame;

	// Token: 0x040002CE RID: 718
	private int beamsThisFrame;

	// Token: 0x040002CF RID: 719
	[HideInInspector]
	public DetPhysics.BeamBody[] beamBodies = new DetPhysics.BeamBody[128];

	// Token: 0x040002D0 RID: 720
	private int initialBeamCount;

	// Token: 0x040002D1 RID: 721
	public Fix maxBeamDistance;

	// Token: 0x040002D2 RID: 722
	public Fix beamWidth;

	// Token: 0x040002D3 RID: 723
	public BeamObject beamObjectPrefab;

	// Token: 0x040002D4 RID: 724
	public BeamHitAnim hitEffectPrefab;

	// Token: 0x040002D5 RID: 725
	public AnimationCurveFixed beamWidthAnim;

	// Token: 0x040002D6 RID: 726
	private DetPhysics.BeamCrossingRecord[] crossingsLastFrame = new DetPhysics.BeamCrossingRecord[64];

	// Token: 0x040002D7 RID: 727
	private int crossingsLastFrameCount;

	// Token: 0x040002D8 RID: 728
	private DetPhysics.BeamCrossing[] crossingsThisFrame = new DetPhysics.BeamCrossing[64];

	// Token: 0x040002D9 RID: 729
	private int crossingsThisFrameCount;

	// Token: 0x040002DA RID: 730
	[NonSerialized]
	public DetPhysics.BeamRole[] beamRoles = new DetPhysics.BeamRole[128];

	// Token: 0x040002DB RID: 731
	private short[] beamParentInd = new short[128];

	// Token: 0x040002DC RID: 732
	private bool[] beamIsReflected = new bool[128];

	// Token: 0x040002DD RID: 733
	private bool[] beamWasReflected = new bool[128];

	// Token: 0x040002DE RID: 734
	private List<int> idReflectedLastFrame = new List<int>(128);

	// Token: 0x040002DF RID: 735
	private Fix[] beamReflectionDistance = new Fix[128];

	// Token: 0x040002E0 RID: 736
	private FixTransform[] beamRaycastHitRRs = new FixTransform[128];

	// Token: 0x040002E1 RID: 737
	private BeamObject[] beamObjectPool = new BeamObject[512];

	// Token: 0x040002E2 RID: 738
	private BeamHitAnim[] beamHitEffectPool = new BeamHitAnim[512];

	// Token: 0x040002E3 RID: 739
	public beamAfterEffect beamAfterEffectPrefab;

	// Token: 0x040002E4 RID: 740
	public ParticleSystem beamAfterHitEffectPrefab;

	// Token: 0x040002E5 RID: 741
	private HashMap_short lineIdtoInd = new HashMap_short(128, 128);

	// Token: 0x040002E6 RID: 742
	private short[] map_ValuesLastFrame = new short[128];

	// Token: 0x040002E7 RID: 743
	private int[] map_keysLastFrame = new int[128];

	// Token: 0x040002E8 RID: 744
	private int keyCountLastFrame;

	// Token: 0x040002E9 RID: 745
	private DetPhysics.BeamRole[] beamRolesLastFrame = new DetPhysics.BeamRole[128];

	// Token: 0x040002EA RID: 746
	private int totalBeamsLastFrame;

	// Token: 0x040002EB RID: 747
	public BeamColorList playerBeamColors;

	// Token: 0x040002EC RID: 748
	public Fix beamParentOffset;

	// Token: 0x040002ED RID: 749
	public Fix beamPlatformPushForce;

	// Token: 0x040002EE RID: 750
	public Fix beamBlackHolePushForce;

	// Token: 0x040002EF RID: 751
	public Fix beamRigidBodyPushFOrce;

	// Token: 0x040002F0 RID: 752
	public Fix crossBeamOffset;

	// Token: 0x040002F1 RID: 753
	public LayerMask beamHitMask;

	// Token: 0x040002F2 RID: 754
	private List<DetPhysics.DatedMonoUpdatable> duplicatedObjects = new List<DetPhysics.DatedMonoUpdatable>(2048);

	// Token: 0x040002F3 RID: 755
	public ParticleSystem duplicatorParticlePrefab;

	// Token: 0x040002F4 RID: 756
	private static int framesBeforeDuplicatesStartShaking = 60;

	// Token: 0x040002F5 RID: 757
	private RaycastComparer comparer = new RaycastComparer();

	// Token: 0x040002F6 RID: 758
	private List<CollisionInformation> ToMakeCallBacks = new List<CollisionInformation>(1024);

	// Token: 0x040002F7 RID: 759
	[NonSerialized]
	public int bbCount;

	// Token: 0x040002F8 RID: 760
	private CollisionManifold[] collisions = new CollisionManifold[4096];

	// Token: 0x040002F9 RID: 761
	private int collisionCount;

	// Token: 0x02000184 RID: 388
	public enum BeamRole
	{
		// Token: 0x04000FB7 RID: 4023
		Single,
		// Token: 0x04000FB8 RID: 4024
		MaybeChild,
		// Token: 0x04000FB9 RID: 4025
		Child,
		// Token: 0x04000FBA RID: 4026
		Parent,
		// Token: 0x04000FBB RID: 4027
		ParentAndChild,
		// Token: 0x04000FBC RID: 4028
		ChildWithEffect,
		// Token: 0x04000FBD RID: 4029
		reflected
	}

	// Token: 0x02000185 RID: 389
	public struct BeamBody
	{
		// Token: 0x04000FBE RID: 4030
		public int id;

		// Token: 0x04000FBF RID: 4031
		public int ownerId;

		// Token: 0x04000FC0 RID: 4032
		public Vec2 position;

		// Token: 0x04000FC1 RID: 4033
		public Vec2 direction;

		// Token: 0x04000FC2 RID: 4034
		public Fix timePassed;

		// Token: 0x04000FC3 RID: 4035
		public Fix scale;

		// Token: 0x04000FC4 RID: 4036
		public Fix distance;

		// Token: 0x04000FC5 RID: 4037
		public DetPhysics.BeamColors colors;

		// Token: 0x04000FC6 RID: 4038
		public StickyRoundedRectangle ground;
	}

	// Token: 0x02000186 RID: 390
	[Serializable]
	public struct BeamColors
	{
		// Token: 0x06000D1A RID: 3354 RVA: 0x00078850 File Offset: 0x00076A50
		public DetPhysics.BeamColors Mix(DetPhysics.BeamColors colors)
		{
			Color color = new Color(Mathf.Min(this.white.r, colors.white.r), Mathf.Min(this.white.g, colors.white.g), Mathf.Min(this.white.b, colors.white.b), Mathf.Max(this.white.a, colors.white.a));
			return new DetPhysics.BeamColors
			{
				orange = this.Mix(this.orange, colors.orange),
				red = this.Mix(this.red, colors.red),
				yellow = this.Mix(this.yellow, colors.yellow),
				white = color
			};
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x0007892C File Offset: 0x00076B2C
		private Color Mix(Color c1, Color c2)
		{
			float num;
			float a;
			float a2;
			Color.RGBToHSV(c1, out num, out a, out a2);
			float num2;
			float b;
			float b2;
			Color.RGBToHSV(c2, out num2, out b, out b2);
			float h = (num + num2) / 2f;
			float s = Mathf.Max(a, b);
			float v = Mathf.Max(a2, b2) + 0.1f;
			return Color.HSVToRGB(h, s, v);
		}

		// Token: 0x04000FC7 RID: 4039
		public Color white;

		// Token: 0x04000FC8 RID: 4040
		public Color yellow;

		// Token: 0x04000FC9 RID: 4041
		public Color orange;

		// Token: 0x04000FCA RID: 4042
		public Color red;
	}

	// Token: 0x02000187 RID: 391
	public struct LineIntersection
	{
		// Token: 0x04000FCB RID: 4043
		public short indA;

		// Token: 0x04000FCC RID: 4044
		public short indB;

		// Token: 0x04000FCD RID: 4045
		public Fix distAlongA;

		// Token: 0x04000FCE RID: 4046
		public Fix distAlongB;
	}

	// Token: 0x02000188 RID: 392
	public struct BeamCrossing
	{
		// Token: 0x04000FCF RID: 4047
		public short indA;

		// Token: 0x04000FD0 RID: 4048
		public short indB;

		// Token: 0x04000FD1 RID: 4049
		public int ageTicks;
	}

	// Token: 0x02000189 RID: 393
	public struct BeamCrossingRecord
	{
		// Token: 0x04000FD2 RID: 4050
		public int idA;

		// Token: 0x04000FD3 RID: 4051
		public int idB;

		// Token: 0x04000FD4 RID: 4052
		public int ageTicks;

		// Token: 0x04000FD5 RID: 4053
		public Fix currentScale;
	}

	// Token: 0x0200018A RID: 394
	public struct DatedMonoUpdatable
	{
		// Token: 0x04000FD6 RID: 4054
		public int lifespanFrames;

		// Token: 0x04000FD7 RID: 4055
		public FixTransform obj;

		// Token: 0x04000FD8 RID: 4056
		public Vec2 offsetLastFrame;

		// Token: 0x04000FD9 RID: 4057
		public int HierarchyNumberIfPermanent;
	}
}
