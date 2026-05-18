Imports System.Data
Partial Class Dotx_Dashboard
    Inherits System.Web.UI.Page
    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load


        MultiView1.ActiveViewIndex = 0

        If Not Page.IsPostBack Then

            LoadProfile()
            ' ApplicationAccess()
            RouteOffice()
            OnBinder()
            NumberofRoutes()
        End If

    End Sub


    Sub LoadProfile()
        Try
            hfName.Value = HttpContext.Current.User.Identity.Name.ToString()
            hfGuid.Value = UserProfile.GetUserId(hfName.Value)
            hfOffice.Value = UserProfile.GetOfficeCode(hfGuid.Value)

        Catch ex As Exception
        End Try
    End Sub

    Sub ApplicationAccess()

        Try
            Dim a As New AppAccess
            hfRole.Value = a.Dotx '(0,1,2)
            hfRole.Value = AppAccess.ApplicationAccess(hfGuid.Value, hfRole.Value)

            If hfRole.Value = 0 Then
                Response.Redirect("NotFound.aspx")
            ElseIf hfRole.Value = 1 Then
                Response.Redirect("NotFound.aspx")
            ElseIf hfRole.Value = 2 Then

            End If

        Catch ex As Exception

        End Try

    End Sub

    Protected Sub GVRoutings_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GVRoutings.PageIndex = e.NewPageIndex
        RouteMonitoring()
        MultiView1.ActiveViewIndex = 1
    End Sub

    Sub RouteMonitoring()

        GVRoutings.DataSource = DotxAdmin.GetRouting(Trim(txtSearch.Text))
        GVRoutings.DataBind()
    End Sub


    Protected Sub btnRoute_Click(sender As Object, e As EventArgs) Handles btnRoute.Click
        MultiView1.ActiveViewIndex = 1
        RouteMonitoring()
        lblCountRoute.Text = "Number of Routings : <label style='color:red'>" + DotxAdmin.CountRouting.ToString + "</label>"
    End Sub

    Protected Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        MultiView1.ActiveViewIndex = 0
        OnBinder()
    End Sub



    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        MultiView1.ActiveViewIndex = 1
        RouteMonitoring()
    End Sub


    Sub RouteOffice()

        GVRouteOffice.DataSource = DotxAdmin.CountRoutingsOffice
        GVRouteOffice.DataBind()

    End Sub

    Sub OnBinder()
        WriteChart()
        WriteChart2()
        WriteChart3()
        WriteChart4()
    End Sub


    Sub WriteChart()

        Dim dt As DataTable = DotxAdmin.CountRoutingsOffice
        Dim sb As New StringBuilder

        Try


            sb.Append(" <script type='text/javascript' > " &
                   " var donut = new Morris.Donut({ " &
                   "  element: 'Dotx-Chart', " &
                   "  resize: true, " &
                   "  colors: ['#1abc9c', '#2ecc71', '#3498db', '#9b59b6', '#34495e', '#16a085', '#27ae60', '#2980b9', '#8e44ad', '#2c3e50', '#f1c40f', '#e67e22', '#e74c3c', '#ecf0f1', '#95a5a6', '#f39c12', '#d35400', '#c0392b', '#bdc3c7', '#7f8c8d', '#AA8C91', '#F1A49F', '#E2999F', '#E69896', '#C0925E', '#B1A08E', '#B7A460', '#FFFFD6', '#876235', '#8DFFF4', '#2E8A9C'  ], " &
                   "  data: [ ")

            For Each Row As DataRow In dt.Rows

                sb.Append(" { label: '" + Row("FromOffice").ToString + "', value: " + Row("Route_Document").ToString + " },  ")

            Next


            sb.Append(" ], " &
                   " hideHover: 'auto'  });  " &
                   " </script>")

            PlaceHolder1.Controls.Add(New Literal() With {.Text = sb.ToString()})



        Catch ex As Exception

        Finally
            sb.Clear()
            dt.Dispose()

        End Try


    End Sub


    Sub WriteChart2()

        Dim dt As DataTable = DotxAdmin.CountDocumentTypes
        Dim sb As New StringBuilder

        Try
            sb.Append(" <script type='text/javascript' > " &
                   " var donut = new Morris.Donut({ " &
                   "  element: 'Dotx-Doc', " &
                   "  resize: true, " &
                   "  colors: ['#1abc9c', '#2ecc71', '#3498db', '#9b59b6', '#34495e', '#16a085', '#27ae60', '#2980b9', '#8e44ad', '#2c3e50', '#f1c40f', '#e67e22', '#e74c3c', '#ecf0f1', '#95a5a6', '#f39c12', '#d35400', '#c0392b', '#bdc3c7', '#7f8c8d', '#AA8C91', '#F1A49F', '#E2999F', '#E69896', '#C0925E', '#B1A08E', '#B7A460', '#FFFFD6', '#876235', '#8DFFF4', '#2E8A9C'  ], " &
                   "  data: [ ")

            For Each Row As DataRow In dt.Rows
                sb.Append(" { label: '" + Row("DocumentType").ToString + "', value: " + Row("CountDocs").ToString + " },  ")
            Next

            sb.Append(" ], " &
                   " hideHover: 'auto'  });  " &
                   " </script>")

            PlaceHolder5.Controls.Add(New Literal() With {.Text = sb.ToString()})


        Catch ex As Exception

        Finally
            sb.Clear()
            dt.Dispose()

        End Try

        GvDocType.DataSource = DotxAdmin.CountDocumentTypes
        GvDocType.DataBind()

    End Sub


    Sub WriteChart3()

        Dim dt As DataTable = DotxAdmin.CountCouriers
        Dim sb As New StringBuilder

        Try
            sb.Append(" <script type='text/javascript' > " &
                   " var donut = new Morris.Donut({ " &
                   "  element: 'Dotx-Courier', " &
                   "  resize: true, " &
                   "  colors: ['#1abc9c', '#2ecc71', '#3498db', '#9b59b6', '#34495e', '#16a085', '#27ae60', '#2980b9', '#8e44ad', '#2c3e50', '#f1c40f', '#e67e22', '#e74c3c', '#ecf0f1', '#95a5a6', '#f39c12', '#d35400', '#c0392b', '#bdc3c7', '#7f8c8d', '#AA8C91', '#F1A49F', '#E2999F', '#E69896', '#C0925E', '#B1A08E', '#B7A460', '#FFFFD6', '#876235', '#8DFFF4', '#2E8A9C'  ], " &
                   "  data: [ ")

            For Each Row As DataRow In dt.Rows

                sb.Append(" { label: '" + Row("Courier").ToString + "', value: " + Row("Couriers").ToString + " },  ")

            Next


            sb.Append(" ], " &
                   " hideHover: 'auto'  });  " &
                   " </script>")

            PlaceHolder3.Controls.Add(New Literal() With {.Text = sb.ToString()})



        Catch ex As Exception

        Finally
            sb.Clear()
            dt.Dispose()

        End Try

        GVCourierType.DataSource = DotxAdmin.CountCouriers
        GVCourierType.DataBind()

    End Sub


    Sub WriteChart4()

        Dim dt As DataTable = DotxAdmin.CountDocuments
        Dim sb As New StringBuilder

        Try
            sb.Append(" <script type='text/javascript' > " &
                   " var donut = new Morris.Donut({ " &
                   "  element: 'Dotx-Docu', " &
                   "  resize: true, " &
                   "  colors: ['#1abc9c', '#2ecc71', '#3498db', '#9b59b6', '#34495e', '#16a085', '#27ae60', '#2980b9', '#8e44ad', '#2c3e50', '#f1c40f', '#e67e22', '#e74c3c', '#ecf0f1', '#95a5a6', '#f39c12', '#d35400', '#c0392b', '#bdc3c7', '#7f8c8d', '#AA8C91', '#F1A49F', '#E2999F', '#E69896', '#C0925E', '#B1A08E', '#B7A460', '#FFFFD6', '#876235', '#8DFFF4', '#2E8A9C'  ], " &
                   "  data: [ ")

            For Each Row As DataRow In dt.Rows

                sb.Append(" { label: '" + Row("Office").ToString + "', value: " + Row("Offices").ToString + " },  ")

            Next


            sb.Append(" ], " &
                   " hideHover: 'auto'  });  " &
                   " </script>")

            PlaceHolder4.Controls.Add(New Literal() With {.Text = sb.ToString()})



        Catch ex As Exception

        Finally
            sb.Clear()
            dt.Dispose()

        End Try

        GVDocu.DataSource = DotxAdmin.CountDocuments
        GVDocu.DataBind()

    End Sub


    Sub NumberofRoutes()

        GvRouters.DataSource = DotxAdmin.CountRouters(txtSearchs.Text)
        GvRouters.DataBind()

    End Sub

    Protected Sub btnSearchs_Click(sender As Object, e As EventArgs) Handles btnSearchs.Click
        NumberofRoutes()
        OnBinder()
    End Sub


    Protected Sub GvRouters_PageIndexChanging(sender As Object, e As GridViewPageEventArgs)
        GvRouters.PageIndex = e.NewPageIndex
        NumberofRoutes()
        OnBinder()
    End Sub



End Class
