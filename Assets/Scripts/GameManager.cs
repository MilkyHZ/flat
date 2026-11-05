using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField]
    private ItemSpawner _itemSpawner;

    private void ClearAllObstacles()
    {
        Item[] obstacles = FindObjectsByType<Item>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        foreach (Item obs in obstacles)
        {
            if (obs.gameObject.activeSelf)
            {
                obs.Release(obs);
            }
        }
    }

    public void ResetGame()
    {
        ClearAllObstacles();

        if (_itemSpawner != null)
        {
            _itemSpawner.ResetSpeed();
        }

        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            player.Respawn();
        }
    }
}