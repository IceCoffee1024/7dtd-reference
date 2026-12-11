using System;
using UnityEngine.Scripting;

// Token: 0x020007CB RID: 1995
[Preserve]
public class NetPackageConfirmSpawnEntity : NetPackage
{
	// Token: 0x17000644 RID: 1604
	// (get) Token: 0x06003B40 RID: 15168 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003B41 RID: 15169 RVA: 0x0017EDAE File Offset: 0x0017CFAE
	public NetPackageConfirmSpawnEntity Setup(int _createdEntityId, Guid _key)
	{
		this.createdEntityId = _createdEntityId;
		this.key = _key;
		return this;
	}

	// Token: 0x06003B42 RID: 15170 RVA: 0x0017EDC0 File Offset: 0x0017CFC0
	public override void read(PooledBinaryReader _reader)
	{
		this.createdEntityId = (int)_reader.ReadInt64();
		byte[] array = new byte[16];
		_reader.Read(array, 0, 16);
		this.key = new Guid(array);
	}

	// Token: 0x06003B43 RID: 15171 RVA: 0x0017EDF9 File Offset: 0x0017CFF9
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write((long)this.createdEntityId);
		_writer.Write(this.key.ToByteArray());
	}

	// Token: 0x06003B44 RID: 15172 RVA: 0x0017EE20 File Offset: 0x0017D020
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world != null)
		{
			EntityPlayerLocal primaryPlayer = _world.GetPrimaryPlayer();
			if (primaryPlayer != null)
			{
				Entity entity = _world.GetEntity(this.createdEntityId);
				if (entity != null)
				{
					primaryPlayer.HandleRequestedEntitySpawn(this.key, entity);
				}
			}
		}
	}

	// Token: 0x04003032 RID: 12338
	[PublicizedFrom(EAccessModifier.Private)]
	public int createdEntityId;

	// Token: 0x04003033 RID: 12339
	[PublicizedFrom(EAccessModifier.Private)]
	public Guid key;
}
