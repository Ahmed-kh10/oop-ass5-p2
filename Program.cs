using System;
using System.Collections.Generic;

interface IPrintable
{
    void Print();
}

interface IBookable
{
    bool Book();
    bool Cancel();
}

abstract class Ticket : IPrintable, IBookable, ICloneable
{
    public int Id;
    public string Movie;
    public double Price;
    public bool IsBooked;

    protected double TaxRate = 0.14;

    public virtual bool Book()
    {
        if (IsBooked)
            return false;

        IsBooked = true;
        return true;
    }

    public virtual bool Cancel()
    {
        if (!IsBooked)
            return false;

        IsBooked = false;
        return true;
    }

    public double PriceAfterTax()
    {
        return Math.Round(Price + (Price * TaxRate), 1);
    }

    public abstract void Print();
    public abstract object Clone();
}


class StandardTicket : Ticket
{
    public string Seat;

    public override void Print()
    {
        Console.WriteLine($"[Ticket #{Id}] {Movie} | Standard | Seat: {Seat} | Price: {Price} | After Tax: {PriceAfterTax()} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        return this.MemberwiseClone();
    }
}


class VIPTicket : Ticket
{
    public bool Lounge;
    public int Fee;

    public override void Print()
    {
        Console.WriteLine($"[Ticket #{Id}] {Movie} | VIP | Lounge: {(Lounge ? "Yes" : "No")} | Fee: {Fee} | Price: {Price} | After Tax: {PriceAfterTax()} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        VIPTicket copy = (VIPTicket)this.MemberwiseClone();
        return copy;
    }
}


class IMAXTicket : Ticket
{
    public bool Is3D;

    public override void Print()
    {
        Console.WriteLine($"[Ticket #{Id}] {Movie} | IMAX | 3D: {(Is3D ? "Yes" : "No")} | Price: {Price} | After Tax: {PriceAfterTax()} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        return this.MemberwiseClone();
    }
}


class Cinema
{
    private List<Ticket> tickets = new List<Ticket>();

    public void Open()
    {
        Console.WriteLine("=== Cinema Opened ===\n");
    }

    public void Close()
    {
        Console.WriteLine("\n=== Cinema Closed ===");
    }

    public void AddTicket(Ticket t)
    {
        tickets.Add(t);
    }

    public void PrintTickets()
    {
        Console.WriteLine("--- All Tickets ---");

        foreach (var t in tickets)
        {
            t.Print();
        }

        Console.WriteLine();
    }
}


class BookingHelper
{
    public static void PrintAll(IPrintable[] items)
    {
        Console.WriteLine("--- BookingHelper.PrintAll ---");

        foreach (var item in items)
        {
            item.Print();
        }
    }
}



class Program
{
    static void Main()
    {
        Cinema cinema = new Cinema();
        cinema.Open();


        StandardTicket t1 = new StandardTicket
        {
            Id = 1,
            Movie = "Inception",
            Seat = "A5",
            Price = 80
        };

        VIPTicket t2 = new VIPTicket
        {
            Id = 2,
            Movie = "Avengers",
            Lounge = true,
            Fee = 50,
            Price = 200
        };

        IMAXTicket t3 = new IMAXTicket
        {
            Id = 3,
            Movie = "Dune",
            Is3D = true,
            Price = 130
        };


        t1.Book();
        t2.Book();
        t3.Book();


        cinema.AddTicket(t1);
        cinema.AddTicket(t2);
        cinema.AddTicket(t3);


        cinema.PrintTickets();



        Console.WriteLine("--- Clone Test ---");

        VIPTicket clone = (VIPTicket)t2.Clone();
        clone.Id = 4;
        clone.Movie = "Interstellar";
        clone.IsBooked = false;

        Console.WriteLine("Original : ");
        t2.Print();

        Console.WriteLine("Clone : ");
        clone.Print();

        Console.WriteLine();



        Console.WriteLine("--- After Cancellation ---");

        t1.Cancel();
        t1.Print();

        Console.WriteLine();



        IPrintable[] printableArray = { t1, t2, t3 };

        BookingHelper.PrintAll(printableArray);


        cinema.Close();
    }
}