
////Console.WriteLine("Hello, World!");
////Console.WriteLine("What's your First Name..?");

////string Name = Console.ReadLine();//user input and readline always returns a string



////Console.WriteLine("Welcome " + Name + ", to our console application...!");

////
////Console.WriteLine($"Welcome {Name.ToUpper()} to our console application...!");

//char ans;
//int num;


//do
//{

//    Console.WriteLine("Enter a Number");
//    num = Convert.ToInt32(Console.ReadLine());
//    if (num % 2 == 0)
//    {
//        Console.WriteLine("Even Number");
//    }
//    else
//    {
//        Console.WriteLine("Odd Number");
//    }
//    Console.WriteLine("Do you want to continue Press y for yes and any key to exit.");


//    ans = Convert.ToChar(Console.ReadLine());

//} while (ans == 'Y' || ans == 'y');




//Arrays fixed size

//int[] numbers = new int[4];// 4 element will come in this array
//numbers[0] = 2;
//numbers[1] = 12;
//numbers[2] = 22;
//numbers[3] = 24;
//numbers[4] = 24;

//Console.WriteLine(numbers);

//int[] numbers = new int[4]{ 2, 14, 15, 23 };


//Console.WriteLine(numbers[2]);


//int[] myNumbers = { 2, 14, 15, 23 };

//Console.WriteLine(myNumbers[2]);
//myNumbers[4] = 6; //error

////foreach
//foreach (var num in myNumbers)
//{
//    Console.WriteLine(num * 2);
//}

//var name =55.8979;



//Console.WriteLine(DateTime.UtcNow);

//Console.WriteLine(Math.Pow(2, 2));



//int[] numbers = new int[4];
// C# give default values to uninitialized variables int=0, string = null, bool= true

//Console.WriteLine(numbers);

// mutable
//string[] cities = { "Karachi", "Lahore", "Rawalpindi", "Sialkot", "Multan", "Sialkot", "Sialkot", "Sialkot", "Sialkot" };


//Console.WriteLine(cities.Length);
//Array.Sort(cities);
//Array.Reverse(cities);


//foreach (var city in cities)
//{
//    Console.WriteLine(city);
//}



//Console.WriteLine(Array.IndexOf(cities, "Sialkot"));//
//Console.WriteLine(Array.LastIndexOf(cities, "Sialkot"));//



//Console.WriteLine(cities);




//for (int i = 0; i < cities.Length; i++)
//{
//    Console.WriteLine(cities[i]);
//}




//Multidimensional Arrays (Array inside an array) 2D, 3D etc...
//
int[,] TopMarks =
{
    { 88, 89},
    { 92, 98},
    { 78, 87},
    { 99, 100}

};
//[4,2]

//Console.WriteLine(TopMarks[1,1]);
//4 x 2

//0 0
//1 1
//2 2
//3 3


//Console.WriteLine(TopMarks[3,0]);


//for (int i = 0; i < TopMarks.GetLength(0); i++)
//{
//    Console.WriteLine("row started");
//    for (int j = 0; j < TopMarks.GetLength(1); j++)
//    {
//        Console.WriteLine(TopMarks[i, j]);


//    }
//    Console.WriteLine("row ended");
//}



//for (int i = 0; i < TopMarks.GetLength(0); i++)
//{
//    Console.WriteLine($"Printing {i + 1} array");
//    //Console.WriteLine();
//    for (int j = 0; j < TopMarks.GetLength(1); j++)
//    {
//        Console.WriteLine(TopMarks[i, j]);
//    }
//    Console.WriteLine();

//}


//Jagged Array (Sizes of subarrays is not fixed) 2D:
//string[,] skillSet  Multidimensional



//string[][] skillSet =
//{
//    new string[4]{"C#","Sql","Php","Html"},
//    new string[1]{"php"},
//    new string[2]{"Css","Java"},
//    new string[3]{"Javascript","Sql","Php"}
//};

////bool[] numbers = { true,false };

//Console.WriteLine(skillSet[3][1]);

////var dexides the dataype of variable on runtime

//foreach (var skills in skillSet)
//{
//    foreach (var skill in skills)
//    {

//        Console.WriteLine(skill);
//    }
//}

//try
//{
//    Console.WriteLine("Have u recited durood sharif?  Press 1 for yes and 2 for no");
//    int ans = Int32.Parse(Console.ReadLine());
//    switch (ans)
//    {
//        case 1:
//            Console.WriteLine("Masha Allah");
//            break;
//        case 2:
//            Console.WriteLine("Barai meherbani prh lein..");
//            break;
//        default:
//            Console.WriteLine("Please answer in 1 or 2.");
//            break;



//    } 
//}
//catch (Exception e)
//{
//    //Console.WriteLine(e);
//    Console.WriteLine("Invalid Input");

//}
//finally
//{
//    Console.WriteLine("Thanks for using our program.");

//}



//Functions  


//Functions
//1. User Defined
//add();


//1.No Return no Parameters
//return type function name () { body }



//void Greet()
//{
//    Console.WriteLine("Hi Haris, Welcome to Our Console.");
//}

//Greet();


//2. No Return with Parameters
//void Greet(string name)//Parameter
//{
//    Console.WriteLine($"Hi {name}, Welcome to Our Console.");//interpolation
//}


//Greet("Javed");

//Greet("Talha");//Arguement
//Greet("Adnan");//Arguement
//Greet("Haseeb");//Arguement


//3. Return no Parameters

//string Greet()
//{
//    return ("Hi User, Welcome to Our Console.");
//}

//Console.WriteLine(Greet());



//string msg = Greet();
//Console.WriteLine(msg.ToUpper());


//float Greet()
//{
//    return (0.234f);
//}

//Console.WriteLine(Greet());

//float msg = Greet();
//Console.WriteLine(msg);









//4. Return with Parameters

//string Greet(string name, byte age) // -127 to 128   or  0  to 256
//{
//    return ($"Hi {name}, Welcome to Our Console.\n Your age is: {age}");
//}

//string msg = Greet("Jalal", 78);
//Console.WriteLine(msg.ToUpper());



//2. Pre Defined

//Math.Sqrt(49);
//Console.WriteLine("hi");


//double Power(int number, int power)
//{
//    double result = 1;

//    for (int i = 1; i <= power; i++)
//    {

//        result = number * result;
//    }
//    return (result);

//}

//Console.WriteLine(Power(7,5));
//Console.WriteLine(Math.Pow(7,5));


//1.Make 2 jagged arrays.

//2.Create a function to print them.


//exception handling(try | catch )
//try
//{
//    //Code to execute
//    Console.WriteLine("Enter a number from 1 to 4");
//    int number = Convert.ToInt32(Console.ReadLine());
//    switch (number)
//    {
//        case 1:
//            Console.WriteLine("Hi");
//            break;
//        case 2:

//            Console.WriteLine("Hi , Hi");

//            break;
//        case 3:
//            Console.WriteLine("Hi,hello, hi");
//            break;
//        case 4:
//            Console.WriteLine("Hi,hello, hi, hello");
//            break;

//        default:
//            Console.WriteLine("bye");
//            break;
//    }
//}
//catch (DivideByZeroException e)
//{
//    //Print a message on exception
//    Console.WriteLine("Can't Divide by zero");

//}
//catch (FormatException e)
//{
//    //Print a message on exception
//    Console.WriteLine("Invalid input we want an integer from you." + e);
//}
//catch (Exception e)
//{
//    //Print a message on exception
//    Console.WriteLine("Oops, Something went wrong.");
//}
//finally
//{
//    Console.WriteLine("Thanks for using our console application. Do recommend it to others :)");
//}



//Collections

//Generics collection
//fixed Datatype
//dynamic size
//List, Dictionary, Stack, Queues

//Non-Generics collection
// Datatype not fixed
//dynamic size
//ArrayList, Hashtable

//using System.Collections;
//using System.Linq;

//Generics
//List

//List<string> SuperCars = new List<string>();

//SuperCars.Add("Ferrari");
//SuperCars.Add("Lamborghini");
//SuperCars.Add("Buggati Chiron");

//Console.WriteLine(SuperCars);

//foreach (string car in SuperCars)
//{
//    Console.WriteLine(car);
//}

//List<string> Cars = new List<string>();

//Cars.Add("Honda civic");
//Cars.Add("Honda Accord");
//Cars.Add("Toyota Camry");
//Cars.Add("toyota Fortuner");
//Cars.Add("Suzuki Cultus");
//Cars.Add("Toyota vitz");


//foreach (string car in Cars)
//{
//    Console.WriteLine(car);
//}

//Cars.Remove("Toyota vitz");
//Console.WriteLine("after removing vitz::");
//foreach (string car in Cars)
//{
//    Console.WriteLine(car);
//}

//Cars.RemoveAt(0);
//Console.WriteLine("After removing 0 index value");
//foreach (string car in Cars)
//{
//    Console.WriteLine(car);
//}



//Console.WriteLine(Cars.Contains("Toyota vitz"));


//Cars.Insert(1, "Toyota Revo");

//foreach (string car in Cars)
//{
//    Console.WriteLine(car);
//}


//Console.WriteLine(Cars.Contains("Toyota Revo"));

//Cars.AddRange(SuperCars);



//foreach (string car in Cars)
//{
//    Console.WriteLine(car);
//}


//Cars.RemoveRange(0,3);

//foreach (string car in Cars)
//{
//    Console.WriteLine(car);
//}


//Cars.Clear();

//Console.WriteLine(Cars.Contains("Toyota Revo"));


//Console.WriteLine(Cars[4]);



// Create two list of students and their marks make sure to insert equal records in
// both lists.

// Write a function to find a student whether it is in list or not.
//findStudent("haris");
// apply remove and insert methods too.





//foreach (string car in Cars)
//{
//    Console.WriteLine(car);
//}


//Queues  (fifo: first in first out)

//Queue<string> names = new Queue<string>();

//names.Enqueue("Haris");
//names.Enqueue("ahmed");
//names.Enqueue("ashar");
//names.Enqueue("rayan");
//names.Enqueue("yaheya");
//names.Enqueue("abdullah");
//names.Enqueue("talha");
//names.Enqueue("danish");
//names.Enqueue("sohaib");


//names.Dequeue();
//names.Dequeue();
//names.Dequeue();
//names.Dequeue();

////names.Clear();

//foreach (string item in names)
//{
//    Console.WriteLine(item);
//}



//Stack (lifo: last in first out)

//Stack<string> SecondRow = new Stack<string>();

//SecondRow.Push("Aisha");
//SecondRow.Push("ashbal");
//SecondRow.Push("mariam");
//SecondRow.Push("muzammil");
//SecondRow.Push("basit");



//SecondRow.Pop();
//SecondRow.Pop();
//SecondRow.Pop();
//SecondRow.Pop();

////SecondRow.Clear();

//foreach (string item in SecondRow)
//{
//    Console.WriteLine(item);
//}
//foreach (string item in SecondRow)
//{
//    Console.WriteLine(item);
//}


//using System.Collections;
//Dictionaries (Generics)
Dictionary<string, string> user = new Dictionary<string, string>();




user.Add("username", "harisnaseer24");
user.Add("email", "harisnaseer24@gmail.com");
user.Add("pass", "abcdefghij");
user.Add("role", "admin");
user.Add("image", "harisnaseer.jpg");


//user.Remove("image");
Console.WriteLine(user["role"]);

foreach (var item in user)
{

    string[] test = (item.ToString()).Split(",");// ["[username" ," harisnaseer24]"]

    string key = test[0].Trim('[');

    string value = test[1].Trim(']');
    //Console.WriteLine(key);
    //Console.WriteLine(value);
    Console.WriteLine($"The property is : {key} and  value is : {value}");//interpolation

}





