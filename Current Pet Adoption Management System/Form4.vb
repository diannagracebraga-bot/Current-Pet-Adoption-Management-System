Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Public Class Form4

    Private selectedImagePath As String = ""
    Public isEditMode As Boolean = False

    Private Sub ClearRadioButtons()

        rbFemale.Checked = False
        rbMale.Checked = False

        rbPetsYes.Checked = False
        rbPetsNo.Checked = False

        rbVacYes.Checked = False
        rbVacNo.Checked = False

        rbTemp1.Checked = False
        rbTemp2.Checked = False
        rbTemp3.Checked = False
        rbTemp4.Checked = False
        rbTemp5.Checked = False

        rbCling1.Checked = False
        rbCling2.Checked = False
        rbCling3.Checked = False
        rbCling4.Checked = False
        rbCling5.Checked = False

    End Sub

    Sub loadPetForEdit()
        Try
            openCon()
            cmd.Connection = con
            cmd.CommandText = "SELECT * FROM pets_tbl WHERE id = '" & selectedPetID & "'"

            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            If reader.Read() Then

                txtName.Text = reader("name").ToString()
                cboSpecies.Text = reader("species").ToString()
                txtBreed.Text = reader("breed").ToString()
                txtAge.Text = reader("age").ToString()
                cboSize.Text = reader("size").ToString()
                txtColor.Text = reader("color").ToString()

                txtOwner.Text = reader("owner_name").ToString()
                txtPhone.Text = reader("owner_phone").ToString()
                txtCity.Text = reader("owner_city").ToString()
                txtEmail.Text = reader("owner_email").ToString()

                cboVacStatus.Text = reader("vaccine_complete").ToString()
                txtVacKind.Text = reader("vaccine_kind").ToString()

                If reader("gender").ToString() = "Female" Then
                    rbFemale.Checked = True
                Else
                    rbMale.Checked = True
                End If

                If reader("live_with_pets").ToString() = "Yes" Then
                    rbPetsYes.Checked = True
                Else
                    rbPetsNo.Checked = True
                End If

                If reader("vaccinated").ToString() = "Yes" Then
                    rbVacYes.Checked = True
                Else
                    rbVacNo.Checked = True
                End If

                Dim temp As Integer = Val(reader("temperament").ToString())

                If temp = 1 Then
                    rbTemp1.Checked = True
                ElseIf temp = 2 Then
                    rbTemp2.Checked = True
                ElseIf temp = 3 Then
                    rbTemp3.Checked = True
                ElseIf temp = 4 Then
                    rbTemp4.Checked = True
                Else
                    rbTemp5.Checked = True
                End If

                Dim cling As Integer = Val(reader("clinginess").ToString())

                If cling = 1 Then
                    rbCling1.Checked = True
                ElseIf cling = 2 Then
                    rbCling2.Checked = True
                ElseIf cling = 3 Then
                    rbCling3.Checked = True
                ElseIf cling = 4 Then
                    rbCling4.Checked = True
                Else
                    rbCling5.Checked = True
                End If

            End If

            reader.Close()

        Catch ex As Exception
            MessageBox.Show("Error loading pet information: " & ex.Message)
        Finally
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub
    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not isLoggedIn Then
            MessageBox.Show("Please log in first to add a pet for adoption.", "Login Required", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Form2.Show()
            Me.Hide()
            Return
        End If

        ClearRadioButtons()

        If isEditMode Then
            btnSave.Text = "Update Pet"
            loadPetForEdit()
        Else
            btnSave.Text = "Save"

            If Not String.IsNullOrEmpty(currentUser) Then
                txtOwner.Text = currentUser
            End If
        End If
    End Sub

    Private Sub Form4_VisibleChanged(sender As Object, e As EventArgs) Handles MyBase.VisibleChanged
        If Me.Visible Then
            If Not isLoggedIn Then
                MessageBox.Show("Please log in first to add a pet for adoption.", "Login Required", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Form2.Show()
                Me.Hide()
                Return
            End If
            If Not isEditMode Then
                If Not String.IsNullOrEmpty(currentUser) Then
                    txtOwner.Text = currentUser
                End If
            End If
        End If
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Form1.Show()
        Me.Hide()
    End Sub

    Private Sub btnRecords_Click(sender As Object, e As EventArgs)
        Form5.Show()
        Me.Hide()
    End Sub

    Private Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Dim ofd As New OpenFileDialog()
        ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
        ofd.Title = "Select Pet Photo"
        If ofd.ShowDialog() = DialogResult.OK Then
            Try
                selectedImagePath = ofd.FileName
                picPet.Image = Image.FromFile(ofd.FileName)
            Catch ex As Exception
                MessageBox.Show("Failed to load image: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim pName As String = txtName.Text.Trim()
        Dim pSpecies As String = cboSpecies.Text.Trim()
        Dim pBreed As String = txtBreed.Text.Trim()
        Dim pAge As String = txtAge.Text.Trim()
        Dim pSize As String = cboSize.Text.Trim()
        Dim pColor As String = txtColor.Text.Trim()

        Dim oName As String = txtOwner.Text.Trim()
        Dim oPhone As String = txtPhone.Text.Trim()
        Dim oCity As String = txtCity.Text.Trim()
        Dim oEmail As String = txtEmail.Text.Trim()

        If pName = "" Or pSpecies = "" Or pAge = "" Then
            MessageBox.Show("Please enter the pet's name, species, and age.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtName.Focus()
            Return
        End If

        If oName = "" Or oPhone = "" Then
            MessageBox.Show("Please enter the owner's name and contact number.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtOwner.Focus()
            Return
        End If

        Dim pGender As String = "Male"
        If rbFemale.Checked Then
            pGender = "Female"
        End If

        Dim pLivePets As String = "Yes"
        If rbPetsNo.Checked Then
            pLivePets = "No"
        End If

        Dim pVaccinated As String = "Yes"
        If rbVacNo.Checked Then
            pVaccinated = "No"
        End If

        Dim pVacComplete As String = cboVacStatus.Text.Trim()
        Dim pVacKind As String = txtVacKind.Text.Trim()

        Dim pTemp As Integer = 3
        If rbTemp1.Checked Then
            pTemp = 1
        ElseIf rbTemp2.Checked Then
            pTemp = 2
        ElseIf rbTemp3.Checked Then
            pTemp = 3
        ElseIf rbTemp4.Checked Then
            pTemp = 4
        ElseIf rbTemp5.Checked Then
            pTemp = 5
        End If

        Dim pCling As Integer = 3
        If rbCling1.Checked Then
            pCling = 1
        ElseIf rbCling2.Checked Then
            pCling = 2
        ElseIf rbCling3.Checked Then
            pCling = 3
        ElseIf rbCling4.Checked Then
            pCling = 4
        ElseIf rbCling5.Checked Then
            pCling = 5
        End If

        Dim dateAdded As String = DateTime.Now.ToString("yyyy-MM-dd")

        Try
            openCon()
            cmd.Connection = con

            If isEditMode Then

                cmd.CommandText = "UPDATE pets_tbl SET " &
                      "name='" & pName & "', " &
                      "species='" & pSpecies & "', " &
                      "breed='" & pBreed & "', " &
                      "age='" & pAge & "', " &
                      "gender='" & pGender & "', " &
                      "size='" & pSize & "', " &
                      "color='" & pColor & "', " &
                      "live_with_pets='" & pLivePets & "', " &
                      "vaccinated='" & pVaccinated & "', " &
                      "vaccine_kind='" & pVacKind & "', " &
                      "vaccine_complete='" & pVacComplete & "', " &
                      "temperament='" & pTemp & "', " &
                      "clinginess='" & pCling & "', " &
                      "owner_name='" & oName & "', " &
                      "owner_phone='" & oPhone & "', " &
                      "owner_city='" & oCity & "', " &
                      "owner_email='" & oEmail & "' " &
                      "WHERE id='" & selectedPetID & "'"

                cmd.ExecuteNonQuery()

                MessageBox.Show("Pet updated successfully!")
                Me.Close()
                Return

            End If

            cmd.CommandText = "INSERT INTO pets_tbl (name, species, breed, age, gender, size, color, live_with_pets, vaccinated, vaccine_kind, vaccine_complete, temperament, clinginess, owner_name, owner_phone, owner_city, owner_email, status, date_added) VALUES (" &
                              "'" & pName.Replace("'", "''") & "', " &
                              "'" & pSpecies.Replace("'", "''") & "', " &
                              "'" & pBreed.Replace("'", "''") & "', " &
                              "'" & pAge.Replace("'", "''") & "', " &
                              "'" & pGender & "', " &
                              "'" & pSize & "', " &
                              "'" & pColor.Replace("'", "''") & "', " &
                              "'" & pLivePets & "', " &
                              "'" & pVaccinated & "', " &
                              "'" & pVacKind.Replace("'", "''") & "', " &
                              "'" & pVacComplete & "', " &
                              pTemp & ", " &
                              pCling & ", " &
                              "'" & oName.Replace("'", "''") & "', " &
                              "'" & oPhone.Replace("'", "''") & "', " &
                              "'" & oCity.Replace("'", "''") & "', " &
                              "'" & oEmail.Replace("'", "''") & "', " &
                              "'Pending Review', " &
                              "'" & dateAdded & "')"
            cmd.ExecuteNonQuery()

            ' Save uploaded photo if selected
            If selectedImagePath <> "" AndAlso File.Exists(selectedImagePath) Then
                Dim imgFolder As String = Path.Combine(Application.StartupPath, "images")
                If Not Directory.Exists(imgFolder) Then
                    Directory.CreateDirectory(imgFolder)
                End If
                Dim destPath As String = Path.Combine(imgFolder, pName.ToLower().Trim() & ".jpg")
                File.Copy(selectedImagePath, destPath, True)
            End If

            MessageBox.Show("Pet listing submitted successfully! Your submission is now in 'Pending Review' status.", "Listing Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information)

            If currentRole = "Admin" Then
                Form6.Show()
                Me.Hide()
            ElseIf currentRole = "User" Then
                Form5.Show()
                Me.Hide()
            End If

        Catch ex As Exception
            MessageBox.Show("Error saving pet to database: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        End Try
    End Sub

End Class
