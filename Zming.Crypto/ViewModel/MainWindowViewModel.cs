using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Zming.Crypto.Encryption;

namespace Zming.Crypto.ViewModel
{
    public partial class MainWindowViewModel : ObservableObject
    {
        private JsonSerializerSettings _jsonSettings = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver(),
            Converters = { new Zming.Crypto.Converter.DateTimeConverter() }
        };

        [ObservableProperty]
        private string _plaintext = "";

        [ObservableProperty]
        private string _ciphertext = "";

        [RelayCommand]
        private async Task Encrypt()
        { 
            if (string.IsNullOrEmpty(Plaintext))
            {
                return;
            }
            await Task.Run(() =>
            {
                Ciphertext = CAES.EncryptByAES(JsonConvert.SerializeObject(Plaintext, _jsonSettings));
            });
        }

        [RelayCommand]
        private async Task Decrypt()
        {
            if (string.IsNullOrEmpty(Ciphertext))
            {
                return;
            }
            await Task.Run(() =>
            {
                var text = CAES.DecryptByAES(Ciphertext);
                Plaintext = JsonConvert.DeserializeObject(text.ToString())?.ToString() ?? string.Empty;
            });
        }
    }
}
