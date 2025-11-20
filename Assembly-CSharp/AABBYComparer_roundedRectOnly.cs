using System;
using System.Collections.Generic;
using BoplFixedMath;

// Token: 0x02000042 RID: 66
public class AABBYComparer_roundedRectOnly : IComparer<AABB>
{
	// Token: 0x060001BC RID: 444 RVA: 0x00010C14 File Offset: 0x0000EE14
	public int Compare(AABB a, AABB b)
	{
		int num = Fix.Sign(a.min.y - b.min.y);
		if (num == 0)
		{
			return a.id - b.id;
		}
		return num;
	}
}
