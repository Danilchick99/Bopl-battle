using System;
using UnityEngine;

// Token: 0x0200013C RID: 316
public class WriteScaleToShader : MonoBehaviour
{
	// Token: 0x06000B0C RID: 2828 RVA: 0x0006A0C7 File Offset: 0x000682C7
	private void Awake()
	{
		this.spriteRen = base.GetComponent<SpriteRenderer>();
	}

	// Token: 0x06000B0D RID: 2829 RVA: 0x0006A0D5 File Offset: 0x000682D5
	private void Start()
	{
	}

	// Token: 0x06000B0E RID: 2830 RVA: 0x0006A0D7 File Offset: 0x000682D7
	private void Update()
	{
		this.spriteRen.material.SetFloat("_Scale", base.transform.localScale.x);
	}

	// Token: 0x06000B0F RID: 2831 RVA: 0x0006A0FE File Offset: 0x000682FE
	private void OnDrawGizmos()
	{
	}

	// Token: 0x04000DCE RID: 3534
	private SpriteRenderer spriteRen;
}
