using System;
using UnityEngine;

// Token: 0x020000AD RID: 173
public interface IPlayerIdHolder
{
	// Token: 0x0600066E RID: 1646
	void SetPlayerId(int id);

	// Token: 0x0600066F RID: 1647
	int GetPlayerId();

	// Token: 0x06000670 RID: 1648
	Material GetPlayerMaterial();
}
