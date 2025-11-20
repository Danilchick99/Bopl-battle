using System;
using UnityEngine;

// Token: 0x02000029 RID: 41
public class ScaleBasedOnCameraWidth : MonoBehaviour
{
	// Token: 0x06000135 RID: 309 RVA: 0x0000E152 File Offset: 0x0000C352
	private void Start()
	{
		this.main = Camera.main;
	}

	// Token: 0x06000136 RID: 310 RVA: 0x0000E160 File Offset: 0x0000C360
	private void Update()
	{
		if (this.main != null)
		{
			float aspect = this.main.aspect;
			float num = Mathf.Lerp(this.min, this.max, aspect * this.scaleSpeed);
			base.transform.localScale = new Vector3(this.baseSize + num, base.transform.localScale.y, base.transform.localScale.z);
		}
	}

	// Token: 0x040001F8 RID: 504
	public float min = 1.3f;

	// Token: 0x040001F9 RID: 505
	public float max = 2f;

	// Token: 0x040001FA RID: 506
	public float scaleSpeed = 0.7f;

	// Token: 0x040001FB RID: 507
	public float baseSize = 1.3f;

	// Token: 0x040001FC RID: 508
	private Camera main;
}
