using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace RevitTools.Framework
{
    /// <summary>
    /// Shared WPF control style definitions for Revit windows.
    ///
    /// Both StepFlowWindow and GlobalSettingsWindow call InjectInto() with their own
    /// ResourceDictionary. The only per-window difference is scrollbar width — StepFlow
    /// uses 5px (narrow, beside text content) and GlobalSettings uses 8px (wider, beside
    /// the filter rule table).
    /// </summary>
    public static class ControlStyles
    {
        /// <summary>
        /// Injects themed styles for ScrollBar, ComboBox, ComboBoxItem, TextBox,
        /// CheckBox, DatePicker, and DatePickerTextBox into <paramref name="resources"/>.
        /// </summary>
        /// <param name="resources">Target ResourceDictionary (the window's own Resources).</param>
        /// <param name="scrollBarWidth">Scrollbar width in pixels. StepFlow = 5, Settings = 8.</param>
        public static void InjectInto(ResourceDictionary resources, int scrollBarWidth = 5)
        {
            EnsureGlobalScrollBubbling();
            int scaledWidth = (int)Math.Round(scrollBarWidth * AppSettings.Instance.Scale);
            resources[typeof(ScrollBar)]    = ParseStyle(ScrollBarXaml(scaledWidth))!;
            resources[typeof(ComboBox)]     = ParseStyle(ComboBoxXaml)!;
            resources[typeof(ComboBoxItem)] = ParseStyle(ComboBoxItemXaml)!;
            resources[typeof(TextBox)]      = MakeTextBoxStyle();
            resources[typeof(CheckBox)]     = MakeCheckBoxStyle();
            resources[typeof(DatePicker)]   = MakeDatePickerStyle();
            resources[typeof(System.Windows.Controls.Primitives.DatePickerTextBox)]
                                            = ParseStyle(DatePickerTextBoxXaml)!;
        }

        // ─────────────────────────────────────────────────────────────────────
        private static Style? ParseStyle(string xaml)
        {
            var wrapped = $@"<ResourceDictionary
                xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation""
                xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml"">
                {xaml}
            </ResourceDictionary>";
            var dict = (ResourceDictionary)XamlReader.Parse(wrapped);
            foreach (var key in dict.Keys)
                return (Style)dict[key];
            return null;
        }

        // ── ScrollBar — pill thumb, no arrow buttons, both orientations ──────
        private static string ScrollBarXaml(int width) => $@"
<Style TargetType=""{{x:Type ScrollBar}}"">
  <Setter Property=""Background""      Value=""Transparent""/>
  <Setter Property=""BorderThickness"" Value=""0""/>
  <Setter Property=""Width""    Value=""{width}""/>
  <Setter Property=""MinWidth"" Value=""{width}""/>
  <Setter Property=""Template"">
    <Setter.Value>
      <ControlTemplate TargetType=""{{x:Type ScrollBar}}"">
        <Grid Background=""Transparent"" Width=""{width}"">
          <Track Name=""PART_Track"" IsDirectionReversed=""True"">
            <Track.DecreaseRepeatButton>
              <RepeatButton Command=""ScrollBar.LineUpCommand""
                            Background=""Transparent"" BorderThickness=""0""
                            Opacity=""0"" IsTabStop=""False"" Focusable=""False""/>
            </Track.DecreaseRepeatButton>
            <Track.IncreaseRepeatButton>
              <RepeatButton Command=""ScrollBar.LineDownCommand""
                            Background=""Transparent"" BorderThickness=""0""
                            Opacity=""0"" IsTabStop=""False"" Focusable=""False""/>
            </Track.IncreaseRepeatButton>
            <Track.Thumb>
              <Thumb>
                <Thumb.Style>
                  <Style TargetType=""Thumb"">
                    <Setter Property=""Template"">
                      <Setter.Value>
                        <ControlTemplate TargetType=""Thumb"">
                          <Border x:Name=""Bd"" CornerRadius=""3"" Margin=""1,2,1,2""
                                  Background=""{{DynamicResource RevitBorder}}""/>
                          <ControlTemplate.Triggers>
                            <Trigger Property=""IsMouseOver"" Value=""True"">
                              <Setter TargetName=""Bd"" Property=""Background""
                                      Value=""{{DynamicResource RevitAccent}}""/>
                            </Trigger>
                            <Trigger Property=""IsDragging"" Value=""True"">
                              <Setter TargetName=""Bd"" Property=""Background""
                                      Value=""{{DynamicResource RevitAccent}}""/>
                            </Trigger>
                          </ControlTemplate.Triggers>
                        </ControlTemplate>
                      </Setter.Value>
                    </Setter>
                  </Style>
                </Thumb.Style>
              </Thumb>
            </Track.Thumb>
          </Track>
        </Grid>
      </ControlTemplate>
    </Setter.Value>
  </Setter>
  <Style.Triggers>
    <Trigger Property=""Orientation"" Value=""Horizontal"">
      <Setter Property=""Width""    Value=""Auto""/>
      <Setter Property=""MinWidth"" Value=""0""/>
      <Setter Property=""Height""    Value=""8""/>
      <Setter Property=""MinHeight"" Value=""8""/>
      <Setter Property=""Template"">
        <Setter.Value>
          <ControlTemplate TargetType=""{{x:Type ScrollBar}}"">
            <Grid Background=""Transparent"" Height=""8"">
              <Track Name=""PART_Track"" IsDirectionReversed=""False"">
                <Track.DecreaseRepeatButton>
                  <RepeatButton Command=""ScrollBar.LineLeftCommand""
                                Background=""Transparent"" BorderThickness=""0""
                                Opacity=""0"" IsTabStop=""False"" Focusable=""False""/>
                </Track.DecreaseRepeatButton>
                <Track.IncreaseRepeatButton>
                  <RepeatButton Command=""ScrollBar.LineRightCommand""
                                Background=""Transparent"" BorderThickness=""0""
                                Opacity=""0"" IsTabStop=""False"" Focusable=""False""/>
                </Track.IncreaseRepeatButton>
                <Track.Thumb>
                  <Thumb>
                    <Thumb.Style>
                      <Style TargetType=""Thumb"">
                        <Setter Property=""Template"">
                          <Setter.Value>
                            <ControlTemplate TargetType=""Thumb"">
                              <Border x:Name=""Bd"" CornerRadius=""3"" Margin=""2,1,2,1""
                                      Background=""{{DynamicResource RevitBorder}}""/>
                              <ControlTemplate.Triggers>
                                <Trigger Property=""IsMouseOver"" Value=""True"">
                                  <Setter TargetName=""Bd"" Property=""Background""
                                          Value=""{{DynamicResource RevitAccent}}""/>
                                </Trigger>
                                <Trigger Property=""IsDragging"" Value=""True"">
                                  <Setter TargetName=""Bd"" Property=""Background""
                                          Value=""{{DynamicResource RevitAccent}}""/>
                                </Trigger>
                              </ControlTemplate.Triggers>
                            </ControlTemplate>
                          </Setter.Value>
                        </Setter>
                      </Style>
                    </Thumb.Style>
                  </Thumb>
                </Track.Thumb>
              </Track>
            </Grid>
          </ControlTemplate>
        </Setter.Value>
      </Setter>
    </Trigger>
  </Style.Triggers>
</Style>";

        // ── ComboBox — themed dropdown with shadow, slide animation ───────────
        private const string ComboBoxXaml = @"
<Style TargetType=""{x:Type ComboBox}"">
  <Setter Property=""Foreground""      Value=""{DynamicResource RevitText}""/>
  <Setter Property=""Background""      Value=""{DynamicResource RevitSelectBg}""/>
  <Setter Property=""BorderBrush""     Value=""{DynamicResource RevitBorderMid}""/>
  <Setter Property=""BorderThickness"" Value=""1""/>
  <Setter Property=""FontFamily""      Value=""{DynamicResource RevitUiFont}""/>
  <Setter Property=""FontSize""        Value=""{DynamicResource RevitFS_MD}""/>
  <Setter Property=""MinHeight""       Value=""{DynamicResource RevitH_Input}""/>
  <Setter Property=""IsEditable""      Value=""True""/>
  <Setter Property=""IsTextSearchEnabled"" Value=""False""/>
  <Setter Property=""StaysOpenOnEdit"" Value=""True""/>
  <Setter Property=""Template"">
    <Setter.Value>
      <ControlTemplate TargetType=""{x:Type ComboBox}"">
        <Grid>
          <Grid.ColumnDefinitions>
            <ColumnDefinition Width=""*""/>
            <ColumnDefinition Width=""22""/>
          </Grid.ColumnDefinitions>

          <Border x:Name=""Bd"" Grid.ColumnSpan=""2""
                  CornerRadius=""3""
                  Background=""{TemplateBinding Background}""
                  BorderBrush=""{TemplateBinding BorderBrush}""
                  BorderThickness=""{TemplateBinding BorderThickness}""/>

          <TextBox x:Name=""PART_EditableTextBox""
                   Grid.Column=""0""
                   Margin=""1,0,0,0""
                   Padding=""{TemplateBinding Padding}""
                   Background=""Transparent""
                   BorderThickness=""0""
                   Foreground=""{TemplateBinding Foreground}""
                   FontSize=""{TemplateBinding FontSize}""
                   FontFamily=""{TemplateBinding FontFamily}""
                   VerticalContentAlignment=""Center""
                   IsReadOnly=""{Binding IsReadOnly,
                       RelativeSource={RelativeSource TemplatedParent}}"">
            <TextBox.FocusVisualStyle>
              <Style>
                <Setter Property=""Control.Template"">
                  <Setter.Value>
                    <ControlTemplate>
                      <Rectangle StrokeThickness=""1.5""
                                 Stroke=""{DynamicResource RevitAccent}""
                                 SnapsToDevicePixels=""True""/>
                    </ControlTemplate>
                  </Setter.Value>
                </Setter>
              </Style>
            </TextBox.FocusVisualStyle>
          </TextBox>

          <!-- Non-editable display: shows the selected item when IsEditable=False
               (the editable TextBox above is hidden by the IsEditable trigger below). -->
          <ContentPresenter x:Name=""ContentSite""
                            Grid.Column=""0""
                            Margin=""8,0,0,0""
                            Content=""{TemplateBinding SelectionBoxItem}""
                            ContentTemplate=""{TemplateBinding SelectionBoxItemTemplate}""
                            VerticalAlignment=""Center""
                            IsHitTestVisible=""False""
                            Visibility=""Collapsed""
                            TextElement.Foreground=""{TemplateBinding Foreground}""/>

          <ToggleButton x:Name=""PART_ToggleButton""
                        Grid.Column=""1""
                        Focusable=""False""
                        ClickMode=""Press""
                        IsChecked=""{Binding IsDropDownOpen, Mode=TwoWay,
                            RelativeSource={RelativeSource TemplatedParent}}"">
            <ToggleButton.Template>
              <ControlTemplate TargetType=""{x:Type ToggleButton}"">
                <Border Background=""Transparent"">
                  <Path Data=""M 0 0 L 4 4 L 8 0 Z""
                        Fill=""{DynamicResource RevitTextDim}""
                        Width=""8"" Height=""4""
                        HorizontalAlignment=""Center""
                        VerticalAlignment=""Center""/>
                </Border>
              </ControlTemplate>
            </ToggleButton.Template>
          </ToggleButton>

          <Popup x:Name=""PART_Popup""
                 Grid.ColumnSpan=""2""
                 Placement=""Bottom""
                 IsOpen=""{TemplateBinding IsDropDownOpen}""
                 AllowsTransparency=""True""
                 Focusable=""False""
                 PopupAnimation=""Slide"">
            <Border CornerRadius=""3""
                    BorderThickness=""1""
                    Padding=""0,3,0,3""
                    MinWidth=""{Binding ActualWidth,
                        RelativeSource={RelativeSource AncestorType=ComboBox}}""
                    MaxHeight=""{TemplateBinding MaxDropDownHeight}""
                    Background=""{DynamicResource RevitRaised}""
                    BorderBrush=""{DynamicResource RevitBorderMid}"">
              <Border.Effect>
                <DropShadowEffect BlurRadius=""14"" ShadowDepth=""4""
                                  Opacity=""0.4"" Color=""Black""/>
              </Border.Effect>
              <ScrollViewer MaxHeight=""200"" CanContentScroll=""False"">
                <ItemsPresenter/>
              </ScrollViewer>
            </Border>
          </Popup>
        </Grid>
        <ControlTemplate.Triggers>
          <Trigger Property=""IsEditable"" Value=""False"">
            <Setter TargetName=""PART_EditableTextBox"" Property=""Visibility"" Value=""Collapsed""/>
            <Setter TargetName=""ContentSite""          Property=""Visibility"" Value=""Visible""/>
          </Trigger>
          <Trigger Property=""IsMouseOver"" Value=""True"">
            <Setter TargetName=""Bd"" Property=""BorderBrush""
                    Value=""{DynamicResource RevitAccent}""/>
          </Trigger>
          <Trigger Property=""IsKeyboardFocusWithin"" Value=""True"">
            <Setter TargetName=""Bd"" Property=""BorderBrush""
                    Value=""{DynamicResource RevitAccent}""/>
          </Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value>
  </Setter>
</Style>";

        // ── Read-only ComboBox — single-choice picker (no editable text box) ──
        // SingleSelect is a pick-one control, not a free-text combo. The global
        // ComboBox style above forces IsEditable=True, which renders a caret + editable
        // text box. This template shows the selected item as static content with a full-
        // width click target, so it reads as a dropdown, not a text field.
        public static Style BuildReadOnlyComboBoxStyle() => ParseStyle(ReadOnlyComboBoxXaml)!;

        private const string ReadOnlyComboBoxXaml = @"
<Style TargetType=""{x:Type ComboBox}"">
  <Setter Property=""Foreground""      Value=""{DynamicResource RevitText}""/>
  <Setter Property=""Background""      Value=""{DynamicResource RevitSelectBg}""/>
  <Setter Property=""BorderBrush""     Value=""{DynamicResource RevitBorderMid}""/>
  <Setter Property=""BorderThickness"" Value=""1""/>
  <Setter Property=""FontFamily""      Value=""{DynamicResource RevitUiFont}""/>
  <Setter Property=""FontSize""        Value=""{DynamicResource RevitFS_MD}""/>
  <Setter Property=""MinHeight""       Value=""{DynamicResource RevitH_Input}""/>
  <Setter Property=""IsEditable""      Value=""False""/>
  <Setter Property=""IsTextSearchEnabled"" Value=""False""/>
  <Setter Property=""Template"">
    <Setter.Value>
      <ControlTemplate TargetType=""{x:Type ComboBox}"">
        <Grid>
          <Grid.ColumnDefinitions>
            <ColumnDefinition Width=""*""/>
            <ColumnDefinition Width=""22""/>
          </Grid.ColumnDefinitions>

          <Border x:Name=""Bd"" Grid.ColumnSpan=""2""
                  CornerRadius=""3""
                  Background=""{TemplateBinding Background}""
                  BorderBrush=""{TemplateBinding BorderBrush}""
                  BorderThickness=""{TemplateBinding BorderThickness}""/>

          <!-- Full-width invisible click target opens the dropdown -->
          <ToggleButton x:Name=""PART_ToggleButton""
                        Grid.ColumnSpan=""2""
                        Focusable=""False""
                        ClickMode=""Press""
                        IsChecked=""{Binding IsDropDownOpen, Mode=TwoWay,
                            RelativeSource={RelativeSource TemplatedParent}}"">
            <ToggleButton.Template>
              <ControlTemplate TargetType=""{x:Type ToggleButton}"">
                <Border Background=""Transparent""/>
              </ControlTemplate>
            </ToggleButton.Template>
          </ToggleButton>

          <!-- Selected item, static (non-hit-testable so clicks reach the toggle) -->
          <ContentPresenter Grid.Column=""0""
                            Margin=""10,0,0,0""
                            Content=""{TemplateBinding SelectionBoxItem}""
                            ContentTemplate=""{TemplateBinding SelectionBoxItemTemplate}""
                            ContentTemplateSelector=""{TemplateBinding ItemTemplateSelector}""
                            VerticalAlignment=""Center""
                            IsHitTestVisible=""False""
                            TextElement.Foreground=""{TemplateBinding Foreground}""/>

          <Path Grid.Column=""1""
                Data=""M 0 0 L 4 4 L 8 0 Z""
                Fill=""{DynamicResource RevitTextDim}""
                Width=""8"" Height=""4""
                HorizontalAlignment=""Center""
                VerticalAlignment=""Center""
                IsHitTestVisible=""False""/>

          <Popup x:Name=""PART_Popup""
                 Grid.ColumnSpan=""2""
                 Placement=""Bottom""
                 IsOpen=""{TemplateBinding IsDropDownOpen}""
                 AllowsTransparency=""True""
                 Focusable=""False""
                 PopupAnimation=""Slide"">
            <Border CornerRadius=""3""
                    BorderThickness=""1""
                    Padding=""0,3,0,3""
                    MinWidth=""{Binding ActualWidth,
                        RelativeSource={RelativeSource AncestorType=ComboBox}}""
                    MaxHeight=""{TemplateBinding MaxDropDownHeight}""
                    Background=""{DynamicResource RevitRaised}""
                    BorderBrush=""{DynamicResource RevitBorderMid}"">
              <Border.Effect>
                <DropShadowEffect BlurRadius=""14"" ShadowDepth=""4""
                                  Opacity=""0.4"" Color=""Black""/>
              </Border.Effect>
              <ScrollViewer MaxHeight=""200"" CanContentScroll=""False"">
                <ItemsPresenter/>
              </ScrollViewer>
            </Border>
          </Popup>
        </Grid>
        <ControlTemplate.Triggers>
          <Trigger Property=""IsMouseOver"" Value=""True"">
            <Setter TargetName=""Bd"" Property=""BorderBrush""
                    Value=""{DynamicResource RevitAccent}""/>
          </Trigger>
          <Trigger Property=""IsKeyboardFocusWithin"" Value=""True"">
            <Setter TargetName=""Bd"" Property=""BorderBrush""
                    Value=""{DynamicResource RevitAccent}""/>
          </Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value>
  </Setter>
</Style>";

        // ── ComboBoxItem ──────────────────────────────────────────────────────
        private const string ComboBoxItemXaml = @"
<Style TargetType=""{x:Type ComboBoxItem}"">
  <Setter Property=""Foreground""  Value=""{DynamicResource RevitText}""/>
  <Setter Property=""Background""  Value=""Transparent""/>
  <Setter Property=""FontFamily""  Value=""{DynamicResource RevitUiFont}""/>
  <Setter Property=""FontSize""    Value=""{DynamicResource RevitFS_MD}""/>
  <Setter Property=""FocusVisualStyle"">
    <Setter.Value>
      <Style>
        <Setter Property=""Control.Template"">
          <Setter.Value>
            <ControlTemplate>
              <Rectangle StrokeThickness=""1.5""
                         Stroke=""{DynamicResource RevitAccent}""
                         SnapsToDevicePixels=""True""/>
            </ControlTemplate>
          </Setter.Value>
        </Setter>
      </Style>
    </Setter.Value>
  </Setter>
  <Setter Property=""Template"">
    <Setter.Value>
      <ControlTemplate TargetType=""{x:Type ComboBoxItem}"">
        <Border x:Name=""Bd"" Padding=""10,5,10,5""
                BorderThickness=""1""
                BorderBrush=""Transparent""
                Background=""{TemplateBinding Background}"">
          <ContentPresenter VerticalAlignment=""Center""/>
        </Border>
        <ControlTemplate.Triggers>
          <Trigger Property=""IsHighlighted"" Value=""True"">
            <Setter Property=""Background"" Value=""{DynamicResource RevitAccentDim}""/>
          </Trigger>
          <Trigger Property=""IsSelected"" Value=""True"">
            <Setter Property=""Background"" Value=""{DynamicResource RevitAccentDim}""/>
            <Setter Property=""Foreground"" Value=""{DynamicResource RevitAccent}""/>
          </Trigger>
          <Trigger Property=""IsKeyboardFocused"" Value=""True"">
            <Setter TargetName=""Bd"" Property=""BorderBrush""
                    Value=""{DynamicResource RevitAccent}""/>
            <Setter Property=""Background"" Value=""{DynamicResource RevitAccentDim}""/>
          </Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value>
  </Setter>
</Style>";

        // ── TextBox ───────────────────────────────────────────────────────────
        private const string TextBoxXaml = @"
<Style TargetType=""{x:Type TextBox}"">
  <Setter Property=""Background""       Value=""{DynamicResource RevitSelectBg}""/>
  <Setter Property=""Foreground""       Value=""{DynamicResource RevitText}""/>
  <Setter Property=""BorderBrush""      Value=""{DynamicResource RevitBorderMid}""/>
  <Setter Property=""CaretBrush""       Value=""{DynamicResource RevitText}""/>
  <Setter Property=""SelectionBrush""   Value=""{DynamicResource RevitAccent}""/>
  <Setter Property=""FontFamily""       Value=""{DynamicResource RevitUiFont}""/>
  <Setter Property=""FontSize""         Value=""{DynamicResource RevitFS_MD}""/>
  <Setter Property=""VerticalContentAlignment"" Value=""Center""/>
  <Setter Property=""Template"">
    <Setter.Value>
      <ControlTemplate TargetType=""{x:Type TextBox}"">
        <Border x:Name=""Bd""
                Background=""{TemplateBinding Background}""
                BorderBrush=""{TemplateBinding BorderBrush}""
                BorderThickness=""{TemplateBinding BorderThickness}""
                CornerRadius=""3""
                Padding=""{TemplateBinding Padding}"">
          <ScrollViewer x:Name=""PART_ContentHost""
                        Focusable=""False""
                        VerticalAlignment=""Center""
                        HorizontalScrollBarVisibility=""Hidden""
                        VerticalScrollBarVisibility=""Hidden""/>
        </Border>
        <ControlTemplate.Triggers>
          <Trigger Property=""IsMouseOver"" Value=""True"">
            <Setter TargetName=""Bd"" Property=""BorderBrush""
                    Value=""{DynamicResource RevitAccent}""/>
          </Trigger>
          <Trigger Property=""IsKeyboardFocused"" Value=""True"">
            <Setter TargetName=""Bd"" Property=""BorderBrush""
                    Value=""{DynamicResource RevitAccent}""/>
          </Trigger>
          <Trigger Property=""IsEnabled"" Value=""False"">
            <Setter TargetName=""Bd"" Property=""Opacity"" Value=""0.45""/>
          </Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value>
  </Setter>
</Style>";

        private static Style MakeTextBoxStyle() => ParseStyle(TextBoxXaml)!;

        // ── ListBoxItem — themed hover + selection (e.g. TagChipInput popup list) ─
        // Assigned per-ListBox via ItemContainerStyle so it doesn't disturb other lists.
        public static Style BuildListBoxItemStyle() => ParseStyle(ListBoxItemXaml)!;

        private const string ListBoxItemXaml = @"
<Style TargetType=""{x:Type ListBoxItem}"">
  <Setter Property=""Foreground"" Value=""{DynamicResource RevitText}""/>
  <Setter Property=""Background"" Value=""Transparent""/>
  <Setter Property=""FontFamily"" Value=""{DynamicResource RevitUiFont}""/>
  <Setter Property=""FontSize""   Value=""{DynamicResource RevitFS_SM}""/>
  <Setter Property=""Cursor""     Value=""Hand""/>
  <Setter Property=""Template"">
    <Setter.Value>
      <ControlTemplate TargetType=""{x:Type ListBoxItem}"">
        <Border x:Name=""Bd""
                Padding=""8,4,8,4""
                CornerRadius=""3""
                Background=""{TemplateBinding Background}"">
          <ContentPresenter VerticalAlignment=""Center""/>
        </Border>
        <ControlTemplate.Triggers>
          <Trigger Property=""IsMouseOver"" Value=""True"">
            <Setter TargetName=""Bd"" Property=""Background""
                    Value=""{DynamicResource RevitAccentDim}""/>
          </Trigger>
          <Trigger Property=""IsSelected"" Value=""True"">
            <Setter TargetName=""Bd"" Property=""Background""
                    Value=""{DynamicResource RevitAccentDim}""/>
            <Setter Property=""Foreground"" Value=""{DynamicResource RevitAccent}""/>
          </Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value>
  </Setter>
</Style>";

        // ── CheckBox — the standard Revit checkbox ──────────────────────────
        // 13×13 box, RevitRadius_SM corner, RevitBorder stroke.
        // Checked:        RevitAccent fill + RevitKnobOn check glyph.
        // Indeterminate:  RevitAccentDim fill, RevitAccent border + dash.
        // This injected implicit style is the project-wide checkbox visual — never
        // hand-roll a checkbox look-alike; use a plain CheckBox and it picks this up.
        private const string CheckBoxXaml = @"
<Style TargetType=""{x:Type CheckBox}"">
  <Setter Property=""Foreground"" Value=""{DynamicResource RevitText}""/>
  <Setter Property=""FontFamily"" Value=""{DynamicResource RevitUiFont}""/>
  <Setter Property=""FontSize""   Value=""{DynamicResource RevitFS_MD}""/>
  <Setter Property=""Cursor""     Value=""Hand""/>
  <Setter Property=""VerticalContentAlignment"" Value=""Center""/>
  <Setter Property=""Template"">
    <Setter.Value>
      <ControlTemplate TargetType=""{x:Type CheckBox}"">
        <Grid Background=""Transparent"">
          <Grid.ColumnDefinitions>
            <ColumnDefinition Width=""Auto""/>
            <ColumnDefinition Width=""*""/>
          </Grid.ColumnDefinitions>
          <Border x:Name=""Box"" Grid.Column=""0"" Width=""13"" Height=""13""
                  CornerRadius=""{DynamicResource RevitRadius_SM}""
                  Background=""Transparent""
                  BorderBrush=""{DynamicResource RevitBorder}""
                  BorderThickness=""1.2""
                  VerticalAlignment=""Center"">
            <Grid>
              <Path x:Name=""Check"" Data=""M 2.4 5.8 L 4.8 8.2 L 8.8 3.2""
                    Stroke=""{DynamicResource RevitKnobOn}"" StrokeThickness=""1.8""
                    StrokeStartLineCap=""Round"" StrokeEndLineCap=""Round""
                    StrokeLineJoin=""Round"" Visibility=""Collapsed""/>
              <Rectangle x:Name=""Dash"" Width=""6.6"" Height=""2"" RadiusX=""1"" RadiusY=""1""
                         HorizontalAlignment=""Center"" VerticalAlignment=""Center""
                         Fill=""{DynamicResource RevitAccent}"" Visibility=""Collapsed""/>
            </Grid>
          </Border>
          <ContentPresenter x:Name=""Label"" Grid.Column=""1"" Margin=""7,0,0,0""
                            VerticalAlignment=""Center"" RecognizesAccessKey=""True""/>
        </Grid>
        <ControlTemplate.Triggers>
          <Trigger Property=""IsChecked"" Value=""True"">
            <Setter TargetName=""Box"" Property=""Background""
                    Value=""{DynamicResource RevitAccent}""/>
            <Setter TargetName=""Box"" Property=""BorderBrush""
                    Value=""{DynamicResource RevitAccent}""/>
            <Setter TargetName=""Check"" Property=""Visibility"" Value=""Visible""/>
          </Trigger>
          <Trigger Property=""IsChecked"" Value=""{x:Null}"">
            <Setter TargetName=""Box"" Property=""Background""
                    Value=""{DynamicResource RevitAccentDim}""/>
            <Setter TargetName=""Box"" Property=""BorderBrush""
                    Value=""{DynamicResource RevitAccent}""/>
            <Setter TargetName=""Dash"" Property=""Visibility"" Value=""Visible""/>
          </Trigger>
          <MultiTrigger>
            <MultiTrigger.Conditions>
              <Condition Property=""IsMouseOver"" Value=""True""/>
              <Condition Property=""IsChecked"" Value=""False""/>
            </MultiTrigger.Conditions>
            <Setter TargetName=""Box"" Property=""BorderBrush""
                    Value=""{DynamicResource RevitBorderMid}""/>
          </MultiTrigger>
          <Trigger Property=""Content"" Value=""{x:Null}"">
            <Setter TargetName=""Label"" Property=""Visibility"" Value=""Collapsed""/>
          </Trigger>
          <Trigger Property=""IsEnabled"" Value=""False"">
            <Setter Property=""Opacity"" Value=""0.45""/>
          </Trigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value>
  </Setter>
</Style>";

        private static Style MakeCheckBoxStyle() => ParseStyle(CheckBoxXaml)!;

        // ── DatePicker ────────────────────────────────────────────────────────
        private static Style MakeDatePickerStyle()
        {
            var s = new Style(typeof(DatePicker));
            s.Setters.Add(new Setter(DatePicker.BackgroundProperty,  new DynamicResourceExtension("RevitSelectBg")));
            s.Setters.Add(new Setter(DatePicker.ForegroundProperty,  new DynamicResourceExtension("RevitText")));
            s.Setters.Add(new Setter(DatePicker.BorderBrushProperty, new DynamicResourceExtension("RevitBorderMid")));
            s.Setters.Add(new Setter(DatePicker.FontFamilyProperty,  new DynamicResourceExtension("RevitMonoFont")));
            s.Setters.Add(new Setter(DatePicker.FontSizeProperty,    new DynamicResourceExtension("RevitFS_MD")));
            return s;
        }

        // ── Button variant system ─────────────────────────────────────────────

        /// <summary>
        /// Visual role for a Revit button.
        /// Pass to <see cref="BuildButton"/> to get a correctly styled Button without
        /// manually wiring resource references at every call site.
        /// </summary>
        public enum ButtonVariant
        {
            /// <summary>Transparent background, RevitText foreground, RevitBorder border.
            /// Use for toolbar icon buttons and secondary actions.</summary>
            Ghost,

            /// <summary>RevitAccentDim background, RevitAccent border + foreground.
            /// Use for the primary confirm / close action in a footer.</summary>
            Primary,

            /// <summary>Transparent background, RevitRed border + foreground.
            /// Use for destructive actions only: Delete, Discard, Restore Defaults confirm.</summary>
            Danger,
        }

        /// <summary>
        /// Creates a fully configured Revit flat Button — template + color resource references.
        /// Replaces the near-duplicate button factories that previously existed across
        /// GlobalSettingsWindow and StepFlowWindow.
        /// </summary>
        public static Button BuildButton(
            string label,
            ButtonVariant variant = ButtonVariant.Ghost)
        {
            var b = new Button
            {
                Content         = label,
                Cursor          = Cursors.Hand,
                BorderThickness = new Thickness(1),
                Template        = BuildFlatButtonTemplate(),
            };
            b.SetResourceReference(Button.MinHeightProperty,  "RevitH_BtnMin");
            b.SetResourceReference(Button.PaddingProperty,    "RevitTh_BtnPad");
            b.SetResourceReference(Button.FontSizeProperty,   "RevitFS_MD");
            b.SetResourceReference(Button.FontFamilyProperty, "RevitUiFont");

            switch (variant)
            {
                case ButtonVariant.Primary:
                    b.SetResourceReference(Button.BackgroundProperty,  "RevitAccentDim");
                    b.SetResourceReference(Button.BorderBrushProperty, "RevitAccent");
                    b.SetResourceReference(Button.ForegroundProperty,  "RevitAccent");
                    break;
                case ButtonVariant.Danger:
                    b.Background = Brushes.Transparent;
                    b.SetResourceReference(Button.BorderBrushProperty, "RevitRed");
                    b.SetResourceReference(Button.ForegroundProperty,  "RevitRed");
                    break;
                default: // Ghost
                    b.Background = Brushes.Transparent;
                    b.SetResourceReference(Button.BorderBrushProperty, "RevitBorder");
                    b.SetResourceReference(Button.ForegroundProperty,  "RevitText");
                    break;
            }
            return b;
        }

        /// <summary>
        /// Creates a compact Revit flat button — smaller height and tighter padding than
        /// <see cref="BuildButton"/>.  Uses <c>RevitH_BtnSm</c> and <c>RevitTh_BtnSmPad</c>
        /// tokens so the size scales with the active UI size preset.
        /// Default variant is <see cref="ButtonVariant.Ghost"/>.
        /// </summary>
        public static Button BuildSmallButton(
            string label,
            ButtonVariant variant = ButtonVariant.Ghost)
        {
            var b = new Button
            {
                Content         = label,
                Cursor          = Cursors.Hand,
                BorderThickness = new Thickness(1),
                Template        = BuildFlatButtonTemplate(),
            };
            b.SetResourceReference(Button.HeightProperty,     "RevitH_BtnSm");
            b.SetResourceReference(Button.PaddingProperty,    "RevitTh_BtnSmPad");
            b.SetResourceReference(Button.FontSizeProperty,   "RevitFS_SM");
            b.SetResourceReference(Button.FontFamilyProperty, "RevitMonoFont");

            switch (variant)
            {
                case ButtonVariant.Primary:
                    b.SetResourceReference(Button.BackgroundProperty,  "RevitAccentDim");
                    b.SetResourceReference(Button.BorderBrushProperty, "RevitAccent");
                    b.SetResourceReference(Button.ForegroundProperty,  "RevitAccent");
                    break;
                case ButtonVariant.Danger:
                    b.Background = Brushes.Transparent;
                    b.SetResourceReference(Button.BorderBrushProperty, "RevitRed");
                    b.SetResourceReference(Button.ForegroundProperty,  "RevitRed");
                    break;
                default: // Ghost
                    b.Background = Brushes.Transparent;
                    b.SetResourceReference(Button.BorderBrushProperty, "RevitBorder");
                    b.SetResourceReference(Button.ForegroundProperty,  "RevitText");
                    break;
            }
            return b;
        }

        // ── Flat button template — shared by StepFlowWindow and FileBrowser ──
        /// <summary>
        /// Shared ControlTemplate for flat Revit buttons.
        /// Binds Background, BorderBrush, and Padding from the Button; CornerRadius 3;
        /// 0.75 opacity on hover, 0.35 on disabled.
        /// </summary>
        public static ControlTemplate BuildFlatButtonTemplate()
        {
            var t = new ControlTemplate(typeof(Button));
            var b = new FrameworkElementFactory(typeof(Border));
            b.SetBinding(Border.BackgroundProperty,
                new System.Windows.Data.Binding { RelativeSource = new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.TemplatedParent), Path = new PropertyPath(Button.BackgroundProperty) });
            b.SetBinding(Border.BorderBrushProperty,
                new System.Windows.Data.Binding { RelativeSource = new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.TemplatedParent), Path = new PropertyPath(Button.BorderBrushProperty) });
            b.SetBinding(Border.PaddingProperty,
                new System.Windows.Data.Binding { RelativeSource = new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.TemplatedParent), Path = new PropertyPath(Button.PaddingProperty) });
            b.SetValue(Border.BorderThicknessProperty, new Thickness(1));
            b.SetResourceReference(Border.CornerRadiusProperty, "RevitRadius_SM");
            // Explicit transparent fallback ensures hit testing fires across the full button area
            b.SetValue(Panel.BackgroundProperty, Brushes.Transparent);
            var cp = new FrameworkElementFactory(typeof(ContentPresenter));
            cp.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            cp.SetValue(ContentPresenter.VerticalAlignmentProperty,   VerticalAlignment.Center);
            b.AppendChild(cp);
            t.VisualTree = b;
            var hov = new Trigger { Property = Button.IsMouseOverProperty, Value = true };
            hov.Setters.Add(new Setter(UIElement.OpacityProperty, 0.75));
            var dis = new Trigger { Property = Button.IsEnabledProperty,   Value = false };
            dis.Setters.Add(new Setter(UIElement.OpacityProperty, 0.35));
            t.Triggers.Add(hov);
            t.Triggers.Add(dis);
            return t;
        }

        // ── DatePickerTextBox ─────────────────────────────────────────────────
        private const string DatePickerTextBoxXaml = @"
<Style xmlns:p=""clr-namespace:System.Windows.Controls.Primitives;assembly=PresentationFramework""
       TargetType=""{x:Type p:DatePickerTextBox}"">
  <Setter Property=""Background""              Value=""{DynamicResource RevitSelectBg}""/>
  <Setter Property=""Foreground""              Value=""{DynamicResource RevitText}""/>
  <Setter Property=""CaretBrush""              Value=""{DynamicResource RevitText}""/>
  <Setter Property=""SelectionBrush""          Value=""{DynamicResource RevitAccent}""/>
  <Setter Property=""BorderThickness""         Value=""0""/>
  <Setter Property=""Padding""                 Value=""2,0""/>
  <Setter Property=""VerticalContentAlignment"" Value=""Center""/>
  <Setter Property=""Template"">
    <Setter.Value>
      <ControlTemplate TargetType=""{x:Type p:DatePickerTextBox}"">
        <Grid>
          <Border Background=""{DynamicResource RevitSelectBg}"" BorderThickness=""0"">
            <Grid>
              <ContentControl x:Name=""PART_Watermark""
                              Focusable=""False"" IsHitTestVisible=""False"" Opacity=""0.5"">
                <ContentControl.Template>
                  <ControlTemplate TargetType=""{x:Type ContentControl}"">
                    <TextBlock Text=""{TemplateBinding Content}""
                               VerticalAlignment=""Center""
                               Foreground=""{DynamicResource RevitTextDim}""
                               FontFamily=""{DynamicResource RevitMonoFont}""
                               FontSize=""{DynamicResource RevitFS_MD}""
                               Padding=""2,0""/>
                  </ControlTemplate>
                </ContentControl.Template>
              </ContentControl>
              <ScrollViewer x:Name=""PART_ContentHost"" Background=""Transparent""/>
            </Grid>
          </Border>
        </Grid>
        <ControlTemplate.Triggers>
          <Trigger Property=""Text"" Value="""">
            <Setter TargetName=""PART_Watermark"" Property=""Visibility"" Value=""Visible""/>
          </Trigger>
          <Trigger Property=""Text"" Value=""{x:Null}"">
            <Setter TargetName=""PART_Watermark"" Property=""Visibility"" Value=""Visible""/>
          </Trigger>
          <MultiTrigger>
            <MultiTrigger.Conditions>
              <Condition Property=""Text"" Value=""""/>
              <Condition Property=""IsKeyboardFocused"" Value=""False""/>
            </MultiTrigger.Conditions>
            <Setter TargetName=""PART_Watermark"" Property=""Visibility"" Value=""Visible""/>
          </MultiTrigger>
        </ControlTemplate.Triggers>
      </ControlTemplate>
    </Setter.Value>
  </Setter>
</Style>";

    // ── Scroll bubbling ───────────────────────────────────────────────────────
    /// <summary>
    /// No-op retained for source compatibility. Scroll-wheel bubbling at a scroller's limit is now
    /// handled centrally for EVERY ScrollViewer by the <see cref="OnScrollViewerWheel"/> class
    /// handler (see <see cref="EnsureGlobalScrollBubbling"/>), so per-call-site wiring is no longer
    /// needed and only stacked a second, redundant handler on the same scroller. Callers may keep
    /// calling this; new code should not add calls.
    /// </summary>
    public static void WireBubblingScroll(ScrollViewer inner) { /* handled globally — see OnScrollViewerWheel */ }

    /// <summary>
    /// No-op retained for source compatibility. A closed ComboBox is stopped from eating the wheel
    /// (and from passing it to the page) centrally by the <see cref="OnComboWheel"/> class handler,
    /// so per-call-site wiring is no longer needed. New code should not add calls.
    /// </summary>
    public static void WireComboWheelBubbling(ComboBox combo) { /* handled globally — see OnComboWheel */ }

    // ── Global scroll bubbling (auto-wired, no per-call-site needed) ───────────
    private static bool _scrollBubblingRegistered;

    /// <summary>
    /// Marks a ScrollViewer as "self-contained": the wheel scrolls it directly and never
    /// escapes to an outer scroller, regardless of visual-tree topology. Set this on scrollers
    /// hosted in a Popup (dropdown, tag-picker) where popup-by-tree detection can be unreliable
    /// in Revit's WPF hosting — it is the authoritative signal that overrides ancestor checks.
    /// </summary>
    public static readonly DependencyProperty SelfContainedScrollProperty =
        DependencyProperty.RegisterAttached(
            "SelfContainedScroll", typeof(bool), typeof(ControlStyles),
            new PropertyMetadata(false));

    public static void SetSelfContainedScroll(DependencyObject o, bool value) =>
        o.SetValue(SelfContainedScrollProperty, value);

    public static bool GetSelfContainedScroll(DependencyObject o) =>
        (bool)o.GetValue(SelfContainedScrollProperty);

    /// <summary>
    /// Registers AppDomain-wide class handlers (once) so that EVERY ScrollViewer and
    /// ComboBox bubbles the mouse wheel to its parent when it can't scroll further —
    /// without each call site having to call <see cref="WireBubblingScroll"/> /
    /// <see cref="WireComboWheelBubbling"/>. A WPF ScrollViewer (and a closed ComboBox)
    /// marks the wheel event handled even at its scroll limit, which traps the wheel and
    /// prevents the page behind it from scrolling (the "scroll down but not up" bug).
    /// Called from <see cref="InjectInto"/>, so it is live for every Revit window.
    /// </summary>
    internal static void EnsureGlobalScrollBubbling()
    {
        if (_scrollBubblingRegistered) return;
        _scrollBubblingRegistered = true;

        EventManager.RegisterClassHandler(typeof(ScrollViewer),
            UIElement.PreviewMouseWheelEvent,
            new MouseWheelEventHandler(OnScrollViewerWheel), handledEventsToo: false);

        EventManager.RegisterClassHandler(typeof(ComboBox),
            UIElement.PreviewMouseWheelEvent,
            new MouseWheelEventHandler(OnComboWheel), handledEventsToo: false);

        // Every ComboBox: while its dropdown is open, redirect a wheel that Windows delivered to
        // the owner window (rather than the dropdown popup's own hwnd) into the dropdown's
        // scroller, so the open list scrolls BOTH directions. A Popup takes no Win32 activation,
        // so depending on focus and the OS "scroll inactive windows under the cursor" setting the
        // wheel can land on the main window — then the page's asymmetric scrolling takes over and
        // the list scrolls down but not up. Same root cause as the tag-chip popup. Wired once per
        // ComboBox on Loaded; the popup-hwnd delivery path is already handled by OnScrollViewerWheel.
        EventManager.RegisterClassHandler(typeof(ComboBox),
            FrameworkElement.LoadedEvent,
            new RoutedEventHandler(OnComboLoaded));
    }

    private static void OnScrollViewerWheel(object sender, MouseWheelEventArgs e)
    {
        if (e.Handled) return;
        var sv = (ScrollViewer)sender;

        // A scroller that is explicitly tagged self-contained, or detected as living inside a
        // Popup (dropdown / tag-picker / open ComboBox list), scrolls itself and the wheel must
        // NOT escape into the parent window. The tag is authoritative — the tree-walk popup
        // check is unreliable under Revit's WPF hosting, which let the page's scroll position
        // govern the dropdown (the reported "checks the outside before the inside"). We drive the
        // offset directly: manual scrolling is symmetric by construction and consuming the event
        // keeps the page behind the popup from moving.
        if (GetSelfContainedScroll(sv) || IsInsidePopup(sv))
        {
            e.Handled = true;                          // swallow — never reaches the page
            WheelScrollBy(sv, e.Delta);
            return;
        }

        // PreviewMouseWheel tunnels outer→inner, so this fires on every ScrollViewer
        // ancestor. Only the innermost ScrollViewer under the cursor should act — otherwise
        // an outer scroller at its own limit would steal the wheel before the inner one
        // gets to scroll. Let the deeper scroller handle it on its own tunnelling pass.
        if (FindAncestorScrollViewer(e.OriginalSource as DependencyObject) != sv) return;

        bool atTop    = sv.VerticalOffset <= 0;
        bool atBottom = sv.VerticalOffset >= sv.ScrollableHeight - 0.5;
        bool up   = e.Delta > 0;
        bool down = e.Delta < 0;

        // The inner scroller can still move in this direction → let it scroll normally.
        if (!((atTop && up) || (atBottom && down))) return;

        // At the limit → pass the wheel through to the parent scroller / page.
        e.Handled = true;
        (VisualTreeHelper.GetParent(sv) as UIElement)?.RaiseEvent(
            new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
            {
                RoutedEvent = UIElement.MouseWheelEvent,
                Source      = sv,
            });
    }

    private static void OnComboWheel(object sender, MouseWheelEventArgs e)
    {
        if (e.Handled) return;
        var combo = (ComboBox)sender;
        if (combo.IsDropDownOpen) return; // open list scrolls normally

        // A closed ComboBox eats the wheel (and changes its selection) by default —
        // pass it through to the parent so the page scrolls instead.
        e.Handled = true;
        (VisualTreeHelper.GetParent(combo) as UIElement)?.RaiseEvent(
            new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
            {
                RoutedEvent = UIElement.MouseWheelEvent,
                Source      = combo,
            });
    }

    // Marks a ComboBox whose dropdown wheel-redirect has already been wired, so re-raised
    // Loaded events (a control can load more than once) don't attach duplicate handlers.
    private static readonly DependencyProperty ComboWheelWiredProperty =
        DependencyProperty.RegisterAttached(
            "ComboWheelWired", typeof(bool), typeof(ControlStyles),
            new PropertyMetadata(false));

    private static void OnComboLoaded(object sender, RoutedEventArgs e)
    {
        var combo = (ComboBox)sender;
        if ((bool)combo.GetValue(ComboWheelWiredProperty)) return; // wire exactly once
        combo.SetValue(ComboWheelWiredProperty, true);

        // Captured across open/close so the close handler detaches the exact same delegate.
        // The popup/scroller are resolved lazily at wheel time (when the dropdown is open and
        // realized) rather than at open time, which can race the popup's visual-tree build.
        Window? owner = null;
        MouseWheelEventHandler redirect = (ws, we) =>
        {
            if (!combo.IsDropDownOpen) return;
            var popup   = combo.Template?.FindName("PART_Popup", combo) as Popup;
            var content = popup?.Child as FrameworkElement;
            var sv      = content != null ? FindDescendantScrollViewer(content) : null;
            RedirectWheelToPopupScroller(we, content, sv);
        };

        combo.DropDownOpened += (s, _) =>
        {
            owner = Window.GetWindow(combo);
            if (owner == null) return;
            owner.PreviewMouseWheel -= redirect; // avoid a duplicate attach
            owner.PreviewMouseWheel += redirect;
        };

        combo.DropDownClosed += (s, _) =>
        {
            if (owner != null) owner.PreviewMouseWheel -= redirect;
        };
    }

    /// <summary>
    /// Shared owner-window wheel redirect for popups (ComboBox dropdown, tag-chip picker). A Popup
    /// takes no Win32 activation, so depending on focus and the OS "scroll inactive windows under
    /// the cursor" setting, Windows can deliver WM_MOUSEWHEEL to the owner window instead of the
    /// popup's own hwnd — then the popup's self-contained scroller never sees it and the page's
    /// asymmetric scrolling takes over (scrolls down but not up). Call this from a window-level
    /// PreviewMouseWheel handler that is live only while the popup is open: when the cursor is over
    /// <paramref name="content"/>, it drives <paramref name="sv"/> directly (symmetric, unit-correct)
    /// and consumes the event. Returns true if it handled the wheel.
    /// </summary>
    public static bool RedirectWheelToPopupScroller(MouseWheelEventArgs e, FrameworkElement? content, ScrollViewer? sv)
    {
        if (e.Handled || content == null || sv == null || !content.IsMouseOver) return false;
        e.Handled = true;            // never let it reach the page behind the popup
        WheelScrollBy(sv, e.Delta);
        return true;
    }

    /// <summary>
    /// Scrolls <paramref name="sv"/> vertically by a wheel <paramref name="delta"/>, respecting the
    /// scroller's mode: an item-based (logical) scroller — e.g. a ComboBox/ListBox internal viewer
    /// with <c>CanContentScroll=true</c> — measures its offset and extent in ITEMS, while a pixel
    /// scroller measures in DIPs. Treating items as pixels (48 per notch) jumps the whole list from
    /// top to bottom in one notch, so use ~3 items per notch for logical scrollers (matching the OS
    /// default) and ~48px per notch otherwise. Positive delta scrolls up.
    /// </summary>
    private static void WheelScrollBy(ScrollViewer sv, int delta)
    {
        if (sv.ScrollableHeight <= 0) return; // nothing to scroll
        double notches = delta / 120.0;
        double step    = sv.CanContentScroll ? notches * 3.0 : notches * 48.0;
        double target  = sv.VerticalOffset - step;
        sv.ScrollToVerticalOffset(Math.Max(0, Math.Min(sv.ScrollableHeight, target)));
    }

    /// <summary>Depth-first search of the visual tree under <paramref name="root"/> for the first ScrollViewer.</summary>
    private static ScrollViewer? FindDescendantScrollViewer(DependencyObject root)
    {
        if (root is ScrollViewer sv) return sv;
        int count = VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < count; i++)
        {
            var found = FindDescendantScrollViewer(VisualTreeHelper.GetChild(root, i));
            if (found != null) return found;
        }
        return null;
    }

    /// <summary>Walks up the visual tree from <paramref name="start"/> to the nearest ScrollViewer.</summary>
    private static ScrollViewer? FindAncestorScrollViewer(DependencyObject? start)
    {
        for (var node = start; node != null; node = VisualTreeHelper.GetParent(node))
            if (node is ScrollViewer sv) return sv;
        return null;
    }

    /// <summary>
    /// True if <paramref name="element"/> lives inside a Popup. A Popup hosts its content in its
    /// own visual tree rooted at a PopupRoot. We check the hosting PresentationSource's RootVisual
    /// first (robust even when a visual-parent walk is broken mid-tree), then fall back to walking
    /// visual parents to the top. Primarily a backstop — popup scrollers we build also carry the
    /// authoritative <see cref="SelfContainedScrollProperty"/> tag.
    /// </summary>
    private static bool IsInsidePopup(DependencyObject element)
    {
        var root = PresentationSource.FromDependencyObject(element)?.RootVisual;
        if (root != null && root.GetType().Name == "PopupRoot") return true;

        DependencyObject node = element;
        DependencyObject parent;
        while ((parent = VisualTreeHelper.GetParent(node)) != null)
            node = parent;
        return node.GetType().Name == "PopupRoot";
    }

    // ── Floating action pill ────────────────────────────────────────────────
    /// <summary>
    /// Builds a fully-rounded "pill" button (Border-based so the corner radius is
    /// honoured) with a drop shadow, used for the floating bottom-right Create /
    /// Preview actions. <paramref name="primary"/> = accent-filled; otherwise a
    /// neutral surface pill.
    /// </summary>
    public static Border BuildActionPill(string label, bool primary, Action onClick)
    {
        var tb = new TextBlock
        {
            Text                = label,
            VerticalAlignment   = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Center,
            IsHitTestVisible    = false,
        };
        tb.SetResourceReference(TextBlock.FontSizeProperty,   "RevitFS_MD");
        tb.SetResourceReference(TextBlock.FontFamilyProperty, "RevitUiFont");
        tb.SetResourceReference(TextBlock.ForegroundProperty, "RevitAccent");

        var pill = new Border
        {
            Padding         = new Thickness(18, 9, 18, 9),
            BorderThickness = new Thickness(1),
            Cursor          = Cursors.Hand,
            Child           = tb,
            Effect          = new System.Windows.Media.Effects.DropShadowEffect
            {
                BlurRadius = 14, Opacity = 0.32, ShadowDepth = 3, Direction = 270,
            },
        };
        pill.SetResourceReference(Border.CornerRadiusProperty, "RevitRadius_Chip");
        pill.SetResourceReference(Border.BorderBrushProperty,  "RevitAccent");
        pill.SetResourceReference(Border.BackgroundProperty,   primary ? "RevitAccentDim" : "RevitSurface");
        if (!primary)
        {
            pill.SetResourceReference(Border.BorderBrushProperty, "RevitBorder");
            tb.SetResourceReference(TextBlock.ForegroundProperty, "RevitText");
        }

        pill.MouseEnter += (s, e) =>
        {
            pill.SetResourceReference(Border.BackgroundProperty, "RevitAccent");
            tb.SetResourceReference(TextBlock.ForegroundProperty, "RevitKnobOn");
        };
        pill.MouseLeave += (s, e) =>
        {
            pill.SetResourceReference(Border.BackgroundProperty, primary ? "RevitAccentDim" : "RevitSurface");
            tb.SetResourceReference(TextBlock.ForegroundProperty, primary ? "RevitAccent" : "RevitText");
            if (!primary) pill.SetResourceReference(Border.BorderBrushProperty, "RevitBorder");
        };
        pill.MouseLeftButtonUp += (s, e) => { e.Handled = true; onClick(); };
        return pill;
    }

    // ── "Add" ghost pill (floats as last item in a list) ────────────────────
    /// <summary>
    /// Builds a rounded, dashed-feel "＋ Add …" affordance intended to sit as the
    /// final child of a scrolling list panel (trades / rules / legends), replacing
    /// the old sticky bottom bar.
    /// </summary>
    public static Border BuildAddPill(string label, Action onClick)
    {
        var lbl = new TextBlock
        {
            Text                = label,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment   = VerticalAlignment.Center,
            IsHitTestVisible    = false,
        };
        lbl.SetResourceReference(TextBlock.ForegroundProperty, "RevitTextDim");
        lbl.SetResourceReference(TextBlock.FontFamilyProperty, "RevitMonoFont");
        lbl.SetResourceReference(TextBlock.FontSizeProperty,   "RevitFS_SM");

        var border = new Border
        {
            Margin          = new Thickness(4, 6, 4, 6),
            Padding         = new Thickness(10, 7, 10, 7),
            BorderThickness = new Thickness(1),
            Cursor          = Cursors.Hand,
            Background      = Brushes.Transparent,
            Child           = lbl,
        };
        border.SetResourceReference(Border.CornerRadiusProperty, "RevitRadius_Card");
        border.SetResourceReference(Border.BorderBrushProperty,  "RevitBorder");

        border.MouseEnter += (s, e) =>
        {
            border.SetResourceReference(Border.BackgroundProperty,  "RevitAccentDim");
            border.SetResourceReference(Border.BorderBrushProperty, "RevitAccent");
            lbl.SetResourceReference(TextBlock.ForegroundProperty,  "RevitText");
        };
        border.MouseLeave += (s, e) =>
        {
            border.Background = Brushes.Transparent;
            border.SetResourceReference(Border.BorderBrushProperty, "RevitBorder");
            lbl.SetResourceReference(TextBlock.ForegroundProperty,  "RevitTextDim");
        };
        border.MouseLeftButtonUp += (s, e) => { e.Handled = true; onClick(); };
        return border;
    }

    // ── Floating status chip ────────────────────────────────────────────────
    /// <summary>
    /// Builds a rounded surface chip (collapsed by default) wrapping a green,
    /// italic status <see cref="TextBlock"/>. Used in the floating action area so
    /// status messages stay legible over content. Toggle the returned Border's
    /// Visibility and set <paramref name="text"/>.Text to show a message.
    /// </summary>
    public static Border BuildStatusChip(out TextBlock text)
    {
        text = new TextBlock
        {
            Text              = "",
            VerticalAlignment = VerticalAlignment.Center,
            FontStyle         = FontStyles.Italic,
            IsHitTestVisible  = false,
        };
        text.SetResourceReference(TextBlock.FontSizeProperty,   "RevitFS_SM");
        text.SetResourceReference(TextBlock.ForegroundProperty, "RevitGreen");
        text.SetResourceReference(TextBlock.FontFamilyProperty, "RevitMonoFont");

        var chip = new Border
        {
            Padding         = new Thickness(10, 5, 10, 5),
            BorderThickness = new Thickness(1),
            Visibility      = Visibility.Collapsed,
            Child           = text,
            Effect          = new System.Windows.Media.Effects.DropShadowEffect
            {
                BlurRadius = 10, Opacity = 0.25, ShadowDepth = 2, Direction = 270,
            },
        };
        chip.SetResourceReference(Border.CornerRadiusProperty, "RevitRadius_Chip");
        chip.SetResourceReference(Border.BackgroundProperty,   "RevitSurface");
        chip.SetResourceReference(Border.BorderBrushProperty,  "RevitBorder");
        return chip;
    }
}
}
