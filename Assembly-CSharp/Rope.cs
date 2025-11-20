using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000026 RID: 38
public class Rope : MonoUpdatable
{
	// Token: 0x06000114 RID: 276 RVA: 0x0000C7E8 File Offset: 0x0000A9E8
	private void Awake()
	{
		this.fixTrans = base.GetComponent<FixTransform>();
		this.meshFilter = base.GetComponent<MeshFilter>();
		this.meshRen = base.GetComponent<MeshRenderer>();
		Updater.RegisterUpdatable(this);
		this.meshRen.material.SetTexture("_MainTex", this.sprite.texture);
	}

	// Token: 0x06000115 RID: 277 RVA: 0x0000C83F File Offset: 0x0000AA3F
	public override void Init()
	{
	}

	// Token: 0x06000116 RID: 278 RVA: 0x0000C844 File Offset: 0x0000AA44
	private void CheckIfDestroyed()
	{
		if (base.IsDestroyed || this.meshFilter == null)
		{
			return;
		}
		if (this.ropeBody == null || !this.ropeBody.enabled)
		{
			this.meshFilter.mesh = null;
			if (this.ropeBody != null)
			{
				this.ropeBody.enabled = false;
				this.ropeBody.disabledThisFrame = true;
				this.ropeBody.hasBeenDettached = true;
			}
			Updater.DestroyFix(base.gameObject);
		}
	}

	// Token: 0x06000117 RID: 279 RVA: 0x0000C8C0 File Offset: 0x0000AAC0
	public RopeBody Initialize(Vec2 basePos, Vec2 playerPos, bool isGrounded, int playerId, Fix startingSegmentSeparation, Material playerMaterial)
	{
		if (Constants.leveltype == LevelType.grass)
		{
			this.meshRen.material.color = Color.black;
		}
		else
		{
			this.meshRen.material.color = this.color;
		}
		DetPhysics detPhysics = DetPhysics.Get();
		this.ropeBody = detPhysics.ropes.AddRope(this.nrOfSegments);
		this.ropeBody.timeSinceHookArrived = -Fix.One;
		this.ropeBody.ownerId = (byte)playerId;
		Rope.ropeNumber += 1U;
		this.ropeBody.number = Rope.ropeNumber;
		this.startSegCount = this.nrOfSegments;
		this.ropeBody.mass_start = Fix.Zero;
		this.ropeBody.mass_end = Fix.Zero;
		this.ropeBody.timeSinceHookArrived = -Fix.One;
		this.ropeBody.hasBeenDettached = false;
		this.ropeBody.segmentSeparation = startingSegmentSeparation;
		int num = 0;
		int num2 = 0;
		uint num3 = 10000U;
		for (int i = 0; i < detPhysics.ropes.ropeBodies.Length; i++)
		{
			if (detPhysics.ropes.ropeBodies[i].enabled && (int)detPhysics.ropes.ropeBodies[i].ownerId == playerId)
			{
				num++;
				if (detPhysics.ropes.ropeBodies[i].number < num3)
				{
					num2 = i;
					num3 = detPhysics.ropes.ropeBodies[i].number;
				}
			}
		}
		if (num > this.maxRopesPerPlayer)
		{
			detPhysics.ropes.ropeBodies[num2].disabledThisFrame = true;
			detPhysics.ropes.ropeBodies[num2].enabled = false;
			detPhysics.ropes.ropeBodies[num2].number = 0U;
			detPhysics.ropes.ropeBodies[num2].ownerId = 0;
		}
		if (!isGrounded)
		{
			this.ropeBody.timeInAir_end = (Fix)100L;
		}
		this.fixTrans.position = basePos;
		base.transform.position = (Vector3)basePos;
		Debug.DrawLine((Vector2)basePos, (Vector2)playerPos, Color.red, 5f);
		for (int j = 0; j < this.ropeBody.segmentCount; j++)
		{
			this.ropeBody.segment[j] = basePos + (playerPos - basePos) * (Fix)((long)j) / (Fix)((long)this.ropeBody.segmentCount);
			this.ropeBody.segmentPrev[j] = this.ropeBody.segment[j];
			Debug.DrawRay((Vector2)this.ropeBody.segment[j], Vector2.right, Color.green, 100f);
		}
		this.ropeBody.ropeMesh.UpdateMesh(this.ropeBody, Constants.leveltype);
		this.ropeBody.ropeMesh.SetMeshValues(this.ropeBody.segmentCount);
		return this.ropeBody;
	}

	// Token: 0x06000118 RID: 280 RVA: 0x0000CBE0 File Offset: 0x0000ADE0
	private bool isOffscreen(Vec2 p)
	{
		return p.x > SceneBounds.BlastZone_XMax || p.x < SceneBounds.BlastZone_XMin || p.y > SceneBounds.BlastZone_YMax || p.y < SceneBounds.WaterHeight;
	}

	// Token: 0x06000119 RID: 281 RVA: 0x0000CC38 File Offset: 0x0000AE38
	private bool isFarOffscreen(Vec2 p)
	{
		Fix y = (Fix)2L;
		return p.x > SceneBounds.BlastZone_XMax * y || p.x < SceneBounds.BlastZone_XMin * y || p.y > SceneBounds.BlastZone_YMax * y || p.y < SceneBounds.WaterHeight * y;
	}

	// Token: 0x0600011A RID: 282 RVA: 0x0000CCB0 File Offset: 0x0000AEB0
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (this.ropeBody != null && this.ropeBody.enabled)
		{
			this.timeSinceLastReelOut += SimDeltaTime;
			this.timePassed += SimDeltaTime;
			if (this.hookArrived)
			{
				this.reelIn = true;
			}
			else if (this.timePassed > this.maxTravelTime)
			{
				this.ropeBody.enabled = false;
				this.ropeBody.disabledThisFrame = true;
				this.ropeBody.hasBeenDettached = true;
				this.ropeBody = null;
				this.CheckIfDestroyed();
				return;
			}
			if (this.ropeBody.timeSinceHookArrived >= 0L)
			{
				this.ropeBody.timeSinceHookArrived += SimDeltaTime;
			}
			if (!this.reelIn)
			{
				Vec2 v = Vec2.NormalizedSafe(this.ropeBody.segment[this.ropeBody.segmentCount - 1] - this.ropeBody.segment[0]);
				Vec2 v2 = Vec2.MulByI(v) * this.sprinklerSpeed * SimDeltaTime;
				int num = 0;
				bool flag = true;
				for (int i = 0; i < this.ropeBody.segmentCount - 1; i++)
				{
					if (num >= this.segmentWaveLength)
					{
						flag = !flag;
						num = 0;
					}
					num++;
					if (i >= this.ropeBody.segmentCount - this.segmentsAffectedByReelOut)
					{
						Vec2 v3 = (flag ? Fix.One : (-Fix.One)) * v2;
						Debug.DrawRay((Vector3)this.ropeBody.segment[i], (Vector3)v3, Color.green);
						Vec2 vec = v * this.reelOutSegmentSpeed * SimDeltaTime;
						vec += v3 * this.sprinklerSpeed * SimDeltaTime;
						this.ropeBody.segment[i] += vec;
					}
				}
				if (this.timeSinceLastReelOut > this.ReelOutSpeed)
				{
					this.timeSinceLastReelOut = Fix.Zero;
					Vec2 v4 = this.ropeBody.segment[this.ropeBody.segmentCount - 2] - this.ropeBody.segment[this.ropeBody.segmentCount - 1];
					Vec2 spawnPos = this.ropeBody.segment[this.ropeBody.segmentCount - 1] + v4 * (Fix)0.5;
					if (!this.ropeBody.SpawnAdditionalSegment(spawnPos))
					{
						this.reelIn = true;
					}
				}
			}
			this.ropeBody.transformPos = base.transform.position;
			if ((this.isOffscreen(this.ropeBody.segment[0]) && this.isOffscreen(this.ropeBody.segment[this.ropeBody.segmentCount - 1])) || this.isFarOffscreen(this.ropeBody.segment[0]) || this.isFarOffscreen(this.ropeBody.segment[this.ropeBody.segmentCount - 1]))
			{
				this.ropeBody.enabled = false;
				this.ropeBody.disabledThisFrame = true;
			}
			this.meshDirty = true;
		}
		this.CheckIfDestroyed();
	}

	// Token: 0x0600011B RID: 283 RVA: 0x0000D034 File Offset: 0x0000B234
	private void Update()
	{
		if (this.meshDirty)
		{
			if (this.ropeBody.enabled)
			{
				this.ropeBody.ropeMesh.SetMeshValues(this.ropeBody.segmentCount);
				this.meshFilter.mesh = this.ropeBody.ropeMesh.mesh;
			}
			this.meshDirty = false;
		}
	}

	// Token: 0x0600011C RID: 284 RVA: 0x0000D094 File Offset: 0x0000B294
	private void OnDrawGizmos()
	{
		if (this.fixTrans != null && this.ropeBody != null)
		{
			Vec2 v = this.ropeBody.segment[0];
			Gizmos.color = Color.white;
			for (int i = 1; i < this.ropeBody.segmentCount; i++)
			{
				Gizmos.DrawLine((Vector3)v, (Vector3)this.ropeBody.segment[i]);
				v = this.ropeBody.segment[i];
			}
			Vector3 vector = (Vector3)this.ropeBody.segment[0];
			Vector3 vector2 = (Vector3)this.ropeBody.segment[this.ropeBody.segmentCount - 1];
			Gizmos.color = Color.red;
			Gizmos.DrawLine(vector, vector + (Vector3)this.ropeBody.force_start * 1f);
			Gizmos.color = Color.blue;
			Gizmos.DrawLine(vector2, vector2 + (Vector3)this.ropeBody.force_end * 1f);
			Gizmos.color = Color.white;
		}
		for (int j = 0; j < this.ropeBody.segmentCount; j++)
		{
			Gizmos.DrawWireSphere((Vector3)this.ropeBody.segment[j], 0.1f);
		}
	}

	// Token: 0x040001B7 RID: 439
	public float ropeVisualWidth;

	// Token: 0x040001B8 RID: 440
	private FixTransform fixTrans;

	// Token: 0x040001B9 RID: 441
	private MeshFilter meshFilter;

	// Token: 0x040001BA RID: 442
	private MeshRenderer meshRen;

	// Token: 0x040001BB RID: 443
	public Sprite sprite;

	// Token: 0x040001BC RID: 444
	public float uvSpacing = 1f;

	// Token: 0x040001BD RID: 445
	public Color color;

	// Token: 0x040001BE RID: 446
	private RopeBody ropeBody;

	// Token: 0x040001BF RID: 447
	public int nrOfSegments = 5;

	// Token: 0x040001C0 RID: 448
	public static uint ropeNumber;

	// Token: 0x040001C1 RID: 449
	public int maxRopesPerPlayer;

	// Token: 0x040001C2 RID: 450
	private Vec2 fireDirection;

	// Token: 0x040001C3 RID: 451
	private int startSegCount;

	// Token: 0x040001C4 RID: 452
	public float darkness01;

	// Token: 0x040001C5 RID: 453
	private Fix timeSinceLastReelOut;

	// Token: 0x040001C6 RID: 454
	private bool reelIn;

	// Token: 0x040001C7 RID: 455
	public Fix ReelOutSpeed;

	// Token: 0x040001C8 RID: 456
	private Fix timePassed;

	// Token: 0x040001C9 RID: 457
	private Vec2 prevSegmentVel;

	// Token: 0x040001CA RID: 458
	public int segmentsAffectedByReelOut;

	// Token: 0x040001CB RID: 459
	public int segmentWaveLength;

	// Token: 0x040001CC RID: 460
	public Fix reelOutSegmentSpeed;

	// Token: 0x040001CD RID: 461
	public Fix angularSprinklerSpeed;

	// Token: 0x040001CE RID: 462
	public Fix sprinklerSpeed;

	// Token: 0x040001CF RID: 463
	public Fix maxTravelTime;

	// Token: 0x040001D0 RID: 464
	public bool hookArrived;

	// Token: 0x040001D1 RID: 465
	private bool meshDirty;

	// Token: 0x040001D2 RID: 466
	public Fix playerMass01;
}
