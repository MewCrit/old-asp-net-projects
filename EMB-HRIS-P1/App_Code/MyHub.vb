Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Configuration
Imports Microsoft.AspNet.SignalR


Public Class MyHub
    Inherits Hub
    ' Install-Package Microsoft.AspNet.SignalR
    ' Signal R Hub 
    Public Shared Sub Show()
        Dim context As IHubContext = GlobalHost.ConnectionManager.GetHubContext(Of MyHub)()
        context.Clients.All.displayStatus()
    End Sub

End Class



Public Class HelloHub
    Inherits Hub
    Public Sub Send(m As String, s As String)
        Clients.All.BroadCast(m, s)
    End Sub

End Class



Public Class LogHub
    Inherits Hub

    Public Shared ReadOnly _Timer As New System.Timers.Timer()


    Shared Sub New()
        _Timer.Interval = 2000
        AddHandler _Timer.Elapsed, AddressOf TimerElapsed
        _Timer.Start()
    End Sub

    Private Shared Sub TimerElapsed(sender As Object, e As System.Timers.ElapsedEventArgs)
        Dim hub = GlobalHost.ConnectionManager.GetHubContext("LogHub")
        hub.Clients.All.logMessage(String.Format("{0} - Still running", DateTime.UtcNow))
    End Sub

End Class










