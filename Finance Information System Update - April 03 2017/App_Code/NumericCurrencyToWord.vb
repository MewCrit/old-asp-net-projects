Imports System
Imports Microsoft.VisualBasic
Imports Microsoft.VisualBasic.CompilerServices

Namespace NumericCurrencyWord

    Public Class NumericCurrencyToWord

        Private ones As String()
        Private oneWords As String
        Private tens As String()
        Private tenWords As String

        Public Sub New()
            oneWords = ",One,Two,Three,Four,Five,Six,Seven,Eight,Nine,Ten,Eleven,Twelve,Thirteen,Fourteen,Fifteen,Sixteen,Seventeen,Eighteen,Nineteen"
            Dim chArr1 As Char() = New Char() {","c}
            ones = oneWords.Split(chArr1)
            tenWords = ",Ten,Twenty,Thirty,Forty,Fifty,Sixty,Seventy,Eighty,Ninety"
            Dim chArr2 As Char() = New Char() {","c}
            tens = tenWords.Split(chArr2)
        End Sub

        Public Function Convert(ByVal input As String, ByVal CurrencyUnit As String, ByVal CurrencySubUnit As String) As String
            Dim s1 As String, s2 As String, s3 As String

            input = input.Replace("$", "").Replace(",", "")
            If input.Length > 12 Then
                Return "Error in Input Value"
            End If
            If input.IndexOf(".") > 0 Then
                s3 = input.Substring(0, input.IndexOf(".")).PadLeft(9, "0"c)
                s1 = input.Substring(input.IndexOf(".") + 1).PadRight(2, "0"c)
                If Microsoft.VisualBasic.CompilerServices.Operators.CompareString(s1, "00", False) = 0 Then
                    s1 = "0"
                End If
            Else
                s3 = input.PadLeft(9, "0"c)
                s1 = "0"
            End If
            Dim i3 As Integer = Microsoft.VisualBasic.CompilerServices.Conversions.ToInteger(s3.Substring(0, 3))
            Dim i4 As Integer = Microsoft.VisualBasic.CompilerServices.Conversions.ToInteger(s3.Substring(3, 3))
            Dim i2 As Integer = Microsoft.VisualBasic.CompilerServices.Conversions.ToInteger(s3.Substring(6, 3))
            Dim i1 As Integer = Microsoft.VisualBasic.CompilerServices.Conversions.ToInteger(s1)
            Dim s5 As String = convertHundreds(i3)
            Dim s7 As String = convertHundreds(i4)
            Dim s4 As String = convertHundreds(i2)
            s1 = convertHundreds(i1)
            Dim s6 As String = Microsoft.VisualBasic.CompilerServices.Conversions.ToString(Microsoft.VisualBasic.Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(s5.Trim(), "", False) = 0, "", s5 + " Million "))
            s6 = Microsoft.VisualBasic.CompilerServices.Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(s6, Microsoft.VisualBasic.Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(s7.Trim(), "", False) = 0, "", s7 + " Thousand ")))
            s6 = Microsoft.VisualBasic.CompilerServices.Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(s6, Microsoft.VisualBasic.Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(s4.Trim(), "", False) = 0, "", s4)))
            If Microsoft.VisualBasic.CompilerServices.Operators.CompareString(s1, "", False) = 0 Then
                s6 = Microsoft.VisualBasic.CompilerServices.Conversions.ToString(Microsoft.VisualBasic.Interaction.IIf(s6.Length = 0, "Zero " + CurrencyUnit + "s", s6 + " " + CurrencyUnit + "s"))
                s6 = Microsoft.VisualBasic.CompilerServices.Conversions.ToString(Microsoft.VisualBasic.Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(s6, "One " + CurrencyUnit + "s", False) = 0, "One " + CurrencyUnit, s6))
            Else
                s6 = Microsoft.VisualBasic.CompilerServices.Conversions.ToString(Microsoft.VisualBasic.Interaction.IIf(s6.Length = 0, "Zero " + CurrencyUnit + "s and ", s6 + " " + CurrencyUnit + "s and "))
                s6 = Microsoft.VisualBasic.CompilerServices.Conversions.ToString(Microsoft.VisualBasic.Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(s6, "One " + CurrencyUnit + "s and ", False) = 0, "One " + CurrencyUnit + "s and ", s6))
                s6 = Microsoft.VisualBasic.CompilerServices.Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(s6, Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(s1, "", False) = 0, "Zero", s1), " "), CurrencySubUnit)))
            End If
            Return s6
        End Function

        Public Function convertHundreds(ByVal input As Integer) As String
            Dim s1 As String, s2 As String

            If input <= 99 Then
                s2 = convertTens(input)
            Else
                s2 = ones(CInt(System.Math.Round(System.Math.Floor(CDbl(input) / 100.0R))))
                s2 = s2 + " Hundred "
                If (CDbl(input) - (System.Math.Floor(CDbl(input) / 100.0R) * 100.0R)) = 0.0R Then
                    s2 = s2
                Else
                    s2 = s2 + convertTens(CInt(System.Math.Round(CDbl(input) - (System.Math.Floor(CDbl(input) / 100.0R) * 100.0R))))
                End If
            End If
            Return s2
        End Function

        Public Function convertTens(ByVal input As Integer) As String
            Dim s1 As String, s2 As String

            If input < 20 Then
                s2 = ones(input)
                input = 0
            Else
                s2 = tens(CInt(System.Math.Round(System.Math.Floor(CDbl(input) / 10.0R))))
                input = CInt(System.Math.Round(CDbl(input) - (System.Math.Floor(CDbl(input) / 10.0R) * 10.0R)))
            End If
            Return Microsoft.VisualBasic.CompilerServices.Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(s2, Microsoft.VisualBasic.Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ones(input).Trim(), "", False) = 0, "", "-" + ones(input))))
        End Function

    End Class ' class NumericCurrencyToWord

End Namespace

