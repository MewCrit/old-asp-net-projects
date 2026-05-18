
Imports System.Data

Partial Class Personnel_Geolocation
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load
        Accesibility()

        If Not Page.IsPostBack Then


            ViewRegionalOffice()
            ResidentialMarker()


        End If



    End Sub

    ' October 11 2017
    Dim RegionalOffice As String = UserProfile.GetRegionalOffice(Membership.GetUser().ProviderUserKey.ToString).ToString


    Sub Accesibility()
        AccessLevel.Value = UserProfile.GetAccessLevel(HttpContext.Current.User.Identity.Name.ToString())

        If AccessLevel.Value = 1 Then

        Else
            Response.Redirect("NotFound.aspx")

        End If
    End Sub

    Sub ViewRegionalOffice()

        Dim ro As New Personnel
        Dim ds As DataSet = ro.BindRegionalOffice()
        ddlRegionalOffice.DataTextField = "Description"
        ddlRegionalOffice.DataValueField = "Regional"
        ddlRegionalOffice.DataSource = ds
        ddlRegionalOffice.DataBind()

        ddlRegionalOffice.SelectedValue = RegionalOffice

        If RegionalOffice = "CO" Then
            ddlRegionalOffice.Visible = True
        Else
            ddlRegionalOffice.Visible = False
        End If

    End Sub

    Sub ResidentialMarker()

        LoogleMaps.DataSource = Personnel.ResidentialGeoLocations(ddlRegionalOffice.SelectedValue.ToString)
        LoogleMaps.DataBind()


    End Sub


    Sub PermanentMarker()

        LoogleMaps.DataSource = Personnel.PermanentGeoLocations(ddlRegionalOffice.SelectedValue.ToString)
        LoogleMaps.DataBind()


    End Sub


    Protected Sub ddlAddress_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlAddress.SelectedIndexChanged
        If ddlAddress.SelectedItem.Text = "Residential Address" Then
            ResidentialMarker()
        ElseIf ddlAddress.SelectedItem.Text = "Permanent Address" Then
            PermanentMarker()
        End If

    End Sub
    Protected Sub ddlRegionalOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlRegionalOffice.SelectedIndexChanged
        ResidentialMarker()
        PermanentMarker()
    End Sub
End Class
