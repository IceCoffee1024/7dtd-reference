using System;

// Token: 0x020013AC RID: 5036
public class WeatherPackage
{
	// Token: 0x06009E48 RID: 40520 RVA: 0x003BEAFC File Offset: 0x003BCCFC
	public WeatherPackage()
	{
		this.param = new float[5];
	}

	// Token: 0x06009E49 RID: 40521 RVA: 0x003BEB10 File Offset: 0x003BCD10
	public void CopyTo(WeatherManager.BiomeWeather _bw)
	{
		_bw.remainingSeconds = this.remainingSeconds;
		for (int i = 0; i < this.param.Length; i++)
		{
			_bw.parameters[i].target = this.param[i];
		}
	}

	// Token: 0x06009E4A RID: 40522 RVA: 0x003BEB54 File Offset: 0x003BCD54
	public override string ToString()
	{
		string text = string.Format("id {0}, grp {1}, rsec {2}, params ", this.biomeId, this.groupIndex, this.remainingSeconds);
		for (int i = 0; i < this.param.Length; i++)
		{
			text += string.Format("{0}, ", this.param[i]);
		}
		return text;
	}

	// Token: 0x040077E3 RID: 30691
	public byte biomeId;

	// Token: 0x040077E4 RID: 30692
	public byte groupIndex;

	// Token: 0x040077E5 RID: 30693
	public byte remainingSeconds;

	// Token: 0x040077E6 RID: 30694
	public float[] param;
}
