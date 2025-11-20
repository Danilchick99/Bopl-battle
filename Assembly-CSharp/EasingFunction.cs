using System;
using UnityEngine;

// Token: 0x02000143 RID: 323
public class EasingFunction
{
	// Token: 0x06000B33 RID: 2867 RVA: 0x0006AD36 File Offset: 0x00068F36
	public static float Linear(float start, float end, float value)
	{
		return Mathf.Lerp(start, end, value);
	}

	// Token: 0x06000B34 RID: 2868 RVA: 0x0006AD40 File Offset: 0x00068F40
	public static float Spring(float start, float end, float value)
	{
		value = Mathf.Clamp01(value);
		value = (Mathf.Sin(value * 3.1415927f * (0.2f + 2.5f * value * value * value)) * Mathf.Pow(1f - value, 2.2f) + value) * (1f + 1.2f * (1f - value));
		return start + (end - start) * value;
	}

	// Token: 0x06000B35 RID: 2869 RVA: 0x0006ADA4 File Offset: 0x00068FA4
	public static float EaseInQuad(float start, float end, float value)
	{
		end -= start;
		return end * value * value + start;
	}

	// Token: 0x06000B36 RID: 2870 RVA: 0x0006ADB2 File Offset: 0x00068FB2
	public static float EaseOutQuad(float start, float end, float value)
	{
		end -= start;
		return -end * value * (value - 2f) + start;
	}

	// Token: 0x06000B37 RID: 2871 RVA: 0x0006ADC8 File Offset: 0x00068FC8
	public static float EaseInOutQuad(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * 0.5f * value * value + start;
		}
		value -= 1f;
		return -end * 0.5f * (value * (value - 2f) - 1f) + start;
	}

	// Token: 0x06000B38 RID: 2872 RVA: 0x0006AE1C File Offset: 0x0006901C
	public static float EaseInCubic(float start, float end, float value)
	{
		end -= start;
		return end * value * value * value + start;
	}

	// Token: 0x06000B39 RID: 2873 RVA: 0x0006AE2C File Offset: 0x0006902C
	public static float EaseOutCubic(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return end * (value * value * value + 1f) + start;
	}

	// Token: 0x06000B3A RID: 2874 RVA: 0x0006AE4C File Offset: 0x0006904C
	public static float EaseInOutCubic(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * 0.5f * value * value * value + start;
		}
		value -= 2f;
		return end * 0.5f * (value * value * value + 2f) + start;
	}

	// Token: 0x06000B3B RID: 2875 RVA: 0x0006AE9D File Offset: 0x0006909D
	public static float EaseInQuart(float start, float end, float value)
	{
		end -= start;
		return end * value * value * value * value + start;
	}

	// Token: 0x06000B3C RID: 2876 RVA: 0x0006AEAF File Offset: 0x000690AF
	public static float EaseOutQuart(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return -end * (value * value * value * value - 1f) + start;
	}

	// Token: 0x06000B3D RID: 2877 RVA: 0x0006AED4 File Offset: 0x000690D4
	public static float EaseInOutQuart(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * 0.5f * value * value * value * value + start;
		}
		value -= 2f;
		return -end * 0.5f * (value * value * value * value - 2f) + start;
	}

	// Token: 0x06000B3E RID: 2878 RVA: 0x0006AF2A File Offset: 0x0006912A
	public static float EaseInQuint(float start, float end, float value)
	{
		end -= start;
		return end * value * value * value * value * value + start;
	}

	// Token: 0x06000B3F RID: 2879 RVA: 0x0006AF3E File Offset: 0x0006913E
	public static float EaseOutQuint(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return end * (value * value * value * value * value + 1f) + start;
	}

	// Token: 0x06000B40 RID: 2880 RVA: 0x0006AF64 File Offset: 0x00069164
	public static float EaseInOutQuint(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * 0.5f * value * value * value * value * value + start;
		}
		value -= 2f;
		return end * 0.5f * (value * value * value * value * value + 2f) + start;
	}

	// Token: 0x06000B41 RID: 2881 RVA: 0x0006AFBD File Offset: 0x000691BD
	public static float EaseInSine(float start, float end, float value)
	{
		end -= start;
		return -end * Mathf.Cos(value * 1.5707964f) + end + start;
	}

	// Token: 0x06000B42 RID: 2882 RVA: 0x0006AFD7 File Offset: 0x000691D7
	public static float EaseOutSine(float start, float end, float value)
	{
		end -= start;
		return end * Mathf.Sin(value * 1.5707964f) + start;
	}

	// Token: 0x06000B43 RID: 2883 RVA: 0x0006AFEE File Offset: 0x000691EE
	public static float EaseInOutSine(float start, float end, float value)
	{
		end -= start;
		return -end * 0.5f * (Mathf.Cos(3.1415927f * value) - 1f) + start;
	}

	// Token: 0x06000B44 RID: 2884 RVA: 0x0006B012 File Offset: 0x00069212
	public static float EaseInExpo(float start, float end, float value)
	{
		end -= start;
		return end * Mathf.Pow(2f, 10f * (value - 1f)) + start;
	}

	// Token: 0x06000B45 RID: 2885 RVA: 0x0006B034 File Offset: 0x00069234
	public static float EaseOutExpo(float start, float end, float value)
	{
		end -= start;
		return end * (-Mathf.Pow(2f, -10f * value) + 1f) + start;
	}

	// Token: 0x06000B46 RID: 2886 RVA: 0x0006B058 File Offset: 0x00069258
	public static float EaseInOutExpo(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * 0.5f * Mathf.Pow(2f, 10f * (value - 1f)) + start;
		}
		value -= 1f;
		return end * 0.5f * (-Mathf.Pow(2f, -10f * value) + 2f) + start;
	}

	// Token: 0x06000B47 RID: 2887 RVA: 0x0006B0C8 File Offset: 0x000692C8
	public static float EaseInCirc(float start, float end, float value)
	{
		end -= start;
		return -end * (Mathf.Sqrt(1f - value * value) - 1f) + start;
	}

	// Token: 0x06000B48 RID: 2888 RVA: 0x0006B0E8 File Offset: 0x000692E8
	public static float EaseOutCirc(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return end * Mathf.Sqrt(1f - value * value) + start;
	}

	// Token: 0x06000B49 RID: 2889 RVA: 0x0006B10C File Offset: 0x0006930C
	public static float EaseInOutCirc(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return -end * 0.5f * (Mathf.Sqrt(1f - value * value) - 1f) + start;
		}
		value -= 2f;
		return end * 0.5f * (Mathf.Sqrt(1f - value * value) + 1f) + start;
	}

	// Token: 0x06000B4A RID: 2890 RVA: 0x0006B178 File Offset: 0x00069378
	public static float EaseInBounce(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		return end - EasingFunction.EaseOutBounce(0f, end, num - value) + start;
	}

	// Token: 0x06000B4B RID: 2891 RVA: 0x0006B1A4 File Offset: 0x000693A4
	public static float EaseOutBounce(float start, float end, float value)
	{
		value /= 1f;
		end -= start;
		if (value < 0.36363637f)
		{
			return end * (7.5625f * value * value) + start;
		}
		if (value < 0.72727275f)
		{
			value -= 0.54545456f;
			return end * (7.5625f * value * value + 0.75f) + start;
		}
		if ((double)value < 0.9090909090909091)
		{
			value -= 0.8181818f;
			return end * (7.5625f * value * value + 0.9375f) + start;
		}
		value -= 0.95454544f;
		return end * (7.5625f * value * value + 0.984375f) + start;
	}

	// Token: 0x06000B4C RID: 2892 RVA: 0x0006B240 File Offset: 0x00069440
	public static float EaseInOutBounce(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		if (value < num * 0.5f)
		{
			return EasingFunction.EaseInBounce(0f, end, value * 2f) * 0.5f + start;
		}
		return EasingFunction.EaseOutBounce(0f, end, value * 2f - num) * 0.5f + end * 0.5f + start;
	}

	// Token: 0x06000B4D RID: 2893 RVA: 0x0006B2A4 File Offset: 0x000694A4
	public static float EaseInBack(float start, float end, float value)
	{
		end -= start;
		value /= 1f;
		float num = 1.70158f;
		return end * value * value * ((num + 1f) * value - num) + start;
	}

	// Token: 0x06000B4E RID: 2894 RVA: 0x0006B2D8 File Offset: 0x000694D8
	public static float EaseOutBack(float start, float end, float value)
	{
		float num = 1.70158f;
		end -= start;
		value -= 1f;
		return end * (value * value * ((num + 1f) * value + num) + 1f) + start;
	}

	// Token: 0x06000B4F RID: 2895 RVA: 0x0006B314 File Offset: 0x00069514
	public static float EaseInOutBack(float start, float end, float value)
	{
		float num = 1.70158f;
		end -= start;
		value /= 0.5f;
		if (value < 1f)
		{
			num *= 1.525f;
			return end * 0.5f * (value * value * ((num + 1f) * value - num)) + start;
		}
		value -= 2f;
		num *= 1.525f;
		return end * 0.5f * (value * value * ((num + 1f) * value + num) + 2f) + start;
	}

	// Token: 0x06000B50 RID: 2896 RVA: 0x0006B390 File Offset: 0x00069590
	public static float EaseInElastic(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num) == 1f)
		{
			return start + end;
		}
		float num4;
		if (num3 == 0f || num3 < Mathf.Abs(end))
		{
			num3 = end;
			num4 = num2 / 4f;
		}
		else
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
		}
		return -(num3 * Mathf.Pow(2f, 10f * (value -= 1f)) * Mathf.Sin((value * num - num4) * 6.2831855f / num2)) + start;
	}

	// Token: 0x06000B51 RID: 2897 RVA: 0x0006B434 File Offset: 0x00069634
	public static float EaseOutElastic(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num) == 1f)
		{
			return start + end;
		}
		float num4;
		if (num3 == 0f || num3 < Mathf.Abs(end))
		{
			num3 = end;
			num4 = num2 * 0.25f;
		}
		else
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
		}
		return num3 * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * num - num4) * 6.2831855f / num2) + end + start;
	}

	// Token: 0x06000B52 RID: 2898 RVA: 0x0006B4D0 File Offset: 0x000696D0
	public static float EaseInOutElastic(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		if (value == 0f)
		{
			return start;
		}
		if ((value /= num * 0.5f) == 2f)
		{
			return start + end;
		}
		float num4;
		if (num3 == 0f || num3 < Mathf.Abs(end))
		{
			num3 = end;
			num4 = num2 / 4f;
		}
		else
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
		}
		if (value < 1f)
		{
			return -0.5f * (num3 * Mathf.Pow(2f, 10f * (value -= 1f)) * Mathf.Sin((value * num - num4) * 6.2831855f / num2)) + start;
		}
		return num3 * Mathf.Pow(2f, -10f * (value -= 1f)) * Mathf.Sin((value * num - num4) * 6.2831855f / num2) * 0.5f + end + start;
	}

	// Token: 0x06000B53 RID: 2899 RVA: 0x0006B5BE File Offset: 0x000697BE
	public static float LinearD(float start, float end, float value)
	{
		return end - start;
	}

	// Token: 0x06000B54 RID: 2900 RVA: 0x0006B5C3 File Offset: 0x000697C3
	public static float EaseInQuadD(float start, float end, float value)
	{
		return 2f * (end - start) * value;
	}

	// Token: 0x06000B55 RID: 2901 RVA: 0x0006B5D0 File Offset: 0x000697D0
	public static float EaseOutQuadD(float start, float end, float value)
	{
		end -= start;
		return -end * value - end * (value - 2f);
	}

	// Token: 0x06000B56 RID: 2902 RVA: 0x0006B5E5 File Offset: 0x000697E5
	public static float EaseInOutQuadD(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * value;
		}
		value -= 1f;
		return end * (1f - value);
	}

	// Token: 0x06000B57 RID: 2903 RVA: 0x0006B613 File Offset: 0x00069813
	public static float EaseInCubicD(float start, float end, float value)
	{
		return 3f * (end - start) * value * value;
	}

	// Token: 0x06000B58 RID: 2904 RVA: 0x0006B622 File Offset: 0x00069822
	public static float EaseOutCubicD(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return 3f * end * value * value;
	}

	// Token: 0x06000B59 RID: 2905 RVA: 0x0006B63D File Offset: 0x0006983D
	public static float EaseInOutCubicD(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return 1.5f * end * value * value;
		}
		value -= 2f;
		return 1.5f * end * value * value;
	}

	// Token: 0x06000B5A RID: 2906 RVA: 0x0006B675 File Offset: 0x00069875
	public static float EaseInQuartD(float start, float end, float value)
	{
		return 4f * (end - start) * value * value * value;
	}

	// Token: 0x06000B5B RID: 2907 RVA: 0x0006B686 File Offset: 0x00069886
	public static float EaseOutQuartD(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return -4f * end * value * value * value;
	}

	// Token: 0x06000B5C RID: 2908 RVA: 0x0006B6A3 File Offset: 0x000698A3
	public static float EaseInOutQuartD(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return 2f * end * value * value * value;
		}
		value -= 2f;
		return -2f * end * value * value * value;
	}

	// Token: 0x06000B5D RID: 2909 RVA: 0x0006B6DF File Offset: 0x000698DF
	public static float EaseInQuintD(float start, float end, float value)
	{
		return 5f * (end - start) * value * value * value * value;
	}

	// Token: 0x06000B5E RID: 2910 RVA: 0x0006B6F2 File Offset: 0x000698F2
	public static float EaseOutQuintD(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return 5f * end * value * value * value * value;
	}

	// Token: 0x06000B5F RID: 2911 RVA: 0x0006B711 File Offset: 0x00069911
	public static float EaseInOutQuintD(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return 2.5f * end * value * value * value * value;
		}
		value -= 2f;
		return 2.5f * end * value * value * value * value;
	}

	// Token: 0x06000B60 RID: 2912 RVA: 0x0006B751 File Offset: 0x00069951
	public static float EaseInSineD(float start, float end, float value)
	{
		return (end - start) * 0.5f * 3.1415927f * Mathf.Sin(1.5707964f * value);
	}

	// Token: 0x06000B61 RID: 2913 RVA: 0x0006B76F File Offset: 0x0006996F
	public static float EaseOutSineD(float start, float end, float value)
	{
		end -= start;
		return 1.5707964f * end * Mathf.Cos(value * 1.5707964f);
	}

	// Token: 0x06000B62 RID: 2914 RVA: 0x0006B78A File Offset: 0x0006998A
	public static float EaseInOutSineD(float start, float end, float value)
	{
		end -= start;
		return end * 0.5f * 3.1415927f * Mathf.Cos(3.1415927f * value);
	}

	// Token: 0x06000B63 RID: 2915 RVA: 0x0006B7AB File Offset: 0x000699AB
	public static float EaseInExpoD(float start, float end, float value)
	{
		return 6.931472f * (end - start) * Mathf.Pow(2f, 10f * (value - 1f));
	}

	// Token: 0x06000B64 RID: 2916 RVA: 0x0006B7CE File Offset: 0x000699CE
	public static float EaseOutExpoD(float start, float end, float value)
	{
		end -= start;
		return 3.465736f * end * Mathf.Pow(2f, 1f - 10f * value);
	}

	// Token: 0x06000B65 RID: 2917 RVA: 0x0006B7F4 File Offset: 0x000699F4
	public static float EaseInOutExpoD(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return 3.465736f * end * Mathf.Pow(2f, 10f * (value - 1f));
		}
		value -= 1f;
		return 3.465736f * end / Mathf.Pow(2f, 10f * value);
	}

	// Token: 0x06000B66 RID: 2918 RVA: 0x0006B859 File Offset: 0x00069A59
	public static float EaseInCircD(float start, float end, float value)
	{
		return (end - start) * value / Mathf.Sqrt(1f - value * value);
	}

	// Token: 0x06000B67 RID: 2919 RVA: 0x0006B86F File Offset: 0x00069A6F
	public static float EaseOutCircD(float start, float end, float value)
	{
		value -= 1f;
		end -= start;
		return -end * value / Mathf.Sqrt(1f - value * value);
	}

	// Token: 0x06000B68 RID: 2920 RVA: 0x0006B894 File Offset: 0x00069A94
	public static float EaseInOutCircD(float start, float end, float value)
	{
		value /= 0.5f;
		end -= start;
		if (value < 1f)
		{
			return end * value / (2f * Mathf.Sqrt(1f - value * value));
		}
		value -= 2f;
		return -end * value / (2f * Mathf.Sqrt(1f - value * value));
	}

	// Token: 0x06000B69 RID: 2921 RVA: 0x0006B8F4 File Offset: 0x00069AF4
	public static float EaseInBounceD(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		return EasingFunction.EaseOutBounceD(0f, end, num - value);
	}

	// Token: 0x06000B6A RID: 2922 RVA: 0x0006B91C File Offset: 0x00069B1C
	public static float EaseOutBounceD(float start, float end, float value)
	{
		value /= 1f;
		end -= start;
		if (value < 0.36363637f)
		{
			return 2f * end * 7.5625f * value;
		}
		if (value < 0.72727275f)
		{
			value -= 0.54545456f;
			return 2f * end * 7.5625f * value;
		}
		if ((double)value < 0.9090909090909091)
		{
			value -= 0.8181818f;
			return 2f * end * 7.5625f * value;
		}
		value -= 0.95454544f;
		return 2f * end * 7.5625f * value;
	}

	// Token: 0x06000B6B RID: 2923 RVA: 0x0006B9B0 File Offset: 0x00069BB0
	public static float EaseInOutBounceD(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		if (value < num * 0.5f)
		{
			return EasingFunction.EaseInBounceD(0f, end, value * 2f) * 0.5f;
		}
		return EasingFunction.EaseOutBounceD(0f, end, value * 2f - num) * 0.5f;
	}

	// Token: 0x06000B6C RID: 2924 RVA: 0x0006BA08 File Offset: 0x00069C08
	public static float EaseInBackD(float start, float end, float value)
	{
		float num = 1.70158f;
		return 3f * (num + 1f) * (end - start) * value * value - 2f * num * (end - start) * value;
	}

	// Token: 0x06000B6D RID: 2925 RVA: 0x0006BA40 File Offset: 0x00069C40
	public static float EaseOutBackD(float start, float end, float value)
	{
		float num = 1.70158f;
		end -= start;
		value -= 1f;
		return end * ((num + 1f) * value * value + 2f * value * ((num + 1f) * value + num));
	}

	// Token: 0x06000B6E RID: 2926 RVA: 0x0006BA84 File Offset: 0x00069C84
	public static float EaseInOutBackD(float start, float end, float value)
	{
		float num = 1.70158f;
		end -= start;
		value /= 0.5f;
		if (value < 1f)
		{
			num *= 1.525f;
			return 0.5f * end * (num + 1f) * value * value + end * value * ((num + 1f) * value - num);
		}
		value -= 2f;
		num *= 1.525f;
		return 0.5f * end * ((num + 1f) * value * value + 2f * value * ((num + 1f) * value + num));
	}

	// Token: 0x06000B6F RID: 2927 RVA: 0x0006BB14 File Offset: 0x00069D14
	public static float EaseInElasticD(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4;
		if (num3 == 0f || num3 < Mathf.Abs(end))
		{
			num3 = end;
			num4 = num2 / 4f;
		}
		else
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
		}
		float num5 = 6.2831855f;
		return -num3 * num * num5 * Mathf.Cos(num5 * (num * (value - 1f) - num4) / num2) / num2 - 3.465736f * num3 * Mathf.Sin(num5 * (num * (value - 1f) - num4) / num2) * Mathf.Pow(2f, 10f * (value - 1f) + 1f);
	}

	// Token: 0x06000B70 RID: 2928 RVA: 0x0006BBCC File Offset: 0x00069DCC
	public static float EaseOutElasticD(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4;
		if (num3 == 0f || num3 < Mathf.Abs(end))
		{
			num3 = end;
			num4 = num2 * 0.25f;
		}
		else
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
		}
		return num3 * 3.1415927f * num * Mathf.Pow(2f, 1f - 10f * value) * Mathf.Cos(6.2831855f * (num * value - num4) / num2) / num2 - 3.465736f * num3 * Mathf.Pow(2f, 1f - 10f * value) * Mathf.Sin(6.2831855f * (num * value - num4) / num2);
	}

	// Token: 0x06000B71 RID: 2929 RVA: 0x0006BC8C File Offset: 0x00069E8C
	public static float EaseInOutElasticD(float start, float end, float value)
	{
		end -= start;
		float num = 1f;
		float num2 = num * 0.3f;
		float num3 = 0f;
		float num4;
		if (num3 == 0f || num3 < Mathf.Abs(end))
		{
			num3 = end;
			num4 = num2 / 4f;
		}
		else
		{
			num4 = num2 / 6.2831855f * Mathf.Asin(end / num3);
		}
		if (value < 1f)
		{
			value -= 1f;
			return -3.465736f * num3 * Mathf.Pow(2f, 10f * value) * Mathf.Sin(6.2831855f * (num * value - 2f) / num2) - num3 * 3.1415927f * num * Mathf.Pow(2f, 10f * value) * Mathf.Cos(6.2831855f * (num * value - num4) / num2) / num2;
		}
		value -= 1f;
		return num3 * 3.1415927f * num * Mathf.Cos(6.2831855f * (num * value - num4) / num2) / (num2 * Mathf.Pow(2f, 10f * value)) - 3.465736f * num3 * Mathf.Sin(6.2831855f * (num * value - num4) / num2) / Mathf.Pow(2f, 10f * value);
	}

	// Token: 0x06000B72 RID: 2930 RVA: 0x0006BDBC File Offset: 0x00069FBC
	public static float SpringD(float start, float end, float value)
	{
		value = Mathf.Clamp01(value);
		end -= start;
		return end * (6f * (1f - value) / 5f + 1f) * (-2.2f * Mathf.Pow(1f - value, 1.2f) * Mathf.Sin(3.1415927f * value * (2.5f * value * value * value + 0.2f)) + Mathf.Pow(1f - value, 2.2f) * (3.1415927f * (2.5f * value * value * value + 0.2f) + 23.561945f * value * value * value) * Mathf.Cos(3.1415927f * value * (2.5f * value * value * value + 0.2f)) + 1f) - 6f * end * (Mathf.Pow(1f - value, 2.2f) * Mathf.Sin(3.1415927f * value * (2.5f * value * value * value + 0.2f)) + value / 5f);
	}

	// Token: 0x06000B73 RID: 2931 RVA: 0x0006BEC4 File Offset: 0x0006A0C4
	public static EasingFunction.Function GetEasingFunction(EasingFunction.Ease easingFunction)
	{
		if (easingFunction == EasingFunction.Ease.EaseInQuad)
		{
			return new EasingFunction.Function(EasingFunction.EaseInQuad);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutQuad)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutQuad);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutQuad)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutQuad);
		}
		if (easingFunction == EasingFunction.Ease.EaseInCubic)
		{
			return new EasingFunction.Function(EasingFunction.EaseInCubic);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutCubic)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutCubic);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutCubic)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutCubic);
		}
		if (easingFunction == EasingFunction.Ease.EaseInQuart)
		{
			return new EasingFunction.Function(EasingFunction.EaseInQuart);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutQuart)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutQuart);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutQuart)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutQuart);
		}
		if (easingFunction == EasingFunction.Ease.EaseInQuint)
		{
			return new EasingFunction.Function(EasingFunction.EaseInQuint);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutQuint)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutQuint);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutQuint)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutQuint);
		}
		if (easingFunction == EasingFunction.Ease.EaseInSine)
		{
			return new EasingFunction.Function(EasingFunction.EaseInSine);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutSine)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutSine);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutSine)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutSine);
		}
		if (easingFunction == EasingFunction.Ease.EaseInExpo)
		{
			return new EasingFunction.Function(EasingFunction.EaseInExpo);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutExpo)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutExpo);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutExpo)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutExpo);
		}
		if (easingFunction == EasingFunction.Ease.EaseInCirc)
		{
			return new EasingFunction.Function(EasingFunction.EaseInCirc);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutCirc)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutCirc);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutCirc)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutCirc);
		}
		if (easingFunction == EasingFunction.Ease.Linear)
		{
			return new EasingFunction.Function(EasingFunction.Linear);
		}
		if (easingFunction == EasingFunction.Ease.Spring)
		{
			return new EasingFunction.Function(EasingFunction.Spring);
		}
		if (easingFunction == EasingFunction.Ease.EaseInBounce)
		{
			return new EasingFunction.Function(EasingFunction.EaseInBounce);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutBounce)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutBounce);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutBounce)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutBounce);
		}
		if (easingFunction == EasingFunction.Ease.EaseInBack)
		{
			return new EasingFunction.Function(EasingFunction.EaseInBack);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutBack)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutBack);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutBack)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutBack);
		}
		if (easingFunction == EasingFunction.Ease.EaseInElastic)
		{
			return new EasingFunction.Function(EasingFunction.EaseInElastic);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutElastic)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutElastic);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutElastic)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutElastic);
		}
		return null;
	}

	// Token: 0x06000B74 RID: 2932 RVA: 0x0006C108 File Offset: 0x0006A308
	public static EasingFunction.Function GetEasingFunctionDerivative(EasingFunction.Ease easingFunction)
	{
		if (easingFunction == EasingFunction.Ease.EaseInQuad)
		{
			return new EasingFunction.Function(EasingFunction.EaseInQuadD);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutQuad)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutQuadD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutQuad)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutQuadD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInCubic)
		{
			return new EasingFunction.Function(EasingFunction.EaseInCubicD);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutCubic)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutCubicD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutCubic)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutCubicD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInQuart)
		{
			return new EasingFunction.Function(EasingFunction.EaseInQuartD);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutQuart)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutQuartD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutQuart)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutQuartD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInQuint)
		{
			return new EasingFunction.Function(EasingFunction.EaseInQuintD);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutQuint)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutQuintD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutQuint)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutQuintD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInSine)
		{
			return new EasingFunction.Function(EasingFunction.EaseInSineD);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutSine)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutSineD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutSine)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutSineD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInExpo)
		{
			return new EasingFunction.Function(EasingFunction.EaseInExpoD);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutExpo)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutExpoD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutExpo)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutExpoD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInCirc)
		{
			return new EasingFunction.Function(EasingFunction.EaseInCircD);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutCirc)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutCircD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutCirc)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutCircD);
		}
		if (easingFunction == EasingFunction.Ease.Linear)
		{
			return new EasingFunction.Function(EasingFunction.LinearD);
		}
		if (easingFunction == EasingFunction.Ease.Spring)
		{
			return new EasingFunction.Function(EasingFunction.SpringD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInBounce)
		{
			return new EasingFunction.Function(EasingFunction.EaseInBounceD);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutBounce)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutBounceD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutBounce)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutBounceD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInBack)
		{
			return new EasingFunction.Function(EasingFunction.EaseInBackD);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutBack)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutBackD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutBack)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutBackD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInElastic)
		{
			return new EasingFunction.Function(EasingFunction.EaseInElasticD);
		}
		if (easingFunction == EasingFunction.Ease.EaseOutElastic)
		{
			return new EasingFunction.Function(EasingFunction.EaseOutElasticD);
		}
		if (easingFunction == EasingFunction.Ease.EaseInOutElastic)
		{
			return new EasingFunction.Function(EasingFunction.EaseInOutElasticD);
		}
		return null;
	}

	// Token: 0x04000DF8 RID: 3576
	private const float NATURAL_LOG_OF_2 = 0.6931472f;

	// Token: 0x020001AF RID: 431
	public enum Ease
	{
		// Token: 0x0400108D RID: 4237
		EaseInQuad,
		// Token: 0x0400108E RID: 4238
		EaseOutQuad,
		// Token: 0x0400108F RID: 4239
		EaseInOutQuad,
		// Token: 0x04001090 RID: 4240
		EaseInCubic,
		// Token: 0x04001091 RID: 4241
		EaseOutCubic,
		// Token: 0x04001092 RID: 4242
		EaseInOutCubic,
		// Token: 0x04001093 RID: 4243
		EaseInQuart,
		// Token: 0x04001094 RID: 4244
		EaseOutQuart,
		// Token: 0x04001095 RID: 4245
		EaseInOutQuart,
		// Token: 0x04001096 RID: 4246
		EaseInQuint,
		// Token: 0x04001097 RID: 4247
		EaseOutQuint,
		// Token: 0x04001098 RID: 4248
		EaseInOutQuint,
		// Token: 0x04001099 RID: 4249
		EaseInSine,
		// Token: 0x0400109A RID: 4250
		EaseOutSine,
		// Token: 0x0400109B RID: 4251
		EaseInOutSine,
		// Token: 0x0400109C RID: 4252
		EaseInExpo,
		// Token: 0x0400109D RID: 4253
		EaseOutExpo,
		// Token: 0x0400109E RID: 4254
		EaseInOutExpo,
		// Token: 0x0400109F RID: 4255
		EaseInCirc,
		// Token: 0x040010A0 RID: 4256
		EaseOutCirc,
		// Token: 0x040010A1 RID: 4257
		EaseInOutCirc,
		// Token: 0x040010A2 RID: 4258
		Linear,
		// Token: 0x040010A3 RID: 4259
		Spring,
		// Token: 0x040010A4 RID: 4260
		EaseInBounce,
		// Token: 0x040010A5 RID: 4261
		EaseOutBounce,
		// Token: 0x040010A6 RID: 4262
		EaseInOutBounce,
		// Token: 0x040010A7 RID: 4263
		EaseInBack,
		// Token: 0x040010A8 RID: 4264
		EaseOutBack,
		// Token: 0x040010A9 RID: 4265
		EaseInOutBack,
		// Token: 0x040010AA RID: 4266
		EaseInElastic,
		// Token: 0x040010AB RID: 4267
		EaseOutElastic,
		// Token: 0x040010AC RID: 4268
		EaseInOutElastic
	}

	// Token: 0x020001B0 RID: 432
	// (Invoke) Token: 0x06000D61 RID: 3425
	public delegate float Function(float s, float e, float v);
}
