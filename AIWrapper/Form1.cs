namespace AIWrapper
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Dosya yollarını bir listede tutuyoruz
        private List<string> selectedFilesList = new List<string>();

        // 1. DOSYA SEÇME BUTONU
        private void btnSelectFiles_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Multiselect = true;
                ofd.Title = "Gönderilecek dosyaları seçin";
                ofd.Filter = "Desteklenen Dosyalar|*.jpg;*.png;*.pdf;*.txt|Tüm Dosyalar|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    foreach (string filePath in ofd.FileNames)
                    {
                        // Aynı dosyayı iki kez eklemeyi önleyelim
                        if (!selectedFilesList.Contains(filePath))
                        {
                            selectedFilesList.Add(filePath);
                            // Kullanıcıya uzun yolu değil, sadece dosya adını gösterelim
                            lstFiles.Items.Add(Path.GetFileName(filePath));
                        }
                    }
                }
            }
        }

        // 2. TÜM DOSYALARI TEMİZLE BUTONU
        private void btnClearFiles_Click(object sender, EventArgs e)
        {
            selectedFilesList.Clear();
            lstFiles.Items.Clear();
        }

        // 4. GÖNDER BUTONU
        private async void btnSend_Click(object sender, EventArgs e)
        {
            string prompt = txtPrompt.Text;
            if (string.IsNullOrWhiteSpace(prompt)) return;

            btnSend.Enabled = false;
            lstFiles.Items.Clear();
            txtPrompt.Text = "";
            lblResponse.Text = "Gemini düşünüyor...";

            try
            {
                // Listeyi diziye (.ToArray()) çevirip API'ye gönderiyoruz
                string answer = await ApiService.GetResponse(prompt, selectedFilesList.ToArray());
                lblResponse.Text = answer;
                selectedFilesList.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                btnSend.Enabled = true;
            }
        }
    }
}
