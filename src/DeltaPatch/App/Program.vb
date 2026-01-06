Option Strict On
Option Explicit On

Imports System.Windows.Forms

Namespace DeltaPatch.App
    Friend Module Program
        <STAThread>
        Public Sub Main()
            Application.SetColorMode(ThemeSettings.GetPreferredColorMode())
            Application.SetHighDpiMode(HighDpiMode.SystemAware)
            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            Application.Run(New MainForm())
        End Sub
    End Module
End Namespace
