using System;
using UnityEngine;

// Token: 0x02000142 RID: 322
public class DontDestroyOnLoad : MonoBehaviour
{
	// Token: 0x06000B31 RID: 2865 RVA: 0x0006AD21 File Offset: 0x00068F21
	private void Start()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}
}
