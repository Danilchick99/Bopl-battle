using System;
using UnityEngine;

// Token: 0x0200002A RID: 42
public class ScaleBGBasedOnScreenRes : MonoBehaviour
{
	// Token: 0x06000138 RID: 312 RVA: 0x0000E20D File Offset: 0x0000C40D
	private void Awake()
	{
		this.main = Camera.main;
		this.UpdateResolution();
	}

	// Token: 0x06000139 RID: 313 RVA: 0x0000E220 File Offset: 0x0000C420
	private void Start()
	{
		this.UpdateResolution();
	}

	// Token: 0x0600013A RID: 314 RVA: 0x0000E228 File Offset: 0x0000C428
	public void UpdateResolution()
	{
		if (this.main != null)
		{
			if (this.main.aspect > this.maxAspRatio)
			{
				base.transform.localScale = new Vector3(this.scaleX, 1f, 1f);
				return;
			}
			base.transform.localScale = Vector3.one;
		}
	}

	// Token: 0x040001FD RID: 509
	private float maxAspRatio = 1.8f;

	// Token: 0x040001FE RID: 510
	public float scaleX = 1.2f;

	// Token: 0x040001FF RID: 511
	private Camera main;
}
