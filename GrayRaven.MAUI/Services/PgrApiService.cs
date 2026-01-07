using GrayRaven.MAUI.Models;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;

namespace GrayRaven.MAUI.Services
{
    public class PgrApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;
        private const string ApiUrl = "https://pgr-api.vercel.app/api/";
        private const string CharactersCacheKey = "Characters";

        public PgrApiService(IMemoryCache cache)
        {
            _httpClient = new HttpClient();
            _cache = cache;
        }

        public async Task<List<Character>> GetCharactersAsync(bool forceRefresh = false)
        {
            if (!forceRefresh && _cache.TryGetValue(CharactersCacheKey, out List<Character>? cachedCharacters))
            {
                return cachedCharacters ?? new List<Character>();
            }

            try
            {
                var response = await _httpClient.GetStringAsync(ApiUrl);
                var characterDict = JsonConvert.DeserializeObject<Dictionary<string, Character>>(response);
                var characters = new List<Character>(characterDict?.Values ?? new Dictionary<string, Character>().Values);

                var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromHours(24));

                _cache.Set(CharactersCacheKey, characters, cacheEntryOptions);

                return characters;
            }
            catch (Exception ex)
            {
                // Handle exceptions (e.g., network errors, deserialization errors)
                if (ex.Message != null)
                {
                    Console.WriteLine(ex.Message);
                }
                return new List<Character>();
            }
        }
    }
}
