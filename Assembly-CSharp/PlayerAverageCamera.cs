using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000155 RID: 341
public class PlayerAverageCamera : MonoBehaviour
{
	// Token: 0x06000BDF RID: 3039 RVA: 0x0006DFA8 File Offset: 0x0006C1A8
	private void Start()
	{
		this.camera = base.GetComponent<Camera>();
		base.transform.position = new Vector3(0f, base.transform.position.y, base.transform.position.z);
	}

	// Token: 0x06000BE0 RID: 3040 RVA: 0x0006DFF8 File Offset: 0x0006C1F8
	private void UpdateCamera()
	{
		List<Player> list = PlayerHandler.Get().PlayerList();
		Vector2 vector = default(Vector2);
		float d = (float)list.Count;
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].IsAlive)
			{
				Vector2 vector2 = (Vector2)list[i].Position;
				vector += vector2;
				num = Mathf.Max(num, vector2.x);
				num2 = Mathf.Min(num2, vector2.x);
			}
		}
		Vec2[] playerSpawns_readonly = GameSessionHandler.playerSpawns_readonly;
		vector /= d;
		if (this.useMinMaxForCameraX)
		{
			vector = new Vector2((num2 + num) * 0.5f, vector.y);
		}
		float num3 = Mathf.Min(this.maxDeltaTime, Time.unscaledDeltaTime);
		Vector2 vector3 = (1f - this.weight * num3) * base.transform.localPosition + this.weight * num3 * vector;
		float num4 = this.camera.orthographicSize * this.camera.aspect + this.outsideLevelX;
		vector3.x = Mathf.Max((float)SceneBounds.Camera_XMin + num4, vector3.x);
		vector3.x = Mathf.Min((float)SceneBounds.Camera_XMax - num4, vector3.x);
		vector3.x = this.RoundToNearestPixel(vector3.x);
		vector3.y = Mathf.Max((float)SceneBounds.WaterHeight + this.MinHeightAboveFloor, vector3.y);
		vector3.y = Mathf.Min((float)SceneBounds.Camera_YMax, vector3.y);
		vector3.y = this.RoundToNearestPixel(vector3.y);
		if (!this.UpdateX)
		{
			vector3.x = base.transform.position.x;
		}
		if (!this.UpdateY)
		{
			vector3.y = base.transform.position.y;
		}
		Vector3 position = new Vector3(vector3.x, vector3.y, base.transform.position.z);
		base.transform.position = position;
		float num5 = 0f;
		float num6 = 0f;
		for (int j = 0; j < list.Count; j++)
		{
			Vector2 vector4 = (Vector2)list[j].Position;
			float b = Mathf.Abs(vector4.x - vector.x);
			num5 = Mathf.Max(num5, b);
			b = Mathf.Abs(vector4.y - vector.y);
			num6 = Mathf.Max(num6, b);
		}
		float num7 = (float)(Screen.width / Screen.height);
		num5 *= num7;
		float num8 = Mathf.Max(num5, num6);
		num8 += this.extraZoomRoom;
		if (num8 > this.MAX_ZOOM)
		{
			num8 = this.MAX_ZOOM;
		}
		if (num8 < this.MIN_ZOOM)
		{
			num8 = this.MIN_ZOOM;
		}
		float num9 = Mathf.Clamp((1f - this.zoomWeight * num3) * this.camera.orthographicSize + this.zoomWeight * num3 * num8, this.MIN_ZOOM, this.MAX_ZOOM);
		if (this.camera.orthographicSize != num9)
		{
			this.camera.orthographicSize = num9;
		}
	}

	// Token: 0x06000BE1 RID: 3041 RVA: 0x0006E35A File Offset: 0x0006C55A
	private void LateUpdate()
	{
		this.UpdateCamera();
	}

	// Token: 0x06000BE2 RID: 3042 RVA: 0x0006E362 File Offset: 0x0006C562
	public float RoundToNearestPixel(float unityUnits)
	{
		return Mathf.Round(unityUnits * this.pixelToUnits) * (1f / this.pixelToUnits);
	}

	// Token: 0x04000E4D RID: 3661
	public float cameraSpeed = 1f;

	// Token: 0x04000E4E RID: 3662
	public float weight = 1E-07f;

	// Token: 0x04000E4F RID: 3663
	public GameObject abilityList;

	// Token: 0x04000E50 RID: 3664
	private Camera camera;

	// Token: 0x04000E51 RID: 3665
	[Range(0f, 1f)]
	public float zoomWeight = 0.1f;

	// Token: 0x04000E52 RID: 3666
	public float MIN_ZOOM = 13f;

	// Token: 0x04000E53 RID: 3667
	public float MAX_ZOOM = 25f;

	// Token: 0x04000E54 RID: 3668
	public float extraZoomRoom = 1f;

	// Token: 0x04000E55 RID: 3669
	public float outsideLevelX = 1f;

	// Token: 0x04000E56 RID: 3670
	public float MinHeightAboveFloor;

	// Token: 0x04000E57 RID: 3671
	public bool useMinMaxForCameraX;

	// Token: 0x04000E58 RID: 3672
	public bool UpdateX;

	// Token: 0x04000E59 RID: 3673
	public bool UpdateY;

	// Token: 0x04000E5A RID: 3674
	public float playerSpawnWeight = 1f;

	// Token: 0x04000E5B RID: 3675
	public float maxDeltaTime = 0.0666666f;

	// Token: 0x04000E5C RID: 3676
	public float pixelToUnits = 60f;
}
