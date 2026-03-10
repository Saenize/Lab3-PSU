open System.IO

// Функция поиска самого длинного названия файла
let findMaxName directoryPath =
    try
        let allFiles =
            Directory.GetFiles(directoryPath, "*", SearchOption.AllDirectories)
        if allFiles.Length = 0 then
            printfn "В каталоге и подкаталогах нет файлов"
            None
        else
            let longestFile =
                allFiles
                |> Array.map Path.GetFileName
                |> Array.maxBy String.length
            printfn "Самое длинное имя файла: %s" longestFile
            Some longestFile
    with
    | ex ->
        printfn "Ошибка при чтении каталога: %s" ex.Message
        None

        
[<EntryPoint>] 
let main args =  
    printf "Введите путь до каталога: "
    let path = System.Console.ReadLine()
    findMaxName path |> ignore
    0

