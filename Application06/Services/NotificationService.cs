using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application06.Models;

namespace Application06.Services
{
    public class NotificationService
    {
        private readonly NotificationConfig _config;

        // Constructor Dependency Injection pattern matching criteria
        public NotificationService(NotificationConfig config)
        {
            _config = config;
        }

        public async Task<List<string>> GetNotificationsAsync()
        {
            // Simulate a fast asynchronous backend data matrix load latency window
            await Task.Delay(50);

            int targetCount = _config.DefaultNumberOfNotifications;
            var list = new List<string>();

            for (int i = 1; i <= targetCount; i++)
            {
                list.Add($"[Alert Event #{i}] Log payload built at {DateTime.Now.ToString("HH:mm:ss")}. Render Layout Matrix Enforced: {_config.NotificationStyle}.");
            }

            return list;
        }
    }
}