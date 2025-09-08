using Global;

public class MainPanel : UIPanel
{
    /*[SerializeField] private UnityEngine.UI.Button CreatePlanetButton;
    [SerializeField] private TextMeshProUGUI EnableSunText;
    [SerializeField] private TMP_InputField xPosInput;*/

    public void Awake()
    {
        State = UIState.MainMenu;
    }


    public override void Enable()
    {
        /*physicManager = FindObjectOfType<PhysicManager>();
        if (!physicManager)
        {
            Debug.LogError("Can't find physic manager in Main panel");
        }*/

        /*CreatePlanetButton.onClick.AddListener(CreatePlanet);
        EnableSunButton.onClick.AddListener(EnableSun);*/
    }


    public override void Disable()
    {
        /*CreatePlanetButton.onClick.RemoveListener(CreatePlanet);
        EnableSunButton.onClick.RemoveListener(EnableSun);*/
    }
}