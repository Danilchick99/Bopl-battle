using System;
using UnityEngine;

// Token: 0x02000144 RID: 324
public class FlippingTransform : MonoBehaviour
{
	// Token: 0x06000B76 RID: 2934 RVA: 0x0006C354 File Offset: 0x0006A554
	public void alignTransform(bool facingRight)
	{
		this.isFacingRight = facingRight;
		base.transform.localScale = (facingRight ? this.faceRight : this.faceLeft);
	}

	// Token: 0x06000B77 RID: 2935 RVA: 0x0006C379 File Offset: 0x0006A579
	public void flipFacing()
	{
		base.transform.localScale = (this.isFacingRight ? this.faceLeft : this.faceRight);
		this.isFacingRight = !this.isFacingRight;
	}

	// Token: 0x06000B78 RID: 2936 RVA: 0x0006C3AB File Offset: 0x0006A5AB
	public bool facingRight()
	{
		return this.isFacingRight;
	}

	// Token: 0x04000DF9 RID: 3577
	private readonly Vector3 faceRight = new Vector3(1f, 1f, 1f);

	// Token: 0x04000DFA RID: 3578
	private readonly Vector3 faceLeft = new Vector3(-1f, 1f, 1f);

	// Token: 0x04000DFB RID: 3579
	private bool isFacingRight = true;
}
