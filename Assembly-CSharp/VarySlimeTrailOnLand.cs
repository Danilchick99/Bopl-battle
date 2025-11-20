using System;
using UnityEngine;

// Token: 0x02000139 RID: 313
[RequireComponent(typeof(PlayerPhysics))]
public class VarySlimeTrailOnLand : MonoBehaviour
{
	// Token: 0x06000AFB RID: 2811 RVA: 0x0006945C File Offset: 0x0006765C
	private void Awake()
	{
		this.physics = base.GetComponent<PlayerPhysics>();
		this.physics.OnAttachedToGround -= this.changeOffset;
		this.physics.OnAttachedToGround += this.changeOffset;
		this.slimeTrail.offset = -base.transform.position + Vector2.one * 3.1415927f * 0.5f;
	}

	// Token: 0x06000AFC RID: 2812 RVA: 0x000694E1 File Offset: 0x000676E1
	private void changeOffset(RaycastInformation hit)
	{
		this.slimeTrail.offset = -base.transform.position + Vector2.one * 3.1415927f * 0.5f;
	}

	// Token: 0x04000DB1 RID: 3505
	[SerializeField]
	private VaryScaleWithWorldPos slimeTrail;

	// Token: 0x04000DB2 RID: 3506
	private PlayerPhysics physics;
}
