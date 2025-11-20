using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000DC RID: 220
public class RandomAbility : MonoUpdatable, IAbilityComponent, IPlayerIdHolder
{
	// Token: 0x0600080E RID: 2062 RVA: 0x0005307F File Offset: 0x0005127F
	public void ExitAbility(AbilityExitInfo info)
	{
		this.ability.ExitAbility(info);
	}

	// Token: 0x0600080F RID: 2063 RVA: 0x0005308D File Offset: 0x0005128D
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x06000810 RID: 2064 RVA: 0x00053090 File Offset: 0x00051290
	public static NamedSprite GetRandomAbilityPrefab(NamedSpriteList abilityIcons, NamedSpriteList abilityIcons_demo)
	{
		NamedSpriteList namedSpriteList = SteamManager.instance.dlc.HasDLC() ? abilityIcons : abilityIcons_demo;
		int num = namedSpriteList.sprites.Count;
		num -= 2;
		int index = Updater.RandomInt(0, num) + 2;
		return namedSpriteList.sprites[index];
	}

	// Token: 0x06000811 RID: 2065 RVA: 0x000530D8 File Offset: 0x000512D8
	public static NamedSprite GetRandomAbilityPrefab(NamedSpriteList abilityIcons, NamedSpriteList abilityIcons_demo, Sprite notAllowedSprite)
	{
		NamedSpriteList namedSpriteList = (SteamManager.instance != null && SteamManager.instance.dlc.HasDLC()) ? abilityIcons : abilityIcons_demo;
		int num = namedSpriteList.IndexOf(notAllowedSprite) - 2;
		if (num <= 0)
		{
			num = 100000;
		}
		int num2 = namedSpriteList.sprites.Count;
		num2 -= 2;
		int num3 = Updater.RandomInt(0, num2 - 1);
		if (num3 >= num)
		{
			num3 = (num3 + 1) % num2;
		}
		num3 += 2;
		return namedSpriteList.sprites[num3];
	}

	// Token: 0x06000812 RID: 2066 RVA: 0x00053151 File Offset: 0x00051351
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.ability = base.GetComponent<Ability>();
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x06000813 RID: 2067 RVA: 0x00053174 File Offset: 0x00051374
	public void OnEnterAbility()
	{
		this.ExitAbility(new AbilityExitInfo
		{
			groundedSpeed = Fix.Zero,
			position = this.fixTrans.position
		});
	}

	// Token: 0x06000814 RID: 2068 RVA: 0x000531AE File Offset: 0x000513AE
	public void SetPlayerId(int id)
	{
	}

	// Token: 0x06000815 RID: 2069 RVA: 0x000531B0 File Offset: 0x000513B0
	public int GetPlayerId()
	{
		return this.ability.GetPlayerInfo().playerId;
	}

	// Token: 0x06000816 RID: 2070 RVA: 0x000531C2 File Offset: 0x000513C2
	public Material GetPlayerMaterial()
	{
		return this.ability.GetPlayerMaterial();
	}

	// Token: 0x06000817 RID: 2071 RVA: 0x000531CF File Offset: 0x000513CF
	public override void Init()
	{
	}

	// Token: 0x06000818 RID: 2072 RVA: 0x000531D1 File Offset: 0x000513D1
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x04000A34 RID: 2612
	public NamedSpriteList abilityIcons;

	// Token: 0x04000A35 RID: 2613
	public NamedSpriteList abilityIcons_demo;

	// Token: 0x04000A36 RID: 2614
	private Ability ability;

	// Token: 0x04000A37 RID: 2615
	private FixTransform fixTrans;
}
