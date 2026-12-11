using System;
using System.Runtime.CompilerServices;

namespace PrefabVolumes
{
	// Token: 0x0200191A RID: 6426
	public abstract class PrefabVolumeListAbs
	{
		// Token: 0x170018F1 RID: 6385
		// (get) Token: 0x0600C5BA RID: 50618
		public abstract PrefabVolumeAbs.EVolumeType VolumeType { get; }

		// Token: 0x170018F2 RID: 6386
		// (get) Token: 0x0600C5BB RID: 50619
		public abstract bool AnyUsedEntry { get; }

		// Token: 0x170018F3 RID: 6387
		// (get) Token: 0x0600C5BC RID: 50620
		public abstract int Count { get; }

		// Token: 0x0600C5BD RID: 50621
		public abstract PrefabVolumeAbs Get(int _index);

		// Token: 0x0600C5BE RID: 50622
		public abstract void CopyFrom(PrefabVolumeListAbs _other);

		// Token: 0x0600C5BF RID: 50623
		public abstract void ReadFromProperties(DynamicProperties _properties);

		// Token: 0x0600C5C0 RID: 50624
		public abstract void WriteToProperties(DynamicProperties _properties);

		// Token: 0x0600C5C1 RID: 50625
		public abstract void SendAllVolumesToClient(ClientInfo _clientInfo, int _prefabInstanceId);

		// Token: 0x0600C5C2 RID: 50626
		public abstract void Move(Vector3i _moveDistance);

		// Token: 0x0600C5C3 RID: 50627
		public abstract void RotateY(bool _bLeft, Vector3i _prefabSize);

		// Token: 0x0600C5C4 RID: 50628
		public abstract bool CanCreateVolume(string _prefabInstanceName, Vector3i _bbPos, Vector3i _startPos, Vector3i _size);

		// Token: 0x0600C5C5 RID: 50629
		[return: TupleElementNames(new string[] { "volumeIndex", "volume", "box" })]
		public abstract ValueTuple<int, PrefabVolumeAbs, SelectionBox> AddNewVolume(string _prefabInstanceName, Vector3i _bbPos, Vector3i _startPos, Vector3i _size);

		// Token: 0x0600C5C6 RID: 50630
		[return: TupleElementNames(new string[] { "volumeIndex", "volume", "box" })]
		public abstract ValueTuple<int, PrefabVolumeAbs, SelectionBox> CloneVolume(string _prefabInstanceName, Vector3i _bbPos, int _existingIndex, Vector3i _offset);

		// Token: 0x0600C5C7 RID: 50631
		public abstract void SetVolume(PrefabInstance _prefabInstance, int _index, PrefabVolumeAbs _volumeSettings);

		// Token: 0x0600C5C8 RID: 50632
		public abstract void CreateSelectionBoxes(PrefabInstance _prefabInstance);

		// Token: 0x0600C5C9 RID: 50633
		public abstract void ApplyVolumesToSelectionBoxes(PrefabInstance _prefabInstance);

		// Token: 0x0600C5CA RID: 50634
		public abstract void RemoveSelectionBoxes(PrefabInstance _prefabInstance);

		// Token: 0x0600C5CB RID: 50635
		public abstract void RemoveVolumes(PrefabInstance _prefabInstance);

		// Token: 0x0600C5CC RID: 50636
		public abstract void CopyVolumesIntoWorld(World _world, Chunk _chunk, Vector3i _offset);

		// Token: 0x0600C5CD RID: 50637 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Protected)]
		public PrefabVolumeListAbs()
		{
		}
	}
}
