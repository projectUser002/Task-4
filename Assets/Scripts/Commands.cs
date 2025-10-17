using UnityEngine;

public interface ICommand
{
    void Invoke(Vector2 position);
    void Undo();
}

[System.Serializable]
public class SpawnPrefabCommand : ICommand
{
    [SerializeField] private GameObject prefabToSpawn;
    private GameObject spawnedObject;
    private Vector2 spawnPosition;

    public SpawnPrefabCommand(GameObject prefab)
    {
        prefabToSpawn = prefab;
    }

    public void Invoke(Vector2 position)
    {
        spawnPosition = position;
        if (prefabToSpawn != null)
        {
            spawnedObject = Object.Instantiate(prefabToSpawn, position, Quaternion.identity);
            Debug.Log($"Spawned {prefabToSpawn.name} at {position}");
        }
    }

    public void Undo()
    {
        if (spawnedObject != null)
        {
            Object.Destroy(spawnedObject);
            Debug.Log($"Undo: Destroyed {prefabToSpawn.name}");
        }
    }
}

[System.Serializable]
public class MovePlayerCommand : ICommand
{
    private Transform playerTransform;
    private Vector2 previousPosition;
    private Vector2 targetPosition;

    public MovePlayerCommand(Transform player)
    {
        playerTransform = player;
        if (playerTransform != null)
        {
            previousPosition = playerTransform.position;
        }
    }

    public void Invoke(Vector2 position)
    {
        if (playerTransform != null)
        {
            previousPosition = playerTransform.position;
            targetPosition = position;
            playerTransform.position = position;
            Debug.Log($"Moved player to {position}");
        }
    }

    public void Undo()
    {
        if (playerTransform != null)
        {
            playerTransform.position = previousPosition;
            Debug.Log($"Undo: Moved player back to {previousPosition}");
        }
    }
}