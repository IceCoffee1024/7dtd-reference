using System;

namespace Platform
{
	// Token: 0x02001C3A RID: 7226
	public interface IVirtualKeyboard
	{
		// Token: 0x0600D6AC RID: 54956
		void Init(IPlatform _owner);

		// Token: 0x0600D6AD RID: 54957
		string Open(string _title, string _defaultText, Action<bool, string> _onTextReceived, UIInput.InputType _mode = UIInput.InputType.Standard, bool _multiLine = false, uint singleLineLength = 200U);

		// Token: 0x0600D6AE RID: 54958
		void Destroy();
	}
}
