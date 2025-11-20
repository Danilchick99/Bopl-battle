using System;
using TMPro;
using UnityEngine;

// Token: 0x02000011 RID: 17
public class ErrorHandlingTextDisconnect : MonoBehaviour
{
	// Token: 0x06000071 RID: 113 RVA: 0x00007BF2 File Offset: 0x00005DF2
	private void Awake()
	{
		this.text = base.GetComponent<TextMeshProUGUI>();
		this.setText = true;
	}

	// Token: 0x06000072 RID: 114 RVA: 0x00007C08 File Offset: 0x00005E08
	private void Start()
	{
		if (!this.setText)
		{
			return;
		}
		if (Host.disconnectedPlayerId != -1)
		{
			this.text.enabled = true;
			this.text.UpdateFontAsset();
			if (Settings.Get().Hide == 0)
			{
				this.text.SetText("game stopped: " + Host.disconnectedPlayerName + " was disconnected", true);
			}
			else
			{
				this.text.SetText("game stopped: player " + Host.disconnectedPlayerId.ToString() + " was disconnected", true);
			}
		}
		else
		{
			this.text.enabled = false;
		}
		Host.disconnectedPlayerId = -1;
		Host.disconnectedPlayerName = null;
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00007CAA File Offset: 0x00005EAA
	public static void SetMainMenuLogMessage(string msg)
	{
		ErrorHandlingTextDisconnect.message = msg;
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00007CB2 File Offset: 0x00005EB2
	private void Update()
	{
		if (ErrorHandlingTextDisconnect.message != null)
		{
			this.text.enabled = true;
			this.text.UpdateFontAsset();
			this.text.SetText(ErrorHandlingTextDisconnect.message, true);
			ErrorHandlingTextDisconnect.message = null;
		}
	}

	// Token: 0x040000DC RID: 220
	private TextMeshProUGUI text;

	// Token: 0x040000DD RID: 221
	private bool setText;

	// Token: 0x040000DE RID: 222
	private static string message;
}
