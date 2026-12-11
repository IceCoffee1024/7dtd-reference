using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

// Token: 0x02000875 RID: 2165
[Preserve]
public class NetPackageWaterSet : NetPackage
{
	// Token: 0x170006A6 RID: 1702
	// (get) Token: 0x06003EAD RID: 16045 RVA: 0x0018D2A3 File Offset: 0x0018B4A3
	public bool HasChanges
	{
		get
		{
			return this.changes.Count > 0;
		}
	}

	// Token: 0x06003EAE RID: 16046 RVA: 0x0018D2B3 File Offset: 0x0018B4B3
	public void SetSenderId(int _entityId)
	{
		this.senderEntityId = _entityId;
	}

	// Token: 0x06003EAF RID: 16047 RVA: 0x0018D2BC File Offset: 0x0018B4BC
	public void Reset()
	{
		this.senderEntityId = -1;
		this.changes.Clear();
	}

	// Token: 0x06003EB0 RID: 16048 RVA: 0x0018D2D0 File Offset: 0x0018B4D0
	public void AddChange(int _worldX, int _worldY, int _worldZ, WaterValue _data)
	{
		this.AddChange(new Vector3i(_worldX, _worldY, _worldZ), _data);
	}

	// Token: 0x06003EB1 RID: 16049 RVA: 0x0018D2E4 File Offset: 0x0018B4E4
	public void AddChange(Vector3i _worldPos, WaterValue _data)
	{
		NetPackageWaterSet.WaterSetInfo waterSetInfo = new NetPackageWaterSet.WaterSetInfo
		{
			worldPos = _worldPos,
			waterData = _data
		};
		this.changes.Add(waterSetInfo);
	}

	// Token: 0x06003EB2 RID: 16050 RVA: 0x0018D318 File Offset: 0x0018B518
	public override void read(PooledBinaryReader _br)
	{
		this.senderEntityId = _br.ReadInt32();
		this.changes.Clear();
		int num = (int)_br.ReadUInt16();
		for (int i = 0; i < num; i++)
		{
			NetPackageWaterSet.WaterSetInfo waterSetInfo = default(NetPackageWaterSet.WaterSetInfo);
			waterSetInfo.Read(_br);
			this.changes.Add(waterSetInfo);
		}
	}

	// Token: 0x06003EB3 RID: 16051 RVA: 0x0018D36C File Offset: 0x0018B56C
	public override void write(PooledBinaryWriter _bw)
	{
		base.write(_bw);
		_bw.Write(this.senderEntityId);
		int count = this.changes.Count;
		_bw.Write((ushort)count);
		for (int i = 0; i < this.changes.Count; i++)
		{
			this.changes[i].Write(_bw);
		}
	}

	// Token: 0x06003EB4 RID: 16052 RVA: 0x0018D3CC File Offset: 0x0018B5CC
	public void ApplyChanges(ChunkCluster _cc)
	{
		_cc.ChunkPosNeedsRegeneration_DelayedStart();
		for (int i = 0; i < this.changes.Count; i++)
		{
			NetPackageWaterSet.WaterSetInfo waterSetInfo = this.changes[i];
			_cc.SetWater(waterSetInfo.worldPos, waterSetInfo.waterData);
			GameManager.Instance.World.HandleWaterLevelChanged(waterSetInfo.worldPos, waterSetInfo.waterData.GetMassPercent());
		}
		_cc.ChunkPosNeedsRegeneration_DelayedStop();
	}

	// Token: 0x06003EB5 RID: 16053 RVA: 0x0018D43C File Offset: 0x0018B63C
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			SingletonMonoBehaviour<ConnectionManager>.Instance.SendPackage(this, false, -1, this.senderEntityId, -1, null, 192, false);
		}
		if (_world == null)
		{
			return;
		}
		ChunkCluster chunkCache = _world.ChunkCache;
		if (chunkCache == null)
		{
			return;
		}
		this.ApplyChanges(chunkCache);
	}

	// Token: 0x040032DD RID: 13021
	[PublicizedFrom(EAccessModifier.Private)]
	public int senderEntityId = -1;

	// Token: 0x040032DE RID: 13022
	[PublicizedFrom(EAccessModifier.Private)]
	public List<NetPackageWaterSet.WaterSetInfo> changes = new List<NetPackageWaterSet.WaterSetInfo>();

	// Token: 0x02000876 RID: 2166
	[PublicizedFrom(EAccessModifier.Private)]
	public struct WaterSetInfo
	{
		// Token: 0x06003EB7 RID: 16055 RVA: 0x0018D4A8 File Offset: 0x0018B6A8
		public void Read(PooledBinaryReader _br)
		{
			this.worldPos = StreamUtils.ReadVector3i(_br);
			this.waterData.Read(_br);
		}

		// Token: 0x06003EB8 RID: 16056 RVA: 0x0018D4C2 File Offset: 0x0018B6C2
		public void Write(PooledBinaryWriter _bw)
		{
			StreamUtils.Write(_bw, this.worldPos);
			this.waterData.Write(_bw);
		}

		// Token: 0x06003EB9 RID: 16057 RVA: 0x0018D4DC File Offset: 0x0018B6DC
		public static int GetLength()
		{
			return 12 + WaterValue.SerializedLength();
		}

		// Token: 0x040032DF RID: 13023
		public Vector3i worldPos;

		// Token: 0x040032E0 RID: 13024
		public WaterValue waterData;
	}
}
