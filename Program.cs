using static SplashKitSDK.SplashKit;

// declaring varibles 
int counter = 0, total, avg, num1 = 0, num2;
bool userInp;

// taking user input to intialize everything: 
WriteLine("Entre a number to start: ");
num2 = Convert.ToInt32(ReadLine());

// looping to start calculation and then asking again for inputs

do
{
    // for total 
    total = num1 + num2;
    WriteLine($"Total: {total}");

    // for min
    if (num1 > num2)
    {
        WriteLine($"Min: {num2}");
    }
    else
    {
        WriteLine($"Min: {num1}");
    }

    // for max 
    if (num1 < num2)
    {
        WriteLine($"Max: {num2}");
    }
    else
    {
        WriteLine($"Max: {num1}");
    }

    // for avg. 
    avg = total / 2;
    WriteLine($"Avg: {avg}");


    // counter
    counter++;
    WriteLine($"Counter: {counter}");

    // taking new values 
    WriteLine("Add another value: [true/false]");
    userInp = Convert.ToBoolean(ReadLine());
    if (userInp == true)
    {
        WriteLine("Enter value: ");
        num2 = Convert.ToInt32(ReadLine());
        num1 = total;
    }
} while (userInp == true);