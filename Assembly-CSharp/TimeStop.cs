using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000086 RID: 134
public class TimeStop : MonoUpdatable, IPlayerIdHolder
{
	// Token: 0x06000541 RID: 1345 RVA: 0x0003E03F File Offset: 0x0003C23F
	public override void Init()
	{
		this.secondsElapsed = 0f;
		this.UpdateTimeScaleProtection();
		Shader.SetGlobalFloat("_Timestop01", 0f);
	}

	// Token: 0x06000542 RID: 1346 RVA: 0x0003E061 File Offset: 0x0003C261
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.inversionSphere = base.GetComponent<SpriteRenderer>();
	}

	// Token: 0x06000543 RID: 1347 RVA: 0x0003E078 File Offset: 0x0003C278
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.secondsElapsed += (float)simDeltaTime;
		GameTime.PlayerTimeScale = (Fix)0L;
		float num = Mathf.Max(this.InversionSphereScale.Evaluate(this.secondsElapsed), 0f);
		base.transform.localScale = new Vector3(num, num, base.transform.localScale.z);
		Color color = new Color(this.inversionSphere.color.r, this.inversionSphere.color.g, this.inversionSphere.color.b, this.ExitAlpha.Evaluate(this.secondsElapsed - this.duration));
		this.inversionSphere.color = color;
		AudioManager.Get().FadeOutMusicTick(this.musicFadeOutStrength);
		if (this.secondsElapsed > this.duration + this.ExitAlpha.keys[this.ExitAlpha.keys.Length - 1].time)
		{
			this.End();
			Updater.DestroyFix(base.gameObject);
			return;
		}
		this.UpdateTimeScaleProtection();
	}

	// Token: 0x06000544 RID: 1348 RVA: 0x0003E19C File Offset: 0x0003C39C
	private void UpdateTimeScaleProtection()
	{
		List<Player> list = PlayerHandler.Get().PlayerList();
		Player player = PlayerHandler.Get().GetPlayer(this.casterId);
		for (int i = 0; i < list.Count; i++)
		{
			int team = list[i].Team;
			list[i].isProtectedFromTimeStop = (team == player.Team);
		}
	}

	// Token: 0x06000545 RID: 1349 RVA: 0x0003E1F8 File Offset: 0x0003C3F8
	public void End()
	{
		if (GameSessionHandler.HasGameEnded())
		{
			return;
		}
		List<Player> list = PlayerHandler.Get().PlayerList();
		for (int i = 0; i < list.Count; i++)
		{
			int id = list[i].Id;
			list[i].isProtectedFromTimeStop = false;
		}
		GameTime.PlayerTimeScale = (Fix)1L;
		Shader.SetGlobalFloat("_Timestop01", 1f);
		AchievementHandler.RegisterTimeStopEnded(this.casterId);
	}

	// Token: 0x06000546 RID: 1350 RVA: 0x0003E269 File Offset: 0x0003C469
	public void SetPlayerId(int id)
	{
		this.casterId = id;
	}

	// Token: 0x06000547 RID: 1351 RVA: 0x0003E272 File Offset: 0x0003C472
	public int GetPlayerId()
	{
		return this.casterId;
	}

	// Token: 0x06000548 RID: 1352 RVA: 0x0003E27A File Offset: 0x0003C47A
	public Material GetPlayerMaterial()
	{
		return PlayerHandler.Get().GetPlayer(this.GetPlayerId()).Color;
	}

	// Token: 0x040006C3 RID: 1731
	[SerializeField]
	private AnimationCurve InversionSphereScale;

	// Token: 0x040006C4 RID: 1732
	[SerializeField]
	private AnimationCurve TimeScale;

	// Token: 0x040006C5 RID: 1733
	[SerializeField]
	private AnimationCurve ExitAlpha;

	// Token: 0x040006C6 RID: 1734
	[SerializeField]
	private float duration = 5f;

	// Token: 0x040006C7 RID: 1735
	[SerializeField]
	private float musicFadeOutStrength = 0.2f;

	// Token: 0x040006C8 RID: 1736
	private SpriteRenderer inversionSphere;

	// Token: 0x040006C9 RID: 1737
	private int casterId = -1;

	// Token: 0x040006CA RID: 1738
	private float secondsElapsed;
}
