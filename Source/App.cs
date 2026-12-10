using System.Reflection;
using Autodesk.Revit.UI;
using RevitTools.Framework;
using RevitTools.Tools.AutoFilters;
using RevitTools.Tools.Ceilings;
using RevitTools.Tools.LinkViews;
using RevitTools.Tools.ModifyElements;
using RevitTools.Tools.BulkExport;
using RevitTools.Tools.Dimensioning;
using RevitTools.Tools.ExplodeViews;
using RevitTools.Tools.FiltersLegends.LegendCreator;
using System;
using L = RevitTools.Framework.AppStrings;

namespace RevitTools
{
    public partial class App : IExternalApplication
    {
        // Link Audit and Compare Grids buttons are deactivated on the ribbon (deliberately
        // left in the codebase) — flip to true to bring them back without re-adding code.
        // static readonly (not const): a const would make the `if` below a compile-time
        // constant and the compiler flags its guarded block as unreachable code (CS0162).
        private static readonly bool ShowRetiredSetupTools = false;

        // Shared main-thread reload event for StepFlowWindow's "Reload" action (re-captures a
        // tool's document-derived options). Tool-agnostic, so one instance serves every window.
        internal static Framework.ReloadHandler? ReloadHandler { get; private set; }
        internal static ExternalEvent?                ReloadEvent   { get; private set; }

        internal static Framework.Project.ProjectLibrarySaveHandler? ProjectLibraryHandler { get; private set; }
        internal static ExternalEvent?                ProjectLibraryEvent { get; private set; }

        internal static CeilingGridEventHandler? ProjectHandler   { get; private set; }
        internal static ExternalEvent?           ProjectEvent     { get; private set; }
        internal static CeilingGridEventHandler? ReprojectHandler { get; private set; }
        internal static ExternalEvent?           ReprojectEvent   { get; private set; }
        internal static CeilingHeatmapEventHandler? CeilingHeatmapHandler { get; private set; }
        internal static ExternalEvent?              CeilingHeatmapEvent   { get; private set; }

        // ── Tag Ceilings ────────────────────────────────────────────────────────
        internal static RevitTools.Tools.Ceilings.CeilingTags.CeilingTagEventHandler? CeilingTagHandler { get; private set; }
        internal static ExternalEvent?                                                  CeilingTagEvent   { get; private set; }

        // ── Zones ─────────────────────────────────────────────────────────────
        internal static RevitTools.Tools.Zones.ZoneDiscoverScanHandler? ZoneDiscoverScanHandler { get; private set; }
        internal static ExternalEvent?                                    ZoneDiscoverScanEvent   { get; private set; }
        internal static RevitTools.Tools.Zones.ZoneDiscoverRunHandler?  ZoneDiscoverRunHandler  { get; private set; }
        internal static ExternalEvent?                                    ZoneDiscoverRunEvent    { get; private set; }
        // Opens Zone Discover from inside the Zone Manager (main-thread window setup).
        internal static RevitTools.Tools.Zones.ZoneOpenDiscoverEventHandler? ZoneOpenDiscoverHandler { get; private set; }
        internal static ExternalEvent?                                    ZoneOpenDiscoverEvent   { get; private set; }
        internal static RevitTools.Tools.Zones.ZoneViewsRunHandler?     ZoneViewsRunHandler     { get; private set; }
        internal static ExternalEvent?                                    ZoneViewsRunEvent       { get; private set; }
        internal static RevitTools.Tools.Zones.ZoneSheetsRunHandler?    ZoneSheetsRunHandler    { get; private set; }
        internal static ExternalEvent?                                    ZoneSheetsRunEvent      { get; private set; }
        internal static RevitTools.Tools.Zones.ZoneKeyPlanRunHandler?   ZoneKeyPlanRunHandler   { get; private set; }
        internal static ExternalEvent?                                    ZoneKeyPlanRunEvent     { get; private set; }

        // ── Make Ceiling Grids ──────────────────────────────────────────────────
        internal static MakeCeilingGridsPhase1Handler? MakeCeilingGridsPhase1Handler { get; private set; }
        internal static ExternalEvent?                 MakeCeilingGridsPhase1Event   { get; private set; }
        internal static MakeCeilingGridsRunHandler?    MakeCeilingGridsRunHandler    { get; private set; }
        internal static ExternalEvent?                 MakeCeilingGridsRunEvent      { get; private set; }

        // ── Discover Rules ──────────────────────────────────────────────────────────
        internal static DiscoverEventHandler?     DiscoverHandler     { get; private set; }
        internal static ExternalEvent?            DiscoverEvent       { get; private set; }
        // Opens the Discover window from inside the Auto Filters window (main-thread setup).
        internal static OpenDiscoverEventHandler? OpenDiscoverHandler { get; private set; }
        internal static ExternalEvent?            OpenDiscoverEvent   { get; private set; }

        // ── Auto Filters ────────────────────────────────────────────────────────────
        internal static AutoFiltersEventHandler?              AutoFiltersHandler              { get; private set; }
        internal static ExternalEvent?                        AutoFiltersEvent                { get; private set; }
        internal static LegendCreatorEventHandler?            LegendCreatorHandler            { get; private set; }
        internal static ExternalEvent?                        LegendCreatorEvent              { get; private set; }
        // Read-only probe backing the Legend Creator's smart-filtering preview.
        internal static SmartLegendPreviewEventHandler?       SmartLegendPreviewHandler       { get; private set; }
        internal static ExternalEvent?                        SmartLegendPreviewEvent         { get; private set; }
        // Smart Legend — builds a legend per sheet from what is actually coloured on it.
        internal static RevitTools.Tools.FiltersLegends.SmartLegend.SmartLegendRunHandler? SmartLegendRunHandler { get; private set; }
        internal static ExternalEvent?                        SmartLegendRunEvent             { get; private set; }
        internal static DeleteFiltersEventHandler?            DeleteFiltersHandler            { get; private set; }
        internal static ExternalEvent?                        DeleteFiltersEvent              { get; private set; }
        internal static DeleteFiltersFromProjectEventHandler? DeleteFiltersFromProjectHandler { get; private set; }
        internal static ExternalEvent?                        DeleteFiltersFromProjectEvent   { get; private set; }
        // Opens the Delete-from-Project window from inside the Auto Filters window (main-thread setup).
        internal static OpenDeleteFromProjectEventHandler?    OpenDeleteFromProjectHandler    { get; private set; }
        internal static ExternalEvent?                        OpenDeleteFromProjectEvent      { get; private set; }

        // ── Link Views — Level ──────────────────────────────────────────────────────
        internal static LinkViewsLevelRunHandler?    LinkViewsLevelRunHandler    { get; private set; }
        internal static ExternalEvent?               LinkViewsLevelRunEvent      { get; private set; }

        // ── Bulk Views — By Link (merged into the Bulk Views tool) ──────────────────
        internal static RevitTools.Tools.LinkViews.ViewsByLinkRunHandler? ViewsByLinkRunHandler { get; private set; }
        internal static ExternalEvent?               ViewsByLinkRunEvent         { get; private set; }

        // ── T10 — Scope Boxes ───────────────────────────────────────────────────────
        internal static RevitTools.Tools.ScopeBoxes.ScopeBoxCreatorScanHandler? ScopeBoxCreatorScanHandler { get; private set; }
        internal static ExternalEvent?               ScopeBoxCreatorScanEvent    { get; private set; }
        internal static RevitTools.Tools.ScopeBoxes.ScopeBoxCreatorRunHandler?  ScopeBoxCreatorRunHandler  { get; private set; }
        internal static ExternalEvent?               ScopeBoxCreatorRunEvent     { get; private set; }
        internal static RevitTools.Tools.ScopeBoxes.ScopeBoxManagerScanHandler? ScopeBoxManagerScanHandler { get; private set; }
        internal static ExternalEvent?               ScopeBoxManagerScanEvent    { get; private set; }
        internal static RevitTools.Tools.ScopeBoxes.ScopeBoxManagerRunHandler?  ScopeBoxManagerRunHandler  { get; private set; }
        internal static ExternalEvent?               ScopeBoxManagerRunEvent     { get; private set; }

        // ── Bulk Views by Template ──────────────────────────────────────────────────
        internal static ViewsByTemplateRunHandler?   ViewsByTemplateRunHandler   { get; private set; }
        internal static ExternalEvent?               ViewsByTemplateRunEvent     { get; private set; }

        // ── Bulk Duplicate Views ────────────────────────────────────────────────────
        internal static ViewsBulkDuplicateRunHandler? ViewsBulkDuplicateRunHandler { get; private set; }
        internal static ExternalEvent?                ViewsBulkDuplicateRunEvent   { get; private set; }

        // ── Bulk Rename (Sheets & Views) ─────────────────────────────────────────────
        internal static RevitTools.Tools.LinkViews.BulkRename.BulkRenameRunHandler? BulkRenameRunHandler { get; private set; }
        internal static ExternalEvent?                BulkRenameRunEvent           { get; private set; }

        // ── Replicate Dependent Views ───────────────────────────────────────────────
        internal static ReplicateDependentViewsRunHandler? ReplicateDependentViewsRunHandler { get; private set; }
        internal static ExternalEvent?                     ReplicateDependentViewsRunEvent   { get; private set; }

        // ── T03 — Bulk Export ───────────────────────────────────────────────────────
        internal static BulkExportEventHandler?   BulkExportHandler   { get; private set; }
        internal static ExternalEvent?             BulkExportEvent     { get; private set; }
        internal static RevitTools.Tools.BulkExport.BulkExportPrintSetHandler? BulkExportPrintSetHandler { get; private set; }
        internal static ExternalEvent?             BulkExportPrintSetEvent { get; private set; }
        internal static RevitTools.Tools.BulkExport.ExportSetStoreHandler? BulkExportSetStoreHandler { get; private set; }
        internal static ExternalEvent?             BulkExportSetStoreEvent { get; private set; }
        internal static PrintViewEventHandler?     PrintViewHandler    { get; private set; }
        internal static ExternalEvent?             PrintViewEvent      { get; private set; }

        // ── T05 — Clash (Definitions + Finder & Dimensioning) ───────────────────────
        internal static ClashPickEventHandler?      ClashPickHandler      { get; private set; }
        internal static ExternalEvent?              ClashPickEvent        { get; private set; }
        internal static ClashFinderEventHandler?    ClashFinderHandler    { get; private set; }
        internal static ExternalEvent?              ClashFinderEvent      { get; private set; }
        internal static ClashElevationFinderEventHandler? ClashElevationFinderHandler { get; private set; }
        internal static ExternalEvent?              ClashElevationFinderEvent   { get; private set; }
        internal static RevitTools.Tools.Dimensioning.AutoDimension.SlabPickEventHandler? SlabPickHandler { get; private set; }
        internal static ExternalEvent?              SlabPickEvent         { get; private set; }
        internal static RevitTools.Tools.Dimensioning.AutoDimension.Refine.RefineDimensionsEventHandler? RefineDimensionsHandler { get; private set; }
        internal static ExternalEvent?              RefineDimensionsEvent { get; private set; }

        // ── T06 — Views (Explode 3D View by Trade) ──────────────────────────────────
        internal static ExplodeViewByTradeEventHandler? ExplodeViewByTradeHandler { get; private set; }
        internal static ExternalEvent?                  ExplodeViewByTradeEvent   { get; private set; }

        // ── Testing — Place Dependent Views ─────────────────────────────────────────
        internal static RevitTools.Tools.Sheets.PlaceDependentViews.PlaceDependentViewsEventHandler? PlaceDependentViewsHandler { get; private set; }
        internal static ExternalEvent?             PlaceDependentViewsEvent { get; private set; }

        // ── Testing — Align Sheet Views ─────────────────────────────────────────────
        internal static RevitTools.Tools.Sheets.AlignSheetViews.AlignSheetViewsEventHandler? AlignSheetViewsHandler { get; private set; }
        internal static ExternalEvent?             AlignSheetViewsEvent { get; private set; }

        // ── Testing — Copy Linear Elements ──────────────────────────────────────────
        internal static RevitTools.Tools.CopyFromLink.CopyLinearScanHandler? CopyLinearScanHandler { get; private set; }
        internal static ExternalEvent?             CopyLinearScanEvent  { get; private set; }
        internal static RevitTools.Tools.CopyFromLink.CopyLinearRunHandler?  CopyLinearRunHandler  { get; private set; }
        internal static ExternalEvent?             CopyLinearRunEvent   { get; private set; }

        // ── Testing — Copy Datums from Link ─────────────────────────────────────────
        internal static RevitTools.Tools.CopyFromLink.CopyDatumsRunHandler? CopyDatumsRunHandler { get; private set; }
        internal static ExternalEvent?             CopyDatumsRunEvent   { get; private set; }

        // ── Testing — Copy Elements from Link ───────────────────────────────────────
        internal static RevitTools.Tools.CopyFromLink.CopyFromLinkScanHandler? CopyFromLinkScanHandler { get; private set; }
        internal static ExternalEvent?             CopyFromLinkScanEvent { get; private set; }
        internal static RevitTools.Tools.CopyFromLink.CopyFromLinkRunHandler?  CopyFromLinkRunHandler  { get; private set; }
        internal static ExternalEvent?             CopyFromLinkRunEvent  { get; private set; }

        // ── Upgrade & Link Models ────────────────────────────────────────────────────
        internal static RevitTools.Tools.Setup.UpgradeLinksScanHandler? UpgradeLinksScanHandler { get; private set; }
        internal static ExternalEvent?             UpgradeLinksScanEvent { get; private set; }
        internal static RevitTools.Tools.Setup.UpgradeLinksRunHandler?  UpgradeLinksRunHandler  { get; private set; }
        internal static ExternalEvent?             UpgradeLinksRunEvent  { get; private set; }

        // ── Replace Link ─────────────────────────────────────────────────────────────
        // Its own UpgradeLinksScanHandler INSTANCE (same class, separate object) for the
        // read-only version scan: the handler parks a single OnScanned callback, so sharing one
        // instance with an open Upgrade & Link Models window would let whichever tool scanned
        // last silently swallow the other's result.
        internal static RevitTools.Tools.Setup.UpgradeLinksScanHandler? ReplaceLinkScanHandler { get; private set; }
        internal static ExternalEvent?             ReplaceLinkScanEvent { get; private set; }
        internal static RevitTools.Tools.Setup.ReplaceLinkRunHandler? ReplaceLinkRunHandler { get; private set; }
        internal static ExternalEvent?             ReplaceLinkRunEvent  { get; private set; }

        // ── Setup — Align Coordinates / Compare Grids / Push Coordinates to Links ───
        internal static RevitTools.Tools.Setup.AlignCoordinatesRunHandler? AlignCoordinatesRunHandler { get; private set; }
        internal static ExternalEvent?             AlignCoordinatesRunEvent { get; private set; }
        internal static RevitTools.Tools.Setup.CompareGridsRunHandler?     CompareGridsRunHandler     { get; private set; }
        internal static ExternalEvent?             CompareGridsRunEvent     { get; private set; }
        internal static RevitTools.Tools.Setup.PushCoordinatesToLinksRunHandler? PushCoordinatesRunHandler { get; private set; }
        internal static ExternalEvent?             PushCoordinatesRunEvent  { get; private set; }


        // ── Modify Elements ─────────────────────────────────────────────────────────
        internal static SplitByLevelEventHandler?          SplitByLevelHandler          { get; private set; }
        internal static ExternalEvent?                     SplitByLevelEvent            { get; private set; }
        internal static SplitByGridEventHandler?           SplitByGridHandler           { get; private set; }
        internal static ExternalEvent?                     SplitByGridEvent             { get; private set; }
        internal static SplitByCellEventHandler?           SplitByCellHandler           { get; private set; }
        internal static ExternalEvent?                     SplitByCellEvent             { get; private set; }
        internal static SplitByReferencePlaneEventHandler? SplitByReferencePlaneHandler { get; private set; }
        internal static ExternalEvent?                     SplitByReferencePlaneEvent   { get; private set; }
        internal static SplitByLengthEventHandler?         SplitByLengthHandler         { get; private set; }
        internal static ExternalEvent?                     SplitByLengthEvent           { get; private set; }
        internal static ExtendWallsEventHandler?           ExtendWallsHandler           { get; private set; }
        internal static ExternalEvent?                     ExtendWallsEvent             { get; private set; }

        // Global settings window — singleton, stays open across tool windows
        internal static GlobalSettingsWindow? GlobalSettings { get; set; }

        // Tools Overview window — read-only guide, singleton like GlobalSettings
        internal static Framework.ToolsOverviewWindow? Overview { get; set; }

        // Link Audit window — read-only report, singleton like GlobalSettings/Overview
        internal static Framework.LinkAuditWindow? LinkAudit { get; set; }

        public Result OnStartup(UIControlledApplication application)
        {
            // Load user-facing text for the saved language (English fallback) before any window opens.
            Framework.SettingsMigration.MigrateOnce();
            AppStrings.Load(AppSettings.Instance.Language);

            // Tidy superseded files in %AppData%\RevitTools. Never throws.
            Framework.LegacyFileCleanup.RunOnce();

            // Surface Revit's transaction failures and modal dialogs into the running tool's
            // Output log (and suppress warning dialogs). Both handlers no-op unless a Revit
            // run is active, so non-Revit work is never affected.
            application.ControlledApplication.FailuresProcessing += RevitFailureCapture.OnFailuresProcessing;
            application.DialogBoxShowing                         += RevitFailureCapture.OnDialogBoxShowing;

            ReloadHandler = new Framework.ReloadHandler();
            ReloadEvent   = ExternalEvent.Create(ReloadHandler);

            // Commits trade / legend / clash libraries into the document. Named
            // ProjectLibrary*, not Project*, so it is not mistaken for the Ceiling Grid
            // projection handler below.
            ProjectLibraryHandler = new Framework.Project.ProjectLibrarySaveHandler();
            ProjectLibraryEvent   = ExternalEvent.Create(ProjectLibraryHandler);

            // Each library tells ProjectLibraries how to receive its own section, so the
            // framework type never has to reference the tools' settings classes.
            Framework.Project.ProjectLibraries.Register(
                Framework.Project.ProjectLibraryStore.SectionFilters,
                xml => AutoFiltersSettings.LoadProjectLibrary(xml));
            Framework.Project.ProjectLibraries.Register(
                Framework.Project.ProjectLibraryStore.SectionLegends,
                xml => LegendCreatorSettings.LoadProjectLibrary(xml));
            Framework.Project.ProjectLibraries.Register(
                Framework.Project.ProjectLibraryStore.SectionClash,
                xml => RevitTools.Tools.Dimensioning.ClashDefinitionsSettings.LoadProjectLibrary(xml));
            // Zones hold no %AppData% cache at all, so an empty payload here CLEARS the
            // library rather than meaning "seed me" — that is what stops one project's zones
            // appearing in the next one opened. See ZoneSettings.
            Framework.Project.ProjectLibraries.Register(
                Framework.Project.ProjectLibraryStore.SectionZones,
                xml => Framework.Zones.ZoneSettings.LoadProjectLibrary(xml));

            ProjectHandler   = new CeilingGridEventHandler();
            ProjectEvent     = ExternalEvent.Create(ProjectHandler);
            ReprojectHandler = new CeilingGridEventHandler();
            ReprojectEvent   = ExternalEvent.Create(ReprojectHandler);
            CeilingHeatmapHandler = new CeilingHeatmapEventHandler();
            CeilingHeatmapEvent   = ExternalEvent.Create(CeilingHeatmapHandler);

            // ── Tag Ceilings ──────────────────────────────────────────────────
            CeilingTagHandler = new RevitTools.Tools.Ceilings.CeilingTags.CeilingTagEventHandler();
            CeilingTagEvent   = ExternalEvent.Create(CeilingTagHandler);

            // ── Zone Discover ─────────────────────────────────────────────────
            ZoneDiscoverScanHandler = new RevitTools.Tools.Zones.ZoneDiscoverScanHandler();
            ZoneDiscoverScanEvent   = ExternalEvent.Create(ZoneDiscoverScanHandler);
            ZoneDiscoverRunHandler  = new RevitTools.Tools.Zones.ZoneDiscoverRunHandler();
            ZoneDiscoverRunEvent    = ExternalEvent.Create(ZoneDiscoverRunHandler);
            ZoneOpenDiscoverHandler = new RevitTools.Tools.Zones.ZoneOpenDiscoverEventHandler();
            ZoneOpenDiscoverEvent   = ExternalEvent.Create(ZoneOpenDiscoverHandler);
            ZoneViewsRunHandler     = new RevitTools.Tools.Zones.ZoneViewsRunHandler();
            ZoneViewsRunEvent       = ExternalEvent.Create(ZoneViewsRunHandler);
            ZoneSheetsRunHandler    = new RevitTools.Tools.Zones.ZoneSheetsRunHandler();
            ZoneSheetsRunEvent      = ExternalEvent.Create(ZoneSheetsRunHandler);
            ZoneKeyPlanRunHandler   = new RevitTools.Tools.Zones.ZoneKeyPlanRunHandler();
            ZoneKeyPlanRunEvent     = ExternalEvent.Create(ZoneKeyPlanRunHandler);

            // ── Make Ceiling Grids ────────────────────────────────────────────
            MakeCeilingGridsPhase1Handler = new MakeCeilingGridsPhase1Handler();
            MakeCeilingGridsPhase1Event   = ExternalEvent.Create(MakeCeilingGridsPhase1Handler);
            MakeCeilingGridsRunHandler    = new MakeCeilingGridsRunHandler();
            MakeCeilingGridsRunEvent      = ExternalEvent.Create(MakeCeilingGridsRunHandler);

            // ── Discover Rules ────────────────────────────────────────────────
            DiscoverHandler = new DiscoverEventHandler();
            DiscoverEvent   = ExternalEvent.Create(DiscoverHandler);
            OpenDiscoverHandler = new OpenDiscoverEventHandler();
            OpenDiscoverEvent   = ExternalEvent.Create(OpenDiscoverHandler);

            // ── Auto Filters suite ────────────────────────────────────────────
            AutoFiltersHandler              = new AutoFiltersEventHandler();
            AutoFiltersEvent                = ExternalEvent.Create(AutoFiltersHandler);
            LegendCreatorHandler            = new LegendCreatorEventHandler();
            LegendCreatorEvent              = ExternalEvent.Create(LegendCreatorHandler);
            SmartLegendPreviewHandler       = new SmartLegendPreviewEventHandler();
            SmartLegendPreviewEvent         = ExternalEvent.Create(SmartLegendPreviewHandler);
            SmartLegendRunHandler           = new RevitTools.Tools.FiltersLegends.SmartLegend.SmartLegendRunHandler();
            SmartLegendRunEvent             = ExternalEvent.Create(SmartLegendRunHandler);
            DeleteFiltersHandler            = new DeleteFiltersEventHandler();
            DeleteFiltersEvent              = ExternalEvent.Create(DeleteFiltersHandler);
            DeleteFiltersFromProjectHandler = new DeleteFiltersFromProjectEventHandler();
            DeleteFiltersFromProjectEvent   = ExternalEvent.Create(DeleteFiltersFromProjectHandler);
            OpenDeleteFromProjectHandler    = new OpenDeleteFromProjectEventHandler();
            OpenDeleteFromProjectEvent      = ExternalEvent.Create(OpenDeleteFromProjectHandler);

            // ── Link Views — Level ────────────────────────────────────────────
            LinkViewsLevelRunHandler    = new LinkViewsLevelRunHandler();
            LinkViewsLevelRunEvent      = ExternalEvent.Create(LinkViewsLevelRunHandler);
            ViewsByLinkRunHandler       = new RevitTools.Tools.LinkViews.ViewsByLinkRunHandler();
            ViewsByLinkRunEvent         = ExternalEvent.Create(ViewsByLinkRunHandler);
            ViewsByTemplateRunHandler   = new ViewsByTemplateRunHandler();
            ViewsByTemplateRunEvent     = ExternalEvent.Create(ViewsByTemplateRunHandler);
            ViewsBulkDuplicateRunHandler = new ViewsBulkDuplicateRunHandler();
            ViewsBulkDuplicateRunEvent   = ExternalEvent.Create(ViewsBulkDuplicateRunHandler);
            BulkRenameRunHandler = new RevitTools.Tools.LinkViews.BulkRename.BulkRenameRunHandler();
            BulkRenameRunEvent   = ExternalEvent.Create(BulkRenameRunHandler);

            // ── Replicate Dependent Views ─────────────────────────────────────
            ReplicateDependentViewsRunHandler = new ReplicateDependentViewsRunHandler();
            ReplicateDependentViewsRunEvent   = ExternalEvent.Create(ReplicateDependentViewsRunHandler);

            // ── T10 — Scope Boxes ─────────────────────────────────────────────
            ScopeBoxCreatorScanHandler = new RevitTools.Tools.ScopeBoxes.ScopeBoxCreatorScanHandler();
            ScopeBoxCreatorScanEvent   = ExternalEvent.Create(ScopeBoxCreatorScanHandler);
            ScopeBoxCreatorRunHandler  = new RevitTools.Tools.ScopeBoxes.ScopeBoxCreatorRunHandler();
            ScopeBoxCreatorRunEvent    = ExternalEvent.Create(ScopeBoxCreatorRunHandler);
            ScopeBoxManagerScanHandler = new RevitTools.Tools.ScopeBoxes.ScopeBoxManagerScanHandler();
            ScopeBoxManagerScanEvent   = ExternalEvent.Create(ScopeBoxManagerScanHandler);
            ScopeBoxManagerRunHandler  = new RevitTools.Tools.ScopeBoxes.ScopeBoxManagerRunHandler();
            ScopeBoxManagerRunEvent    = ExternalEvent.Create(ScopeBoxManagerRunHandler);

            // ── Testing — new tools ───────────────────────────────────────────
            BulkExportHandler   = new BulkExportEventHandler();
            BulkExportEvent     = ExternalEvent.Create(BulkExportHandler);
            BulkExportPrintSetHandler = new RevitTools.Tools.BulkExport.BulkExportPrintSetHandler();
            BulkExportPrintSetEvent   = ExternalEvent.Create(BulkExportPrintSetHandler);
            BulkExportSetStoreHandler = new RevitTools.Tools.BulkExport.ExportSetStoreHandler();
            BulkExportSetStoreEvent   = ExternalEvent.Create(BulkExportSetStoreHandler);
            PrintViewHandler    = new PrintViewEventHandler();
            PrintViewEvent      = ExternalEvent.Create(PrintViewHandler);
            ClashPickHandler      = new ClashPickEventHandler();
            ClashPickEvent        = ExternalEvent.Create(ClashPickHandler);
            ClashFinderHandler    = new ClashFinderEventHandler();
            ClashFinderEvent      = ExternalEvent.Create(ClashFinderHandler);
            ClashElevationFinderHandler = new ClashElevationFinderEventHandler();
            ClashElevationFinderEvent   = ExternalEvent.Create(ClashElevationFinderHandler);
            SlabPickHandler       = new RevitTools.Tools.Dimensioning.AutoDimension.SlabPickEventHandler();
            SlabPickEvent         = ExternalEvent.Create(SlabPickHandler);
            RefineDimensionsHandler = new RevitTools.Tools.Dimensioning.AutoDimension.Refine.RefineDimensionsEventHandler();
            RefineDimensionsEvent   = ExternalEvent.Create(RefineDimensionsHandler);

            // ── T06 — Views ───────────────────────────────────────────────────
            ExplodeViewByTradeHandler = new ExplodeViewByTradeEventHandler();
            ExplodeViewByTradeEvent   = ExternalEvent.Create(ExplodeViewByTradeHandler);

            PlaceDependentViewsHandler = new RevitTools.Tools.Sheets.PlaceDependentViews.PlaceDependentViewsEventHandler();
            PlaceDependentViewsEvent   = ExternalEvent.Create(PlaceDependentViewsHandler);
            AlignSheetViewsHandler     = new RevitTools.Tools.Sheets.AlignSheetViews.AlignSheetViewsEventHandler();
            AlignSheetViewsEvent       = ExternalEvent.Create(AlignSheetViewsHandler);
            CopyLinearScanHandler = new RevitTools.Tools.CopyFromLink.CopyLinearScanHandler();
            CopyLinearScanEvent   = ExternalEvent.Create(CopyLinearScanHandler);
            CopyLinearRunHandler  = new RevitTools.Tools.CopyFromLink.CopyLinearRunHandler();
            CopyLinearRunEvent    = ExternalEvent.Create(CopyLinearRunHandler);
            CopyDatumsRunHandler  = new RevitTools.Tools.CopyFromLink.CopyDatumsRunHandler();
            CopyDatumsRunEvent    = ExternalEvent.Create(CopyDatumsRunHandler);
            CopyFromLinkScanHandler = new RevitTools.Tools.CopyFromLink.CopyFromLinkScanHandler();
            CopyFromLinkScanEvent   = ExternalEvent.Create(CopyFromLinkScanHandler);
            CopyFromLinkRunHandler  = new RevitTools.Tools.CopyFromLink.CopyFromLinkRunHandler();
            CopyFromLinkRunEvent    = ExternalEvent.Create(CopyFromLinkRunHandler);

            UpgradeLinksScanHandler = new RevitTools.Tools.Setup.UpgradeLinksScanHandler();
            UpgradeLinksScanEvent   = ExternalEvent.Create(UpgradeLinksScanHandler);
            UpgradeLinksRunHandler  = new RevitTools.Tools.Setup.UpgradeLinksRunHandler();
            UpgradeLinksRunEvent    = ExternalEvent.Create(UpgradeLinksRunHandler);

            ReplaceLinkScanHandler  = new RevitTools.Tools.Setup.UpgradeLinksScanHandler();
            ReplaceLinkScanEvent    = ExternalEvent.Create(ReplaceLinkScanHandler);
            ReplaceLinkRunHandler   = new RevitTools.Tools.Setup.ReplaceLinkRunHandler();
            ReplaceLinkRunEvent     = ExternalEvent.Create(ReplaceLinkRunHandler);

            AlignCoordinatesRunHandler = new RevitTools.Tools.Setup.AlignCoordinatesRunHandler();
            AlignCoordinatesRunEvent   = ExternalEvent.Create(AlignCoordinatesRunHandler);
            CompareGridsRunHandler     = new RevitTools.Tools.Setup.CompareGridsRunHandler();
            CompareGridsRunEvent       = ExternalEvent.Create(CompareGridsRunHandler);
            PushCoordinatesRunHandler  = new RevitTools.Tools.Setup.PushCoordinatesToLinksRunHandler();
            PushCoordinatesRunEvent    = ExternalEvent.Create(PushCoordinatesRunHandler);

            // ── Modify Elements ───────────────────────────────────────────────
            SplitByLevelHandler          = new SplitByLevelEventHandler();
            SplitByLevelEvent            = ExternalEvent.Create(SplitByLevelHandler);
            SplitByGridHandler           = new SplitByGridEventHandler();
            SplitByGridEvent             = ExternalEvent.Create(SplitByGridHandler);
            SplitByCellHandler           = new SplitByCellEventHandler();
            SplitByCellEvent             = ExternalEvent.Create(SplitByCellHandler);
            SplitByReferencePlaneHandler = new SplitByReferencePlaneEventHandler();
            SplitByReferencePlaneEvent   = ExternalEvent.Create(SplitByReferencePlaneHandler);
            SplitByLengthHandler         = new SplitByLengthEventHandler();
            SplitByLengthEvent           = ExternalEvent.Create(SplitByLengthHandler);
            ExtendWallsHandler           = new ExtendWallsEventHandler();
            ExtendWallsEvent             = ExternalEvent.Create(ExtendWallsHandler);

            BuildRibbon(application);

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            application.ControlledApplication.FailuresProcessing -= RevitFailureCapture.OnFailuresProcessing;
            application.DialogBoxShowing                         -= RevitFailureCapture.OnDialogBoxShowing;
            return Result.Succeeded;
        }

        // ── Simple programmatic gear bitmap for the ribbon button ─────────────
        private static System.Windows.Media.Imaging.BitmapSource CreateGlyphBitmap(int size, string glyph)
        {
            var tb = new System.Windows.Controls.TextBlock
            {
                Text       = glyph,
                FontFamily = new System.Windows.Media.FontFamily("Segoe MDL2 Assets"),
                FontSize   = size * 0.72,
                Foreground = System.Windows.Media.Brushes.White,
                Width = size, Height = size,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                VerticalAlignment   = System.Windows.VerticalAlignment.Center,
                TextAlignment       = System.Windows.TextAlignment.Center,
            };
            tb.Measure(new System.Windows.Size(size, size));
            tb.Arrange(new System.Windows.Rect(0, 0, size, size));
            var rtb = new System.Windows.Media.Imaging.RenderTargetBitmap(
                size, size, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
            rtb.Render(tb);
            rtb.Freeze();
            return rtb;
        }
        private static System.Windows.Media.Imaging.BitmapSource CreateGearBitmap(int size)
        {
            // Render the ⚙ glyph from Segoe UI Symbol into a bitmap for the Revit ribbon.
            var tb = new System.Windows.Controls.TextBlock
            {
                Text       = "⚙",
                FontFamily = new System.Windows.Media.FontFamily("Segoe UI Symbol"),
                FontSize   = size * 0.75,
                Foreground = System.Windows.Media.Brushes.White,
                Width      = size, Height = size,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                VerticalAlignment   = System.Windows.VerticalAlignment.Center,
                TextAlignment       = System.Windows.TextAlignment.Center,
            };
            tb.Measure(new System.Windows.Size(size, size));
            tb.Arrange(new System.Windows.Rect(0, 0, size, size));

            var rtb = new System.Windows.Media.Imaging.RenderTargetBitmap(
                size, size, 96, 96,
                System.Windows.Media.PixelFormats.Pbgra32);
            rtb.Render(tb);
            rtb.Freeze();
            return rtb;
        }
    }
}
