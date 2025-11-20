using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200004C RID: 76
public interface IPhysicsCollider
{
	// Token: 0x0600025A RID: 602
	PhysicsParent GetPhysicsParent();

	// Token: 0x0600025B RID: 603
	void RegisterCollisionCallback(ICollisionCallback callback);

	// Token: 0x0600025C RID: 604
	void UnRegisterCollisionCallback(ICollisionCallback callback);

	// Token: 0x17000028 RID: 40
	// (get) Token: 0x0600025D RID: 605
	// (set) Token: 0x0600025E RID: 606
	Vec2 position { get; set; }

	// Token: 0x17000029 RID: 41
	// (get) Token: 0x0600025F RID: 607
	// (set) Token: 0x06000260 RID: 608
	Fix rotation { get; set; }

	// Token: 0x1700002A RID: 42
	// (get) Token: 0x06000261 RID: 609
	// (set) Token: 0x06000262 RID: 610
	Vec2 up { get; set; }

	// Token: 0x1700002B RID: 43
	// (get) Token: 0x06000263 RID: 611
	// (set) Token: 0x06000264 RID: 612
	Vec2 right { get; set; }

	// Token: 0x1700002C RID: 44
	// (get) Token: 0x06000265 RID: 613
	// (set) Token: 0x06000266 RID: 614
	Vec2 velocity { get; set; }

	// Token: 0x1700002D RID: 45
	// (get) Token: 0x06000267 RID: 615
	// (set) Token: 0x06000268 RID: 616
	Fix angularVelocity { get; set; }

	// Token: 0x1700002E RID: 46
	// (get) Token: 0x06000269 RID: 617
	// (set) Token: 0x0600026A RID: 618
	bool enabled { get; set; }

	// Token: 0x1700002F RID: 47
	// (get) Token: 0x0600026B RID: 619
	// (set) Token: 0x0600026C RID: 620
	bool IsDestroyed { get; set; }

	// Token: 0x17000030 RID: 48
	// (get) Token: 0x0600026D RID: 621
	// (set) Token: 0x0600026E RID: 622
	bool initHasBeenCalled { get; set; }

	// Token: 0x0600026F RID: 623
	void AddForceAtPosition(Vec2 f, Vec2 pos, ForceMode2D forceMode = ForceMode2D.Force);

	// Token: 0x06000270 RID: 624
	PhysicsBody GetBody();

	// Token: 0x06000271 RID: 625
	void AddForce(Vec2 force);

	// Token: 0x06000272 RID: 626
	void SetRelativePositionOfChildBody(Vec2 relativePos, Vec2 relativeRightVector);

	// Token: 0x06000273 RID: 627
	void SetRelativeOrientationOfChildBody(Fix rotation);

	// Token: 0x17000031 RID: 49
	// (get) Token: 0x06000274 RID: 628
	// (set) Token: 0x06000275 RID: 629
	Fix inverseMass { get; set; }

	// Token: 0x17000032 RID: 50
	// (get) Token: 0x06000276 RID: 630
	// (set) Token: 0x06000277 RID: 631
	Fix inverseMomentOfInertia { get; set; }

	// Token: 0x06000278 RID: 632
	void UpdatePhysicsPositions();

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x06000279 RID: 633
	// (set) Token: 0x0600027A RID: 634
	Fix Scale { get; set; }

	// Token: 0x17000034 RID: 52
	// (get) Token: 0x0600027B RID: 635
	Shape shape { get; }

	// Token: 0x0600027C RID: 636
	bool IsComposite();
}
