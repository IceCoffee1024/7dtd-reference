using System;
using UnityEngine;

// Token: 0x0200052B RID: 1323
public class Faction
{
	// Token: 0x06002B59 RID: 11097 RVA: 0x00112FFB File Offset: 0x001111FB
	public Faction()
	{
	}

	// Token: 0x06002B5A RID: 11098 RVA: 0x00113014 File Offset: 0x00111214
	public Faction(string _name, bool _playerFaction = false, string _icon = "")
	{
		this.Name = _name;
		this.Icon = _icon;
		this.IsPlayerFaction = _playerFaction;
		for (int i = 0; i < 255; i++)
		{
			this.Relationships[i] = 400f;
		}
	}

	// Token: 0x06002B5B RID: 11099 RVA: 0x0011306C File Offset: 0x0011126C
	public void ModifyRelationship(byte _factionId, float _modifier)
	{
		float num = this.Relationships[(int)_factionId];
		if (num != 255f)
		{
			num = Mathf.Clamp(num + _modifier, 0f, 1000f);
		}
		this.Relationships[(int)_factionId] = num;
	}

	// Token: 0x06002B5C RID: 11100 RVA: 0x001130A6 File Offset: 0x001112A6
	public void SetRelationship(byte _factionId, float _value)
	{
		this.Relationships[(int)_factionId] = (float)((byte)Mathf.Clamp(_value, 0f, 1000f));
	}

	// Token: 0x06002B5D RID: 11101 RVA: 0x001130C2 File Offset: 0x001112C2
	public float GetRelationship(byte _factionId)
	{
		return this.Relationships[(int)_factionId];
	}

	// Token: 0x06002B5E RID: 11102 RVA: 0x001130CC File Offset: 0x001112CC
	public void SetAlly(byte _factionId)
	{
		this.Relationships[(int)_factionId] = 1000f;
	}

	// Token: 0x06002B5F RID: 11103 RVA: 0x001130DC File Offset: 0x001112DC
	public void Write(PooledBinaryWriter bw)
	{
		for (int i = 0; i < 255; i++)
		{
			bw.Write(this.Relationships[i]);
		}
		bw.Write(this.IsPlayerFaction);
	}

	// Token: 0x06002B60 RID: 11104 RVA: 0x00113114 File Offset: 0x00111314
	public void Read(PooledBinaryReader br)
	{
		this.Relationships = new float[255];
		for (int i = 0; i < 255; i++)
		{
			this.Relationships[i] = br.ReadSingle();
		}
		this.IsPlayerFaction = br.ReadBoolean();
	}

	// Token: 0x06002B61 RID: 11105 RVA: 0x0011315C File Offset: 0x0011135C
	public override string ToString()
	{
		return string.Format("{0} : {1}", this.Name, string.Join(", ", Array.ConvertAll<float, string>(this.Relationships, (float x) => x.ToCultureInvariantString())));
	}

	// Token: 0x0400213E RID: 8510
	public byte ID;

	// Token: 0x0400213F RID: 8511
	public string Name;

	// Token: 0x04002140 RID: 8512
	public string Icon;

	// Token: 0x04002141 RID: 8513
	public bool IsPlayerFaction;

	// Token: 0x04002142 RID: 8514
	public float[] Relationships = new float[255];
}
