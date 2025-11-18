using ImageMagick;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tesseract;

namespace WinFormsOCR
{
    public partial class Form1 : Form
    {
        private string[] arquivosSelecionados = Array.Empty<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSelecionarArquivo_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "PDF e TIFF|*.pdf;*.tif;*.tiff|Todos os arquivos|*.*";
            ofd.Multiselect = true;

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (ofd.FileNames.Length > 1000)
                {
                    MessageBox.Show("Selecione no máximo 1000 arquivos por vez.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                arquivosSelecionados = ofd.FileNames;
                lblStatus.Text = $"Arquivos selecionados: {arquivosSelecionados.Length}";
                txtResultado.Clear();
            }
        }

        private async void btnIniciarOCR_Click(object sender, EventArgs e)
        {
            if (arquivosSelecionados.Length == 0)
            {
                MessageBox.Show("Selecione um ou mais arquivos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnIniciarOCR.Enabled = false;
            btnSelecionarArquivo.Enabled = false;
            txtResultado.Clear();
            lblStatus.Text = "Iniciando processamento...";

            int maxParallelFiles = 2; // Limite de arquivos processados simultaneamente
            var semaphore = new SemaphoreSlim(maxParallelFiles);

            var tarefas = arquivosSelecionados.Select(async arquivo =>
            {
                await semaphore.WaitAsync();
                try
                {
                    var progressoArquivo = new Progress<string>(msg =>
                    {
                        lblStatus.Text = $"{Path.GetFileName(arquivo)}: {msg}";
                    });

                    string tessDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata");
                    string idioma = "por";

                    string resultado = await Task.Run(() => ProcessarOCR(arquivo, tessDataPath, idioma, progressoArquivo));

                    string outputPath = Path.ChangeExtension(arquivo, ".txt");
                    File.WriteAllText(outputPath, resultado, Encoding.UTF8);

                    // Log parcial na TextBox (thread safe)
                    txtResultado.Invoke((Action)(() =>
                    {
                        txtResultado.AppendText($"Arquivo: {Path.GetFileName(arquivo)} processado e salvo.\r\n");
                    }));
                }
                catch (Exception ex)
                {
                    txtResultado.Invoke((Action)(() =>
                    {
                        txtResultado.AppendText($"Erro em {Path.GetFileName(arquivo)}: {ex.Message}\r\n");
                    }));
                }
                finally
                {
                    semaphore.Release();
                }
            });

            await Task.WhenAll(tarefas);

            lblStatus.Text = "Todos os arquivos foram processados.";
            btnIniciarOCR.Enabled = true;
            btnSelecionarArquivo.Enabled = true;
        }

        private string ProcessarOCR(string filePath, string tessDataPath, string idioma, IProgress<string> progress = null)
        {
            int maxThreads = Math.Min(Environment.ProcessorCount * 2, 32);
            var globalOcrLimiter = new SemaphoreSlim(maxThreads);

            using var imgInfo = new MagickImageCollection();
            imgInfo.Read(filePath);
            int totalPaginas = imgInfo.Count;

            progress?.Report($"Total de páginas: {totalPaginas}");

            var pageTexts = new ConcurrentDictionary<int, string>();

            var parallelOptions = new ParallelOptions
            {
                MaxDegreeOfParallelism = maxThreads
            };

            using var enginePool = new ThreadLocal<TesseractEngine>(() =>
            {
                // TENTA USAR O MODO LSTM (MAIS PRECISO)
                var engine = new TesseractEngine(tessDataPath, idioma, EngineMode.LstmOnly);

                // DEFINIR DPI PARA TESSERACT, se necessário, mas 300 DPI já está na leitura do MagickImage
                engine.SetVariable("user_defined_dpi", "300");
                return engine;
            });

            Parallel.For(0, totalPaginas, parallelOptions, i =>
            {
                globalOcrLimiter.Wait();
                try
                {
                    var readSettings = new MagickReadSettings
                    {
                        // AUMENTADO DE 180 PARA 300 DPI PARA MAIOR PRECISÃO
                        Density = new Density(300),
                        ColorSpace = ColorSpace.Gray,
                        FrameIndex = (int?)i,
                        FrameCount = 1
                    };

                    using var img = new MagickImage(filePath, readSettings);

                    // Pré-processamento mais agressivo para documentos antigos ou digitalizados

                    img.Threshold(new Percentage(60)); // Binarização (preto e branco) para contraste máximo
                    img.Normalize();
                    img.Contrast();
                    img.Strip();

                    using var memStream = new MemoryStream();
                    img.Write(memStream, MagickFormat.Tiff);
                    memStream.Position = 0;

                    using var pix = Pix.LoadTiffFromMemory(memStream.ToArray());
                    // Já usa o EngineMode.LstmOnly definido no pool
                    using var page = enginePool.Value.Process(pix, PageSegMode.Auto);

                    string text = $"--- Página {i + 1} ---\n{page.GetText()}";
                    pageTexts[i] = text;

                    progress?.Report($"Página {i + 1} processada.");
                }
                catch (Exception ex)
                {
                    progress?.Report($"Erro na página {i + 1}: {ex.Message}");
                }
                finally
                {
                    globalOcrLimiter.Release();
                }
            });

            var outputText = new StringBuilder();
            foreach (var kv in pageTexts.OrderBy(kv => kv.Key))
                outputText.AppendLine(kv.Value);

            return CleanText(outputText.ToString());
        }

        private string CleanText(string text)
        {
            // A função CleanText foi mantida, pois já faz a limpeza de espaços e quebras de linha
            text = Regex.Replace(text, @"(?<=[a-z])(?=[A-Z])", " ");
            text = Regex.Replace(text, @"(?<=[a-zA-Z])(?=[0-9])", " ");
            text = Regex.Replace(text, @"(?<=[0-9])(?=[a-zA-Z])", " ");
            text = Regex.Replace(text, @"\s+([.,:;])", "$1");
            text = Regex.Replace(text, @"(?<=\w)-\s*\n(?=\w)", "");
            text = Regex.Replace(text, @"\s{2,}", " ");
            text = Regex.Replace(text, @"\r\n|\r", "\n");
            text = Regex.Replace(text, @"\n{2,}", "\n");
            return text.Trim();
        }

        private void txtResultado_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}