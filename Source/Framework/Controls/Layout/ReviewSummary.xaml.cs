using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using RevitTools.Framework;

namespace RevitTools.Framework.Controls
{
    /// <summary>
    /// Read-only summary card grid + optional chip row.
    /// Mirrors JS ReviewSummary exactly.
    ///
    /// API:
    ///   SetItems(items, values, chips, note, warning)
    ///     items   — list of (id, label) pairs
    ///     values  — dict of id → display string
    ///     chips   — optional list of chip strings shown below the cards
    ///     note    — optional italic description shown beneath the summary
    ///     warning — optional warning banner shown above the summary
    /// </summary>
    public partial class ReviewSummary : UserControl
    {
        public ReviewSummary() => InitializeComponent();

        /// <summary>Accessible name announced by screen readers when the control receives focus.</summary>
        public string AccessibleName { set => AutomationProperties.SetName(this, value ?? string.Empty); }

        public void SetItems(
            IList<(string id, string label)> items,
            IDictionary<string, string>      values,
            IList<string>?                   chips   = null,
            string?                          note    = null,
            string?                          warning = null)
        {
            _root.Children.Clear();

            // Optional warning banner — sits above the cards.
            if (!string.IsNullOrEmpty(warning))
            {
                var warn = new Border
                {
                    Margin          = new Thickness(0, 0, 0, 8),
                    BorderThickness = new Thickness(1),
                    CornerRadius    = new CornerRadius(3),
                    Padding         = new Thickness(10, 7, 10, 7),
                };
                warn.SetResourceReference(Border.BackgroundProperty,  "RevitRaised");
                warn.SetResourceReference(Border.BorderBrushProperty, "RevitRed");
                var wt = new TextBlock { Text = warning, TextWrapping = TextWrapping.Wrap };
                wt.SetResourceReference(TextBlock.FontSizeProperty,   "RevitFS_SM");
                wt.SetResourceReference(TextBlock.ForegroundProperty, "RevitRed");
                wt.SetResourceReference(TextBlock.FontFamilyProperty, "RevitUiFont");
                warn.Child = wt;
                _root.Children.Add(warn);
            }

            // 2-column card grid
            var grid = new Grid { Margin = new Thickness(0, 0, 0, 0) };
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            grid.ColumnDefinitions.Add(new ColumnDefinition());

            int rows = (int)Math.Ceiling(items.Count / 2.0);
            for (int i = 0; i < rows; i++)
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            for (int i = 0; i < items.Count; i++)
            {
                var (id, label) = items[i];
                values.TryGetValue(id, out var display);

                var card = new Border
                {
                    Margin          = new Thickness(i % 2 == 1 ? 4 : 0, i >= 2 ? 4 : 0, 0, 0),
                    BorderThickness = new Thickness(1),
                    CornerRadius    = new CornerRadius(3),
                    Padding         = new Thickness(10, 7, 10, 7),
                };
                card.SetResourceReference(Border.BackgroundProperty,  "RevitRaised");
                card.SetResourceReference(Border.BorderBrushProperty, "RevitBorder");

                var lbl = new TextBlock
                {
                    Text   = label.ToUpper(),
                    Margin = new Thickness(0, 0, 0, 2),
                };
                lbl.SetResourceReference(TextBlock.FontSizeProperty,   "RevitFS_SM");
                lbl.SetResourceReference(TextBlock.ForegroundProperty, "RevitTextDim");
                lbl.SetResourceReference(TextBlock.FontFamilyProperty,  "RevitUiFont");

                var val = new TextBlock
                {
                    Text         = display ?? AppStrings.T("controls.inputs.reviewSummary.emptyValue"),
                    FontWeight   = FontWeights.Medium,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                };
                val.SetResourceReference(TextBlock.FontSizeProperty,   "RevitFS_MD");
                val.SetResourceReference(TextBlock.ForegroundProperty, "RevitText");
                val.SetResourceReference(TextBlock.FontFamilyProperty,  "RevitMonoFont");

                var sp = new StackPanel();
                sp.Children.Add(lbl);
                sp.Children.Add(val);
                card.Child = sp;

                Grid.SetRow(card, i / 2);
                Grid.SetColumn(card, i % 2);
                grid.Children.Add(card);
            }

            _root.Children.Add(grid);

            // Optional chip row
            if (chips != null && chips.Count > 0)
            {
                var chipBorder = new Border
                {
                    Margin          = new Thickness(0, 6, 0, 0),
                    BorderThickness = new Thickness(1),
                    CornerRadius    = new CornerRadius(3),
                    Padding         = new Thickness(10, 7, 10, 7),
                };
                chipBorder.SetResourceReference(Border.BackgroundProperty,  "RevitRaised");
                chipBorder.SetResourceReference(Border.BorderBrushProperty, "RevitBorder");

                var chipHdr = new TextBlock
                {
                    Text   = AppStrings.T("controls.inputs.reviewSummary.itemsHeader"),
                    
                    Margin = new Thickness(0, 0, 0, 5),
                };
                chipHdr.SetResourceReference(TextBlock.ForegroundProperty, "RevitTextDim");
                chipHdr.SetResourceReference(TextBlock.FontFamilyProperty,  "RevitUiFont");

                var chipWrap = new WrapPanel { Orientation = Orientation.Horizontal };
                foreach (var chip in chips)
                {
                    var tag = new Border
                    {
                        Margin  = new Thickness(0, 0, 4, 4),
                        Padding = new Thickness(6, 1, 6, 1),
                        BorderThickness = new Thickness(1),
                        CornerRadius = new CornerRadius(2),
                    };
                    tag.SetResourceReference(Border.BackgroundProperty,  "RevitSurface");
                    tag.SetResourceReference(Border.BorderBrushProperty, "RevitBorder");

                    var tagText = new TextBlock { Text = chip };
                    tagText.SetResourceReference(TextBlock.FontSizeProperty, "RevitFS_SM");
                    tagText.SetResourceReference(TextBlock.ForegroundProperty, "RevitTextSub");
                    tagText.SetResourceReference(TextBlock.FontFamilyProperty,  "RevitMonoFont");
                    tag.Child = tagText;
                    chipWrap.Children.Add(tag);
                }

                var chipInner = new StackPanel();
                chipInner.Children.Add(chipHdr);
                chipInner.Children.Add(chipWrap);
                chipBorder.Child = chipInner;
                _root.Children.Add(chipBorder);
            }

            // Optional italic note — sits beneath the summary.
            if (!string.IsNullOrEmpty(note))
            {
                var noteTb = new TextBlock
                {
                    Text         = note,
                    TextWrapping = TextWrapping.Wrap,
                    FontStyle    = FontStyles.Italic,
                    Margin       = new Thickness(0, 8, 0, 0),
                };
                noteTb.SetResourceReference(TextBlock.FontSizeProperty,   "RevitFS_SM");
                noteTb.SetResourceReference(TextBlock.ForegroundProperty, "RevitText");
                noteTb.SetResourceReference(TextBlock.FontFamilyProperty, "RevitUiFont");
                _root.Children.Add(noteTb);
            }
        }
    }
}
