using System;
using Steamworks;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x02000112 RID: 274
public class InviteFriendsButton : MonoBehaviour, IMenuItem
{
	// Token: 0x170000CE RID: 206
	// (get) Token: 0x060009CC RID: 2508 RVA: 0x0006078A File Offset: 0x0005E98A
	// (set) Token: 0x060009CD RID: 2509 RVA: 0x00060792 File Offset: 0x0005E992
	public bool InputActive { get; set; }

	// Token: 0x060009CE RID: 2510 RVA: 0x0006079B File Offset: 0x0005E99B
	public void Init()
	{
	}

	// Token: 0x060009CF RID: 2511 RVA: 0x000607A0 File Offset: 0x0005E9A0
	private void Awake()
	{
		MenuInputHandler.Instance.MenuMap.Accept.performed -= this.OnClick;
		MenuInputHandler.Instance.MenuMap.Accept.performed += this.OnClick;
	}

	// Token: 0x060009D0 RID: 2512 RVA: 0x000607F4 File Offset: 0x0005E9F4
	private void OnDestroy()
	{
		MenuInputHandler.Instance.MenuMap.Accept.performed -= this.OnClick;
	}

	// Token: 0x060009D1 RID: 2513 RVA: 0x00060824 File Offset: 0x0005EA24
	private void Start()
	{
	}

	// Token: 0x060009D2 RID: 2514 RVA: 0x00060826 File Offset: 0x0005EA26
	private void Update()
	{
	}

	// Token: 0x060009D3 RID: 2515 RVA: 0x00060828 File Offset: 0x0005EA28
	public void Click()
	{
		if (!this.InputActive || !base.isActiveAndEnabled)
		{
			return;
		}
		if (SteamClient.IsValid)
		{
			SteamFriends.OpenOverlay("friends");
		}
	}

	// Token: 0x060009D4 RID: 2516 RVA: 0x0006084C File Offset: 0x0005EA4C
	private void OnClick(InputAction.CallbackContext context)
	{
		this.Click();
	}
}
