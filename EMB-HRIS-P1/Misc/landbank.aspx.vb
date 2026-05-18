Imports System.Data

Partial Class Misc_landbank
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(sender As Object, e As EventArgs) Handles Me.Load

        If Not Page.IsPostBack Then
            LoadProfile()
            PrintLandBank()
        End If

    End Sub


    Sub LoadProfile()
        Try
            hfGuid.Value = UserProfile.GetUserId(HttpContext.Current.User.Identity.Name.ToString())
        Catch ex As Exception
        End Try
    End Sub


    Sub PrintLandBank()

        Dim fullName As String = UserProfile.GetFullName(hfGuid.Value)
        Dim pdsGuid As String = PDS.ReadPDSGuid(hfGuid.Value)


        Dim firstName As String = fullName.Split(" ".ToCharArray)(0)
        Dim middleName As String = fullName.Split(" ".ToCharArray)(1)
        Dim lastName As String = fullName.Split(" ".ToCharArray)(2)

        lblEmployeeNo.Text = UserProfile.GetIdNumber(hfGuid.Value)
        lblFirst.Text = firstName
        lblMiddle.Text = middleName
        lbllast.Text = lastName.ToString
        lblPosition.Text = UserProfile.GetPosition(hfGuid.Value)
        lblAddress.Text = UserProfile.GetResidentialAddress(hfGuid.Value)

        Dim zip As New PDS
        zip = PDS.GetResidentialAddress(pdsGuid.ToString)
        lblZip.Text = zip.ZipCode.ToString

        Dim birth As New PDS
        birth = PDS.GetPersonalDataSheet(pdsGuid.ToString)
        lblBirth.Text = CDate(birth.Birthdate).ToString("MMMM dd, yyyy")
        lbltin.Text = birth.TinNo.ToString
        lblGsis.Text = birth.GSISNo.ToString

        Dim mobile As New PDS
        mobile = PDS.GetContact(pdsGuid.ToString)
        lblMobile.Text = mobile.MobileNo.ToString
        lblEmail.Text = mobile.Email.ToString

        Label1.Text = Now.ToString("MMMM dd, yyyy")

        Dim datehired As DateTime = CDate(UserProfile.GetDateHired(hfGuid.Value))

        'Dim dates As String = datehired.Split(" ".ToCharArray)(0)
        'Dim months As String = datehired.Split(" ".ToCharArray)(1)
        'Dim years As String = datehired.Split(" ".ToCharArray)(2)
        'lblYears.Text = Now.Year - CInt(years)

        ''  Dim yearsinService As New DateTime(dates, months, years)

        'Dim yearDiffs As String = DateDiff(DateInterval.Year, Convert.ToDateTime(years), Now) - 1
        'Dim monthDiffs As String = DateDiff(DateInterval.Month, Convert.ToDateTime(months), Now) Mod 12
        'Dim dateDiffs As String = DateDiff(DateInterval.Day, Convert.ToDateTime(dates), Now) Mod 30 - 10

        Dim yr As Integer = DateDiff(DateInterval.Year, datehired, Now) - 1
        Dim month As Integer = DateDiff(DateInterval.Month, datehired, Now) Mod 12
        Dim day As Integer = DateDiff(DateInterval.Day, datehired, Now) Mod 30 - 10
        If yr.ToString.Contains("-1") Then
            yr = 0
        End If
        lblYears.Text = (yr + 1) & " Years, " & month & " Months "

        ' Civil Status

        Dim cvt As DataTable = UserProfile.GetCivilStatus(pdsGuid.ToString)

        For Each row As DataRow In cvt.Rows

            Dim sg = row("Single")
            If sg = "True" Then
                lblCivil.Text = "Single"
            End If
            Dim mr = row("Married")
            If mr = "True" Then
                lblCivil.Text = "Married"
            End If
            Dim wd = row("Widowed")
            If wd = "True" Then
                lblCivil.Text = "Widowed"
            End If
            Dim sp = row("Separated")
            If sp = "True" Then
                lblCivil.Text = "Separated"
            End If
            Dim ot = row("Others")
            If ot = "True" Then
                lblCivil.Text = row("OthersRemark").ToString
            End If


        Next


    End Sub








End Class
