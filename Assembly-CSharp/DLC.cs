using System;
using Steamworks;

// Token: 0x02000133 RID: 307
public class DLC
{
	// Token: 0x06000AAE RID: 2734 RVA: 0x00066926 File Offset: 0x00064B26
	public bool HasDLC()
	{
		return SteamClient.AppId == 1686940U;
	}

	// Token: 0x04000D78 RID: 3448
	private const uint aid = 843470U;
}
