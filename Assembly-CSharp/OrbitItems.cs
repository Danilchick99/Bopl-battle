using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200011E RID: 286
public class OrbitItems : MonoUpdatable
{
	// Token: 0x06000A2B RID: 2603 RVA: 0x00062EB8 File Offset: 0x000610B8
	public override void Init()
	{
		if (this.AnimateInItems && this.items != null && this.items.Length >= 1)
		{
			this.fromLeft = (this.AnimateInStartOffset.x < 0f);
			Vector3 a = base.transform.position + Vector3.down * this.radius;
			if (!this.fromLeft)
			{
				a = base.transform.position + Vector3.up * this.radius;
			}
			Vector3 vector = a + this.AnimateInStartOffset;
			Vector3 normalized = (a - vector).normalized;
			for (int i = 0; i < this.items.Length; i++)
			{
				this.items[i].position = vector + normalized * this.AnimateInDistanceBetweenItems * (float)i;
			}
		}
		this.currentRotation = Quaternion.Euler(0f, 0f, 360f / (float)this.items.Length);
	}

	// Token: 0x06000A2C RID: 2604 RVA: 0x00062FD0 File Offset: 0x000611D0
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.ItemsArrived = new bool[this.items.Length];
		this.AnimateInDistanceBetweenItems = this.radius * 3.1415927f * 2f / (float)this.items.Length;
	}

	// Token: 0x06000A2D RID: 2605 RVA: 0x00063010 File Offset: 0x00061210
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (this.items == null || (float)Updater.SimTimeSinceLevelLoaded < this.Delay)
		{
			return;
		}
		if (this.AnimateInItems && this.AnimateInItems && this.items != null && this.items.Length >= 1)
		{
			Vector3 vector = base.transform.position + Vector3.down * this.radius;
			if (!this.fromLeft)
			{
				vector = base.transform.position + Vector3.up * this.radius;
			}
			Vector3 b = vector + this.AnimateInStartOffset;
			Vector3 normalized = (vector - b).normalized;
			float d = this.AnimateInStartOffset.magnitude / this.animateInTime;
			for (int i = 0; i < this.items.Length; i++)
			{
				if (!this.ItemsArrived[i])
				{
					this.items[i].position += normalized * d * Time.fixedDeltaTime;
					float time = (this.items[i].position - b).magnitude / Mathf.Abs(this.AnimateInStartOffset.x);
					this.items[i].position = new Vector3(this.items[i].position.x, vector.y + this.AnimateInYPos.Evaluate(time), this.items[i].position.z);
					this.ItemsArrived[i] = (Vector3.Dot(vector - this.items[i].position, normalized) < 0f);
				}
			}
		}
		if (this.rotateItems)
		{
			for (int j = 0; j < this.items.Length; j++)
			{
				this.items[j].transform.Rotate(Vector3.forward, this.ItemRotationSpeed);
			}
		}
		Quaternion rotation = Quaternion.Euler(0f, 0f, 360f / (float)this.items.Length);
		Vector3 vector2 = this.currentRotation * (this.fromLeft ? Vector3.down : Vector3.up) * this.radius;
		for (int k = 0; k < this.items.Length; k++)
		{
			if (this.ItemsArrived[k] || !this.AnimateInItems)
			{
				this.items[k].position = vector2 + base.transform.position + Vector3.right * this.wideness * Vector3.Dot(vector2.normalized, Vector3.right);
			}
			vector2 = rotation * vector2;
		}
		if (this.ItemsArrived != null && this.ItemsArrived.Length >= 1 && this.ItemsArrived[this.ItemsArrived.Length - 1] && this.AnimateInItems)
		{
			float num = this.AnimateInStartOffset.magnitude / this.animateInTime;
			float num2 = 6.2831855f * this.radius / num;
			float num3 = 360f / num2 * Time.fixedDeltaTime;
			float time2 = this.rotationAnimation.keys[this.rotationAnimation.length - 1].time;
			float num4 = Mathf.Max((float)Updater.SimTimeSinceLevelLoaded - this.animateInTime - num2, 0f);
			float z;
			if (num4 <= time2)
			{
				z = num3 * this.rotationAnimation.Evaluate(num4);
			}
			else
			{
				z = this.EaseInOut01.Evaluate((num4 - time2) / 2f) * this.deltaRotation;
			}
			this.currentRotation = Quaternion.Euler(new Vector3(0f, 0f, z)) * this.currentRotation;
		}
		if (!this.AnimateInItems)
		{
			float z2 = this.deltaRotation;
			this.currentRotation = Quaternion.Euler(new Vector3(0f, 0f, z2)) * this.currentRotation;
		}
	}

	// Token: 0x06000A2E RID: 2606 RVA: 0x00063438 File Offset: 0x00061638
	private void OnDrawGizmosSelected()
	{
		Quaternion rotation = Quaternion.Euler(0f, 0f, 360f / (float)this.items.Length);
		Vector3 vector = base.transform.up * this.radius;
		for (int i = 0; i < this.items.Length; i++)
		{
			this.items[i].position = vector + base.transform.position + Vector3.right * this.wideness * Vector3.Dot(vector.normalized, Vector3.right);
			vector = rotation * vector;
		}
	}

	// Token: 0x04000CAD RID: 3245
	public bool rotateItems;

	// Token: 0x04000CAE RID: 3246
	public float ItemRotationSpeed = 10f;

	// Token: 0x04000CAF RID: 3247
	public Transform[] items;

	// Token: 0x04000CB0 RID: 3248
	private bool[] ItemsArrived;

	// Token: 0x04000CB1 RID: 3249
	private bool fromLeft;

	// Token: 0x04000CB2 RID: 3250
	public float deltaRotation;

	// Token: 0x04000CB3 RID: 3251
	[SerializeField]
	private AnimationCurve rotationAnimation;

	// Token: 0x04000CB4 RID: 3252
	private AnimationCurve EaseInOut01 = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	// Token: 0x04000CB5 RID: 3253
	private Quaternion currentRotation;

	// Token: 0x04000CB6 RID: 3254
	public float radius = 10f;

	// Token: 0x04000CB7 RID: 3255
	[SerializeField]
	private float wideness = 1f;

	// Token: 0x04000CB8 RID: 3256
	[SerializeField]
	private bool AnimateInItems;

	// Token: 0x04000CB9 RID: 3257
	[SerializeField]
	private Vector2 AnimateInStartOffset;

	// Token: 0x04000CBA RID: 3258
	[SerializeField]
	private float animateInTime = 2f;

	// Token: 0x04000CBB RID: 3259
	private float AnimateInDistanceBetweenItems;

	// Token: 0x04000CBC RID: 3260
	[SerializeField]
	private AnimationCurve AnimateInYPos = AnimationCurve.Constant(0f, 1f, 1f);

	// Token: 0x04000CBD RID: 3261
	[SerializeField]
	private float Delay;
}
