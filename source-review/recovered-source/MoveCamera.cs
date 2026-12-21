using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MoveCamera : MonoBehaviour
{
	public Transform MainCameraTrans;

	public Dropdown LvlDecLoad;

	public GameObject ErrorValueE;

	public GameObject ErrorValueA;

	public Dropdown LvlDecEdit;

	public Dropdown LvlDec1LVL;

	public Dropdown LvlDec2LVL;

	public Dropdown LvlDec3LVL;

	public Dropdown LvlDec4LVL;

	public GameObject zPlusMinReal1lvl;

	public GameObject ПрогнозPlusMin1lvl;

	public GameObject L1VLDEC;

	public Text AValueText;

	public Text EValueText;

	public Text AValueText2;

	public Text EValueText2;

	public Text AValueText4;

	public Text EValueText4;

	public GameObject Discript2lvl;

	public GameObject zPlusMinReal2lvl;

	public GameObject ПрогнозPlusMin2lvl;

	public GameObject L2VLDEC;

	private GameObject Status2lvl;

	public GameObject z4lvl;

	public GameObject Прогноз4lvl;

	public GameObject L4VLDEC;

	private HorizontalScrollView horizontalScrollView;

	private ButtonInLoad buttonInLoad;

	private ButtonInEdit buttonInEdit;

	private Lvl1 lvl1;

	private Lvl2 lvl2;

	private Lvl4 lvl4;

	private int _index;

	private void Start()
	{
		horizontalScrollView = ((Component)this).GetComponent<HorizontalScrollView>();
		lvl1 = ((Component)this).GetComponent<Lvl1>();
		lvl2 = ((Component)this).GetComponent<Lvl2>();
		buttonInLoad = ((Component)this).GetComponent<ButtonInLoad>();
		buttonInEdit = ((Component)this).GetComponent<ButtonInEdit>();
		lvl4 = ((Component)this).GetComponent<Lvl4>();
		horizontalScrollView.AddPrefabInContentStatus("Внимание! \nЧтобы открыть уровни декомпозиции, подключите базу данных и откройте в окне Edit таблицу исходных данных (не закрывайте ее).");
		LvlDecLoad.value = 4;
		LvlDecEdit.value = 4;
		_index = 4;
		((UnityEvent<int>)(object)LvlDecLoad.onValueChanged).AddListener((UnityAction<int>)OnDDLvlDec_changedIndex);
		((UnityEvent<int>)(object)LvlDecEdit.onValueChanged).AddListener((UnityAction<int>)OnDDLvlDec_changedIndex);
		((UnityEvent<int>)(object)LvlDec1LVL.onValueChanged).AddListener((UnityAction<int>)OnDDLvlDec_changedIndex);
		((UnityEvent<int>)(object)LvlDec2LVL.onValueChanged).AddListener((UnityAction<int>)OnDDLvlDec_changedIndex);
		((UnityEvent<int>)(object)LvlDec3LVL.onValueChanged).AddListener((UnityAction<int>)OnDDLvlDec_changedIndex);
		((UnityEvent<int>)(object)LvlDec4LVL.onValueChanged).AddListener((UnityAction<int>)OnDDLvlDec_changedIndex);
		Status2lvl = GameObject.Find("Status 2lvl");
		Status2lvl.SetActive(false);
	}

	public void CameraMoveOnClickEdit()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		LvlDecLoad.value = 4;
		LvlDecEdit.value = 4;
		_index = 4;
		MainCameraTrans.position = Vector2.op_Implicit(new Vector2(0f, 0f));
	}

	public void CameraMoveOnClickLoad()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		LvlDecLoad.value = 4;
		LvlDecEdit.value = 4;
		LvlDec1LVL.value = 2;
		LvlDec2LVL.value = 2;
		LvlDec3LVL.value = 2;
		LvlDec4LVL.value = 2;
		_index = 4;
		MainCameraTrans.position = Vector2.op_Implicit(new Vector2(-50f, 0f));
	}

	public void CloseApp()
	{
		Application.Quit();
	}

	private void OnDDLvlDec_changedIndex(int index)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckOpening())
		{
			LvlDecLoad.value = 4;
			LvlDecEdit.value = 4;
			_index = 4;
			return;
		}
		if (lvl1.ChanginLVL)
		{
			lvl1.CloseAllTableLVL();
			lvl2.CloseAllTableLVL2();
			lvl4.CloseAllTableLVL4();
		}
		switch (index)
		{
		case 0:
			_index = 0;
			LvlDec1LVL.value = 0;
			MainCameraTrans.position = Vector2.op_Implicit(new Vector2(50f, 0f));
			zPlusMinReal1lvl.SetActive(true);
			ПрогнозPlusMin1lvl.SetActive(false);
			L1VLDEC.SetActive(false);
			zPlusMinReal2lvl.SetActive(false);
			ПрогнозPlusMin2lvl.SetActive(false);
			L2VLDEC.SetActive(false);
			break;
		case 1:
			_index = 1;
			LvlDec2LVL.value = 1;
			MainCameraTrans.position = Vector2.op_Implicit(new Vector2(100f, 0f));
			zPlusMinReal1lvl.SetActive(false);
			ПрогнозPlusMin1lvl.SetActive(false);
			L1VLDEC.SetActive(false);
			Discript2lvl.SetActive(true);
			zPlusMinReal2lvl.SetActive(false);
			ПрогнозPlusMin2lvl.SetActive(false);
			L2VLDEC.SetActive(false);
			Status2lvl.SetActive(false);
			if (lvl1.ChanginLVL)
			{
				horizontalScrollView.AddPrefabInContentStatus("Внимание! \nВ блоках должно быть одинаковое количество точек больше 2.");
			}
			break;
		case 2:
			_index = 2;
			LvlDec3LVL.value = 2;
			MainCameraTrans.position = Vector2.op_Implicit(new Vector2(150f, 0f));
			break;
		case 3:
			_index = 3;
			LvlDec4LVL.value = 3;
			MainCameraTrans.position = Vector2.op_Implicit(new Vector2(200f, 0f));
			zPlusMinReal1lvl.SetActive(false);
			ПрогнозPlusMin1lvl.SetActive(false);
			L1VLDEC.SetActive(false);
			zPlusMinReal2lvl.SetActive(false);
			ПрогнозPlusMin2lvl.SetActive(false);
			L2VLDEC.SetActive(false);
			Status2lvl.SetActive(false);
			z4lvl.SetActive(true);
			Прогноз4lvl.SetActive(false);
			L4VLDEC.SetActive(false);
			break;
		}
		lvl1.ChanginLVL = false;
	}

	public bool CheckOpening()
	{
		if (horizontalScrollView._contentDbName.childCount == 0)
		{
			return false;
		}
		if (horizontalScrollView._contentlistColl.childCount < 2 || horizontalScrollView._contentlistRow.childCount < 2)
		{
			return false;
		}
		if (buttonInLoad.ErrorValueE.activeSelf || buttonInLoad.ErrorValueA.activeSelf || buttonInLoad.ErrorBlocks.activeSelf)
		{
			return false;
		}
		return true;
	}

	private bool CheckTrueCountPointsInBlocks()
	{
		for (int i = 0; i < buttonInLoad.CountBlocks; i++)
		{
			if (lvl2.countPointInBlock[i] < 2)
			{
				switch (i)
				{
				case 0:
					horizontalScrollView.AddPrefabInContentStatus("Ошибка! \nЧисло точек в блоке А меньше двух.");
					break;
				case 1:
					horizontalScrollView.AddPrefabInContentStatus("Ошибка! \nЧисло точек в блоке Б меньше двух.");
					break;
				case 2:
					horizontalScrollView.AddPrefabInContentStatus("Ошибка! \nЧисло точек в блоке В меньше двух.");
					break;
				case 3:
					horizontalScrollView.AddPrefabInContentStatus("Ошибка! \nЧисло точек в блоке Г меньше двух.");
					break;
				case 4:
					horizontalScrollView.AddPrefabInContentStatus("Ошибка! \nЧисло точек в блоке Д меньше двух.");
					break;
				default:
					horizontalScrollView.AddPrefabInContentStatus("Ошибка! \nЧисло точек в блоке N меньше двух.");
					break;
				}
				return false;
			}
		}
		for (int j = 1; j < buttonInLoad.CountBlocks; j++)
		{
			if (lvl2.countPointInBlock[j - 1] != lvl2.countPointInBlock[j])
			{
				horizontalScrollView.AddPrefabInContentStatus("Ошибка! \nКоличество точек в блоках не равное.");
				return false;
			}
		}
		return true;
	}

	public void zPlusMinesReal_Click()
	{
		if (_index == 0)
		{
			zPlusMinReal1lvl.SetActive(true);
			ПрогнозPlusMin1lvl.SetActive(false);
			L1VLDEC.SetActive(false);
		}
		else if (_index == 1 && CheckTrueCountPointsInBlocks())
		{
			Status2lvl.SetActive(true);
			zPlusMinReal2lvl.SetActive(true);
			ПрогнозPlusMin2lvl.SetActive(false);
			L2VLDEC.SetActive(false);
		}
		else if (_index == 3)
		{
			z4lvl.SetActive(true);
			Прогноз4lvl.SetActive(false);
			L4VLDEC.SetActive(false);
		}
	}

	public void ПрогнозPlusMinesReal_Click()
	{
		if (_index == 0)
		{
			zPlusMinReal1lvl.SetActive(false);
			ПрогнозPlusMin1lvl.SetActive(true);
			L1VLDEC.SetActive(false);
		}
		else if (_index == 1 && CheckTrueCountPointsInBlocks())
		{
			Status2lvl.SetActive(true);
			zPlusMinReal2lvl.SetActive(false);
			ПрогнозPlusMin2lvl.SetActive(true);
			L2VLDEC.SetActive(false);
		}
		else if (_index == 3)
		{
			z4lvl.SetActive(false);
			Прогноз4lvl.SetActive(true);
			L4VLDEC.SetActive(false);
		}
	}

	public void LvlDEC_Click()
	{
		if (_index == 0)
		{
			zPlusMinReal1lvl.SetActive(false);
			ПрогнозPlusMin1lvl.SetActive(false);
			L1VLDEC.SetActive(true);
			AValueText.text = buttonInLoad.A.ToString();
			EValueText.text = buttonInLoad.E.ToString();
		}
		else if (_index == 1 && CheckTrueCountPointsInBlocks())
		{
			Status2lvl.SetActive(true);
			zPlusMinReal2lvl.SetActive(false);
			ПрогнозPlusMin2lvl.SetActive(false);
			L2VLDEC.SetActive(true);
			AValueText2.text = buttonInLoad.A.ToString();
			EValueText2.text = buttonInLoad.E.ToString();
		}
		else if (_index == 3)
		{
			z4lvl.SetActive(false);
			Прогноз4lvl.SetActive(false);
			L4VLDEC.SetActive(true);
			AValueText4.text = buttonInLoad.A.ToString();
			EValueText4.text = buttonInLoad.E.ToString();
		}
	}

	public void Distribution_Click()
	{
		Discript2lvl.SetActive(true);
		Status2lvl.SetActive(false);
		zPlusMinReal2lvl.SetActive(false);
		ПрогнозPlusMin2lvl.SetActive(false);
		L2VLDEC.SetActive(false);
	}

	public void OpenRightWindow()
	{
		if (_index == 0)
		{
			if (zPlusMinReal1lvl.activeSelf)
			{
				zPlusMinReal1lvl.SetActive(false);
				ПрогнозPlusMin1lvl.SetActive(true);
				L1VLDEC.SetActive(false);
			}
			else if (ПрогнозPlusMin1lvl.activeSelf)
			{
				zPlusMinReal1lvl.SetActive(false);
				ПрогнозPlusMin1lvl.SetActive(false);
				L1VLDEC.SetActive(true);
			}
		}
		else if (_index == 1 && CheckTrueCountPointsInBlocks())
		{
			if (Discript2lvl.activeSelf && !zPlusMinReal2lvl.activeSelf && !ПрогнозPlusMin2lvl.activeSelf && !L2VLDEC.activeSelf)
			{
				zPlusMinReal2lvl.SetActive(true);
				ПрогнозPlusMin2lvl.SetActive(false);
				L2VLDEC.SetActive(false);
			}
			else if (zPlusMinReal2lvl.activeSelf)
			{
				zPlusMinReal2lvl.SetActive(false);
				ПрогнозPlusMin2lvl.SetActive(true);
				L2VLDEC.SetActive(false);
			}
			else if (ПрогнозPlusMin2lvl.activeSelf)
			{
				zPlusMinReal2lvl.SetActive(false);
				ПрогнозPlusMin2lvl.SetActive(false);
				L2VLDEC.SetActive(true);
			}
			Status2lvl.SetActive(true);
		}
		else if (_index == 3)
		{
			if (z4lvl.activeSelf)
			{
				z4lvl.SetActive(false);
				Прогноз4lvl.SetActive(true);
				L4VLDEC.SetActive(false);
			}
			else if (Прогноз4lvl.activeSelf)
			{
				z4lvl.SetActive(false);
				Прогноз4lvl.SetActive(false);
				L4VLDEC.SetActive(true);
			}
		}
	}

	public void OpenLeftWindow()
	{
		if (_index == 0)
		{
			if (ПрогнозPlusMin1lvl.activeSelf)
			{
				zPlusMinReal1lvl.SetActive(true);
				ПрогнозPlusMin1lvl.SetActive(false);
				L1VLDEC.SetActive(false);
			}
			else if (L1VLDEC.activeSelf)
			{
				zPlusMinReal1lvl.SetActive(false);
				ПрогнозPlusMin1lvl.SetActive(true);
				L1VLDEC.SetActive(false);
			}
		}
		else if (_index == 1 && CheckTrueCountPointsInBlocks())
		{
			if (zPlusMinReal2lvl.activeSelf)
			{
				Discript2lvl.SetActive(true);
				zPlusMinReal2lvl.SetActive(false);
				ПрогнозPlusMin2lvl.SetActive(false);
				L2VLDEC.SetActive(false);
			}
			else if (ПрогнозPlusMin2lvl.activeSelf)
			{
				zPlusMinReal2lvl.SetActive(true);
				ПрогнозPlusMin2lvl.SetActive(false);
				L2VLDEC.SetActive(false);
			}
			else if (L2VLDEC.activeSelf)
			{
				zPlusMinReal2lvl.SetActive(false);
				ПрогнозPlusMin2lvl.SetActive(true);
				L2VLDEC.SetActive(false);
			}
			Status2lvl.SetActive(false);
		}
		else if (_index == 3)
		{
			if (Прогноз4lvl.activeSelf)
			{
				z4lvl.SetActive(true);
				Прогноз4lvl.SetActive(false);
				L4VLDEC.SetActive(false);
			}
			else if (L4VLDEC.activeSelf)
			{
				z4lvl.SetActive(false);
				Прогноз4lvl.SetActive(true);
				L4VLDEC.SetActive(false);
			}
		}
	}

	public void OpenLEFTWindow()
	{
		if (_index == 0)
		{
			zPlusMinReal1lvl.SetActive(true);
			ПрогнозPlusMin1lvl.SetActive(false);
			L1VLDEC.SetActive(false);
		}
		else if (_index == 1)
		{
			Discript2lvl.SetActive(true);
			Status2lvl.SetActive(false);
			zPlusMinReal2lvl.SetActive(false);
			ПрогнозPlusMin2lvl.SetActive(false);
			L2VLDEC.SetActive(false);
		}
		else if (_index == 3)
		{
			z4lvl.SetActive(true);
			Прогноз4lvl.SetActive(false);
			L4VLDEC.SetActive(false);
		}
	}

	public void OpenRIGHTWindow()
	{
		if (_index == 0)
		{
			zPlusMinReal1lvl.SetActive(false);
			ПрогнозPlusMin1lvl.SetActive(false);
			L1VLDEC.SetActive(true);
		}
		else if (_index == 1 && CheckTrueCountPointsInBlocks())
		{
			Status2lvl.SetActive(true);
			zPlusMinReal2lvl.SetActive(false);
			ПрогнозPlusMin2lvl.SetActive(false);
			L2VLDEC.SetActive(true);
		}
		else if (_index == 3)
		{
			z4lvl.SetActive(false);
			Прогноз4lvl.SetActive(false);
			L4VLDEC.SetActive(true);
		}
	}
}
