using System;
using UnityEngine;

// Token: 0x020000F1 RID: 241
public interface IAbilitySelectList
{
	// Token: 0x060008E1 RID: 2273
	void SetPlayer(int id);

	// Token: 0x060008E2 RID: 2274
	int GetPlayerId();

	// Token: 0x060008E3 RID: 2275
	void Init(int playerId);

	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x060008E4 RID: 2276
	RectTransform trans { get; }
}
