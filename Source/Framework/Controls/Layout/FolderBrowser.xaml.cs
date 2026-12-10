using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using WinForms = System.Windows.Forms;
using RevitTools.Framework;

namespace RevitTools.Framework.Controls
{
    /// <summary>
    /// Folder-path picker — the directory twin of <see cref="FileBrowser"/>.
    /// Replaces the hand-rolled TextBox + FolderBrowserDialog blocks scattered across
    /// tools (BulkExport, MakeCeilingGrids, Preview) with one themed control.
    ///
    /// API mirrors FileBrowser:
    ///   Label        — optional caption above the field
    ///   Path         — selected folder path (two-way via PathChanged)
    ///   DialogTitle  — text shown at the top of the folder dialog
    ///   event PathChanged(string)
    /// </summary>
    public partial class FolderBrowser : UserControl
    {
        public string Label
        {
            get => _label.Text;
            set
            {
                _label.Text = value;
                _label.Visibility = string.IsNullOrEmpty(value) ? Visibility.Collapsed : Visibility.Visible;
            }
        }

        public string Path
        {
            get => _pathBox.Text;
            set => _pathBox.Text = value ?? "";
        }

        public string DialogTitle { get; set; } = AppStrings.T("controls.inputs.folderBrowser.defaultDialogTitle");

        public event Action<string>? PathChanged;

        /// <summary>Accessible name announced by screen readers when the control receives focus.</summary>
        public string AccessibleName { set => AutomationProperties.SetName(this, value ?? string.Empty); }

        public FolderBrowser()
        {
            InitializeComponent();
            ApplyResourceReferences();
        }

        private void ApplyResourceReferences()
        {
            _pathBox.SetResourceReference(TextBox.BackgroundProperty,     "RevitSelectBg");
            _pathBox.SetResourceReference(TextBox.ForegroundProperty,     "RevitText");
            _pathBox.SetResourceReference(TextBox.BorderBrushProperty,    "RevitBorderMid");
            _pathBox.SetResourceReference(TextBox.CaretBrushProperty,     "RevitText");
            _pathBox.SetResourceReference(TextBox.FontFamilyProperty,     "RevitMonoFont");
            _pathBox.SetResourceReference(TextBox.FontSizeProperty,       "RevitFS_MD");
            _pathBox.SetResourceReference(TextBox.SelectionBrushProperty, "RevitAccent");

            _browseBtn.SetResourceReference(Button.BackgroundProperty,    "RevitRaised");
            _browseBtn.SetResourceReference(Button.BorderBrushProperty,   "RevitBorder");
            _browseBtn.SetResourceReference(Button.ForegroundProperty,    "RevitText");
            _browseBtn.SetResourceReference(Button.FontFamilyProperty,    "RevitUiFont");
            _browseBtn.SetResourceReference(Button.FontSizeProperty,      "RevitFS_MD");
            _browseBtn.SetResourceReference(Button.MinHeightProperty,     "RevitH_BtnMin");
            _browseBtn.Template = ControlStyles.BuildFlatButtonTemplate();

            _label.SetResourceReference(TextBlock.ForegroundProperty, "RevitText");
            _label.SetResourceReference(TextBlock.FontFamilyProperty, "RevitUiFont");
            _label.SetResourceReference(TextBlock.FontSizeProperty,   "RevitFS_MD");
            _label.FontStyle = FontStyles.Italic;
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            using (var dlg = new WinForms.FolderBrowserDialog
            {
                Description         = DialogTitle,
                SelectedPath        = _pathBox.Text,
                ShowNewFolderButton = true,
            })
            {
                if (dlg.ShowDialog() == WinForms.DialogResult.OK)
                {
                    _pathBox.Text = dlg.SelectedPath;
                    PathChanged?.Invoke(dlg.SelectedPath);
                }
            }
        }

        private void PathBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            PathChanged?.Invoke(_pathBox.Text);
        }
    }
}
