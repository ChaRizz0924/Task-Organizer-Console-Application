using System;

// Second part of partial class
// Contains methods to display formatted task data in the 'View Tasks' feature.  (polymorphism)
public partial class TaskItem
{
    // Polymorphism - overriding ToString()
    public override string ToString()
    {
        return $"[{Id}] {Title} - {(IsCompleted ? "Done" : "Pending")} (Deadline: {Deadline:MM/dd/yyyy})";
    }
}
