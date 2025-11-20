using System;
using UnityEngine;

// Token: 0x0200015F RID: 351
public class VaryScaleWithWorldPos : MonoBehaviour
{
	// Token: 0x06000C1F RID: 3103 RVA: 0x0006F12C File Offset: 0x0006D32C
	private void Start()
	{
		this.scaleOrigin = base.transform.localScale;
	}

	// Token: 0x06000C20 RID: 3104 RVA: 0x0006F140 File Offset: 0x0006D340
	private void Update()
	{
		Vector3 localScale = base.transform.localScale;
		localScale.y = this.scaleOrigin.y + Mathf.Sin(base.transform.position.x + this.offset.x) * this.xStrength + Mathf.Sin(base.transform.position.y + this.offset.y) * this.yStrength;
		base.transform.localScale = localScale;
	}

	// Token: 0x04000E82 RID: 3714
	public float yStrength;

	// Token: 0x04000E83 RID: 3715
	public float xStrength;

	// Token: 0x04000E84 RID: 3716
	public Vector2 offset;

	// Token: 0x04000E85 RID: 3717
	private Vector3 scaleOrigin;
}
