using System;
using UnityEngine;

// Token: 0x0200013B RID: 315
public class WaterWaves : MonoBehaviour
{
	// Token: 0x06000B05 RID: 2821 RVA: 0x000699D7 File Offset: 0x00067BD7
	private void Awake()
	{
		this.body = base.GetComponent<BoplBody>();
		this.rect = base.GetComponent<StickyRoundedRectangle>();
	}

	// Token: 0x06000B06 RID: 2822 RVA: 0x000699F4 File Offset: 0x00067BF4
	private void Start()
	{
		if (Constants.isSpaceLevel)
		{
			return;
		}
		this.waveRight = UnityEngine.Object.Instantiate<ParticleSystem>(this.WavePrefab, this.rightPos, Quaternion.identity);
		this.waveLeft = UnityEngine.Object.Instantiate<ParticleSystem>(this.WavePrefab, this.leftPos, Quaternion.identity);
		this.waveLeft.transform.localScale = new Vector3(this.waveLeft.transform.localScale.x * -1f, this.waveLeft.transform.localScale.y, this.waveLeft.transform.localScale.z);
	}

	// Token: 0x06000B07 RID: 2823 RVA: 0x00069AA5 File Offset: 0x00067CA5
	private void OnDestroy()
	{
		if (this.waveRight != null)
		{
			UnityEngine.Object.Destroy(this.waveRight.gameObject);
		}
		if (this.waveLeft != null)
		{
			UnityEngine.Object.Destroy(this.waveLeft.gameObject);
		}
	}

	// Token: 0x06000B08 RID: 2824 RVA: 0x00069AE4 File Offset: 0x00067CE4
	private void Update()
	{
		if (Constants.isSpaceLevel)
		{
			return;
		}
		if (!this.waveRight.isPaused && GameTime.IsTimeStopped())
		{
			this.waveRight.Pause();
		}
		else if (this.waveRight.isPaused && !GameTime.IsTimeStopped())
		{
			this.waveRight.Play();
		}
		if (!this.waveLeft.isPaused && GameTime.IsTimeStopped())
		{
			this.waveLeft.Pause();
		}
		else if (this.waveLeft.isPaused && !GameTime.IsTimeStopped())
		{
			this.waveLeft.Play();
		}
		float num = (float)Constants.WATER_HEIGHT;
		StickyRoundedRectangle.Corners boundingRect = this.rect.GetBoundingRect();
		this.rectCorners[0] = (Vector2)boundingRect.tl;
		this.rectCorners[1] = (Vector2)boundingRect.tr;
		this.rectCorners[2] = (Vector2)boundingRect.br;
		this.rectCorners[3] = (Vector2)boundingRect.bl;
		this.bubbleSort(this.orderedIndices, this.rectCorners);
		int num2 = 0;
		while (num2 < this.rectCorners.Length && this.rectCorners[this.orderedIndices[num2]].y < num)
		{
			num2++;
		}
		if (num2 == 0 || num2 == 4)
		{
			this.waveLeft.Stop();
			this.waveRight.Stop();
			return;
		}
		Vector2 vector;
		Vector2 vector2;
		Vector2 vector3;
		Vector2 vector4;
		if (num2 == 2)
		{
			if (this.rectCorners[this.orderedIndices[0]].x >= this.rectCorners[this.orderedIndices[1]].x)
			{
				vector = this.rectCorners[this.orderedIndices[0]];
				vector2 = this.rectCorners[this.orderedIndices[1]];
				vector3 = this.rectCorners[this.orderedIndices[2]];
				vector4 = this.rectCorners[this.orderedIndices[3]];
			}
			else
			{
				vector = this.rectCorners[this.orderedIndices[1]];
				vector2 = this.rectCorners[this.orderedIndices[0]];
				vector3 = this.rectCorners[this.orderedIndices[3]];
				vector4 = this.rectCorners[this.orderedIndices[2]];
			}
			if (vector3.x < vector4.x)
			{
				Vector2 vector5 = vector3;
				vector3 = vector4;
				vector4 = vector5;
			}
		}
		else
		{
			vector2 = (vector = ((num2 == 3) ? this.rectCorners[this.orderedIndices[3]] : this.rectCorners[this.orderedIndices[0]]));
			if (this.rectCorners[this.orderedIndices[1]].x <= this.rectCorners[this.orderedIndices[2]].x)
			{
				vector4 = this.rectCorners[this.orderedIndices[1]];
				vector3 = this.rectCorners[this.orderedIndices[2]];
			}
			else
			{
				vector3 = this.rectCorners[this.orderedIndices[1]];
				vector4 = this.rectCorners[this.orderedIndices[2]];
			}
		}
		float y = this.leftPos.y;
		float y2 = this.rightPos.y;
		vector4 -= vector2;
		this.leftPos.x = vector4.x * (num - vector2.y) / vector4.y + vector2.x;
		this.leftPos.y = num;
		vector3 -= vector;
		this.rightPos.x = vector3.x * (num - vector.y) / vector3.y + vector.x;
		this.rightPos.y = num;
		this.leftPos = (Vector2)this.rect.GetClosestPoint((Vec2)this.leftPos);
		this.rightPos = (Vector2)this.rect.GetClosestPoint((Vec2)this.rightPos);
		this.leftPos.y = num;
		this.rightPos.y = num;
		this.rightPos.y = this.rightPos.y + this.waveOffsetY;
		this.leftPos.y = this.leftPos.y + this.waveOffsetY;
		this.rightPos.x = this.rightPos.x + this.waveOffsetX;
		this.leftPos.x = this.leftPos.x - this.waveOffsetX;
		this.waveLeft.transform.position = this.leftPos;
		this.waveRight.transform.position = this.rightPos;
		if (this.rightPos.x - this.leftPos.x < this.DespawnOffset)
		{
			this.waveLeft.Stop();
			this.waveRight.Stop();
			return;
		}
		if (this.waveLeft.isStopped)
		{
			this.waveLeft.Play();
		}
		if (this.waveRight.isStopped)
		{
			this.waveRight.Play();
		}
	}

	// Token: 0x06000B09 RID: 2825 RVA: 0x00069FE4 File Offset: 0x000681E4
	private void bubbleSort(int[] a, Vector2[] b)
	{
		for (int i = 0; i <= a.Length - 2; i++)
		{
			for (int j = 0; j <= a.Length - 2; j++)
			{
				if (b[a[j]].y > b[a[j + 1]].y)
				{
					int num = a[j + 1];
					a[j + 1] = a[j];
					a[j] = num;
				}
			}
		}
	}

	// Token: 0x06000B0A RID: 2826 RVA: 0x0006A043 File Offset: 0x00068243
	private void OnDrawGizmos()
	{
		Gizmos.DrawSphere(this.leftPos, 0.4f);
		Gizmos.DrawSphere(this.rightPos, 0.4f);
	}

	// Token: 0x04000DC1 RID: 3521
	[SerializeField]
	private ParticleSystem WavePrefab;

	// Token: 0x04000DC2 RID: 3522
	[SerializeField]
	private float waveOffsetY = -0.2f;

	// Token: 0x04000DC3 RID: 3523
	[SerializeField]
	private float waveOffsetX = 0.2f;

	// Token: 0x04000DC4 RID: 3524
	private ParticleSystem waveLeft;

	// Token: 0x04000DC5 RID: 3525
	private ParticleSystem waveRight;

	// Token: 0x04000DC6 RID: 3526
	private BoplBody body;

	// Token: 0x04000DC7 RID: 3527
	private StickyRoundedRectangle rect;

	// Token: 0x04000DC8 RID: 3528
	private Vector2 leftPos;

	// Token: 0x04000DC9 RID: 3529
	private Vector2 rightPos;

	// Token: 0x04000DCA RID: 3530
	private BoxCollider2D col;

	// Token: 0x04000DCB RID: 3531
	private Vector2[] rectCorners = new Vector2[4];

	// Token: 0x04000DCC RID: 3532
	private int[] orderedIndices = new int[]
	{
		0,
		1,
		2,
		3
	};

	// Token: 0x04000DCD RID: 3533
	[SerializeField]
	private float DespawnOffset = 0.3f;
}
