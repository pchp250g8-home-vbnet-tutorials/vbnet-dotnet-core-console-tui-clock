Imports System
Imports System.Threading

Module Program
    Sub Main(args As String())
        Console.Clear()
        Console.CursorVisible = False
        Do
            Dim currentTime = DateTime.Now
            Console.SetCursorPosition(1, 1)
            Console.Write("Time:" + currentTime.ToLongTimeString())
            Thread.Sleep(1000)
        Loop While Not Console.KeyAvailable
    End Sub
End Module
