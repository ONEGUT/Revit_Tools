using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using RevitTools.Framework;
using RevitTools.Tools.FiltersLegends.LegendCreator;

namespace RevitTools.Framework.Controls
{
    /// <summary>
    /// Top ribbon of the Legend Creator. Single row:
    ///   [ Legend pill (title, accent-bordered) ] [ ✎ edit btn ] ── spacer (preview centered) ──
    /// Templates have moved to the sidebar in LegendSettingsWindow.
    /// </summary>
    public partial class LegendLayoutBar : UserControl
    {
        public event EventHandler? Changed;

        private LegendLayoutConfig _layout = new LegendLayoutConfig();
        public LegendLayoutConfig Layout
        {
            get => _layout;
            set
            {
                _layout = value ?? new LegendLayoutConfig();
                if (IsLoaded) BuildAll();
            }
        }

        public LegendLayoutBar()
        {
            InitializeComponent();
            Loaded += (s, e) => BuildAll();
        }

        private void BuildAll()
        {
            _outer.SetResourceReference(Border.BackgroundProperty,  "RevitRaised");
            _outer.SetResourceReference(Border.BorderBrushProperty, "RevitBorder");

            _root.Children.Clear();

            // Grid: [Auto legend pill] [Auto edit btn]  (Preview moved to the
            // host window's floating bottom-right pill — no spacer column needed).
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // ── Legend pill ──────────────────────────────────────────────────
            var pill = new Border
            {
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 5, 10, 5),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 4, 0),
            };
            pill.SetResourceReference(Border.CornerRadiusProperty,  "RevitRadius_Chip");
            pill.SetResourceReference(Border.BorderBrushProperty,   "RevitAccent");
            pill.SetResourceReference(Border.BackgroundProperty,    "RevitAccentDim");

            var pillLabel = new TextBlock
            {
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center,
            };
            pillLabel.Text = _layout.Title ?? AppStrings.T("testing.legendCreator.builder.layoutBar.pill.defaultTitle");
            pillLabel.SetResourceReference(TextBlock.FontSizeProperty,   "RevitFS_LG");
            pillLabel.SetResourceReference(TextBlock.ForegroundProperty, "RevitText");
            pillLabel.SetResourceReference(TextBlock.FontFamilyProperty, "RevitUiFont");
            pill.Child = pillLabel;
            Grid.SetColumn(pill, 0);
            grid.Children.Add(pill);

            // ── Edit button (✎) ──────────────────────────────────────────────
            var editBtn = new Border
            {
                CornerRadius = new CornerRadius(3),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(5),
                Cursor = Cursors.Hand,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 4, 0),
            };
            editBtn.SetResourceReference(Border.BorderBrushProperty, "RevitBorder");
            editBtn.SetResourceReference(Border.BackgroundProperty,  "RevitRaised");

            var editGlyph = new TextBlock { Text = "✎", VerticalAlignment = VerticalAlignment.Center };
            editGlyph.SetResourceReference(TextBlock.ForegroundProperty, "RevitText");
            editGlyph.SetResourceReference(TextBlock.FontFamilyProperty, "RevitMonoFont");
            editGlyph.SetResourceReference(TextBlock.FontSizeProperty,   "RevitFS_MD");
            editBtn.Child = editGlyph;

            editBtn.MouseEnter += (s, e) =>
            {
                editBtn.SetResourceReference(Border.BorderBrushProperty, "RevitAccent");
                editBtn.SetResourceReference(Border.BackgroundProperty,  "RevitAccentDim");
            };
            editBtn.MouseLeave += (s, e) =>
            {
                editBtn.SetResourceReference(Border.BorderBrushProperty, "RevitBorder");
                editBtn.SetResourceReference(Border.BackgroundProperty,  "RevitRaised");
            };
            editBtn.MouseLeftButtonUp += (s, e) => ShowEditPopup(editBtn, pillLabel);

            Grid.SetColumn(editBtn, 1);
            grid.Children.Add(editBtn);

            _root.Children.Add(grid);
        }

        // ─────────────────────────────────────────────────────────────────────
        // Edit popup
        // ─────────────────────────────────────────────────────────────────────
        private void ShowEditPopup(UIElement anchor, TextBlock pillLabel)
        {
            var panel = new StackPanel
            {
                Orientation = Orientation.Vertical,
                Margin = new Thickness(8),
                MinWidth = 200,
            };

            var titleLabel = new TextBlock { Text = AppStrings.T("testing.legendCreator.builder.layoutBar.editPopup.titleLabel"), Margin = new Thickness(0, 0, 0, 2) };
            titleLabel.SetResourceReference(TextBlock.ForegroundProperty, "RevitTextSub");
            titleLabel.SetResourceReference(TextBlock.FontFamilyProperty, "RevitMonoFont");
            titleLabel.SetResourceReference(TextBlock.FontSizeProperty,   "RevitFS_SM");
            panel.Children.Add(titleLabel);

            var titleBox = new TextBox
            {
                Text = _layout.Title ?? "",
                Margin = new Thickness(0, 0, 0, 8),
                Padding = new Thickness(6, 4, 6, 4),
                BorderThickness = new Thickness(1),
            };
            titleBox.SetResourceReference(TextBox.ForegroundProperty,    "RevitText");
            titleBox.SetResourceReference(TextBox.FontFamilyProperty,    "RevitUiFont");
            titleBox.SetResourceReference(TextBox.FontSizeProperty,      "RevitFS_MD");
            titleBox.SetResourceReference(TextBox.BorderBrushProperty,   "RevitBorder");
            titleBox.SetResourceReference(TextBox.BackgroundProperty,    "RevitSelectBg");
            titleBox.SetResourceReference(TextBox.CaretBrushProperty,    "RevitText");
            panel.Children.Add(titleBox);

            var subLabel = new TextBlock { Text = AppStrings.T("testing.legendCreator.builder.layoutBar.editPopup.subtitleLabel"), Margin = new Thickness(0, 0, 0, 2) };
            subLabel.SetResourceReference(TextBlock.ForegroundProperty, "RevitTextSub");
            subLabel.SetResourceReference(TextBlock.FontFamilyProperty, "RevitMonoFont");
            subLabel.SetResourceReference(TextBlock.FontSizeProperty,   "RevitFS_SM");
            panel.Children.Add(subLabel);

            var subBox = new TextBox
            {
                Text = _layout.Subtitle ?? "",
                Margin = new Thickness(0, 0, 0, 10),
                Padding = new Thickness(6, 4, 6, 4),
                BorderThickness = new Thickness(1),
            };
            subBox.SetResourceReference(TextBox.ForegroundProperty,    "RevitText");
            subBox.SetResourceReference(TextBox.FontFamilyProperty,    "RevitUiFont");
            subBox.SetResourceReference(TextBox.FontSizeProperty,      "RevitFS_MD");
            subBox.SetResourceReference(TextBox.BorderBrushProperty,   "RevitBorder");
            subBox.SetResourceReference(TextBox.BackgroundProperty,    "RevitSelectBg");
            subBox.SetResourceReference(TextBox.CaretBrushProperty,    "RevitText");
            panel.Children.Add(subBox);

            var popup = new Popup
            {
                PlacementTarget    = anchor,
                Placement          = PlacementMode.Bottom,
                StaysOpen          = true,   // StaysOpen=false crashes Revit (see CLAUDE.md)
                AllowsTransparency = false,
            };

            var saveBtn = ControlStyles.BuildButton(AppStrings.T("testing.legendCreator.builder.layoutBar.editPopup.save"), ControlStyles.ButtonVariant.Primary);
            saveBtn.Click += (s, e) =>
            {
                _layout.Title    = titleBox.Text.Trim();
                _layout.Subtitle = subBox.Text.Trim();
                pillLabel.Text   = _layout.Title;
                popup.IsOpen     = false;
                Changed?.Invoke(this, EventArgs.Empty);
            };
            panel.Children.Add(saveBtn);

            var outerBorder = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(4),
                Child = panel,
            };
            outerBorder.SetResourceReference(Border.BorderBrushProperty, "RevitBorder");
            outerBorder.SetResourceReference(Border.BackgroundProperty,  "RevitRaised");

            popup.Child = outerBorder;

            // Click-off dismiss without StaysOpen=false (which crashes Revit): while open,
            // watch for a mouse-down in the owning window outside the popup content and close.
            // The popup hosts its own hwnd, so its own clicks never tunnel through the window.
            var owner = Window.GetWindow(this);
            if (owner != null)
            {
                MouseButtonEventHandler outsideClick = (s, e) =>
                {
                    if (popup.IsOpen && !outerBorder.IsMouseOver) popup.IsOpen = false;
                };
                popup.Opened += (s, e) => owner.AddHandler(PreviewMouseDownEvent, outsideClick, true);
                popup.Closed += (s, e) => owner.RemoveHandler(PreviewMouseDownEvent, outsideClick);
            }

            popup.IsOpen = true;
        }
    }
}
