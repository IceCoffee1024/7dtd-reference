using System;
using System.Threading;
using UnityEngine.Scripting;

// Token: 0x020003C6 RID: 966
[Preserve]
public class NetPackageDynamicMesh : DynamicMeshServerData, IMemoryPoolableObject
{
	// Token: 0x06001CDA RID: 7386 RVA: 0x000AE64C File Offset: 0x000AC84C
	public void Setup(DynamicMeshItem item, byte[] byteArray)
	{
		this.Item = item;
		this.bytes = byteArray;
		this.X = item.WorldPosition.x;
		this.Z = item.WorldPosition.z;
		this.UpdateTime = item.UpdateTime;
		DynamicMeshItem item2 = this.Item;
		this.PresumedLength = ((item2 != null) ? item2.PackageLength : 0);
	}

	// Token: 0x06001CDB RID: 7387 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool Prechecks()
	{
		return true;
	}

	// Token: 0x17000360 RID: 864
	// (get) Token: 0x06001CDC RID: 7388 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool FlushQueue
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001CDD RID: 7389 RVA: 0x000AE6B0 File Offset: 0x000AC8B0
	public override void read(PooledBinaryReader reader)
	{
		this.X = reader.ReadInt32();
		this.Z = reader.ReadInt32();
		this.UpdateTime = reader.ReadInt32();
		int num = reader.ReadInt32();
		NetPackageDynamicMesh.Count++;
		if (!SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			string text = string.Concat(new string[]
			{
				DynamicMeshFile.MeshLocation,
				this.X.ToString(),
				",",
				this.Z.ToString(),
				".mesh"
			});
			if (DynamicMeshManager.DoLog)
			{
				Log.Out(string.Format("Reading {0},{1} len {2}", this.X, this.Z, num));
			}
			if (num == 0)
			{
				if (DynamicMeshManager.Instance != null)
				{
					DynamicMeshManager.Instance.ArrangeChunkRemoval(this.X, this.Z);
				}
				this.bytes = null;
				return;
			}
			int num2 = 0;
			this.bytes = DynamicMeshThread.ChunkDataQueue.GetFromPool(num);
			reader.Read(this.bytes, 0, num);
			if (string.IsNullOrWhiteSpace(DynamicMeshFile.MeshLocation))
			{
				this.IsValidUpdate = false;
				return;
			}
			while (num2++ < 10)
			{
				try
				{
					this.IsValidUpdate = DynamicMeshThread.ChunkDataQueue.SaveNetPackageData(this.X, this.Z, this.bytes, this.UpdateTime);
					break;
				}
				catch (Exception)
				{
					Log.Out(string.Concat(new string[]
					{
						"Failed attempt ",
						num2.ToString(),
						" to write mesh ",
						text,
						". Retrying..."
					}));
					Thread.Sleep(1000);
				}
			}
		}
	}

	// Token: 0x06001CDE RID: 7390 RVA: 0x000AE860 File Offset: 0x000ACA60
	public override void write(PooledBinaryWriter writer)
	{
		base.write(writer);
		writer.Write(this.X);
		writer.Write(this.Z);
		writer.Write(this.UpdateTime);
		int num = this.PresumedLength;
		long position = writer.BaseStream.Position;
		string text = "start";
		try
		{
			text = "len";
			if (DynamicMeshManager.DoLog)
			{
				Log.Out(string.Format("Sending {0},{1} len {2}", this.X, this.Z, num));
			}
			text = "lencheck";
			if (NetPackageDynamicMesh.MaxLength < num)
			{
				NetPackageDynamicMesh.MaxLength = num;
				if (DynamicMeshManager.DoLog)
				{
					Log.Out("New dyMesh maxLen: " + NetPackageDynamicMesh.MaxLength.ToString());
				}
			}
			NetPackageDynamicMesh.LastLength = num;
			NetPackageDynamicMesh.LastX = this.X;
			NetPackageDynamicMesh.LastZ = this.Z;
			text = "writelen";
			writer.Write(num);
			if (this.bytes != null)
			{
				text = "writebytes";
				if (this.bytes.Length < num)
				{
					text = "writebytecheck";
					Log.Warning("Dymesh byte length was lower than expected. Len was " + num.ToString() + " and bytes were " + this.bytes.Length.ToString());
					num = (this.PresumedLength = this.bytes.Length);
				}
				text = "writenow";
				writer.Write(this.bytes, 0, num);
			}
		}
		catch (Exception ex)
		{
			string text2 = " ERROR MESH EXCEPTION\r\ndyMesh netWrite error: {0}\r\n({1},{2})\r\nLength: {3}\r\nLen: {4}\r\nbytes: {5}\r\nMaxLength: {6}\r\nwriterStartPosition: {7}\r\nwriterLength: {8}\r\nwriterPos: {9}\r\nstep: {10}\r\n";
			object[] array = new object[11];
			array[0] = ex.Message;
			array[1] = this.X;
			array[2] = this.Z;
			array[3] = num;
			array[4] = num;
			int num2 = 5;
			byte[] array2 = this.bytes;
			array[num2] = ((array2 != null) ? array2.Length.ToString() : null) ?? "null";
			array[6] = NetPackageDynamicMesh.MaxLength;
			array[7] = position;
			array[8] = writer.BaseStream.Length;
			array[9] = writer.BaseStream.Position;
			array[10] = text;
			Log.Error(string.Format(text2, array));
			throw ex;
		}
	}

	// Token: 0x17000361 RID: 865
	// (get) Token: 0x06001CDF RID: 7391 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.Both;
		}
	}

	// Token: 0x06001CE0 RID: 7392 RVA: 0x000AEA90 File Offset: 0x000ACC90
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (!DynamicMeshManager.CONTENT_ENABLED)
		{
			return;
		}
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer)
		{
			DynamicMeshServer.ClientReadyForNextMesh(this);
			return;
		}
		if (this.IsValidUpdate)
		{
			DynamicMeshManager.AddDataFromServer(this.X, this.Z);
		}
		NetPackageDynamicMesh package = NetPackageManager.GetPackage<NetPackageDynamicMesh>();
		SingletonMonoBehaviour<ConnectionManager>.Instance.SendToServer(package, false);
	}

	// Token: 0x06001CE1 RID: 7393 RVA: 0x000AEAE3 File Offset: 0x000ACCE3
	public void Reset()
	{
		DynamicMeshServer.SyncRelease(this.Item);
		this.Item = null;
		this.Attempts = 0;
		this.bytes = null;
		this.PresumedLength = 0;
	}

	// Token: 0x06001CE2 RID: 7394 RVA: 0x000AEB0C File Offset: 0x000ACD0C
	public void Cleanup()
	{
		this.Reset();
	}

	// Token: 0x17000362 RID: 866
	// (get) Token: 0x06001CE3 RID: 7395 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override int Channel
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x17000363 RID: 867
	// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool Compress
	{
		get
		{
			return true;
		}
	}

	// Token: 0x040012DB RID: 4827
	public static byte[] DelayedMessageBytes = new byte[1];

	// Token: 0x040012DC RID: 4828
	public static int MaxMessageSize = 2097152;

	// Token: 0x040012DD RID: 4829
	public static int MaxLength = 0;

	// Token: 0x040012DE RID: 4830
	public static int LastLength;

	// Token: 0x040012DF RID: 4831
	public static int LastZ;

	// Token: 0x040012E0 RID: 4832
	public static int LastX;

	// Token: 0x040012E1 RID: 4833
	public static int Count = 0;

	// Token: 0x040012E2 RID: 4834
	[PublicizedFrom(EAccessModifier.Private)]
	public DynamicMeshItem Item;

	// Token: 0x040012E3 RID: 4835
	public int Attempts;

	// Token: 0x040012E4 RID: 4836
	public int PresumedLength;

	// Token: 0x040012E5 RID: 4837
	public int UpdateTime;

	// Token: 0x040012E6 RID: 4838
	[PublicizedFrom(EAccessModifier.Private)]
	public byte[] bytes;

	// Token: 0x040012E7 RID: 4839
	[PublicizedFrom(EAccessModifier.Private)]
	public bool IsValidUpdate;
}
