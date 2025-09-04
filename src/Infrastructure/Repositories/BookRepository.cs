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
    public class BookRepository : IBookRepository {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;
        public BookRepository(HttpClient httpClient, IConfiguration config) {
            _httpClient = httpClient;
            _baseUrl = config["ExternalApi:BaseUrl"] ?? throw new ArgumentNullException("ExternalApi:BaseUrl");
        }

        public async Task<IEnumerable<Book>> GetAllAsync() {
            var response = await _httpClient.GetAsync($"{_baseUrl}/Books");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<IEnumerable<Book>>() ?? new List<Book>();
        }
        public async Task<Book?> GetByIdAsync(int id) {
            var response = await _httpClient.GetAsync($"{_baseUrl}/Books/{id}");
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Book>();
        }
        public async Task<Book> AddAsync(Book book) {
            var response = await _httpClient.PostAsJsonAsync($"{_baseUrl}/Books", book);
            response.EnsureSuccessStatusCode();
            var bookResult = await response.Content.ReadFromJsonAsync<Book>();
            if (bookResult == null)
            {
                throw new InvalidOperationException("Failed to deserialize Book from response.");
            }
            return bookResult;
        }
        public async Task<Book> UpdateAsync(int id, Book book) {
            var response = await _httpClient.PutAsJsonAsync($"{_baseUrl}/Books/{id}", book);
            response.EnsureSuccessStatusCode();
            var bookResult = await response.Content.ReadFromJsonAsync<Book>();
            if (bookResult == null)
            {
                throw new InvalidOperationException("Failed to deserialize Book from response.");
            }
            return bookResult;
        }
        public async Task DeleteAsync(int id) {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}/Books/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
