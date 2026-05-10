using System.Drawing.Text;
using System.Text.Json;
using System.Windows.Forms;
namespace Dictionary_Translate
{
    public partial class Form1 : Form
    {
        readonly string apikey = Environment.GetEnvironmentVariable("Translate_ApiKey");
        
        string apiURL = "https://api.openai.com/v1/chat/completions";
        public Form1()
        {
            InitializeComponent();
            
        }



        private async void btn_translate_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txt_input.Text))
            {
                MessageBox.Show("Please Enter Your Word");
            }
            else if(cmb_output.SelectedIndex == -1)
            {
                MessageBox.Show("Please Enter Your Language");
            }
            else
            {

                string inputtext = txt_input.Text;
                string selectedouputlanguage = cmb_output.Text;

                var requestBody = new
                {
                    model = "gpt-3.5-turbo",
                    temperature = 0.2,
                    messages = new[]
                {

                        new {
                            role = "system",
                            content = $"Sen uzman bir çevirmensin. Kullanıcının sana verdiği metni, kelimeyi veya harfi doğrudan {selectedouputlanguage} diline çevir. Hiçbir açıklama veya yorum ekleme."
                        },

                        new {
                            role = "user",
                            content = inputtext
                        }
                    }
                };


                string jsonPackage = JsonSerializer.Serialize(requestBody);
                using (HttpClient client = new HttpClient())
                {

                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apikey}");

                    StringContent gonderilecekIcerik = new StringContent(jsonPackage, System.Text.Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(apiURL, gonderilecekIcerik);

                    string takenAnswerJSON = await response.Content.ReadAsStringAsync();

                    using (JsonDocument doc = JsonDocument.Parse(takenAnswerJSON))
                    {

                        string cleanedTranslate = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();


                        rchtext_output.Text = cleanedTranslate;
                    }
                }
            }
        }

        private async void btn_search_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_wordinput.Text))
            {
                MessageBox.Show("Please Enter Your Word");
            }
            else
            {

                var requestBody = new
                {
                    model = "gpt-3.5-turbo",
                    temperature = 0.2, 
                    messages = new[]
                {
                new {
                    role = "system",
                    
                    content = "Sen profesyonel çok dilli bir sözlük uzmanısın. Kullanıcının girdiği kelimenin hangi dilde olduğunu otomatik anla. Eğer kelime Türkçeyse İngilizce karşılığını, yabancı bir dildeyse Türkçe karşılığını ver. Yanıtını şu şablona göre alt alta, temiz bir şekilde yaz: \n\nKelime: \nKelime Türü: \nAnlamı: \nÖrnek Cümle: \nÇevirisi:"
                    },
                new {
                    role = "user",
                    content = txt_wordinput.Text
                    }
    }
                };
                string jsonPackage = JsonSerializer.Serialize(requestBody);

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apikey}");

                    StringContent gonderilecekIcerik = new StringContent(jsonPackage, System.Text.Encoding.UTF8, "application/json");

                    HttpResponseMessage yanit = await client.PostAsync(apiURL, gonderilecekIcerik);

                    string gelenCevapJSON = await yanit.Content.ReadAsStringAsync();

                    using (JsonDocument doc = JsonDocument.Parse(gelenCevapJSON))
                    {
                        string temizSozlukCevabi = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

                        rchtext_dicoutput.Text = temizSozlukCevabi;
                    }
                }
            }
        }
    }
}
