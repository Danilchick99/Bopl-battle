using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200014D RID: 333
public class KillZone : MonoUpdatable, ICollisionCallback
{
	// Token: 0x06000BBB RID: 3003 RVA: 0x0006DA68 File Offset: 0x0006BC68
	public void OnCollide(CollisionInformation collision)
	{
		if (collision.layer == LayerMask.NameToLayer("Player"))
		{
			this.SpawnWaterSplash((Vector2)collision.collider.Pos());
			int playerId = collision.pp.fixTrans.GetComponent<IPlayerIdHolder>().GetPlayerId();
			Player player = PlayerHandler.Get().GetPlayer(playerId);
			if (player != null)
			{
				player.Kill(Constants.ENVIRONMENTAL_PLAYER_ID, (long)Updater.SimulationTicks, CauseOfDeath.Accident);
			}
			Updater.DestroyFix(collision.pp.fixTrans.gameObject);
			return;
		}
		if (collision.layer == LayerMask.NameToLayer("item"))
		{
			this.SpawnWaterSplash((Vector2)collision.collider.Pos());
			Updater.DestroyFix(collision.pp.fixTrans.gameObject);
		}
	}

	// Token: 0x06000BBC RID: 3004 RVA: 0x0006DB27 File Offset: 0x0006BD27
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		base.GetComponent<DPhysicsBox>().RegisterCollisionCallback(this);
	}

	// Token: 0x06000BBD RID: 3005 RVA: 0x0006DB3B File Offset: 0x0006BD3B
	public override void Init()
	{
	}

	// Token: 0x06000BBE RID: 3006 RVA: 0x0006DB3D File Offset: 0x0006BD3D
	public override bool IsEnabled()
	{
		return false;
	}

	// Token: 0x06000BBF RID: 3007 RVA: 0x0006DB40 File Offset: 0x0006BD40
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x06000BC0 RID: 3008 RVA: 0x0006DB42 File Offset: 0x0006BD42
	private void SpawnWaterSplash(Vector2 pos)
	{
		pos.y = this.WaterHeight;
		UnityEngine.Object.Instantiate<GameObject>(this.effect, pos, Quaternion.identity);
		AudioManager.Get().Play("waterSplash");
	}

	// Token: 0x04000E3B RID: 3643
	public GameObject effect;

	// Token: 0x04000E3C RID: 3644
	public float WaterHeight;
}
