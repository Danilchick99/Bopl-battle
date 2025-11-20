using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000070 RID: 112
public class PlaceRocketEngine : MonoBehaviour, IPlaceObject
{
	// Token: 0x06000449 RID: 1097 RVA: 0x00031C4E File Offset: 0x0002FE4E
	private void Awake()
	{
		this.plantBuffer = new RingBuffer<RocketEngine>(this.bufferSize, true);
		this.body = base.GetComponent<PlayerBody>();
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x0600044A RID: 1098 RVA: 0x00031C7A File Offset: 0x0002FE7A
	public AbilityExitInfo ModifyExitInfo(AbilityExitInfo info)
	{
		return info;
	}

	// Token: 0x0600044B RID: 1099 RVA: 0x00031C80 File Offset: 0x0002FE80
	public GameObject Place(int playerId, StickyRoundedRectangle ground)
	{
		Vec2 vec = this.plantOffset;
		Vec2 vec2 = ground.GetClosestPoint(this.body.position + this.body.right * (Fix)((base.transform.localScale.x < 0f) ? -1L : 1L) * vec.x);
		Fix localPlayerPos = ground.LocalPlayerPosFromPos(vec2, Fix.Zero);
		vec2 = ground.PositionFromLocalPlayerPos(localPlayerPos, Fix.Zero);
		Vec2 vec3 = ground.currentNormal(vec2);
		vec2 += vec3 * vec.y;
		GameObject gameObject = FixTransform.InstantiateFixed(this.plantablePrefab, vec2);
		gameObject.transform.SetParent(ground.transform);
		gameObject.GetComponent<IPhysicsCollider>();
		FixTransform component = gameObject.GetComponent<FixTransform>();
		RocketEngine component2 = gameObject.GetComponent<RocketEngine>();
		gameObject.transform.localScale = new Vector3((float)this.body.fixtrans.Scale, (float)this.body.fixtrans.Scale, 1f);
		component.position = vec2;
		component.up = vec3;
		component2.RocketEngineInit(ground, vec.y, vec2, this.body.fixtrans.Scale, playerId, true, false);
		ground.GetGroundBody().AddForceAtPosition(-vec3 * this.castForce, this.body.position, ForceMode2D.Force);
		this.plantBuffer.Add(component2);
		return gameObject.gameObject;
	}

	// Token: 0x04000501 RID: 1281
	[SerializeField]
	private Vec2 plantOffset;

	// Token: 0x04000502 RID: 1282
	[SerializeField]
	private GameObject plantablePrefab;

	// Token: 0x04000503 RID: 1283
	[SerializeField]
	private Fix castForce = (Fix)10L;

	// Token: 0x04000504 RID: 1284
	[SerializeField]
	private int bufferSize = 2;

	// Token: 0x04000505 RID: 1285
	private RingBuffer<RocketEngine> plantBuffer;

	// Token: 0x04000506 RID: 1286
	private PlayerBody body;

	// Token: 0x04000507 RID: 1287
	private FixTransform fixTrans;
}
