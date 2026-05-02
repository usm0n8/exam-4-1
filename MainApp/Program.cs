// using System.Runtime.InteropServices;
// using Domain;
// using Infrastructure;
// using Domain;
// using Infrastructure;

// 2
// Customer customer1 = new Customer
// {
//     FullName = "Usmon Gaziev"
// };

// Customer customer2 = new Customer
// {
//     FullName = "Yahyo Murodov"
// };

// Customer customer3 = new Customer
// {
//     FullName = "Mansur Gaziev"
// };

// Customer customer4 = new Customer
// {
//     FullName = "Ardasher Akmalzoda"
// };

// Customer customer5 = new Customer
// {
//     FullName = "Furqon Khayriddinzoda"
// };

// CustomerService customerService = new();

// customerService.AddCustomer(customer2);
// customerService.AddCustomer(customer3);
// customerService.AddCustomer(customer4);
// customerService.AddCustomer(customer5);


// // 3
// OrderService orderService = new();
// var a = orderService.GetOrdersWithCustom();
// foreach (var item in await a)
// {
//     System.Console.WriteLine(item);
// }

// 4
// var a = await orderService.GetAllAmount();
// System.Console.WriteLine(a);

// 5
// var a = orderService.GetCountOfOrders();
// foreach (var item in await a)
// {
//     System.Console.WriteLine(item);
// }

// 6
// var a = orderService.GetTopThreeCustom();
// foreach (var item in await a)
// {
//     System.Console.WriteLine(item);
// }