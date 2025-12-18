var count = int.Parse(Console.ReadLine());

var previousNum = 0;
var currentNum = 1;

for (int i = 0; i < count; i++) 
{
    Console.Write(previousNum + " ");

    var nextNum = previousNum + currentNum;
    previousNum = currentNum;
    currentNum = nextNum;  
}