open System

// Функция заполнение последовательности из строк
let fillSeq n = seq {
    for i in 1..n do
        yield sprintf "String%d" i
}

// Функция проверки ввода
let isValidInput (input: string) : bool =
    match Int32.TryParse(input) with
    | true, number when number >= 0 -> true
    | _ -> false


// Функция ввода 
let rec getValidInput () =
    printf "Введите количество слов: "
    let input = Console.ReadLine()
    if isValidInput input then
        Int32.Parse(input)  // Возвращаем число
    else
        printfn "Неверный ввод. Введите заново"
        getValidInput()  // Рекурсивный вызов

[<EntryPoint>] 
let main args =  
    let n = getValidInput()
    let seqOfStrings = fillSeq n
    let seqOfLength = Seq.map String.length seqOfStrings

    printfn "Последовательность строк:"
    for i in seqOfStrings do printf $"{i} "

    printfn "\r\nПоследовательность длин строк:"
    for i in seqOfLength do printf $"{i} "
    //printf "%A" listOfLength
    0
