// ricerca min 2

Random randomNumber = new Random();
int[] randomArray = new int[10];
int minNumberPos = 0;
int minNumber = 0;

// metto i numeri randomici nell'array
for (int i = 0; i < randomArray.Length; i++)
{
    randomArray[i] = randomNumber.Next(1, 255);
}
minNumber = randomArray[0];

// trovo il minimo
for (int i = 0; i < randomArray.Length; i++)
{
    if (randomArray[i] < minNumber)
    {
        minNumber = randomArray[i];
        minNumberPos = i;
    }
}

// stampa
Console.Write("Nell'array, composto dai seguenti 10 elementi: [ ");
for (int i = 0; i < randomArray.Length; i++)
{
    Console.Write($"{randomArray[i]} ");
}

Console.Write($"] l'indice del minimo è: {minNumberPos}");