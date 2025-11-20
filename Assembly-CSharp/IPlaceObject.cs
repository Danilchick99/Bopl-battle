using System;
using UnityEngine;

// Token: 0x020000AB RID: 171
public interface IPlaceObject
{
	// Token: 0x06000669 RID: 1641
	GameObject Place(int playerId, StickyRoundedRectangle ground);

	// Token: 0x0600066A RID: 1642
	AbilityExitInfo ModifyExitInfo(AbilityExitInfo info);
}
