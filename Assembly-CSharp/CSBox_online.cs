using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000094 RID: 148
public class CSBox_online : MonoBehaviour
{
	// Token: 0x060005B6 RID: 1462 RVA: 0x0004078F File Offset: 0x0003E98F
	public void AnimateOut()
	{
		this.animateInOut.AnimateOut();
		this.isVisible = false;
	}

	// Token: 0x060005B7 RID: 1463 RVA: 0x000407A4 File Offset: 0x0003E9A4
	public void Init(SteamConnection targetPlayer)
	{
		if (!this.choosingTextIsVisible)
		{
			this.readyText.AnimateOut();
		}
		this.connectedPlayer = targetPlayer;
		this.choosingTextIsVisible = true;
		if (SteamManager.instance.currentLobby.IsOwnedBy(targetPlayer.id))
		{
			targetPlayer.lobby_team = 0;
		}
		else
		{
			for (byte b = 1; b < 4; b += 1)
			{
				bool flag = false;
				for (int i = 0; i < SteamManager.instance.connectedPlayers.Count; i++)
				{
					SteamConnection steamConnection = SteamManager.instance.connectedPlayers[i];
					flag |= (steamConnection.lobby_team == b);
				}
				if (!flag)
				{
					targetPlayer.lobby_team = b;
					break;
				}
			}
		}
		if (Settings.Get().Hide == 0)
		{
			this.playerNameText.text = targetPlayer.steamName;
		}
		else
		{
			this.playerNameText.text = string.Empty;
		}
		this.isVisible = true;
		this.choosingText.AnimateIn();
		this.animateInOut.AnimateIn();
	}

	// Token: 0x060005B8 RID: 1464 RVA: 0x00040890 File Offset: 0x0003EA90
	private void updatePing()
	{
		int num = (int)(this.connectedPlayer.Ping * 1000f);
		if (this.currentlyDisplayedPing != num)
		{
			this.currentlyDisplayedPing = num;
			this.pingText.text = num.ToString() + "ms";
		}
		this.timeSinceLastPing += Time.deltaTime;
		if (this.timeSinceLastPing < this.TimeSecondsBetweenPings)
		{
			return;
		}
		this.timeSinceLastPing = 0f;
		this.connectedPlayer.SendPing(Time.timeSinceLevelLoad, CSBox_online.ackPingBuffer);
	}

	// Token: 0x060005B9 RID: 1465 RVA: 0x0004091D File Offset: 0x0003EB1D
	private void Awake()
	{
		this.animateInOut = base.GetComponent<AnimateInOutUI>();
	}

	// Token: 0x060005BA RID: 1466 RVA: 0x0004092C File Offset: 0x0003EB2C
	private void Update()
	{
		if (this.connectedPlayer == null || !this.connectedPlayer.Connected)
		{
			if (this.isVisible)
			{
				this.animateInOut.AnimateOut();
				this.isVisible = false;
			}
			this.connectedPlayer = null;
			return;
		}
		if (this.connectedPlayer.lobby_team < 0 || this.connectedPlayer.lobby_color < 0)
		{
			return;
		}
		this.updatePing();
		TeamColor teamColor = this.teamColors.teamColors[(int)this.connectedPlayer.lobby_team];
		Material material = this.characters[0].material;
		if (this.connectedPlayer.lobby_isReady && this.choosingTextIsVisible)
		{
			this.choosingText.AnimateOut();
			this.readyText.AnimateIn();
			this.choosingTextIsVisible = false;
		}
		else if (!this.connectedPlayer.lobby_isReady && !this.choosingTextIsVisible)
		{
			this.choosingText.AnimateOut_reverse();
			this.readyText.AnimateIn_reverse();
			this.choosingTextIsVisible = true;
		}
		for (int i = 0; i < this.playerColors.Length; i++)
		{
			if (this.playerColors[i].colorIndex == this.connectedPlayer.lobby_color)
			{
				material = this.playerColors[i].uiMaterial;
				break;
			}
		}
		for (int j = 0; j < this.textsToColor.Length; j++)
		{
			this.textsToColor[j].color = teamColor.border;
		}
		for (int k = 0; k < this.borderImages.Length; k++)
		{
			this.borderImages[k].color = teamColor.border;
		}
		for (int l = 0; l < this.fillImages.Length; l++)
		{
			this.fillImages[l].color = teamColor.fill;
		}
		for (int m = 0; m < this.characters.Length; m++)
		{
			this.characters[m].material = material;
		}
	}

	// Token: 0x0400073F RID: 1855
	public TextMeshProUGUI[] textsToColor;

	// Token: 0x04000740 RID: 1856
	public Image[] borderImages;

	// Token: 0x04000741 RID: 1857
	public Image[] fillImages;

	// Token: 0x04000742 RID: 1858
	public Image[] characters;

	// Token: 0x04000743 RID: 1859
	[SerializeField]
	private TeamColors teamColors;

	// Token: 0x04000744 RID: 1860
	[SerializeField]
	private PlayerColors playerColors;

	// Token: 0x04000745 RID: 1861
	public SteamConnection connectedPlayer;

	// Token: 0x04000746 RID: 1862
	public AnimateInOutUI choosingText;

	// Token: 0x04000747 RID: 1863
	public AnimateInOutUI readyText;

	// Token: 0x04000748 RID: 1864
	public TextMeshProUGUI pingText;

	// Token: 0x04000749 RID: 1865
	public TextMeshProUGUI playerNameText;

	// Token: 0x0400074A RID: 1866
	private bool choosingTextIsVisible = true;

	// Token: 0x0400074B RID: 1867
	private AnimateInOutUI animateInOut;

	// Token: 0x0400074C RID: 1868
	[HideInInspector]
	public bool isVisible;

	// Token: 0x0400074D RID: 1869
	private int currentlyDisplayedPing;

	// Token: 0x0400074E RID: 1870
	private float timeSinceLastPing;

	// Token: 0x0400074F RID: 1871
	public float TimeSecondsBetweenPings = 0.33f;

	// Token: 0x04000750 RID: 1872
	private static byte[] ackPingBuffer = new byte[6];
}
