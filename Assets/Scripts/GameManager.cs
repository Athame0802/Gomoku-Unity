using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance = default;
    [SerializeField] private GameObject gomokuPrefab = default;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Instantiate(gomokuPrefab, Vector2.zero, new Quaternion(0f, 0f, 0f, 0f));
    }
}
