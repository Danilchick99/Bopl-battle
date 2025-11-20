using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000123 RID: 291
public class SceneBoundArrowController : MonoBehaviour
{
	// Token: 0x06000A50 RID: 2640 RVA: 0x00063DB0 File Offset: 0x00061FB0
	private void Start()
	{
		List<Player> list = PlayerHandler.Get().PlayerList();
		this.SceneBoundsArrows = new SpriteRenderer[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			this.SceneBoundsArrows[i] = UnityEngine.Object.Instantiate<SpriteRenderer>(this.SceneBoundArrowPrefab, Vector3.zero, Quaternion.identity);
			this.SceneBoundsArrows[i].enabled = false;
			this.SceneBoundsArrows[i].material = list[i].Color;
		}
		this.mainCam = Camera.main;
	}

	// Token: 0x06000A51 RID: 2641 RVA: 0x00063E3C File Offset: 0x0006203C
	private void Update()
	{
		float num = this.mainCam.transform.position.x - this.mainCam.orthographicSize * this.mainCam.aspect + this.ArrowOffset;
		float num2 = this.mainCam.transform.position.x + this.mainCam.orthographicSize * this.mainCam.aspect - this.ArrowOffset;
		float num3 = this.mainCam.transform.position.y + this.mainCam.orthographicSize - this.ArrowOffset;
		float min = (float)SceneBounds.WaterHeight;
		List<Player> list = PlayerHandler.Get().PlayerList();
		int num4 = 0;
		while (num4 < list.Count && num4 < this.SceneBoundsArrows.Length)
		{
			if (!list[num4].IsAlive || list[num4].WonThisRound)
			{
				this.SceneBoundsArrows[num4].enabled = false;
			}
			else
			{
				float num5 = Mathf.Clamp((float)list[num4].Position.x, num, num2);
				float num6 = Mathf.Clamp((float)list[num4].Position.y, min, num3);
				float num7 = 1000f;
				if ((float)list[num4].Position.x <= num - this.WiggleRoom)
				{
					num7 = (float)list[num4].Position.x - (float)SceneBounds.BlastZone_XMin;
					if ((float)list[num4].Position.y >= num3 + this.WiggleRoom)
					{
						num7 = Mathf.Min(num7, (float)SceneBounds.BlastZone_YMax - (float)list[num4].Position.y);
						this.SceneBoundsArrows[num4].enabled = true;
						this.SceneBoundsArrows[num4].transform.rotation = Quaternion.FromToRotation(Vector3.up, (Vector3.left + Vector3.up) * 0.5f);
					}
					else
					{
						this.SceneBoundsArrows[num4].enabled = true;
						this.SceneBoundsArrows[num4].transform.rotation = Quaternion.FromToRotation(Vector3.up, Vector3.left);
					}
				}
				else if ((float)list[num4].Position.x >= num2 + this.WiggleRoom)
				{
					num7 = (float)SceneBounds.BlastZone_XMax - (float)list[num4].Position.x;
					if ((float)list[num4].Position.y >= num3 + this.WiggleRoom)
					{
						num7 = Mathf.Min(num7, (float)SceneBounds.BlastZone_YMax - (float)list[num4].Position.y);
						this.SceneBoundsArrows[num4].enabled = true;
						this.SceneBoundsArrows[num4].transform.rotation = Quaternion.FromToRotation(Vector3.up, (Vector3.right + Vector3.up) * 0.5f);
					}
					else
					{
						this.SceneBoundsArrows[num4].enabled = true;
						this.SceneBoundsArrows[num4].transform.rotation = Quaternion.FromToRotation(Vector3.up, Vector3.right);
					}
				}
				else if ((float)list[num4].Position.y >= num3 + this.WiggleRoom)
				{
					num7 = (float)SceneBounds.BlastZone_YMax - (float)list[num4].Position.y;
					this.SceneBoundsArrows[num4].enabled = true;
					this.SceneBoundsArrows[num4].transform.rotation = Quaternion.identity;
				}
				else
				{
					this.SceneBoundsArrows[num4].enabled = false;
				}
				if (num7 < this.DistToShake)
				{
					num5 += UnityEngine.Random.value * this.ShakeStr * (this.DistToShake - num7 / this.DistToShake);
					num6 += UnityEngine.Random.value * this.ShakeStr * (this.DistToShake - num7 / this.DistToShake);
				}
				this.SceneBoundsArrows[num4].transform.position = new Vector2(num5, num6);
			}
			num4++;
		}
	}

	// Token: 0x04000CDC RID: 3292
	private SpriteRenderer[] SceneBoundsArrows;

	// Token: 0x04000CDD RID: 3293
	[SerializeField]
	private SpriteRenderer SceneBoundArrowPrefab;

	// Token: 0x04000CDE RID: 3294
	[SerializeField]
	private float WiggleRoom = 1f;

	// Token: 0x04000CDF RID: 3295
	[SerializeField]
	private float ArrowOffset = 2f;

	// Token: 0x04000CE0 RID: 3296
	[SerializeField]
	private float DistToShake = 2f;

	// Token: 0x04000CE1 RID: 3297
	[SerializeField]
	private float ShakeStr = 2f;

	// Token: 0x04000CE2 RID: 3298
	private Camera mainCam;
}
