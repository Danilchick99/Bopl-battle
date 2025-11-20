using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x02000117 RID: 279
public class MainMenu : MonoBehaviour
{
	// Token: 0x060009F4 RID: 2548 RVA: 0x000617B0 File Offset: 0x0005F9B0
	private void Start()
	{
		SteamFrame.SetHidden(false);
		Application.targetFrameRate = 300;
		this.yPos = 0;
		this.Indices = new List<int>();
		this.MenuItems = new List<IMenuItem>();
		this.originalMenuItemPositions = new List<Vector2>();
		this.MenuItemTransforms = new List<RectTransform>();
		for (int i = 0; i < this.ConfiguredMenuItems.Count; i++)
		{
			IMenuItem component = this.ConfiguredMenuItems[i].GetComponent<IMenuItem>();
			if (component != null)
			{
				this.Indices.Add(0);
				this.MenuItems.Add(component);
				RectTransform component2 = this.ConfiguredMenuItems[i].GetComponent<RectTransform>();
				this.MenuItemTransforms.Add(component2);
				this.originalMenuItemPositions.Add(component2.anchoredPosition);
			}
		}
		if (this.startDisabled)
		{
			this.DisableAll();
			this.timeSinceDisabled = 1000f;
		}
		else
		{
			this.EnableAll();
		}
		AudioManager audioManager = AudioManager.Get();
		if (audioManager != null)
		{
			audioManager.OnEnteredMenus();
		}
		GameSession.inMenus = true;
		if (GameLobby.isOnlineGame && SteamManager.LocalPlayerIsLobbyOwner)
		{
			SteamManager.instance.currentLobby.SetJoinable(true);
		}
	}

	// Token: 0x060009F5 RID: 2549 RVA: 0x000618C8 File Offset: 0x0005FAC8
	private void Awake()
	{
		MenuInputHandler.Instance.MenuMap.Move0.performed -= this.OnMove;
		MenuInputHandler.Instance.MenuMap.Move0.performed += this.OnMove;
		MenuInputHandler.Instance.MenuMap.Move1.performed -= this.OnMove;
		MenuInputHandler.Instance.MenuMap.Move1.performed += this.OnMove;
		MenuInputHandler.Instance.MenuMap.Move2.performed -= this.OnMove;
		MenuInputHandler.Instance.MenuMap.Move2.performed += this.OnMove;
		MenuInputHandler.Instance.MenuMap.Move3.performed -= this.OnMove;
		MenuInputHandler.Instance.MenuMap.Move3.performed += this.OnMove;
		MenuInputHandler.Instance.MenuMap.Move4.performed -= this.OnMove;
		MenuInputHandler.Instance.MenuMap.Move4.performed += this.OnMove;
	}

	// Token: 0x060009F6 RID: 2550 RVA: 0x00061A34 File Offset: 0x0005FC34
	private void OnDestroy()
	{
		MenuInputHandler.Instance.MenuMap.Move0.performed -= this.OnMove;
		MenuInputHandler.Instance.MenuMap.Move1.performed -= this.OnMove;
		MenuInputHandler.Instance.MenuMap.Move2.performed -= this.OnMove;
		MenuInputHandler.Instance.MenuMap.Move3.performed -= this.OnMove;
		MenuInputHandler.Instance.MenuMap.Move4.performed -= this.OnMove;
	}

	// Token: 0x060009F7 RID: 2551 RVA: 0x00061AF0 File Offset: 0x0005FCF0
	public void DisableAll()
	{
		for (int i = 0; i < this.MenuItems.Count; i++)
		{
			this.MenuItems[i].InputActive = false;
		}
		this.isEnabled = false;
		this.timeSinceDisabled = 0f;
	}

	// Token: 0x060009F8 RID: 2552 RVA: 0x00061B38 File Offset: 0x0005FD38
	public void EnableAll()
	{
		for (int i = 0; i < this.MenuItems.Count; i++)
		{
			this.MenuItems[i].Init();
		}
		AudioManager.Get().Play("menuWhoosh1");
		this.isEnabled = true;
		this.yPos = 0;
		this.MenuItems[0].InputActive = true;
		this.timeSinceEnabled = 0f;
		this.timeSinceDisabled = 1000f;
	}

	// Token: 0x170000CF RID: 207
	// (get) Token: 0x060009F9 RID: 2553 RVA: 0x00061BB1 File Offset: 0x0005FDB1
	public bool IsEnabled
	{
		get
		{
			return this.isEnabled;
		}
	}

	// Token: 0x060009FA RID: 2554 RVA: 0x00061BBC File Offset: 0x0005FDBC
	private void Update()
	{
		this.timeSinceDisabled += Time.deltaTime;
		this.timeSinceEnabled += Time.deltaTime;
		if (this.isEnabled)
		{
			for (int i = 0; i < this.MenuItems.Count; i++)
			{
				this.MenuItemTransforms[i].anchoredPosition = this.originalMenuItemPositions[i] + Vector2.right * this.AnimateInOptions.Evaluate(this.timeSinceEnabled - this.optionAnimateDelay * (float)i);
			}
		}
		else
		{
			for (int j = 0; j < this.MenuItems.Count; j++)
			{
				this.MenuItemTransforms[j].anchoredPosition = this.originalMenuItemPositions[j] + Vector2.up * this.AnimateOutOptions.Evaluate(this.timeSinceDisabled - this.optionAnimateDelay * (float)(this.MenuItems.Count - 1 - j));
			}
		}
		bool flag = this.isEnabled;
	}

	// Token: 0x060009FB RID: 2555 RVA: 0x00061CC8 File Offset: 0x0005FEC8
	private void OnMove(InputAction.CallbackContext context)
	{
		if (!base.isActiveAndEnabled || !this.isEnabled)
		{
			return;
		}
		Vector2 vector = context.ReadValue<Vector2>();
		if (vector.y > (float)Constants.DEADZONE)
		{
			AudioManager.Get().Play("navigateMenu");
			this.Up();
		}
		else if (-vector.y > (float)Constants.DEADZONE)
		{
			AudioManager.Get().Play("navigateMenu");
			this.Down();
		}
		for (int i = 0; i < this.MenuItems.Count; i++)
		{
			this.MenuItems[i].InputActive = (this.yPos == i);
		}
		IMenuItem menuItem = this.MenuItems[this.yPos];
	}

	// Token: 0x060009FC RID: 2556 RVA: 0x00061D83 File Offset: 0x0005FF83
	public void Down()
	{
		this.yPos = (this.yPos + 1) % this.MenuItems.Count;
	}

	// Token: 0x060009FD RID: 2557 RVA: 0x00061D9F File Offset: 0x0005FF9F
	public void Up()
	{
		this.yPos = (this.yPos - 1 + this.MenuItems.Count) % this.MenuItems.Count;
	}

	// Token: 0x060009FE RID: 2558 RVA: 0x00061DC8 File Offset: 0x0005FFC8
	public void Select(int newYPos)
	{
		if (!base.isActiveAndEnabled || !this.isEnabled)
		{
			return;
		}
		this.yPos = newYPos;
		for (int i = 0; i < this.MenuItems.Count; i++)
		{
			this.MenuItems[i].InputActive = (this.yPos == i);
		}
		IMenuItem menuItem = this.MenuItems[this.yPos];
		AudioManager.Get().Play("navigateMenu");
	}

	// Token: 0x04000C71 RID: 3185
	public AnimationCurve AnimateInOptions;

	// Token: 0x04000C72 RID: 3186
	public AnimationCurve AnimateOutOptions;

	// Token: 0x04000C73 RID: 3187
	public float optionAnimateDelay = 0.3f;

	// Token: 0x04000C74 RID: 3188
	public List<GameObject> ConfiguredMenuItems;

	// Token: 0x04000C75 RID: 3189
	public bool startDisabled = true;

	// Token: 0x04000C76 RID: 3190
	private List<Vector2> originalMenuItemPositions;

	// Token: 0x04000C77 RID: 3191
	private List<RectTransform> MenuItemTransforms;

	// Token: 0x04000C78 RID: 3192
	private List<IMenuItem> MenuItems;

	// Token: 0x04000C79 RID: 3193
	private List<int> Indices;

	// Token: 0x04000C7A RID: 3194
	private List<int> MaxIndices;

	// Token: 0x04000C7B RID: 3195
	private int yPos;

	// Token: 0x04000C7C RID: 3196
	private bool isEnabled;

	// Token: 0x04000C7D RID: 3197
	private float timeSinceEnabled;

	// Token: 0x04000C7E RID: 3198
	private float timeSinceDisabled;
}
