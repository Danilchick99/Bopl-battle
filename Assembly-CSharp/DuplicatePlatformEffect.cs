using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000010 RID: 16
public class DuplicatePlatformEffect : MonoUpdatable
{
	// Token: 0x06000066 RID: 102 RVA: 0x0000639B File Offset: 0x0000459B
	public override void Init()
	{
	}

	// Token: 0x06000067 RID: 103 RVA: 0x0000639D File Offset: 0x0000459D
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.fixTrans = base.GetComponent<FixTransform>();
		this.flashSpriteRen = base.GetComponent<SpriteRenderer>();
	}

	// Token: 0x06000068 RID: 104 RVA: 0x000063C0 File Offset: 0x000045C0
	private void ScaleEffect(Fix newScale)
	{
		Fix scale = this.srr.rr.Scale;
		DPhysicsRoundedRect dphysicsRoundedRect = this.srr.DPhysicsShape();
		dphysicsRoundedRect.Scale = newScale;
		this.srrScaleOnInitialize = newScale;
		this.platformShaderEffect.transform.localScale = this.srr.transform.localScale;
		this.effectOrigScale = this.srr.transform.localScale;
		this.originalExtents = this.srr.rr.CalcExtents();
		this.originalRadius = this.srr.rr.radius;
		this.newPlatformPos = ShootDuplicator.PlatformSpawnPos(this.cloneDir, this.origRight, this.origUp, this.origStartPos, this.srr);
		this.fixTrans.position = this.origStartPos;
		this.platformShaderEffect.transform.position = (Vector3)this.origStartPos;
		Vector2 v = (Vector2)(this.newPlatformPos - this.fixTrans.position) * this.platformShaderEffect.sprite.pixelsPerUnit;
		Tools.Debug_DrawPos_fu((Vec2)v, Color.yellow);
		v = Quaternion.Inverse(this.origRotation) * v;
		v.x /= (float)this.platformShaderEffect.sprite.texture.width;
		v.y /= (float)this.platformShaderEffect.sprite.texture.height;
		Vector2 normalized = v.normalized;
		float value = v.magnitude / (float)this.srr.DPhysicsShape().Scale;
		this.platformShaderEffect.transform.localScale = this.srr.transform.localScale;
		this.effectOrigScale = this.srr.transform.localScale;
		DPhysicsRoundedRect dphysicsRoundedRect2 = this.srr.DPhysicsShape();
		float x = (float)(dphysicsRoundedRect2.CalcExtents().x + dphysicsRoundedRect2.radius) * this.flashScale;
		float y = (float)(dphysicsRoundedRect2.CalcExtents().y + dphysicsRoundedRect2.radius) * this.flashScale;
		base.transform.localScale = new Vector3(x, y, 1f);
		if (this.resizable)
		{
			this.platformShaderEffect.transform.localScale = this.srr.transform.localScale;
			this.platformShaderEffect.material.SetFloat("_Scale", this.srr.transform.localScale.x);
			this.platformShaderEffect.material.SetFloat("_BevelRadius", (float)this.srr.rr.radius * 2f);
			this.platformShaderEffect.material.SetFloat("_RHeight", (float)this.originalExtents.y * 2f);
			this.platformShaderEffect.material.SetFloat("_RWidth", (float)this.originalExtents.x * 2f);
			this.platformShaderEffect.color = this.srr.GetSpriteRenderer().color;
			this.effectOrigScale = this.srr.transform.localScale;
			DPhysicsRoundedRect dphysicsRoundedRect3 = this.srr.DPhysicsShape();
			float x2 = (float)(dphysicsRoundedRect3.CalcExtents().x + dphysicsRoundedRect3.radius) * this.flashScale;
			float y2 = (float)(dphysicsRoundedRect3.CalcExtents().y + dphysicsRoundedRect3.radius) * this.flashScale;
			base.transform.localScale = new Vector3(x2, y2, 1f);
			this.fixTrans.rotation = dphysicsRoundedRect3.rotation;
		}
		this.platformShaderEffect.material.SetVector("_Direction", new Vector4(normalized.x, normalized.y, 0f, 0f));
		this.platformShaderEffect.material.SetFloat("_UVOffset", value);
		dphysicsRoundedRect.Scale = scale;
	}

	// Token: 0x06000069 RID: 105 RVA: 0x00006800 File Offset: 0x00004A00
	public void Initialize(StickyRoundedRectangle srr, Vec2 cloneDir, Fix duration, int hierarchyNumberOfGunTransform)
	{
		this.resizable = srr.CompareTag("ResizablePlatform");
		this.isBoulder = srr.CompareTag("boulder");
		this.cloneDir = cloneDir;
		this.origUp = srr.rr.up;
		this.origRight = srr.rr.right;
		this.origStartPos = srr.rr.position;
		this.origRotation = srr.transform.rotation;
		Vec2 vec = ShootDuplicator.PlatformSpawnPos(cloneDir, this.origRight, this.origUp, this.origStartPos, srr);
		this.hasSpawnedPlatformEffect = false;
		this.srrStillAlive = true;
		this.srr = srr;
		srr.currentDuplicatePlatformEffect = this;
		this.hierarchyNumberOfGunTransform = hierarchyNumberOfGunTransform;
		DPhysicsRoundedRect dphysicsRoundedRect = srr.DPhysicsShape();
		this.fixTrans.position = dphysicsRoundedRect.position;
		this.srrScaleOnInitialize = Fix.One;
		this.srrRotationOnInitialize = dphysicsRoundedRect.rotation;
		this.effectScale = dphysicsRoundedRect.Scale;
		this.duration = duration;
		this.hasBeenInitialized = true;
		this.newPlatformPos = vec;
		this.originalExtents = srr.rr.CalcExtents();
		this.originalRadius = srr.rr.radius;
		if (this.resizable)
		{
			this.platformShaderEffect = UnityEngine.Object.Instantiate<SpriteRenderer>(this.resizablePlatformShaderEffectPrefab, (Vector3)this.fixTrans.position, srr.transform.rotation);
			this.platformShaderEffect.transform.localScale = srr.transform.localScale;
			this.platformShaderEffect.material.SetFloat("_Scale", srr.transform.localScale.x);
			this.platformShaderEffect.material.SetFloat("_BevelRadius", (float)srr.rr.radius * 2f);
			this.platformShaderEffect.material.SetFloat("_RHeight", (float)this.originalExtents.y * 2f);
			this.platformShaderEffect.material.SetFloat("_RWidth", (float)this.originalExtents.x * 2f);
			this.platformShaderEffect.color = srr.GetSpriteRenderer().color;
			this.effectOrigScale = srr.transform.localScale;
			DPhysicsRoundedRect dphysicsRoundedRect2 = srr.DPhysicsShape();
			float x = (float)(dphysicsRoundedRect2.CalcExtents().x + dphysicsRoundedRect2.radius) * this.flashScale;
			float y = (float)(dphysicsRoundedRect2.CalcExtents().y + dphysicsRoundedRect2.radius) * this.flashScale;
			base.transform.localScale = new Vector3(x, y, 1f);
			this.fixTrans.rotation = dphysicsRoundedRect2.rotation;
			return;
		}
		this.platformShaderEffect = UnityEngine.Object.Instantiate<SpriteRenderer>(this.platformShaderEffectPrefab, (Vector3)this.fixTrans.position, srr.transform.rotation);
		this.platformShaderEffect.sprite = srr.GetSpriteRenderer().sprite;
		Vector2 v = (Vector2)(this.newPlatformPos - this.fixTrans.position) * this.platformShaderEffect.sprite.pixelsPerUnit;
		v = Quaternion.Inverse(srr.transform.rotation) * v;
		v.x /= (float)this.platformShaderEffect.sprite.texture.width;
		v.y /= (float)this.platformShaderEffect.sprite.texture.height;
		Vector2 normalized = v.normalized;
		float value = v.magnitude / (float)srr.DPhysicsShape().Scale;
		this.platformShaderEffect.transform.localScale = srr.transform.localScale;
		this.effectOrigScale = srr.transform.localScale;
		DPhysicsRoundedRect dphysicsRoundedRect3 = srr.DPhysicsShape();
		float x2 = (float)(dphysicsRoundedRect3.CalcExtents().x + dphysicsRoundedRect3.radius) * this.flashScale;
		float y2 = (float)(dphysicsRoundedRect3.CalcExtents().y + dphysicsRoundedRect3.radius) * this.flashScale;
		base.transform.localScale = new Vector3(x2, y2, 1f);
		this.fixTrans.rotation = dphysicsRoundedRect3.rotation;
		Tools.Debug_DrawPos((Vec2)normalized, Color.blue, 10f);
		this.platformShaderEffect.material.SetVector("_Direction", new Vector4(normalized.x, normalized.y, 0f, 0f));
		this.platformShaderEffect.material.SetFloat("_UVOffset", value);
	}

	// Token: 0x0600006A RID: 106 RVA: 0x00006CD0 File Offset: 0x00004ED0
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (GameTime.IsTimeStopped())
		{
			return;
		}
		if (this.hasBeenInitialized)
		{
			if (this.platformShaderEffect != null && !this.platformShaderEffect.enabled)
			{
				this.platformShaderEffect.enabled = true;
			}
			if ((this.srr == null || this.srr.IsDestroyed) && this.srrStillAlive)
			{
				this.srrStillAlive = false;
				this.srrDestroyedTimestamp = this.time;
			}
			if (this.srr != null && !this.srr.IsDestroyed)
			{
				this.effectScale = Fix.Min(this.effectScale, Fix.Lerp(this.effectScale, Fix.One, this.scaleLossSpeed));
				this.ScaleEffect(this.effectScale);
				DPhysicsRoundedRect dphysicsRoundedRect = this.srr.DPhysicsShape();
				dphysicsRoundedRect.Scale = Fix.Min(dphysicsRoundedRect.Scale, Fix.Lerp(dphysicsRoundedRect.Scale, Fix.One, this.scaleLossSpeed));
			}
			this.time += SimDeltaTime;
			float num = this.progressAnim01.Evaluate((float)this.time);
			Color color = this.flashSpriteRen.color;
			color.a = this.flashAlphaAnim.Evaluate((float)this.time);
			float num2 = 1f;
			if (!this.srrStillAlive)
			{
				num2 = 1f - (float)(this.time - this.srrDestroyedTimestamp) / (float)(this.duration - this.srrDestroyedTimestamp);
				color.a *= num2;
			}
			this.flashSpriteRen.color = color;
			if (this.platformShaderEffect != null)
			{
				Color color2 = this.platformShaderEffect.color;
				if (this.resizable)
				{
					this.platformShaderEffect.transform.position = Vector3.Lerp(this.fixTrans.transform.position, (Vector3)this.newPlatformPos, num);
				}
				else
				{
					this.platformShaderEffect.material.SetFloat("_Progress01", num);
				}
				color2.a = this.alphaAnim.Evaluate(num) * num2;
				this.platformShaderEffect.color = color2;
				if (this.time < this.duration)
				{
					this.platformShaderEffect.transform.position -= this.effectShake;
					this.effectShake = num * UnityEngine.Random.insideUnitCircle * 0.3f;
					this.platformShaderEffect.transform.position += this.effectShake;
				}
			}
			if (this.spawnInEffect != null)
			{
				this.spawnInEffect.transform.position = (Vector3)this.newPlatformPos;
			}
			if (this.srr != null && !this.srr.IsDestroyed)
			{
				RoundedRect rr = this.srr.DPhysicsShape().AsRoundedRect();
				rr.radius += Fix.One;
				int num3 = DetPhysics.Get().roundedRectCastRoundedRects(this.newPlatformPos, rr, ref DuplicatePlatformEffect.hitBuffer);
				for (int i = 0; i < num3; i++)
				{
					Vec2 v = Vec2.NormalizedSafe(DuplicatePlatformEffect.hitBuffer[i].fixTrans.position - this.srr.DPhysicsShape().position);
					BoplBody component = DuplicatePlatformEffect.hitBuffer[i].fixTrans.GetComponent<BoplBody>();
					if (component != null)
					{
						component.AddForce(v * this.platformOverlapForce / ((component.InverseMass == 0L) ? Fix.One : component.InverseMass), ForceMode2D.Force);
					}
					AnimateVelocity component2 = DuplicatePlatformEffect.hitBuffer[i].fixTrans.GetComponent<AnimateVelocity>();
					if (component2 != null)
					{
						component2.ActAsFloatingPlatformForAFrame();
					}
					Tools.Debug_DrawLine_fu(DuplicatePlatformEffect.hitBuffer[i].fixTrans.position, DuplicatePlatformEffect.hitBuffer[i].fixTrans.position + v * this.platformOverlapForce, Color.yellow);
				}
				this.DebugRR();
			}
			if (this.time > this.duration)
			{
				if (this.srr != null && !this.srr.IsDestroyed && !this.resizable)
				{
					Camera camera = null;
					RenderTexture targetTexture = null;
					if (!this.isBoulder)
					{
						camera = this.srr.transform.GetChild(0).GetComponent<PlatformSlimeTrailCamera>().GetComponent<Camera>();
						targetTexture = camera.targetTexture;
						camera.targetTexture = null;
					}
					DPhysicsRoundedRect dphysicsRoundedRect2 = this.srr.DPhysicsShape();
					dphysicsRoundedRect2.manuallyCallInit = true;
					List<Transform> list = new List<Transform>();
					Transform transform = this.srr.gameObject.transform;
					for (int j = 0; j < transform.childCount; j++)
					{
						Transform child = transform.GetChild(j);
						if (child.gameObject.layer == LayerMask.NameToLayer("LethalTerrain") || child.gameObject.layer == LayerMask.NameToLayer("NonLethalTerrain"))
						{
							list.Add(child);
						}
					}
					for (int k = 0; k < list.Count; k++)
					{
						list[k].parent = null;
					}
					DetPhysics.Get().DeleteObjectFromDuplicateListWithId(this.hierarchyNumberOfGunTransform, 20);
					GameObject gameObject = ShootDuplicator.DuplicateObject(this.newPlatformPos, this.srr.gameObject, 1800, true, this.hierarchyNumberOfGunTransform);
					for (int l = 0; l < list.Count; l++)
					{
						list[l].parent = transform;
					}
					dphysicsRoundedRect2.manuallyCallInit = false;
					if (!this.isBoulder)
					{
						camera.targetTexture = targetTexture;
					}
					if (!this.isBoulder)
					{
						Camera component3 = gameObject.transform.GetChild(0).GetComponent<PlatformSlimeTrailCamera>().GetComponent<Camera>();
						Graphics.CopyTexture(camera.targetTexture, component3.targetTexture);
					}
					StickyRoundedRectangle component4 = gameObject.GetComponent<StickyRoundedRectangle>();
					component4.GetGroundBody();
					DPhysicsRoundedRect dphysicsRoundedRect3 = component4.DPhysicsShape();
					dphysicsRoundedRect3.radius = this.originalRadius / this.srrScaleOnInitialize;
					dphysicsRoundedRect3.SetExtents(this.originalExtents / this.srrScaleOnInitialize);
					dphysicsRoundedRect3.Initialize();
					dphysicsRoundedRect3.Scale = this.srrScaleOnInitialize;
					dphysicsRoundedRect3.rotation = this.srrRotationOnInitialize;
				}
				else if (this.srr != null && !this.srr.IsDestroyed && this.resizable)
				{
					DPhysicsRoundedRect dphysicsRoundedRect4 = this.srr.DPhysicsShape();
					dphysicsRoundedRect4.manuallyCallInit = true;
					List<Transform> list2 = new List<Transform>();
					Transform transform2 = this.srr.gameObject.transform;
					for (int m = 0; m < transform2.childCount; m++)
					{
						Transform child2 = transform2.GetChild(m);
						if (child2.gameObject.layer == LayerMask.NameToLayer("LethalTerrain") || child2.gameObject.layer == LayerMask.NameToLayer("NonLethalTerrain"))
						{
							list2.Add(child2);
						}
					}
					for (int n = 0; n < list2.Count; n++)
					{
						list2[n].parent = null;
					}
					DetPhysics.Get().DeleteObjectFromDuplicateListWithId(this.hierarchyNumberOfGunTransform, 20);
					GameObject gameObject2 = ShootDuplicator.DuplicateObject(this.newPlatformPos, this.srr.gameObject, 1800, true, this.hierarchyNumberOfGunTransform);
					for (int num4 = 0; num4 < list2.Count; num4++)
					{
						list2[num4].parent = transform2;
					}
					dphysicsRoundedRect4.manuallyCallInit = false;
					StickyRoundedRectangle component5 = gameObject2.GetComponent<StickyRoundedRectangle>();
					BoplBody groundBody = component5.GetGroundBody();
					DPhysicsRoundedRect dphysicsRoundedRect5 = component5.DPhysicsShape();
					FixTransform component6 = groundBody.GetComponent<FixTransform>();
					component6.startScale = this.effectOrigScale;
					dphysicsRoundedRect5.Initialize();
					dphysicsRoundedRect5.Scale = this.srrScaleOnInitialize;
					dphysicsRoundedRect5.rotation = this.srrRotationOnInitialize;
					component6.SyncTransform();
					FollowTransform followTransform = this.spawnInEffect.gameObject.AddComponent<FollowTransform>();
					followTransform.Leader = gameObject2.transform;
					followTransform.DestroyWhenLeaderIsDestroyed = false;
					followTransform.transform.position = Vector3.zero;
					followTransform.Init();
					dphysicsRoundedRect5.GetComponent<ResizablePlatform>().ResizePlatform(this.originalExtents.y, this.originalExtents.x, this.originalRadius, false);
				}
				if (this.spawnInEffect != null)
				{
					this.spawnInEffect.transform.position = (Vector3)this.newPlatformPos;
				}
				this.SelfDestruct();
				return;
			}
			if (!this.hasSpawnedPlatformEffect && this.time > this.duration - (Fix)0.35f && this.srr != null && !this.srr.IsDestroyed)
			{
				AudioManager.Get().Play("duplicatePlatform");
				this.hasSpawnedPlatformEffect = true;
				if (this.resizable)
				{
					this.SpawnOnSpawnEffectResizable();
					return;
				}
				this.SpawnOnSpawnEffect();
			}
		}
	}

	// Token: 0x0600006B RID: 107 RVA: 0x000075EA File Offset: 0x000057EA
	public void SelfDestruct()
	{
		Updater.DestroyFix(base.gameObject);
		UnityEngine.Object.Destroy(this.platformShaderEffect.gameObject);
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00007608 File Offset: 0x00005808
	private void SpawnOnSpawnEffect()
	{
		this.spawnInEffect = UnityEngine.Object.Instantiate<ParticleSystem>(this.platformSpawnInEffectPrefab, (Vector3)this.newPlatformPos, this.srr.transform.rotation);
		this.spawnInEffect.transform.localScale = new Vector3(2.5f * this.effectOrigScale.x, 2.5f * this.effectOrigScale.y, 1f);
		ParticleSystem component = this.spawnInEffect.transform.GetChild(1).GetComponent<ParticleSystem>();
		ParticleSystem.ShapeModule shape = component.shape;
		Vector2 vector = (Vector2)(this.originalExtents + this.originalRadius * new Vec2(Fix.One, Fix.One));
		shape.scale = 2f * (new Vector3(vector.x, vector.y, 1f) / this.spawnInEffect.transform.localScale.x);
		ParticleSystem.EmissionModule emission = component.emission;
		ParticleSystem.Burst burst = emission.GetBurst(0);
		burst.count = Mathf.Sqrt(Mathf.Max(shape.scale.y, shape.scale.x));
		emission.SetBurst(0, burst);
		ParticleSystem.MainModule main = this.spawnInEffect.transform.GetChild(0).GetComponent<ParticleSystem>().main;
		main.startSizeX = vector.x * this.platformSpawnFlashScale / this.effectOrigScale.x;
		main.startSizeY = vector.y * this.platformSpawnFlashScale / this.effectOrigScale.y;
		main.startRotation = -this.spawnInEffect.transform.rotation.eulerAngles.z * 0.017453292f;
		this.spawnInEffect.Play();
	}

	// Token: 0x0600006D RID: 109 RVA: 0x000077F4 File Offset: 0x000059F4
	private void SpawnOnSpawnEffectResizable()
	{
		this.spawnInEffect = UnityEngine.Object.Instantiate<ParticleSystem>(this.platformSpawnInEffectPrefab, (Vector3)this.newPlatformPos, this.srr.transform.rotation);
		this.spawnInEffect.transform.localScale = new Vector3(1f, 1f, 1f);
		ParticleSystem component = this.spawnInEffect.transform.GetChild(1).GetComponent<ParticleSystem>();
		ParticleSystem.ShapeModule shape = component.shape;
		Vector2 vector = (Vector2)(this.srr.DPhysicsShape().CalcExtents() + this.srr.DPhysicsShape().radius * new Vec2(Fix.One, Fix.One));
		shape.scale = 2f * new Vector3(vector.x, vector.y, 1f);
		ParticleSystem.EmissionModule emission = component.emission;
		ParticleSystem.Burst burst = emission.GetBurst(0);
		burst.count = Mathf.Sqrt(Mathf.Max(shape.scale.y, shape.scale.x));
		emission.SetBurst(0, burst);
		ParticleSystem.MainModule main = component.main;
		main.startSize = main.startSize.constant * 2f;
		ParticleSystem component2 = this.spawnInEffect.transform.GetChild(0).GetComponent<ParticleSystem>();
		float num = (float)this.srr.DPhysicsShape().Scale;
		ParticleSystem.MainModule main2 = component2.main;
		main2.startSizeX = num * 50f * vector.x * this.platformSpawnFlashScale / this.effectOrigScale.x;
		main2.startSizeY = num * 50f * vector.y * this.platformSpawnFlashScale / this.effectOrigScale.y;
		main2.startRotation = -this.spawnInEffect.transform.rotation.eulerAngles.z * 0.017453292f;
		this.spawnInEffect.Play();
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00007A14 File Offset: 0x00005C14
	private void DebugRR()
	{
		if (this.srr == null)
		{
			return;
		}
		DPhysicsRoundedRect dphysicsRoundedRect = this.srr.DPhysicsShape();
		Fix one = Fix.One;
		Vec2 vec = dphysicsRoundedRect.CalcExtents() * one;
		Vector3 b = this.srr.transform.right * ((float)vec.x + (float)dphysicsRoundedRect.radius * (float)one);
		Vector3 b2 = this.srr.transform.up * ((float)vec.y + (float)dphysicsRoundedRect.radius * (float)one);
		Vector3 b3 = this.srr.transform.right * (float)vec.x;
		Vector3 b4 = this.srr.transform.up * (float)vec.y;
		Vector3 a = (Vector3)this.newPlatformPos;
		Vector3 start = a + b3 + b2;
		Vector3 vector = a - b3 + b2;
		Vector3 vector2 = a + b3 - b2;
		Vector3 end = a - b3 - b2;
		Debug.DrawLine(start, vector);
		Debug.DrawLine(vector2, end);
		start = a + b + b4;
		vector = a - b + b4;
		vector2 = a + b - b4;
		end = a - b - b4;
		Debug.DrawLine(vector, end);
		Debug.DrawLine(start, vector2);
	}

	// Token: 0x040000B5 RID: 181
	private SpriteRenderer flashSpriteRen;

	// Token: 0x040000B6 RID: 182
	public SpriteRenderer platformShaderEffectPrefab;

	// Token: 0x040000B7 RID: 183
	private SpriteRenderer platformShaderEffect;

	// Token: 0x040000B8 RID: 184
	public SpriteRenderer resizablePlatformShaderEffectPrefab;

	// Token: 0x040000B9 RID: 185
	public ParticleSystem platformSpawnInEffectPrefab;

	// Token: 0x040000BA RID: 186
	private bool hasSpawnedPlatformEffect;

	// Token: 0x040000BB RID: 187
	public float platformSpawnFlashScale;

	// Token: 0x040000BC RID: 188
	private FixTransform fixTrans;

	// Token: 0x040000BD RID: 189
	private StickyRoundedRectangle srr;

	// Token: 0x040000BE RID: 190
	private Fix srrScaleOnInitialize;

	// Token: 0x040000BF RID: 191
	private Fix duration;

	// Token: 0x040000C0 RID: 192
	private Fix srrRotationOnInitialize;

	// Token: 0x040000C1 RID: 193
	private Fix effectScale;

	// Token: 0x040000C2 RID: 194
	private bool hasBeenInitialized;

	// Token: 0x040000C3 RID: 195
	private Vec2 newPlatformPos;

	// Token: 0x040000C4 RID: 196
	public AnimationCurve flashAlphaAnim;

	// Token: 0x040000C5 RID: 197
	public float flashScale = 0.1f;

	// Token: 0x040000C6 RID: 198
	private bool resizable;

	// Token: 0x040000C7 RID: 199
	private bool isBoulder;

	// Token: 0x040000C8 RID: 200
	private int hierarchyNumberOfGunTransform;

	// Token: 0x040000C9 RID: 201
	private Vec2 cloneDir;

	// Token: 0x040000CA RID: 202
	private Vec2 origUp;

	// Token: 0x040000CB RID: 203
	private Vec2 origRight;

	// Token: 0x040000CC RID: 204
	private Vec2 origStartPos;

	// Token: 0x040000CD RID: 205
	private Quaternion origRotation;

	// Token: 0x040000CE RID: 206
	public Fix platformOverlapForce;

	// Token: 0x040000CF RID: 207
	private static PhysicsParent[] hitBuffer = new PhysicsParent[10];

	// Token: 0x040000D0 RID: 208
	private Vector3 effectShake;

	// Token: 0x040000D1 RID: 209
	private bool srrStillAlive = true;

	// Token: 0x040000D2 RID: 210
	private Fix srrDestroyedTimestamp;

	// Token: 0x040000D3 RID: 211
	public Fix scaleLossSpeed = (Fix)0.2;

	// Token: 0x040000D4 RID: 212
	private ParticleSystem spawnInEffect;

	// Token: 0x040000D5 RID: 213
	public AnimationCurve alphaAnim;

	// Token: 0x040000D6 RID: 214
	public AnimationCurve progressAnim01;

	// Token: 0x040000D7 RID: 215
	private Vector3 effectOrigScale;

	// Token: 0x040000D8 RID: 216
	private Vector3 effectOrigPos;

	// Token: 0x040000D9 RID: 217
	private Fix time;

	// Token: 0x040000DA RID: 218
	private Vec2 originalExtents;

	// Token: 0x040000DB RID: 219
	private Fix originalRadius;
}
