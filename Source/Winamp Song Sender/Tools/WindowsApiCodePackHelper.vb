' ***********************************************************************
' Author   : Elektro
' Modified : 26-November-2014
' ***********************************************************************
' <copyright file="WindowsAPICodePackHelper.vb" company="Elektro Studios">
'     Copyright (c) Elektro Studios. All rights reserved.
' </copyright>
' ***********************************************************************

#Region " Instructions "

' 1. Reference "Microsoft.WindowsAPICodePack.dll" and "Microsoft.WindowsAPICodePack.Shell.dll"

#End Region

#Region " Usage Examples "

' WindowsAPICodePackHelper.TaskBarProgressBar.Status = Microsoft.WindowsAPICodePack.Taskbar.TaskbarProgressBarState.Normal
' WindowsAPICodePackHelper.TaskBarProgressBar.MaximumValue = 100I
' WindowsAPICodePackHelper.TaskBarProgressBar.CurrentValue = 50I

#End Region

#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports Microsoft.WindowsAPICodePack
Imports System.ComponentModel

#End Region

#Region " WindowsAPICodePack Helper "

Namespace Tools

    ''' <summary></summary>
    Public Class WindowsApiCodePackHelper

#Region " Classes "

#Region " TaskbarProgressbar "

        ''' <summary></summary>
        Public Class TaskbarProgressbar

#Region " Properties "

            ''' <summary>
            ''' Gets or sets the system Taskbar Status Style.
            ''' </summary>
            Public Shared Property Status As Taskbar.TaskbarProgressBarState
                Get
                    Return status1
                End Get
                Set(value As Taskbar.TaskbarProgressBarState)
                    If Taskbar.TaskbarManager.IsPlatformSupported Then
                        Taskbar.TaskbarManager.Instance.SetProgressState(value)
                    End If
                    status1 = value
                End Set
            End Property
            ''' <summary>
            ''' Indicates the system Taskbar Status Style.
            ''' </summary>
            Private Shared status1 As Taskbar.TaskbarProgressBarState = Taskbar.TaskbarProgressBarState.Normal

            ''' <summary>
            ''' Gets or sets the system ProgressBar current value.
            ''' </summary>
            Public Shared Property CurrentValue As Integer
                Get
                    Return currentValue1
                End Get
                Set(value As Integer)
                    TaskbarProgressbar.ValidateCurrentValue(value, maximumValue1)
                    If Taskbar.TaskbarManager.IsPlatformSupported Then
                        Taskbar.TaskbarManager.Instance.SetProgressValue(value, maximumValue1)
                    End If
                    currentValue1 = value
                End Set
            End Property

            ''' <summary>
            ''' Indicates the system ProgressBar current value.
            ''' </summary>
            Private Shared currentValue1 As Integer = 0

            ''' <summary>
            ''' Gets or sets the system ProgressBar Maximum value.
            ''' </summary>
            Public Shared Property MaximumValue As Integer
                Get
                    Return maximumValue1
                End Get
                Set(value As Integer)
                    TaskbarProgressbar.ValidateMaximumValue(value, currentValue1)
                    If Taskbar.TaskbarManager.IsPlatformSupported Then
                        Taskbar.TaskbarManager.Instance.SetProgressValue(currentValue1, value)
                    End If
                    maximumValue1 = value
                End Set
            End Property

            ''' <summary>
            ''' Indicates the system ProgressBar Maximum value.
            ''' </summary>
            Private Shared maximumValue1 As Integer = 100

#End Region

            ''' <summary>
            ''' Validates a progress value against a maximum value.
            ''' </summary>
            ''' <param name="value">The progress value.</param>
            ''' <param name="maximumValue">The maximum value.</param>
            ''' <exception cref="ArgumentOutOfRangeException">Thrown when the value is not between 0 and <paramref name="maximumValue"/>.</exception>
            Public Shared Sub ValidateCurrentValue(value As Integer, maximumValue As Integer)
                If value < 0 OrElse value > maximumValue Then
                    Throw New ArgumentOutOfRangeException(NameOf(value), value, $"The value must be between 0 and {maximumValue}.")
                End If
            End Sub

            ''' <summary>
            ''' Validates a new maximum value against the current progress value.
            ''' </summary>
            ''' <param name="value">The new maximum value.</param>
            ''' <param name="currentValue">The current progress value.</param>
            ''' <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="value"/> is not greater than zero.</exception>
            ''' <exception cref="InvalidOperationException">Thrown when <paramref name="currentValue"/> is greater than <paramref name="value"/>.</exception>
            Public Shared Sub ValidateMaximumValue(value As Integer, currentValue As Integer)
#If NETCOREAPP Then
                ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value)
#Else
                If value <= 0 Then
                    Throw New ArgumentOutOfRangeException(NameOf(value), value, "The maximum value must be greater than zero.")
                End If
#End If
                If currentValue > value Then
                    Throw New InvalidOperationException($"The current value ({currentValue}) is greater than the new maximum value ({value}). Lower the current value first.")
                End If
            End Sub

#Region " Hidden Methods "

            ''' <summary>
            ''' Determines whether the specified System.Object instances are considered equal.
            ''' </summary>
            <EditorBrowsable(EditorBrowsableState.Never)>
            Public Shadows Sub Equals()
            End Sub

            ''' <summary>
            ''' Determines whether the specified System.Object instances are the same instance.
            ''' </summary>
            <EditorBrowsable(EditorBrowsableState.Never)>
            Private Shadows Sub ReferenceEquals()
            End Sub

#End Region

        End Class

#End Region

#End Region

#Region " Hidden Methods "

        ''' <summary>
        ''' Determines whether the specified System.Object instances are considered equal.
        ''' </summary>
        <EditorBrowsable(EditorBrowsableState.Never)>
        Public Shadows Sub Equals()
        End Sub

        ''' <summary>
        ''' Determines whether the specified System.Object instances are the same instance.
        ''' </summary>
        <EditorBrowsable(EditorBrowsableState.Never)>
        Private Shadows Sub ReferenceEquals()
        End Sub

#End Region

    End Class

End Namespace

#End Region