using System;

// Token: 0x02000ADC RID: 2780
public readonly struct SignBakeRequest : IComparable<SignBakeRequest>
{
	// Token: 0x060052D5 RID: 21205 RVA: 0x001FBFF8 File Offset: 0x001FA1F8
	public SignBakeRequest(int groupIndex, int tier, float groupMinDistanceSquared)
	{
		this.GroupIndex = groupIndex;
		this.Tier = tier;
		this.GroupMinDistanceSquared = groupMinDistanceSquared;
	}

	// Token: 0x060052D6 RID: 21206 RVA: 0x001FC010 File Offset: 0x001FA210
	public int CompareTo(SignBakeRequest other)
	{
		int num = this.Tier.CompareTo(other.Tier);
		if (num != 0)
		{
			return num;
		}
		return this.GroupMinDistanceSquared.CompareTo(other.GroupMinDistanceSquared);
	}

	// Token: 0x0400407F RID: 16511
	public readonly int GroupIndex;

	// Token: 0x04004080 RID: 16512
	public readonly int Tier;

	// Token: 0x04004081 RID: 16513
	public readonly float GroupMinDistanceSquared;
}
