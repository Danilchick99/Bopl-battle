using System;
using BoplFixedMath;
using UnityEngine.SceneManagement;

// Token: 0x02000115 RID: 277
public class LoadLevel : MonoUpdatable
{
	// Token: 0x060009EB RID: 2539 RVA: 0x000615C5 File Offset: 0x0005F7C5
	public override void Init()
	{
	}

	// Token: 0x060009EC RID: 2540 RVA: 0x000615C7 File Offset: 0x0005F7C7
	public override void UpdateSim(Fix SimDeltaTime)
	{
		Updater.PreLevelLoad();
		SceneManager.LoadScene(this.sceneIndexToLoad);
		Updater.PostLevelLoad();
	}

	// Token: 0x060009ED RID: 2541 RVA: 0x000615DE File Offset: 0x0005F7DE
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
	}

	// Token: 0x04000C69 RID: 3177
	public int sceneIndexToLoad = 1;
}
