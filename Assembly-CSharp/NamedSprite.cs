using System;
using UnityEngine;

// Token: 0x0200011B RID: 283
[Serializable]
public struct NamedSprite
{
	// Token: 0x06000A1A RID: 2586 RVA: 0x00062B4C File Offset: 0x00060D4C
	public NamedSprite(string name, Sprite sprite, GameObject go, bool isOffensiveAbility)
	{
		this.name = name;
		this.sprite = sprite;
		this.associatedGameObject = go;
		this.isOffensiveAbility = isOffensiveAbility;
	}

	// Token: 0x06000A1B RID: 2587 RVA: 0x00062B6B File Offset: 0x00060D6B
	public NamedSprite(string name, Sprite sprite, bool isOffensiveAbility)
	{
		this.name = name;
		this.sprite = sprite;
		this.associatedGameObject = null;
		this.isOffensiveAbility = isOffensiveAbility;
	}

	// Token: 0x04000C9E RID: 3230
	public string name;

	// Token: 0x04000C9F RID: 3231
	public Sprite sprite;

	// Token: 0x04000CA0 RID: 3232
	public GameObject associatedGameObject;

	// Token: 0x04000CA1 RID: 3233
	public bool isOffensiveAbility;
}
