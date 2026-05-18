Imports Microsoft.VisualBasic
Imports System.Web.Optimization

Public Class BundleConfig


    Public Shared Sub RegisterBundles(bundles As BundleCollection)


        ' Css Style Sheets
        bundles.Add(New StyleBundle("~/Styles/Css").Include("~/dist/css/jquery-ui.css",
                                                             "~/bootstrap/css/bootstrap.min.css",
                                                             "~/dist/css/BSTemp.min.css",
                                                             "~/dist/css/skins/_all-skins.min.css",
                                                             "~/bootstrap/Pager.css",
                                                             "~/plugins/DateJs/bootstrap-datepicker3.standalone.css",
                                                             "~/plugins/font-awesome/css/font-awesome.min.css"))


        bundles.Add(New ScriptBundle("~/Scripts/jquery").Include("~/bootstrap/js/bootstrap.min.js",
                                                                 "~/plugins/jQuery/jQuery-2.1.4.min.js"))



    End Sub


End Class
