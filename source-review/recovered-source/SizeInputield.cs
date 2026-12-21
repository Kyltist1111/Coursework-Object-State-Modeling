using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class SizeInputield : MonoBehaviour
{
	public InputField inputField;

	private VisualTableCode visualTableCode;

	private ButtonInEdit buttonInEdit;

	public void Start()
	{
		GameObject val = GameObject.Find("GameCode");
		visualTableCode = val.GetComponent<VisualTableCode>();
		buttonInEdit = val.GetComponent<ButtonInEdit>();
		((UnityEvent<string>)(object)inputField.onValueChanged).AddListener((UnityAction<string>)OnValueChanged);
		((UnityEvent<string>)(object)inputField.onEndEdit).AddListener((UnityAction<string>)OnEndEdit);
	}

	private void OnValueChanged(string newText)
	{
	}

	private void OnEndEdit(string finishedText)
	{
		Transform parent = ((Component)inputField).transform.parent;
		char c = ((Object)parent).name[((Object)parent).name.Length - 1];
		int num = (int)char.GetNumericValue(((Object)inputField).name[((Object)inputField).name.Length - 1]);
		int editCol = (int)char.GetNumericValue(c);
		if (num < 0)
		{
			num = -1;
		}
		visualTableCode.EditdTable(editCol, num, finishedText);
		buttonInEdit.isChanged = false;
	}
}
