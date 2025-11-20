using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000118 RID: 280
public class MenuAbilitySelector : MonoBehaviour
{
	// Token: 0x06000A00 RID: 2560 RVA: 0x00061E58 File Offset: 0x00060058
	private void Awake()
	{
		this.mgas = base.GetComponent<MidGameAbilitySelect>();
		List<Player> list = new List<Player>();
		list.Add(new Player(1, 1));
		PlayerHandler.Get().SetPlayerList(list);
		List<GameObject> list2 = new List<GameObject>();
		list2.Add(this.mgas.AbilityIcons.sprites[0].associatedGameObject);
		list2.Add(this.mgas.AbilityIcons.sprites[1].associatedGameObject);
		list2.Add(this.mgas.AbilityIcons.sprites[2].associatedGameObject);
		list[0].Abilities = list2;
		List<Sprite> list3 = new List<Sprite>();
		list3.Add(this.mgas.AbilityIcons.sprites[0].sprite);
		list3.Add(this.mgas.AbilityIcons.sprites[1].sprite);
		list3.Add(this.mgas.AbilityIcons.sprites[2].sprite);
		list[0].AbilityIcons = list3;
		this.mgas.SetPlayer(1);
		this.playerId = 1;
		InputUpdater[] array = UnityEngine.Object.FindObjectsOfType<InputUpdater>();
		int num = 0;
		while (num < array.Length && num < list.Count)
		{
			array[num].Init(list[num].Id);
			num++;
		}
	}

	// Token: 0x06000A01 RID: 2561 RVA: 0x00061FC6 File Offset: 0x000601C6
	private void SetReady()
	{
	}

	// Token: 0x06000A02 RID: 2562 RVA: 0x00061FC8 File Offset: 0x000601C8
	private void Update()
	{
		Player player = PlayerHandler.Get().GetPlayer(this.playerId);
		if (player.StartButton_isDown() || player.JumpButton_isDown())
		{
			this.SetReady();
		}
	}

	// Token: 0x04000C7F RID: 3199
	private MidGameAbilitySelect mgas;

	// Token: 0x04000C80 RID: 3200
	private int playerId;
}
