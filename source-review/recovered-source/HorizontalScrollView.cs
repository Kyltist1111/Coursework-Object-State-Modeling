using UnityEngine;
using UnityEngine.UI;

public class HorizontalScrollView : MonoBehaviour
{
	[SerializeField]
	private Transform _contentStatusLoad;

	[SerializeField]
	private Transform _contentStatusEdit;

	[SerializeField]
	private Transform _contentStatus1LvlDec;

	[SerializeField]
	private Transform _contentStatusDistribution;

	[SerializeField]
	private Transform _contentStatus2LvlDec;

	public Transform _contentlistColl;

	public Transform _contentlistRow;

	public Transform _contentDbName;

	[SerializeField]
	private GameObject PrefabText;

	public Transform _contentDescription1lvl;

	public Transform _contentDescription2lvl;

	public Transform _contentDescription4lvl;

	private Transform _contentDescription;

	public void AddPrefabInContentStatus(string _text)
	{
		for (int i = 1; i <= 5; i++)
		{
			GameObject val = Object.Instantiate<GameObject>(PrefabText);
			switch (i)
			{
			case 1:
				val.transform.SetParent(_contentStatusLoad, false);
				break;
			case 2:
				val.transform.SetParent(_contentStatusEdit, false);
				break;
			case 3:
				val.transform.SetParent(_contentStatus1LvlDec, false);
				break;
			case 4:
				val.transform.SetParent(_contentStatusDistribution, false);
				break;
			case 5:
				val.transform.SetParent(_contentStatus2LvlDec, false);
				break;
			}
			val.GetComponent<Text>().text = _text;
		}
	}

	public void AddPrefabInList(string _text, string CollOrRow)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Object.Instantiate<GameObject>(PrefabText);
		if (CollOrRow == "coll")
		{
			val.transform.SetParent(_contentlistColl, false);
		}
		else if (CollOrRow == "row")
		{
			val.transform.SetParent(_contentlistRow, false);
		}
		else
		{
			if (((Component)_contentDbName).transform.childCount > 0)
			{
				foreach (Transform item in ((Component)_contentDbName).transform)
				{
					Object.Destroy((Object)(object)((Component)item).gameObject);
				}
			}
			val.transform.SetParent(_contentDbName, false);
		}
		val.GetComponent<Text>().text = _text;
	}

	public void DestroyColl()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (((Component)_contentlistColl).transform.childCount == 0)
		{
			return;
		}
		foreach (Transform item in _contentlistColl)
		{
			Object.Destroy((Object)(object)((Component)item).gameObject);
		}
	}

	public void DestroyRow()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (((Component)_contentlistRow).transform.childCount == 0)
		{
			return;
		}
		foreach (Transform item in _contentlistRow)
		{
			Object.Destroy((Object)(object)((Component)item).gameObject);
		}
	}

	public void FullDecsriptionLvl(int lvl, string _text)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		switch (lvl)
		{
		case 2:
			_contentDescription = _contentDescription2lvl;
			break;
		case 4:
			_contentDescription = _contentDescription4lvl;
			break;
		default:
			_contentDescription = _contentDescription1lvl;
			break;
		}
		GameObject val = Object.Instantiate<GameObject>(PrefabText);
		if (((Component)_contentDescription).transform.childCount == 5)
		{
			foreach (Transform item in _contentDescription)
			{
				Object.Destroy((Object)(object)((Component)item).gameObject);
			}
		}
		val.transform.SetParent(_contentDescription, false);
		val.GetComponent<Text>().text = _text;
	}
}
