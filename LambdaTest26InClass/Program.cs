// See https://aka.ms/new-console-template for more information
using LambdaTest26InClass;

Console.WriteLine("Hello, World!");

List<int> listInts = new List<int>() { 12, 34, 9, 56, 7, 12, 10, 76, 8 };

List<Car> cars = new List<Car>() {
    { new Car( "AB 2323", 2020, 25000) },
    { new Car( "CD 3434", 2022, 45000) },
    { new Car( "FG 6566", 2018, 5000) }
};

string t;
Predicate<int> greatThan56;  //returnerer en bool og har en input paramter

//greatThan56=  MyFuntionGreaterThan56;

greatThan56 = i =>  i > 56;
bool MyFuntionGreaterThan56(int tal)
{
    return tal > 56; 
}

List<int> intGreaterThan30 = listInts.FindAll(i => i > 30); 

foreach(int i in intGreaterThan30)
{
    Console.WriteLine(i);
}

T FindGenerel<T>(List<T> myList, Predicate<T> pre)
{

    return myList.Find(pre);
}

string searchRegNo = "CD 3434";
Car foundCar = FindGenerel<Car>(cars, c => c.Regnr == searchRegNo);
if (foundCar!=null)
{
    Console.WriteLine(foundCar);
}

List<Car> output = cars.FindAll(i => 5000 <= i.Price && i.Price < 45000);
Console.WriteLine("Biler større eller lig 5000 og mindre end 45000");
foreach (Car item in output)
{
    Console.WriteLine(item);
}

List<int> outputints = listInts.FindAll(i => i % 2 == 0);
Console.WriteLine("Alle lige tal");
foreach(int i in outputints)
{
    Console.WriteLine(i);
}