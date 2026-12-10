using System;
using Autodesk.Revit.UI;
using RevitTools.Commands;
using RevitTools.Framework;

namespace RevitTools.Tools.AutoFilters
{
    /// <summary>
    /// Opens the Delete Filters from Project window from inside the Auto Filters window (its
    /// toolbar "Delete from Project" button). The window setup enumerates the project's filters on
    /// Revit's main thread, so the request is marshalled here via an ExternalEvent and delegated to
    /// the shared <see cref="DeleteFiltersFromProjectLaunchCommand.Open"/> launcher.
    /// </summary>
    public class OpenDeleteFromProjectEventHandler : IExternalEventHandler
    {
        public string GetName() => "RevitTools.Tools.AutoFilters.OpenDeleteFromProjectEventHandler";

        public void Execute(UIApplication app)
        {
            try
            {
                DeleteFiltersFromProjectLaunchCommand.Open(app);
            }
            catch (Exception ex)
            {
                DiagnosticsLog.Error("OpenDeleteFromProject: failed to open window", ex);
            }
        }
    }
}
