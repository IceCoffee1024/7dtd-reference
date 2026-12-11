using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020007FD RID: 2045
[Preserve]
public class NetPackageEntityVelocity : NetPackageEntityTargeted
{
	// Token: 0x17000664 RID: 1636
	// (get) Token: 0x06003C44 RID: 15428 RVA: 0x0002F1F0 File Offset: 0x0002D3F0
	public override NetPackageDirection PackageDirection
	{
		get
		{
			return NetPackageDirection.ToClient;
		}
	}

	// Token: 0x06003C45 RID: 15429 RVA: 0x001829C4 File Offset: 0x00180BC4
	public NetPackageEntityVelocity Setup(int _entityId, Vector3 _motion, bool _bAdd)
	{
		base.Setup(_entityId);
		this.bAdd = _bAdd;
		if (_motion.x < -8f)
		{
			_motion.x = -8f;
		}
		if (_motion.y < -8f)
		{
			_motion.y = -8f;
		}
		if (_motion.z < -8f)
		{
			_motion.z = -8f;
		}
		if (_motion.x > 8f)
		{
			_motion.x = 8f;
		}
		if (_motion.y > 8f)
		{
			_motion.y = 8f;
		}
		if (_motion.z > 8f)
		{
			_motion.z = 8f;
		}
		this.motion = _motion;
		return this;
	}

	// Token: 0x06003C46 RID: 15430 RVA: 0x00182A7D File Offset: 0x00180C7D
	public override void read(PooledBinaryReader _reader)
	{
		base.read(_reader);
		this.bAdd = _reader.ReadBoolean();
		this.motion = new Vector3(_reader.ReadSingle(), _reader.ReadSingle(), _reader.ReadSingle());
	}

	// Token: 0x06003C47 RID: 15431 RVA: 0x00182AB0 File Offset: 0x00180CB0
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.bAdd);
		_writer.Write(this.motion.x);
		_writer.Write(this.motion.y);
		_writer.Write(this.motion.z);
	}

	// Token: 0x06003C48 RID: 15432 RVA: 0x00182B04 File Offset: 0x00180D04
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		if (_world == null)
		{
			return;
		}
		Entity entity = _world.GetEntity(this.entityId);
		if (!(entity != null))
		{
			Log.Out("Discarding " + base.GetType().Name + " for entity Id=" + this.entityId.ToString());
			return;
		}
		if (!this.bAdd)
		{
			entity.SetVelocity(this.motion);
			return;
		}
		entity.AddVelocity(this.motion);
	}

	// Token: 0x040030EF RID: 12527
	[PublicizedFrom(EAccessModifier.Private)]
	public const float max = 8f;

	// Token: 0x040030F0 RID: 12528
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 motion;

	// Token: 0x040030F1 RID: 12529
	[PublicizedFrom(EAccessModifier.Private)]
	public bool bAdd;
}
