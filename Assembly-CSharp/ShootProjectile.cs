using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200007C RID: 124
public class ShootProjectile : MonoBehaviour, IGun
{
	// Token: 0x060004C6 RID: 1222 RVA: 0x00038C08 File Offset: 0x00036E08
	public void Shoot(Vec2 firepoint, Vec2 direction, ref bool hasFired, int playerId, bool alreadyHitWater = false)
	{
		Item item = FixTransform.InstantiateFixed<Item>(this.projectilePrefab, firepoint);
		AudioManager.Get().Play("shoot");
		item.OwnerId = playerId;
		BoplBody component = item.GetComponent<BoplBody>();
		component.velocity = direction * this.projectileSpeed;
		component.angularVelocity = this.projcetileAngularVelocity;
		hasFired = true;
	}

	// Token: 0x040005EA RID: 1514
	[SerializeField]
	private Item projectilePrefab;

	// Token: 0x040005EB RID: 1515
	public Fix projectileSpeed;

	// Token: 0x040005EC RID: 1516
	public Fix projcetileAngularVelocity;
}
