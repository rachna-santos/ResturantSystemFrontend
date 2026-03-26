using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using ResturantSystemFrontend.Model;
using ResturantSystemFrontend.Models;
using System.Text;
using System.Text.Json;
using static NuGet.Packaging.PackagingConstants;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace ResturantSystemFrontend.Repository
{
    public class Resturant : IResturant
    {
       private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        public Resturant(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }
        public async Task<bool> User(RegisterModel model)
        {
            var BaseUrl = _configuration["ApiSettings:BaseUrl"];

            var json = System.Text.Json.JsonSerializer.Serialize(model);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
                BaseUrl + "/api/Accounts/CreateUser",
                content);
            return response.IsSuccessStatusCode;
        }

        public async Task<LoginResponseDto> Login(Login model)
        {
            var BaseUrl = _configuration["ApiSettings:BaseUrl"];
            var json = JsonSerializer.Serialize(model);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(BaseUrl + "/api/Accounts/login", content);

            if (!response.IsSuccessStatusCode)
                return null;

            var responseContent = await response.Content.ReadAsStringAsync();

            // ✅ Deserialize JSON response into DTO
            var loginResult = JsonSerializer.Deserialize<LoginResponseDto>(
                responseContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return loginResult;
        }
        [HttpPost]
        public async Task<bool> CreateMenu(MenuItems model)
        {
            var BaseUrl = _configuration["ApiSetting:baseUrl"];

            var json = JsonSerializer.Serialize(model);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
                BaseUrl + "/api/ResturantSystem/menu",
                content);
            return response.IsSuccessStatusCode;
        }
     
        [HttpGet]
        public async Task<List<MenuItems>> MenuList()
        {
            var baseUrl = _configuration["ApiSetting:baseUrl"];
            var response = await _httpClient.GetAsync($"{baseUrl}/api/ResturantSystem/menu");

            if (!response.IsSuccessStatusCode)
            {
                return new List<MenuItems>();
            }

            var result = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true   // Important for JSON casing
            };

            var events = JsonSerializer.Deserialize<List<MenuItems>>(result, options);

            return events ?? new List<MenuItems>();
        }

        [HttpGet]
        public async Task<MenuItems> GetMenu(int id)
        {
            var baseUrl = _configuration["ApiSetting:baseUrl"];
            var url = $"{baseUrl.TrimEnd('/')}/api/ResturantSystem/mune/{id}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"API call failed: {response.StatusCode}");
                return null;
            }

            var result = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"API Response: {result}");

            if (string.IsNullOrWhiteSpace(result))
            {
                Console.WriteLine("Empty response from API");
                return null;
            }

            try
            {
                var ev = JsonSerializer.Deserialize<MenuItems>(result, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return ev;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Deserialize error: {ex.Message}");
                return null;
            }
        }

        [HttpPut]
        public async Task<bool> UpdateMenu(MenuItemsTDO model)
        {
            var BaseUrl = _configuration["ApiSetting:baseUrl"];

            var json = JsonSerializer.Serialize(model);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync(
                BaseUrl + "/api/ResturantSystem/menu",
                content);
            return response.IsSuccessStatusCode;
        }
        [HttpDelete]
        public async Task<bool> Deletemenu(int id)
        {
            var baseUrl = _configuration["ApiSetting:baseUrl"];
            var response = await _httpClient.DeleteAsync(
                $"{baseUrl}/api/ResturantSystem/menu/{id}");
            return response.IsSuccessStatusCode;
        }

        [HttpPost]
        public async Task<bool> Createtable(AddTables model)
        {
            var BaseUrl = _configuration["ApiSetting:baseUrl"];

            var json = JsonSerializer.Serialize(model);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
                BaseUrl + "/api/ResturantSystem/table",
                content);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<AddTables>> List()
        {
            var baseUrl = _configuration["ApiSetting:baseUrl"];
            var response = await _httpClient.GetAsync($"{baseUrl}/api/ResturantSystem/table");

            if (!response.IsSuccessStatusCode)
            {
                return new List<AddTables>();
            }

            var result = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true   // Important for JSON casing
            };

            var events = JsonSerializer.Deserialize<List<AddTables>>(result, options);

            return events ?? new List<AddTables>();
        }
        [HttpPut]
        public async Task<bool> EditTable(tableTDO model)
        {
            var BaseUrl = _configuration["ApiSetting:baseUrl"];

            var json = JsonSerializer.Serialize(model);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync(
                BaseUrl + "/api/ResturantSystem/table",
                content);
            return response.IsSuccessStatusCode;
        }

        [HttpGet]
        public async Task<AddTables> Edittableid(int id)
        {
            var baseUrl = _configuration["ApiSetting:baseUrl"];
            var url = $"{baseUrl.TrimEnd('/')}/api/ResturantSystem/table/{id}";

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"API call failed: {response.StatusCode}");
                return null;
            }

            var result = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"API Response: {result}");

            if (string.IsNullOrWhiteSpace(result))
            {
                Console.WriteLine("Empty response from API");
                return null;
            }

            try
            {
                var ev = JsonSerializer.Deserialize<AddTables>(result, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                return ev;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Deserialize error: {ex.Message}");
                return null;
            }
        }

        [HttpDelete]
        public async Task<bool> Deletetable(int id)
        {
            var baseUrl = _configuration["ApiSetting:baseUrl"];
            var response = await _httpClient.DeleteAsync(
                $"{baseUrl}/api/ResturantSystem/table/{id}");
            return response.IsSuccessStatusCode;
        }
        [HttpGet]
        public async Task<List<AddTables>> CheckAvailability()
        {
            var baseUrl = _configuration["ApiSetting:baseUrl"];
            var response = await _httpClient.GetAsync($"{baseUrl}/api/ResturantSystem/cehckAvailability");

            if (!response.IsSuccessStatusCode)
            {
                return new List<AddTables>();
            }

            var result = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true   // Important for JSON casing
            };

            var events = JsonSerializer.Deserialize<List<AddTables>>(result, options);

            return events ?? new List<AddTables>();
        }

        [HttpPost]
        public async Task<bool> Addorder(Order order)
        {
            var BaseUrl = _configuration["ApiSetting:baseUrl"];

            var json = JsonSerializer.Serialize(order);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
                BaseUrl + "/api/ResturantSystem/order",
                content);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<Order>> Orderview()
        {
            var baseUrl = _configuration["ApiSetting:baseUrl"];
            var response = await _httpClient.GetAsync($"{baseUrl}/api/ResturantSystem/order");

            if (!response.IsSuccessStatusCode)
            {
                return new List<Order>();
            }

            var result = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true   // Important for JSON casing
            };

            var events = JsonSerializer.Deserialize<List<Order>>(result, options);

            return events ?? new List<Order>();
        }

        [HttpPut]
        public async Task<bool> CompleteStatus(int id)
        {
            var baseUrl = _configuration["ApiSetting:baseUrl"];

            // PUT request ke liye empty content send karna hota hai
            var response = await _httpClient.PutAsync(
                $"{baseUrl}/api/ResturantSystem/completestatus?id={id}",
                null
            );

            return response.IsSuccessStatusCode;

        }

        [HttpPut]
        public async Task<bool> CancelStatus(int id)
        {
            var baseUrl = _configuration["ApiSetting:baseUrl"];

            // PUT request ke liye empty content send karna hota hai
            var response = await _httpClient.PutAsync(
                $"{baseUrl}/api/ResturantSystem/cancelstatus?id={id}",
                null
            );
            return response.IsSuccessStatusCode;
        }

        [HttpPost]
        public async Task<bool> AddOrderItems(OrderItems model)
        {
            var BaseUrl = _configuration["ApiSetting:baseUrl"];

            var json = JsonSerializer.Serialize(model);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(
                BaseUrl + "/api/ResturantSystem/orderitems",
                content);
            return response.IsSuccessStatusCode;

        }

    }
}

