using System;
using UnityEngine;

// Token: 0x020000E7 RID: 231
[Serializable]
public struct Song
{
	// Token: 0x04000AC6 RID: 2758
	public string name;

	// Token: 0x04000AC7 RID: 2759
	[Range(0f, 1f)]
	public float volume;

	// Token: 0x04000AC8 RID: 2760
	public float pitch;

	// Token: 0x04000AC9 RID: 2761
	public float introLength;

	// Token: 0x04000ACA RID: 2762
	public AudioClip intro;

	// Token: 0x04000ACB RID: 2763
	public AudioClip songLoop;
}
