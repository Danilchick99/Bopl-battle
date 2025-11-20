using System;
using System.Collections.Generic;
using BoplFixedMath;

// Token: 0x02000040 RID: 64
public class AABBYComparer : IComparer<AABB>
{
	// Token: 0x060001B8 RID: 440 RVA: 0x00010B70 File Offset: 0x0000ED70
	public int Compare(AABB a, AABB b)
	{
		int num = Fix.Sign(a.min.y - b.min.y);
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
