using System;
using BoplFixedMath;

// Token: 0x02000056 RID: 86
public struct RaycastInformation
{
	// Token: 0x06000316 RID: 790 RVA: 0x0002050E File Offset: 0x0001E70E
	public static implicit operator bool(RaycastInformation hit)
	{
		return hit.nearDist != Fix.MaxValue;
	}

	// Token: 0x06000317 RID: 791 RVA: 0x00020520 File Offset: 0x0001E720
	public bool HitSomething()
	{
		return this;
	}

	// Token: 0x06000318 RID: 792 RVA: 0x00020530 File Offset: 0x0001E730
	public static RaycastInformation Empty()
	{
		return new RaycastInformation
		{
			nearDist = Fix.MaxValue
		};
	}

	// Token: 0x04000343 RID: 835
	public Vec2 nearPos;

	// Token: 0x04000344 RID: 836
	public Vec2 farPos;

	// Token: 0x04000345 RID: 837
	public Fix nearDist;

	// Token: 0x04000346 RID: 838
	public Fix farDist;

	// Token: 0x04000347 RID: 839
	public int layer;

	// Token: 0x04000348 RID: 840
	public PhysicsParent pp;
}
