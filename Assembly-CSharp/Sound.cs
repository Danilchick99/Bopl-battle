using System;
using UnityEngine;

// Token: 0x020000E6 RID: 230
[Serializable]
public struct Sound
{
	// Token: 0x04000ABF RID: 2751
	public string name;

	// Token: 0x04000AC0 RID: 2752
	public AudioClip clip;

	// Token: 0x04000AC1 RID: 2753
	[Range(0f, 1f)]
	public float volume;

	// Token: 0x04000AC2 RID: 2754
	[Range(0.1f, 3f)]
	public float pitch;

	// Token: 0x04000AC3 RID: 2755
	public bool loop;

	// Token: 0x04000AC4 RID: 2756
	public bool fadeLoop;

	// Token: 0x04000AC5 RID: 2757
	[HideInInspector]
	public AudioSource source;
}
