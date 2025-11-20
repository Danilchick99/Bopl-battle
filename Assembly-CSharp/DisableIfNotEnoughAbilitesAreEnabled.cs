using System;
using UnityEngine;

// Token: 0x0200010C RID: 268
public class DisableIfNotEnoughAbilitesAreEnabled : MonoBehaviour
{
	// Token: 0x060009A5 RID: 2469 RVA: 0x0005FB72 File Offset: 0x0005DD72
	private void Start()
	{
		if (this.AbilityNumber < Settings.Get().NumberOfAbilities)
		{
			base.gameObject.SetActive(false);
		}
	}

	// Token: 0x04000C1A RID: 3098
	public int AbilityNumber;
}
