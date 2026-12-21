using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ButtonInLoad : MonoBehaviour
{
	public InputField inputFieldE;

	public InputField inputFieldA;

	public InputField inputFieldCountBlocks;

	public float A;

	public float E;

	public int CountBlocks;

	public int CountDetectors;

	public GameObject ErrorValueA;

	public GameObject ErrorValueE;

	public GameObject ErrorBlocks;

	public GameObject ErrorImage;

	public GameObject ErrorConnBd;

	private Connections connections;

	private HorizontalScrollView horizontalScrollView;

	private Lvl1 lvl1;

	private Lvl2 lvl2;

	private void Start()
	{
		connections = ((Component)this).GetComponent<Connections>();
		horizontalScrollView = ((Component)this).GetComponent<HorizontalScrollView>();
		lvl1 = ((Component)this).GetComponent<Lvl1>();
		lvl2 = ((Component)this).GetComponent<Lvl2>();
		((UnityEvent<string>)(object)inputFieldE.onEndEdit).AddListener((UnityAction<string>)OnEndEditE);
		((UnityEvent<string>)(object)inputFieldA.onEndEdit).AddListener((UnityAction<string>)OnEndEditA);
		((UnityEvent<string>)(object)inputFieldCountBlocks.onEndEdit).AddListener((UnityAction<string>)OnEndEditCountBlocks);
	}

	public void Connection_Click()
	{
		connections.OpenDBFile();
	}

	public void Dowload_Click()
	{
		connections.DowloadImage();
	}

	private void OnEndEditE(string EValue)
	{
		if (!float.TryParse(EValue, out E))
		{
			horizontalScrollView.AddPrefabInContentStatus("Введено неккоректное значение E.");
			ErrorValueE.SetActive(true);
		}
		else
		{
			float.TryParse(EValue, out E);
			ErrorValueE.SetActive(false);
		}
		lvl1.ChanginLVL = true;
	}

	private void OnEndEditA(string AValue)
	{
		if (!float.TryParse(AValue, out A) || A > 1f || A < 0f)
		{
			horizontalScrollView.AddPrefabInContentStatus("Введено неккоректное значение А.");
			ErrorValueA.SetActive(true);
		}
		else
		{
			float.TryParse(AValue, out A);
			ErrorValueA.SetActive(false);
		}
		lvl1.ChanginLVL = true;
	}

	private void OnEndEditCountBlocks(string _countBlocks)
	{
		lvl1.ChanginLVL = true;
		if (!int.TryParse(_countBlocks, out CountBlocks) || int.Parse(_countBlocks) < 1)
		{
			horizontalScrollView.AddPrefabInContentStatus("Введено неккоректное значение количества блоков.");
			ErrorBlocks.SetActive(true);
			return;
		}
		if (!int.TryParse(_countBlocks, out CountBlocks) || int.Parse(_countBlocks) > 6)
		{
			horizontalScrollView.AddPrefabInContentStatus("Ошибка ограничения количества блоков до 6 включительно.");
			ErrorBlocks.SetActive(true);
			return;
		}
		int.TryParse(_countBlocks, out CountBlocks);
		ErrorBlocks.SetActive(false);
		lvl2.FullPanelBlock();
		lvl2.FullBlocksDropDowns();
		lvl2.AllPointsInSpisok();
	}
}
