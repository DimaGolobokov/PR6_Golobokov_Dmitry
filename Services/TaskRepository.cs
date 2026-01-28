namespace WebAPI.Services;

public class TaskRepository
{
    public List<Task> Tasks { get; } = [];
    private int _idCounter = 1;

    public void Insert(string desc, string state)
    {
        var entry = new Task
        {
            TaskId = _idCounter++,
            Description = desc,
            CurrentStatus = state
        };
        Tasks.Add(entry);
    }

    public Task? GetById(int id) => Tasks.Find(t => t.TaskId == id);

    public bool ModifyStatus(int id, string state)
    {
        var found = GetById(id);
        if (found == null) return false;

        found.CurrentStatus = state;
        return true;
    }

    public bool Remove(int id)
    {
        var item = GetById(id);
        if (item == null) return false;

        return Tasks.Remove(item);
    }
}
