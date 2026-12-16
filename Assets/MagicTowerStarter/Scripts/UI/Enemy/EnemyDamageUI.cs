using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class EnemyDamageUI : MonoBehaviour, IEnemyAttributeUI
{
    [SerializeField] private string uiName = "Damage";

    private EnemyMenu _ownerMenu;
    private TMP_Text _text;
    private AttributeUI _ui;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
        _ownerMenu = GetComponentInParent<EnemyMenu>();
        _ui = new AttributeUI(_text);
    }

    public void SetText(MotaEnemy enemy)
    {
        if (!_ownerMenu) return;
        
        _ui.SetAttributesUI(uiName, enemy.GetPredictedDamage(_ownerMenu.OwnerPlayer));
    }
}
