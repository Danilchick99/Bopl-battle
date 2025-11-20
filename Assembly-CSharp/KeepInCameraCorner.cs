using System;
using UnityEngine;

// Token: 0x0200001C RID: 28
public class KeepInCameraCorner : MonoBehaviour
{
	// Token: 0x060000CB RID: 203 RVA: 0x000095F7 File Offset: 0x000077F7
	private void Awake()
	{
		this.main = Camera.main;
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00009604 File Offset: 0x00007804
	private void Update()
	{
		float num = this.main.orthographicSize * this.main.aspect;
		Vector3 position = base.transform.position;
		position.x = num + this.main.transform.position.x;
		base.transform.position = position;
	}

	// Token: 0x04000131 RID: 305
	private Camera main;
}
