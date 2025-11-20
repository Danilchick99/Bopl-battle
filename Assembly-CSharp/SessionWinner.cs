using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000129 RID: 297
public class SessionWinner : MonoBehaviour
{
	// Token: 0x06000A6C RID: 2668 RVA: 0x0006508F File Offset: 0x0006328F
	private void Start()
	{
		this.time = 0f;
	}

	// Token: 0x06000A6D RID: 2669 RVA: 0x0006509C File Offset: 0x0006329C
	private void Update()
	{
		this.time += Time.deltaTime;
		bool flag = false;
		List<Player> list = PlayerHandler.Get().PlayerList();
		for (int i = 0; i < list.Count; i++)
		{
			flag |= list[i].StartButton_isDown_RAW();
		}
		if (flag && this.time > this.SecondsBeforeYouCanExit)
		{
			AudioManager.Get().Play("startGame");
			PlayerHandler.Get().PlayerList().Clear();
			SceneManager.LoadScene(Constants.ColorSelectorSceneIndex(this.settings.GameMode), LoadSceneMode.Single);
		}
	}

	// Token: 0x04000D16 RID: 3350
	public float SecondsBeforeYouCanExit;

	// Token: 0x04000D17 RID: 3351
	public Settings settings;

	// Token: 0x04000D18 RID: 3352
	private float time;
}
