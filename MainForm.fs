/// ============================================================
///  MainForm.fs
///  The Windows Forms user interface.
///
///  This is the ONLY file that uses `mutable`, and only for the
///  current state of the screen (which store we are showing and
///  what the user typed in the search box). The store itself is
///  still a Map: every add/update/delete builds a NEW Map and we
///  just point the variable at it.
/// ============================================================
module MainForm

open System
open System.Drawing
open System.Windows.Forms
open ContactStore

type MainForm() as this =
    inherit Form()

    // ---------------- state of the screen ----------------
    let mutable store : Store = ContactStore.empty   // contacts we are showing
    let mutable mode  : SearchMode = ByName          // search by name or by phone
    let mutable term  : string = ""                  // current search text
    let mutable loading = false                      // true while the grid is refilled

    // ---------------- top bar: search ----------------
    let lblSearch  = new Label(Text = "Search:", AutoSize = true, Location = Point(14, 20))
    let txtSearch  = new TextBox(Location = Point(78, 16), Width = 240)
    let cmbMode    = new ComboBox(Location = Point(330, 16), Width = 140,
                                  DropDownStyle = ComboBoxStyle.DropDownList)
    let btnSearch  = new Button(Text = "Search", Location = Point(482, 15), Width = 86, Height = 28)
    let btnShowAll = new Button(Text = "Show all", Location = Point(576, 15), Width = 96, Height = 28)
    let topPanel   = new Panel(Dock = DockStyle.Fill)

    // ---------------- centre: the table of contacts ----------------
    let grid = new DataGridView(Dock = DockStyle.Fill)

    // ---------------- right side: the contact form ----------------
    let lblTitle  = new Label(Text = "Contact details", AutoSize = true, Location = Point(16, 14),
                              Font = new Font("Segoe UI", 11.0f, FontStyle.Bold))
    let lblName   = new Label(Text = "Name", AutoSize = true, Location = Point(16, 50))
    let txtName   = new TextBox(Location = Point(16, 72), Width = 282)
    let lblPhone  = new Label(Text = "Phone", AutoSize = true, Location = Point(16, 110))
    let txtPhone  = new TextBox(Location = Point(16, 132), Width = 282)
    let lblEmail  = new Label(Text = "Email", AutoSize = true, Location = Point(16, 170))
    let txtEmail  = new TextBox(Location = Point(16, 192), Width = 282)
    let btnAdd    = new Button(Text = "Add", Location = Point(16, 244), Width = 88, Height = 34)
    let btnUpdate = new Button(Text = "Update", Location = Point(113, 244), Width = 88, Height = 34)
    let btnDelete = new Button(Text = "Delete", Location = Point(210, 244), Width = 88, Height = 34)
    let btnClear  = new Button(Text = "Clear", Location = Point(16, 288), Width = 88, Height = 34)
    let lblHint   = new Label(Text = "Select a row to load it, change the\nfields, then press Update.",
                              AutoSize = true, Location = Point(16, 344), ForeColor = Color.Gray)
    let rightPanel = new Panel(Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke)

    // ---------------- bottom: status line ----------------
    let statusLabel = new Label(Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                                Padding = new Padding(12, 0, 0, 0))

    // ---------------- layout container ----------------
    let layout = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3)

    /// Refill the grid from the store, using the current search settings.
    let refreshGrid () =
        loading <- true
        grid.Rows.Clear()
        let contacts = ContactStore.search mode term store
        for c in contacts do
            let index = grid.Rows.Add(c.Name, c.Phone, c.Email)
            grid.Rows.[index].Tag <- c.Id          // remember which contact this row is
        statusLabel.Text <- sprintf "Shown: %d      Total contacts: %d" contacts.Length (ContactStore.count store)
        loading <- false

    /// Empty the three text boxes.
    let clearFields () =
        txtName.Clear()
        txtPhone.Clear()
        txtEmail.Clear()

    /// The Id of the selected row, if a row is selected.
    /// Option<int>: Some id, or None when nothing is selected.
    let selectedId () : int option =
        if grid.SelectedRows.Count = 0 then None
        else
            match grid.SelectedRows.[0].Tag with
            | :? int as id -> Some id      // type test: is the Tag an int?
            | _ -> None

    /// Small helper for message boxes.
    let tell (title: string) (text: string) (icon: MessageBoxIcon) =
        MessageBox.Show(text, title, MessageBoxButtons.OK, icon) |> ignore

    do
        // ============ the window itself ============
        this.Text <- "Contact Management System  -  F# / Windows Forms"
        this.Font <- new Font("Segoe UI", 10.0f)          // set the font first
        this.ClientSize <- new Size(980, 600)             // then the window size
        this.MinimumSize <- new Size(860, 520)
        this.StartPosition <- FormStartPosition.CenterScreen

        // ============ top bar ============
        topPanel.BackColor <- Color.White
        topPanel.Controls.Add(lblSearch)
        topPanel.Controls.Add(txtSearch)
        topPanel.Controls.Add(cmbMode)
        topPanel.Controls.Add(btnSearch)
        topPanel.Controls.Add(btnShowAll)
        cmbMode.Items.Add("By name")  |> ignore
        cmbMode.Items.Add("By phone") |> ignore
        cmbMode.SelectedIndex <- 0

        // ============ grid ============
        grid.ReadOnly <- true
        grid.AllowUserToAddRows <- false
        grid.AllowUserToDeleteRows <- false
        grid.AllowUserToResizeRows <- false
        grid.MultiSelect <- false
        grid.SelectionMode <- DataGridViewSelectionMode.FullRowSelect
        grid.AutoGenerateColumns <- false
        grid.AutoSizeColumnsMode <- DataGridViewAutoSizeColumnsMode.Fill
        grid.RowHeadersVisible <- false
        grid.BackgroundColor <- Color.White
        grid.BorderStyle <- BorderStyle.None
        grid.Columns.Add("Name", "Name")   |> ignore
        grid.Columns.Add("Phone", "Phone") |> ignore
        grid.Columns.Add("Email", "Email") |> ignore
        grid.Columns.[0].FillWeight <- 30.0f
        grid.Columns.[1].FillWeight <- 30.0f
        grid.Columns.[2].FillWeight <- 40.0f

        // ============ right panel ============
        rightPanel.Controls.Add(lblTitle)
        rightPanel.Controls.Add(lblName)
        rightPanel.Controls.Add(txtName)
        rightPanel.Controls.Add(lblPhone)
        rightPanel.Controls.Add(txtPhone)
        rightPanel.Controls.Add(lblEmail)
        rightPanel.Controls.Add(txtEmail)
        rightPanel.Controls.Add(btnAdd)
        rightPanel.Controls.Add(btnUpdate)
        rightPanel.Controls.Add(btnDelete)
        rightPanel.Controls.Add(btnClear)
        rightPanel.Controls.Add(lblHint)

        // colours for the action buttons (green / blue / red)
        for b, colour in [ btnAdd, Color.FromArgb(46, 125, 50)
                           btnUpdate, Color.FromArgb(21, 101, 192)
                           btnDelete, Color.FromArgb(198, 40, 40) ] do
            b.FlatStyle <- FlatStyle.Flat
            b.FlatAppearance.BorderSize <- 0
            b.BackColor <- colour
            b.ForeColor <- Color.White

        // ============ layout ============
        layout.ColumnStyles.Clear()
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100.0f)) |> ignore
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330.0f)) |> ignore
        layout.RowStyles.Clear()
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58.0f))  |> ignore
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100.0f))  |> ignore
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30.0f))  |> ignore

        layout.Controls.Add(topPanel, 0, 0)
        layout.SetColumnSpan(topPanel, 2)
        layout.Controls.Add(grid, 0, 1)
        layout.Controls.Add(rightPanel, 1, 1)
        layout.Controls.Add(statusLabel, 0, 2)
        layout.SetColumnSpan(statusLabel, 2)
        this.Controls.Add(layout)

        // ============ events ============

        // clicking a row loads that contact into the form
        grid.SelectionChanged.Add(fun _ ->
            if not loading then
                match selectedId () with
                | None -> ()
                | Some id ->
                    match ContactStore.findById id store with
                    | None -> ()
                    | Some c ->
                        txtName.Text  <- c.Name
                        txtPhone.Text <- c.Phone
                        txtEmail.Text <- c.Email)

        // ADD: build a new store, then point `store` at it
        btnAdd.Click.Add(fun _ ->
            match ContactStore.add txtName.Text txtPhone.Text txtEmail.Text store with
            | Error message -> tell "Cannot add" message MessageBoxIcon.Warning
            | Ok newStore ->
                store <- newStore
                clearFields ()
                refreshGrid ()
                statusLabel.Text <- "Contact added.")

        // UPDATE: take the Id of the selected row + the text in the form
        btnUpdate.Click.Add(fun _ ->
            match selectedId () with
            | None -> tell "Nothing selected" "Select a contact in the table first." MessageBoxIcon.Information
            | Some id ->
                let edited = { Id = id
                               Name  = txtName.Text
                               Phone = txtPhone.Text
                               Email = txtEmail.Text }
                match ContactStore.update edited store with
                | Error message -> tell "Cannot update" message MessageBoxIcon.Warning
                | Ok newStore ->
                    store <- newStore
                    refreshGrid ()
                    statusLabel.Text <- "Contact updated.")

        // DELETE: ask first, then remove it
        btnDelete.Click.Add(fun _ ->
            match selectedId () with
            | None -> tell "Nothing selected" "Select a contact in the table first." MessageBoxIcon.Information
            | Some id ->
                let answer = MessageBox.Show("Delete this contact?", "Confirm delete",
                                             MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                if answer = DialogResult.Yes then
                    store <- ContactStore.delete id store
                    clearFields ()
                    refreshGrid ()
                    statusLabel.Text <- "Contact deleted.")

        // CLEAR: empty the form only, nothing is deleted
        btnClear.Click.Add(fun _ ->
            clearFields ()
            grid.ClearSelection ()
            statusLabel.Text <- "Form cleared.")

        // SEARCH: read the mode + the text, then refill the grid
        btnSearch.Click.Add(fun _ ->
            mode <- (if cmbMode.SelectedIndex = 1 then ByPhone else ByName)
            term <- txtSearch.Text
            refreshGrid ()
            statusLabel.Text <- sprintf "Search results: %d" (ContactStore.search mode term store).Length)

        // Enter inside the search box also searches
        txtSearch.KeyDown.Add(fun e ->
            if e.KeyCode = Keys.Enter then
                btnSearch.PerformClick ()
                e.SuppressKeyPress <- true)

        // SHOW ALL: clear the search and show everything again
        btnShowAll.Click.Add(fun _ ->
            txtSearch.Clear ()
            term <- ""
            refreshGrid ()
            statusLabel.Text <- "Showing all contacts.")

        // first paint
        refreshGrid ()
        statusLabel.Text <- "Ready."
