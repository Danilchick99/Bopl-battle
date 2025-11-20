using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000E2 RID: 226
public class Shockwave : MonoUpdatable, IPlayerIdHolder
{
	// Token: 0x06000840 RID: 2112 RVA: 0x00053F2B File Offset: 0x0005212B
	public void SetScale(Fix scale)
	{
		this.scale = scale;
	}

	// Token: 0x06000841 RID: 2113 RVA: 0x00053F34 File Offset: 0x00052134
	public void AddObjectToIgnore(int objectId)
	{
		this.extraObjectsToIgnore.Add(objectId);
	}

	// Token: 0x06000842 RID: 2114 RVA: 0x00053F43 File Offset: 0x00052143
	public override void Init()
	{
		this.timeAlive = Fix.Zero;
		this.ActivateShockWave(Fix.Zero);
	}

	// Token: 0x06000843 RID: 2115 RVA: 0x00053F5B File Offset: 0x0005215B
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.gameObjectIdsHit = new HashSet<int>();
		this.extraObjectsToIgnore = new HashSet<int>();
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x06000844 RID: 2116 RVA: 0x00053F85 File Offset: 0x00052185
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (this.CallEveryFrame)
		{
			this.UpdateHitObjects(simDeltaTime);
		}
		if (this.killAfterOnFrame)
		{
			Updater.DestroyFix(base.gameObject);
		}
	}

	// Token: 0x06000845 RID: 2117 RVA: 0x00053FAC File Offset: 0x000521AC
	public void ActivateShockWave(Fix simDeltaTime)
	{
		this.gameObjectIdsHit.Clear();
		this.hitCount = DetPhysics.Get().CircleCastAll(this.fixTrans.position, this.radius * this.scale, this.collisionMask, ref this.hits);
		for (int i = 0; i < this.hitCount; i++)
		{
			int instanceId = this.hits[i].instanceId;
			if (!this.gameObjectIdsHit.Contains(instanceId) && !(this.hits[i].fixTrans == null) && !this.hits[i].fixTrans.IsDestroyed && this.hits[i].monobehaviourCollider != null)
			{
				if (this.hits[i].fixTrans.gameObject.layer == LayerMask.NameToLayer("Player"))
				{
					Ability component = this.hits[i].fixTrans.gameObject.GetComponent<Ability>();
					if (!(component != null) || component.isPushable)
					{
						PlayerPhysics component2 = this.hits[i].fixTrans.GetComponent<PlayerPhysics>();
						if (component2 == null)
						{
							PlayerBody component3 = this.hits[i].fixTrans.GetComponent<PlayerBody>();
							Fix y = Fix.One;
							if (!this.CallEveryFrame)
							{
								y = (Fix)7L;
							}
							Fix x = (this.scale + Fix.One) / (Fix)2L;
							Vec2 v = this.hits[i].fixTrans.position - this.fixTrans.position;
							Fix x2 = Fix.Max(Vec2.SqrMagnitude(v) / (Fix)10L, (Fix)3L);
							Fix s = x * this.defaultForce / (x2 * y);
							if (component3 != null)
							{
								component3.AddForce(v * s);
							}
							else
							{
								BoplBody component4 = this.hits[i].fixTrans.GetComponent<BoplBody>();
								if (component4 != null)
								{
									component4.AddForce(v * s * (Fix)9000L, ForceMode2D.Force);
								}
							}
						}
						else
						{
							Fix y2 = Fix.One;
							if (!this.CallEveryFrame)
							{
								y2 = (Fix)7L;
							}
							Fix x3 = (this.scale + Fix.One) / (Fix)2L;
							Vec2 v2 = this.hits[i].fixTrans.position - this.fixTrans.position;
							Fix x4 = Fix.Max(Vec2.SqrMagnitude(v2) / (Fix)10L, (Fix)3L);
							Fix s2 = x3 * this.defaultForce / (x4 * y2);
							if (component2.IsGrounded())
							{
								component2.AddForce(this.groundedPlayerForceMultiplier * v2 * s2);
							}
							else
							{
								component2.AddForce(v2 * s2);
							}
						}
					}
				}
				else if (this.hits[i].fixTrans.gameObject.layer == LayerMask.NameToLayer("LethalTerrain"))
				{
					if (this.hits[i].fixTrans.GetComponent<IPlatformAttachable>() == null)
					{
						Fix y3 = Fix.One;
						if (!this.CallEveryFrame)
						{
							y3 = (Fix)7L;
						}
						Fix x5 = (this.scale + Fix.One) / (Fix)2L;
						Vec2 v3 = this.hits[i].fixTrans.position - this.fixTrans.position;
						Fix x6 = Fix.Max(Vec2.SqrMagnitude(v3) / (Fix)10L, (Fix)3L);
						Fix s3 = x5 * this.defaultForce / (x6 * y3);
						BoplBody component5 = this.hits[i].fixTrans.GetComponent<BoplBody>();
						if (component5 != null)
						{
							component5.AddForce(v3 * s3 * (Fix)9000L, ForceMode2D.Force);
						}
					}
				}
				else
				{
					this.gameObjectIdsHit.Add(instanceId);
					if (this.isGustAbility && !AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.GustAGrenadeIntoAPlayer) && this.hits[i].fixTrans.gameObject.layer == LayerMask.NameToLayer("item"))
					{
						GrenadeExplode component6 = this.hits[i].fixTrans.GetComponent<GrenadeExplode>();
						if (component6 != null && !component6.IsDestroyed)
						{
							component6.hasBeenGustedBy = this.ownerId;
						}
					}
				}
			}
		}
		this.UpdateHitObjects(simDeltaTime);
	}

	// Token: 0x06000846 RID: 2118 RVA: 0x0005448C File Offset: 0x0005268C
	private void UpdateHitObjects(Fix simDeltaTime)
	{
		Fix s = this.forceCurve01.Evaluate(this.timeAlive);
		this.timeAlive += simDeltaTime;
		if (this.timeAlive > this.forceCurve01.Duration())
		{
			Updater.DestroyFix(base.gameObject);
			return;
		}
		for (int i = 0; i < this.hitCount; i++)
		{
			if (!(this.hits[i].fixTrans == null) && !this.hits[i].fixTrans.IsDestroyed && this.hits[i].monobehaviourCollider != null && this.gameObjectIdsHit.Contains(this.hits[i].instanceId) && !this.extraObjectsToIgnore.Contains(this.hits[i].instanceId))
			{
				StickyRoundedRectangle component = this.hits[i].fixTrans.GetComponent<StickyRoundedRectangle>();
				Vec2 vec;
				Vec2 v;
				Fix fix;
				if (component != null)
				{
					vec = component.GetClosestPoint(this.fixTrans.position);
					v = -component.currentNormal(vec);
					Fix y = Fix.Max(Vec2.SqrMagnitude(this.fixTrans.position - vec) / (Fix)10L, (Fix)1.5);
					if (component.CompareTag("boulder"))
					{
						fix = this.defaultForce / y;
					}
					else
					{
						fix = this.platformForce / y;
					}
				}
				else
				{
					vec = this.hits[i].fixTrans.position;
					v = vec - this.fixTrans.position;
					Fix y = Fix.Max(Vec2.SqrMagnitude(v) / (Fix)10L, (Fix)1.5);
					fix = this.defaultForce / y;
				}
				fix *= this.scale;
				Debug.DrawRay((Vector3)vec, Vector3.left, Color.red);
				Debug.DrawRay((Vector3)vec, Vector3.up, Color.red);
				Debug.DrawRay((Vector3)vec, Vector3.right, Color.red);
				Debug.DrawRay((Vector3)vec, Vector3.down, Color.red);
				if (this.hits[i].fixTrans.gameObject.layer == LayerMask.NameToLayer("RigidBodyAffector"))
				{
					BlackHole component2 = this.hits[i].fixTrans.GetComponent<BlackHole>();
					if (component2 != null)
					{
						component2.AddForce(Vec2.NormalizedSafe(v) * fix * s);
					}
				}
				else
				{
					this.hits[i].monobehaviourCollider.AddForceAtPosition(Vec2.NormalizedSafe(v) * fix * s, vec, ForceMode2D.Impulse);
				}
			}
		}
	}

	// Token: 0x06000847 RID: 2119 RVA: 0x00054780 File Offset: 0x00052980
	private void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(base.transform.position, (float)(this.radius * this.scale));
	}

	// Token: 0x06000848 RID: 2120 RVA: 0x000547A9 File Offset: 0x000529A9
	public void SetPlayerId(int id)
	{
		this.ownerId = id;
	}

	// Token: 0x06000849 RID: 2121 RVA: 0x000547B2 File Offset: 0x000529B2
	public int GetPlayerId()
	{
		return this.ownerId;
	}

	// Token: 0x0600084A RID: 2122 RVA: 0x000547BA File Offset: 0x000529BA
	public Material GetPlayerMaterial()
	{
		return null;
	}

	// Token: 0x04000A6E RID: 2670
	public Fix platformForce;

	// Token: 0x04000A6F RID: 2671
	public Fix defaultForce;

	// Token: 0x04000A70 RID: 2672
	public Fix groundedPlayerForceMultiplier = Fix.One;

	// Token: 0x04000A71 RID: 2673
	public Fix radius = (Fix)5f;

	// Token: 0x04000A72 RID: 2674
	public LayerMask collisionMask;

	// Token: 0x04000A73 RID: 2675
	public bool ActivateOnStart;

	// Token: 0x04000A74 RID: 2676
	public bool CallEveryFrame;

	// Token: 0x04000A75 RID: 2677
	private FixTransform fixTrans;

	// Token: 0x04000A76 RID: 2678
	public AnimationCurveFixed forceCurve01;

	// Token: 0x04000A77 RID: 2679
	private Fix scale = Fix.One;

	// Token: 0x04000A78 RID: 2680
	private Fix timeAlive = Fix.Zero;

	// Token: 0x04000A79 RID: 2681
	private HashSet<int> gameObjectIdsHit;

	// Token: 0x04000A7A RID: 2682
	private HashSet<int> extraObjectsToIgnore;

	// Token: 0x04000A7B RID: 2683
	private PhysicsParent[] hits = new PhysicsParent[50];

	// Token: 0x04000A7C RID: 2684
	private int hitCount;

	// Token: 0x04000A7D RID: 2685
	public bool killAfterOnFrame;

	// Token: 0x04000A7E RID: 2686
	public bool isGustAbility;

	// Token: 0x04000A7F RID: 2687
	private int ownerId;
}
