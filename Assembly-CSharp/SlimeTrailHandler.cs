using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020000E5 RID: 229
public class SlimeTrailHandler : MonoBehaviour
{
	// Token: 0x06000889 RID: 2185 RVA: 0x00056FF1 File Offset: 0x000551F1
	private void Awake()
	{
		this.playerIdHolder = base.GetComponent<IPlayerIdHolder>();
		this.playerPhysics = base.GetComponent<PlayerPhysics>();
		this.slimeController = base.GetComponent<SlimeController>();
	}

	// Token: 0x0600088A RID: 2186 RVA: 0x00057018 File Offset: 0x00055218
	private void Start()
	{
		this.slimeTrailBlobs = new List<GameObject>();
		foreach (Transform transform in base.GetComponentsInChildren<Transform>())
		{
			if (transform.gameObject.CompareTag("SlimeTrailBlob"))
			{
				this.slimeTrailBlobs.Add(transform.gameObject);
				transform.gameObject.GetComponent<SpriteRenderer>().material = this.playerIdHolder.GetPlayerMaterial();
			}
		}
		this.Update();
	}

	// Token: 0x0600088B RID: 2187 RVA: 0x00057090 File Offset: 0x00055290
	private void Update()
	{
		if (this.playerPhysics.IsGrounded() && this.slimeController.HasSpawned)
		{
			using (List<GameObject>.Enumerator enumerator = this.slimeTrailBlobs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GameObject gameObject = enumerator.Current;
					gameObject.SetActive(true);
				}
				return;
			}
		}
		foreach (GameObject gameObject2 in this.slimeTrailBlobs)
		{
			gameObject2.SetActive(false);
		}
	}

	// Token: 0x04000ABB RID: 2747
	private List<GameObject> slimeTrailBlobs;

	// Token: 0x04000ABC RID: 2748
	private IPlayerIdHolder playerIdHolder;

	// Token: 0x04000ABD RID: 2749
	private PlayerPhysics playerPhysics;

	// Token: 0x04000ABE RID: 2750
	private SlimeController slimeController;
}
