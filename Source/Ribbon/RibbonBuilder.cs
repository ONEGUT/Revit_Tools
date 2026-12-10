using System;
using System.Reflection;
using Autodesk.Revit.UI;
using RevitTools.Framework;
using L = RevitTools.Framework.AppStrings;
namespace RevitTools { public partial class App { private static void BuildRibbon(UIControlledApplication application) {
            try { application.CreateRibbonTab("Revit Tools"); } catch (Exception __lex) { DiagnosticsLog.Swallowed("App: create ribbon tab", __lex); }
            var dll = Assembly.GetExecutingAssembly().Location;

            // Local helper — avoids repeating the dll path and namespace prefix on every button.
            PushButtonData Btn(string id, string label, string cmd, string tip, string? glyph = null)
            {
                var d = new PushButtonData(id, label, dll, "RevitTools.Commands." + cmd) { ToolTip = tip };
                if (glyph != null) { d.LargeImage = CreateGlyphBitmap(32, glyph);
                                     d.Image      = CreateGlyphBitmap(16, glyph); }
                return d;
            }

            // Ribbon panels are built in coordination-lifecycle order: Setup (get links in and
            // aligned) → Copy from Link (pull reference geometry into the host) → Modify (prep
            // elements) → Ceilings → Views (build the working-view structure) → Filters &
            // Legends (graphics once views exist) → Dimensioning (the coordination loop) →
            // Sheets (document it) → Export (publish) → Settings → Developer.

            // ── Setup ─────────────────────────────────────────────────────────
            // Upgrade & link models, then align/verify/publish shared coordinates.
            var setupPanel = application.CreateRibbonPanel("Revit Tools", L.T("ribbon.panels.setup"));

            setupPanel.AddItem(Tools.Setup.UpgradeLinks.UpgradeLinksToolDefinition.CreateButton(dll, CreateGlyphBitmap));

            setupPanel.AddItem(Btn(
                "LT_ReplaceLink", L.T("ribbon.buttons.replaceLink.label"), "ReplaceLinkCommand",
                L.T("ribbon.buttons.replaceLink.tip"),
                char.ConvertFromUtf32(0xE8AB)));  // Switch / Replace

            // Link Audit and Compare Grids are deactivated (not deleted) — flip
            // ShowRetiredSetupTools to true to bring them back on the ribbon.
            if (ShowRetiredSetupTools)
            {
                setupPanel.AddItem(Btn(
                    "LT_LinkAudit", L.T("ribbon.buttons.linkAudit.label"), "LinkAuditCommand",
                    L.T("ribbon.buttons.linkAudit.tip"),
                    char.ConvertFromUtf32(0xE9D9)));  // Diagnostic
            }

            setupPanel.AddItem(Btn(
                "LT_AlignCoordinates", L.T("ribbon.buttons.alignCoordinates.label"), "AlignCoordinatesCommand",
                L.T("ribbon.buttons.alignCoordinates.tip"),
                char.ConvertFromUtf32(0xE809)));  // MapPin

            if (ShowRetiredSetupTools)
            {
                setupPanel.AddItem(Btn(
                    "LT_CompareGrids", L.T("ribbon.buttons.compareGrids.label"), "CompareGridsCommand",
                    L.T("ribbon.buttons.compareGrids.tip"),
                    char.ConvertFromUtf32(0xE80A)));  // GridView
            }

            setupPanel.AddItem(Btn(
                "LT_PushCoordinates", L.T("ribbon.buttons.pushCoordinates.label"), "PushCoordinatesToLinksCommand",
                L.T("ribbon.buttons.pushCoordinates.tip"),
                char.ConvertFromUtf32(0xE896)));  // Download / Upgrade

            // ── Copy from Link ────────────────────────────────────────────────
            // Pull reference geometry out of trusted links into the host.
            var copyPanel = application.CreateRibbonPanel("Revit Tools", L.T("ribbon.panels.copyFromLink"));

            copyPanel.AddItem(Btn(
                "LT_CopyDatums", L.T("ribbon.buttons.copyDatums.label"), "CopyDatumsCommand",
                L.T("ribbon.buttons.copyDatums.tip"),
                char.ConvertFromUtf32(0xE80A)));  // GridView

            copyPanel.AddItem(Btn(
                "LT_CopyLinear", L.T("ribbon.buttons.copyLinear.label"), "CopyLinearCommand",
                L.T("ribbon.buttons.copyLinear.tip"),
                char.ConvertFromUtf32(0xE71B)));  // Link

            copyPanel.AddItem(Btn(
                "LT_CopyFromLink", L.T("ribbon.buttons.copyFromLink.label"), "CopyFromLinkCommand",
                L.T("ribbon.buttons.copyFromLink.tip"),
                char.ConvertFromUtf32(0xE8B3)));  // SelectAll

            // ── Modify ────────────────────────────────────────────────────────
            // Pulldown: Split Elements (4 sub-commands)
            // Large:    Extend Walls
            var modifyPanel = application.CreateRibbonPanel("Revit Tools", L.T("ribbon.panels.modify"));

            var splitPulldownData = new PulldownButtonData("LT_SplitElements", L.T("ribbon.buttons.splitElements.label"))
            {
                ToolTip    = L.T("ribbon.buttons.splitElements.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE8C6)),  // Cut
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE8C6)),
            };
            var splitBtn = modifyPanel.AddItem(splitPulldownData) as PulldownButton;

            splitBtn?.AddPushButton(new PushButtonData(
                "LT_SplitByLevel", L.T("ribbon.buttons.splitByLevel.label"), dll, "RevitTools.Commands.SplitByLevelCommand")
            {
                ToolTip    = L.T("ribbon.buttons.splitByLevel.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE8C6)),
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE8C6)),
            });

            splitBtn?.AddPushButton(new PushButtonData(
                "LT_SplitByGrid", L.T("ribbon.buttons.splitByGrid.label"), dll, "RevitTools.Commands.SplitByGridCommand")
            {
                ToolTip    = L.T("ribbon.buttons.splitByGrid.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE80A)),
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE80A)),
            });

            splitBtn?.AddPushButton(new PushButtonData(
                "LT_SplitByReferencePlane", L.T("ribbon.buttons.splitByReferencePlane.label"), dll, "RevitTools.Commands.SplitByReferencePlaneCommand")
            {
                ToolTip    = L.T("ribbon.buttons.splitByReferencePlane.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE8C6)),
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE8C6)),
            });

            splitBtn?.AddPushButton(new PushButtonData(
                "LT_SplitByCell", L.T("ribbon.buttons.splitByCell.label"), dll, "RevitTools.Commands.SplitByCellCommand")
            {
                ToolTip    = L.T("ribbon.buttons.splitByCell.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE80A)),
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE80A)),
            });

            splitBtn?.AddPushButton(new PushButtonData(
                "LT_SplitByLength", L.T("ribbon.buttons.splitByLength.label"), dll, "RevitTools.Commands.SplitByLengthCommand")
            {
                ToolTip    = L.T("ribbon.buttons.splitByLength.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE8C6)),  // Cut
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE8C6)),
            });

            modifyPanel.AddItem(Btn(
                "LT_ExtendWalls", L.T("ribbon.buttons.extendWalls.label"), "ExtendWallsCommand",
                L.T("ribbon.buttons.extendWalls.tip"),
                char.ConvertFromUtf32(0xE898)));  // Up

            // ── Ceilings ──────────────────────────────────────────────────────
            // Large:    Ceiling Heatmap
            // Pulldown: Ceiling Grids → Make / Project / Reproject
            var ceilingsPanel = application.CreateRibbonPanel("Revit Tools", L.T("ribbon.panels.ceilings"));

            ceilingsPanel.AddItem(Btn(
                "LT_CeilingHeatmap", L.T("ribbon.buttons.ceilingHeatmap.label"), "CeilingHeatmapCommand",
                L.T("ribbon.buttons.ceilingHeatmap.tip"),
                char.ConvertFromUtf32(0xE81D)));  // Map

            ceilingsPanel.AddItem(Btn(
                "LT_TagCeilings", L.T("ribbon.buttons.tagCeilings.label"), "TagCeilingsCommand",
                L.T("ribbon.buttons.tagCeilings.tip"),
                char.ConvertFromUtf32(0xE8EC)));  // Tag

            var ceilingGridsPulldown = new PulldownButtonData("LT_CeilingGrids", L.T("ribbon.buttons.ceilingGrids.label"))
            {
                ToolTip    = L.T("ribbon.buttons.ceilingGrids.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE80A)),
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE80A)),
            };

            var ceilingGridsBtn = ceilingsPanel.AddItem(ceilingGridsPulldown) as PulldownButton;

            ceilingGridsBtn?.AddPushButton(new PushButtonData(
                "LT_MakeCeilingGrids", L.T("ribbon.buttons.makeCeilingGrids.label"), dll,
                "RevitTools.Commands.MakeCeilingGridsCommand")
            {
                ToolTip    = L.T("ribbon.buttons.makeCeilingGrids.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE80A)),
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE80A)),
            });

            ceilingGridsBtn?.AddPushButton(new PushButtonData(
                "LT_ProjectCeilingGrids", L.T("ribbon.buttons.projectCeilingGrids.label"), dll,
                "RevitTools.Commands.ProjectedCeilingGridsCommand")
            {
                ToolTip    = L.T("ribbon.buttons.projectCeilingGrids.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE896)),
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE896)),
            });

            ceilingGridsBtn?.AddPushButton(new PushButtonData(
                "LT_ReprojectCeilingGrids", L.T("ribbon.buttons.reprojectCeilingGrids.label"), dll,
                "RevitTools.Commands.ReprojectCeilingGridsCommand")
            {
                ToolTip    = L.T("ribbon.buttons.reprojectCeilingGrids.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE895)),
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE895)),
            });

            // ── Views ─────────────────────────────────────────────────────────
            // Pulldown: Scope Boxes (Creator | Manager) — moved to front, scope boxes
            //           come before the views that use them.
            // Large:    Bulk Views by Level
            // Pulldown: Duplicate Views (Bulk Duplicate | By Template | Dependent)
            // Large:    Explode View by Trade
            var viewsPanel = application.CreateRibbonPanel("Revit Tools", L.T("ribbon.panels.views"));

            // Zones come first: scope boxes and the views built from them both hang off a zone,
            // so the library is authored before anything that consumes it.
            var zonesPulldown = new PulldownButtonData("LT_Zones", L.T("ribbon.buttons.zones.label"))
            {
                ToolTip    = L.T("ribbon.buttons.zones.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE809)),  // MapPin
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE809)),
            };
            var zonesBtn = viewsPanel.AddItem(zonesPulldown) as PulldownButton;

            zonesBtn?.AddPushButton(new PushButtonData(
                "LT_ZoneManager", L.T("ribbon.buttons.zoneManager.label"), dll,
                "RevitTools.Commands.ZoneManagerCommand")
            {
                ToolTip    = L.T("ribbon.buttons.zoneManager.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE809)),
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE809)),
            });

            // Discover Zones deliberately has NO ribbon button — it is opened from the Zone
            // Manager's Discover button, the same way Discover Rules is opened from inside
            // Auto Filters. ZoneDiscoverCommand stays registered as the launcher target.

            zonesBtn?.AddPushButton(new PushButtonData(
                "LT_ZoneViews", L.T("ribbon.buttons.zoneViews.label"), dll,
                "RevitTools.Commands.ZoneViewsCommand")
            {
                ToolTip    = L.T("ribbon.buttons.zoneViews.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE8A9)),  // ViewAll
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE8A9)),
            });

            zonesBtn?.AddPushButton(new PushButtonData(
                "LT_ZoneSheets", L.T("ribbon.buttons.zoneSheets.label"), dll,
                "RevitTools.Commands.ZoneSheetsCommand")
            {
                ToolTip    = L.T("ribbon.buttons.zoneSheets.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE7C3)),  // Page
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE7C3)),
            });

            zonesBtn?.AddPushButton(new PushButtonData(
                "LT_ZoneKeyPlan", L.T("ribbon.buttons.zoneKeyPlan.label"), dll,
                "RevitTools.Commands.ZoneKeyPlanCommand")
            {
                ToolTip    = L.T("ribbon.buttons.zoneKeyPlan.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE81D)),  // Map
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE81D)),
            });

            // Scope Boxes pulldown — Creator now; the Manager joins here when it lands.
            var scopeBoxPulldown = new PulldownButtonData("LT_ScopeBoxes", L.T("ribbon.buttons.scopeBoxes.label"))
            {
                ToolTip    = L.T("ribbon.buttons.scopeBoxes.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE7B8)),  // CubeShape
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE7B8)),
            };
            var scopeBoxBtn = viewsPanel.AddItem(scopeBoxPulldown) as PulldownButton;

            scopeBoxBtn?.AddPushButton(new PushButtonData(
                "LT_ScopeBoxCreator", L.T("ribbon.buttons.scopeBoxCreator.label"), dll, "RevitTools.Commands.ScopeBoxCreatorCommand")
            {
                ToolTip    = L.T("ribbon.buttons.scopeBoxCreator.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE7B8)),
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE7B8)),
            });

            scopeBoxBtn?.AddPushButton(new PushButtonData(
                "LT_ScopeBoxManager", L.T("ribbon.buttons.scopeBoxManager.label"), dll, "RevitTools.Commands.ScopeBoxManagerCommand")
            {
                ToolTip    = L.T("ribbon.buttons.scopeBoxManager.tip"),
                LargeImage = CreateGlyphBitmap(32, char.ConvertFromUtf32(0xE8FD)),  // ListView / manage
                Image      = CreateGlyphBitmap(16, char.ConvertFromUtf32(0xE8FD)),
            });

            viewsPanel.AddItem(Btn(
                "LT_BulkViews", L.T("ribbon.buttons.bulkViews.label"), "BulkViewsCommand",
                L.T("ribbon.buttons.bulkViews.tip"),
                char.ConvertFromUtf32(0xE8A9)));  // ViewAll

            viewsPanel.AddItem(Btn(
                "LT_ExplodeViewByTrade", L.T("ribbon.buttons.explodeViewByTrade.label"), "ExplodeViewByTradeCommand",
                L.T("ribbon.buttons.explodeViewByTrade.tip"),
                char.ConvertFromUtf32(0xE8A9)));  // ViewAll

            // ── Filters & Legends ─────────────────────────────────────────────
            // Auto Filters + Legend Creation. Both open their own configuration windows
            // (Discover, Remove-from-View, Delete-from-Project live inside Auto Filters).
            var filtersPanel = application.CreateRibbonPanel("Revit Tools", L.T("ribbon.panels.filtersLegends"));

            filtersPanel.AddItem(Btn(
                "LT_AutoFilters", L.T("ribbon.buttons.autoFilters.label"), "OpenFiltersSettingsCommand",
                L.T("ribbon.buttons.autoFilters.tip"),
                char.ConvertFromUtf32(0xE71C)));  // Filter

            filtersPanel.AddItem(Btn(
                "LT_LegendSettings", L.T("ribbon.buttons.legendCreation.label"), "OpenLegendSettingsCommand",
                L.T("ribbon.buttons.legendCreation.tip"),
                char.ConvertFromUtf32(0xE713)));  // Settings

            filtersPanel.AddItem(Btn(
                "LT_SmartLegend", L.T("ribbon.buttons.smartLegend.label"), "SmartLegendCommand",
                L.T("ribbon.buttons.smartLegend.tip"),
                char.ConvertFromUtf32(0xE945)));  // Lightning (auto / from the model)

            // ── Dimensioning ──────────────────────────────────────────────────
            var dimensioningPanel = application.CreateRibbonPanel("Revit Tools", L.T("ribbon.panels.dimensioning"));

            dimensioningPanel.AddItem(Btn(
                "LT_ClashDefinitions", L.T("ribbon.buttons.clashDefinitions.label"), "OpenClashDefinitionsCommand",
                L.T("ribbon.buttons.clashDefinitions.tip"),
                char.ConvertFromUtf32(0xE8FD)));  // List

            dimensioningPanel.AddItem(Btn(
                "LT_ClashFinder", L.T("ribbon.buttons.clashFinder.label"), "ClashFinderCommand",
                L.T("ribbon.buttons.clashFinder.tip"),
                char.ConvertFromUtf32(0xE721)));  // Zoom (find)

            dimensioningPanel.AddItem(Btn(
                "LT_ClashElevationFinder", L.T("ribbon.buttons.clashElevationFinder.label"), "ClashElevationFinderCommand",
                L.T("ribbon.buttons.clashElevationFinder.tip"),
                char.ConvertFromUtf32(0xE898)));  // Up (elevation/height)

            dimensioningPanel.AddItem(Btn(
                "LT_RefineDimensions", L.T("ribbon.buttons.refineDimensions.label"), "RefineDimensionsCommand",
                L.T("ribbon.buttons.refineDimensions.tip"),
                char.ConvertFromUtf32(0xE70F)));  // Edit (pencil)

            // ── Sheets ────────────────────────────────────────────────────────
            // Place Dependent Views + Align Sheet Views (promoted from Testing) + Bulk Rename.
            var sheetsPanel = application.CreateRibbonPanel("Revit Tools", L.T("ribbon.panels.sheets"));

            sheetsPanel.AddItem(Btn(
                "LT_PlaceDepViews", L.T("ribbon.buttons.placeDependentViews.label"), "PlaceDependentViewsCommand",
                L.T("ribbon.buttons.placeDependentViews.tip"),
                char.ConvertFromUtf32(0xE7C3)));  // Page

            sheetsPanel.AddItem(Btn(
                "LT_AlignSheetViews", L.T("ribbon.buttons.alignSheetViews.label"), "AlignSheetViewsCommand",
                L.T("ribbon.buttons.alignSheetViews.tip"),
                char.ConvertFromUtf32(0xE744)));  // FullScreen / fit

            sheetsPanel.AddItem(Btn(
                "LT_BulkRename", L.T("ribbon.buttons.bulkRename.label"), "BulkRenameCommand",
                L.T("ribbon.buttons.bulkRename.tip"),
                char.ConvertFromUtf32(0xE8AC)));  // Rename

            // ── Export ────────────────────────────────────────────────────────
            var exportPanel = application.CreateRibbonPanel("Revit Tools", L.T("ribbon.panels.export"));

            exportPanel.AddItem(Btn(
                "LT_BulkExport", L.T("ribbon.buttons.bulkExport.label"), "BulkExportCommand",
                L.T("ribbon.buttons.bulkExport.tip"),
                char.ConvertFromUtf32(0xEDE1)));  // Share / Export

            exportPanel.AddItem(Btn(
                "LT_PrintView", L.T("ribbon.buttons.printView.label"), "PrintViewCommand",
                L.T("ribbon.buttons.printView.tip"),
                char.ConvertFromUtf32(0xE749)));  // Print

            // ── Settings ──────────────────────────────────────────────────────
            var settingsPanel = application.CreateRibbonPanel("Revit Tools", L.T("ribbon.panels.settings"));

            settingsPanel.AddItem(
                new PushButtonData("LT_OpenSettings", L.T("ribbon.buttons.openSettings.label"), dll,
                    "RevitTools.Commands.OpenSettingsCommand")
                {
                    ToolTip    = L.T("ribbon.buttons.openSettings.tip"),
                    LargeImage = CreateGearBitmap(32),
                    Image      = CreateGearBitmap(16),
                });

            settingsPanel.AddItem(Btn(
                "LT_Overview", L.T("ribbon.buttons.overview.label"), "OpenOverviewCommand",
                L.T("ribbon.buttons.overview.tip"),
                char.ConvertFromUtf32(0xE946)));  // Info


} } }
