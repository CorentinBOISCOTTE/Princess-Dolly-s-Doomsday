using TMPro;
using UnityEngine;

public class HUD : GamePanel
{
    #region Parameters
    private PlayerCharacter m_player;
    
    [SerializeField] private TMP_Text m_currentAmmuntionCounter;
    [SerializeField] private TMP_Text m_maxAmmuntionCounter;
    [SerializeField] private TMP_Text m_totalAmmuntionCounter;
    [SerializeField] private TMP_Text m_currentHealth;
    #endregion


    public void SetPlayer(PlayerCharacter player)
    {
        m_player = player;
    }
    
    
    #region Unity Callbacks
    private void Awake()
    {
        State = UIState.HUD; // Update UIState for the UIManager to detect changes
        
        if (!m_player)
            m_player = FindFirstObjectByType<PlayerCharacter>();
    }


    public override void Enable()
    {
        GameManager.Instance.State = Gamestate.Playing;

        gameObject.SetActive(true);
        UIManager.Instance.background.SetActive(false);
    }


    public override void Disable()
    {
        gameObject.SetActive(false);
    }

    
    private void LateUpdate()
    {
        if (!m_player) 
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