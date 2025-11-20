using System;
using UnityEngine;

// Token: 0x0200002E RID: 46
[Serializable]
public struct SpriteFrame
{
	// Token: 0x06000151 RID: 337 RVA: 0x0000EEB7 File Offset: 0x0000D0B7
	public SpriteFrame(Sprite sprite, int frameDuration)
	{
		this.sprite = sprite;
		this.frameDuration = frameDuration;
	}

	// Token: 0x04000217 RID: 535
	public Sprite sprite;

	// Token: 0x04000218 RID: 536
	public int frameDuration;
}
