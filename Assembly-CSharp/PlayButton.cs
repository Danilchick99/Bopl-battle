using System;
using Steamworks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Token: 0x02000120 RID: 288
public class PlayButton : MonoBehaviour, IMenuItem
{
	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x06000A30 RID: 2608 RVA: 0x00063558 File Offset: 0x00061758
	public int NumberOfStates
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x06000A31 RID: 2609 RVA: 0x0006355B File Offset: 0x0006175B
	// (set) Token: 0x06000A32 RID: 2610 RVA: 0x00063563 File Offset: 0x00061763
	public bool InputActive { get; set; }

	// Token: 0x06000A33 RID: 2611 RVA: 0x0006356C File Offset: 0x0006176C
	public void Init()
	{
	}

	// Token: 0x06000A34 RID: 2612 RVA: 0x00063570 File Offset: 0x00061770
	private void Awake()
	{
		MenuInputHandler.Instance.MenuMap.Accept.performed -= this.OnClick;
		MenuInputHandler.Instance.MenuMap.Accept.performed += this.OnClick;
	}

	// Token: 0x06000A35 RID: 2613 RVA: 0x000635C4 File Offset: 0x000617C4
	private void OnDestroy()
	{
		MenuInputHandler.Instance.MenuMap.Accept.performed -= this.OnClick;
	}

	// Token: 0x06000A36 RID: 2614 RVA: 0x000635F4 File Offset: 0x000617F4
	private void Start()
	{
		this.timeSinceClicked = 0f;
		this.sceneLoading = null;
	}

	// Token: 0x06000A37 RID: 2615 RVA: 0x00063608 File Offset: 0x00061808
	private void Update()
	{
		if (this.sceneLoading != null)
		{
			this.timeSinceClicked += Time.deltaTime;
		}
		if (this.timeSinceClicked >= this.timeBeforeSceneSwap)
		{
			this.sceneLoading.allowSceneActivation = true;
		}
	}

	// Token: 0x06000A38 RID: 2616 RVA: 0x00063640 File Offset: 0x00061840
	public void PrepareTutorial(InputDevice deviceUsedToClick)
	{
		for (int i = 0; i < Gamepad.all.Count; i++)
		{
			if (deviceUsedToClick != null && deviceUsedToClick.deviceId == Gamepad.all[i].deviceId)
			{
				TutorialGameHandler.SwapToGamePadNextUpdate = true;
			}
		}
	}

	// Token: 0x06000A39 RID: 2617 RVA: 0x0006368C File Offset: 0x0006188C
	public void Click()
	{
		if (!this.InputActive || this.sceneLoading != null || !base.isActiveAndEnabled)
		{
			return;
		}
		if (this.startOnlineInstead && !SteamClient.IsValid)
		{
			return;
		}
		AudioManager.Get().Play("menuWhoosh1");
		AudioManager.Get().Play("startGame");
		if (this.startOnlineInstead)
		{
			this.sceneLoading = SceneManager.LoadSceneAsync("ChSelect_online", LoadSceneMode.Single);
		}
		else if (this.startTutorialInstead)
		{
			this.sceneLoading = SceneManager.LoadSceneAsync("Tutorial", LoadSceneMode.Single);
		}
		else
		{
			this.sceneLoading = SceneManager.LoadSceneAsync("CharacterSelect", LoadSceneMode.Single);
		}
		this.sceneLoading.allowSceneActivation = false;
		this.mainMenu.DisableAll();
		this.discordButton.AnimateIn_reverse();
	}

	// Token: 0x06000A3A RID: 2618 RVA: 0x00063749 File Offset: 0x00061949
	private void OnClick(InputAction.CallbackContext context)
	{
		if (this.startTutorialInstead)
		{
			this.PrepareTutorial(context.control.device);
		}
		this.Click();
	}

	// Token: 0x04000CC0 RID: 3264
	public Settings settings;

	// Token: 0x04000CC2 RID: 3266
	public MainMenu mainMenu;

	// Token: 0x04000CC3 RID: 3267
	public bool startOnlineInstead;

	// Token: 0x04000CC4 RID: 3268
	public bool startTutorialInstead;

	// Token: 0x04000CC5 RID: 3269
	public AnimateInOutUI discordButton;

	// Token: 0x04000CC6 RID: 3270
	public float timeBeforeSceneSwap = 1f;

	// Token: 0x04000CC7 RID: 3271
	private float timeSinceClicked;

	// Token: 0x04000CC8 RID: 3272
	private AsyncOperation sceneLoading;
}
