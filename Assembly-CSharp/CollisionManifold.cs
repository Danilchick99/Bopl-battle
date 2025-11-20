using System;
using BoplFixedMath;

// Token: 0x02000053 RID: 83
public struct CollisionManifold
{
	// Token: 0x04000336 RID: 822
	public int colliderIndexA;

	// Token: 0x04000337 RID: 823
	public int colliderIndexB;

	// Token: 0x04000338 RID: 824
	public Fix penetration;

	// Token: 0x04000339 RID: 825
	public Vec2 normal;

	// Token: 0x0400033A RID: 826
	public Vec2 contactPoint;
}
