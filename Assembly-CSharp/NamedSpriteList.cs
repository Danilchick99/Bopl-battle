using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200011C RID: 284
[CreateAssetMenu(fileName = "SpriteList", menuName = "Custom/SpriteList", order = 1)]
public class NamedSpriteList : ScriptableObject
{
	// Token: 0x06000A1C RID: 2588 RVA: 0x00062B8C File Offset: 0x00060D8C
	public Sprite FindSprite(string name)
	{
		return this.sprites.Find((NamedSprite x) => x.name == name).sprite;
	}

	// Token: 0x06000A1D RID: 2589 RVA: 0x00062BC4 File Offset: 0x00060DC4
	public int IndexOf(string name)
	{
		for (int i = 0; i < this.sprites.Count; i++)
		{
			if (this.sprites[i].name == name)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000A1E RID: 2590 RVA: 0x00062C04 File Offset: 0x00060E04
	public int IndexOf(Sprite sprite)
	{
		for (int i = 0; i < this.sprites.Count; i++)
		{
			if (this.sprites[i].sprite == sprite)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000A1F RID: 2591 RVA: 0x00062C43 File Offset: 0x00060E43
	public Sprite GetSprite(int index)
	{
		return this.sprites[index].sprite;
	}

	// Token: 0x04000CA2 RID: 3234
	[SerializeField]
	public List<NamedSprite> sprites;
}
