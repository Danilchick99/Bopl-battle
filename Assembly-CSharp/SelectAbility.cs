using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Token: 0x02000124 RID: 292
public class SelectAbility : SelectableMonoBehaviour
{
	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x06000A53 RID: 2643 RVA: 0x000642FC File Offset: 0x000624FC
	public int SelectedIndex
	{
		get
		{
			return this.selectedIndex;
		}
	}

	// Token: 0x06000A54 RID: 2644 RVA: 0x00064304 File Offset: 0x00062504
	public void DisableAbility()
	{
		this.abilityIconRenderer.enabled = false;
		this.BorderRenderer.enabled = false;
		this.circlesRenderer.enabled = false;
		base.enabled = false;
		this.Skip = true;
	}

	// Token: 0x06000A55 RID: 2645 RVA: 0x00064338 File Offset: 0x00062538
	public void EnableAbility()
	{
		this.abilityIconRenderer.enabled = true;
		this.BorderRenderer.enabled = true;
		this.circlesRenderer.enabled = true;
		this.Skip = false;
	}

	// Token: 0x06000A56 RID: 2646 RVA: 0x00064368 File Offset: 0x00062568
	private void Awake()
	{
		this.animateCircle = base.GetComponent<AnimateTransformUI>();
		this.text.font = LocalizedText.localizationTable.GetFont(Settings.Get().Language, false);
		this.selectedIndex = this.abilityIcons.IndexOf(this.abilityIconRenderer.sprite);
	}

	// Token: 0x06000A57 RID: 2647 RVA: 0x000643C0 File Offset: 0x000625C0
	public override void SetToPlayerChoices(Player player, int index)
	{
		if (Settings.Get().NumberOfAbilities == 3)
		{
			if (index == 2)
			{
				index = 1;
			}
			else if (index == 1)
			{
				index = 2;
			}
		}
		if (index >= player.Abilities.Count)
		{
			return;
		}
		string name = player.Abilities[index].name;
		int index2 = this.selectedIndex;
		for (int i = 0; i < this.abilityIcons.sprites.Count; i++)
		{
			if (this.abilityIcons.sprites[i].name == name)
			{
				index2 = i;
			}
		}
		this.Select(index2);
	}

	// Token: 0x06000A58 RID: 2648 RVA: 0x00064454 File Offset: 0x00062654
	public override void Select(int index)
	{
		if (index < 0)
		{
			index = this.selectedIndex;
		}
		else if (index == 0)
		{
			index = ((this.selectedIndex == 1) ? (this.abilityIcons.sprites.Count - 1) : 1);
		}
		this.selectedIndex = index;
		this.text.text = LocalizedText.localizationTable.GetText(this.abilityIcons.sprites[this.selectedIndex].name.ToLower(), Settings.Get().Language);
		if (SteamManager.instance.dlc.HasDLC() || this.selectedIndex < this.csb.abilityGrid.abilityIcons_demo.sprites.Count)
		{
			this.abilityIconRenderer.sprite = this.abilityIcons.sprites[this.selectedIndex].sprite;
			this.abilityIconLockRenderer.enabled = false;
			return;
		}
		this.abilityIconRenderer.sprite = this.abilityIcons.sprites[this.selectedIndex].sprite;
		this.abilityIconLockRenderer.enabled = true;
	}

	// Token: 0x06000A59 RID: 2649 RVA: 0x00064570 File Offset: 0x00062770
	public void PlayScaleAnimation()
	{
		this.animateCircle.Animate();
	}

	// Token: 0x06000A5A RID: 2650 RVA: 0x0006457D File Offset: 0x0006277D
	public void PlayDelayedScaleAnimation(float delay)
	{
		this.timeBeforeNewScaleAnimation = delay;
	}

	// Token: 0x06000A5B RID: 2651 RVA: 0x00064588 File Offset: 0x00062788
	public override void Move(bool moveRight)
	{
		if (this.Skip || this.csb.menuState == CharSelectMenu.abilityGrid)
		{
			return;
		}
		this.animateCircle.Animate();
		int num = moveRight ? 1 : -1;
		int index = (this.selectedIndex + num + this.abilityIcons.sprites.Count) % this.abilityIcons.sprites.Count;
		this.Select(index);
		AudioManager.Get().Play("navigateMenu2");
	}

	// Token: 0x06000A5C RID: 2652 RVA: 0x00064600 File Offset: 0x00062800
	public override void UpdatePlayerInit(ref PlayerInit init, int index)
	{
		int num = (Settings.Get() == null) ? 3 : Settings.Get().NumberOfAbilities;
		int num2 = this.selectedIndex;
		if (!SteamManager.instance.dlc.HasDLC() && this.selectedIndex >= this.csb.abilityGrid.abilityIcons_demo.sprites.Count)
		{
			num2 = 1;
		}
		if (num == 3)
		{
			switch (index)
			{
			case 0:
				init.ability0 = num2;
				return;
			case 1:
				init.ability2 = num2;
				return;
			case 2:
				init.ability1 = num2;
				return;
			default:
				return;
			}
		}
		else
		{
			switch (index)
			{
			case 0:
				init.ability0 = num2;
				return;
			case 1:
				init.ability1 = num2;
				return;
			case 2:
				init.ability2 = num2;
				return;
			default:
				return;
			}
		}
	}

	// Token: 0x06000A5D RID: 2653 RVA: 0x000646BC File Offset: 0x000628BC
	private void Update()
	{
		if (((Settings.Get() == null) ? 3 : Settings.Get().NumberOfAbilities) == 3)
		{
			this.circlesRenderer.sprite = this.circlesSprite_3;
		}
		else
		{
			this.circlesRenderer.sprite = this.circlesSprite_1_2;
		}
		this.timeBeforeNewScaleAnimation -= Time.deltaTime;
		if (this.timeBeforeNewScaleAnimation < 0f)
		{
			this.animateCircle.Animate();
			this.timeBeforeNewScaleAnimation = 1E+10f;
		}
		Keyboard current = Keyboard.current;
		Gamepad currentGamePad = this.csb.currentGamePad;
		if ((this.csb.UseskeyboardMouse && (current.dKey.wasPressedThisFrame || current.rightArrowKey.wasPressedThisFrame)) || (currentGamePad != null && (currentGamePad.leftStick.right.wasPressedThisFrame || currentGamePad.dpad.right.wasPressedThisFrame)))
		{
			this.Move(true);
			return;
		}
		if ((this.csb.UseskeyboardMouse && (current.aKey.wasPressedThisFrame || current.leftArrowKey.wasPressedThisFrame)) || (currentGamePad != null && (currentGamePad.leftStick.left.wasPressedThisFrame || currentGamePad.dpad.left.wasPressedThisFrame)))
		{
			this.Move(false);
		}
	}

	// Token: 0x04000CE3 RID: 3299
	public CharacterSelectBox csb;

	// Token: 0x04000CE4 RID: 3300
	public NamedSpriteList abilityIcons;

	// Token: 0x04000CE5 RID: 3301
	public Image abilityIconRenderer;

	// Token: 0x04000CE6 RID: 3302
	public Image abilityIconLockRenderer;

	// Token: 0x04000CE7 RID: 3303
	public Image BorderRenderer;

	// Token: 0x04000CE8 RID: 3304
	public Image circlesRenderer;

	// Token: 0x04000CE9 RID: 3305
	private int selectedIndex = 1;

	// Token: 0x04000CEA RID: 3306
	public Sprite circlesSprite_1_2;

	// Token: 0x04000CEB RID: 3307
	public Sprite circlesSprite_3;

	// Token: 0x04000CEC RID: 3308
	private AnimateTransformUI animateCircle;

	// Token: 0x04000CED RID: 3309
	private float timeBeforeNewScaleAnimation = 1E+09f;
}
