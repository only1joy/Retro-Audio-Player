namespace WinampPlayer
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ListBox playlistBox;
        private System.Windows.Forms.Panel visualizerPanel;
        private System.Windows.Forms.Panel equalizerPanel;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.TrackBar volumeBar;
        private System.Windows.Forms.TrackBar progressBar;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnEditTitle;
        private System.Windows.Forms.Label lblTimeDisplay;
        private System.Windows.Forms.TrackBar preSlider;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox albumArtBox;

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem themesMenuItem;
        private System.Windows.Forms.ToolStripMenuItem themeDefault;
        private System.Windows.Forms.ToolStripMenuItem themeRed;
        private System.Windows.Forms.ToolStripMenuItem themeGreen;
        private System.Windows.Forms.ToolStripMenuItem themeBlue;
        private System.Windows.Forms.ToolStripMenuItem themePurple;
        private System.Windows.Forms.ToolStripMenuItem themeOrange;
        private System.Windows.Forms.ToolStripMenuItem themeCyan;
        private System.Windows.Forms.ToolStripMenuItem themePink;

        private System.Windows.Forms.Button btnShuffle;
        private System.Windows.Forms.Button btnRepeat;
        private System.Windows.Forms.Button btnAbout;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblBitrate;
        private System.Windows.Forms.Label lblFrequency;

        // Синий заголовок (ретро-стиль)
        private System.Windows.Forms.Panel retroTitleBar;
        private System.Windows.Forms.Label retroTitleLabel;
        private System.Windows.Forms.Button retroCloseButton;
        private System.Windows.Forms.Button retroMinimizeButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.playlistBox = new System.Windows.Forms.ListBox();
            this.visualizerPanel = new System.Windows.Forms.Panel();
            this.equalizerPanel = new System.Windows.Forms.Panel();
            this.volumeBar = new System.Windows.Forms.TrackBar();
            this.progressBar = new System.Windows.Forms.TrackBar();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTimeDisplay = new System.Windows.Forms.Label();
            this.preSlider = new System.Windows.Forms.TrackBar();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnAbout = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnEditTitle = new System.Windows.Forms.Button();
            this.lblBitrate = new System.Windows.Forms.Label();
            this.lblFrequency = new System.Windows.Forms.Label();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnPrev = new System.Windows.Forms.Button();
            this.btnShuffle = new System.Windows.Forms.Button();
            this.btnRepeat = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.albumArtBox = new System.Windows.Forms.PictureBox();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.themesMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.themeDefault = new System.Windows.Forms.ToolStripMenuItem();
            this.themeRed = new System.Windows.Forms.ToolStripMenuItem();
            this.themeGreen = new System.Windows.Forms.ToolStripMenuItem();
            this.themeBlue = new System.Windows.Forms.ToolStripMenuItem();
            this.themePurple = new System.Windows.Forms.ToolStripMenuItem();
            this.themeOrange = new System.Windows.Forms.ToolStripMenuItem();
            this.themeCyan = new System.Windows.Forms.ToolStripMenuItem();
            this.themePink = new System.Windows.Forms.ToolStripMenuItem();
            this.retroTitleBar = new System.Windows.Forms.Panel();
            this.retroCloseButton = new System.Windows.Forms.Button();
            this.retroMinimizeButton = new System.Windows.Forms.Button();
            this.retroTitleLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.volumeBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.progressBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.preSlider)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.albumArtBox)).BeginInit();
            this.menuStrip.SuspendLayout();
            this.retroTitleBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // playlistBox
            // 
            this.playlistBox.BackColor = System.Drawing.Color.Black;
            this.playlistBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.playlistBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.playlistBox.Font = new System.Drawing.Font("Consolas", 9F);
            this.playlistBox.ForeColor = System.Drawing.Color.Lime;
            this.playlistBox.Location = new System.Drawing.Point(12, 351);
            this.playlistBox.Name = "playlistBox";
            this.playlistBox.Size = new System.Drawing.Size(373, 119);
            this.playlistBox.TabIndex = 16;
            this.playlistBox.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.PlaylistBox_DrawItem);
            // 
            // visualizerPanel
            // 
            this.visualizerPanel.BackColor = System.Drawing.Color.Black;
            this.visualizerPanel.Location = new System.Drawing.Point(12, 60);
            this.visualizerPanel.Name = "visualizerPanel";
            this.visualizerPanel.Size = new System.Drawing.Size(322, 80);
            this.visualizerPanel.TabIndex = 0;
            // 
            // equalizerPanel
            // 
            this.equalizerPanel.BackColor = System.Drawing.Color.Black;
            this.equalizerPanel.Location = new System.Drawing.Point(12, 150);
            this.equalizerPanel.Name = "equalizerPanel";
            this.equalizerPanel.Size = new System.Drawing.Size(322, 144);
            this.equalizerPanel.TabIndex = 1;
            // 
            // volumeBar
            // 
            this.volumeBar.BackColor = System.Drawing.Color.Black;
            this.volumeBar.Location = new System.Drawing.Point(340, 60);
            this.volumeBar.Maximum = 100;
            this.volumeBar.Name = "volumeBar";
            this.volumeBar.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.volumeBar.Size = new System.Drawing.Size(45, 80);
            this.volumeBar.TabIndex = 8;
            this.volumeBar.Value = 80;
            // 
            // progressBar
            // 
            this.progressBar.BackColor = System.Drawing.Color.White;
            this.progressBar.Enabled = false;
            this.progressBar.Location = new System.Drawing.Point(392, 10);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(437, 45);
            this.progressBar.TabIndex = 9;
            // 
            // lblTime
            // 
            this.lblTime.BackColor = System.Drawing.Color.Transparent;
            this.lblTime.Font = new System.Drawing.Font("Consolas", 10F);
            this.lblTime.ForeColor = System.Drawing.Color.Black;
            this.lblTime.Location = new System.Drawing.Point(398, 40);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(60, 20);
            this.lblTime.TabIndex = 1;
            this.lblTime.Text = "00:00";
            // 
            // lblTotal
            // 
            this.lblTotal.BackColor = System.Drawing.Color.Transparent;
            this.lblTotal.Font = new System.Drawing.Font("Consolas", 10F);
            this.lblTotal.ForeColor = System.Drawing.Color.Black;
            this.lblTotal.Location = new System.Drawing.Point(774, 42);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(60, 20);
            this.lblTotal.TabIndex = 0;
            this.lblTotal.Text = "00:00";
            // 
            // lblTimeDisplay
            // 
            this.lblTimeDisplay.BackColor = System.Drawing.Color.Transparent;
            this.lblTimeDisplay.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblTimeDisplay.ForeColor = System.Drawing.Color.Lime;
            this.lblTimeDisplay.Location = new System.Drawing.Point(174, 28);
            this.lblTimeDisplay.Name = "lblTimeDisplay";
            this.lblTimeDisplay.Size = new System.Drawing.Size(96, 21);
            this.lblTimeDisplay.TabIndex = 14;
            this.lblTimeDisplay.Text = "0:00/0:00";
            this.lblTimeDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // preSlider
            // 
            this.preSlider.BackColor = System.Drawing.Color.Black;
            this.preSlider.Location = new System.Drawing.Point(340, 150);
            this.preSlider.Maximum = 12;
            this.preSlider.Minimum = -12;
            this.preSlider.Name = "preSlider";
            this.preSlider.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.preSlider.Size = new System.Drawing.Size(45, 144);
            this.preSlider.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.lblTotal);
            this.panel1.Controls.Add(this.lblTime);
            this.panel1.Controls.Add(this.progressBar);
            this.panel1.Controls.Add(this.btnAbout);
            this.panel1.Controls.Add(this.btnAdd);
            this.panel1.Controls.Add(this.btnRemove);
            this.panel1.Controls.Add(this.btnEditTitle);
            this.panel1.Controls.Add(this.lblTimeDisplay);
            this.panel1.Controls.Add(this.lblBitrate);
            this.panel1.Controls.Add(this.lblFrequency);
            this.panel1.Location = new System.Drawing.Point(0, 504);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(864, 100);
            this.panel1.TabIndex = 18;
            // 
            // btnAbout
            // 
            this.btnAbout.BackgroundImage = global::WinampPlayer.Properties.Resources.rectangle_neumorphic_transparent_glass_button_minimal_button_realistic_shadow_png2;
            this.btnAbout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAbout.FlatAppearance.BorderSize = 0;
            this.btnAbout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbout.Font = new System.Drawing.Font("Consolas", 18F);
            this.btnAbout.Location = new System.Drawing.Point(340, 15);
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.Size = new System.Drawing.Size(45, 45);
            this.btnAbout.TabIndex = 10;
            this.btnAbout.Text = "ⓘ";
            // 
            // btnAdd
            // 
            this.btnAdd.BackgroundImage = global::WinampPlayer.Properties.Resources.rectangle_neumorphic_transparent_glass_button_minimal_button_realistic_shadow_png2;
            this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Consolas", 14F);
            this.btnAdd.Location = new System.Drawing.Point(12, 15);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(45, 45);
            this.btnAdd.TabIndex = 11;
            this.btnAdd.Text = "📁";
            // 
            // btnRemove
            // 
            this.btnRemove.BackgroundImage = global::WinampPlayer.Properties.Resources.rectangle_neumorphic_transparent_glass_button_minimal_button_realistic_shadow_png2;
            this.btnRemove.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRemove.FlatAppearance.BorderSize = 0;
            this.btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemove.Font = new System.Drawing.Font("Consolas", 14F);
            this.btnRemove.Location = new System.Drawing.Point(63, 15);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(45, 45);
            this.btnRemove.TabIndex = 12;
            this.btnRemove.Text = "🗑️";
            // 
            // btnEditTitle
            // 
            this.btnEditTitle.BackgroundImage = global::WinampPlayer.Properties.Resources.rectangle_neumorphic_transparent_glass_button_minimal_button_realistic_shadow_png2;
            this.btnEditTitle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnEditTitle.FlatAppearance.BorderSize = 0;
            this.btnEditTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditTitle.Font = new System.Drawing.Font("Consolas", 14F);
            this.btnEditTitle.Location = new System.Drawing.Point(114, 15);
            this.btnEditTitle.Name = "btnEditTitle";
            this.btnEditTitle.Size = new System.Drawing.Size(45, 45);
            this.btnEditTitle.TabIndex = 13;
            this.btnEditTitle.Text = "✎";
            // 
            // lblBitrate
            // 
            this.lblBitrate.Font = new System.Drawing.Font("Consolas", 8F);
            this.lblBitrate.ForeColor = System.Drawing.Color.Lime;
            this.lblBitrate.Location = new System.Drawing.Point(276, 45);
            this.lblBitrate.Name = "lblBitrate";
            this.lblBitrate.Size = new System.Drawing.Size(100, 15);
            this.lblBitrate.TabIndex = 15;
            this.lblBitrate.Text = "0 kbps";
            this.lblBitrate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFrequency
            // 
            this.lblFrequency.Font = new System.Drawing.Font("Consolas", 8F);
            this.lblFrequency.ForeColor = System.Drawing.Color.Lime;
            this.lblFrequency.Location = new System.Drawing.Point(276, 15);
            this.lblFrequency.Name = "lblFrequency";
            this.lblFrequency.Size = new System.Drawing.Size(150, 14);
            this.lblFrequency.TabIndex = 16;
            this.lblFrequency.Text = "0 kHz";
            this.lblFrequency.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFrequency.Click += new System.EventHandler(this.lblFrequency_Click);
            // 
            // btnNext
            // 
            this.btnNext.BackgroundImage = global::WinampPlayer.Properties.Resources.foni_papik_pro_vgjk_p_kartinki_pryamougolnik_na_prozrachnom_fone_21;
            this.btnNext.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.btnNext.Location = new System.Drawing.Point(216, 300);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(45, 45);
            this.btnNext.TabIndex = 105;
            this.btnNext.Text = "►►";
            // 
            // btnStop
            // 
            this.btnStop.BackgroundImage = global::WinampPlayer.Properties.Resources.foni_papik_pro_vgjk_p_kartinki_pryamougolnik_na_prozrachnom_fone_21;
            this.btnStop.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.btnStop.Location = new System.Drawing.Point(165, 300);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(45, 45);
            this.btnStop.TabIndex = 106;
            this.btnStop.Text = "■";
            // 
            // btnPause
            // 
            this.btnPause.BackgroundImage = global::WinampPlayer.Properties.Resources.foni_papik_pro_vgjk_p_kartinki_pryamougolnik_na_prozrachnom_fone_21;
            this.btnPause.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPause.FlatAppearance.BorderSize = 0;
            this.btnPause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPause.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.btnPause.Location = new System.Drawing.Point(114, 300);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(45, 45);
            this.btnPause.TabIndex = 107;
            this.btnPause.Text = "❚❚";
            // 
            // btnPlay
            // 
            this.btnPlay.BackgroundImage = global::WinampPlayer.Properties.Resources.foni_papik_pro_vgjk_p_kartinki_pryamougolnik_na_prozrachnom_fone_21;
            this.btnPlay.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPlay.FlatAppearance.BorderSize = 0;
            this.btnPlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlay.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.btnPlay.Location = new System.Drawing.Point(63, 300);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(45, 45);
            this.btnPlay.TabIndex = 108;
            this.btnPlay.Text = "►";
            // 
            // btnPrev
            // 
            this.btnPrev.BackgroundImage = global::WinampPlayer.Properties.Resources.foni_papik_pro_vgjk_p_kartinki_pryamougolnik_na_prozrachnom_fone_21;
            this.btnPrev.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPrev.FlatAppearance.BorderSize = 0;
            this.btnPrev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrev.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            this.btnPrev.Location = new System.Drawing.Point(12, 300);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(45, 45);
            this.btnPrev.TabIndex = 109;
            this.btnPrev.Text = "◄◄";
            // 
            // btnShuffle
            // 
            this.btnShuffle.BackgroundImage = global::WinampPlayer.Properties.Resources.foni_papik_pro_vgjk_p_kartinki_pryamougolnik_na_prozrachnom_fone_21;
            this.btnShuffle.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnShuffle.FlatAppearance.BorderSize = 0;
            this.btnShuffle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShuffle.Font = new System.Drawing.Font("Consolas", 14F);
            this.btnShuffle.Location = new System.Drawing.Point(340, 300);
            this.btnShuffle.Name = "btnShuffle";
            this.btnShuffle.Size = new System.Drawing.Size(45, 45);
            this.btnShuffle.TabIndex = 102;
            this.btnShuffle.Text = "🔀";
            // 
            // btnRepeat
            // 
            this.btnRepeat.BackgroundImage = global::WinampPlayer.Properties.Resources.foni_papik_pro_vgjk_p_kartinki_pryamougolnik_na_prozrachnom_fone_21;
            this.btnRepeat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnRepeat.FlatAppearance.BorderSize = 0;
            this.btnRepeat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRepeat.Font = new System.Drawing.Font("Consolas", 14F);
            this.btnRepeat.Location = new System.Drawing.Point(289, 300);
            this.btnRepeat.Name = "btnRepeat";
            this.btnRepeat.Size = new System.Drawing.Size(45, 45);
            this.btnRepeat.TabIndex = 103;
            this.btnRepeat.Text = "🔁";
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.Color.Black;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtSearch.ForeColor = System.Drawing.Color.Lime;
            this.txtSearch.Location = new System.Drawing.Point(34, 476);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(351, 22);
            this.txtSearch.TabIndex = 21;
            // 
            // lblSearch
            // 
            this.lblSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSearch.Font = new System.Drawing.Font("Consolas", 10F);
            this.lblSearch.ForeColor = System.Drawing.Color.Lime;
            this.lblSearch.Location = new System.Drawing.Point(12, 476);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(22, 22);
            this.lblSearch.TabIndex = 104;
            this.lblSearch.Text = "🔍";
            // 
            // albumArtBox
            // 
            this.albumArtBox.Location = new System.Drawing.Point(391, 60);
            this.albumArtBox.Name = "albumArtBox";
            this.albumArtBox.Size = new System.Drawing.Size(438, 438);
            this.albumArtBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.albumArtBox.TabIndex = 101;
            this.albumArtBox.TabStop = false;
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.themesMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 26);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(841, 24);
            this.menuStrip.TabIndex = 99;
            this.menuStrip.Text = "menuStrip";
            // 
            // themesMenuItem
            // 
            this.themesMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.themeDefault,
            this.themeRed,
            this.themeGreen,
            this.themeBlue,
            this.themePurple,
            this.themeOrange,
            this.themeCyan,
            this.themePink});
            this.themesMenuItem.Name = "themesMenuItem";
            this.themesMenuItem.Size = new System.Drawing.Size(64, 20);
            this.themesMenuItem.Text = "THEMES";
            // 
            // themeDefault
            // 
            this.themeDefault.Name = "themeDefault";
            this.themeDefault.Size = new System.Drawing.Size(134, 22);
            this.themeDefault.Text = "STANDARD";
            // 
            // themeRed
            // 
            this.themeRed.Name = "themeRed";
            this.themeRed.Size = new System.Drawing.Size(134, 22);
            this.themeRed.Text = "RED";
            // 
            // themeGreen
            // 
            this.themeGreen.Name = "themeGreen";
            this.themeGreen.Size = new System.Drawing.Size(134, 22);
            this.themeGreen.Text = "GREEN";
            // 
            // themeBlue
            // 
            this.themeBlue.Name = "themeBlue";
            this.themeBlue.Size = new System.Drawing.Size(134, 22);
            this.themeBlue.Text = "BLUE";
            // 
            // themePurple
            // 
            this.themePurple.Name = "themePurple";
            this.themePurple.Size = new System.Drawing.Size(134, 22);
            this.themePurple.Text = "PURPLE";
            // 
            // themeOrange
            // 
            this.themeOrange.Name = "themeOrange";
            this.themeOrange.Size = new System.Drawing.Size(134, 22);
            this.themeOrange.Text = "ORANGE";
            // 
            // themeCyan
            // 
            this.themeCyan.Name = "themeCyan";
            this.themeCyan.Size = new System.Drawing.Size(134, 22);
            this.themeCyan.Text = "CYAN";
            // 
            // themePink
            // 
            this.themePink.Name = "themePink";
            this.themePink.Size = new System.Drawing.Size(134, 22);
            this.themePink.Text = "PINK";
            // 
            // retroTitleBar
            // 
            this.retroTitleBar.BackgroundImage = global::WinampPlayer.Properties.Resources.metro_48;
            this.retroTitleBar.Controls.Add(this.retroCloseButton);
            this.retroTitleBar.Controls.Add(this.retroMinimizeButton);
            this.retroTitleBar.Controls.Add(this.retroTitleLabel);
            this.retroTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.retroTitleBar.Location = new System.Drawing.Point(0, 0);
            this.retroTitleBar.Name = "retroTitleBar";
            this.retroTitleBar.Size = new System.Drawing.Size(841, 26);
            this.retroTitleBar.TabIndex = 110;
            this.retroTitleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.RetroTitleBar_MouseDown);
            // 
            // retroCloseButton
            // 
            this.retroCloseButton.BackColor = System.Drawing.Color.Transparent;
            this.retroCloseButton.BackgroundImage = global::WinampPlayer.Properties.Resources.X;
            this.retroCloseButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.retroCloseButton.FlatAppearance.BorderSize = 0;
            this.retroCloseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.retroCloseButton.ForeColor = System.Drawing.Color.Black;
            this.retroCloseButton.Location = new System.Drawing.Point(817, 3);
            this.retroCloseButton.Name = "retroCloseButton";
            this.retroCloseButton.Size = new System.Drawing.Size(22, 20);
            this.retroCloseButton.TabIndex = 0;
            this.retroCloseButton.UseVisualStyleBackColor = false;
            this.retroCloseButton.Click += new System.EventHandler(this.RetroCloseButton_Click);
            // 
            // retroMinimizeButton
            // 
            this.retroMinimizeButton.BackColor = System.Drawing.Color.Transparent;
            this.retroMinimizeButton.BackgroundImage = global::WinampPlayer.Properties.Resources.hide1;
            this.retroMinimizeButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.retroMinimizeButton.FlatAppearance.BorderSize = 0;
            this.retroMinimizeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.retroMinimizeButton.ForeColor = System.Drawing.Color.Black;
            this.retroMinimizeButton.Location = new System.Drawing.Point(792, 3);
            this.retroMinimizeButton.Name = "retroMinimizeButton";
            this.retroMinimizeButton.Size = new System.Drawing.Size(22, 20);
            this.retroMinimizeButton.TabIndex = 1;
            this.retroMinimizeButton.UseVisualStyleBackColor = false;
            this.retroMinimizeButton.Click += new System.EventHandler(this.RetroMinimizeButton_Click);
            // 
            // retroTitleLabel
            // 
            this.retroTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.retroTitleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.retroTitleLabel.ForeColor = System.Drawing.Color.White;
            this.retroTitleLabel.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.retroTitleLabel.Location = new System.Drawing.Point(6, 4);
            this.retroTitleLabel.Name = "retroTitleLabel";
            this.retroTitleLabel.Size = new System.Drawing.Size(300, 18);
            this.retroTitleLabel.TabIndex = 2;
            this.retroTitleLabel.Text = "RETRO SLOP PLAYER";
            this.retroTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.retroTitleLabel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.RetroTitleBar_MouseDown);
            // 
            // Form1
            // 
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.BackgroundImage = global::WinampPlayer.Properties.Resources._2699559_0f3a81;
            this.ClientSize = new System.Drawing.Size(841, 570);
            this.Controls.Add(this.albumArtBox);
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.btnShuffle);
            this.Controls.Add(this.btnRepeat);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.preSlider);
            this.Controls.Add(this.volumeBar);
            this.Controls.Add(this.playlistBox);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnPause);
            this.Controls.Add(this.btnPlay);
            this.Controls.Add(this.btnPrev);
            this.Controls.Add(this.equalizerPanel);
            this.Controls.Add(this.visualizerPanel);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.retroTitleBar);
            this.Font = new System.Drawing.Font("Consolas", 8F);
            this.ForeColor = System.Drawing.Color.Lime;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RETRO SLOP PLAYER";
            ((System.ComponentModel.ISupportInitialize)(this.volumeBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.progressBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.preSlider)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.albumArtBox)).EndInit();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.retroTitleBar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}