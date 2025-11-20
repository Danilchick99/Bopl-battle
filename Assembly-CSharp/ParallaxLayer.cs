using System;
using UnityEngine;

// Token: 0x02000154 RID: 340
public class ParallaxLayer : MonoBehaviour
{
	// Token: 0x06000BDC RID: 3036 RVA: 0x0006DF4E File Offset: 0x0006C14E
	private void Start()
	{
		this.mainCamera = Camera.main;
	}

	// Token: 0x06000BDD RID: 3037 RVA: 0x0006DF5B File Offset: 0x0006C15B
	private void LateUpdate()
	{
		base.transform.position = this.mainCamera.transform.position * (1f - Mathf.Max(this.parallaxSpeed, 0.05f));
	}

	// Token: 0x04000E4B RID: 3659
	[Range(0f, 3f)]
	public float parallaxSpeed = 0.5f;

	// Token: 0x04000E4C RID: 3660
	private Camera mainCamera;
}
