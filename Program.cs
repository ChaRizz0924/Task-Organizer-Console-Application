using System;
using TaskOrganizerApp;

// Main entry point of the program
//Instantiates TaskManager and starts the menu loop
class Program
{
    static void Main()
    {
        TaskManager manager = new TaskManager();
        manager.Run(); // Starts the application menu loop
    }
}
