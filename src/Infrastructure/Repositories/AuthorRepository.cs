using System.Threading.Tasks;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using Application.Interfaces;
using Domain.Entities;
using System;
using System.Net;

namespace Infrastructure.Repositories {
    public class AuthorRepository : IAuthorRepository {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        public AuthorRepository(HttpClient httpClient, IConfiguration config) {
            _httpClient = httpClient;
            _baseUrl = config["ExternalApi:BaseUrl"] ?? throw new ArgumentNullException("ExternalApi:BaseUrl");
        }

        public async Task<IEnumerable<Author>> GetAllAsync() {
            var response = await _httpClient.GetAsync($"{_baseUrl}/Authors");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<IEnumerable<Author>>() ?? new List<Author>();
        }
        public async Task<Author?> GetByIdAsync(int id) {
            var response = await _httpClient.GetAsync($"{_baseUrl}/Authors/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Author>();
        }
        public async Task<Author> AddAsync(Author author) {
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/Authors", author);
            response.EnsureSuccessStatusCode();
            var authorResult = await response.Content.ReadFromJsonAsync<Author>();
            if (authorResult == null)
            {
                throw new InvalidOperationException("The response content could not be deserialized to an Author.");
            }
            return authorResult;
        }
        public async Task<Author> UpdateAsync(int id, Author author) {
            var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/Authors/{id}", author);
            response.EnsureSuccessStatusCode();
            var authorResult = await response.Content.ReadFromJsonAsync<Author>();
            if (authorResult == null)
            {
                throw new InvalidOperationException("The response content could not be deserialized to an Author.");
            }
            return authorResult;
        }
        public async Task DeleteAsync(int id) {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/Authors/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
