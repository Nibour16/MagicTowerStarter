using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityGameStarter.Gameplay;
using UnityGameStarter.Math.TransformStatics;
using UnityGameStarter.SceneManagement;
using UnityGameStarter.SingletonPattern;

[Serializable]
public class MotaFloor 
{
    public string ownerTower;
    public Vector3Int floorId;
    public string displayTowerName;
    public string displayFloorNumber;

    public MotaFloor(string ownerTower, Vector3Int floorId) 
    {
        this.ownerTower = ownerTower;
        this.floorId = floorId;

        displayTowerName = ownerTower;
        displayFloorNumber = floorId.y.ToString();
    }
}

[RuntimeSingleton(100)]
public class MagicTowerManager : Singleton<MagicTowerManager>
{
    private readonly HashSet<MotaFloor> _passedFloors = new();

    private bool _initialized = false;
    private string _lastTowerName;
    private string _currentTowerName;

    private Vector3Int _lastFloorId;
    private Vector3Int _currentFloorId;
    private bool _canRecordLastFloor = true;
    private bool _wasGoUpdateStair = false;
    public bool WasGoUpdateStair => _wasGoUpdateStair;

    public string CurrentFloorName(Vector3Int floorId) 
        => $"{_currentTowerName}-{floorId.x}_{floorId.y}_{floorId.z}";

    protected override void Awake()
    {
        base.Awake();

        SceneFacade.Instance.BindSceneLoaded(Initialize);
    }

    private void Initialize(Scene scene, LoadSceneMode mode) 
    {
        if (_initialized) return;
        
        var currentScene = scene.name.Split("-");

        if (currentScene.Length != 2) return;

        _currentTowerName = currentScene[0];

        var vector = currentScene[1].Split('_', StringSplitOptions.RemoveEmptyEntries);

        if (vector.Length != 3) return;

        _currentFloorId = new Vector3Int(int.Parse(vector[0]), int.Parse(vector[1]), int.Parse(vector[2]));
        _passedFloors.Add(new MotaFloor(_currentTowerName, _currentFloorId));
        _initialized = true;
    }

    public void OpenFloor(Vector3Int floorId) 
    {
        RecordLastFloor();

        _wasGoUpdateStair = _currentFloorId.y < floorId.y;
        _currentFloorId = floorId;

        string floorName = CurrentFloorName(_currentFloorId);
        
        if (SceneFacade.Instance.IsSceneNameValid(floorName))
        {
            GameManager.Instance.NextLevel(floorName);
            _passedFloors.Add(new MotaFloor(_currentTowerName, _currentFloorId));
        }
        else 
        {
            Debug.LogWarning($"Invalid floor: {floorName}");
            
            _currentTowerName = _lastTowerName;
            _currentFloorId = _lastFloorId;
        }
        
        _canRecordLastFloor = true;
    }

    public void OpenFloor(int floorNumber) 
    {
        RecordLastFloor();

        Vector3 floorId = _currentFloorId;
        VectorLibrary.SetVector3Param(ref floorId, VectorParam.Y, floorNumber);
        OpenFloor(floorId.ToVector3Int());
    }

    public void OpenFloor(string newTower, Vector3Int floorId)
    {
        RecordLastFloor();

        _currentTowerName = newTower;
        OpenFloor(floorId);
    }

    public void OpenFloor(string newTower, int floorNumber) 
    {
        RecordLastFloor();

        _currentTowerName = newTower;
        OpenFloor(floorNumber);
    }

    public void NextFloor()
    {
        RecordLastFloor();

        Vector3 floorId = _currentFloorId;
        VectorLibrary.AddVector3Param(ref floorId, VectorParam.Y, 1);
        OpenFloor(floorId.ToVector3Int());
    }

    public void LastFloor()
    {
        RecordLastFloor();

        Vector3 floorId = _currentFloorId;
        VectorLibrary.AddVector3Param(ref floorId, VectorParam.Y, -1);
        OpenFloor(floorId.ToVector3Int());
    }

    private void RecordLastFloor() 
    {
        if (!_canRecordLastFloor) return;

        _lastTowerName = _currentTowerName;
        _lastFloorId = _currentFloorId;
        _canRecordLastFloor = false;
    }
}