using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;
using HospitalPharmacyManagement;
using Spectre.Console;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Security;


//to do list

//improve item searching system
//fix guestuser (copy revised searching system)
//revise request rejection system (quantity)
//revise finishedRequests file handling (do not load in memory)
//improve ui with spectre
//add graph reports
//add all district hospitals

namespace HospitalPharmacyManagement
{
    internal class Program
    {
        //file paths

        internal static int currentBranchIndex;
        internal static List<string> branchesName = new List<string> { "Cebu Provincial Hospital - Balamban" , "Cebu Provincial Hospital - Bogo" , "Cebu Provincial Hospital - Carcar" , "Cebu Provincial Hospital - Danao" };
        internal static List<string> branchesPath = new List<string> { "CebuProvincialHospital_Balamban" , "CebuProvincialHospital_Bogo" , "CebuProvincialHospital_Carcar" , "CebuProvincialHospital_Danao" };
        internal static string currentBranchPath = "";

        internal static string administratorPath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", currentBranchPath, "administrator.csv"); }
        internal static string userBasePath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", currentBranchPath, "users.csv"); }
        internal static string tempUserBasePath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", currentBranchPath, "temp_users.csv");}

        internal static string mainAdministratorPath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", "mainAdministrator.csv"); }

        internal static string availableNumbersPath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", currentBranchPath, "availableNumbers.csv");}
        internal static string tempAvailableNumbersPath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", currentBranchPath, "temp_availableNumbers.csv");}

        internal static string inventoryPath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", currentBranchPath, "inventory.csv");}
        internal static string tempInventoryPath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", currentBranchPath, "temp_inventory.csv");}

        internal static string pendingRequestsPath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", currentBranchPath, "pendingRequests.csv");}
        internal static string tempPendingRequestsPath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", currentBranchPath, "temp_pendingRequests.csv");}

        internal static string notifRequestsPath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", currentBranchPath, "notifRequests.csv");}
        internal static string tempNotifRequestsPath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", currentBranchPath, "temp_notifRequests.csv");}

        internal static string notifAbortedRequestsPath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", currentBranchPath, "abortedRequests.csv");}
        internal static string tempNotifAbortedRequestsPath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", currentBranchPath, "temp_abortedRequests.csv");}

        internal static string finishedRequestsPath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", currentBranchPath, "finishedRequests.csv");}

        //configs
        internal static string initializeBranchPath() { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "csvFiles", currentBranchPath, "branchInitialize.csv"); }

        //loaded values

        internal static List<Staff> staffs = new List<Staff> { };

        internal static List<Request> pendingRequests = new List<Request> { };
        internal static List<Request> notifFinishedRequests = new List<Request>();
        internal static List<Request> notifAbortedRequests = new List<Request>();
        internal static List<Request> finishedRequests = new List<Request>();
        internal static List<Stock> stocks = new List<Stock> { };

        internal static int availableUsernameNumber = 0;
        internal static int availableStockNumber = 0;
        internal static int availableRequestNumber = 0;

        //file handling methods

        //!!! REMOVE THIS METHOD LATER PRESENTATION ONLY - NOT MEMORY EFFICIENT - USED FOR SEARCH AND DISPLAY FINISHED REQUESTS!!!
        internal static void loadFinishedRequests()
        {
            using (var reader = new StreamReader(finishedRequestsPath()))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Read();
                csv.ReadHeader();

                while (csv.Read())
                {
                    string reqId = csv.GetField<string>("ReqId");
                    string username = csv.GetField<string>("Username");
                    string name = csv.GetField<string>("Name");
                    string stkId = csv.GetField<string>("StkId");
                    string itemRequest = csv.GetField<string>("ItemRequest");
                    double quantity = csv.GetField<double>("Quantity");
                    string quantityUnit = csv.GetField<string>("QuantityUnit");
                    string room = csv.GetField<string>("Room");
                    DateTime timeRequested = csv.GetField<DateTime>("TimeRequested");
                    bool isAccepted = csv.GetField<bool>("IsAccepted");
                    string pharmaUsername = csv.GetField<string>("PharmaUsername");
                    string pharmaName = csv.GetField<string>("PharmaName");
                    DateTime timeCompleted = csv.GetField<DateTime>("TimeCompleted");


                    finishedRequests.Add(new Request(reqId, username, name, stkId, itemRequest, quantity, quantityUnit, room, timeRequested, isAccepted, pharmaUsername, pharmaName, timeCompleted));

                }

            }
        }

        internal static void loadUserBase()
        {

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Loading users, please wait");

            //load admin
            using (var reader = new StreamReader(administratorPath()))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Read();
                csv.ReadHeader();
                csv.Read();

                string username = csv.GetField<string>("UserName");
                string name = csv.GetField<string>("Name");
                string password = csv.GetField<string>("Password");
                staffs.Add(new Administrator(username, name, password));

            }

            //load users
            using (var reader = new StreamReader(userBasePath()))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Read();
                csv.ReadHeader();

                while (csv.Read())
                {
                    string username = csv.GetField<string>("UserName");
                    string name = csv.GetField<string>("Name");
                    string password = csv.GetField<string>("Password");
                    bool isPharmacist = csv.GetField<bool>("IsPharmacist");
                    if (isPharmacist)
                    {
                        staffs.Add(new Pharmacists(username, name, password));
                    }
                    else
                    {
                        staffs.Add(new MedicalStaff(username, name, password));
                    }
                }

            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Users loaded\n");
        }
        internal static void updateUserBase(bool isAdmin)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Updating userbase, please wait");

            using (var writer = new StreamWriter(tempUserBasePath()))
            using (var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {


                csvWriter.WriteField("UserName");
                csvWriter.WriteField("Name");
                csvWriter.WriteField("Password");
                csvWriter.WriteField("IsPharmacist");

                csvWriter.NextRecord();

                foreach (var staff in staffs)
                {
                    if(staff.Username == "administrator")
                    {
                        continue;
                    }
                    csvWriter.WriteField(staff.Username);
                    csvWriter.WriteField(staff.Name);
                    csvWriter.WriteField(staff.requestPassword(isAdmin));
                    csvWriter.WriteField(staff.IsPharmacist);

                    csvWriter.NextRecord();
                }
            }

            File.Delete(userBasePath());
            File.Move(tempUserBasePath(), userBasePath());

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Userbase updated\n");
        }

        internal static void loadAvailableNumbers()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Loading available numbers, please wait");

            using (var reader = new StreamReader(availableNumbersPath()))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Read();
                csv.ReadHeader();

                while (csv.Read())
                {
                    availableUsernameNumber = csv.GetField<int>("usernameNumber");
                    availableStockNumber = csv.GetField<int>("stockNumber");
                    availableRequestNumber = csv.GetField<int>("requestNumber");

                }

            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Available numbers loaded\n");
        }
        internal static void updateAvailableNumbers()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Updating available numbers, please wait");

            using (var writer = new StreamWriter(tempAvailableNumbersPath()))
            using (var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {


                csvWriter.WriteField("usernameNumber");
                csvWriter.WriteField("stockNumber");
                csvWriter.WriteField("requestNumber");

                csvWriter.NextRecord();

                csvWriter.WriteField(availableUsernameNumber);
                csvWriter.WriteField(availableStockNumber);
                csvWriter.WriteField(availableRequestNumber);

                csvWriter.NextRecord();


            }

            File.Delete(availableNumbersPath());
            File.Move(tempAvailableNumbersPath(), availableNumbersPath());

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Available numbers updated\n");
        }

        internal static void loadInventory()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Loading inventory, please wait");

            using (var reader = new StreamReader(inventoryPath()))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Read();
                csv.ReadHeader();

                while (csv.Read())
                {
                    string stockId = csv.GetField<string>("StockId");
                    string item = csv.GetField<string>("Item");
                    double quantity = csv.GetField<double>("Quantity");
                    string unit = csv.GetField<string>("Unit");
                    string shelf = csv.GetField<string>("Shelf");
                    bool hasExpiration = csv.GetField<bool>("HasExpiration");
                    DateOnly expiration = csv.GetField<DateOnly>("Expiration");
                    bool reqPrescription = csv.GetField<bool>("ReqPrescription");

                    stocks.Add(new Stock(stockId, item, quantity, unit, shelf, hasExpiration , expiration , reqPrescription));

                }

            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Inventory loaded\n");
        }
        internal static void updateInventory()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Updating inventory, please wait");

            using (var writer = new StreamWriter(tempInventoryPath()))
            using (var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {


                csvWriter.WriteField("StockId");
                csvWriter.WriteField("Item");
                csvWriter.WriteField("Quantity");
                csvWriter.WriteField("Unit");

                csvWriter.WriteField("Shelf");
                csvWriter.WriteField("HasExpiration");
                csvWriter.WriteField("Expiration");
                csvWriter.WriteField("ReqPrescription");
                csvWriter.NextRecord();

                foreach (var stock in stocks)
                {
                    csvWriter.WriteField(stock.StockId);
                    csvWriter.WriteField(stock.Item);
                    csvWriter.WriteField(stock.Quantity);
                    csvWriter.WriteField(stock.Unit);

                    csvWriter.WriteField(stock.Shelf);
                    csvWriter.WriteField(stock.HasExpiration);
                    csvWriter.WriteField(stock.Expiration);
                    csvWriter.WriteField(stock.ReqPrescription);

                    csvWriter.NextRecord();
                }

            }

            File.Delete(inventoryPath());
            File.Move(tempInventoryPath(), inventoryPath());

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Inventory updated\n");
        }

        internal static void loadRequests()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Loading requests, please wait");

            //pending requests
            using (var reader = new StreamReader(pendingRequestsPath()))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Read();
                csv.ReadHeader();


                while (csv.Read())
                {
                    string reqId = csv.GetField<string>("ReqId");
                    string username = csv.GetField<string>("Username");
                    string name = csv.GetField<string>("Name");
                    string stkId = csv.GetField<string>("StkId");
                    string itemRequest = csv.GetField<string>("ItemRequest");
                    double quantity = csv.GetField<double>("Quantity");
                    string quantityUnit = csv.GetField<string>("QuantityUnit");
                    string room = csv.GetField<string>("Room");
                    DateTime timeRequested = csv.GetField<DateTime>("TimeRequested");

                    pendingRequests.Add(new Request(reqId, username, name, stkId, itemRequest, quantity, quantityUnit, room, timeRequested));

                }

            }

            //notif requests
            using (var reader = new StreamReader(notifRequestsPath()))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Read();
                csv.ReadHeader();

                while (csv.Read())
                {
                    string reqId = csv.GetField<string>("ReqId");
                    string username = csv.GetField<string>("Username");
                    string name = csv.GetField<string>("Name");
                    string stkId = csv.GetField<string>("StkId");
                    string itemRequest = csv.GetField<string>("ItemRequest");
                    double quantity = csv.GetField<double>("Quantity");
                    string quantityUnit = csv.GetField<string>("QuantityUnit");
                    string room = csv.GetField<string>("Room");
                    DateTime timeRequested = csv.GetField<DateTime>("TimeRequested");
                    bool isAccepted = csv.GetField<bool>("IsAccepted");
                    string pharmaUsername = csv.GetField<string>("PharmaUsername");
                    string pharmaName = csv.GetField<string>("PharmaName");
                    DateTime timeCompleted = csv.GetField<DateTime>("TimeCompleted");


                    notifFinishedRequests.Add(new Request(reqId, username, name, stkId, itemRequest, quantity, quantityUnit, room, timeRequested, isAccepted, pharmaUsername, pharmaName, timeCompleted));

                }

            }

            //aborted requests
            using (var reader = new StreamReader(notifAbortedRequestsPath()))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Read();
                csv.ReadHeader();

                while (csv.Read())
                {
                    string reqId = csv.GetField<string>("ReqId");
                    string username = csv.GetField<string>("Username");
                    string name = csv.GetField<string>("Name");
                    string stkId = csv.GetField<string>("StkId");
                    string itemRequest = csv.GetField<string>("ItemRequest");
                    double quantity = csv.GetField<double>("Quantity");
                    string quantityUnit = csv.GetField<string>("QuantityUnit");
                    string room = csv.GetField<string>("Room");
                    DateTime timeRequested = csv.GetField<DateTime>("TimeRequested");
                    bool isAccepted = csv.GetField<bool>("IsAccepted");
                    string pharmaUsername = csv.GetField<string>("PharmaUsername");
                    string pharmaName = csv.GetField<string>("PharmaName");
                    DateTime timeCompleted = csv.GetField<DateTime>("TimeCompleted");


                    notifAbortedRequests.Add(new Request(reqId, username, name, stkId, itemRequest, quantity, quantityUnit, room, timeRequested, isAccepted, pharmaUsername, pharmaName, timeCompleted));

                }

            }




            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Requests loaded\n");
        }
        internal static void updateRequests()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Updating requests, please wait");

            //pending requests
            using (var writer = new StreamWriter(tempPendingRequestsPath()))
            using (var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {


                csvWriter.WriteField("ReqId");
                csvWriter.WriteField("Username");
                csvWriter.WriteField("Name");
                csvWriter.WriteField("StkId");

                csvWriter.WriteField("ItemRequest");
                csvWriter.WriteField("Quantity");
                csvWriter.WriteField("QuantityUnit");

                csvWriter.WriteField("Room");
                csvWriter.WriteField("TimeRequested");

                csvWriter.NextRecord();

                foreach (var request in pendingRequests)
                {
                    csvWriter.WriteField(request.ReqId);
                    csvWriter.WriteField(request.Username);
                    csvWriter.WriteField(request.Name);
                    csvWriter.WriteField(request.StkId);
                    csvWriter.WriteField(request.ItemRequest);
                    csvWriter.WriteField(request.Quantity);
                    csvWriter.WriteField(request.QuantityUnit);
                    csvWriter.WriteField(request.Room);
                    csvWriter.WriteField(request.TimeRequested);

                    csvWriter.NextRecord();
                }

            }
            File.Delete(pendingRequestsPath());
            File.Move(tempPendingRequestsPath(), pendingRequestsPath());

            //notif requests
            using (var writer = new StreamWriter(tempNotifRequestsPath()))
            using (var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {


                csvWriter.WriteField("ReqId");
                csvWriter.WriteField("Username");
                csvWriter.WriteField("Name");
                csvWriter.WriteField("StkId");

                csvWriter.WriteField("ItemRequest");
                csvWriter.WriteField("Quantity");
                csvWriter.WriteField("QuantityUnit");

                csvWriter.WriteField("Room");
                csvWriter.WriteField("TimeRequested");
                csvWriter.WriteField("IsAccepted");

                csvWriter.WriteField("PharmaUsername");
                csvWriter.WriteField("PharmaName");
                csvWriter.WriteField("TimeCompleted");

                csvWriter.NextRecord();

                foreach (var request in notifFinishedRequests)
                {
                    csvWriter.WriteField(request.ReqId);
                    csvWriter.WriteField(request.Username);
                    csvWriter.WriteField(request.Name);
                    csvWriter.WriteField(request.StkId);
                    csvWriter.WriteField(request.ItemRequest);
                    csvWriter.WriteField(request.Quantity);
                    csvWriter.WriteField(request.QuantityUnit);
                    csvWriter.WriteField(request.Room);
                    csvWriter.WriteField(request.TimeRequested);
                    csvWriter.WriteField(request.IsAccepted);
                    csvWriter.WriteField(request.PharmaUsername);
                    csvWriter.WriteField(request.PharmaName);
                    csvWriter.WriteField(request.TimeCompleted);

                    csvWriter.NextRecord();
                }

            }
            File.Delete(notifRequestsPath());
            File.Move(tempNotifRequestsPath(), notifRequestsPath());

            //aborted requests
            using (var writer = new StreamWriter(tempNotifAbortedRequestsPath()))
            using (var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {


                csvWriter.WriteField("ReqId");
                csvWriter.WriteField("Username");
                csvWriter.WriteField("Name");
                csvWriter.WriteField("StkId");

                csvWriter.WriteField("ItemRequest");
                csvWriter.WriteField("Quantity");
                csvWriter.WriteField("QuantityUnit");

                csvWriter.WriteField("Room");
                csvWriter.WriteField("TimeRequested");
                csvWriter.WriteField("IsAccepted");

                csvWriter.WriteField("PharmaUsername");
                csvWriter.WriteField("PharmaName");
                csvWriter.WriteField("TimeCompleted");

                csvWriter.NextRecord();

                foreach (var request in notifAbortedRequests)
                {
                    csvWriter.WriteField(request.ReqId);
                    csvWriter.WriteField(request.Username);
                    csvWriter.WriteField(request.Name);
                    csvWriter.WriteField(request.StkId);
                    csvWriter.WriteField(request.ItemRequest);
                    csvWriter.WriteField(request.Quantity);
                    csvWriter.WriteField(request.QuantityUnit);
                    csvWriter.WriteField(request.Room);
                    csvWriter.WriteField(request.TimeRequested);
                    csvWriter.WriteField(request.IsAccepted);
                    csvWriter.WriteField(request.PharmaUsername);
                    csvWriter.WriteField(request.PharmaName);
                    csvWriter.WriteField(request.TimeCompleted);

                    csvWriter.NextRecord();
                }

            }
            File.Delete(notifAbortedRequestsPath());
            File.Move(tempNotifAbortedRequestsPath(), notifAbortedRequestsPath());

            //finished requests 
            using (var reader = new StreamReader(initializeBranchPath()))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Read();
                csv.ReadHeader();
                csv.Read();

                bool initialFinishRequest = csv.GetField<bool>("InitialFinishRequest");
                if (initialFinishRequest)
                {
                    using (var writer = new StreamWriter(finishedRequestsPath()))
                    using (var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture))
                    {


                        csvWriter.WriteField("ReqId");
                        csvWriter.WriteField("Username");
                        csvWriter.WriteField("Name");
                        csvWriter.WriteField("StkId");

                        csvWriter.WriteField("ItemRequest");
                        csvWriter.WriteField("Quantity");
                        csvWriter.WriteField("QuantityUnit");

                        csvWriter.WriteField("Room");
                        csvWriter.WriteField("TimeRequested");
                        csvWriter.WriteField("IsAccepted");

                        csvWriter.WriteField("PharmaUsername");
                        csvWriter.WriteField("PharmaName");
                        csvWriter.WriteField("TimeCompleted");

                        csvWriter.NextRecord();

                        foreach (var request in finishedRequests)
                        {
                            csvWriter.WriteField(request.ReqId);
                            csvWriter.WriteField(request.Username);
                            csvWriter.WriteField(request.Name);
                            csvWriter.WriteField(request.StkId);
                            csvWriter.WriteField(request.ItemRequest);
                            csvWriter.WriteField(request.Quantity);
                            csvWriter.WriteField(request.QuantityUnit);
                            csvWriter.WriteField(request.Room);
                            csvWriter.WriteField(request.TimeRequested);
                            csvWriter.WriteField(request.IsAccepted);
                            csvWriter.WriteField(request.PharmaUsername);
                            csvWriter.WriteField(request.PharmaName);
                            csvWriter.WriteField(request.TimeCompleted);

                            csvWriter.NextRecord();
                        }

                    }
                }
                else
                {
                    var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                    {
                        HasHeaderRecord = false,
                    };

                    using (var stream = File.Open(finishedRequestsPath(), FileMode.Append))
                    using (var writer = new StreamWriter(stream))
                    using (var csvWriter = new CsvWriter(writer, config))
                    {
                        foreach (var request in finishedRequests)
                        {
                            csvWriter.WriteField(request.ReqId);
                            csvWriter.WriteField(request.Username);
                            csvWriter.WriteField(request.Name);
                            csvWriter.WriteField(request.StkId);
                            csvWriter.WriteField(request.ItemRequest);
                            csvWriter.WriteField(request.Quantity);
                            csvWriter.WriteField(request.QuantityUnit);
                            csvWriter.WriteField(request.Room);
                            csvWriter.WriteField(request.TimeRequested);
                            csvWriter.WriteField(request.IsAccepted);
                            csvWriter.WriteField(request.PharmaUsername);
                            csvWriter.WriteField(request.PharmaName);
                            csvWriter.WriteField(request.TimeCompleted);

                            csvWriter.NextRecord();
                        }
                    }
                }
                

                

            }
            //update branch initialize - InitialFinishRequest used for proper initalize CSV file for finished request
            using (var writer = new StreamWriter(initializeBranchPath()))
            using (var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csvWriter.WriteField("InitialFinishRequest");
                csvWriter.NextRecord();
                csvWriter.WriteField(false);
                csvWriter.NextRecord();
            }
                finishedRequests.Clear();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Requests updated\n");
        }

        internal static void loadAdministrators()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Loading administrators, please wait");

            //load main admin
            using (var reader = new StreamReader(mainAdministratorPath()))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Read();
                csv.ReadHeader();
                csv.Read();

                string username = csv.GetField<string>("UserName");
                string name = csv.GetField<string>("Name");
                string password = csv.GetField<string>("Password");
                staffs.Add(new MainAdministrator(username, name, password));

            }
            //load branch admins
            for (int i = 0; i < branchesPath.Count; i++)
            {
                currentBranchPath = branchesPath[i];

                using (var reader = new StreamReader(administratorPath()))
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    csv.Read();
                    csv.ReadHeader();
                    csv.Read();

                    string username = csv.GetField<string>("UserName");
                    string name = csv.GetField<string>("Name");
                    string password = csv.GetField<string>("Password");
                    staffs.Add(new Administrator(username, name, password));

                }
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Administrators loaded\n");

        }

        //authentication values
        internal static string authUsername;
        internal static string authPassword;
        internal static int authUserIndex;
        internal static bool userNameAuthenticated;


        static void Main(string[] args)
        {
            
            /*
            string[] options = { "Start Game", "Load Save", "Options", "Exit" };
            int selectedIndex = 0;
            ConsoleKey key;

            Console.CursorVisible = false;

            do
            {
                Console.Clear();
                Console.WriteLine("Use Up/Down arrows to navigate and Enter to select:\n");

                for (int i = 0; i < options.Length; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"> {options[i]}");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"  {options[i]}");
                    }
                }

                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                {
                    selectedIndex = (selectedIndex == 0) ? options.Length - 1 : selectedIndex - 1;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selectedIndex = (selectedIndex == options.Length - 1) ? 0 : selectedIndex + 1;
                }

            } while (key != ConsoleKey.Enter);

            Console.CursorVisible = true;
            */

            initialize();
        }

        internal static void initialize() //select branches
        {
            Console.Clear();

            staffs.Clear();
            pendingRequests.Clear();
            notifFinishedRequests.Clear();
            notifAbortedRequests.Clear();
            finishedRequests.Clear();
            stocks.Clear();

            loadAdministrators();

            Console.Clear();

            displayHeader();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("BRANCHES SELECTION PANEL\n");

            int action;
            Console.ForegroundColor= ConsoleColor.Blue;
            Console.WriteLine("[0]Log in - Main Administrator\n\nBranches");
            for (int i = 0; i < branchesName.Count; i++)
            {
                Console.WriteLine($"[{(i + 1)}]{branchesName[i]}");
            }
            action = inputInt(0,branchesName.Count,2);
            if (action == 0)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"Enter password for main administrator");
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("->");
                    authPassword = inputPassword();

                    if (staffs[0].authenticatePassword(authPassword))
                    {
                        Console.Clear();
                        displayHeader();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Welcome, {staffs[0].Name}");
                        break;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nIncorrect password");
                    }
                }

                mainAdministrationPanel();
            }
            else
            {
                currentBranchIndex = action - 1;
                currentBranchPath = branchesPath[currentBranchIndex];

                Console.Clear();

                staffs.Clear();
                pendingRequests.Clear();
                notifFinishedRequests.Clear();
                notifAbortedRequests.Clear();
                finishedRequests.Clear();
                stocks.Clear();


                loadAvailableNumbers();
                loadUserBase();
                loadInventory();
                loadRequests();

                authenticate();
            }



            
        }

        internal static void authenticate() // authenticate user
        {
            
            Console.Clear();
            displayHeader();

            bool isGuest = false;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"LOG IN PANEL [{branchesName[currentBranchIndex]}]\n");

            //authenticating username
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Enter username (enter \"guest\" for guest mode)");
            while (true)
            {
                userNameAuthenticated = false;
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("->");
                authUsername = Console.ReadLine();
                if(string.Equals(authUsername, "guest", StringComparison.Ordinal))
                {
                    isGuest = true;
                    break;
                }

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
                if(isGuest)
                {
                    Console.Clear();
                    displayHeader();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Welcome, Guest");
                    guestUserPanel();
                    break;
                }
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
                    else if (staffs[authUserIndex].IsAdmin)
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
            ((Pharmacists)staffs[authUserIndex]).checkExpiration();
            int action;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nSelect action\n[0]Display all pending request details\n[1]Display all stock details\n" +
                "[2]Create item\n[3]Delete item\n[4]Modify stocks\n[5]Search an item\n[6]Search a pending request\n[7]Approve a request\n[8]Display all finished request details\n[9]Search a finished request\n[10]Search an item in other branches\n[11]Log out");
            action = inputInt(0, 11, 2);

            switch (action)
            {

                case 0:
                    staffs[authUserIndex].displayAllPendingRequests();

                    pharmacistsPanel();
                    break;
                case 1:
                    staffs[authUserIndex].displayAllStocks();
                    pharmacistsPanel();
                    break;
                case 2:
                    ((Pharmacists)staffs[authUserIndex]).createItem();


                    pharmacistsPanel();
                    break;
                case 3:
                    ((Pharmacists)staffs[authUserIndex]).deleteStock();
                    pharmacistsPanel();
                    break;
                case 4:
                    ((Pharmacists)staffs[authUserIndex]).modifyStock();
                    pharmacistsPanel();
                    break;
                case 5:
                    staffs[authUserIndex].searchItem();
                    pharmacistsPanel();
                    break;
                case 6:
                    staffs[authUserIndex].searchPendingRequests();
                    pharmacistsPanel();
                    break;
                case 7:
                    ((Pharmacists)staffs[authUserIndex]).approveRequest();
                    pharmacistsPanel();
                    break;
                case 8:
                    staffs[authUserIndex].displayAllFinishedRequests();
                    pharmacistsPanel();
                    break;
                case 9:
                    staffs[authUserIndex].searchFinishedRequests();
                    pharmacistsPanel();
                    break;
                case 10:
                    ((Pharmacists)staffs[authUserIndex]).searchOtherBranchStock();
                    pharmacistsPanel();
                    break;
                default:

                    authenticate();
                    break;
            }

        }
        internal static void medicalStaffPanel()
        {
            ((MedicalStaff)staffs[authUserIndex]).notifFinishedAbortedRequest();

            int action;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nSelect action\n[0]Send a request\n[1]See pending requests\n[2]Display all stock details\n[3]Search a pending request\n[4]Cancel request\n" +
                "[5]Display all finished request details\n[6]Search a finished request\n[7]Log out");
            action = inputInt(0, 7, 2);
            switch (action)
            {
                case 0:
                    ((MedicalStaff)staffs[authUserIndex]).sendRequest();
                    medicalStaffPanel();
                    break;
                case 1:
                    ((MedicalStaff)staffs[authUserIndex]).displayAllPendingRequests();
                    medicalStaffPanel();
                    break;
                case 2:
                    staffs[authUserIndex].displayAllStocks();
                    medicalStaffPanel();
                    break;
                case 3:
                    ((MedicalStaff)staffs[authUserIndex]).searchPendingRequests();
                    medicalStaffPanel();
                    break;
                case 4:
                    ((MedicalStaff)staffs[authUserIndex]).cancelRequest();
                    medicalStaffPanel();
                    break;
                case 5:
                    ((MedicalStaff)staffs[authUserIndex]).displayAllFinishedRequests();
                    medicalStaffPanel();
                    break;
                case 6:
                    ((MedicalStaff)staffs[authUserIndex]).searchFinishedRequests();
                    medicalStaffPanel();
                    break;
                default:
                    authenticate();
                    break;
            }

        }
        internal static void administratorPanel()
        {
            int action;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nSelect action\n[0]Create a user\n[1]Modify a user\n[2]Delete a user\n" +
                "[3]Search a user\n[4]Display all user details\n[5]Display all pending request details\n[6]Search a pending request\n[7]Display all stock details\n[8]Search an item\n" +
                "[9]Display all finished request details\n[10]Search a finished request\n[11]Log out");
            action = inputInt(0, 12, 2);

            switch (action)
            {

                case 0:
                    ((Administrator)staffs[authUserIndex]).createUser();

                    administratorPanel();
                    break;
                case 1:
                    ((Administrator)staffs[authUserIndex]).modifyUser();

                    administratorPanel();
                    break;
                case 2:
                    ((Administrator)staffs[authUserIndex]).deleteUser();
                    administratorPanel();
                    break;
                case 3:
                    ((Administrator)staffs[authUserIndex]).searchUser();

                    administratorPanel();
                    break;
                case 4:
                    ((Administrator)staffs[authUserIndex]).displayUsers();

                    administratorPanel();
                    break;
                case 5:
                    staffs[authUserIndex].displayAllPendingRequests();
                    administratorPanel();
                    break;
                case 6:
                    staffs[authUserIndex].searchPendingRequests();
                    administratorPanel();
                    break;
                case 7:
                    staffs[authUserIndex].displayAllStocks();
                    administratorPanel();
                    break;
                case 8:
                    staffs[authUserIndex].searchItem();
                    administratorPanel();
                    break;
                case 9:
                    staffs[authUserIndex].displayAllFinishedRequests();
                    administratorPanel();
                    break;
                case 10:
                    staffs[authUserIndex].searchFinishedRequests();
                    administratorPanel();
                    break;
                default:
                    authenticate();
                    break;
            }


        }
        internal static void mainAdministrationPanel()
        {
            int action;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nSelect action\n[0]Modify main administrator\n[1]Modify an administrator\n[2]Display all administrator details\n[3]Log out");
            action = inputInt(0, 3, 2);

            switch (action)
            {

                case 0:
                    ((MainAdministrator)staffs[0]).modifyMainAdministrator();

                    mainAdministrationPanel();
                    break;
                case 1:
                    ((MainAdministrator)staffs[0]).modifyAdministrator();

                    mainAdministrationPanel();
                    break;
                case 2:
                    ((MainAdministrator)staffs[0]).displayAllAdministratorDetails();
                    mainAdministrationPanel();
                    break;
                default:
                    initialize();
                    break;
            }
        }

        internal static void guestUserPanel()
        {
            int action;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\nSelect action\n[0]Display all pharmacy products\n[1]Search an item\n[2]Search an item in other branches\n[3]Log out");
            action = inputInt(0, 3, 2);

            switch (action)
            { 
                case 0:
                    if (Program.stocks.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("There are no stocks to display");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("All pharmacy products\nItem | Quantity | Unit ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        for (int i = 0; i < Program.stocks.Count; i++)
                        {
                            Console.WriteLine($"{Program.stocks[i].Item} | {Program.stocks[i].Quantity} | {Program.stocks[i].Unit}");
                        }
                    }
                    guestUserPanel();
                    break;
                case 1:
                    
                    guestUserPanel();
                    break;
                case 2:
                    string tempItem;
                    List<string> similarItemsName = new List<string> { };
                    List<double> similarItemsQuantity = new List<double> { };
                    List<string> similarItemsBranch = new List<string> { };
                    List<string> similarItemsUnit = new List<string> { };

                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Enter name of item");
                    tempItem = Program.inputMandatoryText();

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Searching item in other branches");
                    for (int i = 0; i < Program.branchesName.Count; i++)
                    {
                        if (Program.currentBranchIndex == i)
                        {
                            continue;
                        }

                        Program.currentBranchPath = Program.branchesPath[i];

                        using (var reader = new StreamReader(Program.inventoryPath()))
                        using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                        {
                            csv.Read();
                            csv.ReadHeader();

                            while (csv.Read())
                            {
                                string item = csv.GetField<string>("Item");
                                double quantity = csv.GetField<double>("Quantity");
                                string unit = csv.GetField<string>("Unit");

                                if (item.Contains(tempItem, StringComparison.OrdinalIgnoreCase))
                                {
                                    similarItemsName.Add(item);
                                    similarItemsQuantity.Add(quantity);
                                    similarItemsBranch.Add(Program.branchesName[i]);
                                    similarItemsUnit.Add(unit);
                                }


                            }

                        }

                    }

                    if (similarItemsName.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Item not found in other branches");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Similar items\nItem | Quantity | Unit | Branch");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        for (int i = 0; i < similarItemsName.Count; i++)
                        {
                            Console.WriteLine($"{similarItemsName[i]} | {similarItemsQuantity[i]} | {similarItemsUnit[i]} |{similarItemsBranch[i]}");
                        }
                    }
                    Program.currentBranchPath = Program.branchesPath[Program.currentBranchIndex];
                    guestUserPanel();
                    break;
                default:

                    authenticate();
                    break;
            }
        }

        internal static void displayHeader()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("==================================================================\n||");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Cebu Provincial Hospital Pharmacy ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("Inventory and Request System");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("||\n||");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Version 1.0");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\t\t\t\t\t\t\t||\n==================================================================\n");

        }

        //Request change methods
        //methods used for changing details of certain requests when admin modified a user
        internal static void changeRequestsUser(bool isAdmin, string username, string name)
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
        internal static double inputDouble(double min = 0.0, double max = 0.0, int boCon = -1)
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

            switch (boCon)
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

        internal static int inputInt(double min = 0.0, double max = 0.0, int boCon = -1)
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

        internal static string inputPassword()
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

        internal static string inputMandatoryText()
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
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("This field should not be empty");
            }

            return text;
        }
    }


}