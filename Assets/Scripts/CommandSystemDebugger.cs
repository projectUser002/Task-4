using UnityEngine;

public class CommandSystemDebugger : MonoBehaviour
{
    [SerializeField] private CommandInvoker commandInvoker;
    [SerializeField] private bool showDebugInfo = true;

    void OnGUI()
    {
        if (!showDebugInfo || commandInvoker == null) return;

        GUILayout.BeginArea(new Rect(10, 10, 300, 200));
        GUILayout.BeginVertical("box");

        GUILayout.Label($"Очередь: {commandInvoker.GetDelayedQueueCount()}");
        GUILayout.Label($"История команд: {commandInvoker.GetCommandHistoryCount()}");
        GUILayout.Label($"Назад: {commandInvoker.GetDelayedHistoryCount()}");

        GUILayout.Space(10);
        GUILayout.Label("LMB: Вперед");
        GUILayout.Label("RMB: Добавить в очередь");
        GUILayout.Label("Enter: Выполнить очередь");
        GUILayout.Label("MMB: Назад");

        GUILayout.EndVertical();
        GUILayout.EndArea();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Return))
        {
            Debug.Log($"Очередь: {commandInvoker.GetDelayedQueueCount()}, " +
                     $"История команд: {commandInvoker.GetCommandHistoryCount()}, " +
                     $"Назад: {commandInvoker.GetDelayedHistoryCount()}");
        }
    }
}