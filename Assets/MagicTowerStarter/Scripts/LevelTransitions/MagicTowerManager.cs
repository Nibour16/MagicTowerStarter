using System.Collections.Generic;
using UnityEngine;
using UnityGameStarter.Gameplay;
using UnityGameStarter.Math.TransformStatics;
using UnityGameStarter.SceneManagement;
using UnityGameStarter.SingletonPattern;

[System.Serializable]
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

[RuntimeSingleton]
public class MagicTowerManager : Singleton<MagicTowerManager>
{
    private readonly HashSet<MotaFloor> _passedFloors = new();
    
    private string _currentTowerName = "Mota";
    private Vector3Int _currentFloorId;

    public string CurrentFloorName(Vector3Int floorId) 
        => $"{_currentTowerName}_{floorId.x}_{floorId.y}_{floorId.z}";

    public void OpenFloor(Vector3Int floorId) 
    {
        _currentFloorId = floorId;

        var scene = SceneFacade.Instance.GetSceneByName(CurrentFloorName(_currentFloorId));
        GameManager.Instance.NextLevel(scene);
        _passedFloors.Add(new MotaFloor(_currentTowerName, _currentFloorId));
    }

    public void OpenFloor(int floorNumber) 
    {
        Vector3 floorId = _currentFloorId;
        VectorLibrary.SetVector3Param(ref floorId, VectorParam.Y, floorNumber);
        OpenFloor(floorId.ToVector3Int());
    }

    public void OpenFloor(string newTower, Vector3Int floorId)
    {
        _currentTowerName = newTower;
        OpenFloor(floorId);
    }

    public void OpenFloor(string newTower, int floorNumber) 
    {
        _currentTowerName = newTower;
        OpenFloor(floorNumber);
    }
}