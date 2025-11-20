using System;
using UnityEngine;

// Token: 0x02000156 RID: 342
public class PlaySound : MonoBehaviour
{
	// Token: 0x06000BE4 RID: 3044 RVA: 0x0006E401 File Offset: 0x0006C601
	private void Start()
	{
		if (this.soundName != null)
		{
			if (this.playWithInterrupts)
			{
				AudioManager.Get().PlayPrefixWithInterrupts(this.soundName);
				return;
			}
			AudioManager.Get().Play(this.soundName);
		}
	}

	// Token: 0x04000E5D RID: 3677
	public string soundName;

	// Token: 0x04000E5E RID: 3678
	public bool playWithInterrupts;
}
