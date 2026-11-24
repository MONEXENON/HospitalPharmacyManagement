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
using System.Reflection.Emit;

namespace HospitalPharmacyManagement
{
    internal class Program
    {
        //file paths

        internal static int currentBranchIndex;
        internal static List<string> branchesName = new List<string> { "Cebu Provincial Hospital - Balamban" , "Cebu Provincial Hospital - Bogo" , "Cebu Provincial Hospital - Carcar" , "Cebu Provincial Hospital - Danao",
        "Bantayan District Hospital", "Daanbantayan District Hospital","Tuburan District Hospital", "Barili District Hospital", "Badian District Hospital",
        "Minglanilla District Hospital", "Oslob District Hospital", "Jose Ma. Borromeo Memorial Hospital - Pinamungajan", "Juan Dosado Memorial Hospital - Sogod",
        "Ricardo Maningo Memorial Hospital - Camotes", "Isidro Kintanar Memorial Hospital - Argao", "Mariano Cuenco Memorial Hospital - Malabuyoc" };
        internal static List<string> branchesPath = new List<string> { "CebuProvincialHospital_Balamban" , "CebuProvincialHospital_Bogo" , "CebuProvincialHospital_Carcar" , "CebuProvincialHospital_Danao",
        "BantayanDistrictHospital","DaanbantayanDistrictHospital","TuburanDistrictHospital", "BariliDistrictHospital", "BadianDistrictHospital",
        "MinglanillaDistrictHospital", "OslobDistrictHospital", "JoseMaBorromeoMemorialHospital_Pinamungajan", "JuanDosadoMemorialHospital_Sogod",
        "RicardoManingoMemorialHospital_Camotes", "IsidroKintanarMemorialHospital_Argao", "MarianoCuencoMemorialHospital_Malabuyoc" };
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

        //used for displayHeader
        internal static bool userPresent = false;
        internal static bool mainAdministratorPresent = false;
        internal static bool administratorPresent = false;
        internal static bool guestUserPresent = false;
        internal static bool branchPresent = false;
        internal static bool customMessagePresent = false;
        internal static string customMessage;

        //file handling methods


        internal static void loadUserBase()
        {
            AnsiConsole.Status()
                .Start("[MediumTurquoise]Loading users, please wait[/]", ctx =>
                {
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
        });
            AnsiConsole.MarkupLine("[MediumSpringGreen]Users loaded[/]");
        }
        internal static void updateUserBase(bool isAdmin)
        {

            AnsiConsole.Status()
                .Start("[MediumTurquoise]Updating userbase, please wait[/]", ctx =>
                {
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
                });
            AnsiConsole.MarkupLine("[MediumSpringGreen]Userbase updated[/]");

        }

        internal static void loadAvailableNumbers()
        {

            AnsiConsole.Status()
                .Start("[MediumTurquoise]Loading available numbers, please wait[/]", ctx =>
                {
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

                });
            AnsiConsole.MarkupLine("[MediumSpringGreen]Available numbers loaded[/]");
            
        }
        internal static void updateAvailableNumbers()
        {
            AnsiConsole.Status()
                .Start("[MediumTurquoise]Updating available numbers, please wait[/]", ctx =>
                {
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
                });
            AnsiConsole.MarkupLine("[MediumSpringGreen]Available numbers updated[/]");
          
        }

        internal static void loadInventory()
        {
            AnsiConsole.Status()
                .Start("[MediumTurquoise]Loading inventory, please wait[/]", ctx =>
                {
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
                });
            AnsiConsole.MarkupLine("[MediumSpringGreen]Inventory loaded[/]");
           
        }
        internal static void updateInventory()
        {
            AnsiConsole.Status()
                .Start("[MediumTurquoise]Updating inventory, please wait[/]", ctx =>
                {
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
                });
            AnsiConsole.MarkupLine("[MediumSpringGreen]Inventory updated[/]");
            
        }

        internal static void loadRequests()
        {
            AnsiConsole.Status()
                .Start("[MediumTurquoise]Loading requests, please wait[/]", ctx =>
                {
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
                });
            AnsiConsole.MarkupLine("[MediumSpringGreen]Requests loaded[/]");

        }
        internal static void updateRequests()
        {
            AnsiConsole.Status()
                .Start("[MediumTurquoise]Updating requests, please wait[/]", ctx =>
                {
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

            
                });
            AnsiConsole.MarkupLine("[MediumSpringGreen]Requests updated[/]");
        }

        internal static void updateFinishedRequests()
        {
            AnsiConsole.Status()
                .Start("[MediumTurquoise]Updating finished requests, please wait[/]", ctx =>
                {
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
            //update branch initialize - InitialFinishRequest used for proper initalize CSV file for finished request - set True (in file) if finished requests CSV is empty
            using (var writer = new StreamWriter(initializeBranchPath()))
            using (var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csvWriter.WriteField("InitialFinishRequest");
                csvWriter.NextRecord();
                csvWriter.WriteField(false);
                csvWriter.NextRecord();
            }
            finishedRequests.Clear();
                });
            AnsiConsole.MarkupLine("[MediumSpringGreen]Finished Requests updated[/]");
        }
        internal static void loadAdministrators()
        {
            AnsiConsole.Status()
                .Start("[MediumTurquoise]Loading administrators, please wait[/]", ctx =>
                {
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

            
                });
            AnsiConsole.MarkupLine("[MediumSpringGreen]Administrators loaded[/]");
        }

        //authentication values
        internal static string authUsername;
        internal static string authPassword;
        internal static int authUserIndex;
        internal static bool userNameAuthenticated;


        static void Main(string[] args)
        {
            initialize();
        }

        internal static void initialize() //select branches
        {
            Console.Clear(); //do not replace clear

            branchPresent = false;
            staffs.Clear();
            pendingRequests.Clear();
            notifFinishedRequests.Clear();
            notifAbortedRequests.Clear();
            finishedRequests.Clear();
            stocks.Clear();

            loadAdministrators();

            clearScreen();
            

            var branchItems = new List<(string Label, int Index)>();
            for (int i = 0; i < branchesName.Count; i++)
            {
                branchItems.Add((branchesName[i], (i + 1)));

            }
            var prompt = AnsiConsole.Prompt(
                new SelectionPrompt<(string Label, int Key)>()
                .Title("[green]BRANCHES SELECTION PANEL[/]")
                .UseConverter(choice => choice.Label)
                .AddChoices(
                    ("Log in - Main Administrator", 0)
                )
                .AddChoiceGroup(("[green]Branches[/]", -1), branchItems).PageSize(18)
            );
            var (label, action) = prompt;

            bool passwordFail = false;
            bool authenticated = false;
            int passAttempt = 4;
            if (action == 0)
            { //main admin
                

                while (true)
                {
                    clearScreen();
                    if (passwordFail)
                    {
                        if(passAttempt == 1)
                        {
                            AnsiConsole.MarkupLine($"[red]Incorrect password. Please try again. ({passAttempt} attempt remaining)[/]");
                        }
                        else
                        {
                            AnsiConsole.MarkupLine($"[red]Incorrect password. Please try again. ({passAttempt} attempts remaining)[/]");
                        }
                        
                    }
                    else
                    {
                        Console.WriteLine();
                    }
                    authPassword = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter password for main administrator[/]:")
                        .Secret()
                    );

                    if (staffs[0].authenticatePassword(authPassword))
                    {
                        authenticated = true;
                        break;
                    }
                    passwordFail = true;
                    passAttempt--;
                    if(passAttempt == 0)
                    {
                        break;
                    }


                }
                if(authenticated)
                {
                    mainAdministratorPresent = true;
                    clearScreen();
                    mainAdministrationPanel();
                }
                else
                {
                    clearScreen();
                    AnsiConsole.MarkupLine($"[red]Log in failed. Press any key to return to Branch Selection Menu.[/]");
                    Console.ReadKey(true);
                    initialize();
                    
                }
                
            }
            else
            {
                currentBranchIndex = action - 1;
                currentBranchPath = branchesPath[currentBranchIndex];

                Console.Clear(); // do not replace clear

                staffs.Clear();


                loadAvailableNumbers();
                loadUserBase();
                loadInventory();
                loadRequests();

                branchPresent = true;

                authenticate();
            }

        }

        internal static void authenticate() // authenticate user
        {
            
            

            bool isGuest = false;
            bool changeBranch = false;

            bool userFail = false;
            bool passwordFail = false;
            int passAttempt = 4;

            //authenticating username
            while (true)
            {
                clearScreen();

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("LOG IN PANEL");
                if (userFail)
                {
                        AnsiConsole.MarkupLine($"[red]Username not found[/]");
                }
                else
                {
                    Console.WriteLine();
                }
                userNameAuthenticated = false;
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Enter username (enter \"guest\" for guest mode , enter \"change\" to switch branches)");
                authUsername = AnsiConsole.Prompt(new TextPrompt<string>("[blue]->[/]"));

                if(string.Equals(authUsername, "guest", StringComparison.Ordinal))
                {
                    isGuest = true;
                    guestUserPresent = true;
                    break;
                }

                if (string.Equals(authUsername, "change", StringComparison.Ordinal))
                {
                    changeBranch = true;
                    initialize();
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
                    break;
                }
                userFail = true;
            }

            //authenticating password
            while (true)
            {
                clearScreen();
                if (isGuest)
                {
                    guestUserPanel();
                    break;
                }
                if(changeBranch)
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("LOG IN PANEL");
                if (passwordFail)
                {
                    if (passAttempt == 1)
                    {
                        AnsiConsole.MarkupLine($"[red]Incorrect password. Please try again. ({passAttempt} attempt remaining)[/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine($"[red]Incorrect password. Please try again. ({passAttempt} attempts remaining)[/]");
                    }

                }
                else
                {
                    Console.WriteLine();
                }

                authPassword = AnsiConsole.Prompt(new TextPrompt<string>($"[blue]Enter password for {staffs[authUserIndex].Username}:[/]")
                        .Secret());

                if (staffs[authUserIndex].authenticatePassword(authPassword))
                {
                    if (staffs[authUserIndex].IsPharmacist)
                    {
                        userPresent = true;
                        clearScreen();
                        pharmacistsPanel();
                    }
                    else if (staffs[authUserIndex].IsAdmin)
                    {
                        administratorPresent = true;
                        clearScreen();
                        administratorPanel();
                    }
                    else
                    {
                        userPresent = true;
                        clearScreen();
                        medicalStaffPanel();
                    }
                    break;
                }
                passwordFail = true;
                passAttempt--;
                if (passAttempt == 0)
                {
                    clearScreen();
                    AnsiConsole.MarkupLine($"[red]Log in failed. Press any key to return to Log In Panel[/]");
                    Console.ReadKey(true);
                    authenticate();
                    break;
                }
            }



        }


        //CLI
        internal static void pharmacistsPanel()
        {
            customMessagePresent = false;
            Program.clearScreen();
            ((Pharmacists)staffs[authUserIndex]).checkExpiration();

            var prompt = AnsiConsole.Prompt(
                new SelectionPrompt<(string Label, int Key)>()
                .Title("[green]SELECT ACTION[/]")
                .UseConverter(choice => choice.Label)
                .AddChoices(
                    ("Display all pending request details", 1),
                    ("Display all stock details", 2),
                    ("Create item", 3),
                    ("Delete item", 4),
                    ("Modify stocks", 5),
                    ("Search an item", 6),
                    ("Search a pending request", 7),
                    ("Approve a request", 8),
                    ("Display all finished request details", 9),
                    ("Search an item in other branches", 10),
                    ("Log out", 0)
                ).PageSize(11)
            );
            var (label, action) = prompt;


            switch (action)
            {

                case 1:
                    staffs[authUserIndex].displayAllPendingRequests();
                    pharmacistsPanel();
                    break;
                case 2:
                    staffs[authUserIndex].displayAllStocks();
                    pharmacistsPanel();
                    break;
                case 3:
                    ((Pharmacists)staffs[authUserIndex]).createItem();


                    pharmacistsPanel();
                    break;
                case 4:
                    ((Pharmacists)staffs[authUserIndex]).deleteStock();
                    pharmacistsPanel();
                    break;
                case 5:
                    ((Pharmacists)staffs[authUserIndex]).modifyStock();
                    pharmacistsPanel();
                    break;
                case 6:
                    staffs[authUserIndex].searchItem();
                    pharmacistsPanel();
                    break;
                case 7:
                    staffs[authUserIndex].searchPendingRequests();
                    pharmacistsPanel();
                    break;
                case 8:
                    ((Pharmacists)staffs[authUserIndex]).approveRequest();
                    pharmacistsPanel();
                    break;
                case 9:
                    staffs[authUserIndex].displayAllFinishedRequests();
                    pharmacistsPanel();
                    break;
                case 10:
                    ((Pharmacists)staffs[authUserIndex]).searchOtherBranchStock();
                    pharmacistsPanel();
                    break;
                default:
                    userPresent = false;
                    authenticate();
                    break;
            }

        }
        internal static void medicalStaffPanel()
        {
            customMessagePresent = false;
            Program.clearScreen();
            ((MedicalStaff)staffs[authUserIndex]).notifFinishedAbortedRequest();

            var prompt = AnsiConsole.Prompt(
                new SelectionPrompt<(string Label, int Key)>()
                .Title("[green]SELECT ACTION[/]")
                .UseConverter(choice => choice.Label)
                .AddChoices(
                    ("Send a request", 1),
                    ("See pending requests", 2),
                    ("Display all stock details",3),
                    ("Search a pending request", 4),
                    ("Cancel request", 5),
                    ("Display all finished request details", 6),
                    ("Log out", 0)
                ).PageSize(7)
            );
            var (label, action) = prompt;

            switch (action)
            {
                case 1:
                    ((MedicalStaff)staffs[authUserIndex]).sendRequest();
                    medicalStaffPanel();
                    break;
                case 2:
                    ((MedicalStaff)staffs[authUserIndex]).displayAllPendingRequests();
                    medicalStaffPanel();
                    break;
                case 3:
                    staffs[authUserIndex].displayAllStocks();
                    medicalStaffPanel();
                    break;
                case 4:
                    ((MedicalStaff)staffs[authUserIndex]).searchPendingRequests();
                    medicalStaffPanel();
                    break;
                case 5:
                    ((MedicalStaff)staffs[authUserIndex]).cancelRequest();
                    medicalStaffPanel();
                    break;
                case 6:
                    ((MedicalStaff)staffs[authUserIndex]).displayAllFinishedRequests();
                    medicalStaffPanel();
                    break;
                default:
                    userPresent = false;
                    authenticate();
                    break;
            }

        }
        internal static void administratorPanel()
        {
            customMessagePresent = false;
            Program.clearScreen();
            var prompt = AnsiConsole.Prompt(
                new SelectionPrompt<(string Label, int Key)>()
                .Title("[green]SELECT ACTION[/]")
                .UseConverter(choice => choice.Label)
                .AddChoices(
                    ("Create a user", 1),
                    ("Modify a user", 2),
                    ("Delete a user", 3),
                    ("Search a user", 4),
                    ("Display all user details", 5),
                    ("Display all pending request details", 6),
                    ("Search a pending request", 7),
                    ("Display all stock details", 8),
                    ("Search an item", 9),
                    ("Display all finished request details", 10),
                    ("Log out", 0)
                ).PageSize(11)
            );
            var (label, action) = prompt;

            switch (action)
            {

                case 1:
                    ((Administrator)staffs[authUserIndex]).createUser();

                    administratorPanel();
                    break;
                case 2:
                    ((Administrator)staffs[authUserIndex]).modifyUser();

                    administratorPanel();
                    break;
                case 3:
                    ((Administrator)staffs[authUserIndex]).deleteUser();
                    administratorPanel();
                    break;
                case 4:
                    ((Administrator)staffs[authUserIndex]).searchUser();

                    administratorPanel();
                    break;
                case 5:
                    ((Administrator)staffs[authUserIndex]).displayUsers();

                    administratorPanel();
                    break;
                case 6:
                    staffs[authUserIndex].displayAllPendingRequests();
                    administratorPanel();
                    break;
                case 7:
                    staffs[authUserIndex].searchPendingRequests();
                    administratorPanel();
                    break;
                case 8:
                    staffs[authUserIndex].displayAllStocks();
                    administratorPanel();
                    break;
                case 9:
                    staffs[authUserIndex].searchItem();
                    administratorPanel();
                    break;
                case 10:
                    staffs[authUserIndex].displayAllFinishedRequests();
                    administratorPanel();
                    break;
                default:
                    administratorPresent = false;
                    authenticate();
                    break;
            }


        }
        internal static void mainAdministrationPanel()
        {
            customMessagePresent = false;
            Program.clearScreen();
            var prompt = AnsiConsole.Prompt(
                new SelectionPrompt<(string Label, int Key)>()
                .Title("[green]SELECT ACTION[/]")
                .UseConverter(choice => choice.Label)
                .AddChoices(
                    ("Modify main administrator", 1),
                    ("Modify an administrator", 2),
                    ("Display all administrator details", 3),
                    ("Log out", 0)
                ).PageSize(4)
            );
            var (label, action) = prompt;
            
            switch (action)
            {

                case 1:
                    ((MainAdministrator)staffs[0]).modifyMainAdministrator();

                    mainAdministrationPanel();
                    break;
                case 2:
                    ((MainAdministrator)staffs[0]).modifyAdministrator();

                    mainAdministrationPanel();
                    break;
                case 3:
                    ((MainAdministrator)staffs[0]).displayAllAdministratorDetails();
                    mainAdministrationPanel();
                    break;
                default:
                    mainAdministratorPresent = false;
                    initialize();
                    break;
            }
        }

        internal static void guestUserPanel()
        {
            var prompt = AnsiConsole.Prompt(
                new SelectionPrompt<(string Label, int Key)>()
                .Title("[green]SELECT ACTION[/]")
                .UseConverter(choice => choice.Label)
                .AddChoices(
                    ("Display all pharmacy products", 1),
                    ("Search an item", 2),
                    ("Search an item in other branches", 3),
                    ("Log out", 0)
                )
            );
            var (label, action) = prompt;
            
            Table table = new Table();
            table.BorderColor(Color.HotPink);
            switch (action)
            {
                case 1:
                    if (Program.stocks.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("There are no stocks to display. Press any key to continue");
                    }
                    else
                    {
                        AnsiConsole.Status()
                .Start("[MediumTurquoise]Fetching Items, please wait[/]", ctx =>
                {
                    table.Title("[green]All pharmacy products[/]").AddColumns("[green]Stock ID[/]", "[green]Item[/]", "[green]Quantity[/]", "[green]Unit[/]", "[green]Requires Prescription[/]");
                        for (int i = 0; i < Program.stocks.Count; i++)
                        {
                            table.AddRow($"[yellow]{Program.stocks[i].StockId}[/]", $"[yellow]{Program.stocks[i].Item}[/]", $"[yellow]{Program.stocks[i].Quantity}[/]", $"[yellow]{Program.stocks[i].Unit}[/]", $"[yellow]{(Program.stocks[i].ReqPrescription ? "Yes" : "No")}[/]");
                        }
                });
                        AnsiConsole.Write(table);
                        AnsiConsole.MarkupLine("[blue]Press any key to continue[/]");
                        

                    }
                    Console.ReadKey();
                    clearScreen();
                    guestUserPanel();
                    break;
                case 2:
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Searching for an item\n");
                    string tempItem = "";
                    bool isExist = false;
                    int stockIndex = 0;
                    List<int> similarItemsIndex = new List<int> { };

                    if (Program.stocks.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("There are no stocks to display. Press any key to continue");
                        
                    }
                    else
                    {
                        tempItem = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter item name or stock ID:[/]"));

                        table.AddColumns("[green]Stock ID[/]", "[green]Item[/]", "[green]Quantity[/]", "[green]Unit[/]", "[green]Requires Prescription[/]");
                        AnsiConsole.Status()
                .Start("[MediumTurquoise]Searching Items, please wait[/]", ctx =>
                {
                    //by ID
                    for (int i = 0; i < Program.stocks.Count; i++)
                    {
                        if (Program.stocks[i].verifyId(tempItem))
                        {
                            isExist = true;
                            stockIndex = i;
                            break;
                        }

                    }
                    if (isExist)
                    {

                        table.Title("[green]Item with exact stock ID[/]");
                        table.AddRow($"[yellow]{Program.stocks[stockIndex].StockId}[/]", $"[yellow]{Program.stocks[stockIndex].Item}[/]", $"[yellow]{Program.stocks[stockIndex].Quantity}[/]", $"[yellow]{Program.stocks[stockIndex].Unit}[/]", $"[yellow]{(Program.stocks[stockIndex].ReqPrescription ? "Yes" : "No")}[/]");

                    }

                    if (!isExist)
                    {
                        //by similarity
                        for (int i = 0; i < Program.stocks.Count; i++)
                        {
                            if (i == stockIndex)
                            {
                                continue;
                            }
                            if (Program.stocks[i].Item.Contains(tempItem, StringComparison.OrdinalIgnoreCase))
                            {
                                similarItemsIndex.Add(i);
                            }


                        }
                    }
                    if (similarItemsIndex.Count != 0)
                    {
                        table.Title("[green]Similar items[/]");
                        foreach (int index in similarItemsIndex)
                        {
                            table.AddRow($"[yellow]{Program.stocks[index].StockId}[/]", $"[yellow]{Program.stocks[index].Item}[/]", $"[yellow]{Program.stocks[index].Quantity}[/]", $"[yellow]{Program.stocks[index].Unit}[/]", $"[yellow]{(Program.stocks[index].ReqPrescription ? "Yes" : "No")}[/]");


                        }
                    }
                });

                        //Item not found
                        if (similarItemsIndex.Count == 0 && !isExist)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Item not found. Press any key to continue");
                        }
                        else
                        {
                            AnsiConsole.Write(table);
                            AnsiConsole.MarkupLine("[blue]Press any key to continue[/]");
                        }


                    }
                    
                    Console.ReadKey();
                    clearScreen();
                    guestUserPanel();
                    break;
                case 3:
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Searching for an item in other branches\n");
                    string tempItem2;
                    List<string> similarItemsName = new List<string> { };
                    List<double> similarItemsQuantity = new List<double> { };
                    List<string> similarItemsBranch = new List<string> { };
                    List<string> similarItemsUnit = new List<string> { };
                    List<bool> similarItemsPres = new List<bool> { };

                    tempItem2 = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter name of item:[/]"));

                    AnsiConsole.Status()
                .Start("[MediumTurquoise]Searching item in other branches, please wait[/]", ctx =>
                {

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
                                bool pres = csv.GetField<bool>("ReqPrescription");
                                if (item.Contains(tempItem2, StringComparison.OrdinalIgnoreCase))
                                {
                                    similarItemsName.Add(item);
                                    similarItemsQuantity.Add(quantity);
                                    similarItemsBranch.Add(Program.branchesName[i]);
                                    similarItemsUnit.Add(unit);
                                    similarItemsPres.Add(pres);
                                }


                            }

                        }

                    }

                    table.Title("[green]Similar items in other branches[/]");
                    table.AddColumns("[green]Item[/]", "[green]Quantity[/]", "[green]Unit[/]", "[green]Requires Prescription[/]", "[green]Branch[/]");


                    for (int i = 0; i < similarItemsName.Count; i++)
                    {
                        table.AddRow($"[yellow]{similarItemsName[i]}[/]", $"[yellow]{similarItemsQuantity[i]}[/]", $"[yellow]{similarItemsUnit[i]}[/]", $"[yellow]{(similarItemsPres[i] ? "Yes" : "No")}[/]", $"[yellow]{similarItemsBranch[i]}[/]");

                    }

                });
                    if (similarItemsName.Count == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Item not found in other branches. Press any key to continue");
                    }
                    else
                    {
                        AnsiConsole.Write(table);
                        AnsiConsole.MarkupLine("[blue]Press any key to continue[/]");

                    }
                    Console.ReadKey();
                    clearScreen();
                    Program.currentBranchPath = Program.branchesPath[Program.currentBranchIndex];
                    guestUserPanel();
                    break;
                default:
                    guestUserPresent = false;
                    authenticate();
                    break;
            }
        }

        internal static void displayHeader()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("==================================================================\n||");
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("Cebu Province Hospital Pharmacies ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write("Inventory and Request System");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("||\n||");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("Version 1.0");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\t\t\t\t\t\t\t||\n==================================================================");
            Console.ForegroundColor = ConsoleColor.Green;
            if (branchPresent)
            {
                Console.WriteLine($"[{branchesName[currentBranchIndex]}]");
            }
            if(mainAdministratorPresent)
            {
                Console.WriteLine("LOGGED IN AS MAIN ADMINISTRATOR");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Hello, {staffs[0].Name}");
            }
            if (administratorPresent)
            {
                Console.WriteLine("LOGGED IN AS ADMINISTRATOR");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Welcome, {staffs[authUserIndex].Name}");
            }
            if (guestUserPresent)
            {
                Console.WriteLine("LOGGED IN AS GUEST USER");
            }
            if (userPresent)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("LOGGED IN");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Username: {staffs[authUserIndex].Username}");
                Console.WriteLine($"Account Type: {(staffs[authUserIndex].IsPharmacist ? "Pharmacist" : "Medical Staff")}");
                Console.WriteLine($"Name: {staffs[authUserIndex].Name}");
            }
            if (customMessagePresent)
            {
                Console.ForegroundColor= ConsoleColor.Green;
                Console.WriteLine($"\n{customMessage}");
            }
            Console.WriteLine();

        }
        internal static void clearScreen()
        {
            AnsiConsole.Clear();
            Console.Clear();
            displayHeader();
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
                    
                        try
                        {
                        Console.ForegroundColor = ConsoleColor.White;
                        val = double.Parse(Console.ReadLine());
                            if (val < min)
                            {
                            return -1;
                            }
                            
                        }
                        catch (Exception e)
                        {
                        return -1;
                        }

                    
                    break;
                case 1: //with max
                    
                        try
                        {
                        Console.ForegroundColor = ConsoleColor.White;
                        val = double.Parse(Console.ReadLine());
                            if (val > max)
                            {
                            return -1;
                            }
                            
                        }
                        catch (Exception e)
                        {
                        return -1;
                        }

                    
                    break;
                case 2: //with min and max
                    
                        try
                        {
                        Console.ForegroundColor = ConsoleColor.White;
                        val = double.Parse(Console.ReadLine());
                            if (val < min || val > max)
                            {
                                return -1;
                            }
                        }
                        catch (Exception e)
                        {
                        return -1;
                    }

                    
                    break;
                default:
                    
                        try
                        {
                            Console.ForegroundColor = ConsoleColor.White;
                            val = double.Parse(Console.ReadLine());
                            
                        }
                        catch (Exception e)
                        {
                            return -1;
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

                    try
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        val = int.Parse(Console.ReadLine());
                        if (val < min)
                        {
                            return -1;
                        }

                    }
                    catch (Exception e)
                    {
                        return -1;
                    }


                    break;
                case 1: //with max

                    try
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        val = int.Parse(Console.ReadLine());
                        if (val > max)
                        {
                            return -1;
                        }

                    }
                    catch (Exception e)
                    {
                        return -1;
                    }


                    break;
                case 2: //with min and max

                    try
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        val = int.Parse(Console.ReadLine());
                        if (val < min || val > max)
                        {
                            return -1;
                        }
                    }
                    catch (Exception e)
                    {
                        return -1;
                    }


                    break;
                default:

                    try
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                        val = int.Parse(Console.ReadLine());

                    }
                    catch (Exception e)
                    {
                        return -1;
                    }



                    break;

            }

            return val;
        }

    }


}