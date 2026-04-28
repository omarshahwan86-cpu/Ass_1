Console.Write("Enter your Subscription  Gold / Silver / Regular = ");
string Subscription = Console.ReadLine();
Console.WriteLine("Your Subscription is " + Subscription );
Console.Write("Enter your Receipt = ");
int Receipt = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("The Receipt is = " + Receipt);
double Discount = 0;
if ( Subscription == "Gold" )
{
    Discount = .20;
}
else if (Subscription == "Silver")
{
    Discount = .10;
}
else if (Subscription == "Regular")
{
    Discount = .05;
}
else
{
    Console.WriteLine("you didnot have Subscription");
}
if ( Receipt >100)
{
    if (Subscription == "Gold")
    {
        Discount = Discount + 0.05;
    }
    else if (Subscription == "Silver")
    {
        Discount = Discount + 0.03;
    }
    else if (Subscription == "Regular") 
    {
        Discount = Discount + 0.02;
    }
}
double TotalDiscount = Receipt * Discount;
double FinalPrice = Receipt - TotalDiscount;
Console.WriteLine("Total Discount = " + TotalDiscount + "J");
Console.WriteLine("Final Price = " + FinalPrice);
