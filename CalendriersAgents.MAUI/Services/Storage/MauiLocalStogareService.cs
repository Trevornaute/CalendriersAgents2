using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace CalendriersAgents.MAUI.Services.Storage
{
    public class MauiLocalStorageService : ILocalStorageService
    {
        public Task SetItemAsync<T>(string key, T value)
        {
            var json = JsonSerializer.Serialize(value);
            Preferences.Set(key, json);
            return Task.CompletedTask;
        }

        public Task<T?> GetItemAsync<T>(string key)
        {
            if (!Preferences.ContainsKey(key))
                return Task.FromResult<T?>(default);

            var json = Preferences.Get(key, string.Empty);

            try
            {
                var result = JsonSerializer.Deserialize<T>(json);
                return Task.FromResult(result);
            }
            catch
            {
                return Task.FromResult<T?>(default);
            }
        }

        public Task RemoveItemAsync(string key)
        {
            Preferences.Remove(key);
            return Task.CompletedTask;
        }
    }
}
