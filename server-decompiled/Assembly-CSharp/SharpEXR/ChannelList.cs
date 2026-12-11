using System;
using System.Collections;
using System.Collections.Generic;

namespace SharpEXR
{
	// Token: 0x0200171D RID: 5917
	public class ChannelList : IEnumerable<Channel>, IEnumerable
	{
		// Token: 0x17001734 RID: 5940
		// (get) Token: 0x0600B89E RID: 47262 RVA: 0x00444881 File Offset: 0x00442A81
		// (set) Token: 0x0600B89F RID: 47263 RVA: 0x00444889 File Offset: 0x00442A89
		public List<Channel> Channels { get; set; }

		// Token: 0x0600B8A0 RID: 47264 RVA: 0x00444892 File Offset: 0x00442A92
		public ChannelList()
		{
			this.Channels = new List<Channel>();
		}

		// Token: 0x0600B8A1 RID: 47265 RVA: 0x004448A8 File Offset: 0x00442AA8
		public void Read(EXRFile file, IEXRReader reader, int size)
		{
			int num = 0;
			Channel channel;
			int num2;
			while (this.ReadChannel(file, reader, out channel, out num2))
			{
				this.Channels.Add(channel);
				num += num2;
				if (num > size)
				{
					throw new EXRFormatException(string.Concat(new string[]
					{
						"Read ",
						num.ToString(),
						" bytes but Size was ",
						size.ToString(),
						"."
					}));
				}
			}
			num += num2;
			if (num != size)
			{
				throw new EXRFormatException(string.Concat(new string[]
				{
					"Read ",
					num.ToString(),
					" bytes but Size was ",
					size.ToString(),
					"."
				}));
			}
		}

		// Token: 0x0600B8A2 RID: 47266 RVA: 0x00444960 File Offset: 0x00442B60
		[PublicizedFrom(EAccessModifier.Private)]
		public bool ReadChannel(EXRFile file, IEXRReader reader, out Channel channel, out int bytesRead)
		{
			int position = reader.Position;
			string text = reader.ReadNullTerminatedString(255);
			if (text == "")
			{
				channel = null;
				bytesRead = reader.Position - position;
				return false;
			}
			channel = new Channel(text, (PixelType)reader.ReadInt32(), reader.ReadByte() > 0, reader.ReadByte(), reader.ReadByte(), reader.ReadByte(), reader.ReadInt32(), reader.ReadInt32());
			bytesRead = reader.Position - position;
			return true;
		}

		// Token: 0x0600B8A3 RID: 47267 RVA: 0x004449DE File Offset: 0x00442BDE
		public IEnumerator<Channel> GetEnumerator()
		{
			return this.Channels.GetEnumerator();
		}

		// Token: 0x0600B8A4 RID: 47268 RVA: 0x004449F0 File Offset: 0x00442BF0
		[PublicizedFrom(EAccessModifier.Private)]
		public IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17001735 RID: 5941
		public Channel this[int index]
		{
			get
			{
				return this.Channels[index];
			}
			set
			{
				this.Channels[index] = value;
			}
		}
	}
}
