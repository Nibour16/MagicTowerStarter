using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TMP_Text))]
public class EnemyAttributeUI : MonoBehaviour, IEnemyAttributeUI
{
    [SerializeField] private MotaAttributeType attributeType;

    private TMP_Text _text;
    private AttributeUI _ui;
    
    private void Awake() 
    {
        _text = GetComponent<TMP_Text>();
        _ui = new AttributeUI(_text);
    }

    public void SetText(MotaEnemy enemy)
    {
        _ui.SetAttributesUI(enemy.Attributes, attributeType);
    }
}
