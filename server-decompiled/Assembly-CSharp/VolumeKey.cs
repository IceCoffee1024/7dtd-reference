using System;

// Token: 0x02000BFA RID: 3066
public struct VolumeKey : IEquatable<VolumeKey>
{
	// Token: 0x06005BB8 RID: 23480 RVA: 0x00238FC2 File Offset: 0x002371C2
	public VolumeKey(Vector3i boxMin, Vector3i boxMax)
	{
		this.boxMin = boxMin;
		this.boxMax = boxMax;
	}

	// Token: 0x06005BB9 RID: 23481 RVA: 0x00238FD2 File Offset: 0x002371D2
	public VolumeKey(SleeperVolume volume)
	{
		this.boxMin = volume.BoxMin;
		this.boxMax = volume.BoxMax;
	}

	// Token: 0x06005BBA RID: 23482 RVA: 0x00238FEC File Offset: 0x002371EC
	public VolumeKey(TriggerVolume volume)
	{
		this.boxMin = volume.BoxMin;
		this.boxMax = volume.BoxMax;
	}

	// Token: 0x06005BBB RID: 23483 RVA: 0x00239006 File Offset: 0x00237206
	public VolumeKey(WallVolume volume)
	{
		this.boxMin = volume.BoxMin;
		this.boxMax = volume.BoxMax;
	}

	// Token: 0x06005BBC RID: 23484 RVA: 0x00239020 File Offset: 0x00237220
	public override int GetHashCode()
	{
		return HashCode.Combine<int, int>(this.boxMin.GetHashCode(), this.boxMax.GetHashCode());
	}

	// Token: 0x06005BBD RID: 23485 RVA: 0x00239049 File Offset: 0x00237249
	public bool Equals(VolumeKey other)
	{
		return other.boxMin == this.boxMin && other.boxMax == this.boxMax;
	}

	// Token: 0x06005BBE RID: 23486 RVA: 0x00239074 File Offset: 0x00237274
	public override bool Equals(object obj)
	{
		if (obj is VolumeKey)
		{
			VolumeKey volumeKey = (VolumeKey)obj;
			return this.Equals(volumeKey);
		}
		return false;
	}

	// Token: 0x06005BBF RID: 23487 RVA: 0x00239099 File Offset: 0x00237299
	public override string ToString()
	{
		return string.Format("({0}) ({1})", this.boxMin, this.boxMax);
	}

	// Token: 0x0400479A RID: 18330
	public Vector3i boxMin;

	// Token: 0x0400479B RID: 18331
	public Vector3i boxMax;
}
