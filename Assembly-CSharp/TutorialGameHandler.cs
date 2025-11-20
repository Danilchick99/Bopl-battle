using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.SceneManagement;

// Token: 0x02000173 RID: 371
public class TutorialGameHandler : MonoUpdatable
{
	// Token: 0x06000C94 RID: 3220 RVA: 0x00075A28 File Offset: 0x00073C28
	public static void OnMovementArrowAbsorbed()
	{
		TutorialGameHandler.movementArrowsAbsorbed++;
	}

	// Token: 0x06000C95 RID: 3221 RVA: 0x00075A38 File Offset: 0x00073C38
	public static void UnlockAbility(int index, SlimeController sm)
	{
		TutorialGameHandler.movementArrowsAbsorbed++;
		sm.abilities[index].gameObject.GetComponent<Ability>().Cooldown = TutorialGameHandler.selfRef.cooldowns[index];
		sm.AbilityReadyIndicators[index].SetSprite(TutorialGameHandler.selfRef.abilitySprites[index], true);
		TutorialGameHandler.TutorialSceneReferences tutorialSceneReferences = TutorialGameHandler.selfRef.textReferences_keyboard;
		if (index == 0)
		{
			TutorialGameHandler.selfRef.groundsWithDummies[0].enabled = true;
			tutorialSceneReferences.holdToShootText.SetActive(true);
			tutorialSceneReferences.keyboardIndicator.gameObject.SetActive(false);
		}
		else if (index == 1)
		{
			TutorialGameHandler.selfRef.groundsWithDummies[1].enabled = true;
			tutorialSceneReferences.holdToGrenadeText.SetActive(true);
			tutorialSceneReferences.holdToShootText.SetActive(false);
		}
		else if (index == 2)
		{
			tutorialSceneReferences.holdToGrenadeText.SetActive(false);
			tutorialSceneReferences.clickToDashText.SetActive(true);
			TutorialGameHandler.selfRef.hasDash = true;
		}
		tutorialSceneReferences = TutorialGameHandler.selfRef.textReferences_gamePad;
		if (index == 0)
		{
			TutorialGameHandler.selfRef.groundsWithDummies[0].enabled = true;
			tutorialSceneReferences.holdToShootText.SetActive(true);
			tutorialSceneReferences.keyboardIndicator.gameObject.SetActive(false);
			return;
		}
		if (index == 1)
		{
			TutorialGameHandler.selfRef.groundsWithDummies[1].enabled = true;
			tutorialSceneReferences.holdToGrenadeText.SetActive(true);
			tutorialSceneReferences.holdToShootText.SetActive(false);
			return;
		}
		if (index == 2)
		{
			tutorialSceneReferences.holdToGrenadeText.SetActive(false);
			tutorialSceneReferences.clickToDashText.SetActive(true);
			TutorialGameHandler.selfRef.hasDash = true;
		}
	}

	// Token: 0x06000C96 RID: 3222 RVA: 0x00075BC0 File Offset: 0x00073DC0
	public static void SpawnGrenadePickup()
	{
		TutorialGameHandler.selfRef.textReferences_gamePad.holdToShootText.SetActive(false);
		TutorialGameHandler.selfRef.textReferences_keyboard.holdToShootText.SetActive(false);
		TutorialGameHandler.selfRef.grenadePickup.gameObject.SetActive(true);
		TutorialGameHandler.movementArrowsAbsorbed--;
	}

	// Token: 0x06000C97 RID: 3223 RVA: 0x00075C18 File Offset: 0x00073E18
	public static void SpawnDashPickup()
	{
		TutorialGameHandler.selfRef.dashPickup.gameObject.SetActive(true);
		TutorialGameHandler.selfRef.textReferences_gamePad.holdToGrenadeText.SetActive(false);
		TutorialGameHandler.selfRef.textReferences_keyboard.holdToGrenadeText.SetActive(false);
		TutorialGameHandler.movementArrowsAbsorbed--;
	}

	// Token: 0x06000C98 RID: 3224 RVA: 0x00075C70 File Offset: 0x00073E70
	public static void PickupGreande()
	{
		SlimeController slimeController = UnityEngine.Object.FindObjectOfType<SlimeController>();
		slimeController.abilities[1].GetComponent<Ability>().Cooldown = TutorialGameHandler.selfRef.cooldowns[1];
		slimeController.AbilityReadyIndicators[1].SetSprite(TutorialGameHandler.selfRef.abilitySprites[1], true);
		TutorialGameHandler.selfRef.groundsWithDummies[1].enabled = true;
	}

	// Token: 0x06000C99 RID: 3225 RVA: 0x00075CD3 File Offset: 0x00073ED3
	public override void Init()
	{
		AudioManager audioManager = AudioManager.Get();
		if (audioManager != null)
		{
			audioManager.Play("go");
		}
		AudioManager audioManager2 = AudioManager.Get();
		if (audioManager2 != null)
		{
			audioManager2.OnMatchStarted();
		}
		GameSession.inMenus = false;
	}

	// Token: 0x06000C9A RID: 3226 RVA: 0x00075D00 File Offset: 0x00073F00
	private void Update()
	{
		GameObject[] wasd = TutorialGameHandler.selfRef.visualReferences.wasd;
		for (int i = 0; i < wasd.Length; i++)
		{
			if (TutorialGameHandler.movementArrowsAbsorbed == i)
			{
				wasd[i].SetActive(true);
			}
			else
			{
				wasd[i].SetActive(false);
			}
		}
		if (TutorialGameHandler.movementArrowsAbsorbed >= wasd.Length - 1)
		{
			this.visualReferences.keyboardIndicator.gameObject.SetActive(false);
			this.textReferences_gamePad.keyboardIndicator.gameObject.SetActive(false);
			this.textReferences_keyboard.keyboardIndicator.gameObject.SetActive(false);
		}
		if (PlayerHandler.Get().NumberOfPlayers() == 0)
		{
			return;
		}
		ReadOnlyArray<Gamepad> all = Gamepad.all;
		Player player = PlayerHandler.Get().GetPlayer(1);
		for (int j = 0; j < all.Count; j++)
		{
			if (TutorialGameHandler.SwapToGamePadNextUpdate || ((player.inputDevice == null || all[j].deviceId != player.inputDevice.deviceId) && (all[j].buttonEast.isPressed || all[j].buttonNorth.isPressed || all[j].buttonWest.isPressed || all[j].buttonSouth.isPressed || all[j].startButton.isPressed || all[j].selectButton.isPressed)))
			{
				TutorialGameHandler.SwapToGamePadNextUpdate = false;
				player.UsesKeyboardAndMouse = false;
				player.inputDevice = all[j];
				PlayerInput component = this.inputUpdater.GetComponent<PlayerInput>();
				this.inputUpdater.Init(player.Id);
				component.ActivateInput();
				this.visualReferences = this.textReferences_gamePad;
				this.textReferences_gamePad.parent.SetActive(true);
				this.textReferences_keyboard.parent.SetActive(false);
				return;
			}
		}
		Keyboard current = Keyboard.current;
		Mouse current2 = Mouse.current;
		if (!player.UsesKeyboardAndMouse && (current.anyKey.isPressed || current2.leftButton.isPressed || current2.rightButton.isPressed || current2.middleButton.isPressed || current2.backButton.isPressed || current2.forwardButton.isPressed))
		{
			player.UsesKeyboardAndMouse = true;
			player.inputDevice = null;
			PlayerInput component2 = this.inputUpdater.GetComponent<PlayerInput>();
			this.inputUpdater.Init(player.Id);
			component2.SwitchCurrentControlScheme("KeyboardAndMouse", new InputDevice[]
			{
				current,
				current2
			});
			component2.ActivateInput();
			this.visualReferences = this.textReferences_keyboard;
			this.textReferences_gamePad.parent.SetActive(false);
			this.textReferences_keyboard.parent.SetActive(true);
			return;
		}
	}

	// Token: 0x06000C9B RID: 3227 RVA: 0x00075FDC File Offset: 0x000741DC
	public override void UpdateSim(Fix SimDeltaTime)
	{
		Player player = PlayerHandler.Get().GetPlayer(1);
		player.ExtraLife = ReviveStatus.permanentRevive;
		int num = 0;
		while (num <= TutorialGameHandler.movementArrowsAbsorbed && num < this.arrows.Length)
		{
			if (this.arrows[num] != null && !this.arrows[num].gameObject.activeInHierarchy)
			{
				this.arrows[num].gameObject.SetActive(true);
			}
			num++;
		}
		if (TutorialGameHandler.movementArrowsAbsorbed > 3 && this.bowPickup != null && !this.bowPickup.IsDestroyed && !this.bowPickup.gameObject.activeInHierarchy)
		{
			this.bowPickup.gameObject.SetActive(true);
		}
		if (this.hasDash && player.AbilityButtonIsDown(2))
		{
			this.textReferences_gamePad.clickToDashText.SetActive(false);
			this.textReferences_keyboard.clickToDashText.SetActive(false);
			this.timePassedSinceDash = Fix.Zero;
			this.hasDashed = true;
			if (Time.timeSinceLevelLoad < 9f)
			{
				AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.ClearTheTutorialInLessThan9Seconds);
			}
		}
		if (this.hasDashed)
		{
			this.timePassedSinceDash += SimDeltaTime;
			if (this.hasPlayedJingle && this.timePassedSinceDash > this.DelayOfYouWinJingle)
			{
				AudioManager.Get().Play("accept2");
				this.hasPlayedJingle = false;
			}
			if (this.timePassedSinceDash > this.DelayAfterCompletedTutorial)
			{
				this.ExitTutorial();
			}
		}
		if (player.SelectButton_isDown())
		{
			this.ExitTutorial();
		}
	}

	// Token: 0x06000C9C RID: 3228 RVA: 0x0007615E File Offset: 0x0007435E
	private void ExitTutorial()
	{
		PlayerHandler.Get().PlayerList().Clear();
		TutorialGameHandler.isInTutorial = false;
		Updater.PreLevelLoad();
		SceneManager.LoadScene("MainMenu");
		Updater.PostLevelLoad();
	}

	// Token: 0x06000C9D RID: 3229 RVA: 0x0007618C File Offset: 0x0007438C
	private void Awake()
	{
		TutorialGameHandler.selfRef = this;
		TutorialGameHandler.isInTutorial = true;
		this.hasPlayedJingle = true;
		this.visualReferences = this.textReferences_keyboard;
		this.textReferences_gamePad.parent.SetActive(false);
		this.textReferences_keyboard.parent.SetActive(true);
		this.textReferences_keyboard.holdToGrenadeText.SetActive(false);
		this.textReferences_keyboard.holdToShootText.SetActive(false);
		this.textReferences_gamePad.holdToGrenadeText.SetActive(false);
		this.textReferences_gamePad.holdToShootText.SetActive(false);
		GameLobby.isOnlineGame = false;
		TutorialGameHandler.movementArrowsAbsorbed = 0;
		Shader.SetGlobalFloat("_Timestop01", 1f);
		Constants.leveltype = LevelType.grass;
		Updater.RegisterUpdatable(this);
		List<Player> list = new List<Player>(1);
		Player player = new Player
		{
			isProtectedFromTimeStop = true,
			stillAliveThisRound = true,
			Scale = Fix.One,
			SpawnPosition = this.playerSpawn,
			CanUseAbilities = true,
			Color = this.yellowSlimeMaterial,
			Id = 1,
			IsLocalPlayer = true,
			Team = 1,
			Position = this.playerSpawn,
			playersAndClonesStillAlive = 1
		};
		player.IsLocalPlayer = true;
		player.isProtectedFromTimeStop = true;
		player.UsesKeyboardAndMouse = true;
		player.ExtraLife = ReviveStatus.willReviveOnDeath;
		list.Add(player);
		PlayerHandler.Get().SetPlayerList(list);
		this.inputUpdater = UnityEngine.Object.Instantiate<InputUpdater>(this.InputUpdaterPrefab);
		PlayerInput component = this.inputUpdater.GetComponent<PlayerInput>();
		this.inputUpdater.Claim(player.Id);
		this.inputUpdater.Init(player.Id);
		component.ActivateInput();
		PlayerHandler.Get().ResetForNextStage();
		for (int i = 0; i < PlayerHandler.Get().PlayerList().Count; i++)
		{
			PlayerHandler.Get().PlayerList()[i].isProtectedFromTimeStop = false;
		}
		GameTime.PlayerTimeScale = Fix.One;
		List<Player> list2 = PlayerHandler.Get().PlayerList();
		for (int j = 0; j < list2.Count; j++)
		{
			list2[j].WonThisRound = false;
			list2[j].KillsAtStartOfRound = list2[j].Kills;
			list2[j].CauseOfDeath = CauseOfDeath.NotDeadYet;
		}
	}

	// Token: 0x06000C9E RID: 3230 RVA: 0x000763BD File Offset: 0x000745BD
	private void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere((Vector3)this.playerSpawn, 0.5f);
	}

	// Token: 0x04000F20 RID: 3872
	public Material yellowSlimeMaterial;

	// Token: 0x04000F21 RID: 3873
	public InputUpdater InputUpdaterPrefab;

	// Token: 0x04000F22 RID: 3874
	public TutorialArrow[] arrows;

	// Token: 0x04000F23 RID: 3875
	public TutorialGameHandler.TutorialSceneReferences textReferences_keyboard;

	// Token: 0x04000F24 RID: 3876
	public TutorialGameHandler.TutorialSceneReferences textReferences_gamePad;

	// Token: 0x04000F25 RID: 3877
	private TutorialGameHandler.TutorialSceneReferences visualReferences;

	// Token: 0x04000F26 RID: 3878
	public TutorialArrowPickup bowPickup;

	// Token: 0x04000F27 RID: 3879
	public TutorialArrowPickup grenadePickup;

	// Token: 0x04000F28 RID: 3880
	public TutorialArrowPickup dashPickup;

	// Token: 0x04000F29 RID: 3881
	public Sprite[] abilitySprites;

	// Token: 0x04000F2A RID: 3882
	public Fix[] cooldowns;

	// Token: 0x04000F2B RID: 3883
	public AnimateGround[] groundsWithDummies;

	// Token: 0x04000F2C RID: 3884
	private static int movementArrowsAbsorbed;

	// Token: 0x04000F2D RID: 3885
	private bool hasDash;

	// Token: 0x04000F2E RID: 3886
	private static TutorialGameHandler selfRef;

	// Token: 0x04000F2F RID: 3887
	public static bool SwapToGamePadNextUpdate;

	// Token: 0x04000F30 RID: 3888
	private bool hasPlayedJingle;

	// Token: 0x04000F31 RID: 3889
	public Fix DelayAfterCompletedTutorial = Fix.One;

	// Token: 0x04000F32 RID: 3890
	public Fix DelayOfYouWinJingle;

	// Token: 0x04000F33 RID: 3891
	private bool hasDashed;

	// Token: 0x04000F34 RID: 3892
	private Fix timePassedSinceDash;

	// Token: 0x04000F35 RID: 3893
	public Vec2 playerSpawn;

	// Token: 0x04000F36 RID: 3894
	private InputUpdater inputUpdater;

	// Token: 0x04000F37 RID: 3895
	public static bool isInTutorial;

	// Token: 0x020001B4 RID: 436
	[Serializable]
	public struct TutorialSceneReferences
	{
		// Token: 0x040010BA RID: 4282
		public GameObject[] wasd;

		// Token: 0x040010BB RID: 4283
		public SpriteRenderer keyboardIndicator;

		// Token: 0x040010BC RID: 4284
		public GameObject holdToShootText;

		// Token: 0x040010BD RID: 4285
		public GameObject holdToGrenadeText;

		// Token: 0x040010BE RID: 4286
		public GameObject clickToDashText;

		// Token: 0x040010BF RID: 4287
		public GameObject parent;
	}
}
