using System;
using UnityEngine;

// Token: 0x02000090 RID: 144
public struct InterruptableAudio
{
	// Token: 0x0600058F RID: 1423 RVA: 0x0003F4EC File Offset: 0x0003D6EC
	public InterruptableAudio(AudioSource source, int numberOfTimesPlayed, int index)
	{
		this.source = source;
		this.timesPlayed = numberOfTimesPlayed;
		this.index = index;
	}

	// Token: 0x06000590 RID: 1424 RVA: 0x0003F504 File Offset: 0x0003D704
	public void TryPause(bool pause)
	{
		if (this.source != null && this.timesPlayed == AudioManager.Get().TimesSoundsPlayed(this))
		{
			if (pause)
			{
				this.source.Pause();
				return;
			}
			this.source.UnPause();
		}
	}

	// Token: 0x04000706 RID: 1798
	public AudioSource source;

	// Token: 0x04000707 RID: 1799
	public int timesPlayed;

	// Token: 0x04000708 RID: 1800
	public int index;
}
