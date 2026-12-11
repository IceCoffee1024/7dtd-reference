using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200065C RID: 1628
public class BuffValue
{
	// Token: 0x17000571 RID: 1393
	// (get) Token: 0x060034D1 RID: 13521 RVA: 0x0015DDA8 File Offset: 0x0015BFA8
	public BuffClass BuffClass
	{
		get
		{
			if (this.cachedBuff == null && !BuffManager.Buffs.TryGetValue(this.buffName, out this.cachedBuff))
			{
				Log.Error("Buff Class not found for '" + this.buffName + "'");
			}
			return this.cachedBuff;
		}
	}

	// Token: 0x17000572 RID: 1394
	// (get) Token: 0x060034D2 RID: 13522 RVA: 0x0015DDF5 File Offset: 0x0015BFF5
	// (set) Token: 0x060034D3 RID: 13523 RVA: 0x0015DE02 File Offset: 0x0015C002
	public bool Remove
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (this.buffFlags & BuffValue.BuffFlags.Remove) > BuffValue.BuffFlags.None;
		}
		set
		{
			if (value)
			{
				this.buffFlags |= BuffValue.BuffFlags.Remove;
				return;
			}
			this.buffFlags &= (BuffValue.BuffFlags)251;
		}
	}

	// Token: 0x17000573 RID: 1395
	// (get) Token: 0x060034D4 RID: 13524 RVA: 0x0015DE28 File Offset: 0x0015C028
	// (set) Token: 0x060034D5 RID: 13525 RVA: 0x0015DE35 File Offset: 0x0015C035
	public bool Finished
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (this.buffFlags & BuffValue.BuffFlags.Finished) > BuffValue.BuffFlags.None;
		}
		set
		{
			if (value)
			{
				this.buffFlags |= BuffValue.BuffFlags.Finished;
				return;
			}
			this.buffFlags &= (BuffValue.BuffFlags)253;
		}
	}

	// Token: 0x17000574 RID: 1396
	// (get) Token: 0x060034D6 RID: 13526 RVA: 0x0015DE5B File Offset: 0x0015C05B
	// (set) Token: 0x060034D7 RID: 13527 RVA: 0x0015DE68 File Offset: 0x0015C068
	public bool Started
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (this.buffFlags & BuffValue.BuffFlags.Started) > BuffValue.BuffFlags.None;
		}
		set
		{
			if (value)
			{
				this.buffFlags |= BuffValue.BuffFlags.Started;
				return;
			}
			this.buffFlags &= (BuffValue.BuffFlags)254;
		}
	}

	// Token: 0x17000575 RID: 1397
	// (get) Token: 0x060034D8 RID: 13528 RVA: 0x0015DE8E File Offset: 0x0015C08E
	// (set) Token: 0x060034D9 RID: 13529 RVA: 0x0015DE9C File Offset: 0x0015C09C
	public bool Invalid
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (this.buffFlags & BuffValue.BuffFlags.Invalid) > BuffValue.BuffFlags.None;
		}
		set
		{
			if (value)
			{
				this.buffFlags |= BuffValue.BuffFlags.Invalid;
				return;
			}
			this.buffFlags &= (BuffValue.BuffFlags)239;
		}
	}

	// Token: 0x17000576 RID: 1398
	// (get) Token: 0x060034DA RID: 13530 RVA: 0x0015DEC3 File Offset: 0x0015C0C3
	// (set) Token: 0x060034DB RID: 13531 RVA: 0x0015DED0 File Offset: 0x0015C0D0
	public bool Update
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (this.buffFlags & BuffValue.BuffFlags.Update) > BuffValue.BuffFlags.None;
		}
		set
		{
			if (value)
			{
				this.buffFlags |= BuffValue.BuffFlags.Update;
				return;
			}
			this.buffFlags &= (BuffValue.BuffFlags)247;
		}
	}

	// Token: 0x17000577 RID: 1399
	// (get) Token: 0x060034DC RID: 13532 RVA: 0x0015DEF6 File Offset: 0x0015C0F6
	// (set) Token: 0x060034DD RID: 13533 RVA: 0x0015DF04 File Offset: 0x0015C104
	public bool Paused
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return (this.buffFlags & BuffValue.BuffFlags.Paused) > BuffValue.BuffFlags.None;
		}
		set
		{
			if (value)
			{
				this.buffFlags |= BuffValue.BuffFlags.Paused;
				return;
			}
			this.buffFlags &= (BuffValue.BuffFlags)223;
		}
	}

	// Token: 0x17000578 RID: 1400
	// (get) Token: 0x060034DE RID: 13534 RVA: 0x0015DF2B File Offset: 0x0015C12B
	// (set) Token: 0x060034DF RID: 13535 RVA: 0x0015DF33 File Offset: 0x0015C133
	public int StackEffectMultiplier
	{
		get
		{
			return (int)this.stackEffectMultiplier;
		}
		set
		{
			this.stackEffectMultiplier = (byte)Mathf.Clamp(value, 0, 255);
		}
	}

	// Token: 0x17000579 RID: 1401
	// (get) Token: 0x060034E0 RID: 13536 RVA: 0x0015DF48 File Offset: 0x0015C148
	public float DurationInSeconds
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return this.durationTicks / 20f;
		}
	}

	// Token: 0x1700057A RID: 1402
	// (get) Token: 0x060034E1 RID: 13537 RVA: 0x0015DF58 File Offset: 0x0015C158
	// (set) Token: 0x060034E2 RID: 13538 RVA: 0x0015DF60 File Offset: 0x0015C160
	public uint DurationInTicks
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return this.durationTicks;
		}
		set
		{
			this.durationTicks = value;
			this.updateTicks = (ushort)value;
		}
	}

	// Token: 0x060034E3 RID: 13539 RVA: 0x0015DF74 File Offset: 0x0015C174
	public void DurationTick()
	{
		this.durationTicks += 1U;
		ushort num = this.updateTicks + 1;
		this.updateTicks = num;
		if ((int)num >= this.BuffClass.UpdateRateTicks)
		{
			this.Update = true;
			this.updateTicks = 0;
		}
	}

	// Token: 0x060034E4 RID: 13540 RVA: 0x0015DFBC File Offset: 0x0015C1BC
	public void DurationTriggerUpdate()
	{
		this.updateTicks = 32767;
	}

	// Token: 0x1700057B RID: 1403
	// (get) Token: 0x060034E5 RID: 13541 RVA: 0x0015DFC9 File Offset: 0x0015C1C9
	public string BuffName
	{
		get
		{
			return this.buffName;
		}
	}

	// Token: 0x1700057C RID: 1404
	// (get) Token: 0x060034E6 RID: 13542 RVA: 0x0015DFD1 File Offset: 0x0015C1D1
	public int InstigatorId
	{
		get
		{
			return this.instigatorId;
		}
	}

	// Token: 0x1700057D RID: 1405
	// (get) Token: 0x060034E7 RID: 13543 RVA: 0x0015DFD9 File Offset: 0x0015C1D9
	public Vector3i InstigatorPos
	{
		get
		{
			return this.instigatorPos;
		}
	}

	// Token: 0x060034E8 RID: 13544 RVA: 0x0000640C File Offset: 0x0000460C
	public BuffValue()
	{
	}

	// Token: 0x060034E9 RID: 13545 RVA: 0x0015DFE4 File Offset: 0x0015C1E4
	public BuffValue(string _buffEffectGroupId, Vector3i _instigatorPos, int _instigatorId = -1, BuffClass _buffClass = null)
	{
		this.buffName = _buffEffectGroupId;
		this.stackEffectMultiplier = 1;
		this.durationTicks = 0U;
		this.instigatorId = _instigatorId;
		this.buffFlags = BuffValue.BuffFlags.None;
		this.updateTicks = 0;
		this.instigatorPos = _instigatorPos;
		if (_buffClass == null)
		{
			this.cacheBuffClassPointer();
			return;
		}
		this.cachedBuff = _buffClass;
	}

	// Token: 0x060034EA RID: 13546 RVA: 0x0015E03B File Offset: 0x0015C23B
	public void ClearBuffClassLink()
	{
		this.cachedBuff = null;
	}

	// Token: 0x060034EB RID: 13547 RVA: 0x0015E044 File Offset: 0x0015C244
	[PublicizedFrom(EAccessModifier.Private)]
	public void cacheBuffClassPointer()
	{
		if (!BuffManager.Buffs.TryGetValue(this.buffName, out this.cachedBuff))
		{
			this.Remove = true;
		}
	}

	// Token: 0x060034EC RID: 13548 RVA: 0x0015E068 File Offset: 0x0015C268
	public void Tick()
	{
		BuffClass buffClass = this.BuffClass;
		if (buffClass != null)
		{
			buffClass.Tick(this);
			return;
		}
		this.Remove = true;
	}

	// Token: 0x060034ED RID: 13549 RVA: 0x0015E090 File Offset: 0x0015C290
	public void Write(PooledBinaryWriter _bw)
	{
		_bw.Write(this.buffName);
		_bw.Write(this.stackEffectMultiplier);
		_bw.Write(this.durationTicks);
		_bw.Write(this.instigatorId);
		_bw.Write((byte)this.buffFlags);
		_bw.Write(this.updateTicks);
		StreamUtils.Write(_bw, this.instigatorPos);
	}

	// Token: 0x060034EE RID: 13550 RVA: 0x0015E0F4 File Offset: 0x0015C2F4
	public void Read(PooledBinaryReader _br, int _version)
	{
		if (_version < 2)
		{
			int num = _br.ReadInt32();
			using (Dictionary<string, BuffClass>.KeyCollection.Enumerator enumerator = BuffManager.Buffs.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					string text = enumerator.Current;
					if (text.GetHashCode() == num)
					{
						this.buffName = BuffManager.Buffs[text].Name;
						break;
					}
				}
				goto IL_0070;
			}
		}
		this.buffName = _br.ReadString().ToLower();
		IL_0070:
		this.stackEffectMultiplier = _br.ReadByte();
		this.durationTicks = _br.ReadUInt32();
		this.instigatorId = _br.ReadInt32();
		this.buffFlags = (BuffValue.BuffFlags)_br.ReadByte();
		if (_version == 0)
		{
			this.updateTicks = (ushort)_br.ReadByte();
		}
		else
		{
			this.updateTicks = _br.ReadUInt16();
		}
		if (_version >= 3)
		{
			this.instigatorPos = StreamUtils.ReadVector3i(_br);
		}
		this.cacheBuffClassPointer();
	}

	// Token: 0x040029E7 RID: 10727
	[PublicizedFrom(EAccessModifier.Private)]
	public BuffClass cachedBuff;

	// Token: 0x040029E8 RID: 10728
	public string InstigatorItemName;

	// Token: 0x040029E9 RID: 10729
	[PublicizedFrom(EAccessModifier.Private)]
	public string buffName;

	// Token: 0x040029EA RID: 10730
	[PublicizedFrom(EAccessModifier.Private)]
	public byte stackEffectMultiplier;

	// Token: 0x040029EB RID: 10731
	[PublicizedFrom(EAccessModifier.Private)]
	public uint durationTicks;

	// Token: 0x040029EC RID: 10732
	[PublicizedFrom(EAccessModifier.Private)]
	public int instigatorId;

	// Token: 0x040029ED RID: 10733
	[PublicizedFrom(EAccessModifier.Private)]
	public BuffValue.BuffFlags buffFlags;

	// Token: 0x040029EE RID: 10734
	[PublicizedFrom(EAccessModifier.Private)]
	public ushort updateTicks;

	// Token: 0x040029EF RID: 10735
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i instigatorPos;

	// Token: 0x0200065D RID: 1629
	[PublicizedFrom(EAccessModifier.Private)]
	public enum BuffFlags : byte
	{
		// Token: 0x040029F1 RID: 10737
		None,
		// Token: 0x040029F2 RID: 10738
		Started,
		// Token: 0x040029F3 RID: 10739
		Finished,
		// Token: 0x040029F4 RID: 10740
		Remove = 4,
		// Token: 0x040029F5 RID: 10741
		Update = 8,
		// Token: 0x040029F6 RID: 10742
		Invalid = 16,
		// Token: 0x040029F7 RID: 10743
		Paused = 32
	}
}
