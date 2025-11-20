using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200004F RID: 79
public class FixTransform : MonoBehaviour, ISerializationCallbackReceiver
{
	// Token: 0x1700004F RID: 79
	// (get) Token: 0x060002E6 RID: 742 RVA: 0x0001FE3B File Offset: 0x0001E03B
	// (set) Token: 0x060002E7 RID: 743 RVA: 0x0001FE43 File Offset: 0x0001E043
	public Fix rotation
	{
		get
		{
			return this.rotationInner;
		}
		set
		{
			this.rotationInner = value;
			this.rightInner = new Vec2(value);
			this.upInner = Vec2.MulByI(this.rightInner);
		}
	}

	// Token: 0x17000050 RID: 80
	// (get) Token: 0x060002E8 RID: 744 RVA: 0x0001FE69 File Offset: 0x0001E069
	// (set) Token: 0x060002E9 RID: 745 RVA: 0x0001FE71 File Offset: 0x0001E071
	public Vec2 up
	{
		get
		{
			return this.upInner;
		}
		set
		{
			this.upInner = value;
			this.rightInner = Vec2.MulByNegI(this.upInner);
			this.rotationInner = Vec2.NormalizedVectorAngle(this.rightInner);
		}
	}

	// Token: 0x17000051 RID: 81
	// (get) Token: 0x060002EA RID: 746 RVA: 0x0001FE9C File Offset: 0x0001E09C
	// (set) Token: 0x060002EB RID: 747 RVA: 0x0001FEA4 File Offset: 0x0001E0A4
	public Vec2 right
	{
		get
		{
			return this.rightInner;
		}
		set
		{
			this.rightInner = value;
			this.upInner = Vec2.MulByI(this.rightInner);
			this.rotationInner = Vec2.NormalizedVectorAngle(this.rightInner);
		}
	}

	// Token: 0x060002EC RID: 748 RVA: 0x0001FED0 File Offset: 0x0001E0D0
	public void Awake()
	{
		this.position = this._position;
		this.rotationInner = this._rotation;
		this.upInner = this._up;
		this.rightInner = this._right;
		this.startScale = base.transform.localScale;
	}

	// Token: 0x17000052 RID: 82
	// (get) Token: 0x060002ED RID: 749 RVA: 0x0001FF1E File Offset: 0x0001E11E
	public Vec2 serializedPosition
	{
		get
		{
			return this._position;
		}
	}

	// Token: 0x17000053 RID: 83
	// (get) Token: 0x060002EE RID: 750 RVA: 0x0001FF26 File Offset: 0x0001E126
	public Fix serializedRotation
	{
		get
		{
			return this._rotation;
		}
	}

	// Token: 0x17000054 RID: 84
	// (get) Token: 0x060002EF RID: 751 RVA: 0x0001FF2E File Offset: 0x0001E12E
	public Fix Scale
	{
		get
		{
			return this.scale;
		}
	}

	// Token: 0x17000055 RID: 85
	// (get) Token: 0x060002F0 RID: 752 RVA: 0x0001FF36 File Offset: 0x0001E136
	// (set) Token: 0x060002F1 RID: 753 RVA: 0x0001FF3E File Offset: 0x0001E13E
	public Vector3 startScale { get; set; }

	// Token: 0x060002F2 RID: 754 RVA: 0x0001FF48 File Offset: 0x0001E148
	public void SetScale_DPhysicsOnly(Fix scale)
	{
		Fix y = this.scale;
		this.offset *= scale / y;
		this.scale = scale;
		float num = (float)scale;
		float num2 = Mathf.Sign(base.transform.localScale.x);
		float num3 = Mathf.Sign(base.transform.localScale.y);
		base.transform.localScale = new Vector3(this.startScale.x * num * num2, this.startScale.y * num * num3, 1f);
	}

	// Token: 0x17000056 RID: 86
	// (get) Token: 0x060002F3 RID: 755 RVA: 0x0001FFE4 File Offset: 0x0001E1E4
	// (set) Token: 0x060002F4 RID: 756 RVA: 0x0001FFEC File Offset: 0x0001E1EC
	public bool IsDestroyed { get; set; }

	// Token: 0x17000057 RID: 87
	// (get) Token: 0x060002F5 RID: 757 RVA: 0x0001FFF5 File Offset: 0x0001E1F5
	// (set) Token: 0x060002F6 RID: 758 RVA: 0x0001FFFD File Offset: 0x0001E1FD
	public bool IsDuplicated { get; set; }

	// Token: 0x060002F7 RID: 759 RVA: 0x00020006 File Offset: 0x0001E206
	public void LateUpdate()
	{
		this.SyncTransform();
	}

	// Token: 0x060002F8 RID: 760 RVA: 0x0002000E File Offset: 0x0001E20E
	public void SyncTransform()
	{
		base.transform.SetPositionAndRotation((Vector3)this.position, Quaternion.AngleAxis((float)this.rotationInner * 57.29578f, Vector3.forward));
	}

	// Token: 0x060002F9 RID: 761 RVA: 0x00020044 File Offset: 0x0001E244
	public static T InstantiateFixed<T>(T prefab, Vec2 pos, Fix rotation) where T : MonoBehaviour
	{
		Updater.BeginRegisterPrefab();
		T t = UnityEngine.Object.Instantiate<T>(prefab, (Vector3)pos, Quaternion.AngleAxis((float)rotation * 57.29578f, Vector3.forward));
		Updater.EndRegisterPrefab();
		FixTransform component = t.GetComponent<FixTransform>();
		component.position = pos;
		component.rotation = rotation;
		return t;
	}

	// Token: 0x060002FA RID: 762 RVA: 0x00020098 File Offset: 0x0001E298
	public static GameObject InstantiateFixed(GameObject prefab, Vec2 pos, Fix rotation)
	{
		Updater.BeginRegisterPrefab();
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab, (Vector3)pos, Quaternion.AngleAxis((float)rotation * 57.29578f, Vector3.forward));
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(true);
			gameObject.SetActive(false);
		}
		Updater.EndRegisterPrefab();
		FixTransform component = gameObject.GetComponent<FixTransform>();
		component.position = pos;
		component.rotation = rotation;
		return gameObject;
	}

	// Token: 0x060002FB RID: 763 RVA: 0x00020100 File Offset: 0x0001E300
	public static T InstantiateFixed<T>(T prefab, Vec2 pos) where T : MonoBehaviour
	{
		Updater.BeginRegisterPrefab();
		T t = UnityEngine.Object.Instantiate<T>(prefab, (Vector3)pos, Quaternion.identity);
		Updater.EndRegisterPrefab();
		FixTransform component = t.GetComponent<FixTransform>();
		component.position = pos;
		component.rotationInner = Fix.Zero;
		component.upInner = Vec2.up;
		component.rightInner = Vec2.right;
		return t;
	}

	// Token: 0x060002FC RID: 764 RVA: 0x0002015C File Offset: 0x0001E35C
	public static GameObject InstantiateFixed(GameObject prefab, Vec2 pos)
	{
		Updater.BeginRegisterPrefab();
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab, (Vector3)pos, Quaternion.identity);
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(true);
			gameObject.SetActive(false);
		}
		Updater.EndRegisterPrefab();
		FixTransform component = gameObject.GetComponent<FixTransform>();
		component.position = pos;
		component.rotationInner = Fix.Zero;
		component.upInner = Vec2.up;
		component.rightInner = Vec2.right;
		return gameObject;
	}

	// Token: 0x060002FD RID: 765 RVA: 0x000201CC File Offset: 0x0001E3CC
	public Fix ComputeCheckSum()
	{
		return this.position.x * (Fix)2L + this.position.y * (Fix)3L + this.rotation * (Fix)5L;
	}

	// Token: 0x060002FE RID: 766 RVA: 0x00020223 File Offset: 0x0001E423
	public void OnValidate()
	{
		this.updateFixedValues();
	}

	// Token: 0x060002FF RID: 767 RVA: 0x0002022B File Offset: 0x0001E42B
	private void Reset()
	{
		this.updateFixedValues();
	}

	// Token: 0x06000300 RID: 768 RVA: 0x00020233 File Offset: 0x0001E433
	public void updateFixedValues()
	{
	}

	// Token: 0x06000301 RID: 769 RVA: 0x00020235 File Offset: 0x0001E435
	public void OnBeforeSerialize()
	{
		this.updateFixedValues();
	}

	// Token: 0x06000302 RID: 770 RVA: 0x0002023D File Offset: 0x0001E43D
	public void OnAfterDeserialize()
	{
	}

	// Token: 0x0400031F RID: 799
	[NonSerialized]
	public Vec2 position;

	// Token: 0x04000320 RID: 800
	public Vec2 offset;

	// Token: 0x04000321 RID: 801
	private Fix rotationInner;

	// Token: 0x04000322 RID: 802
	private Vec2 upInner;

	// Token: 0x04000323 RID: 803
	private Vec2 rightInner;

	// Token: 0x04000324 RID: 804
	[HideInInspector]
	[SerializeField]
	private Vec2 _position;

	// Token: 0x04000325 RID: 805
	[HideInInspector]
	[SerializeField]
	private Fix _rotation;

	// Token: 0x04000326 RID: 806
	[HideInInspector]
	[SerializeField]
	private Vec2 _up;

	// Token: 0x04000327 RID: 807
	[HideInInspector]
	[SerializeField]
	private Vec2 _right;

	// Token: 0x04000328 RID: 808
	private Fix scale = Fix.One;
}
