Public Class PageLaunchRight
    Implements IRefreshable

    Private Sub Init() Handles Me.Loaded
        PanBack.ScrollToHome()
        PanLog.Visibility = ModeDebug.ToVisibility
        Refresh()
    End Sub

    Public Sub Refresh() Implements IRefreshable.Refresh
        Try
            If McInstanceSelected Is Nothing Then
                LabInstanceSummary.Text = "当前未选择游戏版本，可在左侧点击「版本选择」或前往「下载」安装核心。"
            Else
                Dim Info As String = $"当前版本：{McInstanceSelected.Name}"
                If Not String.IsNullOrEmpty(McInstanceSelected.Info) Then Info &= $"（{McInstanceSelected.Info}）"
                LabInstanceSummary.Text = Info
            End If
        Catch ex As Exception
            Logger.Warn(ex, "刷新首页实例摘要失败")
        End Try
    End Sub

    Public Sub ForceRefresh()
        Refresh()
    End Sub

End Class
