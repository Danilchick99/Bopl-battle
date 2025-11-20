using System;
using UnityEngine;

// Token: 0x020000FA RID: 250
public class AudioChanger : MonoBehaviour
{
	// Token: 0x0600091D RID: 2333 RVA: 0x0005B6E7 File Offset: 0x000598E7
	public void UpdateSfxVolume()
	{
		AudioManager.Get().ReInitializeSfx();
		AudioManager.Get().Play("arrowShoot");
	}

	// Token: 0x0600091E RID: 2334 RVA: 0x0005B702 File Offset: 0x00059902
	public void UpdateMusicVolume()
	{
		AudioManager.Get().UpdateMusicMasterVolume();
	}
}
