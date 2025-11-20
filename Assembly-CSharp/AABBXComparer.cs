using System;
using System.Collections.Generic;
using BoplFixedMath;

// Token: 0x0200003F RID: 63
public class AABBXComparer : IComparer<AABB>
{
	// Token: 0x060001B6 RID: 438 RVA: 0x00010B14 File Offset: 0x0000ED14
	public int Compare(AABB a, AABB b)
	{
		int num = Fix.Sign(a.min.x - b.min.x);
		if (num != 0)
		{
			return num;
		}
		num = (int)(a.shape - b.shape);
		if (num != 0)
		{
			return num;
		}
		return a.id - b.id;
	}
}
