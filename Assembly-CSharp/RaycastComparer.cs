using System;
using System.Collections.Generic;
using BoplFixedMath;

// Token: 0x02000055 RID: 85
public class RaycastComparer : IComparer<RaycastInformation>
{
	// Token: 0x06000314 RID: 788 RVA: 0x000204B8 File Offset: 0x0001E6B8
	public int Compare(RaycastInformation x, RaycastInformation y)
	{
		if (!(x.nearDist == y.nearDist))
		{
			return Fix.Sign(x.nearDist - y.nearDist);
		}
		return x.pp.hierarchyNumber - y.pp.hierarchyNumber;
	}
}
