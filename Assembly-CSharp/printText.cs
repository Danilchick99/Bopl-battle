using System;
using TMPro;
using UnityEngine;

// Token: 0x02000025 RID: 37
public class printText : MonoBehaviour
{
	// Token: 0x06000111 RID: 273 RVA: 0x0000C7A2 File Offset: 0x0000A9A2
	private void Awake()
	{
		Constants.version = base.GetComponent<TextMeshProUGUI>().text;
	}

	// Token: 0x06000112 RID: 274 RVA: 0x0000C7B4 File Offset: 0x0000A9B4
	private void Start()
	{
		TextMeshProUGUI component = base.GetComponent<TextMeshProUGUI>();
		MonoBehaviour.print("entered Main menu on patch:" + component.text);
	}
}
