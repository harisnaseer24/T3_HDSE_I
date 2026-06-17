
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
//using System.Collections;

//int[,] TopMarks =
//{
//    { 88, 89},
//    { 92, 98},
//    { 78, 87},
//    { 99, 100}

//};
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
//Dictionary<string, string> user = new Dictionary<string, string>();




//user.Add("username", "harisnaseer24");
//user.Add("email", "harisnaseer24@gmail.com");
//user.Add("pass", "abcdefghij");
//user.Add("role", "admin");
//user.Add("image", "harisnaseer.jpg");


////user.Remove("image");
//Console.WriteLine(user["role"]);

//foreach (var item in user)
//{

//    string[] test = (item.ToString()).Split(",");// ["[username" ," harisnaseer24]"]

//    string key = test[0].Trim('[');

//    string value = test[1].Trim(']');
//    //Console.WriteLine(key);
//    //Console.WriteLine(value);
//    Console.WriteLine($"The property is : {key} and  value is : {value}");//interpolation

//}



//Hashtables (Non generic)(no fixed datatype)



//Hashtable user = new Hashtable();

//dfjkd = 6234@#$!,jhsfkdhfkshfsjdhf  -- algorithm (Hashing Algorithm  blowfish,md5, hS256, r256)



//user.Add("username", "harisnaseer24");
//user.Add("email", "harisnaseer24@gmail.com");
//user.Add("pass", 54544454544);
//user.Add("isadmin", true);
//user.Add(2.45, "harisnaseer.jpg");

//Console.WriteLine(user[2.45]);
//Console.WriteLine(user);
//user.Remove(2.45);


//user.Contains(2.45);//true

//user.ContainsValue("harisnaseer24");//true

////Console.WriteLine(user["role"]);
///

//foreach (DictionaryEntry item in user)
//{
//    Console.WriteLine(item.Key + " : " + item.Value);
//}



//Console.WriteLine(user.GetHashCode());




//ArrayList (Non Generic)(no fixed datatype)

//ArrayList Cars = new ArrayList();

//Cars.Add("Honda civic");
//Cars.Add("Honda Accord");
//Cars.Add("Toyota Camry");
//Cars.Add("toyota Fortuner");
//Cars.Add(240900);
//Cars.Add(0.24f);
//Cars.Add(true);

//Cars.Remove("Toyota vitz");
//Cars.RemoveAt(3);

//Console.WriteLine(Cars.Contains("Toyota Revo"));
//Cars.Insert(1, "Toyota Revo");
//Console.WriteLine(Cars.Contains("Toyota Revo"));
//Cars.RemoveRange(0, 2);
//Cars.Clear();
//Console.WriteLine(Cars.Contains("Toyota Revo"));

//Console.WriteLine(Cars[4]);
//foreach (var car in Cars)
//{
//    Console.WriteLine(car);
//}


//String Methods

//using System.Collections;
//string test = """{ "name": "John Doe"}""";

//Console.WriteLine(test);
//string test = "we are  Learning \"C#\"";
//string test2 = $"we are {{ asdsad}} ";


//Console.WriteLine(test2);
//test = test.Replace("Learning", "Mastering");
//Console.WriteLine(test.Replace("Learning", "Mastering"));
//Console.WriteLine(test);
//Console.WriteLine(test.Replace("C#", "Java"));

//string email = "hdkjhdkjhkhf";
//int age = 75;

//login start
//jmhjhj
//login end


//CODING Best Practices

//Indentation(Readable by using spaces and new lines) 
// Comments //Sir yahan switch case shuru kia ha
// Meaningful identifiers (variable names)
// errors (exception handling) 
// less repeatation


//int a=1; 
//a=a + 1;
//if (a == 1) 
//{ 
//    a = 2; 
//} else if () 
//{ 

//} else {

//}

//Objects and Classes

//int age = 0;

//Aeroplane Boeing707 = new Aeroplane();//default constructor
//Boeing707.takeOff();



//Boeing707.takeOff();
//Boeing707.Name = "Boeing707";
//Boeing707.land();

////Boeing707.Name = "Boeing 707";
////Boeing707.takeOff();
////Console.WriteLine(Boeing707.AirLine);

//Aeroplane f16 = new Aeroplane("PAF");
//Console.WriteLine(f16.AirLine);
//f16.takeOff();
//f16.land();


//Aeroplane f17 = new Aeroplane("PAF","F17-Thunder",2,2,"10000hp");
//f17.takeOff();
//f17.land();
//f17.showAircraftDetails();



//public class Aeroplane
//{
//    public string? AirLine;// nullable
//    public string? Name;
//    public int Seats;
//    public int Crew;
//    public string? Power;


//    //    //Constructor

//    //    // class name
//    //    // public
//    //    // no return type

//    //    //Default constructor
//    public Aeroplane()
//    {
//        this.AirLine = "Not specified";
//        this.Name = "unknown";
//        this.Seats = 0;
//        this.Crew = 0;
//        this.Power = null;
//    }

//    //parameterized constructor
//    public Aeroplane(string AirLine)
//    {
//        this.AirLine = AirLine;
//        this.Name = "unknown";
//        this.Seats = 0;
//        this.Crew = 0;
//        this.Power = null;
//    }

//    ////Paremeterized constructor (Overloading)
//    public Aeroplane(string ALine, string name, int seat, int crew, string pow)
//    {
//        this.AirLine = ALine;
//        this.Name = name;
//        this.Seats = seat;
//        this.Crew = crew;
//        this.Power = pow;
//    }

//    public void takeOff()
//{
//    Console.WriteLine($"{this.Name} is taking off. Best Wishes..!");
//}
//public void land()
//{
//    Console.WriteLine($"{this.Name} is Landing at the 4th runway..! ");
//}

//    public void showAircraftDetails()
//    {
//        Console.WriteLine($"{this.Name} {this.AirLine}  is Landing at the 4th runway..! ");
//    }


//}



//OOPs (Object Oriented Programming)

// REUSABILITY (AIK CODE BAR BAR ISTEMAL KRNA)
// WELL STRUCTURED CODE
// BEST FOR LARGE SYSTEMS
// EASY MAINTENANCE
// EASY TO UNDERSTAND
// EASY TO SCALE


//Pillars of OOP

//1. INHERITANCE
//2. ABSTRACTION
//3. ENCAPSULATION
//4. POLYMORPHISM


//it is an approach to code cleaner and better.
//readable
//reusable
//optimize
//proper structure of the code is maintained.



//Main Pillars of OOP

//1.Interitance

//i.Single level inheritance  Vehicle -> Car
// ii . Multi level inheritance  Vehicle -> Car -> Ecar
// iii. Heirarchical inheritance Vehicle ->Car , Vehicle-> Bike
// iv. Multiple inheritance (Interface) 
// v. Hybrid inheritance    Vehicle -> CAR , Vehicle -> Car -> Ecar, Car-> Ecar

//2. Polymorphism (many forms)

// Method Overloading
// Method Overriding  (Inheritance)

//3. Abstraction  -- DATA HIDING (Abstract CLasses/ Interfaces)
//4. Encapsulation



////Inheritance
//Vehicle abc = new Vehicle("AAZ-789", "Metallic grey");
//abc.Run();

//Vehicle myVehicle = new Vehicle("KKD-4351", "Metallic Grey");
//myVehicle.Run();



//Car mercedez = new Car("TZ-8908", "Black", "Mercedez", "Benz C-Class", 20000000);
//mercedez.Run();
//mercedez.Drfit();
////mercedez.Run(300);


//Car supra = new Car("A-0001", "Red", "Toyota", "Supra 2019", 8000000);
//Console.WriteLine(supra.model);
//supra.Run();
//supra.Run(50);
//supra.Run("100 KM/HR");

//supra.Drfit();


//// Parent class | Base Class | Super Class
//public class Vehicle
//{
//    public string regNo;
//    public string color;

//    //constructor

//    public Vehicle(string regno, string color)
//    {
//        this.regNo = regno;
//        this.color = color;
//    }
//    public void Run()
//    {
//        Console.WriteLine($"{this.regNo} vehicle started running");
//    }
//}



//// Child class | Derived Class | Sub Class
///
//public class Car : Vehicle
//{

//    public string brand;
//    public string model;
//    public int price;

//    public Car(string regno, string color, string brand, string model, int price) : base(regno, color)
//    {
//        this.brand = brand;
//        this.model = model;
//        this.price = price;
//    }


//    public void Drfit()
//    {
//        Console.WriteLine($"{this.brand} {this.model} is drifting.");
//    }

//method overriding
//public void Run()
//{
//    Console.WriteLine($"{this.brand} {this.model}  started running...!!!!");
//}


////method overloading
//public void Run(int speed)
//{
//    Console.WriteLine($"{this.brand} {this.model} {this.regNo} started running at {speed} MPH.");
//}

//public void Run(string speed)
//{
//    Console.WriteLine($"{this.brand} {this.model} {this.regNo} started running at {speed}.");
//}



//public void Run(string speed)
//{
//    Console.WriteLine($" {this.model} started running at {speed}.");
//}

//}





//# Create a User class with some properties like (username, email, age) and methods like login,logout, show_details
//# Create an Admin class inheriting User class having additional property role ="admin", phone.
//# admin have access to additional methods like showProduct, addProducts, editProducts .
//# Override the method login in which message should be "Admin is logged in"
//# create objects for user and admin also call all the methods.






//Vehicle abc = new Vehicle("AAZ-789", "Metallic grey");
//abc.Run();

//Car MarkX = new Car("2008", "Black", "Toyota", "Mark X", 3500000);
//Car a = new Car("2008", "Black", "Toyota", "Mark X", 3500000);
//Car b = new Car("2008", "Black", "Toyota", "Mark X", 3500000);
//Car bv = new Car("2008", "Black", "Toyota", "Mark X", 3500000);
//Car g = new Car("2008", "Black", "Toyota", "Mark X", 3500000);
//Car MadrkX = new Car("2008", "Black", "Toyota", "Mark X", 3500000);


//MarkX.Run();
//MarkX.Run(300);

//Math abc = new Math();
//abc.Sqrt(49);

//static function examples:
//Math.Sqrt(49);
//Console.WriteLine("dkf");

//Console.WriteLine(Car.carCount);
//Car.beginRace();





//Vehicle myVehicle = new Vehicle();


//Bike myBike = new Bike("kkd-3433", "red", "70");
//myBike.KickMaro();
//myBike.Run();

//Bike yourBike = new Bike("kkd-3433", "red", "70");

//Bike yorBike = new Bike("kkd-3433", "red", "70");

//Bike yrBike = new Bike("kkd-3433", "red", "70");

//Bike urBike = new Bike("kkd-3433", "red", "70");



//Console.WriteLine(Vehicle.TotalVehiclesCreated);




//abstract public class Vehicle
//{
//    public string regNo;
//    public string color;
//    public static int TotalVehiclesCreated = 0;

//    public Vehicle(string regno, string color)
//    {
//        this.regNo = regno;
//        this.color = color;
//        TotalVehiclesCreated++;
//    }

//    public void Run()
//    {
//        Console.WriteLine($"{this.regNo} vehicle started running");

//    }
//}


//public class Bike : Vehicle
//{
//    public string hp;

//    public Bike(string regno, string color, string hp) : base(regno, color)
//    {
//        this.hp = hp;

//    }

//    public void KickMaro()
//    {
//        Console.WriteLine("Dekha One kick Start Hai...!");
//    }


//}


//Interfaces


//FullStackDeveloper usama = new FullStackDeveloper();
//usama.SimpleDesign();
//usama.ComplexAPIs();

//interface topics{

//Interfaces,
//        Static,
//       Abstract
//} 







//FrontendDeveloper haris = new FrontendDeveloper();
//haris.ComplexDesign("Haris Naseer");
//haris.SimpleDesign();

//FullStackDeveloper usama = new FullStackDeveloper();
//usama.SimpleDesign();
//usama.ComplexAPIs();


//interface FrontEndDevelopment
//{
//    public void SimpleDesign();
//    public void ComplexDesign(string name);

//}



//interface BackEndDevelopment
//{
//    public void SimpleCrud();
//    public void ComplexAPIs();
//    public void Authentication();

//}




//public class FrontendDeveloper : FrontEndDevelopment
//{



//    public void SimpleDesign()
//    {
//        Console.WriteLine("We will provide you simple and responsive design using HTML, CSS and JS.");
//    }

//    public void ComplexDesign(string name)
//    {
//        Console.WriteLine($"Hi this is {name}, We will provide you animated and responsive design using HTML, CSS, JS, React, Nextjs.");
//    }



//    public void ThreeDAnimatedDesign(string name)
//    {
//        Console.WriteLine($"Hi this is {name}, We will provide you animated and responsive design using HTML, CSS, JS, React, Nextjs.");
//    }
//}





//public class BackEndDeveloper : BackEndDevelopment
//{
//    //method implementation
//    public void SimpleCrud()
//    {
//        Console.WriteLine("We will provide you simple and responsive design using HTML, CSS and JS.");
//    }
//    public void ComplexAPIs()
//    {
//        Console.WriteLine($"Hi this is , We will provide you animated and responsive design using HTML, CSS, JS, React, Nextjs.");
//    }

//    public void Authentication()
//    {
//        Console.WriteLine($"Hi this is , We will provide you animated and responsive design using HTML, CSS, JS, React, Nextjs.");
//    }

//}



//// Multiple Inheritance
//public class FullStackDeveloper : FrontEndDevelopment, BackEndDevelopment
//{
//    public void SimpleDesign()
//    {
//        Console.WriteLine("We will provide you simple and responsive design using HTML, CSS and JS.");
//    }
//    public void ComplexDesign(string name)
//    {
//        Console.WriteLine($"Hi this is {name}, We will provide you animated and responsive design using HTML, CSS, JS, React, Nextjs.");
//    }
//    public void SimpleCrud()
//    {
//        Console.WriteLine("We will provide you simple crud operations.");
//    }
//    public void ComplexAPIs()
//    {
//        Console.WriteLine($"We will provide you complex APIs.");
//    }
//    public void Authentication()
//    {
//        Console.WriteLine($" We will provide you Authentication.");
//    }
//}





//Access  Modifiers /Specifier

//1. public     | anyone can access from any where in the program.
//2. private    | only owner class can access .
//3. protected  | only owner class and child class can access .



//Product neckBand = new Product(1500, "Lenovo Neckband", "good quality product with extra base and long range connectivity.");

//neckBand.name = "Lenovo nb";

//Console.WriteLine(neckBand.name);



//neckBand.price;
//neckBand.description;
//Console.WriteLine(neckBand.price);

//neckBand.showPrice();
//neckBand.setPrice(2500);
//neckBand.CallShowPrice();


//neckBand.callShowPrice();

//Gadgets iphone = new Gadgets(230000, "iphone 15 pro max", "acha phone ha", "phones");
//iphone.ShowGadget();

//public class Product
//{
//    public string name;
//    private int price;
//    protected string description;

//    public Product(int price, string name, string description)
//    {
//        this.name = name;
//        this.price = price;
//        this.description = description;
//    }

//    private void showPrice()
//    {
//        Console.WriteLine(this.price);
//        Console.WriteLine(this.description);
//    }


//    public void CallShowPrice()
//    {

//        this.showPrice();
//    }
//     public void setPrice(int price)
//    {

//        if (price > 1000)
//        {

//        this.price =price;
//        }
//    }


//}

//public class Gadget : Product
//{
//    public string category;

//    public Gadget(int price, string name, string description, string category) : base(price, name, description)
//    {
//        this.category = category;
//    }

//    public void ShowGadget()
//    {
//        Console.WriteLine(this.name);
//        //Console.WriteLine(this.price);
//        this.CallShowPrice();
//        Console.WriteLine(this.description);
//        Console.WriteLine(this.category);

//    }
//}

//unary operator    a++, a--
//binary operator   a + b; a - b
//Ternary operator  (condition) ? "hi" : "bye" // 3 operands

//string greet = (10 <= 10) ? "hi" : "bye";

//Console.WriteLine(greet);

//getters and setters

//Animal cat = new Animal();
//cat.Name = "Tom";
//Console.WriteLine(cat.Age);

//cat.Age = 40;
//Console.WriteLine(cat.Age);


//public class Animal
//{
//    public string? Name { get; set; } //auto complete properties
//    private int age;


//    public int Age
//    {
//        get { return age; }

//        set
//        {

//            age = value < 10 ? value : 10;
//        }
//    }
//}



////enums
//Implicit typecasting int --> double 8--> 8.0

//Explicit typecasting double --> int  8.823473472327474-> 8  // data loss 

//int j = 4;


//double b = j;  // 4.0  Implicit

//Console.WriteLine(j);
//Console.WriteLine(b);

//double j = 4.946735346563485687434786;


//int b = (int)j;


//Console.WriteLine(j);
//Console.WriteLine(b);



//Console.WriteLine($"{pakBatters.Fakhar} has jersey no {(int)pakBatters.Fakhar}");

//int num = 56;
//switch (num)
//{
//case (int)pakBatters.Fakhar:
//Console.WriteLine("Fakhar Zaman");
//break;

//case (int)pakBatters.Babar:
//Console.WriteLine("Babar Azam");
//break;
//case (int)pakBatters.Farhan:
//Console.WriteLine("Sahibzada Farhan");
//break;
//case (int)pakBatters.Rizwan:
//Console.WriteLine("M. Rizwan");
//break;
//default:
//Console.WriteLine("No one");
//break;
//}
//enum pakBatters
//{
//    Babar = 56,
//    Rizwan = 33,
//    Fakhar = 46,
//    Farhan = 34
//}

//events and delegates


//namespaces : a collection of related classes and sub namespaces.



//using Indexers;

//using System;

//using T3;

//using T3;

//Tax a = new Tax();
//a.PayTax(4500);
//Console.WriteLine(a.amount);

//using TaxManagementSystem;

//using TaxMangementSytem;
//using Indexers;



//Car myCar = new Car();
//Car yourCar = new Car();
//Car whosCar = new Car();

//Bike myBike = new Bike();
//Bike yourBike = new Bike();

//Console.WriteLine(Car.TotalCars);
//Console.WriteLine($"Total Cars: {Car.TotalCars}");
//Console.WriteLine($"Total Bikes: {Bike.TotalBikes}");
//Console.WriteLine($"Total Vehicles: {Vehicle.TotalVehicles}");

//Tax tolltax = new Tax();

//tolltax.amount = 5000;

//Vehicle vehicle = new Vehicle();
//vehicle.regNum = 4545;



////Indexers : when we want our object to behave like an array we implement indexers.

//fruits basket = new fruits();
//basket[0] = "Langra";
//basket[1] = "Chaunsa";
//basket[2] = "Daseri";
//basket[3] = "Sindhri";
//basket[4] = "Anwer Ritol";

//Console.WriteLine(basket[3]);

//foreach (string item in basket.fruitNames)
//{
//    Console.WriteLine(item);
//}


//public class fruits
//{
//    public string[] fruitNames = new string[5];

//    public string this[int i]
//    {
//        get
//        {
//            // fruitNames[3] = 4th value
//            return fruitNames[i];
//        }
//        set
//        { // fruitNames[3] = "abc"
//            fruitNames[i] = value;
//        }

//    }
//}
//Records 

//User ahmed = new User();
//ahmed.id = 1;
//ahmed.name = "Ahmed Hassan";


//User haris = new User();
//haris.id = 1;
//haris.name = "Ahmed Hassan";

//Console.WriteLine(ahmed);// User
//Console.WriteLine(ahmed == haris);

//User1 talha = new User1();
//talha.id = 2;
//talha.name = "Mirza talha";

//User1 abdullah = new User1();
//abdullah.id = 2;
//abdullah.name = "Mirza";

//Console.WriteLine(talha);
//Console.WriteLine(talha == abdullah);

//public class User
//{
//    public int id { get; set; }
//    public string? name { get; set; }
//}
//public record User1
//{
//    public int id { get; set; }
//    public string name { get; set; }
//}




// Function/ Lambda expression

//Console.WriteLine("=== LAMBDA EXPRESSION ===");

// Lambda expression assigned to a built-in delegate
//Func<int, int, int> multiply = (a, b) => a * b;

//int lambdaResult = multiply(5, 6); //30
//Console.WriteLine($"Lambda Result: {lambdaResult}");

//Console.WriteLine();


//Console.WriteLine("=== LINQ LAMBDA QUERY ===");
//Language  Integrated query

//int[] numbers = { 1, 2, 3, 4, 5, 6 ,7};

// Filter even numbers and multiply by 10
//var oddNumbers = numbers
//    .Where(n => n % 2 != 0)  //{1,3,5,7}
//    .Select(n => n * 10)

//;

//foreach (var n in oddNumbers)
//{
//    Console.WriteLine(n);
//}

//Console.WriteLine();





