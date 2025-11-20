using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000016 RID: 22
public class HitboxCombo : MonoBehaviour
{
	// Token: 0x06000090 RID: 144 RVA: 0x00008237 File Offset: 0x00006437
	public List<DPhysicsBox> HitboxesList()
	{
		return this.physicsBoxes;
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00008240 File Offset: 0x00006440
	public void SpawnHitboxesIfNotYetSpawned(int playerId)
	{
		if (this.physicsBoxes != null)
		{
			if (0 < this.hitBoxDefinitions.Count)
			{
				this.playerCol.IgnoreCollider(this.physicsBoxes[0], PlayerCollision.IgnoreColliderInd.combo0);
			}
			if (1 < this.hitBoxDefinitions.Count)
			{
				this.playerCol.IgnoreCollider(this.physicsBoxes[1], PlayerCollision.IgnoreColliderInd.combo1);
			}
			if (2 < this.hitBoxDefinitions.Count)
			{
				this.playerCol.IgnoreCollider(this.physicsBoxes[2], PlayerCollision.IgnoreColliderInd.combo2);
			}
			return;
		}
		this.physicsBoxes = new List<DPhysicsBox>();
		for (int i = 0; i < this.hitBoxDefinitions.Count; i++)
		{
			this.physicsBoxes.Add(FixTransform.InstantiateFixed<DPhysicsBox>(this.hitboxPrefab, this.fixtrans.position + this.hitBoxDefinitions[i].offset, Fix.Zero));
			this.physicsBoxes[i].SetExtents(this.hitBoxDefinitions[i].extents);
			this.physicsBoxes[i].ManualInit();
		}
		if (0 < this.hitBoxDefinitions.Count)
		{
			this.playerCol.IgnoreCollider(this.physicsBoxes[0], PlayerCollision.IgnoreColliderInd.combo0);
		}
		if (1 < this.hitBoxDefinitions.Count)
		{
			this.playerCol.IgnoreCollider(this.physicsBoxes[1], PlayerCollision.IgnoreColliderInd.combo1);
		}
		if (2 < this.hitBoxDefinitions.Count)
		{
			this.playerCol.IgnoreCollider(this.physicsBoxes[2], PlayerCollision.IgnoreColliderInd.combo2);
		}
		for (int j = 0; j < this.physicsBoxes.Count; j++)
		{
			this.physicsBoxes[j].GetComponent<Hitbox>().Initialize(this, playerId);
		}
	}

	// Token: 0x06000092 RID: 146 RVA: 0x000083FB File Offset: 0x000065FB
	public bool AreHitboxesActive()
	{
		return this.physicsBoxes[0].gameObject.activeSelf;
	}

	// Token: 0x06000093 RID: 147 RVA: 0x00008414 File Offset: 0x00006614
	public void SetActiveHitboxes(bool active)
	{
		for (int i = 0; i < this.physicsBoxes.Count; i++)
		{
			this.physicsBoxes[i].gameObject.SetActive(active);
		}
	}

	// Token: 0x06000094 RID: 148 RVA: 0x00008450 File Offset: 0x00006650
	public void UpdateHitBoxPositionsAndScale()
	{
		for (int i = 0; i < this.physicsBoxes.Count; i++)
		{
			this.physicsBoxes[i].position = this.fixtrans.position + Vec2.ComplexMul(this.hitBoxDefinitions[i].offset * this.fixtrans.Scale, this.fixtrans.right);
			this.physicsBoxes[i].rotation = this.fixtrans.rotation;
			if (this.physicsBoxes[i].Scale != this.fixtrans.Scale)
			{
				this.physicsBoxes[i].Scale = this.fixtrans.Scale;
			}
		}
	}

	// Token: 0x06000095 RID: 149 RVA: 0x00008528 File Offset: 0x00006728
	public void SyncPhysicsPosition()
	{
		for (int i = 0; i < this.physicsBoxes.Count; i++)
		{
			this.physicsBoxes[i].UpdatePhysicsPositions();
		}
	}

	// Token: 0x06000096 RID: 150 RVA: 0x0000855C File Offset: 0x0000675C
	private void OnDrawGizmos()
	{
		float d = (this.fixtrans == null) ? 1f : ((float)this.fixtrans.Scale);
		for (int i = 0; i < this.hitBoxDefinitions.Count; i++)
		{
			Vector3 b = base.transform.right * (float)this.hitBoxDefinitions[i].extents.x * d;
			Vector3 b2 = base.transform.up * (float)this.hitBoxDefinitions[i].extents.y * d;
			Vector3 a = base.transform.position + base.transform.rotation * ((Vector3)this.hitBoxDefinitions[i].offset * d);
			Vector3 from = a + b + b2;
			Vector3 vector = a - b + b2;
			Vector3 vector2 = a + b - b2;
			Vector3 to = a - b - b2;
			Gizmos.DrawLine(from, vector);
			Gizmos.DrawLine(vector2, to);
			Gizmos.DrawLine(vector, to);
			Gizmos.DrawLine(from, vector2);
		}
	}

	// Token: 0x06000097 RID: 151 RVA: 0x000086AD File Offset: 0x000068AD
	private void Awake()
	{
		this.fixtrans = base.GetComponent<FixTransform>();
		this.playerCol = base.GetComponent<PlayerCollision>();
	}

	// Token: 0x040000F8 RID: 248
	public List<HitboxCombo.Box> hitBoxDefinitions;

	// Token: 0x040000F9 RID: 249
	public DPhysicsBox hitboxPrefab;

	// Token: 0x040000FA RID: 250
	private List<DPhysicsBox> physicsBoxes;

	// Token: 0x040000FB RID: 251
	private FixTransform fixtrans;

	// Token: 0x040000FC RID: 252
	private PlayerCollision playerCol;

	// Token: 0x0200017A RID: 378
	[Serializable]
	public struct Box
	{
		// Token: 0x04000F76 RID: 3958
		public Vec2 offset;

		// Token: 0x04000F77 RID: 3959
		public Vec2 extents;
	}
}
