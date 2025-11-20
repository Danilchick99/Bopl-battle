using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000D5 RID: 213
public struct PlayerInfo
{
	// Token: 0x040009D4 RID: 2516
	public int playerId;

	// Token: 0x040009D5 RID: 2517
	public int AbilityButtonUsedIndex012;

	// Token: 0x040009D6 RID: 2518
	public Vec2 position;

	// Token: 0x040009D7 RID: 2519
	public Vec2 externalVelocity;

	// Token: 0x040009D8 RID: 2520
	public Vec2 selfImposedVelocity;

	// Token: 0x040009D9 RID: 2521
	public Material playerMaterial;

	// Token: 0x040009DA RID: 2522
	public bool isGrounded;

	// Token: 0x040009DB RID: 2523
	public Fix groundedSpeed;

	// Token: 0x040009DC RID: 2524
	public Fix rotation;

	// Token: 0x040009DD RID: 2525
	public Vec2 forwardsVector;

	// Token: 0x040009DE RID: 2526
	public Vec2 upVector;

	// Token: 0x040009DF RID: 2527
	public bool isFacingRight;

	// Token: 0x040009E0 RID: 2528
	public StickyRoundedRectangle currentlyAttachedGround;

	// Token: 0x040009E1 RID: 2529
	public Fix groundedLocalPosition;

	// Token: 0x040009E2 RID: 2530
	public Fix radius;

	// Token: 0x040009E3 RID: 2531
	public Sprite EntrySprite;

	// Token: 0x040009E4 RID: 2532
	public RopeBody ropeBody;

	// Token: 0x040009E5 RID: 2533
	public bool topAttachment;

	// Token: 0x040009E6 RID: 2534
	public bool useRopeOnOtherPlayer;

	// Token: 0x040009E7 RID: 2535
	public PhysicsParent playerToUseRopeOn;

	// Token: 0x040009E8 RID: 2536
	public SlimeController slimeController;
}
