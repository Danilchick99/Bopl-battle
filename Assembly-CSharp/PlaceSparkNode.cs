using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000071 RID: 113
public class PlaceSparkNode : MonoUpdatable, IPlaceObject
{
	// Token: 0x0600044D RID: 1101 RVA: 0x00031E1A File Offset: 0x0003001A
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.plantBuffer = new RingBuffer<SimpleSparkNode>(2, true);
		this.body = base.GetComponent<PlayerBody>();
	}

	// Token: 0x0600044E RID: 1102 RVA: 0x00031E3B File Offset: 0x0003003B
	public AbilityExitInfo ModifyExitInfo(AbilityExitInfo info)
	{
		return info;
	}

	// Token: 0x0600044F RID: 1103 RVA: 0x00031E40 File Offset: 0x00030040
	public GameObject Place(int playerId, StickyRoundedRectangle ground)
	{
		Vec2 vec = this.plantOffset;
		Vec2 vec2 = ground.GetClosestPoint(this.body.position + this.body.right * (Fix)((base.transform.localScale.x < 0f) ? -1L : 1L) * vec.x);
		Fix fix = ground.LocalPlayerPosFromPos(vec2, Fix.Zero);
		vec2 = ground.PositionFromLocalPlayerPos(fix, Fix.Zero);
		Vec2 vec3 = ground.currentNormal(vec2);
		vec2 += vec3 * vec.y;
		GameObject gameObject = FixTransform.InstantiateFixed(this.plantablePrefab, vec2);
		gameObject.transform.SetParent(ground.transform);
		gameObject.GetComponent<IPhysicsCollider>();
		FixTransform component = gameObject.GetComponent<FixTransform>();
		SimpleSparkNode component2 = gameObject.GetComponent<SimpleSparkNode>();
		gameObject.transform.localScale = new Vector3((float)this.body.fixtrans.Scale, (float)this.body.fixtrans.Scale, 1f);
		component.position = vec2;
		component.up = vec3;
		this.plantBuffer.Add(component2);
		SimpleSparkNode childNode = null;
		for (int i = 0; i < this.plantBuffer.Length; i++)
		{
			if (this.plantBuffer[i] != null && this.plantBuffer[i].HierarchyNumber != component2.HierarchyNumber)
			{
				childNode = this.plantBuffer[i];
				break;
			}
		}
		component2.Initialize(playerId, childNode, this.plantOffset.y, fix, ground, this.body.fixtrans.Scale, false);
		ground.GetGroundBody().AddForceAtPosition(-vec3 * this.castForce, this.body.position, ForceMode2D.Force);
		return gameObject;
	}

	// Token: 0x06000450 RID: 1104 RVA: 0x00032025 File Offset: 0x00030225
	public override void Init()
	{
	}

	// Token: 0x06000451 RID: 1105 RVA: 0x00032027 File Offset: 0x00030227
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x04000508 RID: 1288
	[SerializeField]
	private Vec2 plantOffset;

	// Token: 0x04000509 RID: 1289
	[SerializeField]
	private GameObject plantablePrefab;

	// Token: 0x0400050A RID: 1290
	[SerializeField]
	private Fix castForce = (Fix)10L;

	// Token: 0x0400050B RID: 1291
	private RingBuffer<SimpleSparkNode> plantBuffer;

	// Token: 0x0400050C RID: 1292
	private PlayerBody body;
}
