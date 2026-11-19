using System.Windows;

namespace OPNX.Samples._2DMap;

public partial class App : Application
{
    #region Private / Protected Methods
    protected override void OnStartup(StartupEventArgs e)
    {
        SampleTheme.Apply("OPNX.V Dark", "Blue");
        base.OnStartup(e);
    }
    #endregion
}
