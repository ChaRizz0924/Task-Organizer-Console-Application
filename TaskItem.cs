using System;

// The first part of partial class (split into 2 files)
public partial class TaskItem
{
    // Auto-implemented properties demonstrate encapsulation
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime Deadline { get; set; }
    public bool IsCompleted { get; set; }

   
    public TaskItem(int id, string title, string desc, DateTime deadline)
    {
        Id = id;
        Title = title;
        Description = desc;
        Deadline = deadline;
        IsCompleted = false;
    }
}
