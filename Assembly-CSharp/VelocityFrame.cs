using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200002D RID: 45
[Serializable]
public struct VelocityFrame
{
	// Token: 0x06000150 RID: 336 RVA: 0x0000EEA0 File Offset: 0x0000D0A0
	public VelocityFrame(Sprite sprite, Fix from, Fix to)
	{
		this.sprite = sprite;
		this.speedFrom = from;
		this.speedTo = to;
	}

	// Token: 0x04000214 RID: 532
	public Sprite sprite;

	// Token: 0x04000215 RID: 533
	public Fix speedFrom;

	// Token: 0x04000216 RID: 534
	public Fix speedTo;
}
