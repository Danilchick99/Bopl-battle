using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

// Token: 0x0200011D RID: 285
public class OptionsButton : MonoBehaviour, IMenuItem
{
	// Token: 0x170000D1 RID: 209
	// (get) Token: 0x06000A21 RID: 2593 RVA: 0x00062C5E File Offset: 0x00060E5E
	// (set) Token: 0x06000A22 RID: 2594 RVA: 0x00062C66 File Offset: 0x00060E66
	public bool InputActive { get; set; }

	// Token: 0x06000A23 RID: 2595 RVA: 0x00062C70 File Offset: 0x00060E70
	private void Awake()
	{
		MenuInputHandler.Instance.MenuMap.Accept.performed -= this.OnAccept;
		MenuInputHandler.Instance.MenuMap.Accept.performed += this.OnAccept;
		MenuInputHandler.Instance.MenuMap.Back.performed -= this.OnBack;
		MenuInputHandler.Instance.MenuMap.Back.performed += this.OnBack;
	}

	// Token: 0x06000A24 RID: 2596 RVA: 0x00062D0C File Offset: 0x00060F0C
	private void OnDestroy()
	{
		MenuInputHandler.Instance.MenuMap.Accept.performed -= this.OnAccept;
		MenuInputHandler.Instance.MenuMap.Back.performed -= this.OnBack;
	}

	// Token: 0x06000A25 RID: 2597 RVA: 0x00062D5F File Offset: 0x00060F5F
	private void OnAccept(InputAction.CallbackContext context)
	{
		this.Click();
	}

	// Token: 0x06000A26 RID: 2598 RVA: 0x00062D68 File Offset: 0x00060F68
	public void Click()
	{
		if (!this.InputActive || !base.isActiveAndEnabled || OptionsButton.optionbuttonWasPressedThisFrame)
		{
			return;
		}
		if (this.reverse)
		{
			UnityEvent unityEvent = this.onClick;
			if (unityEvent != null)
			{
				unityEvent.Invoke();
			}
			this.mainMenu.EnableAll();
			this.optionsMenu.DisableAll();
			AudioManager.Get().Play("return3");
			OptionsButton.optionbuttonWasPressedThisFrame = true;
			return;
		}
		UnityEvent unityEvent2 = this.onClick;
		if (unityEvent2 != null)
		{
			unityEvent2.Invoke();
		}
		this.mainMenu.DisableAll();
		this.optionsMenu.EnableAll();
		AudioManager.Get().Play("return3");
		OptionsButton.optionbuttonWasPressedThisFrame = true;
	}

	// Token: 0x06000A27 RID: 2599 RVA: 0x00062E10 File Offset: 0x00061010
	private void OnBack(InputAction.CallbackContext context)
	{
		if (this.reverse && this.optionsMenu.IsEnabled && this.timeInOptionsMenu > this.timeBeforeBackButtonsAreAvailable && base.isActiveAndEnabled)
		{
			this.mainMenu.EnableAll();
			this.optionsMenu.DisableAll();
			AudioManager.Get().Play("return");
			return;
		}
	}

	// Token: 0x06000A28 RID: 2600 RVA: 0x00062E6E File Offset: 0x0006106E
	private void Update()
	{
		OptionsButton.optionbuttonWasPressedThisFrame = false;
		if (this.optionsMenu.IsEnabled)
		{
			this.timeInOptionsMenu += Time.deltaTime;
			return;
		}
		this.timeInOptionsMenu = 0f;
	}

	// Token: 0x06000A29 RID: 2601 RVA: 0x00062EA1 File Offset: 0x000610A1
	public void Init()
	{
	}

	// Token: 0x04000CA3 RID: 3235
	public Constants.Button[] ClickButtons;

	// Token: 0x04000CA4 RID: 3236
	public List<int> players;

	// Token: 0x04000CA5 RID: 3237
	public bool reverse;

	// Token: 0x04000CA6 RID: 3238
	public float timeBeforeBackButtonsAreAvailable = 1f;

	// Token: 0x04000CA7 RID: 3239
	public MainMenu optionsMenu;

	// Token: 0x04000CA8 RID: 3240
	public MainMenu mainMenu;

	// Token: 0x04000CAA RID: 3242
	private float timeInOptionsMenu;

	// Token: 0x04000CAB RID: 3243
	public UnityEvent onClick;

	// Token: 0x04000CAC RID: 3244
	private static bool optionbuttonWasPressedThisFrame;
}
