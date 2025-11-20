using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000107 RID: 263
public class CircleBG : MonoBehaviour
{
	// Token: 0x06000991 RID: 2449 RVA: 0x0005F790 File Offset: 0x0005D990
	private void Awake()
	{
		this.circles = base.GetComponent<Image>();
		this.main = Camera.main;
		Material material = new Material(this.circles.material);
		this.circles.material = material;
	}

	// Token: 0x06000992 RID: 2450 RVA: 0x0005F7D4 File Offset: 0x0005D9D4
	private void Update()
	{
		CircleBG.TimeSpentInMenus += Time.deltaTime;
		this.circles.material.SetFloat("_TimeInMenus", CircleBG.TimeSpentInMenus);
		this.circles.material.SetFloat("_xScale", base.transform.localScale.x);
		float aspect = this.main.aspect;
	}

	// Token: 0x04000C10 RID: 3088
	public static float TimeSpentInMenus;

	// Token: 0x04000C11 RID: 3089
	private Image circles;

	// Token: 0x04000C12 RID: 3090
	private Camera main;

	// Token: 0x04000C13 RID: 3091
	private Material matCopy;
}
