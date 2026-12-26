using System;
using System.Collections.Generic;
using System.IO;

namespace OrderManagement
{
    public class OrderHistory
    {
        private const string HistoryFilePath = "order-history.txt";
        private readonly List<string> _entries = new();

        public void Record(OrderRequest order, OrderSummary summary)
        {
            _entries.Add($"{summary.OrderId} - {order.CustomerName} - {summary.FinalAmount}");
            AppendToFile(order, summary);
        }

        public void Show()
        {
            Console.WriteLine("ORDER HISTORY");
            foreach (var entry in _entries)
            {
                Console.WriteLine(entry);
            }
        }

        private static void AppendToFile(OrderRequest order, OrderSummary summary)
        {
            var line = $"{summary.OrderId},{order.CustomerName},{order.Email},{summary.FinalAmount}";
            File.AppendAllText(HistoryFilePath, line + Environment.NewLine);
        }
    }
}
