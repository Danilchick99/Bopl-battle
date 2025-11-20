using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200010A RID: 266
public class ColourCharacter : MonoBehaviour
{
	// Token: 0x0600099F RID: 2463 RVA: 0x0005FA90 File Offset: 0x0005DC90
	private void Start()
	{
		List<Player> list = PlayerHandler.Get().PlayerList();
		if (list.Count <= this.placing)
		{
			base.transform.parent.gameObject.SetActive(false);
			this.correspondingRipple.gameObject.SetActive(false);
			return;
		}
		Graphic component = base.GetComponent<Image>();
		list.Sort(new WinnerDecider());
		component.material = list[this.placing].Color;
	}

	// Token: 0x04000C17 RID: 3095
	public int placing;

	// Token: 0x04000C18 RID: 3096
	public GameObject correspondingRipple;
}
