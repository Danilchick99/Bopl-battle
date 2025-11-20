using System;
using UnityEngine;

// Token: 0x02000153 RID: 339
public class NullifyParentRotation : MonoBehaviour
{
	// Token: 0x06000BD9 RID: 3033 RVA: 0x0006DF08 File Offset: 0x0006C108
	private void Awake()
	{
	}

	// Token: 0x06000BDA RID: 3034 RVA: 0x0006DF0C File Offset: 0x0006C10C
	private void LateUpdate()
	{
		base.transform.localRotation = Quaternion.Euler(-base.transform.parent.localRotation.eulerAngles);
	}

	// Token: 0x04000E4A RID: 3658
	private Quaternion rotation;
}
