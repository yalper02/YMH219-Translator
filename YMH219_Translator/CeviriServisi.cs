using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace YMH219_Translator
{
    public sealed class MyMemoryResponse
    {
        [JsonPropertyName("responseData")]
        public MyMemoryResponseData? ResponseData { get; set; }

        [JsonPropertyName("responseStatus")]
        public object? ResponseStatus { get; set; }

        [JsonPropertyName("responseDetails")]
        public string? ResponseDetails { get; set; }
    }

    public sealed class MyMemoryResponseData
    {
        [JsonPropertyName("translatedText")]
        public string? TranslatedText { get; set; }
    }

    public class CeviriServisi
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public async Task<string> CevirAsync(
            string metin,
            string kaynakDil,
            string hedefDil,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(metin))
                throw new ArgumentException("Lütfen çevrilecek bir metin girin.", nameof(metin));

            if (string.IsNullOrWhiteSpace(kaynakDil) || string.IsNullOrWhiteSpace(hedefDil))
                throw new ArgumentException("Kaynak ve hedef dil seçilmelidir.");

            if (string.Equals(kaynakDil, hedefDil, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Kaynak dil ile hedef dil farklı olmalıdır.");

            string encodedText = Uri.EscapeDataString(metin.Trim());
            string langPair = Uri.EscapeDataString($"{kaynakDil.Trim()}|{hedefDil.Trim()}");
            string url = $"https://api.mymemory.translated.net/get?q={encodedText}&langpair={langPair}";

            try
            {
                using HttpResponseMessage response = await _httpClient.GetAsync(url, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    throw new InvalidOperationException(
                        $"Çeviri servisi HTTP {(int)response.StatusCode} ({response.ReasonPhrase}) hatası döndürdü.");
                }

                string json = await response.Content.ReadAsStringAsync(cancellationToken);
                if (string.IsNullOrWhiteSpace(json))
                    throw new InvalidOperationException("Çeviri servisinden boş yanıt alındı.");

                MyMemoryResponse? result = JsonSerializer.Deserialize<MyMemoryResponse>(json, _jsonOptions);
                if (result == null)
                    throw new InvalidOperationException("Servis yanıtı çözümlenemedi.");

                if (result.ResponseStatus is JsonElement statusElement &&
                    statusElement.ValueKind == JsonValueKind.Number &&
                    statusElement.TryGetInt32(out int statusCode) &&
                    statusCode >= 400)
                {
                    string detay = string.IsNullOrWhiteSpace(result.ResponseDetails)
                        ? "Servis isteği reddetti."
                        : result.ResponseDetails;
                    throw new InvalidOperationException($"Çeviri servisi hatası: {detay}");
                }

                string? ceviri = result.ResponseData?.TranslatedText;
                if (string.IsNullOrWhiteSpace(ceviri))
                    throw new InvalidOperationException("Servis yanıtında çeviri metni bulunamadı.");

                return ceviri;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw new OperationCanceledException("Çeviri işlemi kullanıcı tarafından iptal edildi.", cancellationToken);
            }
            catch (TaskCanceledException ex)
            {
                throw new TimeoutException("Çeviri isteği zaman aşımına uğradı. İnternet bağlantınızı kontrol edin.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new HttpRequestException("Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException("Sunucudan dönen JSON verisi geçersiz veya beklenen formatta değil.", ex);
            }
        }
    }
}