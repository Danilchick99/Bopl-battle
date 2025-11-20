using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000F0 RID: 240
public class AbilitySelectCircle : MonoBehaviour
{
	// Token: 0x060008D6 RID: 2262 RVA: 0x00059543 File Offset: 0x00057743
	public void SetCharacterSprite(Sprite sprite)
	{
		this.loser.SetCharacterSprite(sprite);
		this.winner.SetCharacterSprite(sprite);
	}

	// Token: 0x060008D7 RID: 2263 RVA: 0x0005955D File Offset: 0x0005775D
	public void Wiggle()
	{
		if (this.timeSinceWiggleEvent > this.WiggleAnimation.keys[this.WiggleAnimation.length - 1].time)
		{
			this.timeSinceWiggleEvent = 0f;
		}
	}

	// Token: 0x060008D8 RID: 2264 RVA: 0x00059594 File Offset: 0x00057794
	public void SetPlayer(int id, bool isWinner)
	{
		this.loser.SetPlayer(id);
		this.winner.SetPlayer(id);
		int team = PlayerHandler.Get().GetPlayer(id).Team;
		for (int i = 0; i < this.FILL_Images.Length; i++)
		{
			this.FILL_Images[i].color = this.teamColors.teamColors[team].fill;
		}
		for (int j = 0; j < this.BORDER_Images.Length; j++)
		{
			this.BORDER_Images[j].color = this.teamColors.teamColors[team].border;
		}
		for (int k = 0; k < this.BORDER_Buttons.Length; k++)
		{
			ColorBlock colors = this.BORDER_Buttons[k].colors;
			colors.normalColor = this.teamColors.teamColors[team].border;
			this.BORDER_Buttons[k].colors = colors;
		}
		for (int l = 0; l < this.BORDER_Texts.Length; l++)
		{
			this.BORDER_Texts[l].color = this.teamColors.teamColors[team].border;
		}
		if (isWinner)
		{
			this.winner.enabled = true;
			this.loser.enabled = false;
			this.winner.gameObject.SetActive(true);
			this.loser.gameObject.SetActive(false);
		}
		else
		{
			this.loser.enabled = true;
			this.winner.enabled = false;
			this.loser.gameObject.SetActive(true);
			this.winner.gameObject.SetActive(false);
		}
		this.timeSinceActivated = this.trans.anchoredPosition.x / this.DelayDifferenceDenominator - this.ShowUpDelay;
	}

	// Token: 0x060008D9 RID: 2265 RVA: 0x0005975C File Offset: 0x0005795C
	public void Disable()
	{
		this.loser.FinishAnimation();
		this.loser.enabled = false;
		this.winner.enabled = false;
		this.trans.anchoredPosition = new Vector2(this.trans.anchoredPosition.x, this.startPosition.y);
		this.timeSinceActivated = 1f - this.trans.anchoredPosition.x / this.DelayDifferenceDenominator;
	}

	// Token: 0x060008DA RID: 2266 RVA: 0x000597DA File Offset: 0x000579DA
	public bool IsDisabled()
	{
		return !this.winner.enabled && !this.loser.enabled;
	}

	// Token: 0x060008DB RID: 2267 RVA: 0x000597F9 File Offset: 0x000579F9
	public int GetPlayerId()
	{
		return this.loser.GetPlayerId();
	}

	// Token: 0x060008DC RID: 2268 RVA: 0x00059808 File Offset: 0x00057A08
	public void Init(int playerId, bool isWinner)
	{
		this.winner.Init(playerId);
		this.loser.Init(playerId);
		this.loser.enabled = false;
		this.winner.enabled = false;
		this.isWinner = isWinner;
		this.winner.gameObject.SetActive(false);
		this.loser.gameObject.SetActive(false);
		this.timeSinceActivated = 0f;
		this.originalPosition = this.rectTrans.anchoredPosition;
		int team = PlayerHandler.Get().GetPlayer(playerId).Team;
	}

	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x060008DD RID: 2269 RVA: 0x0005989B File Offset: 0x00057A9B
	public RectTransform trans
	{
		get
		{
			return this.rectTrans;
		}
	}

	// Token: 0x060008DE RID: 2270 RVA: 0x000598A3 File Offset: 0x00057AA3
	private void Start()
	{
	}

	// Token: 0x060008DF RID: 2271 RVA: 0x000598A8 File Offset: 0x00057AA8
	private void Update()
	{
		if (this.IsDisabled())
		{
			Vector2 vector = Vector2.Lerp(this.startPosition, this.targetPosition, this.moveUpAnim.Evaluate(this.timeSinceActivated));
			this.trans.anchoredPosition = new Vector2(this.trans.anchoredPosition.x, vector.y);
			this.timeSinceActivated -= Time.deltaTime;
			return;
		}
		float x = this.originalPosition.x + this.WiggleAnimation.Evaluate(this.timeSinceWiggleEvent);
		Vector2 vector2 = Vector2.Lerp(this.startPosition, this.targetPosition, this.moveUpAnim.Evaluate(this.timeSinceActivated));
		this.trans.anchoredPosition = new Vector2(x, vector2.y);
		this.timeSinceActivated += Time.deltaTime;
		this.timeSinceWiggleEvent += Time.deltaTime;
	}

	// Token: 0x04000B0D RID: 2829
	public AbilitySelectController loser;

	// Token: 0x04000B0E RID: 2830
	public AbilitySelectWinner winner;

	// Token: 0x04000B0F RID: 2831
	[SerializeField]
	private AnimationCurve moveUpAnim;

	// Token: 0x04000B10 RID: 2832
	[SerializeField]
	private Vector2 startPosition;

	// Token: 0x04000B11 RID: 2833
	[SerializeField]
	private Vector2 targetPosition;

	// Token: 0x04000B12 RID: 2834
	private float timeSinceActivated;

	// Token: 0x04000B13 RID: 2835
	[SerializeField]
	private AnimationCurve WiggleAnimation;

	// Token: 0x04000B14 RID: 2836
	[SerializeField]
	private Image[] FILL_Images;

	// Token: 0x04000B15 RID: 2837
	[SerializeField]
	private Image[] BORDER_Images;

	// Token: 0x04000B16 RID: 2838
	[SerializeField]
	private TextMeshProUGUI[] BORDER_Texts;

	// Token: 0x04000B17 RID: 2839
	[SerializeField]
	private Button[] BORDER_Buttons;

	// Token: 0x04000B18 RID: 2840
	[SerializeField]
	private TeamColors teamColors;

	// Token: 0x04000B19 RID: 2841
	private float timeSinceWiggleEvent = 100000f;

	// Token: 0x04000B1A RID: 2842
	private Vector2 originalPosition;

	// Token: 0x04000B1B RID: 2843
	public float DelayDifferenceDenominator = 10f;

	// Token: 0x04000B1C RID: 2844
	public float ShowUpDelay = 1f;

	// Token: 0x04000B1D RID: 2845
	public bool isWinner = true;

	// Token: 0x04000B1E RID: 2846
	[SerializeField]
	private RectTransform rectTrans;
}
