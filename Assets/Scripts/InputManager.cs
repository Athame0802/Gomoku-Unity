using System;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance = default;

    public event Action<Vector2> OnLMBClicked;
    public Vector2 MouseLocation { get; private set; }

    private Camera mainCamera = default;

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

        mainCamera = Camera.main;
    }

    private void Update()
    {
        MouseLocation = GetMouseLocation();

        if (!Input.GetMouseButtonDown(0)) return;
        OnLMBClicked?.Invoke(MouseLocation);
    }

    public Vector2 GetMouseLocation()
    {
        Vector2 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);

        return mousePosition;
    }
}
