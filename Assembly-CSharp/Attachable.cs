using System;
using UnityEngine;

// Token: 0x0200008F RID: 143
public class Attachable : MonoBehaviour
{
	// Token: 0x0600058C RID: 1420 RVA: 0x0003F4C6 File Offset: 0x0003D6C6
	private void OnDestroy()
	{
		if (!this.closingApplication)
		{
			base.transform.DetachChildren();
		}
	}

	// Token: 0x0600058D RID: 1421 RVA: 0x0003F4DB File Offset: 0x0003D6DB
	private void OnApplicationQuit()
	{
		this.closingApplication = true;
	}

	// Token: 0x04000705 RID: 1797
	private bool closingApplication;
}
