using System;
using System.IO;

// Token: 0x02001288 RID: 4744
public class LiveStats
{
	// Token: 0x0600968A RID: 38538 RVA: 0x0038F656 File Offset: 0x0038D856
	public LiveStats(int _maxLiveLevel, int _oversaturationLevel)
	{
		this.maxLiveLevel = _maxLiveLevel;
		this.oversaturationLevel = _oversaturationLevel;
		this.Reset();
	}

	// Token: 0x0600968B RID: 38539 RVA: 0x0038F674 File Offset: 0x0038D874
	public void Copy(LiveStats other)
	{
		this.liveLevel = other.liveLevel;
		this.maxLiveLevel = other.maxLiveLevel;
		this.oversaturationLevel = other.oversaturationLevel;
		this.saturationLevel = other.saturationLevel;
		this.exhaustionLevel = other.exhaustionLevel;
		this.timer = other.timer;
	}

	// Token: 0x0600968C RID: 38540 RVA: 0x0038F6C9 File Offset: 0x0038D8C9
	public void Reset()
	{
		this.timer = 0;
		this.liveLevel = this.maxLiveLevel;
		this.saturationLevel = 0f;
		this.exhaustionLevel = 0f;
	}

	// Token: 0x0600968D RID: 38541 RVA: 0x0038F6F4 File Offset: 0x0038D8F4
	public void AddStats(int _addLifeValue)
	{
		this.liveLevel += _addLifeValue;
		if (this.liveLevel > this.maxLiveLevel)
		{
			this.saturationLevel += (float)(this.liveLevel - this.maxLiveLevel);
			this.liveLevel = this.maxLiveLevel;
			this.saturationLevel = Utils.FastMin(this.saturationLevel, (float)this.oversaturationLevel);
		}
		if (this.liveLevel < 0)
		{
			this.liveLevel = 0;
		}
	}

	// Token: 0x0600968E RID: 38542 RVA: 0x0038F76C File Offset: 0x0038D96C
	public void OnUpdate(EntityPlayer _entityPlayer)
	{
		while (this.exhaustionLevel > 1f)
		{
			this.exhaustionLevel -= 1f;
			if (this.saturationLevel > 0f)
			{
				this.saturationLevel = Math.Max(this.saturationLevel - 1f, 0f);
			}
			else
			{
				this.liveLevel = Math.Max(this.liveLevel - 1, 0);
			}
		}
	}

	// Token: 0x0600968F RID: 38543 RVA: 0x0038F7D9 File Offset: 0x0038D9D9
	public void Read(BinaryReader _br)
	{
		this.liveLevel = (int)_br.ReadInt16();
		this.timer = (int)_br.ReadInt16();
		this.saturationLevel = _br.ReadSingle();
		this.exhaustionLevel = _br.ReadSingle();
	}

	// Token: 0x06009690 RID: 38544 RVA: 0x0038F80B File Offset: 0x0038DA0B
	public void Write(BinaryWriter _bw)
	{
		_bw.Write((ushort)this.liveLevel);
		_bw.Write((ushort)this.timer);
		_bw.Write(this.saturationLevel);
		_bw.Write(this.exhaustionLevel);
	}

	// Token: 0x06009691 RID: 38545 RVA: 0x0038F83F File Offset: 0x0038DA3F
	public int GetLifeLevel()
	{
		return this.liveLevel;
	}

	// Token: 0x06009692 RID: 38546 RVA: 0x0038F847 File Offset: 0x0038DA47
	public int GetMaxLifeLevel()
	{
		return this.maxLiveLevel;
	}

	// Token: 0x06009693 RID: 38547 RVA: 0x0038F84F File Offset: 0x0038DA4F
	public void SetLifeLevel(int _value)
	{
		this.liveLevel = _value;
	}

	// Token: 0x06009694 RID: 38548 RVA: 0x0038F858 File Offset: 0x0038DA58
	public bool IsFilledUp()
	{
		return this.liveLevel >= this.maxLiveLevel;
	}

	// Token: 0x06009695 RID: 38549 RVA: 0x0038F86B File Offset: 0x0038DA6B
	public void AddExhaustion(float _v)
	{
		this.exhaustionLevel = Math.Min(this.exhaustionLevel + _v, 40f);
	}

	// Token: 0x06009696 RID: 38550 RVA: 0x0038F885 File Offset: 0x0038DA85
	public float GetSaturationLevel()
	{
		return this.saturationLevel;
	}

	// Token: 0x06009697 RID: 38551 RVA: 0x0038F88D File Offset: 0x0038DA8D
	public void SetSaturationLevel(float _level)
	{
		this.saturationLevel = _level;
	}

	// Token: 0x06009698 RID: 38552 RVA: 0x0038F896 File Offset: 0x0038DA96
	public float GetExhaustionLevel()
	{
		return this.exhaustionLevel;
	}

	// Token: 0x06009699 RID: 38553 RVA: 0x0038F89E File Offset: 0x0038DA9E
	public void SetExhaustionLevel(float _level)
	{
		this.exhaustionLevel = _level;
	}

	// Token: 0x0600969A RID: 38554 RVA: 0x0038F8A7 File Offset: 0x0038DAA7
	public float GetLifeLevelFraction()
	{
		return (float)this.liveLevel / (float)this.maxLiveLevel;
	}

	// Token: 0x0600969B RID: 38555 RVA: 0x0038F8B8 File Offset: 0x0038DAB8
	public LiveStats Clone()
	{
		LiveStats liveStats = new LiveStats(this.maxLiveLevel, this.oversaturationLevel);
		liveStats.SetSaturationLevel(this.saturationLevel);
		liveStats.SetExhaustionLevel(this.exhaustionLevel);
		liveStats.SetLifeLevel(this.liveLevel);
		return liveStats;
	}

	// Token: 0x040070FF RID: 28927
	[PublicizedFrom(EAccessModifier.Private)]
	public int liveLevel;

	// Token: 0x04007100 RID: 28928
	[PublicizedFrom(EAccessModifier.Private)]
	public int maxLiveLevel;

	// Token: 0x04007101 RID: 28929
	[PublicizedFrom(EAccessModifier.Private)]
	public int oversaturationLevel;

	// Token: 0x04007102 RID: 28930
	[PublicizedFrom(EAccessModifier.Private)]
	public float saturationLevel;

	// Token: 0x04007103 RID: 28931
	[PublicizedFrom(EAccessModifier.Private)]
	public float exhaustionLevel;

	// Token: 0x04007104 RID: 28932
	[PublicizedFrom(EAccessModifier.Private)]
	public int timer;
}
