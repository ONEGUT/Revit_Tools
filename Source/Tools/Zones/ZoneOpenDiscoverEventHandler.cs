using System;
using Autodesk.Revit.UI;
using RevitTools.Commands;
using RevitTools.Framework;

namespace RevitTools.Tools.Zones
{
    /// <summary>
    /// Opens Zone Discover from inside the Zone Manager's "Discover" button.
    ///
    /// Window setup must run on Revit's main thread — it reads the active document to
    /// enumerate link instances — while the Zone Manager lives on its own STA thread and
    /// never touches the Revit API. The request is therefore marshalled here through an
    /// ExternalEvent and delegated to the shared <see cref="ZoneDiscoverCommand.Open"/>
    /// launcher. Same shape as Auto Filters' OpenDiscoverEventHandler.
    /// </summary>
    public class ZoneOpenDiscoverEventHandler : IExternalEventHandler
    {
        public string GetName() => "RevitTools.Tools.Zones.ZoneOpenDiscoverEventHandler";

        public void Execute(UIApplication app)
        {
            try
            {
                ZoneDiscoverCommand.Open(app);
            }
            catch (Exception ex)
            {
                DiagnosticsLog.Error("ZoneOpenDiscover: failed to open Zone Discover window", ex);
            }
        }
    }
}
