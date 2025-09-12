using FMOD;
using TMPro;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class HUD : GamePanel
{
    #region Parameters
    #endregion

    private PlayerCharacter m_player;
    
    [SerializeField] private TMP_Text m_currentAmmuntionCounter;
    [SerializeField] private TMP_Text m_maxAmmuntionCounter;
    [SerializeField] private TMP_Text m_totalAmmuntionCounter;
    [SerializeField] private TMP_Text m_currentHealth;
    #region Unity Callbacks
    private void Awake()
    {
        State = UIState.HUD; // Update UIState for the UIManager to detect changes
    }

    public override void Enable()
    {
        GameManager.Instance.State = Gamestate.Playing;

        gameObject.SetActive(true);
        UIManager.Instance.background.SetActive(false);

        if (m_player == null)
        {
            m_player = FindObjectOfType<PlayerCharacter>();
            if (m_player == null)
               Debug.Log("No player character found");
        }
    }
    
    

    public override void Disable()
    {
        gameObject.SetActive(false);
    }

    public override void Update()
    {
        if (m_player == null) 
            return;
        
        m_currentHealth.text = m_player.CurrentHealth.ToString();
        if (!m_player.GetEquippedWeapon)
        {
            m_currentAmmuntionCounter.text = "0";
            m_maxAmmuntionCounter.text = "0";
            m_totalAmmuntionCounter.text = "0";
            return;
        }
        m_currentAmmuntionCounter.text = m_player.GetEquippedWeapon.CurrentAmmoCountInMagazine.ToString();
        m_maxAmmuntionCounter.text = m_player.GetEquippedWeapon.CurrentMagazineSize.ToString();
        m_totalAmmuntionCounter.text = m_player.GetEquippedWeapon.CurrentTotalAmmoCount.ToString();
    }
    
    #endregion
}