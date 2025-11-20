using System;
using UnityEngine;

// Token: 0x0200008B RID: 139
public class AnimateIn : MonoBehaviour
{
	// Token: 0x06000579 RID: 1401 RVA: 0x0003EF0B File Offset: 0x0003D10B
	private void Awake()
	{
		this.origPos = base.transform.position;
		base.transform.position = this.StartPosition;
	}

	// Token: 0x0600057A RID: 1402 RVA: 0x0003EF3C File Offset: 0x0003D13C
	private void Update()
	{
		float num = Mathf.Max(Time.timeSinceLevelLoad - this.delay, 0f);
		if (num < this.Animation01.keys[this.Animation01.keys.Length - 1].time)
		{
			float t = this.Animation01.Evaluate(num);
			base.transform.position = Vector2.LerpUnclamped(this.StartPosition, this.origPos, t);
			return;
		}
		if (this.LoopAnimation01.keys.Length != 0)
		{
			float t2 = this.LoopAnimation01.Evaluate(num - this.Animation01.keys[this.Animation01.keys.Length - 1].time);
			base.transform.position = Vector2.LerpUnclamped(this.origPos, this.LoopPosition, t2);
			return;
		}
		base.enabled = false;
	}

	// Token: 0x0600057B RID: 1403 RVA: 0x0003F024 File Offset: 0x0003D224
	private void OnDrawGizmos()
	{
		Gizmos.DrawLine(this.StartPosition, base.transform.position);
		if (this.LoopAnimation01.keys.Length != 0)
		{
			Gizmos.DrawLine(this.LoopPosition, base.transform.position);
		}
	}

	// Token: 0x040006ED RID: 1773
	public AnimationCurve Animation01;

	// Token: 0x040006EE RID: 1774
	public Vector2 StartPosition;

	// Token: 0x040006EF RID: 1775
	public float delay;

	// Token: 0x040006F0 RID: 1776
	public AnimationCurve LoopAnimation01;

	// Token: 0x040006F1 RID: 1777
	public Vector2 LoopPosition;

	// Token: 0x040006F2 RID: 1778
	private Vector2 origPos;
}
