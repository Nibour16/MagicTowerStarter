using System;
using System.Collections.Generic;
using UnityEngine;
using UnityGameStarter.DataStructure;

public enum MotaAttributeType
{
    HP, ATK, DEF, GOLD, Name
}

[CreateAssetMenu(
    fileName = "New Character", menuName = "Mota Game Starter SO/Character Attributes")]
public class CharacterAttributes : ScriptableObject
{
    #region Keep track of all base attributes
    [SerializeField] private string characterName;
    [SerializeField, Min(1)] private int hp = 100;
    [SerializeField, Min(0)] private int atk = 10;
    [SerializeField, Min(0)] private int def = 10;
    [SerializeField, Min(0)] private int gold = 0;
    #endregion

    #region Keep track of attribute tags
    public const string nameTag = "Name";
    public const string hpTag = "Health";
    public const string atkTag = "Attack";
    public const string defTag = "Defense";
    public const string goldTag = "Gold";
    #endregion

    #region Properties of all attributes
    public string Name => characterName ?? name;
    public int HP
    {
        get => (int)Data.GetAttributeValue(hpTag);
        set => Data.SetAttributeValue(hpTag, value);
    }
    public int ATK 
    {
        get => (int)Data.GetAttributeValue(atkTag);
        set => Data.SetAttributeValue(atkTag, value);
    }
    public int DEF
    {
        get => (int)Data.GetAttributeValue(defTag);
        set => Data.SetAttributeValue(defTag, value);
    }
    public int GOLD
    {
        get => (int)Data.GetAttributeValue(goldTag);
        set => Data.SetAttributeValue(goldTag, value);
    }
    #endregion

    #region Data Reference & Initialization
    private CharacterAttributeData _data;

    /// <summary>
    /// Class reference purpose only, for attribute get or set, use the following properties instead
    /// </summary>
    public CharacterAttributeData Data
    {
        get
        {
            if (_data == null)
                InitializeData();

            return _data;
        }

        private set => _data = value;
    }

    protected virtual Dictionary<string, float> ExtraData { private get; set; }

    public static string AttributeTypeToName(MotaAttributeType type)
        => type switch
        {
            MotaAttributeType.HP => hpTag,
            MotaAttributeType.ATK => atkTag,
            MotaAttributeType.DEF => defTag,
            MotaAttributeType.GOLD => goldTag,
            MotaAttributeType.Name => nameTag,
            _ => throw new NotImplementedException($"The type {type} does not have any name definition")
        };

    private void InitializeData() 
    {
        var data = new Dictionary<string, float>()
        {
            {hpTag, hp },
            {atkTag, atk },
            {defTag, def },
            {goldTag, gold }
        };

        if (ExtraData != null && ExtraData.Count > 0)
            data.AddRangeSafe(ExtraData);

        Data = new CharacterAttributeData(name, data);
    }
    #endregion
}
