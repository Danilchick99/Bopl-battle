using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000F3 RID: 243
public class AbilitySelectWinner : MonoBehaviour, IAbilitySelectList
{
	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x060008F4 RID: 2292 RVA: 0x0005A8E4 File Offset: 0x00058AE4
	public RectTransform trans
	{
		get
		{
			return this.rectTrans;
		}
	}

	// Token: 0x060008F5 RID: 2293 RVA: 0x0005A8EC File Offset: 0x00058AEC
	public void SetCharacterSprite(Sprite sprite)
	{
		this.character.sprite = sprite;
	}

	// Token: 0x060008F6 RID: 2294 RVA: 0x0005A8FA File Offset: 0x00058AFA
	public void Init(int playerId)
	{
		this.SetPlayer(playerId);
	}

	// Token: 0x060008F7 RID: 2295 RVA: 0x0005A904 File Offset: 0x00058B04
	public void SetPlayer(int id)
	{
		this.player = PlayerHandler.Get().GetPlayer(id);
		this.character.material = this.player.Color;
		this.player.HasAbilitySelectOpenend = false;
		this.ScoreText.text = this.player.GamesWon.ToString();
	}

	// Token: 0x060008F8 RID: 2296 RVA: 0x0005A962 File Offset: 0x00058B62
	public int GetPlayerId()
	{
		return this.player.Id;
	}

	// Token: 0x060008F9 RID: 2297 RVA: 0x0005A970 File Offset: 0x00058B70
	private void Update()
	{
		if (int.Parse(this.ScoreText.text) != this.player.GamesWon)
		{
			this.ScoreText.text = this.player.GamesWon.ToString();
		}
	}

	// Token: 0x04000B3D RID: 2877
	[SerializeField]
	private RectTransform rectTrans;

	// Token: 0x04000B3E RID: 2878
	[SerializeField]
	private Image character;

	// Token: 0x04000B3F RID: 2879
	[SerializeField]
	private TextMeshProUGUI ScoreText;

	// Token: 0x04000B40 RID: 2880
	private Player player;
}
