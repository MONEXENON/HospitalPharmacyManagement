using CsvHelper;
using CsvHelper.Configuration.Attributes;
using HospitalPharmacyManagement;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Security;

/*
0 - with min
1 - with max
2 - with min and max
*/


namespace HospitalPharmacyManagement
{
    internal class Program
    {

      


        //temporary values (for the file handling implementation)

        internal static List<Staff> staffs = new List<Staff> { new Administrator() ,new Pharmacists("yow", "Dennis Duterte", "estetik") , new MedicalStaff("jasonxxx", "Jason Alberia", "jakol") };

        internal static List<Request> requests = new List<Request>();

        internal static int availableUsernameNumber = 0;

        //authentication values
        internal static string username;
        internal static string password;
        internal static int userIndex;
        internal static bool userNameAuthenticated;
            
        
        static void Main(string[] args)
        {
            authenticate();
        }

        internal static void authenticate() // authenticate user
        {
            Console.Clear();
            displayHeader();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("LOG IN PANEL\n");

            //authenticating username
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Enter username");
            while(true)
            {
                userNameAuthenticated = false;
                Console.ForegroundColor= ConsoleColor.White;
                Console.Write("->");
                username = Console.ReadLine();

                for (int i = 0; i < staffs.Count; i++)
                {
                    if (staffs[i].authenticateUsername(username))
                    {
                        userNameAuthenticated = true;
                        userIndex = i;
                        break;
                    }

                }

                if (userNameAuthenticated) 
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine($"Enter password for {staffs[userIndex].Username}");
                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Username not found");
                }
            }

            //authenticating password
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("->");
                password = inputPassword();

                if (staffs[userIndex].authenticatePassword(password))
                {
                    Console.Clear();
                    displayHeader();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Welcome, {staffs[userIndex].Name}");
                    if (staffs[userIndex].IsPharmacist)
                    {
                        Console.WriteLine("Account type: Pharmacist\n");
                        pharmacistsPanel();
                    }
                    else if(staffs[userIndex].IsAdmin)
                    {
                        Console.WriteLine("Account type: Administrator\n");
                        administratorPanel();
                    }
                    else 
                    {
                        Console.WriteLine("Account type: Medical Staff\n");
                        medicalStaffPanel();
                    }
                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nIncorrect password");
                }
            }


        }

        //CLI
        internal static void pharmacistsPanel()
        {

        }
        internal static void medicalStaffPanel()
        {

        }
        internal static void administratorPanel()
        {
            int action;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nSelect action\n[0]Create a user\n[1]Modify a user\n[2]Delete a user\n[3]Search a user\n[4]Display all users\n[5]Log out");
            action = inputInt(0, 4, 2);

            switch(action)
            {
                case 0:
                    string name, username , first_password , second_password;
                    int type;

                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Enter name of the user");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("->");
                    name = Console.ReadLine();
                    while(true)
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Enter password of the user");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("->");
                        first_password = Console.ReadLine();

                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Enter password of the user again");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("->");
                        second_password = Console.ReadLine();

                        if(string.Equals(first_password, second_password, StringComparison.Ordinal))
                        {
                            username = $"jakol{availableUsernameNumber}";
                            availableUsernameNumber++;

                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine("Select account type\n[0]Pharmacist\n[1]Medical staff");
                            type = inputInt(0,1,2);
                            Console.ForegroundColor = ConsoleColor.Green;


                            if (type == 0)
                            {
                                staffs.Add(new Pharmacists(username, name, first_password));
                                Console.WriteLine("Pharmacist account created");
                            }
                            else 
                            {
                                staffs.Add(new MedicalStaff(username, name, first_password));
                                Console.WriteLine("Medical staff account created");
                            }

                            Console.WriteLine($"Username: {username}\nName: {name}\nPassword: {first_password}");
                            break;
                        }
                        else 
                        {
                            Console.ForegroundColor= ConsoleColor.Red;
                            Console.WriteLine("Passowrds does not match, please try again");
                        }

                    }

                    break;
                default:
                    authenticate();
                    break;
            }
            administratorPanel();

        }

        internal static void displayHeader()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("==================================================\n||");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Hospital Pharmacy ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("Inventory and Request System");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("||\n||");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Version 1.0");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\t\t\t\t\t||\n==================================================\n");

        }


        //Input methods
        internal static double inputDouble(double min = 0.0 , double max = 0.0 , int boCon = -1) 
        {
            /*
            method used for proper input system for Double values 
            min and max are for boundaries (inclusive)
            boCon is for boundary conditions:
            default - no boundaries
            0 - with min
            1 - with max
            2 - with min and max
            */
            double val = 0;

            switch(boCon)
            {
                case 0: //with min
                    while (true)
                    {
                        try
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("->"); val = double.Parse(Console.ReadLine());
                            if (val < min)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Invalid value, try again.");
                                continue;
                            }
                            else
                            {
                                break;
                            }
                        }
                        catch (Exception e)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid value, try again.");
                        }

                    }
                    break;
                case 1: //with max
                    while (true)
                    {
                        try
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("->"); val = double.Parse(Console.ReadLine());
                            if (val > max)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Invalid value, try again.");
                                continue;
                            }
                            else
                            {
                                break;
                            }
                        }
                        catch (Exception e)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid value, try again.");
                        }

                    }
                    break;
                case 2: //with min and max
                    while (true)
                    {
                        try
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("->"); val = double.Parse(Console.ReadLine());
                            if (val < min || val > max)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Invalid value, try again.");
                                continue;
                            }
                            else
                            {
                                break;
                            }
                        }
                        catch (Exception e)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid value, try again.");
                        }

                    }
                    break;
                default:
                    while (true)
                    {
                        try
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("->"); val = double.Parse(Console.ReadLine());
                            break;
                            
                        }
                        catch (Exception e)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid value, try again.");
                        }

                    }

                    break;

            }

            return val;
        }

        internal static int inputInt(double min = 0.0, double max = 0.0 , int boCon = -1)
        {
            /*
            method used for proper input system for int values 
            min and max are for boundaries (inclusive)
            boCon is for boundary conditions:
            default - no boundaries
            0 - with min
            1 - with max
            2 - with min and max
            */
            int val = 0;

            switch (boCon)
            {
                case 0: //with min
                    while (true)
                    {
                        try
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("->"); val = int.Parse(Console.ReadLine());
                            if (val < min)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Invalid value, try again.");
                                continue;
                            }
                            else
                            {
                                break;
                            }
                        }
                        catch (Exception e)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid value, try again.");
                        }

                    }
                    break;
                case 1: //with max
                    while (true)
                    {
                        try
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("->"); val = int.Parse(Console.ReadLine());
                            if (val > max)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Invalid value, try again.");
                                continue;
                            }
                            else
                            {
                                break;
                            }
                        }
                        catch (Exception e)
                        {   
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid value, try again.");
                        }

                    }
                    break;
                case 2: //with min and max
                    while (true)
                    {
                        try
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("->"); val = int.Parse(Console.ReadLine());
                            if (val < min || val > max)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Invalid value, try again.");
                                continue;
                            }
                            else
                            {
                                break;
                            }
                        }
                        catch (Exception e)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid value, try again.");
                        }

                    }
                    break;
                default:
                    while (true)
                    {
                        try
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("->"); val = int.Parse(Console.ReadLine());
                            break;

                        }
                        catch (Exception e)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid value, try again.");
                        }

                    }

                    break;
            }

            return val;
        }

        static string inputPassword()
        {
            string pass = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(intercept: true);

                if (key.Key == ConsoleKey.Backspace && pass.Length > 0)
                {
                    pass = pass.Substring(0, pass.Length - 1);
                    Console.Write("\b \b");
                }
                else if (key.Key != ConsoleKey.Enter && key.Key != ConsoleKey.Backspace)
                {
                    pass += key.KeyChar;
                    Console.Write("*"); 
                }
            }
            while (key.Key != ConsoleKey.Enter);

            return pass;
        }
    }

    internal interface accountSecurity //security interface
    {
        bool authenticateUsername(string username);
        bool authenticatePassword(string password);
    }

    internal abstract class Staff : accountSecurity //base class
    {
        public bool authenticateUsername(string username)
        {
            return string.Equals(username , this.username , StringComparison.Ordinal);
        }

        public bool authenticatePassword(string password)
        {
            return string.Equals(password, this.password, StringComparison.Ordinal);
        }

        private protected string name, password , username;
        private protected bool isPharmacist = false;
        private protected bool isAdmin = false;

        public bool IsPharmacist
        {
            get {  return this.isPharmacist; }
        }

        public bool IsAdmin
        {
            get { return this.isAdmin; }
        }

        public string Name
        {
            get { return this.name; }
        }

        public string Username
        {
            get { return this.username; }
        }
    }

    internal class MedicalStaff : Staff
    {
        public MedicalStaff(string username, string name, string password)
        {
            this.username = username;
            this.name = name;
            this.password = password;
        }


    }

    internal class Pharmacists : Staff
    {
        public Pharmacists(string username, string name, string password)
        {
            this.isPharmacist = true; 
            this.username = username;
            this.name = name;
            this.password = password;
        }
    }

    internal class Administrator : Staff
    {
        public Administrator()
        {
            this.isAdmin = true;
            this.username = "admin";
            this.name = "Reymund";
            this.password = "password";
        }
    }



    internal class Request //class for requests
    {
        private bool isAccepted = false; //check if rejected or accepted by pharmacists
        private bool isPending = true; //check if request still pending

        /*
        itemRequest - name of the item being requested
        room - where to deliver/pickup the item
        user - who requested the item
        quantity - how many items needed
        quantityUnit - unit for the quantiy (e.g. pieces)
         */
        private string itemRequest, room, user, quantityUnit;
        private double quantity;

        public Request(string user, string itemRequest, string room, string quantityUnit, double quantity)
        {
            this.itemRequest = itemRequest;
            this.room = room;
            this.user = user;
            this.quantityUnit = quantityUnit;
            this.quantity = quantity;
            
        }

        public string ItemRequest
        {
            get { return this.itemRequest; }
            set { this.itemRequest = value; }
        }
        public string Room
        {
            get { return this.room; }
            set { this.room = value; }
        }
        public string User
        {
            get { return this.user; }
            set { this.user = value; }
        }
        public string QuantityUnit
        {
            get { return this.quantityUnit; }
            set { this.quantityUnit = value; }
        }
        public double Quantity
        {
            get { return this.quantity; }
            set { this.quantity = value; }
        }
        public bool IsAccepted
        {
            get { return this.isAccepted; }
            set { this.isAccepted = value; }
        }
        public bool IsPending
        {
            get { return this.isPending; }
            set { this.isPending = value; }
        }

    }
    
}




/*

static string file_path = @"C:\Users\Reymund\Downloads\people-100.csv";

static void Main(string[] args)
{


    using (var reader = new StreamReader(file_path))
    using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
    {
        csv.Read();
        csv.ReadHeader();


        while (csv.Read())
        {
            var record = csv.GetRecord<Person>();
            Console.WriteLine(record.DateOfBirth);
        }

    }



}

public class Person
    {
        [Name("Index")]
        public string Index { get; set; }

        [Name("User Id")]
        public string Id { get; set; }

        [Name("First Name")]
        public string FirstName { get; set; }

        [Name("Last Name")]
        public string LastName { get; set; }

        [Name("Sex")]
        public string Sex { get; set; }

        [Name("Phone")]
        public string Phone { get; set; }

        [Name("Date of birth")]
        public DateTime DateOfBirth { get; set; }

        [Name("Job Title")]
        public string JobTitle { get; set; }
    }

*/