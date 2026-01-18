using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace AnimatedGraphicStudio
{
     //         Боян Ангелов Мирчев 
     //             F113037

    
        // Main form:

       // - менюта и многоезичен интерфейс (.resx)
       // - графика в панел (Paint)
       // - анимация чрез Timer + Invalidate
       // - сериализация на настройки (AppSettings)
    
    public partial class MainForm : Form
    {
        private readonly AppSettings settings;

        private DoubleBufferedPanel panelCanvas = null!;
        private MenuStrip menuMain = null!;
        private ToolStripMenuItem menuFile = null!;
        private ToolStripMenuItem menuOpen = null!;
        private ToolStripMenuItem menuExit = null!;
        private ToolStripMenuItem menuLanguage = null!;
        private ToolStripMenuItem menuLangBg = null!;
        private ToolStripMenuItem menuLangEn = null!;
        private ToolStripMenuItem menuAbout = null!;

        private readonly System.Windows.Forms.Timer animationTimer = new System.Windows.Forms.Timer();
        private readonly AnimationEngine animation = new AnimationEngine();
        private readonly CanvasRenderer renderer = new CanvasRenderer();

        private Image? animatedImage;

        public MainForm(AppSettings settings)
        {
            this.settings = settings;

            InitializeComponent();
            BuildMenu();

            // Зареждане на език от настройки
            LocalizationManager.SetCulture(settings.UiCulture);
            LocalizationManager.ApplyResourcesRecursively(this);

            LoadLastImageIfAny();

            // Таймер
            animationTimer.Interval = Math.Max(10, settings.AnimationIntervalMs);
            animationTimer.Tick += AnimationTimer_Tick;
            if (settings.IsAnimationEnabled)
                animationTimer.Start();
        }

        private void InitializeComponent()
        {
            // Основни настройки на формата
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(900, 600);

            // Платно
            panelCanvas = new DoubleBufferedPanel
            {
                Name = "panelCanvas",
                Dock = DockStyle.Fill
            };
            panelCanvas.Paint += panelCanvas_Paint;

            this.Controls.Add(panelCanvas);
        }

        private void BuildMenu()
        {
            menuMain = new MenuStrip { Name = "menuMain" };

            menuFile = new ToolStripMenuItem { Name = "menuFile" };
            menuOpen = new ToolStripMenuItem { Name = "menuOpen" };
            menuExit = new ToolStripMenuItem { Name = "menuExit" };
            menuAbout = new ToolStripMenuItem { Name = "menuAbout" };

            menuOpen.Click += OpenImage;
            menuExit.Click += (s, e) => Close();
            menuAbout.Click += ShowAbout;

            menuFile.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuOpen,
                new ToolStripSeparator { Name = "sepFile1" },
                menuExit
            });

            menuLanguage = new ToolStripMenuItem { Name = "menuLanguage" };
            menuLangBg = new ToolStripMenuItem { Name = "menuLangBg" };
            menuLangEn = new ToolStripMenuItem { Name = "menuLangEn" };

            menuLangBg.Click += (s, e) => ChangeLanguage("bg-BG");
            menuLangEn.Click += (s, e) => ChangeLanguage("en-US");

            menuLanguage.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuLangBg,
                menuLangEn
            });

            menuMain.Items.AddRange(new ToolStripItem[]
            {
                menuFile,
                menuLanguage,
                menuAbout
            });

            this.MainMenuStrip = menuMain;
            this.Controls.Add(menuMain);
        }

        private void LoadLastImageIfAny()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(settings.LastImagePath) &&
                    System.IO.File.Exists(settings.LastImagePath))
                {
                    animatedImage?.Dispose();
                    animatedImage = Image.FromFile(settings.LastImagePath);
                }
            }
            catch
            {
                // Ако изображението е проблемно 
                animatedImage = null;
            }
        }

        private void AnimationTimer_Tick(object? sender, EventArgs e)
        {
            animation.Step();
            panelCanvas.Invalidate(); // прерисува САМО платното
        }

        private void panelCanvas_Paint(object? sender, PaintEventArgs e)
        {
            renderer.Render(e.Graphics, panelCanvas.ClientRectangle, animatedImage, animation.State);
        }

        private void OpenImage(object? sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.gif",
                Title = "Open image"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    animatedImage?.Dispose();
                    animatedImage = Image.FromFile(ofd.FileName);

                    settings.LastImagePath = ofd.FileName;
                    settings.Save(AppPaths.SettingsFile);

                    panelCanvas.Invalidate();
                }
                catch
                {
                    MessageBox.Show("Cannot load image.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ChangeLanguage(string culture)
        {
            settings.UiCulture = culture;
            settings.Save(AppPaths.SettingsFile);

            LocalizationManager.SetCulture(culture);
            LocalizationManager.ApplyResourcesRecursively(this);

            // Маркирай избрания език
            menuLangBg.Checked = culture.Equals("bg-BG", StringComparison.OrdinalIgnoreCase);
            menuLangEn.Checked = culture.Equals("en-US", StringComparison.OrdinalIgnoreCase);
        }

        private void ShowAbout(object? sender, EventArgs e)
        {
            // Текстът може да се локализира чрез ресурси, но тук е кратко обяснение.
            MessageBox.Show(
                "AnimatedGraphicStudio\nWinForms графика + анимация + многоезичност + XML сериализация\n\n" +
                "Студент: Боян Мирчев\nФак. №: F113037",
                "About",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Правилно освобождаване на ресурси
            animationTimer.Stop();
            animatedImage?.Dispose();
            base.OnFormClosing(e);
        }
    }
}