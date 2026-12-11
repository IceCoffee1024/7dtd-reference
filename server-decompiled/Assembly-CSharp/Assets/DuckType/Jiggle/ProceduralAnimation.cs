using System;
using UnityEngine;

namespace Assets.DuckType.Jiggle
{
	// Token: 0x02001DEA RID: 7658
	[PublicizedFrom(EAccessModifier.Internal)]
	public class ProceduralAnimation : MonoBehaviour
	{
		// Token: 0x0600E1D2 RID: 57810 RVA: 0x00507123 File Offset: 0x00505323
		[PublicizedFrom(EAccessModifier.Private)]
		public void Awake()
		{
			this.m_RestPos = base.transform.position;
		}

		// Token: 0x0600E1D3 RID: 57811 RVA: 0x00507138 File Offset: 0x00505338
		[PublicizedFrom(EAccessModifier.Private)]
		public void Update()
		{
			float num = (this.MoveAlongX ? (Time.time * this.TranslationMultiplier) : 0f);
			if (this.ForwardAndBackward)
			{
				num += this.GetSineValue(this.Bounce, this.TranslationMultiplier);
			}
			base.transform.position = this.m_RestPos + new Vector3(num, this.UpAndDown ? this.GetSineValue(this.Bounce, this.TranslationMultiplier) : 0f, this.SideToSide ? this.GetSineValue(this.Bounce, this.TranslationMultiplier) : 0f);
			base.transform.rotation = Quaternion.Euler(this.RotateX ? (Mathf.Sin(Time.time * 6f) * 30f * this.RotationMultiplier) : base.transform.eulerAngles.x, this.RotateY ? (Mathf.Sin(Time.time * 6f) * 30f * this.RotationMultiplier) : base.transform.eulerAngles.y, base.transform.eulerAngles.z);
		}

		// Token: 0x0600E1D4 RID: 57812 RVA: 0x0050726C File Offset: 0x0050546C
		[PublicizedFrom(EAccessModifier.Private)]
		public float GetSineValue(bool bounce, float mult)
		{
			float num = Mathf.Sin(Time.time * 6f) * 3f * mult;
			if (!bounce)
			{
				return num;
			}
			return Mathf.Abs(num);
		}

		// Token: 0x0400AB1D RID: 43805
		[PublicizedFrom(EAccessModifier.Private)]
		[NonSerialized]
		public Vector3 m_RestPos;

		// Token: 0x0400AB1E RID: 43806
		public bool MoveAlongX;

		// Token: 0x0400AB1F RID: 43807
		public bool ForwardAndBackward;

		// Token: 0x0400AB20 RID: 43808
		public bool UpAndDown;

		// Token: 0x0400AB21 RID: 43809
		public bool SideToSide;

		// Token: 0x0400AB22 RID: 43810
		public bool Bounce;

		// Token: 0x0400AB23 RID: 43811
		public float TranslationMultiplier = 1f;

		// Token: 0x0400AB24 RID: 43812
		public bool RotateX;

		// Token: 0x0400AB25 RID: 43813
		public bool RotateY;

		// Token: 0x0400AB26 RID: 43814
		public float RotationMultiplier = 1f;
	}
}
