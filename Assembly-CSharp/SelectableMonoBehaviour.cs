using System;
using TMPro;
using UnityEngine;

// Token: 0x020000FF RID: 255
public class SelectableMonoBehaviour : MonoBehaviour
{
	// Token: 0x0600092B RID: 2347 RVA: 0x0005B823 File Offset: 0x00059A23
	public virtual void Activate()
	{
		base.enabled = true;
	}

	// Token: 0x0600092C RID: 2348 RVA: 0x0005B82C File Offset: 0x00059A2C
	public virtual void DeActivate()
	{
		base.enabled = false;
	}

	// Token: 0x0600092D RID: 2349 RVA: 0x0005B835 File Offset: 0x00059A35
	public virtual void Move(bool goRight)
	{
	}

	// Token: 0x0600092E RID: 2350 RVA: 0x0005B837 File Offset: 0x00059A37
	public virtual void Select(int index)
	{
	}

	// Token: 0x0600092F RID: 2351 RVA: 0x0005B839 File Offset: 0x00059A39
	public virtual void UpdatePlayerInit(ref PlayerInit init, int index)
	{
	}

	// Token: 0x06000930 RID: 2352 RVA: 0x0005B83B File Offset: 0x00059A3B
	public virtual void SetToPlayerChoices(Player player, int index)
	{
	}

	// Token: 0x04000B7A RID: 2938
	[HideInInspector]
	public bool Skip;

	// Token: 0x04000B7B RID: 2939
	public TextMeshProUGUI text;
}
