using System;
using System.Collections.Generic;
using BoplFixedMath;

// Token: 0x02000041 RID: 65
public class AABBXComparer_roundedRectOnly : IComparer<AABB>
{
	// Token: 0x060001BA RID: 442 RVA: 0x00010BCC File Offset: 0x0000EDCC
	public int Compare(AABB a, AABB b)
	{
		int num = Fix.Sign(a.max.x - b.max.x);
		if (num == 0)
		{
			return a.id - b.id;
		}
		return num;
	}
}
