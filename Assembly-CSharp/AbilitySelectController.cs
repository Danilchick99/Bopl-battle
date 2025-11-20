using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Token: 0x020000F2 RID: 242
public class AbilitySelectController : MonoBehaviour, IAbilitySelectList
{
	// Token: 0x060008E5 RID: 2277 RVA: 0x000599C8 File Offset: 0x00057BC8
	private void Awake()
	{
		this.originalDotHeights[0] = this.dots[0].anchoredPosition.y;
		this.originalDotHeights[1] = this.dots[1].anchoredPosition.y;
		this.originalDotHeights[2] = this.dots[2].anchoredPosition.y;
	}

	// Token: 0x060008E6 RID: 2278 RVA: 0x00059A24 File Offset: 0x00057C24
	public void SetPlayer(int id)
	{
		this.player = PlayerHandler.Get().GetPlayer(id);
		if (!this.player.IsLocalPlayer)
		{
			List<SteamConnection> connectedPlayers = SteamManager.instance.connectedPlayers;
			for (int i = 0; i < connectedPlayers.Count; i++)
			{
				if (connectedPlayers[i].id == this.player.steamId)
				{
					for (int j = 0; j < this.dots.Length; j++)
					{
						this.dots[j].GetComponent<Image>().color = this.teamColors.teamColors[(int)connectedPlayers[i].lobby_team].fill;
					}
					break;
				}
			}
		}
		this.characterImages[2].material = this.player.Color;
		this.abilityCirclesParent.SetPlayer(this.player.Id);
		this.ScoreText.text = this.player.GamesWon.ToString();
		this.player.HasAbilitySelectOpenend = false;
		this.abilityCirclesParent.ArrowL.anchoredPosition = new Vector2(this.abilityCirclesParent.ArrowL.anchoredPosition.x, this.abilityCirclesParent.TotalYOffset());
		this.abilityCirclesParent.ArrowR.anchoredPosition = new Vector2(this.abilityCirclesParent.ArrowL.anchoredPosition.x, this.abilityCirclesParent.TotalYOffset());
		this.abilityCirclesParent.gameObject.SetActive(false);
		this.busyDotsParent.gameObject.SetActive(false);
		if (GameLobby.isOnlineGame && !this.player.IsLocalPlayer)
		{
			this.arrow.gameObject.SetActive(false);
			return;
		}
		this.arrow.gameObject.SetActive(true);
	}

	// Token: 0x060008E7 RID: 2279 RVA: 0x00059BF6 File Offset: 0x00057DF6
	public void FinishAnimation()
	{
		this.timeSinceAbilitySelect = 1000000f;
		this.timeSinceOpenOrClose = 0f;
		this.UpdateAnimation();
	}

	// Token: 0x060008E8 RID: 2280 RVA: 0x00059C14 File Offset: 0x00057E14
	public void SetCharacterSprite(Sprite sprite)
	{
		this.characterImages[2].sprite = sprite;
	}

	// Token: 0x060008E9 RID: 2281 RVA: 0x00059C24 File Offset: 0x00057E24
	public void Init(int playerId)
	{
		this.player = PlayerHandler.Get().GetPlayer(playerId);
		this.player.HasAbilitySelectOpenend = false;
		RectTransform[] circles = this.abilityCirclesParent.Circles;
		this.abilityListOriginalPositions = new Vector2[circles.Length];
		this.characterImages = this.character.GetComponentsInChildren<Image>(true);
		this.characterImages[2].material = this.player.Color;
		for (int i = 0; i < this.characterImages.Length; i++)
		{
			this.characterImages[i].color = new Color(this.characterImages[i].color.r, this.characterImages[i].color.g, this.characterImages[i].color.b, this.inactiveAlpha);
		}
		this.YArrowOriginalHeight = this.arrow.anchoredPosition.y;
		for (int j = 0; j < circles.Length; j++)
		{
			this.abilityListOriginalPositions[j] = circles[j].anchoredPosition;
			circles[j].anchoredPosition = Vector2.up * this.abilityCirclesParent.TotalYOffset();
		}
		this.abilityCirclesParent.SetPlayer(this.player.Id);
		Material material = UnityEngine.Object.Instantiate<Material>(this.abilityCirclesParent.CircleImages[0].material);
		for (int k = 0; k < this.abilityCirclesParent.CircleImages.Length; k++)
		{
			this.abilityCirclesParent.CircleImages[k].material = material;
		}
		for (int l = 0; l < this.abilityCirclesParent.ArrowImages.Length; l++)
		{
			this.abilityCirclesParent.ArrowImages[l].material = material;
		}
		this.abilityCirclesParent.ArrowL.anchoredPosition = new Vector2(this.abilityCirclesParent.ArrowL.anchoredPosition.x, this.abilityCirclesParent.TotalYOffset());
		this.abilityCirclesParent.ArrowR.anchoredPosition = new Vector2(this.abilityCirclesParent.ArrowL.anchoredPosition.x, this.abilityCirclesParent.TotalYOffset());
		this.abilityCirclesParent.gameObject.SetActive(false);
		this.busyDotsParent.gameObject.SetActive(false);
		if (GameLobby.isOnlineGame && !this.player.IsLocalPlayer)
		{
			this.arrow.gameObject.SetActive(false);
			return;
		}
		this.arrow.gameObject.SetActive(true);
	}

	// Token: 0x060008EA RID: 2282 RVA: 0x00059E9C File Offset: 0x0005809C
	private void Start()
	{
		this.abilityCirclesParent.enabled = false;
		this.isOpen = false;
		this.timeSinceOpenOrClose = 0f;
		this.timeSinceAbilitySelect = 100000f;
		this.openCloseMenuNextFrame = false;
	}

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x060008EB RID: 2283 RVA: 0x00059ECE File Offset: 0x000580CE
	public RectTransform trans
	{
		get
		{
			return this.rectTrans;
		}
	}

	// Token: 0x060008EC RID: 2284 RVA: 0x00059ED6 File Offset: 0x000580D6
	public void ClickArrow()
	{
		if (this.player.UsesKeyboardAndMouse)
		{
			this.openCloseMenuNextFrame = true;
		}
	}

	// Token: 0x060008ED RID: 2285 RVA: 0x00059EEC File Offset: 0x000580EC
	private void openCloseMenu()
	{
		if (this.isOpen)
		{
			float time = this.OpenAnimation01.keys[this.OpenAnimation01.keys.Length - 1].time;
			float time2 = this.OpenAnimation01.keys[this.OpenAnimation01.keys.Length - 2].time;
			this.isOpen = false;
			this.timeSinceAbilitySelect = 0f;
			if (this.timeSinceOpenOrClose >= time2)
			{
				this.timeSinceOpenOrClose = time;
			}
			AudioManager.Get().Play("selectAbilities");
			this.abilityCirclesParent.enabled = false;
		}
		else
		{
			this.ClickedUp = true;
			for (int i = 0; i < this.characterImages.Length; i++)
			{
				this.characterImages[i].color = new Color(this.characterImages[i].color.r, this.characterImages[i].color.g, this.characterImages[i].color.b, 1f);
			}
			this.abilityCirclesParent.gameObject.SetActive(true);
			this.arrow.anchoredPosition += Vector2.up * (this.YArrowOffset + (float)Settings.Get().NumberOfAbilities * this.YArrowOffsetPerCircle);
			this.isOpen = true;
			this.player.HasAbilitySelectOpenend = true;
			this.abilityCirclesParent.enabled = true;
		}
		this.UpdateReadyAndAbilityChoices();
	}

	// Token: 0x060008EE RID: 2286 RVA: 0x0005A068 File Offset: 0x00058268
	private void UpdateReadyAndAbilityChoices()
	{
		if (GameLobby.isOnlineGame && this.player != null && this.player.IsLocalPlayer)
		{
			if (this.isOpen)
			{
				SteamManager.instance.BroadcastNoLongerReady();
				return;
			}
			int ability = 0;
			int ability2 = 0;
			int ability3 = 0;
			if (this.player.Abilities.Count > 0)
			{
				ability = this.abilityCirclesParent.AbilityIcons.IndexOf(this.player.Abilities[0].name);
			}
			if (this.player.Abilities.Count > 1)
			{
				ability2 = this.abilityCirclesParent.AbilityIcons.IndexOf(this.player.Abilities[1].name);
			}
			if (this.player.Abilities.Count > 2)
			{
				ability3 = this.abilityCirclesParent.AbilityIcons.IndexOf(this.player.Abilities[2].name);
			}
			SteamManager.instance.BroadcastAbilityChoiceUpdate(ability, ability2, ability3);
		}
	}

	// Token: 0x060008EF RID: 2287 RVA: 0x0005A170 File Offset: 0x00058370
	private void Update()
	{
		if (int.Parse(this.ScoreText.text) != this.player.GamesWon)
		{
			this.ScoreText.text = this.player.GamesWon.ToString();
		}
		if (!this.player.IsLocalPlayer && GameLobby.isOnlineGame)
		{
			List<SteamConnection> connectedPlayers = SteamManager.instance.connectedPlayers;
			for (int i = 0; i < connectedPlayers.Count; i++)
			{
				if (connectedPlayers[i].id == this.player.steamId)
				{
					if (connectedPlayers[i].lobby_isReady && this.busyDotsParent.gameObject.activeSelf)
					{
						this.busyDotsParent.gameObject.SetActive(false);
					}
					else if (!connectedPlayers[i].lobby_isReady && !this.busyDotsParent.gameObject.activeSelf)
					{
						this.busyDotsParent.gameObject.SetActive(true);
					}
				}
			}
			for (int j = 0; j < this.dots.Length; j++)
			{
				float num = this.busyDotsAnimation.Evaluate(Time.unscaledTime + (float)j * this.animationDuration) * this.height;
				this.dots[j].anchoredPosition = new Vector2(this.dots[j].anchoredPosition.x, this.originalDotHeights[j] + num);
			}
			return;
		}
		if (this.openCloseMenuNextFrame)
		{
			this.openCloseMenu();
		}
		this.openCloseMenuNextFrame = false;
		bool flag = false;
		bool flag2 = false;
		bool flag3;
		bool flag4;
		bool flag5;
		bool flag6;
		if (this.player.UsesKeyboardAndMouse)
		{
			Keyboard current = Keyboard.current;
			flag3 = (current.enterKey.wasPressedThisFrame || current.spaceKey.wasPressedThisFrame);
			flag4 = current.escapeKey.wasPressedThisFrame;
			flag5 = (current.upArrowKey.wasPressedThisFrame || current.wKey.wasPressedThisFrame);
			flag6 = (current.downArrowKey.wasPressedThisFrame || current.sKey.wasPressedThisFrame);
			this.ClickedUp = false;
		}
		else
		{
			Gamepad gamepad = (Gamepad)this.player.inputDevice;
			if (gamepad.IsUsable_())
			{
				flag3 = gamepad.startButton.wasPressedThisFrame;
				flag2 = gamepad.buttonSouth.wasPressedThisFrame;
				flag = gamepad.buttonEast.wasPressedThisFrame;
				flag4 = gamepad.selectButton.wasPressedThisFrame;
				Vector2 vector = gamepad.leftStick.ReadValue();
				Vector2 vector2 = gamepad.leftStick.ReadValue();
				Vector2 vector3 = gamepad.dpad.ReadValue();
				flag5 = (vector.y * this.arrowUpSensitivity > (float)Constants.DEADZONE);
				flag5 |= (vector2.y * this.arrowUpSensitivity > (float)Constants.DEADZONE);
				flag5 |= (vector3.y * this.arrowUpSensitivity > (float)Constants.DEADZONE);
				flag6 = (vector.y < (float)Constants.DEADZONE);
			}
			else
			{
				flag3 = false;
				flag2 = false;
				flag = false;
				flag4 = false;
				flag5 = false;
				flag6 = false;
			}
		}
		if (this.timeSinceEnabled > this.DelayBeforeInputIsTaken)
		{
			if (!this.isOpen && flag5 && !this.ClickedUp)
			{
				this.openCloseMenuNextFrame = true;
			}
			else if (this.ClickedUp && flag6)
			{
				this.ClickedUp = false;
			}
			else if (this.isOpen && (flag4 || flag || flag2 || flag3))
			{
				this.openCloseMenuNextFrame = true;
			}
		}
		this.UpdateAnimation();
		this.timeSinceAbilitySelect += Time.deltaTime;
		this.timeSinceEnabled += Time.deltaTime;
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x0005A520 File Offset: 0x00058720
	private void UpdateAnimation()
	{
		float time = this.OpenAnimation01.keys[this.OpenAnimation01.keys.Length - 1].time;
		float num = this.OpenAnimation01.Evaluate(this.timeSinceOpenOrClose);
		float num2 = this.YArrowOriginalHeight + (this.YArrowOffset + (float)Settings.Get().NumberOfAbilities * this.YArrowOffsetPerCircle);
		this.arrow.anchoredPosition = new Vector2(this.arrow.anchoredPosition.x, this.YArrowOriginalHeight * (1f - num) + num2 * num);
		Vector2 a = Vector2.up * this.abilityCirclesParent.TotalYOffset();
		for (int i = 0; i < this.abilityCirclesParent.Circles.Length; i++)
		{
			float num3 = 0f;
			num = this.OpenAnimation01.Evaluate(this.timeSinceOpenOrClose - num3);
			this.abilityCirclesParent.Circles[i].anchoredPosition = (1f - num) * a + num * this.abilityListOriginalPositions[i];
		}
		this.abilityCirclesParent.SyncArrowPositionToCurrentYPos();
		if (this.isOpen)
		{
			this.timeSinceOpenOrClose = Mathf.Min(time, this.timeSinceOpenOrClose + Time.deltaTime);
		}
		else
		{
			this.timeSinceOpenOrClose = Mathf.Max(0f, this.timeSinceOpenOrClose - Time.deltaTime);
		}
		float num4 = this.ScaleAnimation.Evaluate(this.timeSinceAbilitySelect);
		for (int j = 0; j < this.abilityCirclesParent.Circles.Length; j++)
		{
			this.abilityCirclesParent.Circles[j].localScale = Vector3.one * num4;
		}
		this.abilityCirclesParent.CircleImages[0].material.SetFloat("_FlashBlend", Mathf.Clamp01(num4 - 1f));
		if (!this.abilityCirclesParent.enabled)
		{
			this.abilityCirclesParent.SyncArrowPositionToCurrentYPos();
			this.abilityCirclesParent.ArrowR.anchoredPosition += Vector2.right * this.abilityCirclesParent.ArrowMovementX.Evaluate(this.timeSinceAbilitySelect * 3f) * 1.5f;
			this.abilityCirclesParent.ArrowL.anchoredPosition += Vector2.left * this.abilityCirclesParent.ArrowMovementX.Evaluate(this.timeSinceAbilitySelect * 3f) * 1.5f;
			this.arrow.anchoredPosition += Vector2.up * this.abilityCirclesParent.ArrowMovementX.Evaluate(this.timeSinceAbilitySelect * 2f);
		}
		if (!this.isOpen && this.timeSinceAbilitySelect > this.ScaleAnimation.keys[this.ScaleAnimation.keys.Length - 1].time)
		{
			this.player.HasAbilitySelectOpenend = false;
		}
	}

	// Token: 0x060008F1 RID: 2289 RVA: 0x0005A82B File Offset: 0x00058A2B
	public void OnEnable()
	{
		this.timeSinceEnabled = 0f;
		if (GameLobby.isOnlineGame)
		{
			if (this.isOpen || this.openCloseMenuNextFrame)
			{
				this.openCloseMenu();
				this.isOpen = false;
				this.openCloseMenuNextFrame = false;
				return;
			}
			this.UpdateReadyAndAbilityChoices();
		}
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x0005A86A File Offset: 0x00058A6A
	public int GetPlayerId()
	{
		return this.player.Id;
	}

	// Token: 0x04000B1F RID: 2847
	[SerializeField]
	private RectTransform character;

	// Token: 0x04000B20 RID: 2848
	[SerializeField]
	private RectTransform arrow;

	// Token: 0x04000B21 RID: 2849
	[SerializeField]
	private MidGameAbilitySelect abilityCirclesParent;

	// Token: 0x04000B22 RID: 2850
	[SerializeField]
	private float arrowUpSensitivity = 2f;

	// Token: 0x04000B23 RID: 2851
	private Image[] characterImages;

	// Token: 0x04000B24 RID: 2852
	[SerializeField]
	private float inactiveAlpha = 0.7f;

	// Token: 0x04000B25 RID: 2853
	private Vector2[] abilityListOriginalPositions;

	// Token: 0x04000B26 RID: 2854
	private Player player;

	// Token: 0x04000B27 RID: 2855
	[SerializeField]
	private RectTransform rectTrans;

	// Token: 0x04000B28 RID: 2856
	[SerializeField]
	private float YArrowOffset = 2f;

	// Token: 0x04000B29 RID: 2857
	[SerializeField]
	private float YArrowOffsetPerCircle = 80f;

	// Token: 0x04000B2A RID: 2858
	private float YArrowOriginalHeight;

	// Token: 0x04000B2B RID: 2859
	[SerializeField]
	private AnimationCurve OpenAnimation01;

	// Token: 0x04000B2C RID: 2860
	[SerializeField]
	private AnimationCurve ScaleAnimation;

	// Token: 0x04000B2D RID: 2861
	[SerializeField]
	private TextMeshProUGUI ScoreText;

	// Token: 0x04000B2E RID: 2862
	private RectTransform[] Selectors;

	// Token: 0x04000B2F RID: 2863
	[SerializeField]
	private RectTransform busyDotsParent;

	// Token: 0x04000B30 RID: 2864
	[SerializeField]
	private RectTransform[] dots;

	// Token: 0x04000B31 RID: 2865
	private float[] originalDotHeights = new float[3];

	// Token: 0x04000B32 RID: 2866
	public AnimationCurve busyDotsAnimation;

	// Token: 0x04000B33 RID: 2867
	public float height = 10f;

	// Token: 0x04000B34 RID: 2868
	public float animationDuration = 1f;

	// Token: 0x04000B35 RID: 2869
	public TeamColors teamColors;

	// Token: 0x04000B36 RID: 2870
	private bool ClickedUp;

	// Token: 0x04000B37 RID: 2871
	private bool isOpen;

	// Token: 0x04000B38 RID: 2872
	private float timeSinceOpenOrClose;

	// Token: 0x04000B39 RID: 2873
	private float timeSinceAbilitySelect;

	// Token: 0x04000B3A RID: 2874
	private bool openCloseMenuNextFrame;

	// Token: 0x04000B3B RID: 2875
	[SerializeField]
	private float DelayBeforeInputIsTaken = 5f;

	// Token: 0x04000B3C RID: 2876
	private float timeSinceEnabled;
}
