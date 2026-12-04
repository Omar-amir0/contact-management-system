/// ============================================================
///  ContactStore.fs
///  The "logic" part of the project: the data model and the
///  pure functions that work on it. There is no UI code here,
///  and no function ever changes the data it receives - every
///  function returns a NEW value (immutable data).
/// ============================================================
module ContactStore

/// ------------------------------------------------------------
/// 1) RECORD
/// A record is F#'s immutable data type: a fixed set of named
/// fields. Once a Contact is created you cannot change a field;
/// you make a copy with the changed field instead (see `update`).
/// ------------------------------------------------------------
type Contact = {
    Id    : int      // internal id, never shown to the user
    Name  : string
    Phone : string
    Email : string
}

/// ------------------------------------------------------------
/// 2) MAP
/// Map<int, Contact> is an immutable dictionary:
///   key   = Id
///   value = the Contact
/// All operations return a new Map, so the old one stays intact.
/// ------------------------------------------------------------
type Store = Map<int, Contact>

/// The empty store - the program starts with no contacts.
let empty : Store = Map.empty

/// Number of contacts in the store.
let count (store: Store) : int = Map.count store

/// ------------------------------------------------------------
/// 3) SMALL HELPERS (private = only usable inside this module)
/// ------------------------------------------------------------
/// Remove spaces from both ends of a string (and never crash on null).
let private trim (s: string) = if isNull s then "" else s.Trim()

/// Does `text` contain `term`? Case-insensitive, so "ali" finds "Ali".
let private contains (term: string) (text: string) =
    text.IndexOf(term, System.StringComparison.OrdinalIgnoreCase) >= 0

/// ------------------------------------------------------------
/// 4) VALIDATION
/// Result<unit, string> means "either success (Ok) or an error
/// message (Error)". We use pattern matching on a tuple to check
/// the three fields in one go.
/// ------------------------------------------------------------
let validate (name: string) (phone: string) (email: string) : Result<unit, string> =
    match trim name, trim phone, trim email with
    | "", _, _ -> Error "Name is required."
    | _, "", _ -> Error "Phone number is required."
    | _, _, e when e <> "" && not (e.Contains("@")) -> Error "Email is not valid (it must contain @)."
    | _ -> Ok ()

/// Next free Id = (biggest Id in the store) + 1.
let private nextId (store: Store) : int =
    if Map.isEmpty store then 1
    else (store |> Map.toList |> List.map fst |> List.max) + 1

/// ------------------------------------------------------------
/// 5) ADD  (creates a new Contact and a new Map)
/// ------------------------------------------------------------
let add (name: string) (phone: string) (email: string) (store: Store) : Result<Store, string> =
    match validate name phone email with
    | Error message -> Error message
    | Ok () ->
        let contact = {
            Id    = nextId store
            Name  = trim name
            Phone = trim phone
            Email = trim email
        }
        // Map.add returns a NEW map that contains the old entries plus this one.
        Ok (Map.add contact.Id contact store)

/// ------------------------------------------------------------
/// 6) UPDATE  (replaces the contact that has the same Id)
/// Pattern matching on Option: Some = found, None = not found.
/// ------------------------------------------------------------
let update (contact: Contact) (store: Store) : Result<Store, string> =
    match validate contact.Name contact.Phone contact.Email with
    | Error message -> Error message
    | Ok () ->
        match Map.tryFind contact.Id store with
        | None -> Error "That contact no longer exists."
        | Some _ -> Ok (Map.add contact.Id contact store)

/// ------------------------------------------------------------
/// 7) DELETE
/// Map.remove returns a new Map without that key. If the key is
/// not there, the returned Map is simply unchanged.
/// ------------------------------------------------------------
let delete (id: int) (store: Store) : Store = Map.remove id store

/// ------------------------------------------------------------
/// 8) READ
/// ------------------------------------------------------------
/// Find one contact by Id. Returns Option<Contact>.
let findById (id: int) (store: Store) : Contact option = Map.tryFind id store

/// Every contact, sorted by name.
let all (store: Store) : Contact list =
    store
    |> Map.toList
    |> List.map snd
    |> List.sortBy (fun c -> c.Name)

/// ------------------------------------------------------------
/// 9) SEARCH - the "functional programming" part
///
/// `searchWith` takes a FUNCTION (Contact -> bool) as a parameter.
/// That is a first-class function: functions are values, they can
/// be passed to other functions. List.filter applies it to every
/// contact and keeps the ones that return true.
///
/// Because the predicate is a parameter, the same search function
/// works for any field - name, phone, email, or anything later.
/// ------------------------------------------------------------
let searchWith (predicate: Contact -> bool) (store: Store) : Contact list =
    store
    |> Map.toList
    |> List.map snd
    |> List.filter predicate
    |> List.sortBy (fun c -> c.Name)

/// Search by name (part of the name is enough).
let searchByName (term: string) (store: Store) : Contact list =
    let t = trim term
    if t = "" then all store
    else searchWith (fun c -> contains t c.Name) store

/// Search by phone number (part of the number is enough).
let searchByPhone (term: string) (store: Store) : Contact list =
    let t = trim term
    if t = "" then all store
    else searchWith (fun c -> contains t c.Phone) store

/// Which field the user wants to search in.
/// A discriminated union: a value that is exactly one of these cases.
type SearchMode =
    | ByName
    | ByPhone

/// One search entry point: pattern matching picks the right function.
let search (mode: SearchMode) (term: string) (store: Store) : Contact list =
    match mode with
    | ByName  -> searchByName term store
    | ByPhone -> searchByPhone term store
