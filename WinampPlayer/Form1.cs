using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using NAudio.Wave;
using Newtonsoft.Json;
using Microsoft.VisualBasic;

namespace WinampPlayer
{
    public partial class Form1 : Form
    {

        private List<Song> library = new List<Song>();
        private WaveOutEvent waveOut;
        private AudioFileReader audioFile;
        private EqualizerProcessor equalizerProcessor;
        private SampleAggregator sampleAggregator;
        private Timer timer;
        private Timer visualTimer;
        private bool isPlaying = false;
        private int nowPlayingIndex = -1;
        private float[] spectrumData;
        private float[] previousSpectrum;
        private bool equalizerActive = true;
        private TrackBar[] eqSliders;
        private Label[] eqLabels;
        private Color visualizerColor = Color.Lime;

        private bool shuffleActive = false;
        private bool repeatActive = false;
        
        public Form1()
        {

            InitializeComponent();
            InitializeAudio();
            LoadLibrary();
            spectrumData = new float[512];
            previousSpectrum = new float[512];
            CreateEqualizerControls();
            SubscribeEvents();
            StartVisualizerAnimation();

            //this.Load += (s, e) => RoundedForm.ApplyRoundedCorners(this, 25);

            string lastTheme = Properties.Settings.Default.LastTheme;
            if (!string.IsNullOrEmpty(lastTheme) && lastTheme != "default")
                ApplyTheme(lastTheme);
            else
                ApplyTheme("default");
        }
        private void RetroCloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RetroMinimizeButton_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void RetroTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                NativeMethods.ReleaseCapture();
                NativeMethods.SendMessage(this.Handle, 0xA1, 0x2, 0);
            }

            {
                if (e.Button == MouseButtons.Left)
                {
                    NativeMethods.ReleaseCapture();
                    NativeMethods.SendMessage(this.Handle, 0xA1, 0x2, 0);
                }
            }
        }
        private void InitializeAudio()
        {
            waveOut = new WaveOutEvent();
            timer = new Timer { Interval = 1000 };
            timer.Tick += Timer_Tick;
        }

        private void SaveLibrary()
        {
            try
            {
                string json = JsonConvert.SerializeObject(library, Formatting.Indented);
                File.WriteAllText("playlist.json", json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void LoadLibrary()
        {
            try
            {
                if (File.Exists("playlist.json"))
                {
                    string json = File.ReadAllText("playlist.json");
                    library = JsonConvert.DeserializeObject<List<Song>>(json);
                    playlistBox.Items.Clear();

                    foreach (var song in library)
                    {
                        if (!string.IsNullOrEmpty(song.CoverPath) && File.Exists(song.CoverPath))
                        {
                            try
                            {
                                song.AlbumArt = Image.FromFile(song.CoverPath);
                            }
                            catch { song.AlbumArt = null; }
                        }
                        else
                        {
                            song.AlbumArt = null;
                        }
                        playlistBox.Items.Add(song.Title);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
                library = new List<Song>();
            }
        }

        private void SubscribeEvents()
        {
            btnPlay.Click += BtnPlay_Click;
            btnPause.Click += BtnPause_Click;
            btnStop.Click += BtnStop_Click;
            btnPrev.Click += BtnPrev_Click;
            btnNext.Click += BtnNext_Click;
            btnAdd.Click += BtnAdd_Click;
            btnRemove.Click += BtnRemove_Click;
            btnEditTitle.Click += BtnEditTitle_Click;
            btnShuffle.Click += BtnShuffle_Click;
            btnRepeat.Click += BtnRepeat_Click;
            btnAbout.Click += BtnAbout_Click;
            playlistBox.SelectedIndexChanged += PlaylistBox_SelectedIndexChanged;
            volumeBar.Scroll += VolumeBar_Scroll;
            progressBar.Scroll += ProgressBar_Scroll;
            txtSearch.TextChanged += TxtSearch_TextChanged;
            FormClosing += Form1_FormClosing;

            themeDefault.Click += (s, e) => ApplyTheme("default");
            themeRed.Click += (s, e) => ApplyTheme("red");
            themeGreen.Click += (s, e) => ApplyTheme("green");
            themeBlue.Click += (s, e) => ApplyTheme("blue");
            themePurple.Click += (s, e) => ApplyTheme("purple");
            themeOrange.Click += (s, e) => ApplyTheme("orange");
            themeCyan.Click += (s, e) => ApplyTheme("cyan");
            themePink.Click += (s, e) => ApplyTheme("pink");
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Multiselect = true;
                ofd.Filter = "Аудио файлы|*.mp3;*.wav;*.flac|Все файлы|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    foreach (string file in ofd.FileNames)
                    {
                        Song song = new Song
                        {
                            FilePath = file,
                            Title = Path.GetFileNameWithoutExtension(file),
                            Artist = "Unknown",
                            CoverPath = null
                        };

                        if (MessageBox.Show($"Добавить обложку для {song.Title}?", "Обложка", MessageBoxButtons.YesNo) == DialogResult.Yes)
                        {
                            using (OpenFileDialog artDlg = new OpenFileDialog())
                            {
                                artDlg.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                                if (artDlg.ShowDialog() == DialogResult.OK)
                                {
                                    try
                                    {
                                        song.CoverPath = artDlg.FileName;
                                        song.AlbumArt = Image.FromFile(artDlg.FileName);
                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show($"Не удалось загрузить изображение: {ex.Message}",
                                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        song.AlbumArt = null;
                                    }
                                }
                            }
                        }

                        library.Add(song);
                        playlistBox.Items.Add(song.Title);
                    }
                    SaveLibrary();
                }
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (playlistBox.SelectedIndex >= 0)
            {
                int index = playlistBox.SelectedIndex;
                library.RemoveAt(index);
                playlistBox.Items.RemoveAt(index);
                SaveLibrary();
                if (nowPlayingIndex == index)
                    StopPlayback();
            }
        }

        private void BtnEditTitle_Click(object sender, EventArgs e)
        {
            if (playlistBox.SelectedIndex >= 0)
            {
                int index = playlistBox.SelectedIndex;
                string newTitle = Interaction.InputBox("Введите новое название:", "Редактировать", library[index].Title);
                if (!string.IsNullOrWhiteSpace(newTitle))
                {
                    library[index].Title = newTitle;
                    playlistBox.Items[index] = newTitle;
                    SaveLibrary();
                }
            }
        }

        private void BtnShuffle_Click(object sender, EventArgs e)
        {
            shuffleActive = !shuffleActive;
            btnShuffle.BackColor = shuffleActive ? Color.FromArgb(0, 80, 0) : Color.Transparent;
        }

        private void BtnRepeat_Click(object sender, EventArgs e)
        {
            repeatActive = !repeatActive;
            btnRepeat.BackColor = repeatActive ? Color.FromArgb(0, 80, 0) : Color.Transparent;
        }

        private void BtnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "🎵 RETRO SLOP PLAYER\n\n" +
                "Версия: 2.0\n" +
                "Стиль: Winamp / Frutiger Aero\n\n" +
                "Функции:\n" +
                "• Реальный 10-полосный эквалайзер\n" +
                "• Реальный визуализатор (FFT)\n" +
                "• Поддержка обложек (JPG, PNG, GIF)\n" +
                "• Смена цветовых тем\n" +
                "• Поиск по плейлисту\n" +
                "• Shuffle / Repeat\n\n" +
                "© 2024 Retroslop Player",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.ToLower();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                playlistBox.Items.Clear();
                foreach (var song in library)
                    playlistBox.Items.Add(song.Title);
            }
            else
            {
                var filtered = library.FindAll(song => song.Title.ToLower().Contains(searchText));
                playlistBox.Items.Clear();
                foreach (var song in filtered)
                    playlistBox.Items.Add(song.Title);
            }
        }

        private void PlaylistBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (playlistBox.SelectedIndex >= 0 && playlistBox.SelectedIndex != nowPlayingIndex)
            {
                PlaySong(playlistBox.SelectedIndex);
            }
        }

        private void PlaySong(int index)
        {
            if (index < 0 || index >= library.Count) return;

            // Останавливаем текущее воспроизведение
            if (waveOut != null)
            {
                waveOut.Stop();
                waveOut.Dispose();
                waveOut = null;
            }
            timer.Stop();

            if (audioFile != null)
            {
                audioFile.Dispose();
                audioFile = null;
            }

            Song song = library[index];

            try
            {
                waveOut = new WaveOutEvent();
                audioFile = new AudioFileReader(song.FilePath);
                equalizerProcessor = new EqualizerProcessor(audioFile);
                sampleAggregator = new SampleAggregator(equalizerProcessor, 1024);
                sampleAggregator.FftCalculated += OnFftCalculated;
                waveOut.Init(sampleAggregator);

                nowPlayingIndex = index;

                progressBar.Maximum = (int)audioFile.TotalTime.TotalSeconds;
                progressBar.Value = 0;
                progressBar.Enabled = true;
                lblTotal.Text = audioFile.TotalTime.ToString(@"mm\:ss");
                lblTime.Text = "00:00";
                lblTimeDisplay.Text = $"00:00/{audioFile.TotalTime:mm\\:ss}";

                if (song.AlbumArt != null)
                    albumArtBox.Image = song.AlbumArt;

                try
                {
                    int bitrate = audioFile.WaveFormat.AverageBytesPerSecond * 8 / 1000;
                    int sampleRate = audioFile.WaveFormat.SampleRate;
                    int channels = audioFile.WaveFormat.Channels;
                    string format = "PCM";
                    if (song.FilePath.ToLower().EndsWith(".mp3")) format = "MP3";
                    else if (song.FilePath.ToLower().EndsWith(".wav")) format = "WAV";
                    else if (song.FilePath.ToLower().EndsWith(".flac")) format = "FLAC";

                    lblBitrate.Text = $"{bitrate} kbps";
                    lblFrequency.Text = $"{sampleRate / 1000.0:F1} kHz | {channels}.0 ch | {format}";
                }
                catch
                {
                    lblBitrate.Text = "N/A";
                    lblFrequency.Text = "N/A";
                }

                playlistBox.Invalidate();

                waveOut.Play();
                isPlaying = true;
                timer.Start();
                this.Text = $"RETRO SLOP PLAYER - {song.Title}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void OnFftCalculated(object sender, FftEventArgs e)
        {
            int length = e.Result.Length / 2;
            for (int i = 0; i < length && i < spectrumData.Length; i++)
            {
                float magnitude = (float)Math.Sqrt(e.Result[i].X * e.Result[i].X + e.Result[i].Y * e.Result[i].Y);
                float dbValue = 20 * (float)Math.Log10(Math.Max(magnitude, 0.00001f));
                float normalized = (dbValue + 80) / 80;
                spectrumData[i] = Math.Min(1f, Math.Max(0f, normalized));
                spectrumData[i] = spectrumData[i] * 0.7f + previousSpectrum[i] * 0.3f;
                previousSpectrum[i] = spectrumData[i];
            }
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            if (audioFile != null && !isPlaying)
            {
                waveOut.Play();
                isPlaying = true;
                timer.Start();
            }
            else if (audioFile == null && library.Count > 0)
            {
                PlaySong(0);
            }
        }

        private void BtnPause_Click(object sender, EventArgs e)
        {
            if (isPlaying && waveOut != null)
            {
                waveOut.Pause();
                isPlaying = false;
                timer.Stop();
            }
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            StopPlayback();
        }

        private void BtnPrev_Click(object sender, EventArgs e)
        {
            if (library.Count == 0) return;
            int prevIndex = nowPlayingIndex - 1;
            if (prevIndex < 0) prevIndex = library.Count - 1;
            PlaySong(prevIndex);
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (library.Count == 0) return;

            int nextIndex;
            if (repeatActive)
            {
                nextIndex = nowPlayingIndex;
            }
            else if (shuffleActive && library.Count > 1)
            {
                Random rand = new Random();
                do
                {
                    nextIndex = rand.Next(library.Count);
                } while (nextIndex == nowPlayingIndex);
            }
            else
            {
                nextIndex = nowPlayingIndex + 1;
                if (nextIndex >= library.Count) nextIndex = 0;
            }
            PlaySong(nextIndex);
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (audioFile != null && isPlaying)
            {
                if (audioFile.CurrentTime.TotalSeconds <= audioFile.TotalTime.TotalSeconds)
                {
                    progressBar.Value = (int)audioFile.CurrentTime.TotalSeconds;
                    lblTime.Text = audioFile.CurrentTime.ToString(@"mm\:ss");
                    lblTimeDisplay.Text = $"{audioFile.CurrentTime:mm\\:ss}/{audioFile.TotalTime:mm\\:ss}";
                }

                if (audioFile.CurrentTime.TotalSeconds >= audioFile.TotalTime.TotalSeconds - 0.1)
                {
                    timer.Stop();

                    if (repeatActive)
                    {
                        PlaySong(nowPlayingIndex);
                    }
                    else if (shuffleActive && library.Count > 1)
                    {
                        Random rand = new Random();
                        int newIndex;
                        do
                        {
                            newIndex = rand.Next(library.Count);
                        } while (newIndex == nowPlayingIndex);
                        PlaySong(newIndex);
                    }
                    else
                    {
                        int nextIndex = nowPlayingIndex + 1;
                        if (nextIndex >= library.Count)
                        {
                            StopPlayback();
                        }
                        else
                        {
                            PlaySong(nextIndex);
                        }
                    }
                }
            }
        }

        private void StopPlayback()
        {
            if (waveOut != null)
            {
                waveOut.Stop();
                isPlaying = false;
            }
            timer.Stop();
            if (audioFile != null)
            {
                audioFile.Position = 0;
                progressBar.Value = 0;
                lblTime.Text = "00:00";
            }
        }

        private void VolumeBar_Scroll(object sender, EventArgs e)
        {
            if (waveOut != null)
                waveOut.Volume = volumeBar.Value / 100f;
        }

        private void ProgressBar_Scroll(object sender, EventArgs e)
        {
            if (audioFile != null)
                audioFile.CurrentTime = TimeSpan.FromSeconds(progressBar.Value);
        }

        private void OnFrameChanged(object sender, EventArgs e)
        {
            if (albumArtBox.InvokeRequired)
                albumArtBox.Invoke(new Action(() => albumArtBox.Invalidate()));
            else
                albumArtBox.Invalidate();
        }

        private void CreateEqualizerControls()
        {
            eqSliders = new TrackBar[10];
            eqLabels = new Label[10];
            string[] eqFreqs = { "60", "170", "310", "600", "1K", "3K", "6K", "12K", "14K", "16K" };
            int startX = 10;

            for (int i = 0; i < 10; i++)
            {
                eqSliders[i] = new TrackBar
                {
                    Location = new Point(startX + i * 30, 20),
                    Size = new Size(20, 100),
                    Minimum = -12,
                    Maximum = 12,
                    Value = 0,
                    Orientation = Orientation.Vertical,
                    TickStyle = TickStyle.None,
                    BackColor = Color.Black,
                    Tag = i
                };
                eqSliders[i].Scroll += EqSlider_Scroll;
                equalizerPanel.Controls.Add(eqSliders[i]);

                eqLabels[i] = new Label
                {
                    Text = eqFreqs[i],
                    Location = new Point(startX + i * 30 + 2, 125),
                    Size = new Size(25, 15),
                    ForeColor = Color.Lime,
                    BackColor = Color.Black,
                    Font = new Font("Consolas", 7F)
                };
                equalizerPanel.Controls.Add(eqLabels[i]);
            }

            preSlider.Scroll += (s, e) =>
            {
                float gain = preSlider.Value;
                for (int i = 0; i < eqSliders.Length; i++)
                {
                    int newVal = Math.Max(-12, Math.Min(12, eqSliders[i].Value + (int)gain));
                    eqSliders[i].Value = newVal;
                }
            };
        }

        private void EqSlider_Scroll(object sender, EventArgs e)
        {
            if (!equalizerActive || equalizerProcessor == null) return;
            TrackBar slider = sender as TrackBar;
            if (slider == null || slider.Tag == null) return;
            int band = (int)slider.Tag;
            float gain = slider.Value;
            equalizerProcessor.SetBandGain(band, gain);
        }

        private void StartVisualizerAnimation()
        {
            visualTimer = new Timer { Interval = 30 };
            visualTimer.Tick += (s, e) => visualizerPanel.Invalidate();
            visualTimer.Start();
            visualizerPanel.Paint += (s, e) => DrawVisualizer(e.Graphics);
        }

        private void DrawVisualizer(Graphics g)
        {
            g.Clear(Color.Black);
            int width = visualizerPanel.Width;
            int height = visualizerPanel.Height;
            int barCount = Math.Min(spectrumData.Length, width / 3);

            for (int i = 0; i < barCount; i++)
            {
                int index = (int)(Math.Pow((float)i / barCount, 1.5f) * spectrumData.Length);
                if (index >= spectrumData.Length) index = spectrumData.Length - 1;
                float intensity = spectrumData[index];
                int barHeight = (int)(height * Math.Pow(intensity, 0.7f));
                barHeight = Math.Min(height, Math.Max(2, barHeight));

                Color color = Color.FromArgb(visualizerColor.R, visualizerColor.G, visualizerColor.B);
                using (Brush brush = new SolidBrush(color))
                    g.FillRectangle(brush, i * 3, height - barHeight, 2, barHeight);
            }
        }

        private Color GetThemeColor()
        {
            string themeName = Properties.Settings.Default.LastTheme;
            switch (themeName)
            {
                case "red": return Color.FromArgb(255, 80, 80);
                case "green": return Color.FromArgb(80, 255, 80);
                case "blue": return Color.FromArgb(80, 80, 255);
                case "purple": return Color.FromArgb(200, 80, 255);
                case "orange": return Color.FromArgb(255, 180, 80);
                case "cyan": return Color.FromArgb(80, 255, 255);
                case "pink": return Color.FromArgb(255, 120, 200);
                default: return Color.Lime;
            }
        }

        private void PlaylistBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            string itemText = playlistBox.Items[e.Index].ToString();
            bool isNowPlaying = (e.Index == nowPlayingIndex);
            Color themeColor = GetThemeColor();

            Color backColor;
            Color textColor;

            if (isNowPlaying)
            {
                backColor = themeColor;
                textColor = Color.Black;
            }
            else if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                backColor = Color.FromArgb(80, 80, 80);
                textColor = Color.White;
            }
            else
            {
                backColor = Color.Black;
                textColor = themeColor;
            }

            using (SolidBrush brush = new SolidBrush(backColor))
                e.Graphics.FillRectangle(brush, e.Bounds);

            using (SolidBrush brush = new SolidBrush(textColor))
                e.Graphics.DrawString(itemText, e.Font, brush, e.Bounds.X + 2, e.Bounds.Y + 2);

            e.DrawFocusRectangle();
        }

        private void ApplyTheme(string themeName)
        {
            Color mainColor, lightColor, darkColor, menuColor, albumBackColor;

            switch (themeName)
            {
                case "red":
                    mainColor = Color.FromArgb(255, 80, 80);
                    lightColor = Color.FromArgb(40, 20, 20);
                    darkColor = Color.FromArgb(80, 0, 0);
                    menuColor = Color.FromArgb(60, 20, 20);
                    albumBackColor = Color.FromArgb(60, 25, 25);
                    break;
                case "green":
                    mainColor = Color.FromArgb(80, 255, 80);
                    lightColor = Color.FromArgb(20, 40, 20);
                    darkColor = Color.FromArgb(0, 80, 0);
                    menuColor = Color.FromArgb(20, 60, 20);
                    albumBackColor = Color.FromArgb(25, 60, 25);
                    break;
                case "blue":
                    mainColor = Color.FromArgb(80, 80, 255);
                    lightColor = Color.FromArgb(20, 20, 40);
                    darkColor = Color.FromArgb(0, 0, 80);
                    menuColor = Color.FromArgb(20, 20, 60);
                    albumBackColor = Color.FromArgb(25, 25, 60);
                    break;
                case "purple":
                    mainColor = Color.FromArgb(200, 80, 255);
                    lightColor = Color.FromArgb(30, 20, 40);
                    darkColor = Color.FromArgb(60, 0, 80);
                    menuColor = Color.FromArgb(40, 20, 60);
                    albumBackColor = Color.FromArgb(45, 25, 65);
                    break;
                case "orange":
                    mainColor = Color.FromArgb(255, 180, 80);
                    lightColor = Color.FromArgb(40, 30, 20);
                    darkColor = Color.FromArgb(80, 50, 0);
                    menuColor = Color.FromArgb(60, 40, 20);
                    albumBackColor = Color.FromArgb(65, 45, 25);
                    break;
                case "cyan":
                    mainColor = Color.FromArgb(80, 255, 255);
                    lightColor = Color.FromArgb(20, 40, 40);
                    darkColor = Color.FromArgb(0, 80, 80);
                    menuColor = Color.FromArgb(20, 60, 60);
                    albumBackColor = Color.FromArgb(25, 60, 60);
                    break;
                case "pink":
                    mainColor = Color.FromArgb(255, 120, 200);
                    lightColor = Color.FromArgb(40, 20, 30);
                    darkColor = Color.FromArgb(80, 0, 50);
                    menuColor = Color.FromArgb(60, 20, 50);
                    albumBackColor = Color.FromArgb(65, 25, 55);
                    break;
                default:
                    mainColor = Color.Lime;
                    lightColor = Color.FromArgb(20, 40, 20);
                    darkColor = Color.FromArgb(0, 80, 0);
                    menuColor = Color.FromArgb(20, 60, 20);
                    albumBackColor = Color.FromArgb(25, 60, 25);
                    break;
            }

            visualizerColor = mainColor;
            this.BackColor = lightColor;

            menuStrip.BackColor = menuColor;
            menuStrip.ForeColor = mainColor;
            foreach (ToolStripMenuItem item in themesMenuItem.DropDownItems)
            {
                item.BackColor = menuColor;
                item.ForeColor = mainColor;
            }
            themesMenuItem.BackColor = menuColor;
            themesMenuItem.ForeColor = mainColor;

            panel1.BackColor = darkColor;
            panel1.ForeColor = mainColor;

            playlistBox.Invalidate();

            btnPlay.ForeColor = mainColor;
            btnPlay.BackColor = darkColor;
            btnPause.ForeColor = mainColor;
            btnPause.BackColor = darkColor;
            btnStop.ForeColor = mainColor;
            btnStop.BackColor = darkColor;
            btnPrev.ForeColor = mainColor;
            btnPrev.BackColor = darkColor;
            btnNext.ForeColor = mainColor;
            btnNext.BackColor = darkColor;
            btnAdd.ForeColor = mainColor;
            btnAdd.BackColor = darkColor;
            btnRemove.ForeColor = mainColor;
            btnRemove.BackColor = darkColor;
            btnEditTitle.ForeColor = mainColor;
            btnEditTitle.BackColor = darkColor;
            btnShuffle.ForeColor = mainColor;
            btnShuffle.BackColor = darkColor;
            btnRepeat.ForeColor = mainColor;
            btnRepeat.BackColor = darkColor;
            btnAbout.ForeColor = mainColor;
            btnAbout.BackColor = darkColor;

            progressBar.ForeColor = mainColor;
            progressBar.BackColor = darkColor;
            volumeBar.ForeColor = mainColor;
            preSlider.ForeColor = mainColor;

            lblTime.ForeColor = mainColor;
            lblTime.BackColor = darkColor;
            lblTotal.ForeColor = mainColor;
            lblTotal.BackColor = darkColor;
            lblTimeDisplay.ForeColor = mainColor;
            lblTimeDisplay.BackColor = darkColor;
            lblSearch.ForeColor = mainColor;
            lblSearch.BackColor = darkColor;
            lblBitrate.ForeColor = mainColor;
            lblBitrate.BackColor = darkColor;
            lblFrequency.ForeColor = mainColor;
            lblFrequency.BackColor = darkColor;

            txtSearch.BackColor = darkColor;
            txtSearch.ForeColor = mainColor;

            if (eqLabels != null)
            {
                foreach (var label in eqLabels)
                {
                    if (label != null)
                        label.ForeColor = mainColor;
                }
            }

            albumArtBox.BackColor = albumBackColor;
            visualizerPanel.Invalidate();

            this.Text = $"RETRO SLOP PLAYER - {themeName.ToUpper()} THEME";

            Properties.Settings.Default.LastTheme = themeName;
            Properties.Settings.Default.Save();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (waveOut != null)
            {
                waveOut.Stop();
                waveOut.Dispose();
            }

            if (albumArtBox.Image != null)
            {
                try { ImageAnimator.StopAnimate(albumArtBox.Image, OnFrameChanged); }
                catch { }
            }

            SaveLibrary();
            visualTimer?.Stop();
            visualTimer?.Dispose();
            timer?.Stop();
            timer?.Dispose();
            audioFile?.Dispose();
        }

        private void btnPlay_Click_1(object sender, EventArgs e)
        {

        }

        private void lblFrequency_Click(object sender, EventArgs e)
        {

        }
    }

    [Serializable]
    public class Song
    {
        public string FilePath { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public string CoverPath { get; set; }

        [JsonIgnore]
        public Image AlbumArt { get; set; }
    }
}