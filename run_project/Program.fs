/// ============================================================
///  Program.fs
///  The entry point: this is where the program starts.
///  It only starts the WinForms engine and opens MainForm.
/// ============================================================
module Program

open System.Windows.Forms

[<EntryPoint>]
let main _ =
    // high-DPI screens: keep the text sharp
    Application.SetHighDpiMode(HighDpiMode.SystemAware) |> ignore
    // use the modern Windows look for buttons and boxes
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)
    // open the main window; the program runs until it is closed
    Application.Run(new MainForm.MainForm())
    0
