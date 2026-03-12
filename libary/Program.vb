Imports System.IO

Module Program

    '----------------------------------------------------------
    ' Structure für Bücher
    '----------------------------------------------------------
    Structure Book
        Dim ISBN As String
        Dim Title As String
        Dim Author As String
        Dim Status As String
        Dim BorrowedBy As String
    End Structure

    '----------------------------------------------------------
    ' Structure für Benutzer
    '----------------------------------------------------------
    Structure User
        Dim UserID As String
        Dim Name As String
    End Structure

    Dim books(999) As Book
    Dim users(999) As User

    Dim bookCount As Integer = 0
    Dim userCount As Integer = 0

    Sub Main()

        LoadBooks()
        LoadUsers()

        Dim choice As String = ""

        While choice <> "0"

            Console.WriteLine()
            Console.WriteLine("===== Bibliothekssystem =====")
            Console.WriteLine("1 - Alle Bücher anzeigen")
            Console.WriteLine("2 - Alle Benutzer anzeigen")
            Console.WriteLine("3 - Neuer Benutzer")
            Console.WriteLine("4 - Buch ausleihen")
            Console.WriteLine("5 - Buch zurückgeben")
            Console.WriteLine("6 - Bücher eines Nutzers anzeigen")
            Console.WriteLine("0 - Programm beenden")

            choice = Console.ReadLine()

            Select Case choice

                Case "1"
                    ShowBooks()

                Case "2"
                    ShowUsers()

                Case "3"
                    CreateUser()

                Case "4"
                    BorrowBook()

                Case "5"
                    ReturnBook()

                Case "6"
                    ShowUserBooks()

                Case "0"
                    Console.WriteLine("Programm beendet")

                Case Else
                    Console.WriteLine("Ungültige Eingabe!")

            End Select

        End While

    End Sub

    ''' ----------------------------------------------------------
    ''' <summary>
    ''' Lädt Bücher aus CSV Datei
    ''' </summary>
    Sub LoadBooks()

        Try
            Dim lines() As String = File.ReadAllLines("library_books.csv")

            For Each line As String In lines

                Dim parts() As String = line.Split(";"c)

                books(bookCount).ISBN = parts(0)
                books(bookCount).Title = parts(1)
                books(bookCount).Author = parts(2)
                books(bookCount).Status = parts(3)
                books(bookCount).BorrowedBy = ""

                bookCount += 1

            Next

        Catch
            Console.WriteLine("Fehler beim Laden der Bücher CSV")
        End Try

    End Sub

    ''' ----------------------------------------------------------
    ''' <summary>
    ''' Lädt Benutzer aus CSV Datei
    ''' </summary>
    Sub LoadUsers()

        Try
            Dim lines() As String = File.ReadAllLines("library_users.csv")

            For Each line As String In lines

                Dim parts() As String = line.Split(";"c)

                users(userCount).UserID = parts(0)
                users(userCount).Name = parts(1)

                userCount += 1

            Next

        Catch
            Console.WriteLine("Fehler beim Laden der Benutzer CSV")
        End Try

    End Sub

    ''' ----------------------------------------------------------
    ''' <summary>
    ''' Zeigt alle Bücher an
    ''' </summary>
    Sub ShowBooks()

        Console.WriteLine("===== Bücherliste =====")

        For i As Integer = 0 To bookCount - 1

            Console.WriteLine(
                books(i).ISBN & " | " &
                books(i).Title & " | " &
                books(i).Author & " | " &
                books(i).Status)

        Next

    End Sub

    ''' ----------------------------------------------------------
    ''' <summary>
    ''' Zeigt alle Benutzer an
    ''' </summary>
    Sub ShowUsers()

        Console.WriteLine("===== Benutzerliste =====")

        For i As Integer = 0 To userCount - 1

            Console.WriteLine(users(i).UserID & " | " & users(i).Name)

        Next

    End Sub

    ''' ----------------------------------------------------------
    ''' <summary>
    ''' Erstellt einen neuen Benutzer
    ''' </summary>
    Sub CreateUser()

        If userCount >= 999 Then
            Console.WriteLine("Maximale Benutzerzahl erreicht!")
            Exit Sub
        End If

        Console.WriteLine("Name des neuen Benutzers:")
        Dim name As String = Console.ReadLine()

        Dim newID As String = "U" & (userCount + 1).ToString("000")

        users(userCount).UserID = newID
        users(userCount).Name = name

        userCount += 1

        Console.WriteLine("Benutzer erstellt mit ID: " & newID)

    End Sub

    ''' ----------------------------------------------------------
    ''' <summary>
    ''' Leiht ein Buch aus
    ''' </summary>
    Sub BorrowBook()

        Console.WriteLine("UserID eingeben:")
        Dim userID As String = Console.ReadLine()

        Console.WriteLine("ISBN eingeben:")
        Dim isbn As String = Console.ReadLine()

        For i As Integer = 0 To bookCount - 1

            If books(i).ISBN = isbn Then

                If books(i).Status = "verfügbar" Or books(i).Status = "available" Then

                    books(i).Status = "ausgeliehen"
                    books(i).BorrowedBy = userID

                    Console.WriteLine("Buch erfolgreich ausgeliehen.")

                Else
                    Console.WriteLine("Buch ist bereits ausgeliehen.")
                End If

                Exit Sub

            End If

        Next

        Console.WriteLine("ISBN nicht gefunden.")

    End Sub

    ''' ----------------------------------------------------------
    ''' <summary>
    ''' Gibt ein Buch zurück
    ''' </summary>
    Sub ReturnBook()

        Console.WriteLine("ISBN eingeben:")
        Dim isbn As String = Console.ReadLine()

        For i As Integer = 0 To bookCount - 1

            If books(i).ISBN = isbn Then

                If books(i).Status = "ausgeliehen" Then

                    books(i).Status = "verfügbar"
                    books(i).BorrowedBy = ""

                    Console.WriteLine("Buch zurückgegeben.")

                Else
                    Console.WriteLine("Buch war nicht ausgeliehen.")

                End If

                Exit Sub

            End If

        Next

        Console.WriteLine("ISBN nicht gefunden.")

    End Sub

    ''' ----------------------------------------------------------
    ''' <summary>
    ''' Zeigt alle ausgeliehenen Bücher eines Nutzers
    ''' </summary>
    Sub ShowUserBooks()

        Console.WriteLine("UserID eingeben:")
        Dim userID As String = Console.ReadLine()

        Dim found As Boolean = False

        For i As Integer = 0 To bookCount - 1

            If books(i).BorrowedBy = userID Then

                Console.WriteLine(
                    books(i).ISBN & " | " &
                    books(i).Title)

                found = True

            End If

        Next

        If found = False Then
            Console.WriteLine("Keine Bücher ausgeliehen.")
        End If

    End Sub

End Module