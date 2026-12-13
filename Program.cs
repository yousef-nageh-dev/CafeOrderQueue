

Console.ForegroundColor =ConsoleColor.DarkBlue;

var cafe = new CafeQueueManager();
cafe.AddOrder("Youssef", "Espresso");
cafe.AddOrder("Ahmed", "Latte");
cafe.AddOrder("Sara", "Tea");
cafe.ShowWaitingOrders();

Console.WriteLine();

cafe.ServeNextOrder();
cafe.AddOrder("Mona", "Mocha");
cafe.ShowWaitingOrders();

Console.WriteLine();

cafe.ServeNextOrder();
cafe.ServeNextOrder();
cafe.ServeNextOrder();
cafe.ServeNextOrder();

Console.WriteLine();

cafe.AddOrder("", "Juice");
cafe.AddOrder("Omar", " ");
Console.ReadKey();
