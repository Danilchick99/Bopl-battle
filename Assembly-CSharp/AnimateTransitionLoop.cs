using System;
using UnityEngine;

// Token: 0x020000F9 RID: 249
public class AnimateTransitionLoop : MonoBehaviour
{
	// Token: 0x0600091B RID: 2331 RVA: 0x0005B6B2 File Offset: 0x000598B2
	private void Start()
	{
		base.GetComponent<SpriteAnimator>().beginAnimThenPlayAnim(this.data.GetAnimation("start"), this.data.GetAnimation("loop"));
	}

	// Token: 0x04000B61 RID: 2913
	public AnimationData data;
}
