using System;
using System.Collections.Generic;
using System.Globalization;

// Token: 0x02000546 RID: 1350
public class DamageMultiplier
{
	// Token: 0x06002C35 RID: 11317 RVA: 0x00117F71 File Offset: 0x00116171
	public DamageMultiplier()
	{
	}

	// Token: 0x06002C36 RID: 11318 RVA: 0x00117F84 File Offset: 0x00116184
	public DamageMultiplier(DynamicProperties _properties)
	{
		if (_properties.Classes.ContainsKey("DamageBonus"))
		{
			foreach (KeyValuePair<string, string> keyValuePair in _properties.Classes["DamageBonus"].Values)
			{
				float num = StringParsers.ParseFloat(keyValuePair.Value, 0, -1, NumberStyles.Any);
				this.addMultiplier(keyValuePair.Key, num);
			}
		}
	}

	// Token: 0x06002C37 RID: 11319 RVA: 0x00118024 File Offset: 0x00116224
	[PublicizedFrom(EAccessModifier.Private)]
	public void addMultiplier(string _name, float _value)
	{
		this.damageMultiplier[_name] = _value;
	}

	// Token: 0x06002C38 RID: 11320 RVA: 0x00118033 File Offset: 0x00116233
	public float Get(string _group)
	{
		if (_group == null || this.damageMultiplier == null || !this.damageMultiplier.ContainsKey(_group))
		{
			return 1f;
		}
		return this.damageMultiplier[_group];
	}

	// Token: 0x06002C39 RID: 11321 RVA: 0x00118060 File Offset: 0x00116260
	public void Read(PooledBinaryReader _br)
	{
		this.damageMultiplier.Clear();
		int num = (int)_br.ReadInt16();
		for (int i = 0; i < num; i++)
		{
			string text = _br.ReadString();
			float num2 = _br.ReadSingle();
			this.damageMultiplier.Add(text, num2);
		}
	}

	// Token: 0x06002C3A RID: 11322 RVA: 0x001180A8 File Offset: 0x001162A8
	public void Write(PooledBinaryWriter _bw)
	{
		_bw.Write((short)this.damageMultiplier.Count);
		foreach (KeyValuePair<string, float> keyValuePair in this.damageMultiplier)
		{
			_bw.Write(keyValuePair.Key);
			_bw.Write(keyValuePair.Value);
		}
	}

	// Token: 0x040021E7 RID: 8679
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<string, float> damageMultiplier = new Dictionary<string, float>();
}
