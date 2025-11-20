using System;
using UnityEngine;

// Token: 0x0200010B RID: 267
public class Diagonal : MonoBehaviour
{
	// Token: 0x060009A1 RID: 2465 RVA: 0x0005FB10 File Offset: 0x0005DD10
	private void Awake()
	{
		this.AspRatio = (float)(Screen.width / Screen.height);
		base.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2((float)Screen.height, (float)Screen.width) * 180f / 3.1415927f);
	}

	// Token: 0x060009A2 RID: 2466 RVA: 0x0005FB66 File Offset: 0x0005DD66
	private void Start()
	{
	}

	// Token: 0x060009A3 RID: 2467 RVA: 0x0005FB68 File Offset: 0x0005DD68
	private void Update()
	{
	}

	// Token: 0x04000C19 RID: 3097
	private float AspRatio;
}
