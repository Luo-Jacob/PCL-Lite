Option Strict On
Option Explicit On

Namespace My.Resources
    <Global.System.CodeDom.Compiler.GeneratedCodeAttribute("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0"),
     Global.System.Diagnostics.DebuggerNonUserCodeAttribute(),
     Global.System.Runtime.CompilerServices.CompilerGeneratedAttribute(),
     Global.Microsoft.VisualBasic.HideModuleNameAttribute()>
    Friend Module Resources

        Private resourceMan As Global.System.Resources.ResourceManager
        Private resourceCulture As Global.System.Globalization.CultureInfo

        <Global.System.ComponentModel.EditorBrowsableAttribute(Global.System.ComponentModel.EditorBrowsableState.Advanced)>
        Friend ReadOnly Property ResourceManager() As Global.System.Resources.ResourceManager
            Get
                If Object.ReferenceEquals(resourceMan, Nothing) Then
                    Dim temp As Global.System.Resources.ResourceManager = New Global.System.Resources.ResourceManager("PCL.Resources", GetType(Resources).Assembly)
                    resourceMan = temp
                End If
                Return resourceMan
            End Get
        End Property

        <Global.System.ComponentModel.EditorBrowsableAttribute(Global.System.ComponentModel.EditorBrowsableState.Advanced)>
        Friend Property Culture() As Global.System.Globalization.CultureInfo
            Get
                Return resourceCulture
            End Get
            Set(ByVal Value As Global.System.Globalization.CultureInfo)
                resourceCulture = Value
            End Set
        End Property

        Friend ReadOnly Property ForgeInstaller() As Byte()
            Get
                Dim obj As Object = ResourceManager.GetObject("ForgeInstaller", resourceCulture)
                Return CType(obj, Byte())
            End Get
        End Property

        Friend ReadOnly Property Transformer() As Byte()
            Get
                Dim obj As Object = ResourceManager.GetObject("Transformer", resourceCulture)
                Return CType(obj, Byte())
            End Get
        End Property

    End Module
End Namespace
