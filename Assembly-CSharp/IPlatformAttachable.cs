using System;
using BoplFixedMath;

// Token: 0x020000AC RID: 172
public interface IPlatformAttachable
{
	// Token: 0x17000077 RID: 119
	// (get) Token: 0x0600066B RID: 1643
	Fix SurfaceOffset { get; }

	// Token: 0x17000078 RID: 120
	// (get) Token: 0x0600066C RID: 1644
	Fix LocalPlatformPosition { get; }

	// Token: 0x0600066D RID: 1645
	void RepositionOnParent();
}
