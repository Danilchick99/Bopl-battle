using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000D6 RID: 214
public struct AbilityExitInfo
{
	// Token: 0x040009E9 RID: 2537
	public bool isDead;

	// Token: 0x040009EA RID: 2538
	public int killerId;

	// Token: 0x040009EB RID: 2539
	public Vec2 position;

	// Token: 0x040009EC RID: 2540
	public Vec2 externalVelocity;

	// Token: 0x040009ED RID: 2541
	public Vec2 selfImposedVelocity;

	// Token: 0x040009EE RID: 2542
	public bool isFacingRight;

	// Token: 0x040009EF RID: 2543
	public bool isGrounded;

	// Token: 0x040009F0 RID: 2544
	public Fix groundedSpeed;

	// Token: 0x040009F1 RID: 2545
	public Sprite lastSprite;

	// Token: 0x040009F2 RID: 2546
	public StickyRoundedRectangle currentlyAttachedGround;

	// Token: 0x040009F3 RID: 2547
	public Fix groundedLocalPosition;

	// Token: 0x040009F4 RID: 2548
	public bool justlanded;

	// Token: 0x040009F5 RID: 2549
	public CauseOfDeath causeOfDeath;

	// Token: 0x040009F6 RID: 2550
	public Fix radius;

	// Token: 0x040009F7 RID: 2551
	public bool enterTurn;

	// Token: 0x040009F8 RID: 2552
	public bool enterJump;

	// Token: 0x040009F9 RID: 2553
	public RopeBody ropeAttachment;

	// Token: 0x040009FA RID: 2554
	public bool topAttachment;
}
