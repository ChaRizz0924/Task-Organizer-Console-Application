using System.Collections.Generic;

// Interface defines abstract behavior (abstraction)
public interface ITaskOperations<T>
{
    void AddTask(T item);
    void RemoveTask(int id);
    T GetTask(int id);
    List<T> GetAllTasks(); //List (GEnerics & Collections)
}
