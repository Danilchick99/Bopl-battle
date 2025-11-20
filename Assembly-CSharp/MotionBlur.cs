using System;
using UnityEngine;

// Token: 0x0200014F RID: 335
public class MotionBlur : MonoBehaviour
{
	// Token: 0x06000BCA RID: 3018 RVA: 0x0006DCEC File Offset: 0x0006BEEC
	private void Start()
	{
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<BoplBody>();
		if (this.body == null)
		{
			this.body = base.GetComponentInParent<BoplBody>();
		}
	}

	// Token: 0x06000BCB RID: 3019 RVA: 0x0006DD20 File Offset: 0x0006BF20
	private void Update()
	{
		Color value = new Color(this.clampFrom0to1((float)this.body.velocity.x), this.clampFrom0to1((float)this.body.velocity.y), this.clampFrom0to1(0f), 1f);
		this.spriteRen.material.SetColor("_Velocity", value);
	}

	// Token: 0x06000BCC RID: 3020 RVA: 0x0006DD92 File Offset: 0x0006BF92
	private float clampFrom0to1(float input)
	{
		return (input + MotionBlur.SpeedRange) / (2f * MotionBlur.SpeedRange);
	}

	// Token: 0x04000E43 RID: 3651
	private SpriteRenderer spriteRen;

	// Token: 0x04000E44 RID: 3652
	private BoplBody body;

	// Token: 0x04000E45 RID: 3653
	private static float SpeedRange = 300f;
}
