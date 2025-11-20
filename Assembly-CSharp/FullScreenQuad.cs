using System;
using UnityEngine;

// Token: 0x02000147 RID: 327
public class FullScreenQuad : MonoBehaviour
{
	// Token: 0x06000B84 RID: 2948 RVA: 0x0006C742 File Offset: 0x0006A942
	private void Awake()
	{
		this.mainCamera = Camera.main;
		this.UpdateSize();
		base.transform.position = Vector3.zero;
	}

	// Token: 0x06000B85 RID: 2949 RVA: 0x0006C768 File Offset: 0x0006A968
	private void UpdateSize()
	{
		float num = this.mainCamera.orthographicSize * 2f;
		float num2 = num * this.mainCamera.aspect;
		base.transform.localScale = new Vector3(num2 / this.spriteWidth, num / this.spriteHeight, 1f);
	}

	// Token: 0x06000B86 RID: 2950 RVA: 0x0006C7BC File Offset: 0x0006A9BC
	private void LateUpdate()
	{
		if (this.followMainCamera)
		{
			base.transform.position = new Vector3(this.mainCamera.transform.position.x, this.mainCamera.transform.position.y, base.transform.position.z);
		}
		this.UpdateSize();
	}

	// Token: 0x04000E0E RID: 3598
	public float spriteWidth = 2f;

	// Token: 0x04000E0F RID: 3599
	public float spriteHeight = 2f;

	// Token: 0x04000E10 RID: 3600
	public bool followMainCamera;

	// Token: 0x04000E11 RID: 3601
	private Camera mainCamera;
}
