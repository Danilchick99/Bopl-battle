using System;
using UnityEngine;

// Token: 0x0200014E RID: 334
public class LerpToPos : MonoBehaviour
{
	// Token: 0x06000BC2 RID: 3010 RVA: 0x0006DB7F File Offset: 0x0006BD7F
	private void Awake()
	{
		this.idHolder = base.GetComponent<IPlayerIdHolder>();
	}

	// Token: 0x06000BC3 RID: 3011 RVA: 0x0006DB8D File Offset: 0x0006BD8D
	private void Start()
	{
		this.moveTowardsPos = false;
		this.timePassed = 0f;
		this.origin = base.transform.localPosition;
	}

	// Token: 0x06000BC4 RID: 3012 RVA: 0x0006DBB4 File Offset: 0x0006BDB4
	private void Update()
	{
		this.timePassed += GameTime.DeltaTime(this.idHolder);
		if (this.moveTowardsPos)
		{
			float x = Mathf.Lerp(this.origin.x, this.deltaPosition.x, Mathf.Min(this.timePassed / this.SecondsUntilArrival, 1f));
			float y = Mathf.Lerp(this.origin.y, this.deltaPosition.y, Mathf.Min(this.timePassed / this.SecondsUntilArrival, 1f));
			base.transform.localPosition = new Vector3(x, y, base.transform.localPosition.z);
			return;
		}
		this.timePassed = 0f;
	}

	// Token: 0x06000BC5 RID: 3013 RVA: 0x0006DC78 File Offset: 0x0006BE78
	public void resetPosition()
	{
		this.timePassed = 0f;
		base.transform.localPosition = this.origin;
		this.moveTowardsPos = false;
	}

	// Token: 0x06000BC6 RID: 3014 RVA: 0x0006DC9D File Offset: 0x0006BE9D
	public void setMoveTowardsPos(bool moveTowardsPos)
	{
		this.moveTowardsPos = moveTowardsPos;
	}

	// Token: 0x06000BC7 RID: 3015 RVA: 0x0006DCA6 File Offset: 0x0006BEA6
	private bool hasArrived()
	{
		return Vector3.Distance(base.transform.localPosition, this.deltaPosition) < 0.001f;
	}

	// Token: 0x06000BC8 RID: 3016 RVA: 0x0006DCC5 File Offset: 0x0006BEC5
	private bool isAtOrigin()
	{
		return Vector3.Distance(base.transform.localPosition, this.origin) < 0.001f;
	}

	// Token: 0x04000E3D RID: 3645
	public Vector3 deltaPosition;

	// Token: 0x04000E3E RID: 3646
	private Vector3 origin;

	// Token: 0x04000E3F RID: 3647
	public float SecondsUntilArrival;

	// Token: 0x04000E40 RID: 3648
	private bool moveTowardsPos;

	// Token: 0x04000E41 RID: 3649
	private float timePassed;

	// Token: 0x04000E42 RID: 3650
	private IPlayerIdHolder idHolder;
}
