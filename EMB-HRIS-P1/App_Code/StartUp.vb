Imports Microsoft.VisualBasic
Imports Owin


Public Class StartUp


    ' Signal R Start Up

    Public Sub Configuration(app As IAppBuilder)
        app.MapSignalR()
    End Sub


End Class
