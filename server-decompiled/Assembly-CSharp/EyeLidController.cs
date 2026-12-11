using System;
using UnityEngine;

// Token: 0x02000A60 RID: 2656
public class EyeLidController : MonoBehaviour
{
	// Token: 0x06004FED RID: 20461 RVA: 0x001E6CE4 File Offset: 0x001E4EE4
	[PublicizedFrom(EAccessModifier.Private)]
	public void Start()
	{
		this.entityAlive = base.GetComponentInParent<EntityAlive>();
		this.random = GameRandomManager.Instance.CreateGameRandom();
		this.nextBlinkTime = Time.time + this.random.RandomRange(1f, 5f);
		if (this.autoRecordEyeBoneTransforms)
		{
			this.leftTopLocalPosition = this.leftTopTransform.localPosition;
			this.leftBottomLocalPosition = this.leftBottomTransform.localPosition;
			this.leftTopRotation = this.leftTopTransform.localRotation;
			this.leftBottomRotation = this.leftBottomTransform.localRotation;
			this.rightTopLocalPosition = this.rightTopTransform.localPosition;
			this.rightBottomLocalPosition = this.rightBottomTransform.localPosition;
			this.rightTopRotation = this.rightTopTransform.localRotation;
			this.rightBottomRotation = this.rightBottomTransform.localRotation;
		}
	}

	// Token: 0x06004FEE RID: 20462 RVA: 0x001E6DC4 File Offset: 0x001E4FC4
	[PublicizedFrom(EAccessModifier.Private)]
	public void LateUpdate()
	{
		if (this.debug || (this.entityAlive != null && this.entityAlive.IsDead()))
		{
			this.blinkProgress = 1f;
		}
		else
		{
			if (Time.time > this.nextBlinkTime)
			{
				this.nextBlinkTime = Time.time + this.random.RandomRange(1f, 5f);
				this.blinkState = EyeLidController.BlinkState.Closing;
			}
			switch (this.blinkState)
			{
			case EyeLidController.BlinkState.Closing:
				this.blinkProgress += 20f * Time.deltaTime;
				if (this.blinkProgress >= 1f)
				{
					this.blinkProgress = 1f;
					this.blinkState = EyeLidController.BlinkState.Opening;
				}
				break;
			case EyeLidController.BlinkState.Opening:
				this.blinkProgress -= 10f * Time.deltaTime;
				if (this.blinkProgress <= 0f)
				{
					this.blinkProgress = 0f;
					this.blinkState = EyeLidController.BlinkState.Open;
				}
				break;
			}
		}
		this.leftTopTransform.localPosition = this.leftTopLocalPosition + this.topOffset * this.blinkProgress;
		this.leftTopTransform.localRotation = Quaternion.Euler(this.topRotation * this.blinkProgress) * this.leftTopRotation;
		this.leftBottomTransform.localPosition = this.leftBottomLocalPosition;
		this.leftBottomTransform.localRotation = Quaternion.Euler(this.bottomRotation * this.blinkProgress) * this.leftBottomRotation;
		this.rightTopTransform.localPosition = this.rightTopLocalPosition + this.topOffset * this.blinkProgress;
		this.rightTopTransform.localRotation = Quaternion.Euler(this.topRotation * this.blinkProgress) * this.rightTopRotation;
		this.rightBottomTransform.localPosition = this.rightBottomLocalPosition;
		this.rightBottomTransform.localRotation = Quaternion.Euler(this.bottomRotation * this.blinkProgress) * this.rightBottomRotation;
	}

	// Token: 0x04003D98 RID: 15768
	public Transform leftTopTransform;

	// Token: 0x04003D99 RID: 15769
	public Transform leftBottomTransform;

	// Token: 0x04003D9A RID: 15770
	public Transform rightTopTransform;

	// Token: 0x04003D9B RID: 15771
	public Transform rightBottomTransform;

	// Token: 0x04003D9C RID: 15772
	public Vector3 leftTopLocalPosition;

	// Token: 0x04003D9D RID: 15773
	public Vector3 leftBottomLocalPosition;

	// Token: 0x04003D9E RID: 15774
	public Quaternion leftTopRotation;

	// Token: 0x04003D9F RID: 15775
	public Quaternion leftBottomRotation;

	// Token: 0x04003DA0 RID: 15776
	public Vector3 rightTopLocalPosition;

	// Token: 0x04003DA1 RID: 15777
	public Vector3 rightBottomLocalPosition;

	// Token: 0x04003DA2 RID: 15778
	public Quaternion rightTopRotation;

	// Token: 0x04003DA3 RID: 15779
	public Quaternion rightBottomRotation;

	// Token: 0x04003DA4 RID: 15780
	public bool autoRecordEyeBoneTransforms;

	// Token: 0x04003DA5 RID: 15781
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float nextBlinkTime;

	// Token: 0x04003DA6 RID: 15782
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float blinkProgress;

	// Token: 0x04003DA7 RID: 15783
	public bool debug;

	// Token: 0x04003DA8 RID: 15784
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public EntityAlive entityAlive;

	// Token: 0x04003DA9 RID: 15785
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public GameRandom random;

	// Token: 0x04003DAA RID: 15786
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Vector3 topOffset = new Vector3(0f, 0f, 0.007f);

	// Token: 0x04003DAB RID: 15787
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Vector3 topRotation = new Vector3(40f, 0f, 0f);

	// Token: 0x04003DAC RID: 15788
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Vector3 bottomRotation = new Vector3(-10f, 0f, -10f);

	// Token: 0x04003DAD RID: 15789
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public EyeLidController.BlinkState blinkState;

	// Token: 0x02000A61 RID: 2657
	[PublicizedFrom(EAccessModifier.Private)]
	public enum BlinkState
	{
		// Token: 0x04003DAF RID: 15791
		Open,
		// Token: 0x04003DB0 RID: 15792
		Closing,
		// Token: 0x04003DB1 RID: 15793
		Opening
	}
}
