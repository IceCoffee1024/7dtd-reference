using System;
using System.IO;
using System.Text;

namespace Platform
{
	// Token: 0x02001C46 RID: 7238
	public class PlatformLobbyId
	{
		// Token: 0x0600D6EA RID: 55018 RVA: 0x004D42E9 File Offset: 0x004D24E9
		public PlatformLobbyId(EPlatformIdentifier _platformId, string _lobbyId)
		{
			this.PlatformIdentifier = _platformId;
			this.LobbyId = _lobbyId;
		}

		// Token: 0x0600D6EB RID: 55019 RVA: 0x004D42FF File Offset: 0x004D24FF
		public int GetWriteLength(Encoding encoding)
		{
			return 1 + this.LobbyId.GetBinaryWriterLength(encoding);
		}

		// Token: 0x0600D6EC RID: 55020 RVA: 0x004D430F File Offset: 0x004D250F
		public void Write(BinaryWriter _writer)
		{
			_writer.Write((byte)this.PlatformIdentifier);
			if (this.PlatformIdentifier != EPlatformIdentifier.None)
			{
				_writer.Write(this.LobbyId);
			}
		}

		// Token: 0x0600D6ED RID: 55021 RVA: 0x004D4334 File Offset: 0x004D2534
		public static PlatformLobbyId Read(BinaryReader _reader)
		{
			byte b = _reader.ReadByte();
			string text = ((b != 0) ? _reader.ReadString() : string.Empty);
			return new PlatformLobbyId((EPlatformIdentifier)b, text);
		}

		// Token: 0x0400A376 RID: 41846
		public static readonly PlatformLobbyId None = new PlatformLobbyId(EPlatformIdentifier.None, string.Empty);

		// Token: 0x0400A377 RID: 41847
		public readonly EPlatformIdentifier PlatformIdentifier;

		// Token: 0x0400A378 RID: 41848
		public readonly string LobbyId;
	}
}
