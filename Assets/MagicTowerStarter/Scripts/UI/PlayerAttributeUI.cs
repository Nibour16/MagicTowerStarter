using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class PlayerAttributeUI : MonoBehaviour
{
    [SerializeField] private MotaAttributeType attributeType;

    private CharacterAttributes _playerAttributes;
    private TMP_Text _text;
    private AttributeUI _ui;

    private void Awake() 
    {
        _text = GetComponent<TMP_Text>();
        _playerAttributes = FindAnyObjectByType<MotaPlayer>().Attributes;
        
        if (!_playerAttributes)
        {
            Debug.LogError("The player's attributes SO is not defined");
            return;
        }

        _ui = new AttributeUI(_text);
    }

    private void Update()
    {
        _ui.SetAttributesUI(_playerAttributes, attributeType);
    }
}
