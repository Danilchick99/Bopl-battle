using System;
using UnityEngine;

// Token: 0x02000145 RID: 325
public class FollowMainCamera : MonoBehaviour
{
	// Token: 0x06000B7A RID: 2938 RVA: 0x0006C402 File Offset: 0x0006A602
	private void Awake()
	{
		this.mainCamera = Camera.main;
		this.thisCamera = base.GetComponent<Camera>();
	}

	// Token: 0x06000B7B RID: 2939 RVA: 0x0006C41C File Offset: 0x0006A61C
	private void LateUpdate()
	{
		Vector3 position = base.transform.position;
		if (this.followX)
		{
			position.x = (this.negateX ? (-this.mainCamera.transform.position.x) : this.mainCamera.transform.position.x);
			position.x *= this.xMultiplier;
			position.x += this.offset.x;
		}
		if (this.followY)
		{
			position.y = (this.negateY ? (-this.mainCamera.transform.position.y) : this.mainCamera.transform.position.y);
			position.y += this.offset.y;
		}
		if (this.followZ)
		{
			position.z = (this.negateZ ? (-this.mainCamera.transform.position.z) : this.mainCamera.transform.position.z);
			position.y += this.offset.y;
		}
		if (this.mimicCameraSize && this.thisCamera)
		{
			this.thisCamera.orthographicSize = this.mainCamera.orthographicSize;
		}
		base.transform.position = position;
	}

	// Token: 0x04000DFC RID: 3580
	public bool followX;

	// Token: 0x04000DFD RID: 3581
	public bool negateX;

	// Token: 0x04000DFE RID: 3582
	public bool followY;

	// Token: 0x04000DFF RID: 3583
	public bool negateY;

	// Token: 0x04000E00 RID: 3584
	public bool followZ;

	// Token: 0x04000E01 RID: 3585
	public bool negateZ;

	// Token: 0x04000E02 RID: 3586
	public bool mimicCameraSize;

	// Token: 0x04000E03 RID: 3587
	public float xMultiplier = 1f;

	// Token: 0x04000E04 RID: 3588
	public Vector3 offset;

	// Token: 0x04000E05 RID: 3589
	private Camera thisCamera;

	// Token: 0x04000E06 RID: 3590
	private Camera mainCamera;
}
