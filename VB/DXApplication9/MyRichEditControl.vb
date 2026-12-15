Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Linq
Imports DevExpress.XtraRichEdit
Imports DevExpress.XtraRichEdit.Internal
Imports DevExpress.XtraRichEdit.Mouse
Imports DevExpress.XtraRichEdit.Layout
Imports System.ComponentModel
Imports DevExpress.Portable.Input
Imports DevExpress.Office.Internal.Rendering.Primitives

Namespace DXApplication9
    Public Class MyRichEditControl
        Inherits RichEditControl

        Protected Overrides Function CreateInnerControl() As InnerRichEditControl
            Return New MyInnerControl(Me)
        End Function

        ' Fields...
        Private _FormatCalculatorEnabled As Boolean
        <DefaultValue(False)>
        Public Property FormatCalculatorEnabled() As Boolean
            Get
                Return _FormatCalculatorEnabled
            End Get
            Set(ByVal value As Boolean)
                _FormatCalculatorEnabled = value
            End Set
        End Property

    End Class

    Public Class MyInnerControl
        Inherits InnerRichEditControl

        Public Sub New(ByVal owner As IInnerRichEditControlOwner)
            MyBase.New(owner)
        End Sub


        Protected Overrides Function CreateMouseCursorCalculator() As DevExpress.XtraRichEdit.Mouse.MouseCursorCalculator
            Return New MyMouseCursorCalculator(ActiveView)
        End Function
    End Class
    Public Class MyMouseCursorCalculator
        Inherits MouseCursorCalculator

        Public Sub New(ByVal view As RichEditView)
            MyBase.New(view)

        End Sub

        Public Overrides Function Calculate(ByVal hitTestResult As RichEditHitTestResultCore, ByVal physicalPoint As RenderPoint) As IPortableCursor

            If (TryCast(View.Control, MyRichEditControl)).FormatCalculatorEnabled Then
                Return DevExpress.XtraRichEdit.Utils.RichEditCursors.Hand
            End If

            Return MyBase.Calculate(hitTestResult, physicalPoint)
        End Function
    End Class

End Namespace
