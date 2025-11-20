using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000074 RID: 116
public class QuantumTunnel : MonoUpdatable
{
	// Token: 0x0600046F RID: 1135 RVA: 0x00033A52 File Offset: 0x00031C52
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x06000470 RID: 1136 RVA: 0x00033A72 File Offset: 0x00031C72
	public void DelayedInit(GameObject victim, Fix lifeSpan, Fix delay, Material onDissapearResizableWallMaterail = null)
	{
		this.delay = delay;
		this.DelayTimePassed = Fix.Zero;
		this.IsInitialized = false;
		this.Victim = victim;
		this.delayedParameter2 = lifeSpan;
		this.delayedParameter3 = onDissapearResizableWallMaterail;
	}

	// Token: 0x06000471 RID: 1137 RVA: 0x00033AA4 File Offset: 0x00031CA4
	public void Init(GameObject victim, Fix lifeSpan, Material onDisappearResizableWallMaterial = null, bool isPlayer = false)
	{
		this.isPlayer = isPlayer;
		this.victimBoplBody = victim.GetComponent<BoplBody>();
		this.victimPlayerBody = victim.GetComponent<PlayerBody>();
		this.victimFixTrans = victim.GetComponent<FixTransform>();
		if (this.victimFixTrans.IsDestroyed)
		{
			Updater.DestroyFix(this);
			return;
		}
		if (this.victimBoplBody != null)
		{
			this.victimRotation = this.victimBoplBody.rotation;
			if (isPlayer)
			{
				BounceBall component = this.victimBoplBody.GetComponent<BounceBall>();
				if (component != null)
				{
					component.AttachRope(null, component.topAttachment);
				}
			}
		}
		else if (this.victimPlayerBody != null)
		{
			this.victimRotation = this.victimPlayerBody.rotation;
			if (this.victimPlayerBody.ropeBody != null && this.victimPlayerBody.ropeBody.enabled)
			{
				this.victimPlayerBody.AttachRope(null, this.victimPlayerBody.topAttachment);
			}
			MagnetGun component2 = this.victimPlayerBody.GetComponent<MagnetGun>();
			if (component2 != null && !component2.IsDestroyed)
			{
				component2.OnItemWasStolen();
			}
		}
		victim.GetComponent<IPlayerIdHolder>();
		this.LifeSpan = lifeSpan;
		this.Victim = victim;
		this.IsInitialized = true;
		this.age = Fix.Zero;
		this.hasPlayedTeleport2 = false;
		SpriteRenderer componentInChildren = victim.GetComponentInChildren<SpriteRenderer>();
		if (componentInChildren != null)
		{
			this.spriteRen.sprite = componentInChildren.sprite;
			this.spriteRen.sortingLayerID = componentInChildren.sortingLayerID;
			this.spriteRen.sortingOrder = componentInChildren.sortingOrder;
			this.spriteRen.flipX = componentInChildren.flipX;
			this.spriteRen.flipY = componentInChildren.flipY;
			this.originalAlpha = componentInChildren.color.a;
			this.spriteRen.material.SetVector("_UVCenter", new Vector4(0.5f, 0.5f, 1f, 1f));
		}
		if (onDisappearResizableWallMaterial != null)
		{
			this.spriteRen.material = onDisappearResizableWallMaterial;
			DPhysicsRoundedRect component3 = victim.GetComponent<DPhysicsRoundedRect>();
			if (component3 != null)
			{
				Vec2 vec = component3.CalcExtents();
				this.spriteRen.material.SetFloat("_Scale", victim.transform.localScale.x);
				this.spriteRen.material.SetFloat("_BevelRadius", (float)component3.radius);
				this.spriteRen.material.SetFloat("_RWidth", (float)vec.x);
				this.spriteRen.material.SetFloat("_RHeight", (float)vec.y);
			}
		}
		base.transform.localScale = victim.transform.localScale;
		this.victimFixTrans.rotation = this.victimFixTrans.rotation;
		this.fixTrans.SyncTransform();
		this.originalScale = victim.transform.lossyScale;
		victim.SetActive(false);
		AudioManager.Get().Play("teleport");
	}

	// Token: 0x06000472 RID: 1138 RVA: 0x00033DA0 File Offset: 0x00031FA0
	public override void Init()
	{
	}

	// Token: 0x06000473 RID: 1139 RVA: 0x00033DA4 File Offset: 0x00031FA4
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (this.Victim == null)
		{
			Updater.DestroyFix(base.gameObject);
			return;
		}
		if (!this.IsInitialized && this.delay > 0L)
		{
			this.DelayTimePassed += SimDeltaTime * GameTime.PlayerTimeScale;
			if (this.DelayTimePassed > this.delay)
			{
				this.Init(this.Victim, this.delayedParameter2, this.delayedParameter3, false);
			}
		}
		if (this.IsInitialized)
		{
			if (this.age > this.LifeSpan)
			{
				this.Victim.SetActive(true);
				Updater.DestroyFix(base.gameObject);
			}
			this.age += GameTime.PlayerTimeScale * SimDeltaTime;
			this.fixTrans.position = this.victimFixTrans.position;
			this.fixTrans.rotation = this.victimFixTrans.rotation;
			float time = this.ScaleAnim.keys[this.ScaleAnim.keys.Length - 1].time;
			if (this.age < this.LifeSpan - (Fix)time)
			{
				float num = this.ScaleAnim.Evaluate((float)this.age);
				base.transform.localScale = new Vector3(num * this.originalScale.x, num * this.originalScale.y, this.originalScale.z);
				this.spriteRen.color = new Color(this.spriteRen.color.r, this.spriteRen.color.g, this.spriteRen.color.b, this.originalAlpha * this.OpacityAnim.Evaluate((float)this.age));
				return;
			}
			if (this.isPlayer)
			{
				Vec2 position = this.victimFixTrans.position;
				this.determinePlayerReleasePosition();
				Vec2 position2 = this.victimFixTrans.position;
				this.spawnPlayerMoveEffect(position, position2);
				this.isPlayer = false;
			}
			if (!this.hasPlayedTeleport2)
			{
				AudioManager.Get().Play("teleport2");
				this.hasPlayedTeleport2 = true;
			}
			float time2 = Mathf.Clamp01((float)this.LifeSpan - (float)this.age);
			float num2 = this.ScaleAnim.Evaluate(time2);
			base.transform.localScale = new Vector3(num2 * this.originalScale.x, num2 * this.originalScale.y, this.originalScale.z);
			this.spriteRen.color = new Color(this.spriteRen.color.r, this.spriteRen.color.g, this.spriteRen.color.b, this.originalAlpha * this.OpacityAnim.Evaluate(time2));
		}
	}

	// Token: 0x06000474 RID: 1140 RVA: 0x000340A4 File Offset: 0x000322A4
	private void spawnPlayerMoveEffect(Vec2 from, Vec2 to)
	{
		float num = 5f;
		Vector3 vector = (Vector3)to - (Vector3)from;
		if (vector.sqrMagnitude > num)
		{
			ParticleSystem particleSystem = UnityEngine.Object.Instantiate<ParticleSystem>(this.onPlayerHitParticlePrefab, (Vector3)from, Quaternion.identity);
			ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = particleSystem.velocityOverLifetime;
			velocityOverLifetime.orbitalOffsetX = new ParticleSystem.MinMaxCurve
			{
				constantMin = vector.x,
				constantMax = vector.x,
				mode = ParticleSystemCurveMode.TwoConstants
			};
			velocityOverLifetime.orbitalOffsetY = new ParticleSystem.MinMaxCurve
			{
				constantMin = vector.y - 0.5f,
				constantMax = vector.y + 0.5f,
				mode = ParticleSystemCurveMode.TwoConstants
			};
			float num2 = 0.25f;
			float num3 = vector.magnitude / num2;
			if (num3 > 100f)
			{
				velocityOverLifetime.radial = -num3;
				return;
			}
			num3 = -100f;
			velocityOverLifetime.radial = num3;
			num2 = -Mathf.Abs(vector.magnitude) / num3;
			particleSystem.main.startLifetime = num2;
		}
	}

	// Token: 0x06000475 RID: 1141 RVA: 0x000341D0 File Offset: 0x000323D0
	private void determinePlayerReleasePosition()
	{
		PlayerPhysics component = this.victimFixTrans.GetComponent<PlayerPhysics>();
		PhysicsBodyList<RoundedRect> roundedRects = DetPhysics.Get().roundedRects;
		DetPhysics detPhysics = DetPhysics.Get();
		if (!(component != null) || !component.IsGrounded())
		{
			Vec2 vec = Vec2.zero;
			for (int i = 0; i < roundedRects.Length; i++)
			{
				vec += roundedRects.colliders[i].Pos();
			}
			vec /= (Fix)((long)roundedRects.Length);
			Tools.Debug_DrawPos(vec, Color.red, 10f);
			Fix a = vec.y - (Fix)4L;
			Fix fix = SceneBounds.BlastZone_XMin;
			Fix fix2 = SceneBounds.BlastZone_XMax;
			int num = 0;
			for (int j = 0; j < detPhysics.roundedRects.Length; j++)
			{
				if (DetPhysics.IsActive(detPhysics.roundedRects.physicsParents[j]))
				{
					Vec2 vec2 = detPhysics.roundedRects.colliders[j].Pos();
					if (Fix.Abs(vec2.x - this.victimFixTrans.position.x) > SceneBounds.BlastZone_YMax)
					{
						Tools.Debug_DrawPos(vec2, Color.red, 10f);
					}
					else
					{
						num++;
						AABB aabb = PhysTools.ComputeBoundingBox(detPhysics.roundedRects.colliders[j], j);
						Tools.Debug_DrawAABB(aabb, Color.green, 10f);
						fix = Fix.Max(fix, aabb.max.x);
						fix2 = Fix.Min(fix2, aabb.min.x);
					}
				}
			}
			if (num == 0 || fix < fix2)
			{
				fix = this.victimFixTrans.position.x + (Fix)30L;
				fix2 = this.victimFixTrans.position.x - (Fix)30L;
			}
			Vec2 vec3 = new Vec2(fix2, Fix.Max(a, SceneBounds.WaterHeight + Fix.One));
			Vec2 vec4 = new Vec2(fix, SceneBounds.Camera_YMax - (Fix)1.7);
			Tools.Debug_DrawAABB(new AABB
			{
				min = vec3,
				max = vec4
			}, Color.red, 10f);
			Vec2 position = this.victimFixTrans.position;
			if (vec3.x > vec4.x)
			{
				vec3.x = vec4.x;
			}
			if (vec3.y > vec4.y)
			{
				vec3.y = vec4.y;
			}
			for (int k = 0; k < 20; k++)
			{
				Fix x = Updater.RandomFix(vec3.x, vec4.x);
				Fix y = Updater.RandomFix(vec3.y, vec4.y);
				position = new Vec2(x, y);
				if (!detPhysics.PointCheckAllRoundedRects(position))
				{
					break;
				}
			}
			this.victimFixTrans.position = position;
			PlayerBody component2 = this.victimFixTrans.GetComponent<PlayerBody>();
			if (component2 != null)
			{
				component2.selfImposedVelocity = Vec2.zero;
			}
			return;
		}
		Vec2 position2 = this.victimFixTrans.position;
		List<int> list = new List<int>(detPhysics.roundedRects.Length);
		Fix y2 = SceneBounds.WaterHeight + (Fix)0.5;
		Vec2 p = new Vec2(Fix.Zero, (Fix)1000L);
		for (int l = 0; l < detPhysics.roundedRects.Length; l++)
		{
			if (DetPhysics.IsActive(detPhysics.roundedRects.physicsParents[l]) && SceneBounds.IsInSceneBounds(detPhysics.roundedRects.colliders[l].Pos()) && detPhysics.roundedRects.colliders[l].GetClosestPoint(p).y > y2)
			{
				Vec2 vec5 = detPhysics.roundedRects.colliders[l].Pos();
				if (Fix.Abs(vec5.x - this.victimFixTrans.position.x) > SceneBounds.BlastZone_YMax)
				{
					Tools.Debug_DrawLine(vec5, new Vec2((Fix)0L, (Fix)1000L), Color.red, 10f);
				}
				else
				{
					list.Add(l);
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		int index = Updater.RandomInt(0, list.Count);
		int num2 = list[index];
		PhysicsParent physicsParent = detPhysics.roundedRects.physicsParents[num2];
		StickyRoundedRectangle component3 = physicsParent.fixTrans.GetComponent<StickyRoundedRectangle>();
		if (component3 == null)
		{
			return;
		}
		for (int m = 0; m < 20; m++)
		{
			Fix localPlayerPos = Updater.RandomFix(Fix.Zero, Fix.One);
			Vec2 vec6 = component3.PositionFromLocalPlayerPos(localPlayerPos, Fix.Zero);
			Vec2 vec7 = vec6 + component3.currentNormal(vec6) * component.radius;
			bool flag = false;
			for (int n = 0; n < detPhysics.roundedRects.Length; n++)
			{
				Tools.Debug_DrawPos(vec6, Color.blue, 2f);
				Tools.Debug_DrawLine(vec6, vec7, Color.black, 2f);
				if (detPhysics.roundedRects.physicsParents[n].hierarchyNumber != physicsParent.hierarchyNumber && detPhysics.roundedRects.colliders[n].OverlapPoint(vec7))
				{
					flag = true;
					break;
				}
			}
			if (vec6.y > y2 && SceneBounds.IsInSceneBounds(vec6) && !flag)
			{
				component.AttachToGround(component3, vec6);
				this.victimFixTrans.position = component.GetPlayerBody().position;
				return;
			}
		}
		this.victimFixTrans.position = detPhysics.roundedRects.colliders[num2].GetClosestPoint(p);
		component.AttachToGround(component3, this.victimFixTrans.position);
	}

	// Token: 0x06000476 RID: 1142 RVA: 0x000347FC File Offset: 0x000329FC
	private void determinePlayerReleasePosition_old()
	{
		PlayerPhysics component = this.victimFixTrans.GetComponent<PlayerPhysics>();
		Vec2 vec = this.victimFixTrans.position + Updater.RandomInsideUnitCircle() * (Fix)6L;
		if (component != null)
		{
			component.UnGround(true, true);
		}
		RaycastInformation raycastInformation = DetPhysics.Get().PointCheckAllRoundedRects(vec);
		if (raycastInformation)
		{
			StickyRoundedRectangle component2 = raycastInformation.pp.fixTrans.GetComponent<StickyRoundedRectangle>();
			if (component2 != null)
			{
				vec = component2.GetClosestPoint(vec);
			}
		}
		this.victimFixTrans.position = vec;
	}

	// Token: 0x04000549 RID: 1353
	[HideInInspector]
	public GameObject Victim;

	// Token: 0x0400054A RID: 1354
	private Fix LifeSpan;

	// Token: 0x0400054B RID: 1355
	private bool IsInitialized;

	// Token: 0x0400054C RID: 1356
	private Fix age;

	// Token: 0x0400054D RID: 1357
	private Sprite sprite;

	// Token: 0x0400054E RID: 1358
	private SpriteRenderer spriteRen;

	// Token: 0x0400054F RID: 1359
	private FixTransform fixTrans;

	// Token: 0x04000550 RID: 1360
	public AnimationCurve ScaleAnim;

	// Token: 0x04000551 RID: 1361
	public AnimationCurve OpacityAnim;

	// Token: 0x04000552 RID: 1362
	private float originalAlpha = 1f;

	// Token: 0x04000553 RID: 1363
	private Vector3 originalScale;

	// Token: 0x04000554 RID: 1364
	private Fix victimRotation;

	// Token: 0x04000555 RID: 1365
	private BoplBody victimBoplBody;

	// Token: 0x04000556 RID: 1366
	private PlayerBody victimPlayerBody;

	// Token: 0x04000557 RID: 1367
	private FixTransform victimFixTrans;

	// Token: 0x04000558 RID: 1368
	private Fix delay = -Fix.One;

	// Token: 0x04000559 RID: 1369
	private Fix DelayTimePassed = Fix.Zero;

	// Token: 0x0400055A RID: 1370
	private Fix delayedParameter2;

	// Token: 0x0400055B RID: 1371
	private Material delayedParameter3;

	// Token: 0x0400055C RID: 1372
	private bool isPlayer;

	// Token: 0x0400055D RID: 1373
	private bool hasPlayedTeleport2;

	// Token: 0x0400055E RID: 1374
	public ParticleSystem onPlayerHitParticlePrefab;
}
