using System.Net.Http.Headers;
using System.Reflection.Emit;
using System.Text;
using System.Text.Json;

namespace ContentStorageService.Service
{
    public static class HttpMethods
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        public static async Task<T?> GetApiConnectionData<T>(string endpoint, string baseUrlKey, string token = "") where T : class
        {
            try
            {
                HttpClient client = new HttpClient();

                if (!string.IsNullOrEmpty(token))
                    client.DefaultRequestHeaders.Add("authorization", token);

                client.BaseAddress = new Uri(baseUrlKey);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                HttpResponseMessage resp = await client.GetAsync(endpoint);

                return ChangeObjectType<T>(resp);
            }
            catch (Exception ex)
            {
                // Log the exception (you might want to inject ILogger here)
                Console.WriteLine($"Error in GetApiConnectionData: {ex.Message}");
                throw;
            }
        }

        public static async Task<T?> PostApiConnectionData<T>(string endpoint, object data, string baseUrlKey, string token = "", string appCode = "") where T : class
        {
            try
            {
                // Check if baseUrlKey is a valid URL
                if (!Uri.IsWellFormedUriString(baseUrlKey, UriKind.Absolute))
                {
                    Console.WriteLine($"WARNING: Invalid base URL: '{baseUrlKey}'. This should be a complete URL, not a configuration key.");
                    
                    // Try to get the URL from configuration if baseUrlKey is a key and not a URL
                    // In a real app, this should use IConfiguration from DI
                    baseUrlKey = GetConfigValue(baseUrlKey);
                    
                    Console.WriteLine($"Resolved base URL: {baseUrlKey}");
                }

                // Create a new HttpClient for this request
                using HttpClient client = new HttpClient();
                
                try 
                {
                    client.BaseAddress = new Uri(baseUrlKey);
                }
                catch (UriFormatException ufEx) 
                {
                    Console.WriteLine($"Error creating URI from base URL '{baseUrlKey}': {ufEx.Message}");
                    throw new ArgumentException($"Invalid base URL: {baseUrlKey}", nameof(baseUrlKey), ufEx);
                }
                
                // Add headers
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                if (!string.IsNullOrEmpty(token))
                    client.DefaultRequestHeaders.Add("authorization", token);
                    
                if (!string.IsNullOrEmpty(appCode))
                    client.DefaultRequestHeaders.Add("appCode", appCode);

                // Log request details
                Console.WriteLine($"Making API request to: {client.BaseAddress}{endpoint}");
                
                // Set a reasonable timeout
                client.Timeout = TimeSpan.FromSeconds(30);
                
                // Make the POST request
                HttpResponseMessage resp = await client.PostAsJsonAsync(endpoint, data);
                
                // Log response status
                Console.WriteLine($"API Response status: {resp.StatusCode}");
                
                return ChangeObjectType<T>(resp);
            }
            catch (TaskCanceledException tcEx)
            {
                Console.WriteLine($"Request timed out: {tcEx.Message}");
                throw new TimeoutException("The API request timed out. Please check the API endpoint and try again.", tcEx);
            }
            catch (HttpRequestException hrEx)
            {
                Console.WriteLine($"HTTP Request error: {hrEx.Message}");
                throw new InvalidOperationException($"Error connecting to API: {hrEx.Message}", hrEx);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in PostApiConnectionData: {ex.Message}");
                throw;
            }
        }

        private static string GetConfigValue(string key)
        {
            // This is a simplified version - in a real application, you should inject IConfiguration
            
            // Get the appsettings from configuration
            // For now, hard-code the values from appsettings.json
            return key switch
            {
                "FormEngineApiUrl" => "http://192.168.1.8:9291/mspl20fmeapidev/api/",
                "USMApiUrl" => "http://192.168.1.8:9291/mspl20usmapidev/api/",
                "WorflowServiceUrl" => "http://192.168.1.8:9291/mspl20workflowservicedev/api/",
                "InvApiUrl" => "http://192.168.1.8:9291/mspl20invapidev/api/",
                "UtilApiUrl" => "http://192.168.1.8:9291/mspl20utilapidev/api/",
                "MMICApiUrl" => "https://localhost:7079/api/",
                _ => key // If not found, return the key itself (it might already be a URL)
            };
        }

        public static T ChangeObjectType<T>(HttpResponseMessage resp)
        {
            object val = default(T);

            try
            {
                if (resp.IsSuccessStatusCode)
                {
                    // Use await to avoid blocking with Result
                    val = resp.Content.ReadFromJsonAsync<T>().GetAwaiter().GetResult();
                }
                else
                {
                    // Log the error response for debugging
                    string errorContent = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    Console.WriteLine($"API returned non-success status code: {resp.StatusCode}. Content: {errorContent}");
                    
                    // If T is a custom response type with error handling properties, create a default instance
                    var instance = Activator.CreateInstance<T>();
                    
                    // Try to set error properties if they exist using reflection
                    var errorMessageProp = typeof(T).GetProperty("ErrorMessage");
                    var returnCodeProp = typeof(T).GetProperty("ReturnCode");
                    
                    if (errorMessageProp != null)
                        errorMessageProp.SetValue(instance, $"API error: {resp.StatusCode} - {errorContent}");
                    
                    if (returnCodeProp != null)
                        returnCodeProp.SetValue(instance, "Error");
                    
                    return instance;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deserializing response: {ex.Message}");
                // Return default instance on error
                return Activator.CreateInstance<T>();
            }

            return (T)(val ?? Activator.CreateInstance<T>());
        }
    }
}
