using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000AF RID: 175
public class Item : MonoBehaviour
{
	// Token: 0x17000079 RID: 121
	// (get) Token: 0x06000671 RID: 1649 RVA: 0x000448EC File Offset: 0x00042AEC
	// (set) Token: 0x06000672 RID: 1650 RVA: 0x000448F4 File Offset: 0x00042AF4
	public int OwnerId
	{
		get
		{
			return this.ownerId;
		}
		set
		{
			this.ownerId = value;
		}
	}

	// Token: 0x0400080F RID: 2063
	private int ownerId;

	// Token: 0x04000810 RID: 2064
	public int nrOfClonesWhenDuplicated = 4;

	// Token: 0x04000811 RID: 2065
	public DuplicatePattern duplicatePattern;

	// Token: 0x04000812 RID: 2066
	public Fix duplicate_spacing;

	// Token: 0x04000813 RID: 2067
	public Fix duplicate_angle;
}
