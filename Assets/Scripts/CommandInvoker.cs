using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class CommandInvoker : MonoBehaviour
{
    [Header("Commands Configuration")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private GameObject prefabToSpawn;
    
    [Header("Queue Settings")]
    [SerializeField] private int maxHistorySize = 10;

    private ICommand leftClickCommand;
    private ICommand rightClickCommand;
    
    private Queue<(ICommand command, Vector2 position)> delayedCommandsQueue = new Queue<(ICommand, Vector2)>();
    private Stack<ICommand> commandHistory = new Stack<ICommand>();
    private Stack<List<ICommand>> delayedCommandsHistory = new Stack<List<ICommand>>();

    void Start()
    {
        leftClickCommand = new MovePlayerCommand(playerTransform);
        rightClickCommand = new SpawnPrefabCommand(prefabToSpawn);
    }

    void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            ExecuteImmediateCommand(leftClickCommand, mousePosition);
        }

        if (Input.GetMouseButtonDown(1))
        {
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            AddToDelayedQueue(rightClickCommand, mousePosition);
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            ExecuteDelayedQueue();
        }

        if (Input.GetMouseButtonDown(2))
        {
            UndoLastCommand();
        }
    }

    private void ExecuteImmediateCommand(ICommand command, Vector2 position)
    {
        command.Invoke(position);
        AddToHistory(command);
    }

    private void AddToDelayedQueue(ICommand command, Vector2 position)
    {
        delayedCommandsQueue.Enqueue((command, position));
        Debug.Log($"Added command to delayed queue. Queue size: {delayedCommandsQueue.Count}");
    }

    private void ExecuteDelayedQueue()
    {
        if (delayedCommandsQueue.Count == 0)
        {
            Debug.Log("No commands in delayed queue");
            return;
        }

        List<ICommand> executedCommands = new List<ICommand>();

        while (delayedCommandsQueue.Count > 0)
        {
            var (command, position) = delayedCommandsQueue.Dequeue();
            command.Invoke(position);
            executedCommands.Add(command);
        }

        if (executedCommands.Count > 0)
        {
            delayedCommandsHistory.Push(executedCommands);
            Debug.Log($"Executed {executedCommands.Count} delayed commands");
        }
    }

    private void AddToHistory(ICommand command)
    {
        commandHistory.Push(command);

        if (commandHistory.Count > maxHistorySize)
        {
            var tempStack = new Stack<ICommand>();
            while (commandHistory.Count > maxHistorySize - 1)
            {
                tempStack.Push(commandHistory.Pop());
            }
            commandHistory.Clear();
            while (tempStack.Count > 0)
            {
                commandHistory.Push(tempStack.Pop());
            }
        }
    }

    private void UndoLastCommand()
    {
        if (delayedCommandsHistory.Count > 0)
        {
            var lastBatch = delayedCommandsHistory.Pop();
            foreach (var command in lastBatch.AsEnumerable().Reverse())
            {
                command.Undo();
            }
            Debug.Log($"Undo: Reverted batch of {lastBatch.Count} delayed commands");
            return;
        }

        if (commandHistory.Count > 0)
        {
            ICommand lastCommand = commandHistory.Pop();
            lastCommand.Undo();
            Debug.Log("Undo: Last command reverted");
        }
        else
        {
            Debug.Log("No commands to undo");
        }
    }

    public int GetDelayedQueueCount()
    {
        return delayedCommandsQueue.Count;
    }

    public int GetCommandHistoryCount()
    {
        return commandHistory.Count;
    }

    public int GetDelayedHistoryCount()
    {
        return delayedCommandsHistory.Count;
    }

    public void ClearAllQueues()
    {
        delayedCommandsQueue.Clear();
        commandHistory.Clear();
        delayedCommandsHistory.Clear();
        Debug.Log("All queues cleared");
    }
}