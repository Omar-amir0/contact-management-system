# Contact Management System

A small desktop contact manager built with **F#** and **Windows Forms**. It lets you keep a list of contacts with a name, phone number, and email address.

## What the app does

- Add a contact and require a name and phone number.
- Search contacts by part of a name or phone number. Name search ignores uppercase and lowercase differences.
- Select a contact to edit its details.
- Delete a contact after confirming the deletion.
- Show all contacts in a table.

Contacts are kept in memory while the app is open. They are cleared when you close the app.

## What you need

- A **Windows PC** (the app uses Windows Forms).
- The **.NET 8 SDK for Windows**. Install the SDK, not just the .NET Runtime: <https://dotnet.microsoft.com/download/dotnet/8.0>
- A terminal such as Windows Terminal or PowerShell. **Visual Studio Code** is optional; the app can also be built and run from the terminal.
- Optional for F# editing in VS Code: the **Ionide for F#** extension.

## Run the app

1. Download or clone this repository.
2. Open a terminal in the `run_project` folder (the folder containing `ContactManagement.fsproj`).
3. Run:

   ```powershell
   dotnet run
   ```

The first run may take longer while .NET prepares the project.

## Project files

- `run_project/ContactManagement.fsproj` - F# Windows Forms project settings and compile order.
- `run_project/ContactStore.fs` - Contact data and add, search, update, delete, and validation functions.
- `run_project/MainForm.fs` - The Windows Forms interface and button actions.
- `run_project/Program.fs` - Starts the app.

The contact data uses F# records and an immutable `Map`. The app logic uses functions, pattern matching, `Option`, and `Result` to handle lookup and validation.
