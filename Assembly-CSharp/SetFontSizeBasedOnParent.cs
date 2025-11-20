using System;
using TMPro;
using UnityEngine;

// Token: 0x02000165 RID: 357
public class SetFontSizeBasedOnParent : MonoBehaviour
{
	// Token: 0x06000C4B RID: 3147 RVA: 0x000740E3 File Offset: 0x000722E3
	private void Awake()
	{
		this.text = base.GetComponent<TextMeshProUGUI>();
	}

	// Token: 0x06000C4C RID: 3148 RVA: 0x000740F1 File Offset: 0x000722F1
	private void Update()
	{
		if (this.text.fontSize != this.parent.fontSize)
		{
			this.text.fontSize = this.parent.fontSize;
		}
	}

	// Token: 0x04000EC5 RID: 3781
	public TextMeshProUGUI parent;

	// Token: 0x04000EC6 RID: 3782
	private TextMeshProUGUI text;
}
