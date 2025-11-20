using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x02000099 RID: 153
public class DummyGameHandler : MonoBehaviour
{
	// Token: 0x060005D8 RID: 1496 RVA: 0x0004156D File Offset: 0x0003F76D
	private void Start()
	{
		Shader.SetGlobalFloat("_Timestop01", 1f);
		AudioManager.Get().OnMatchEnded(true);
		AudioManager.Get().OnMatchStarted();
	}

	// Token: 0x060005D9 RID: 1497 RVA: 0x00041594 File Offset: 0x0003F794
	private void Awake()
	{
		GameSession.Init();
		TutorialGameHandler.isInTutorial = true;
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		this.localPlayerId = 1;
		Constants.leveltype = this.levelType;
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			if (commandLineArgs[i].StartsWith("PLAYERID="))
			{
				this.localPlayerId = int.Parse(commandLineArgs[i].Substring("PLAYERID=".Length));
			}
		}
		List<Player> list = new List<Player>();
		for (int j = 0; j < this.playerObjects.Length; j++)
		{
			Player player = new Player(this.playerObjects[j].GetPlayerId(), j);
			player.Color = this.playerObjects[j].GetComponentInChildren<SpriteRenderer>().material;
			player.playersAndClonesStillAlive = 1;
			if (j == 0)
			{
				player.UsesKeyboardAndMouse = true;
			}
			else
			{
				player.UsesKeyboardAndMouse = false;
			}
			player.CurrentAbilities = new List<GameObject>();
			for (int k = 0; k < this.playerObjects[j].abilities.Count; k++)
			{
				player.CurrentAbilities.Add(this.playerObjects[j].abilities[k].gameObject);
				this.playerObjects[j].AbilityReadyIndicators[k].GetComponent<SpriteRenderer>().sprite = this.playerObjects[j].abilityIconsFull.FindSprite(this.playerObjects[j].abilities[k].gameObject.name);
			}
			list.Add(player);
		}
		PlayerHandler.Get().SetPlayerList(list);
		if (!this.useListOfInputUpdaters)
		{
			UnityEngine.Object.FindObjectOfType<InputUpdater>().Init(this.localPlayerId);
			return;
		}
		int num = 0;
		while (num < this.inputUpdaters.Length && num < this.playerObjects.Length)
		{
			int playerId = this.playerObjects[num].GetPlayerId();
			if (this.inputUpdaters[num].GetComponent<PlayerInput>().devices.Count > 0)
			{
				PlayerHandler.Get().GetPlayer(playerId).inputDevice = this.inputUpdaters[num].GetComponent<PlayerInput>().devices[0];
			}
			this.inputUpdaters[num].Init(playerId);
			num++;
		}
	}

	// Token: 0x04000770 RID: 1904
	public SlimeController[] playerObjects;

	// Token: 0x04000771 RID: 1905
	public InputUpdater[] inputUpdaters;

	// Token: 0x04000772 RID: 1906
	public bool useListOfInputUpdaters;

	// Token: 0x04000773 RID: 1907
	private int localPlayerId;

	// Token: 0x04000774 RID: 1908
	public LevelType levelType;
}
