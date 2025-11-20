using System;
using TMPro;
using UnityEngine;

// Token: 0x02000167 RID: 359
public class ShowTextIfLobbyEmpty : MonoBehaviour
{
	// Token: 0x06000C52 RID: 3154 RVA: 0x000741B3 File Offset: 0x000723B3
	private void Update()
	{
		this.text.enabled = (SteamManager.instance != null && SteamManager.instance.connectedPlayers.Count < 1);
	}

	// Token: 0x04000ECA RID: 3786
	public TextMeshProUGUI text;
}
