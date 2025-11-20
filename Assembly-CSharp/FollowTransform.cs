using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000146 RID: 326
public class FollowTransform : MonoBehaviour
{
	// Token: 0x06000B7D RID: 2941 RVA: 0x0006C59E File Offset: 0x0006A79E
	private void Start()
	{
		if (!this.initializedPosition)
		{
			this.Init();
		}
	}

	// Token: 0x06000B7E RID: 2942 RVA: 0x0006C5AE File Offset: 0x0006A7AE
	public void Init()
	{
		this.PositionOffset = base.transform.localPosition;
		this.AlignPositionInstantly();
		this.initializedPosition = true;
	}

	// Token: 0x06000B7F RID: 2943 RVA: 0x0006C5CE File Offset: 0x0006A7CE
	private void Awake()
	{
		this.Renderers = new List<Renderer>();
		this.body = base.GetComponent<Rigidbody2D>();
		base.GetComponentsInChildren<Renderer>(this.Renderers);
	}

	// Token: 0x06000B80 RID: 2944 RVA: 0x0006C5F3 File Offset: 0x0006A7F3
	private void LateUpdate()
	{
		this.AlignPosition();
	}

	// Token: 0x06000B81 RID: 2945 RVA: 0x0006C5FC File Offset: 0x0006A7FC
	public void AlignPositionInstantly()
	{
		if (this.Leader != null)
		{
			base.transform.position = this.Leader.position + this.PositionOffset;
			if (this.body != null)
			{
				this.body.position = base.transform.position;
			}
		}
	}

	// Token: 0x06000B82 RID: 2946 RVA: 0x0006C664 File Offset: 0x0006A864
	public void AlignPosition()
	{
		if (this.Leader != null)
		{
			if (this.body != null)
			{
				this.body.MovePosition(this.Leader.position + this.PositionOffset);
			}
			else
			{
				base.transform.position = this.Leader.position + this.PositionOffset;
			}
			if (this.DisableRenderersWhenLeaderIsInactive && this.Renderers.Count >= 1)
			{
				for (int i = 0; i < this.Renderers.Count; i++)
				{
					this.Renderers[i].enabled = this.Leader.gameObject.activeInHierarchy;
				}
				return;
			}
		}
		else if (this.DestroyWhenLeaderIsDestroyed)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04000E07 RID: 3591
	public Transform Leader;

	// Token: 0x04000E08 RID: 3592
	public bool DestroyWhenLeaderIsDestroyed;

	// Token: 0x04000E09 RID: 3593
	public bool DisableRenderersWhenLeaderIsInactive;

	// Token: 0x04000E0A RID: 3594
	private List<Renderer> Renderers;

	// Token: 0x04000E0B RID: 3595
	private Rigidbody2D body;

	// Token: 0x04000E0C RID: 3596
	private Vector3 PositionOffset;

	// Token: 0x04000E0D RID: 3597
	private bool initializedPosition;
}
