using System;
using UnityEngine;

// Token: 0x020000E8 RID: 232
public class SpawnWaterRing : MonoBehaviour
{
	// Token: 0x0600088D RID: 2189 RVA: 0x00057144 File Offset: 0x00055344
	private void Start()
	{
		UnityEngine.Object.Instantiate<GameObject>(this.WaterRingPrefab).transform.position = new Vector3(this.WaterRingPrefab.transform.position.x + base.transform.position.x, this.WaterRingPrefab.transform.position.y, this.WaterRingPrefab.transform.position.z);
	}

	// Token: 0x04000ACC RID: 2764
	public GameObject WaterRingPrefab;
}
