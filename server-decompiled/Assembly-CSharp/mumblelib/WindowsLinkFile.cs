using System;
using System.IO.MemoryMappedFiles;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

namespace mumblelib
{
	// Token: 0x02001706 RID: 5894
	[PublicizedFrom(EAccessModifier.Internal)]
	public class WindowsLinkFile : ILinkFile, IDisposable
	{
		// Token: 0x0600B839 RID: 47161 RVA: 0x00442F00 File Offset: 0x00441100
		public unsafe WindowsLinkFile()
		{
			this.memoryMappedFile = MemoryMappedFile.CreateOrOpen("MumbleLink", (long)Marshal.SizeOf<WindowsLinkFile.WindowsLinkMemory>());
			byte* ptr = null;
			this.memoryMappedFile.CreateViewAccessor().SafeMemoryMappedViewHandle.AcquirePointer(ref ptr);
			this.ptr = (WindowsLinkFile.WindowsLinkMemory*)ptr;
		}

		// Token: 0x1700171D RID: 5917
		// (get) Token: 0x0600B83A RID: 47162 RVA: 0x00442F4A File Offset: 0x0044114A
		// (set) Token: 0x0600B83B RID: 47163 RVA: 0x00442F57 File Offset: 0x00441157
		public unsafe uint UIVersion
		{
			get
			{
				return this.ptr->uiVersion;
			}
			set
			{
				this.ptr->uiVersion = value;
			}
		}

		// Token: 0x0600B83C RID: 47164 RVA: 0x00442F65 File Offset: 0x00441165
		public unsafe void Tick()
		{
			this.ptr->uiTick += 1U;
		}

		// Token: 0x1700171E RID: 5918
		// (set) Token: 0x0600B83D RID: 47165 RVA: 0x00442F77 File Offset: 0x00441177
		public unsafe Vector3 AvatarPosition
		{
			set
			{
				Util.SetVector3(&this.ptr->fAvatarPosition.FixedElementField, value);
			}
		}

		// Token: 0x1700171F RID: 5919
		// (set) Token: 0x0600B83E RID: 47166 RVA: 0x00442F90 File Offset: 0x00441190
		public unsafe Vector3 AvatarForward
		{
			set
			{
				Util.SetVector3(&this.ptr->fAvatarFront.FixedElementField, value);
			}
		}

		// Token: 0x17001720 RID: 5920
		// (set) Token: 0x0600B83F RID: 47167 RVA: 0x00442FA9 File Offset: 0x004411A9
		public unsafe Vector3 AvatarTop
		{
			set
			{
				Util.SetVector3(&this.ptr->fAvatarTop.FixedElementField, value);
			}
		}

		// Token: 0x17001721 RID: 5921
		// (set) Token: 0x0600B840 RID: 47168 RVA: 0x00442FC2 File Offset: 0x004411C2
		public unsafe string Name
		{
			set
			{
				Util.SetString<ushort>(&this.ptr->name.FixedElementField, value, 256, Encoding.Unicode);
			}
		}

		// Token: 0x17001722 RID: 5922
		// (set) Token: 0x0600B841 RID: 47169 RVA: 0x00442FE5 File Offset: 0x004411E5
		public unsafe Vector3 CameraPosition
		{
			set
			{
				Util.SetVector3(&this.ptr->fCameraPosition.FixedElementField, value);
			}
		}

		// Token: 0x17001723 RID: 5923
		// (set) Token: 0x0600B842 RID: 47170 RVA: 0x00442FFE File Offset: 0x004411FE
		public unsafe Vector3 CameraForward
		{
			set
			{
				Util.SetVector3(&this.ptr->fCameraFront.FixedElementField, value);
			}
		}

		// Token: 0x17001724 RID: 5924
		// (set) Token: 0x0600B843 RID: 47171 RVA: 0x00443017 File Offset: 0x00441217
		public unsafe Vector3 CameraTop
		{
			set
			{
				Util.SetVector3(&this.ptr->fCameraTop.FixedElementField, value);
			}
		}

		// Token: 0x17001725 RID: 5925
		// (set) Token: 0x0600B844 RID: 47172 RVA: 0x00443030 File Offset: 0x00441230
		public unsafe string Identity
		{
			set
			{
				Util.SetString<ushort>(&this.ptr->identity.FixedElementField, value, 256, Encoding.Unicode);
			}
		}

		// Token: 0x17001726 RID: 5926
		// (set) Token: 0x0600B845 RID: 47173 RVA: 0x00443053 File Offset: 0x00441253
		public unsafe string Context
		{
			set
			{
				Util.SetContext(&this.ptr->context.FixedElementField, &this.ptr->context_len, value);
			}
		}

		// Token: 0x17001727 RID: 5927
		// (set) Token: 0x0600B846 RID: 47174 RVA: 0x00443078 File Offset: 0x00441278
		public unsafe string Description
		{
			set
			{
				Util.SetString<ushort>(&this.ptr->description.FixedElementField, value, 2048, Encoding.Unicode);
			}
		}

		// Token: 0x0600B847 RID: 47175 RVA: 0x0044309B File Offset: 0x0044129B
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600B848 RID: 47176 RVA: 0x004430AC File Offset: 0x004412AC
		[PublicizedFrom(EAccessModifier.Protected)]
		public ~WindowsLinkFile()
		{
			this.Dispose();
		}

		// Token: 0x0600B849 RID: 47177 RVA: 0x004430D8 File Offset: 0x004412D8
		[PublicizedFrom(EAccessModifier.Private)]
		public void Dispose(bool _disposing)
		{
			Log.Out("[MumbleLF] Disposing shm");
			if (!this.disposed)
			{
				if (_disposing)
				{
					this.memoryMappedFile.Dispose();
				}
				this.disposed = true;
			}
		}

		// Token: 0x040089CB RID: 35275
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly MemoryMappedFile memoryMappedFile;

		// Token: 0x040089CC RID: 35276
		[PublicizedFrom(EAccessModifier.Private)]
		public unsafe readonly WindowsLinkFile.WindowsLinkMemory* ptr;

		// Token: 0x040089CD RID: 35277
		[PublicizedFrom(EAccessModifier.Private)]
		public bool disposed;

		// Token: 0x02001707 RID: 5895
		[PublicizedFrom(EAccessModifier.Private)]
		public struct WindowsLinkMemory
		{
			// Token: 0x040089CE RID: 35278
			public uint uiVersion;

			// Token: 0x040089CF RID: 35279
			public uint uiTick;

			// Token: 0x040089D0 RID: 35280
			[FixedBuffer(typeof(float), 3)]
			public WindowsLinkFile.WindowsLinkMemory.<fAvatarPosition>e__FixedBuffer fAvatarPosition;

			// Token: 0x040089D1 RID: 35281
			[FixedBuffer(typeof(float), 3)]
			public WindowsLinkFile.WindowsLinkMemory.<fAvatarFront>e__FixedBuffer fAvatarFront;

			// Token: 0x040089D2 RID: 35282
			[FixedBuffer(typeof(float), 3)]
			public WindowsLinkFile.WindowsLinkMemory.<fAvatarTop>e__FixedBuffer fAvatarTop;

			// Token: 0x040089D3 RID: 35283
			[FixedBuffer(typeof(ushort), 256)]
			public WindowsLinkFile.WindowsLinkMemory.<name>e__FixedBuffer name;

			// Token: 0x040089D4 RID: 35284
			[FixedBuffer(typeof(float), 3)]
			public WindowsLinkFile.WindowsLinkMemory.<fCameraPosition>e__FixedBuffer fCameraPosition;

			// Token: 0x040089D5 RID: 35285
			[FixedBuffer(typeof(float), 3)]
			public WindowsLinkFile.WindowsLinkMemory.<fCameraFront>e__FixedBuffer fCameraFront;

			// Token: 0x040089D6 RID: 35286
			[FixedBuffer(typeof(float), 3)]
			public WindowsLinkFile.WindowsLinkMemory.<fCameraTop>e__FixedBuffer fCameraTop;

			// Token: 0x040089D7 RID: 35287
			[FixedBuffer(typeof(ushort), 256)]
			public WindowsLinkFile.WindowsLinkMemory.<identity>e__FixedBuffer identity;

			// Token: 0x040089D8 RID: 35288
			public uint context_len;

			// Token: 0x040089D9 RID: 35289
			[FixedBuffer(typeof(byte), 256)]
			public WindowsLinkFile.WindowsLinkMemory.<context>e__FixedBuffer context;

			// Token: 0x040089DA RID: 35290
			[FixedBuffer(typeof(ushort), 2048)]
			public WindowsLinkFile.WindowsLinkMemory.<description>e__FixedBuffer description;

			// Token: 0x02001708 RID: 5896
			[CompilerGenerated]
			[UnsafeValueType]
			[StructLayout(LayoutKind.Sequential, Size = 256)]
			public struct <context>e__FixedBuffer
			{
				// Token: 0x040089DB RID: 35291
				public byte FixedElementField;
			}

			// Token: 0x02001709 RID: 5897
			[CompilerGenerated]
			[UnsafeValueType]
			[StructLayout(LayoutKind.Sequential, Size = 4096)]
			public struct <description>e__FixedBuffer
			{
				// Token: 0x040089DC RID: 35292
				public ushort FixedElementField;
			}

			// Token: 0x0200170A RID: 5898
			[CompilerGenerated]
			[UnsafeValueType]
			[StructLayout(LayoutKind.Sequential, Size = 12)]
			public struct <fAvatarFront>e__FixedBuffer
			{
				// Token: 0x040089DD RID: 35293
				public float FixedElementField;
			}

			// Token: 0x0200170B RID: 5899
			[CompilerGenerated]
			[UnsafeValueType]
			[StructLayout(LayoutKind.Sequential, Size = 12)]
			public struct <fAvatarPosition>e__FixedBuffer
			{
				// Token: 0x040089DE RID: 35294
				public float FixedElementField;
			}

			// Token: 0x0200170C RID: 5900
			[CompilerGenerated]
			[UnsafeValueType]
			[StructLayout(LayoutKind.Sequential, Size = 12)]
			public struct <fAvatarTop>e__FixedBuffer
			{
				// Token: 0x040089DF RID: 35295
				public float FixedElementField;
			}

			// Token: 0x0200170D RID: 5901
			[CompilerGenerated]
			[UnsafeValueType]
			[StructLayout(LayoutKind.Sequential, Size = 12)]
			public struct <fCameraFront>e__FixedBuffer
			{
				// Token: 0x040089E0 RID: 35296
				public float FixedElementField;
			}

			// Token: 0x0200170E RID: 5902
			[CompilerGenerated]
			[UnsafeValueType]
			[StructLayout(LayoutKind.Sequential, Size = 12)]
			public struct <fCameraPosition>e__FixedBuffer
			{
				// Token: 0x040089E1 RID: 35297
				public float FixedElementField;
			}

			// Token: 0x0200170F RID: 5903
			[CompilerGenerated]
			[UnsafeValueType]
			[StructLayout(LayoutKind.Sequential, Size = 12)]
			public struct <fCameraTop>e__FixedBuffer
			{
				// Token: 0x040089E2 RID: 35298
				public float FixedElementField;
			}

			// Token: 0x02001710 RID: 5904
			[CompilerGenerated]
			[UnsafeValueType]
			[StructLayout(LayoutKind.Sequential, Size = 512)]
			public struct <identity>e__FixedBuffer
			{
				// Token: 0x040089E3 RID: 35299
				public ushort FixedElementField;
			}

			// Token: 0x02001711 RID: 5905
			[CompilerGenerated]
			[UnsafeValueType]
			[StructLayout(LayoutKind.Sequential, Size = 512)]
			public struct <name>e__FixedBuffer
			{
				// Token: 0x040089E4 RID: 35300
				public ushort FixedElementField;
			}
		}
	}
}
