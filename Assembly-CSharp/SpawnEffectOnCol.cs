using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200015D RID: 349
public class SpawnEffectOnCol : MonoUpdatable, ICollisionCallback
{
	// Token: 0x06000C08 RID: 3080 RVA: 0x0006EBFC File Offset: 0x0006CDFC
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.physCol = base.GetComponent<IPhysicsCollider>();
		Updater.RegisterUpdatable(this);
		this.physCol.RegisterCollisionCallback(this);
	}

	// Token: 0x06000C09 RID: 3081 RVA: 0x0006EC30 File Offset: 0x0006CE30
	public void OnCollide(CollisionInformation collision)
	{
		if (collision.layer == LayerMask.NameToLayer("RigidBodyAffector"))
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.nonDeterministic_collisionEffect, base.transform.position, Quaternion.identity);
		if (this.useSpriteRendererMaterialForEffect)
		{
			gameObject.GetComponent<SpriteRenderer>().material = this.spriteRen.material;
		}
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		if (!string.IsNullOrEmpty(this.soundEffectOnCol))
		{
			AudioManager.Get().Play(this.soundEffectOnCol);
		}
		Updater.DestroyFix(base.gameObject);
	}

	// Token: 0x06000C0A RID: 3082 RVA: 0x0006ECD1 File Offset: 0x0006CED1
	public override void Init()
	{
	}

	// Token: 0x06000C0B RID: 3083 RVA: 0x0006ECD3 File Offset: 0x0006CED3
	public override bool IsEnabled()
	{
		return false;
	}

	// Token: 0x06000C0C RID: 3084 RVA: 0x0006ECD6 File Offset: 0x0006CED6
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x04000E7D RID: 3709
	public GameObject nonDeterministic_collisionEffect;

	// Token: 0x04000E7E RID: 3710
	public bool useSpriteRendererMaterialForEffect = true;

	// Token: 0x04000E7F RID: 3711
	public string soundEffectOnCol;

	// Token: 0x04000E80 RID: 3712
	private SpriteRenderer spriteRen;

	// Token: 0x04000E81 RID: 3713
	private IPhysicsCollider physCol;
}
