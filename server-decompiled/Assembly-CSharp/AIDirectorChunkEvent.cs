using System;
using UnityEngine.Scripting;

// Token: 0x02000410 RID: 1040
[Preserve]
public class AIDirectorChunkEvent
{
	// Token: 0x06002016 RID: 8214 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Private)]
	public AIDirectorChunkEvent()
	{
	}

	// Token: 0x06002017 RID: 8215 RVA: 0x000C2B68 File Offset: 0x000C0D68
	public AIDirectorChunkEvent(EnumAIDirectorChunkEvent _type, Vector3i _position, float _value, float _duration)
	{
		this.EventType = _type;
		this.Position = _position;
		this.Value = _value;
		this.Duration = _duration;
	}

	// Token: 0x06002018 RID: 8216 RVA: 0x000C2B90 File Offset: 0x000C0D90
	public void Write(PooledBinaryWriter _stream)
	{
		_stream.Write(2);
		_stream.Write(this.Position.x);
		_stream.Write(this.Position.y);
		_stream.Write(this.Position.z);
		_stream.Write(this.Value);
		_stream.Write((byte)this.EventType);
		_stream.Write(this.Duration);
	}

	// Token: 0x06002019 RID: 8217 RVA: 0x000C2BFC File Offset: 0x000C0DFC
	public static AIDirectorChunkEvent Read(PooledBinaryReader _stream)
	{
		int num = _stream.ReadInt32();
		AIDirectorChunkEvent aidirectorChunkEvent = new AIDirectorChunkEvent();
		aidirectorChunkEvent.Position.x = _stream.ReadInt32();
		aidirectorChunkEvent.Position.y = _stream.ReadInt32();
		aidirectorChunkEvent.Position.z = _stream.ReadInt32();
		aidirectorChunkEvent.Value = _stream.ReadSingle();
		aidirectorChunkEvent.EventType = (EnumAIDirectorChunkEvent)_stream.ReadByte();
		if (num >= 2)
		{
			aidirectorChunkEvent.Duration = _stream.ReadSingle();
		}
		else
		{
			_stream.ReadUInt64();
		}
		return aidirectorChunkEvent;
	}

	// Token: 0x040015DF RID: 5599
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cVersion = 2;

	// Token: 0x040015E0 RID: 5600
	public EnumAIDirectorChunkEvent EventType;

	// Token: 0x040015E1 RID: 5601
	public Vector3i Position;

	// Token: 0x040015E2 RID: 5602
	public float Value;

	// Token: 0x040015E3 RID: 5603
	public float Duration;
}
