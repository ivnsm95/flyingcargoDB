using BasicDBManager.DTOs;
using Newtonsoft.Json;
using System.Text;

namespace BasicDBManager.Services
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public ApiClient()
        {
            _httpClient = new HttpClient();
            _baseUrl = "https://localhost:7001/api";
            
            // ignore SSL certificate errors for devs
            var handler = new HttpClientHandler()
            {
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };
            _httpClient = new HttpClient(handler);
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        public async Task<List<ProductDto>> GetProductsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/products");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<ProductDto>>(content) ?? new List<ProductDto>();
                }
                throw new HttpRequestException($"Failed to get products: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting products: {ex.Message}", ex);
            }
        }

        public async Task<ProductDto?> GetProductAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/products/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<ProductDto>(content);
                }
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }
                throw new HttpRequestException($"Failed to get product: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting product: {ex.Message}", ex);
            }
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto product)
        {
            try
            {
                var json = JsonConvert.SerializeObject(product);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync($"{_baseUrl}/products", content);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<ProductDto>(responseContent)!;
                }
                throw new HttpRequestException($"Failed to create product: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating product: {ex.Message}", ex);
            }
        }

        public async Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto product)
        {
            try
            {
                var json = JsonConvert.SerializeObject(product);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PutAsync($"{_baseUrl}/products/{id}", content);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<ProductDto>(responseContent)!;
                }
                throw new HttpRequestException($"Failed to update product: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating product: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{_baseUrl}/products/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting product: {ex.Message}", ex);
            }
        }

        // Category methods
        public async Task<List<CategoryDto>> GetCategoriesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/categories");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<CategoryDto>>(content) ?? new List<CategoryDto>();
                }
                throw new HttpRequestException($"Failed to get categories: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting categories: {ex.Message}", ex);
            }
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto category)
        {
            try
            {
                var json = JsonConvert.SerializeObject(category);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync($"{_baseUrl}/categories", content);
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<CategoryDto>(responseContent)!;
                }
                throw new HttpRequestException($"Failed to create category: {response.StatusCode}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating category: {ex.Message}", ex);
            }
        }

        // Unit of Work methods
        public async Task<bool> SaveChangesAsync()
        {
            try
            {
                var response = await _httpClient.PostAsync($"{_baseUrl}/unitofwork/save", null);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<dynamic>(content);
                    return result?.success == true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DiscardChangesAsync()
        {
            try
            {
                var response = await _httpClient.PostAsync($"{_baseUrl}/unitofwork/discard", null);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<dynamic>(content);
                    return result?.success == true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> HasUnsavedChangesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/unitofwork/status");
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<dynamic>(content);
                    return result?.hasUnsavedChanges == true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
