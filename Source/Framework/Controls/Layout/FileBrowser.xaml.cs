using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;
using RevitTools.Framework;

namespace RevitTools.Framework.Controls
{
    public partial class FileBrowser : UserControl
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

        public string? Placeholder { get; set; }

        public string Filter      { get; set; } = AppStrings.T("controls.inputs.fileBrowser.defaultFilter");
        public string DialogTitle { get; set; } = AppStrings.T("controls.inputs.fileBrowser.defaultDialogTitle");

        // Recents property kept for API compatibility — silently ignored
        public System.Collections.Generic.IList<string> Recents { set { } }

        public event Action<string>? PathChanged;

        /// <summary>Accessible name announced by screen readers when the control receives focus.</summary>
        public string AccessibleName { set => AutomationProperties.SetName(this, value ?? string.Empty); }

        public FileBrowser()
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
            _browseBtn.Template = BuildFlatButtonTemplate();

            _label.SetResourceReference(TextBlock.ForegroundProperty, "RevitText");
            _label.SetResourceReference(TextBlock.FontFamilyProperty, "RevitUiFont");
            _label.SetResourceReference(TextBlock.FontSizeProperty,   "RevitFS_MD");
            _label.FontStyle = FontStyles.Italic;
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            var ofd = new OpenFileDialog { Title = DialogTitle, Filter = Filter, CheckFileExists = true };
            if (ofd.ShowDialog() == true)
            {
                _pathBox.Text = ofd.FileName;
                PathChanged?.Invoke(ofd.FileName);
            }
        }

        private void PathBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            PathChanged?.Invoke(_pathBox.Text);
        }

        private static ControlTemplate BuildFlatButtonTemplate()
            => ControlStyles.BuildFlatButtonTemplate();
    }
}
