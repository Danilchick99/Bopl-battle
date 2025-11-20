using System;
using UnityEngine;

// Token: 0x02000140 RID: 320
public class CanSelfDestruct : MonoBehaviour
{
	// Token: 0x06000B28 RID: 2856 RVA: 0x0006AC60 File Offset: 0x00068E60
	public void Update()
	{
		if (this.KillAfterOneFrame)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		this.timePassed += Time.deltaTime;
		if (this.timePassed > this.lifeSpan)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06000B29 RID: 2857 RVA: 0x0006ACAC File Offset: 0x00068EAC
	public void SelfDestruct()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x04000DF3 RID: 3571
	public bool TimeBasedSelfDestruct;

	// Token: 0x04000DF4 RID: 3572
	public float lifeSpan;

	// Token: 0x04000DF5 RID: 3573
	public bool KillAfterOneFrame;

	// Token: 0x04000DF6 RID: 3574
	private float timePassed;
}
