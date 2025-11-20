using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000D9 RID: 217
public class PlayerStateMeter : MonoBehaviour
{
	// Token: 0x060007F8 RID: 2040 RVA: 0x0005280A File Offset: 0x00050A0A
	private void Start()
	{
		this.text = base.GetComponent<Text>();
		this.playerController = (SlimeController)UnityEngine.Object.FindObjectOfType(typeof(SlimeController));
	}

	// Token: 0x060007F9 RID: 2041 RVA: 0x00052834 File Offset: 0x00050A34
	private void Update()
	{
		if (this.playerController != null)
		{
			this.text.text = this.playerController.getCurrentState().ToString().ToUpper();
		}
	}

	// Token: 0x04000A1F RID: 2591
	private Text text;

	// Token: 0x04000A20 RID: 2592
	private SlimeController playerController;
}
