using System;
using Autodesk.Revit.UI;
using System.Windows.Media.Imaging;
using RevitTools.Framework;
namespace RevitTools.Tools.Setup.UpgradeLinks { internal static class UpgradeLinksToolDefinition { internal const string Id="LT_UpgradeLinks"; internal const string Command="RevitTools.Commands.UpgradeLinksCommand"; internal static PushButtonData CreateButton(string dll, Func<int,string,BitmapSource> glyph) { string icon=char.ConvertFromUtf32(0xE896); return new PushButtonData(Id,AppStrings.T("ribbon.buttons.upgradeLinks.label"),dll,Command) { ToolTip=AppStrings.T("ribbon.buttons.upgradeLinks.tip"),LargeImage=glyph(32,icon),Image=glyph(16,icon) }; } } }
