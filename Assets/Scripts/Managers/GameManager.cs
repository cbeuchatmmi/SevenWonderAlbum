using UnityEngine;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [field: SerializeField] public GameState gameState { get; private set; }
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != null)
        {
            Destroy(Instance);
        }
    }
    
    public void SetGameState(GameState state)
    {
        gameState = state;
    }
}