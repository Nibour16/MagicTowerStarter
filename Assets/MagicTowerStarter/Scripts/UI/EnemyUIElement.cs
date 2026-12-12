using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyUIElement : MonoBehaviour
{
    public void SetText(TMP_Text text, CharacterAttributes attributes, MotaAttributeType attributeType)
    {
        string attributeName = CharacterAttributes.AttributeTypeToName(attributeType);
        float attributeValue = attributes.Data.GetAttributeValue(attributeName, out bool found);

        if (!found)
        {
            Debug.LogError($"The attribute {attributeName} is not found", this);
            return;
        }

        text.SetText($"{attributeName}: {attributeValue}");
    }

    public void SetIcon(Image image, MotaEnemy enemy)
    {
        image.sprite = enemy.gameObject.GetComponentInChildren<SpriteRenderer>().sprite;
    }
}
