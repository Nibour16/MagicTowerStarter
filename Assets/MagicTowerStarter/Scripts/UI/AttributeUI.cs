using System;
using TMPro;
using UnityEngine;

public class AttributeUI
{
    private readonly TMP_Text _text;
    private object _attributeValue;

    public AttributeUI(TMP_Text text) 
    {
        _text = text;
    }

    public void SetAttributesUI(CharacterAttributes attributes, MotaAttributeType type)
    {
        string attributeName = CharacterAttributes.AttributeTypeToName(type);

        if (!attributes || attributeName == null) return;

        if (type == MotaAttributeType.Name) 
        {
            SetAttributesUI(attributes.Name);
        }
        else 
        {
            float attribute = attributes.Data.GetAttributeValue(attributeName, out bool found);
            SetAttributesUI(attributeName, attribute, found);
        }
    }

    public void SetAttributesUI(string attributeName, float attributeValue)
        => SetAttributesUI(attributeName, attributeValue, true);

    private void SetAttributesUI(string attributeName, float attributeValue, bool found) 
    {
        if (_attributeValue != null && (float)_attributeValue == attributeValue) return;

        if (!found)
        {
            Debug.LogError($"The attribute {attributeName} is not found");
            return;
        }

        _attributeValue = attributeValue;
        _text.SetText($"{attributeName}: {(float)_attributeValue}");
    }

    private void SetAttributesUI(string attributeValue) 
    {
        if (_attributeValue != null && ((string)_attributeValue).Equals(attributeValue)) return;

        _attributeValue = attributeValue;
        _text.SetText((string)_attributeValue);
    }
}
