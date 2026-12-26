Namespace VBMain
    Public Class ObjectCreation
        Private Sub New()
        End Sub

        Public Sub New(x As Integer)
        End Sub

        Public Shared Function Overload() As ObjectCreation
            Dim first As New ObjectCreation()
            Return New ObjectCreation(1)
        End Function
    End Class
End Namespace
