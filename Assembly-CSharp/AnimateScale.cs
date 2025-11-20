using System;
using UnityEngine;

// Token: 0x020000F7 RID: 247
public class AnimateScale : MonoBehaviour
{
	// Token: 0x06000910 RID: 2320 RVA: 0x0005B49C File Offset: 0x0005969C
	private void Start()
	{
	}

	// Token: 0x06000911 RID: 2321 RVA: 0x0005B49E File Offset: 0x0005969E
	private void Awake()
	{
		this.origScale = base.transform.localScale;
		this.time = 0f;
	}

	// Token: 0x06000912 RID: 2322 RVA: 0x0005B4BC File Offset: 0x000596BC
	public void SetOrigScale(Vector3 origScale)
	{
		this.origScale = origScale;
	}

	// Token: 0x06000913 RID: 2323 RVA: 0x0005B4C8 File Offset: 0x000596C8
	private void Update()
	{
		this.time += Time.deltaTime;
		base.transform.localScale = new Vector3(this.origScale.x * this.ScaleX.Evaluate(this.time * this.timeScale), this.origScale.y * this.ScaleY.Evaluate(this.time * this.timeScale), this.origScale.z);
	}

	// Token: 0x04000B56 RID: 2902
	public AnimationCurve ScaleX;

	// Token: 0x04000B57 RID: 2903
	public AnimationCurve ScaleY;

	// Token: 0x04000B58 RID: 2904
	public float timeScale = 1f;

	// Token: 0x04000B59 RID: 2905
	private Vector3 origScale;

	// Token: 0x04000B5A RID: 2906
	private float time;
}
