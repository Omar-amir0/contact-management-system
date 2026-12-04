module ContactStoreChecks

open ContactStore

let check name condition =
    if not condition then
        failwith $"FAILED: {name}"
    printfn $"PASS: {name}"

let getStore result =
    match result with
    | Ok store -> store
    | Error message -> failwith $"Expected success but got: {message}"

let aliceStore = add " Alice Smith " "01001234567" "alice@example.com" empty |> getStore
let bobStore = add "Bob Jones" "01112223344" "bob@example.com" aliceStore |> getStore

check "new contact is trimmed and assigned an id" (
    match findById 1 aliceStore with
    | Some contact -> contact.Name = "Alice Smith" && contact.Phone = "01001234567"
    | None -> false)

check "adding returns a new store and preserves the original" (
    count aliceStore = 1 && count bobStore = 2)

check "search by name is partial and case-insensitive" (
    (searchByName "ALICE" bobStore |> List.map (fun contact -> contact.Id)) = [ 1 ])

check "search by phone accepts a partial number" (
    (searchByPhone "1122" bobStore |> List.map (fun contact -> contact.Id)) = [ 2 ])

check "blank name is rejected" (
    match add "   " "0100" "a@example.com" bobStore with
    | Error _ -> true
    | Ok _ -> false)

check "blank phone is rejected" (
    match add "Charlie" " " "c@example.com" bobStore with
    | Error _ -> true
    | Ok _ -> false)

check "email without at sign is rejected" (
    match add "Charlie" "0123" "invalid-email" bobStore with
    | Error _ -> true
    | Ok _ -> false)

let editedAlice = {
    Id = 1
    Name = "Alice Cooper"
    Phone = "01009998877"
    Email = "alice.cooper@example.com"
}

let updatedStore = update editedAlice bobStore |> getStore

check "update changes the contact in the returned store" (
    findById 1 updatedStore = Some editedAlice)

check "update leaves the previous store unchanged" (
    (findById 1 bobStore |> Option.map (fun contact -> contact.Name)) = Some "Alice Smith")

check "update rejects an id that is not in the store" (
    match update { editedAlice with Id = 999 } bobStore with
    | Error _ -> true
    | Ok _ -> false)

let deletedStore = delete 2 updatedStore

check "delete removes the requested contact" (
    findById 2 deletedStore = None && count deletedStore = 1)

check "delete leaves the previous store unchanged" (
    count updatedStore = 2 && (findById 2 updatedStore |> Option.isSome))
