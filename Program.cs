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

//

namespace HospitalPharmacyManagement
{
    internal class Program
    {

      


        //temporary values (for the file handling implementation)

        internal static List<Staff> staffs = new List<Staff> { new Administrator(), new Pharmacists("jakol12","Jugo","jakolandennis"), new MedicalStaff("jakol20", "wow4001", "yawa242"), new MedicalStaff("jakol21", "wow4201", "yawa254"), new MedicalStaff("jakol22", "wow4401", "yawa266"), new MedicalStaff("jakol23", "wow4601", "yawa278"), new MedicalStaff("jakol24", "wow4801", "yawa290"), new MedicalStaff("jakol25", "wow5001", "yawa302"), new MedicalStaff("jakol26", "wow5201", "yawa314"), new MedicalStaff("jakol27", "wow5401", "yawa326"), new MedicalStaff("jakol28", "wow5601", "yawa338"), new MedicalStaff("jakol29", "wow5801", "yawa350"), new MedicalStaff("jakol30", "wow6001", "yawa362"), new MedicalStaff("jakol31", "wow6201", "yawa374"), new MedicalStaff("jakol32", "wow6401", "yawa386"), new MedicalStaff("jakol33", "wow6601", "yawa398"), new MedicalStaff("jakol34", "wow6801", "yawa410"), new MedicalStaff("jakol35", "wow7001", "yawa422"), new MedicalStaff("jakol36", "wow7201", "yawa434"), new MedicalStaff("jakol37", "wow7401", "yawa446"), new MedicalStaff("jakol38", "wow7601", "yawa458"), new MedicalStaff("jakol39", "wow7801", "yawa470") };

        internal static List<Request> pendingRequests = new List<Request> { new Request("bisakol" ,"jakol20","wow4001","bilat", 200,"pieces", "ward 205") };
        internal static List<Request> notifFinishedRequests = new List<Request>();
        internal static List<Stock> stocks = new List<Stock>();

        internal static int availableUsernameNumber = 0;
        internal static int availableStockNumber = 0;
        internal static int availableRequestNumber = 0;
        

        //authentication values
        internal static string authUsername;
        internal static string authPassword;
        internal static int authUserIndex;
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
                authUsername = Console.ReadLine();

                for (int i = 0; i < staffs.Count; i++)
                {
                    if (staffs[i].authenticateUsername(authUsername))
                    {
                        userNameAuthenticated = true;
                        authUserIndex = i;
                        break;
                    }

                }

                if (userNameAuthenticated) 
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine($"Enter password for {staffs[authUserIndex].Username}");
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
                authPassword = inputPassword();

                if (staffs[authUserIndex].authenticatePassword(authPassword))
                {
                    Console.Clear();
                    displayHeader();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Welcome, {staffs[authUserIndex].Name}");
                    if (staffs[authUserIndex].IsPharmacist)
                    {
                        Console.WriteLine("Account type: Pharmacist\n");
                        pharmacistsPanel();
                    }
                    else if(staffs[authUserIndex].IsAdmin)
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
            int action , action2;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nSelect action\n[0]Display all pending request details\n[1]Display all stock details\n[2]Create item\n[3]Delete item\n[4]Modify stocks\n[5]Search item\n[6]Log out");
            action = inputInt(0, 7, 2);

            string item , unit , tempItem , tempUnit;
            double quantity , tempQuantity;
            int stockIndex = 0;
            bool isExist = false;
            switch(action)
            {
                case 0:
                    if (pendingRequests.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("There are no pending request to display");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("All pending requests details\nRequest ID | Username | Name | Item | Quantity | Unit | Room | Date (MM:DD:YYYY) and Time Requested");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        for (int i = 0; i < pendingRequests.Count; i++)
                        {
                            Console.WriteLine($"{pendingRequests[i].ReqId} | {pendingRequests[i].Username} | {pendingRequests[i].Name} | {pendingRequests[i].ItemRequest} | {pendingRequests[i].Quantity} | {pendingRequests[i].QuantityUnit} | {pendingRequests[i].Room} | {pendingRequests[i].TimeRequested}");
                        }
                    }
                    pharmacistsPanel();
                    break;
                case 1:
                    if (stocks.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("There are no stocks to display");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("All stock details\nStock ID | Item | Quantity | Unit ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        for (int i = 0; i < stocks.Count; i++)
                        {
                            Console.WriteLine($"{stocks[i].StockId} | {stocks[i].Item} | {stocks[i].Quantity} | {stocks[i].Unit}");
                        }
                    }
                    pharmacistsPanel();
                    break;
                case 2:
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Enter name of the item");
                    item = inputMandatoryText();

                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Enter quantity unit");
                    unit = inputMandatoryText();

                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Enter quantity");
                    quantity = inputDouble(0,0,0);

                    stocks.Add(new($"stk{availableStockNumber}" , item , quantity , unit));
                    

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Item registered");
                    Console.WriteLine($"Stock ID: stk{availableStockNumber}\nItem: {item}\nQuantity: {quantity}\nUnit: {unit}");
                    availableStockNumber++;

                    pharmacistsPanel();
                    break;
                case 3:
                    if (stocks.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("There are no stocks to delete");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Enter stock ID");
                        while (true)
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("->");
                            tempItem = Console.ReadLine();
                            for (int i = 0; i < stocks.Count; i++)
                            {
                                if (stocks[i].verifyId(tempItem))
                                {
                                    isExist = true;
                                    stockIndex = i;
                                    break;
                                }

                            }
                            if (isExist)
                            {
                                stocks.RemoveAt(stockIndex);

                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("Item deleted");
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine("Press any key to continue");
                                Console.ReadKey();
                                break;


                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Item not found, try again");
                            }

                        }

                    }
                    pharmacistsPanel();
                    break;
                case 4:
                    if (stocks.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("There are no stocks to modify");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Enter stock ID");
                        while (true)
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("->");
                            item = Console.ReadLine();
                            for (int i = 0; i < stocks.Count; i++)
                            {
                                if (stocks[i].verifyId(item))
                                {
                                    isExist = true;
                                    stockIndex = i;
                                    break;
                                }

                            }
                            if (isExist)
                            {
                                Console.ForegroundColor = ConsoleColor.Green ;
                                Console.WriteLine($"Modifying details for {stocks[stockIndex].Item}");
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine("Select which property to modify\n[0]Quantity\n[1]Details");
                                action2 = inputInt(0,1,2);

                                switch(action2)
                                {
                                    case 0:
                                        Console.ForegroundColor = ConsoleColor.Blue;
                                        Console.WriteLine("Enter value that will be added to the current quantity");
                                        while(true)
                                        {
                                            tempQuantity = inputDouble();
                                            if((stocks[stockIndex].Quantity + tempQuantity) >= 0)
                                            {
                                                break;
                                            }
                                            Console.ForegroundColor = ConsoleColor.Red;
                                            Console.WriteLine("Cannot modify quantity (adding this value will result to a negative quantity)");
                                        }
                                        stocks[stockIndex].modifyQuantity(tempQuantity);
                                        break;
                                    default:
                                        //modifying Item
                                        Console.ForegroundColor = ConsoleColor.Blue;
                                        Console.WriteLine($"Enter new item name (leave blank to use current name)");
                                        Console.ForegroundColor = ConsoleColor.White;
                                        Console.Write("->");
                                        tempItem = Console.ReadLine();
                                        if (!String.IsNullOrWhiteSpace(tempItem))
                                        {
                                            stocks[stockIndex].modifyItem(tempItem);
                                        }

                                        //modifying unit
                                        Console.ForegroundColor = ConsoleColor.Blue;
                                        Console.WriteLine($"Enter new unit (leave blank to use current unit)");
                                        Console.ForegroundColor = ConsoleColor.White;
                                        Console.Write("->");
                                        tempUnit = Console.ReadLine();
                                        if (!String.IsNullOrWhiteSpace(tempUnit))
                                        {
                                            stocks[stockIndex].modifyUnit(tempUnit);
                                        }
                                        
                                        break;
                                }

                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("Item modified");
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine("Press any key to continue");
                                Console.ReadKey();
                                break;


                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Item not found, try again");
                            }

                        }

                    }
                    


                    pharmacistsPanel();
                    break;
                case 5:
                    if (stocks.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("There are no stocks to display");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Enter stock ID");
                        while (true)
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("->");
                            tempItem = Console.ReadLine();
                            for (int i = 0; i < stocks.Count; i++)
                            {
                                if (stocks[i].verifyId(tempItem))
                                {
                                    isExist = true;
                                    stockIndex = i;
                                    break;
                                }

                            }
                            if (isExist)
                            {
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("Stock details\nStock ID | Item | Quantity | Unit ");
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine($"{stocks[stockIndex].StockId} | {stocks[stockIndex].Item} | {stocks[stockIndex].Quantity} | {stocks[stockIndex].Unit}");
                                break;

                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Item not found, try again");
                            }

                        }

                    }
                    pharmacistsPanel();
                    break;
                default:
                    
                    authenticate();
                    break;
            }

        }
        internal static void medicalStaffPanel()
        {
            int action;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nSelect action\n[0]Send a pharmacy request\n[1]See pending requests\n[2]See completed requests\n[3]Display available items\n[4]Log out");
            action = inputInt(0, 3, 2);
            switch (action)
            {

                default:
                    authenticate();
                    break;
            }

        }
        internal static void administratorPanel()
        {
            int action;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nSelect action\n[0]Create a user\n[1]Modify a user\n[2]Modify administrator details\n[3]Delete a user\n[4]Search a user\n[5]Display all user details\n[6]Display all pending request details\n[7]Log out");
            action = inputInt(0, 7, 2);

            string name, username, first_password, second_password; //for creating user
            string tempName, tempUsername, tempPassword; // used for modifying user and administrator
            int type , userIndex = 0;
            bool isExist = false;
            switch (action)
            {
                case 0:
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Enter name of the user");
                    name = inputMandatoryText();
                    while(true)
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Enter password of the user");
                        first_password = inputMandatoryText();

                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Enter password of the user again");
                        second_password = inputMandatoryText();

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
                    administratorPanel();
                    break;
                case 1:
                    if(staffs.Count == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("There are no users to modify");
                    }
                    else 
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Enter username");
                        while(true)
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("->");
                            tempUsername = Console.ReadLine();
                            for (int i = 1; i < staffs.Count; i++)
                            {
                                if (staffs[i].authenticateUsername(tempUsername))
                                {
                                    isExist = true;
                                    userIndex = i;
                                    break;
                                }

                            }
                            if(isExist)
                            {
                                Console.ForegroundColor = ConsoleColor.Green ;
                                Console.WriteLine($"Modifying details for {staffs[userIndex].Username}");

                                //modifying Name
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine($"Enter new name (leave blank to use current name)");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.Write("->");
                                tempName = Console.ReadLine();
                                if (!String.IsNullOrWhiteSpace(tempName))
                                {
                                    changeRequestsUser(staffs[authUserIndex].IsAdmin, staffs[userIndex].Username, tempName);
                                    staffs[userIndex].modifyName(staffs[authUserIndex].IsAdmin, tempName);
                                }

                                //modifying password
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine($"Enter new password (leave blank to use current password)");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.Write("->");
                                tempPassword = Console.ReadLine();
                                if (!String.IsNullOrWhiteSpace(tempPassword))
                                {
                                    staffs[userIndex].modifyPassword(staffs[authUserIndex].IsAdmin, tempPassword);
                                }

                                Console.ForegroundColor= ConsoleColor.Green;
                                Console.WriteLine("User Modified");
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine("Press any key to continue");
                                Console.ReadKey();
                                break;


                            }
                            else 
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Username not found, try again");
                            }

                        }
                        
                    }
                    administratorPanel();
                    break;
                case 2:
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Modifying details for administrator");

                    //modifying Name
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine($"Enter new name (leave blank to use current name)");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("->");
                    tempName = Console.ReadLine();
                    if (!String.IsNullOrWhiteSpace(tempName))
                    {
                        staffs[0].modifyName(staffs[authUserIndex].IsAdmin, tempName);
                    }

                    //modifying password
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine($"Enter new password (leave blank to use current password)");
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("->");
                    tempPassword = Console.ReadLine();
                    if (!String.IsNullOrWhiteSpace(tempPassword))
                    {
                        staffs[0].modifyPassword(staffs[authUserIndex].IsAdmin, tempPassword);
                    }

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Administrator Modified");
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Press any key to continue");
                    Console.ReadKey();
                    administratorPanel();
                    break;
                case 3:
                    if (staffs.Count == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("There are no users to delete");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Enter username");
                        while (true)
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("->");
                            tempUsername = Console.ReadLine();
                            for (int i = 1; i < staffs.Count; i++)
                            {
                                if (staffs[i].authenticateUsername(tempUsername))
                                {
                                    isExist = true;
                                    userIndex = i;
                                    break;
                                }

                            }
                            if (isExist)
                            {
                                staffs.RemoveAt(userIndex);

                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("User deleted");
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine("Press any key to continue");
                                Console.ReadKey();
                                break;


                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Username not found, try again");
                            }

                        }

                    }
                    administratorPanel();
                    break;
                case 4:
                    if (staffs.Count == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("There are no users to display");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Enter username");
                        while (true)
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Write("->");
                            tempUsername = Console.ReadLine();
                            for (int i = 1; i < staffs.Count; i++)
                            {
                                if (staffs[i].authenticateUsername(tempUsername))
                                {
                                    isExist = true;
                                    userIndex = i;
                                    break;
                                }

                            }
                            if (isExist)
                            {
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("User details\nUsername | Name | Password");
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine($"{staffs[userIndex].Username} | {staffs[userIndex].Name} | {staffs[userIndex].requestPassword(staffs[authUserIndex].IsAdmin)}");
                                
                                break;

                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Username not found, try again");
                            }

                        }

                    }
                    administratorPanel();
                    break;
                case 5:
                    if (staffs.Count == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("There are no users to display");
                    }
                    else 
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("All user details\nUsername | Name | Password");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        for (int i = 1; i < staffs.Count; i++)
                        {
                            Console.WriteLine($"{staffs[i].Username} | {staffs[i].Name} | {staffs[i].requestPassword(staffs[authUserIndex].IsAdmin)}");
                        }
                    }

                    administratorPanel();
                    break;
                case 6:
                    if (pendingRequests.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("There are no pending request to display");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("All pending requests details\nRequest ID | Username | Name | Item | Quantity | Unit | Room | Date (MM:DD:YYYY) and Time Requested");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        for (int i = 0; i < pendingRequests.Count; i++)
                        {
                            Console.WriteLine($"{pendingRequests[i].ReqId} | {pendingRequests[i].Username} | {pendingRequests[i].Name} | {pendingRequests[i].ItemRequest} | {pendingRequests[i].Quantity} | {pendingRequests[i].QuantityUnit} | {pendingRequests[i].Room} | {pendingRequests[i].TimeRequested}");
                        }
                    }
                    administratorPanel();
                    break;
                default:
                    authenticate();
                    break;
            }
            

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

        //Request change methods
        //methods used for changing details of certain requests when admin modified a user
        internal static void changeRequestsUser(bool isAdmin ,  string username , string name)
        {
            if (isAdmin)
            {
                for (int i = 0; i < pendingRequests.Count; i++)
                {
                    if (pendingRequests[i].verifyUser(username))
                    {
                        pendingRequests[i].Name = name;
                    }
                }

                for (int i = 0; i < notifFinishedRequests.Count; i++)
                {
                    if (notifFinishedRequests[i].verifyUser(username))
                    {
                        notifFinishedRequests[i].Name = name;
                    }
                }
            }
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

        static string inputMandatoryText()
        {
            string text = "";

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("->");
                text = Console.ReadLine(); 
                if (!String.IsNullOrWhiteSpace(text))
                {
                    break;
                }
                Console.ForegroundColor= ConsoleColor.Red;
                Console.WriteLine("This field should not be empty");
            }

            return text;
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
        public void modifyName(bool isAdmin, string name)
        {
            if (isAdmin)
            {
                this.name = name;
            }

        }
        public void modifyPassword(bool isAdmin, string password)
        {
            if (isAdmin)
            {
                this.password = password;
            }

        }

        public string requestPassword(bool isAdmin)
        {
            if(isAdmin)
            {
                return this.password;
            }
            return "Access denied";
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
            this.username = "administrator";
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
        username - who requested the item (username)
        name - name of the user
        quantity - how many items needed
        quantityUnit - unit for the quantiy (e.g. pieces)
        pharmaUsername - who processed the request
        pharmaName - name of pharmaUsername
        reqId - request ID
         */
        private string itemRequest, room, username, name, quantityUnit, pharmaUsername, pharmaName , reqId;
        private double quantity;

        private DateTime timeRequested;
        private DateTime timeCompleted;

        public Request(string reqId,string username, string name, string itemRequest, double quantity, string quantityUnit, string room  )
        {
            this.reqId = reqId;
            this.itemRequest = itemRequest;
            this.room = room;
            this.username = username;
            this.quantityUnit = quantityUnit;
            this.quantity = quantity;
            this.name = name;
            this.timeRequested = DateTime.Now;
        }

        public void completeRequest(bool isAccepted , string pharmaUsername , string pharmaName)
        {
            this.isAccepted = isAccepted;
            this.timeCompleted = DateTime.Now;
            this.pharmaUsername = pharmaUsername;
            this.pharmaName = pharmaName;
        }

        public string PharmaUsername
        {
            get { return this.pharmaUsername; }
        }

        public string PharmaName
        {
            get { return this.pharmaName; }
        }

        public string ReqId
        {
            get {return this.reqId;}
        }

        public string TimeCompleted
        {
            get {  return this.timeCompleted.ToString(); }
        }

        public string TimeRequested
        {
            get { return this.timeRequested.ToString(); }
        }

        public string Name
        {
            get { return this.name; }
            set { this.name = value; }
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
        public string Username
        {
            get { return this.username; }
            set { this.username = value; }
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

        public bool verifyUser(string username)
        {
            return string.Equals(username, this.username, StringComparison.Ordinal);
        }

    }

    internal class Stock
    {
        private string unit , item , stockId;
        private double quantity;

        public Stock(string stockId, string item , double quantity , string unit)
        {
            this.stockId = stockId;
            this.item = item;
            this.quantity = quantity;
            this.unit = unit;
        }
        
        public void modifyItem(string item)
        {
            this.item = item;
        }

        public void modifyUnit(string unit)
        {
            
            this.unit = unit;
        }
        public void modifyQuantity(double modValue)
        {
            this.quantity += modValue; 
        }
        public bool verifyId(string stockId)
        {
            return string.Equals(stockId, this.stockId, StringComparison.Ordinal);
        }

        public string StockId
        {
            get{return this.stockId;}
        }

        public string Item
        {
            get { return this.item; }
        }

        public string Unit
        {
            get { return this.unit; }
        }

        public double Quantity
        {
            get { return this.quantity;}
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