open System

// Функция проверки наличия цифры в числе
let rec isDigitInNumber number digit =
    let absNumber = abs number 
    if absNumber <= 0 then
        false
    elif absNumber % 10 = digit then
        true // Последняя цифра совпадает с искомой
    else
        isDigitInNumber (absNumber / 10) digit


// Функция подсчёта суммы чисел с заданой цифрой
let sumOfNumbers numbers digit = 
    Seq.fold (fun acc x ->
        if isDigitInNumber x digit then 
            acc + x
        else 
            acc
    ) 0 numbers

// Функция проверки ввода цифры
let isValidDigit (input: string) : bool =
    match Int32.TryParse(input) with
    | true, number when number >= 0 && number <= 9 -> true
    | _ -> false

// Функция проверки ввода целого числа
let isValidNumber (input: string) : bool =
    match Int32.TryParse(input) with
    | true, number -> true
    | _ -> false

// Функция ввода числа
let rec digitInput () =
    let input = Console.ReadLine()
    if isValidDigit input then
        Int32.Parse(input)  // Возвращаем число
    else
        printf "Неверный ввод. Введите заново: "
        digitInput() // Рекурсивный вызов

// Функция ввода целого числа
let rec numberInput () =
    let input = Console.ReadLine()
    if isValidNumber input then
        Int32.Parse(input)  // Возвращаем число
    else
        printf "Неверный ввод. Введите заново: "
        numberInput() // Рекурсивный вызов

[<EntryPoint>] 
let main args =  
    printf "Введите начало последовательности: "
    let start = numberInput()
    printf "Введите конец последовательности: "
    let finish = numberInput()
    printf "Введите шаг последовательности: "
    let step = numberInput()

    let numbers = seq {start..step..finish}
    printfn "Получившаяся последовательность: "
    for i in numbers do printf $"{i} "

    printf "\r\nВведите цифру: "
    let digit = digitInput()

    let sum = sumOfNumbers numbers digit
    printfn "Сумма чисел с цифрой %i = %i:" digit sum
    0

