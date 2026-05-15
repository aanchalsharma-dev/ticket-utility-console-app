Console.WriteLine("======================");
        Console.WriteLine("   Ticket Utility");
        Console.WriteLine("======================");

        Console.WriteLine("\nAgent Data Report");
        Console.WriteLine("======================");

        string[] agentNames = { "John", "Bob", "Smith", "Zoe", "Amanda" };
        int[] tickets = { 5, 8, 3, 10, 6 };
        decimal[] sla = { 98.96m, 96.50m, 99.10m, 94.25m, 97.80m };

        Console.WriteLine("\n----------------------");

        for (int i = 0; i < agentNames.Length; i++)
        {
            Console.WriteLine("Agent Name: " + agentNames[i]);
            Console.WriteLine("Tickets Resolved: " + tickets[i]);
            Console.WriteLine("Current SLA: " + sla[i] + "%");
            Console.WriteLine("----------------------");
        }