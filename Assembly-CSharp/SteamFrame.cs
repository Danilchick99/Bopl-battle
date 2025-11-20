using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Steamworks;
using Steamworks.Data;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200012F RID: 303
public class SteamFrame : MonoBehaviour
{
	// Token: 0x06000A93 RID: 2707 RVA: 0x000656F4 File Offset: 0x000638F4
	public static Texture2D Convert(Steamworks.Data.Image image)
	{
		if (image.Width == 0U || image.Width == 0U)
		{
			Debug.LogError("tried creating a texture of size 0x0 in SteamFrame");
			return Texture2D.blackTexture;
		}
		Texture2D texture2D = new Texture2D((int)image.Width, (int)image.Height, TextureFormat.ARGB32, false);
		texture2D.filterMode = FilterMode.Trilinear;
		int num = 0;
		while ((long)num < (long)((ulong)image.Width))
		{
			int num2 = 0;
			while ((long)num2 < (long)((ulong)image.Height))
			{
				Steamworks.Data.Color pixel = image.GetPixel(num, num2);
				texture2D.SetPixel(num, (int)(image.Height - (uint)num2), new UnityEngine.Color((float)pixel.r, (float)pixel.g, (float)pixel.b, (float)pixel.a) / 255f);
				num2++;
			}
			num++;
		}
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x06000A94 RID: 2708 RVA: 0x000657AD File Offset: 0x000639AD
	public static void SetHidden(bool hide)
	{
		if (!SteamFrame.IsInitialized)
		{
			return;
		}
		SteamFrame.selfRef.gameObject.SetActive(!hide);
	}

	// Token: 0x06000A95 RID: 2709 RVA: 0x000657CC File Offset: 0x000639CC
	private void Awake()
	{
		if (SteamFrame.IsInitialized)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		for (int i = 0; i < this.squares.Count; i++)
		{
			this.squares[i].image.materialForRendering.SetColor("_Blue", UnityEngine.Color.white);
		}
		this.SelfSquare.image.materialForRendering.SetColor("_Blue", UnityEngine.Color.white);
		this.localSquareColor = -1;
		for (int j = 0; j < this.currentSquareColors.Length; j++)
		{
			this.currentSquareColors[j] = -1;
		}
		SteamFrame.IsInitialized = true;
		SteamFrame.selfRef = this;
		UnityEngine.Object.DontDestroyOnLoad(this);
		this.selfSquareRectTrans = this.SelfSquare.GetComponent<RectTransform>();
	}

	// Token: 0x06000A96 RID: 2710 RVA: 0x0006588C File Offset: 0x00063A8C
	public void LoadOwnAvatar()
	{
		SteamFrame.<LoadOwnAvatar>d__5 <LoadOwnAvatar>d__;
		<LoadOwnAvatar>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<LoadOwnAvatar>d__.<>4__this = this;
		<LoadOwnAvatar>d__.<>1__state = -1;
		<LoadOwnAvatar>d__.<>t__builder.Start<SteamFrame.<LoadOwnAvatar>d__5>(ref <LoadOwnAvatar>d__);
	}

	// Token: 0x06000A97 RID: 2711 RVA: 0x000658C3 File Offset: 0x00063AC3
	private void Start()
	{
		this.LoadOwnAvatar();
	}

	// Token: 0x06000A98 RID: 2712 RVA: 0x000658CB File Offset: 0x00063ACB
	public void ClickKickPlayer(int index)
	{
		this.squares[index].button.enabled = false;
		this.steamState.KickPlayer(index);
	}

	// Token: 0x06000A99 RID: 2713 RVA: 0x000658F0 File Offset: 0x00063AF0
	public void ClickLeave()
	{
		if (!this.leavingLobby)
		{
			GameSessionHandler.LeaveGame(false, true);
			this.leavingLobby = true;
		}
	}

	// Token: 0x06000A9A RID: 2714 RVA: 0x00065908 File Offset: 0x00063B08
	public void ClickOpenOverlay()
	{
		SteamFriends.OpenOverlay("friends");
	}

	// Token: 0x06000A9B RID: 2715 RVA: 0x00065914 File Offset: 0x00063B14
	public void UpdateSquareColors(int playerCount)
	{
		for (int i = 0; i < this.squares.Count; i++)
		{
			if (i < playerCount)
			{
				int lobby_color = this.steamState.connectedPlayers[i].lobby_color;
				if (this.steamState.connectedPlayers[i].hasAvatar && this.currentSquareColors[i] != lobby_color && this.steamState.connectedPlayers[i].lobby_isReady)
				{
					this.squares[i].image.materialForRendering.SetColor("_Blue", this.playerColors[this.steamState.connectedPlayers[i].lobby_color].playerMaterial.GetColor("_ShadowColor"));
					this.currentSquareColors[i] = lobby_color;
				}
			}
		}
		if (this.localSquareColor != CharacterSelectHandler_online.localPlayerInit.color && CharacterSelectHandler_online.IsLocalPlayerReady())
		{
			this.localSquareColor = CharacterSelectHandler_online.localPlayerInit.color;
			UnityEngine.Color color = this.playerColors[this.localSquareColor].playerMaterial.GetColor("_ShadowColor");
			this.SelfSquare.image.materialForRendering.SetColor("_Blue", color);
		}
	}

	// Token: 0x06000A9C RID: 2716 RVA: 0x00065A54 File Offset: 0x00063C54
	public static void HideAllAvatars()
	{
		if (SteamFrame.selfRef != null)
		{
			SteamFrame.selfRef.SelfSquare.image.material.SetTexture("_ProfileTexture", Texture2D.blackTexture);
			for (int i = 0; i < SteamManager.instance.connectedPlayers.Count; i++)
			{
				SteamFrame.selfRef.squares[i].image.material.SetTexture("_ProfileTexture", Texture2D.blackTexture);
			}
		}
	}

	// Token: 0x06000A9D RID: 2717 RVA: 0x00065AD4 File Offset: 0x00063CD4
	public static void ShowAllAvatars()
	{
		if (SteamFrame.selfRef != null)
		{
			SteamFrame.selfRef.SelfSquare.image.material.SetTexture("_ProfileTexture", SteamFrame.selfRef.MyAvatar);
			for (int i = 0; i < SteamManager.instance.connectedPlayers.Count; i++)
			{
				if (SteamManager.instance.connectedPlayers[i].hasAvatar)
				{
					SteamFrame.selfRef.squares[i].image.material.SetTexture("_ProfileTexture", SteamManager.instance.connectedPlayers[i].avatar);
				}
			}
		}
	}

	// Token: 0x06000A9E RID: 2718 RVA: 0x00065B84 File Offset: 0x00063D84
	private void Update()
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < this.steamState.connectedPlayers.Count; i++)
		{
			if (this.steamState.connectedPlayers[i].hasAvatar)
			{
				num++;
			}
		}
		this.SelfSquare.button.enabled = (num > 0 && (GameSession.inMenus || SteamManager.currentlyLookingForPlayers));
		this.UpdateSquareColors(num);
		this.isLobbyOwner = this.steamState.currentLobby.IsOwnedBy(SteamClient.SteamId);
		if (this.isLobbyOwner && GameSession.inMenus)
		{
			for (int j = 0; j < this.squares.Count; j++)
			{
				this.squares[j].button.enabled = true;
			}
		}
		else
		{
			for (int k = 0; k < this.squares.Count; k++)
			{
				this.squares[k].button.enabled = false;
			}
		}
		if (this.nrOfSquares != num)
		{
			this.leavingLobby = false;
			this.nrOfSquares = num;
			for (int l = 0; l < this.squares.Count; l++)
			{
				if (l < num)
				{
					if (this.steamState.connectedPlayers[l].hasAvatar)
					{
						if (Settings.Get().Hide != 2)
						{
							this.squares[l].image.material.SetTexture("_ProfileTexture", this.steamState.connectedPlayers[l].avatar);
						}
						else
						{
							this.squares[l].image.material.SetTexture("_ProfileTexture", Texture2D.blackTexture);
						}
						this.squares[l].gameObject.SetActive(true);
						this.squares[l].button.enabled = this.isLobbyOwner;
					}
					else
					{
						this.squares[l].gameObject.SetActive(false);
					}
				}
				else
				{
					this.squares[l].gameObject.SetActive(false);
				}
			}
		}
		if (!GameSession.inMenus && Settings.Get().Hide == 2)
		{
			for (int m = 0; m < this.squares.Count; m++)
			{
				this.squares[m].image.enabled = false;
			}
			this.SelfSquare.image.enabled = false;
		}
		else
		{
			for (int n = 0; n < this.squares.Count; n++)
			{
				this.squares[n].image.enabled = true;
			}
			this.SelfSquare.image.enabled = true;
		}
		for (int num2 = 0; num2 < this.squares.Count; num2++)
		{
			this.lookingForPlayersCircles[num2].enabled = (!this.squares[num2].gameObject.activeSelf && SteamManager.currentlyLookingForPlayers);
			if (this.lookingForPlayersCircles[num2].enabled && SteamManager.currentlyLookingForPlayers)
			{
				this.lookingForPlayersCircles[num2].rectTransform.localEulerAngles += new Vector3(0f, 0f, 84f * Time.deltaTime);
			}
		}
	}

	// Token: 0x04000D47 RID: 3399
	public static bool IsInitialized;

	// Token: 0x04000D48 RID: 3400
	private static SteamFrame selfRef;

	// Token: 0x04000D49 RID: 3401
	public Texture2D MyAvatar;

	// Token: 0x04000D4A RID: 3402
	private Cache cache;

	// Token: 0x04000D4B RID: 3403
	public PlayerColors playerColors;

	// Token: 0x04000D4C RID: 3404
	public SteamManager steamState;

	// Token: 0x04000D4D RID: 3405
	public SteamFrameButton SelfSquare;

	// Token: 0x04000D4E RID: 3406
	public List<SteamFrameButton> squares = new List<SteamFrameButton>();

	// Token: 0x04000D4F RID: 3407
	public UnityEngine.UI.Image[] lookingForPlayersCircles = new UnityEngine.UI.Image[3];

	// Token: 0x04000D50 RID: 3408
	private RectTransform overlayRectTrans;

	// Token: 0x04000D51 RID: 3409
	private RectTransform selfSquareRectTrans;

	// Token: 0x04000D52 RID: 3410
	private int[] currentSquareColors = new int[]
	{
		-1,
		-1,
		-1
	};

	// Token: 0x04000D53 RID: 3411
	private int localSquareColor = -1;

	// Token: 0x04000D54 RID: 3412
	private bool leavingLobby;

	// Token: 0x04000D55 RID: 3413
	private int nrOfSquares;

	// Token: 0x04000D56 RID: 3414
	public int buttonSeparation = 73;

	// Token: 0x04000D57 RID: 3415
	private bool isLobbyOwner;
}
