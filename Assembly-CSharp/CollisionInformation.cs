using System;
using BoplFixedMath;

// Token: 0x02000054 RID: 84
public struct CollisionInformation
{
	// Token: 0x0400033B RID: 827
	public IShape collider;

	// Token: 0x0400033C RID: 828
	public int layer;

	// Token: 0x0400033D RID: 829
	public Fix penetration;

	// Token: 0x0400033E RID: 830
	public Vec2 colliderImpactVelocity;

	// Token: 0x0400033F RID: 831
	public Vec2 normal;

	// Token: 0x04000340 RID: 832
	public Vec2 contactPoint;

	// Token: 0x04000341 RID: 833
	public PhysicsParent colliderPP;

	// Token: 0x04000342 RID: 834
	public PhysicsParent pp;
}
