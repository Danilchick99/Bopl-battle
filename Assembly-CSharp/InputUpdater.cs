using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

// Token: 0x0200014C RID: 332
public class InputUpdater : MonoBehaviour
{
	// Token: 0x06000B9F RID: 2975 RVA: 0x0006D090 File Offset: 0x0006B290
	public int GetClaimerId()
	{
		return this.ClaimerId;
	}

	// Token: 0x06000BA0 RID: 2976 RVA: 0x0006D098 File Offset: 0x0006B298
	public void Claim(int playerId)
	{
		this.ClaimerId = playerId;
	}

	// Token: 0x06000BA1 RID: 2977 RVA: 0x0006D0A1 File Offset: 0x0006B2A1
	public void UnClaim()
	{
		this.ClaimerId = -1;
	}

	// Token: 0x06000BA2 RID: 2978 RVA: 0x0006D0AA File Offset: 0x0006B2AA
	public bool HasBeenClaimed()
	{
		return this.ClaimerId >= 0;
	}

	// Token: 0x06000BA3 RID: 2979 RVA: 0x0006D0B8 File Offset: 0x0006B2B8
	public void Init(int playerId)
	{
		if (GameLobby.isPlayingAReplay)
		{
			return;
		}
		this.hasBeenInited = true;
		this.playerInput = base.GetComponent<PlayerInput>();
		this.linkedPlayer = PlayerHandler.Get().GetPlayer(playerId);
		this.mainCam = Camera.main;
		this.timeRumbling = 0f;
		this.prevRumbleState = Rumble.None;
		if (!this.linkedPlayer.UsesKeyboardAndMouse)
		{
			if (this.linkedPlayer.PlayerHasValidGamepad())
			{
				this.playerInput.SwitchCurrentControlScheme("GamePad", new InputDevice[]
				{
					this.linkedPlayer.inputDevice
				});
				this.controlSchemeHasBeenInitialized = true;
			}
			else
			{
				this.controlSchemeHasBeenInitialized = false;
			}
		}
		if (this.linkedPlayer.CustomKeyBinding != null)
		{
			for (int i = 0; i < this.linkedPlayer.CustomKeyBinding.Length; i++)
			{
				if (this.linkedPlayer.CustomKeyBinding[i] != null)
				{
					this.playerInput.currentActionMap.FindAction(InputUpdater.swappableControls[i], false).ApplyBindingOverride(this.linkedPlayer.CustomKeyBinding[i].path, null, null);
				}
			}
			return;
		}
		for (int j = 0; j < this.playerInput.currentActionMap.actions.Count; j++)
		{
			int bindingIndex = 0;
			if (this.linkedPlayer.UsesKeyboardAndMouse && j <= 4 && j > 0)
			{
				bindingIndex = 1;
			}
			if (this.playerInput.currentActionMap.actions[j].controls.Count == 0)
			{
				this.playerInput.currentActionMap.actions[j].ApplyBindingOverride(bindingIndex, default(InputBinding));
				if (this.linkedPlayer.UsesKeyboardAndMouse && j == 4)
				{
					this.playerInput.currentActionMap.actions[j].ApplyBindingOverride(2, default(InputBinding));
					this.playerInput.currentActionMap.actions[j].ApplyBindingOverride(3, default(InputBinding));
				}
			}
		}
	}

	// Token: 0x06000BA4 RID: 2980 RVA: 0x0006D2BC File Offset: 0x0006B4BC
	private void Awake()
	{
		if (!InputUpdater.IsPollingFreqSet)
		{
			InputSystem.pollingFrequency = 120f;
		}
		InputUpdater.IsPollingFreqSet = true;
	}

	// Token: 0x06000BA5 RID: 2981 RVA: 0x0006D2D8 File Offset: 0x0006B4D8
	private void SetMotorSpeeds(Vector2 speeds)
	{
		ReadOnlyArray<Gamepad> all = Gamepad.all;
		for (int i = 0; i < all.Count; i++)
		{
			ReadOnlyArray<InputDevice> devices = this.playerInput.devices;
			for (int j = 0; j < devices.Count; j++)
			{
				if (all[i].deviceId == devices[j].deviceId)
				{
					if (Settings.Get().Rumble == 2)
					{
						all[i].SetMotorSpeeds(speeds.x * 3f, speeds.y * 3f);
					}
					else
					{
						all[i].SetMotorSpeeds(speeds.x, speeds.y);
					}
				}
			}
		}
	}

	// Token: 0x06000BA6 RID: 2982 RVA: 0x0006D38C File Offset: 0x0006B58C
	private void PauseMotorSpeeds()
	{
		ReadOnlyArray<Gamepad> all = Gamepad.all;
		for (int i = 0; i < all.Count; i++)
		{
			ReadOnlyArray<InputDevice> devices = this.playerInput.devices;
			for (int j = 0; j < devices.Count; j++)
			{
				if (all[i].deviceId == devices[j].deviceId)
				{
					all[i].ResetHaptics();
				}
			}
		}
	}

	// Token: 0x06000BA7 RID: 2983 RVA: 0x0006D3F8 File Offset: 0x0006B5F8
	public static void PauseAllRumble()
	{
		ReadOnlyArray<Gamepad> all = Gamepad.all;
		for (int i = 0; i < all.Count; i++)
		{
			all[i].ResetHaptics();
		}
	}

	// Token: 0x06000BA8 RID: 2984 RVA: 0x0006D42C File Offset: 0x0006B62C
	private void Update()
	{
		if (this.linkedPlayer == null || GameLobby.isPlayingAReplay)
		{
			return;
		}
		if (this.linkedPlayer.ignoreAllInputs)
		{
			return;
		}
		if (this.hasBeenInited && !this.controlSchemeHasBeenInitialized && !this.linkedPlayer.UsesKeyboardAndMouse && !GameLobby.isPlayingAReplay && this.linkedPlayer.PlayerHasValidGamepad())
		{
			this.playerInput.SwitchCurrentControlScheme("GamePad", new InputDevice[]
			{
				this.linkedPlayer.inputDevice
			});
			this.controlSchemeHasBeenInitialized = true;
		}
		if (Settings.Get().Rumble != 0)
		{
			if (this.linkedPlayer.RumbleState == Rumble.BuildTension)
			{
				this.timeRumbling = 0f;
				if (this.prevRumbleState != Rumble.BuildTension)
				{
					this.SetMotorSpeeds(this.ExtraSmallRumbleMotorSpeeds);
				}
			}
			bool flag = this.linkedPlayer.RumbleState == Rumble.Small || this.linkedPlayer.RumbleState == Rumble.Big;
			if ((this.linkedPlayer.RumbleState == Rumble.Small || this.linkedPlayer.RumbleState == Rumble.Big) && this.prevRumbleState != Rumble.Small && this.prevRumbleState != Rumble.Big)
			{
				this.timeRumbling = 0f;
				if (this.linkedPlayer.RumbleState == Rumble.Small)
				{
					this.SetMotorSpeeds(this.SmallRumbleMotorSpeeds);
				}
				else
				{
					this.SetMotorSpeeds(this.BigRumbleMotorSpeeds);
				}
			}
			this.timeRumbling = (flag ? (this.timeRumbling + Time.deltaTime) : 0f);
			if (this.timeRumbling > this.rumbleSeconds)
			{
				this.PauseMotorSpeeds();
				this.linkedPlayer.Rumble(Rumble.None);
			}
			else if (this.linkedPlayer.RumbleState == Rumble.None && this.prevRumbleState != Rumble.None)
			{
				this.timeRumbling = 0f;
				this.CurrentTension = Vector2.zero;
				this.PauseMotorSpeeds();
			}
			this.prevRumbleState = this.linkedPlayer.RumbleState;
		}
		if (this.linkedPlayer.UsesKeyboardAndMouse)
		{
			if (this.mainCam == null)
			{
				this.mainCam = Camera.main;
			}
			Vector2 vector = this.mainCam.ScreenToWorldPoint(this.mousePos);
			this.linkedPlayer.mouseWorldPos = vector;
			Vector2 b = (Vector2)((this.linkedPlayer.InSparkShot || this.linkedPlayer.InPlatformTransform || this.linkedPlayer.InMachoThrow) ? this.linkedPlayer.CustomAimAbilityPosition : this.linkedPlayer.Position);
			Vector2 v = vector - b;
			if (v.SqrMagnitude() < 0.2f)
			{
				v = Vector2.zero;
			}
			else
			{
				v = v.normalized;
			}
			bool w_IS_DOWN = this.inputProfile.w_IS_DOWN;
			bool a_IS_DOWN = this.inputProfile.a_IS_DOWN;
			bool s_IS_DOWN = this.inputProfile.s_IS_DOWN;
			bool d_IS_DOWN = this.inputProfile.d_IS_DOWN;
			this.inputProfile.joystickAngleByte = Player.InputProfile.JoyStickAngleByteFromVector((Vec2)v);
		}
		else
		{
			Vector2 v2 = this.ControllerMoveVector();
			if (v2.sqrMagnitude < (float)Constants.DEADZONE * (float)Constants.DEADZONE)
			{
				v2 = Vector2.zero;
			}
			else
			{
				v2 = v2.normalized;
			}
			this.inputProfile.joystickAngleByte = Player.InputProfile.JoyStickAngleByteFromVector((Vec2)v2);
		}
		this.linkedPlayer.ForceSetInputProfile(this.inputProfile.startButton_IS_DOWN, this.inputProfile.selectButton_IS_DOWN, this.inputProfile.jumpButton_IS_DOWN, this.inputProfile.firstAbilityButton_IS_DOWN, this.inputProfile.secondAbilityButton_IS_DOWN, this.inputProfile.thirdAbilityButton_IS_DOWN, this.inputProfile.joystickAngleByte, this.inputProfile.w_IS_DOWN, this.inputProfile.a_IS_DOWN, this.inputProfile.s_IS_DOWN, this.inputProfile.d_IS_DOWN);
	}

	// Token: 0x06000BA9 RID: 2985 RVA: 0x0006D7CC File Offset: 0x0006B9CC
	public Vector2 ControllerMoveVector()
	{
		float sqrMagnitude = this.move0.sqrMagnitude;
		float sqrMagnitude2 = this.move1.sqrMagnitude;
		float sqrMagnitude3 = this.move2.sqrMagnitude;
		if (sqrMagnitude >= sqrMagnitude2 && sqrMagnitude >= sqrMagnitude3)
		{
			return this.move0;
		}
		if (sqrMagnitude2 >= sqrMagnitude && sqrMagnitude2 >= sqrMagnitude3)
		{
			return this.move1;
		}
		if (sqrMagnitude3 >= sqrMagnitude && sqrMagnitude3 >= sqrMagnitude2)
		{
			return this.move2;
		}
		return this.move0;
	}

	// Token: 0x06000BAA RID: 2986 RVA: 0x0006D830 File Offset: 0x0006BA30
	public void OnW(InputAction.CallbackContext context)
	{
		this.inputProfile.UsesMouse = true;
		this.inputProfile.w_IS_DOWN = context.ReadValueAsButton();
	}

	// Token: 0x06000BAB RID: 2987 RVA: 0x0006D850 File Offset: 0x0006BA50
	public void OnA(InputAction.CallbackContext context)
	{
		this.inputProfile.UsesMouse = true;
		this.inputProfile.a_IS_DOWN = context.ReadValueAsButton();
	}

	// Token: 0x06000BAC RID: 2988 RVA: 0x0006D870 File Offset: 0x0006BA70
	public void OnS(InputAction.CallbackContext context)
	{
		this.inputProfile.UsesMouse = true;
		this.inputProfile.s_IS_DOWN = context.ReadValueAsButton();
	}

	// Token: 0x06000BAD RID: 2989 RVA: 0x0006D890 File Offset: 0x0006BA90
	public void OnD(InputAction.CallbackContext context)
	{
		this.inputProfile.UsesMouse = true;
		this.inputProfile.d_IS_DOWN = context.ReadValueAsButton();
	}

	// Token: 0x06000BAE RID: 2990 RVA: 0x0006D8B0 File Offset: 0x0006BAB0
	public void OnMove(InputAction.CallbackContext context)
	{
		this.move0 = context.ReadValue<Vector2>();
	}

	// Token: 0x06000BAF RID: 2991 RVA: 0x0006D8BF File Offset: 0x0006BABF
	public void OnMoveFallback0(InputAction.CallbackContext context)
	{
		this.move1 = context.ReadValue<Vector2>();
	}

	// Token: 0x06000BB0 RID: 2992 RVA: 0x0006D8CE File Offset: 0x0006BACE
	public void OnMoveFallback1(InputAction.CallbackContext context)
	{
		this.move2 = context.ReadValue<Vector2>();
	}

	// Token: 0x06000BB1 RID: 2993 RVA: 0x0006D8DD File Offset: 0x0006BADD
	public void OnJump(InputAction.CallbackContext context)
	{
		this.inputProfile.jumpButton_IS_DOWN = context.ReadValueAsButton();
	}

	// Token: 0x06000BB2 RID: 2994 RVA: 0x0006D8F1 File Offset: 0x0006BAF1
	public void OnAbility0(InputAction.CallbackContext context)
	{
		this.inputProfile.firstAbilityButton_IS_DOWN = context.ReadValueAsButton();
	}

	// Token: 0x06000BB3 RID: 2995 RVA: 0x0006D905 File Offset: 0x0006BB05
	public void OnAbility1(InputAction.CallbackContext context)
	{
		this.inputProfile.secondAbilityButton_IS_DOWN = context.ReadValueAsButton();
	}

	// Token: 0x06000BB4 RID: 2996 RVA: 0x0006D919 File Offset: 0x0006BB19
	public void OnAbility2(InputAction.CallbackContext context)
	{
		this.inputProfile.thirdAbilityButton_IS_DOWN = context.ReadValueAsButton();
	}

	// Token: 0x06000BB5 RID: 2997 RVA: 0x0006D92D File Offset: 0x0006BB2D
	public void OnStart(InputAction.CallbackContext context)
	{
		this.inputProfile.startButton_IS_DOWN = context.ReadValueAsButton();
	}

	// Token: 0x06000BB6 RID: 2998 RVA: 0x0006D941 File Offset: 0x0006BB41
	public void OnSelect(InputAction.CallbackContext context)
	{
		this.inputProfile.selectButton_IS_DOWN = context.ReadValueAsButton();
	}

	// Token: 0x06000BB7 RID: 2999 RVA: 0x0006D955 File Offset: 0x0006BB55
	public void OnAimPosition(InputAction.CallbackContext context)
	{
		this.inputProfile.UsesMouse = true;
		this.mousePos = context.ReadValue<Vector2>();
	}

	// Token: 0x06000BB8 RID: 3000 RVA: 0x0006D970 File Offset: 0x0006BB70
	public void OnControlsChanged()
	{
		this.inputProfile.Reset();
	}

	// Token: 0x04000E26 RID: 3622
	private static bool IsPollingFreqSet = false;

	// Token: 0x04000E27 RID: 3623
	private Player.InputProfile inputProfile = new Player.InputProfile();

	// Token: 0x04000E28 RID: 3624
	private Player linkedPlayer;

	// Token: 0x04000E29 RID: 3625
	private Camera mainCam;

	// Token: 0x04000E2A RID: 3626
	private PlayerInput playerInput;

	// Token: 0x04000E2B RID: 3627
	private int ClaimerId = -1;

	// Token: 0x04000E2C RID: 3628
	private static readonly string[] swappableControls = new string[]
	{
		"Jump",
		"Ability0",
		"Ability2",
		"Ability1",
		"W",
		"A",
		"S",
		"D"
	};

	// Token: 0x04000E2D RID: 3629
	private bool controlSchemeHasBeenInitialized;

	// Token: 0x04000E2E RID: 3630
	private bool hasBeenInited;

	// Token: 0x04000E2F RID: 3631
	private float timeRumbling;

	// Token: 0x04000E30 RID: 3632
	private Rumble prevRumbleState;

	// Token: 0x04000E31 RID: 3633
	public float rumbleSeconds = 2f;

	// Token: 0x04000E32 RID: 3634
	public Vector2 ExtraSmallRumbleMotorSpeeds = new Vector2(0.05f, 0.05f);

	// Token: 0x04000E33 RID: 3635
	public Vector2 SmallRumbleMotorSpeeds = new Vector2(0.2f, 0.1f);

	// Token: 0x04000E34 RID: 3636
	public Vector2 BigRumbleMotorSpeeds = new Vector2(0.4f, 0.3f);

	// Token: 0x04000E35 RID: 3637
	public float TensionAccelerationTime = 3f;

	// Token: 0x04000E36 RID: 3638
	private Vector2 CurrentTension = Vector2.zero;

	// Token: 0x04000E37 RID: 3639
	private Vector2 move0;

	// Token: 0x04000E38 RID: 3640
	private Vector2 move1;

	// Token: 0x04000E39 RID: 3641
	private Vector2 move2;

	// Token: 0x04000E3A RID: 3642
	private Vector2 mousePos;
}
