using CsvHelper;
using Spectre.Console;
using System.Collections;
using System.Globalization;

namespace HospitalPharmacyManagement
{
    internal interface accountSecurity //security interface
    {
        bool authenticateUsername(string username);
        bool authenticatePassword(string password);
    }

    internal abstract class Staff : accountSecurity //base classes
    {


        public bool authenticateUsername(string username)
        {
            return string.Equals(username, this.username, StringComparison.Ordinal);
        }

        public bool authenticatePassword(string password)
        {
            return string.Equals(password, this.password, StringComparison.Ordinal);
        }

        private protected string name, password, username;
        private protected bool isPharmacist = false;
        private protected bool isAdmin = false;

        internal bool IsPharmacist
        {
            get { return this.isPharmacist; }
        }

        internal bool IsAdmin
        {
            get { return this.isAdmin; }
        }

        internal string Name
        {
            get { return this.name; }
        }

        internal string Username
        {
            get { return this.username; }
        }
        internal void modifyName(bool isAdmin, string name)
        {
            if (isAdmin)
            {
                this.name = name;
            }

        }
        internal void modifyPassword(bool isAdmin, string password)
        {
            if (isAdmin)
            {
                this.password = password;
            }

        }

        internal string requestPassword(bool isAdmin)
        {
            if (isAdmin)
            {
                return this.password;
            }
            return "Access denied";
        }

        //revise input systems
        internal virtual void displayAllPendingRequests()
        {
            // for medical staff, only display the request that belongs to them
            Table table = new Table().BorderColor(Color.HotPink).Title("[green]All Pending Requests[/]").AddColumns("[green]Request ID[/]", "[green]Username[/]", "[green]Name[/]", "[green]Stock ID[/]","[green]Item[/]","[green]Quantity[/]","[green]Unit[/]","[green]Room[/]","[green]Date (MM:DD:YYYY) and Time Requested[/]");
            if (Program.pendingRequests.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no pending request to display. Press any key to continue");
            }
            else
            {
                AnsiConsole.Status()
   .Start("[MediumTurquoise]Fetching pending requests, please wait[/]", ctx =>
   {
       for (int i = 0; i < Program.pendingRequests.Count; i++)
       {
           table.AddRow($"[yellow]{Program.pendingRequests[i].ReqId}[/]", $"[yellow]{Program.pendingRequests[i].Username}[/]", $"[yellow]{Program.pendingRequests[i].Name}[/]", $"[yellow]{Program.pendingRequests[i].StkId}[/]", $"[yellow]{Program.pendingRequests[i].ItemRequest}[/]", $"[yellow]{Program.pendingRequests[i].Quantity}[/]", $"[yellow]{Program.pendingRequests[i].QuantityUnit}[/]", $"[yellow]{Program.pendingRequests[i].Room}[/]", $"[yellow]{Program.pendingRequests[i].TimeRequested}[/]");
       }
   });
                AnsiConsole.Write(table);
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Press any key to continue");
            }
            Console.ReadKey();
        }

        internal virtual void searchPendingRequests()
        {

            // for medical staff, only display the request that belongs to them

            string tempReq;
            bool isExist = false;
            int reqIndex = 0;
            if (Program.pendingRequests.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no pending request to display. Press any key to continue");
            }
            else
            {
                Program.customMessagePresent = true;
                Program.customMessage = "Searching a pending request";
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Searching a pending request\n");

                tempReq = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter request ID[/]:"));
                
                AnsiConsole.Status()
.Start("[MediumTurquoise]Searching pending request, please wait[/]", ctx =>
{
    for (int i = 0; i < Program.pendingRequests.Count; i++)
                {
                    if (Program.pendingRequests[i].verifyId(tempReq))
                    {
                        isExist = true;
                        reqIndex = i;
                        break;
                    }

                }

            });
                    if (isExist)
                    {
                    Program.clearScreen();
                    Table table = new Table().AddColumns("[green]Request ID[/]", "[green]Username[/]", "[green]Name[/]", "[green]Stock ID[/]",
                        $"[green]Item[/]",
"[green]Quantity[/]",
"[green]Unit[/]",
"[green]Room[/]",
"[green]Date(MM:DD:YYYY) and Time Requested[/]"
                        ).BorderColor(Color.HotPink).Title("[green]Pending Request Details[/]");

                    table.AddRow(
$"[yellow]{Program.pendingRequests[reqIndex].ReqId}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].Username}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].Name}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].StkId}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].ItemRequest}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].Quantity}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].QuantityUnit}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].Room}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].TimeRequested}[/]"
);
                    AnsiConsole.Write(table);
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Press any key to continue");
                }
                    else
                    {
                    Program.clearScreen();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Request not found. Press any key to continue");
                    }



                
            }
            Console.ReadKey();
        }

        internal virtual void displayAllFinishedRequests()
        {
            // for medical staff, only display the request that belongs to them
            
            bool isExist = false; //check if there is finished

            int accpeted = 0;
            int rejected = 0;

            

            Table table = new Table().BorderColor(Color.HotPink).Title("[green]All Finished Requests[/]").AddColumns(
"[green]Request ID[/]",
"[green]Username[/]",
"[green]Name[/]",
"[green]Stock ID[/]",
"[green]Item[/]",
"[green]Quantity[/]",
"[green]Unit[/]",
"[green]Room[/]",
"[green]Date (MM:DD:YYYY) and Time Requested[/]",
"[green]Status[/]",
"[green]Pharmacist Name[/]",
"[green]Pharmacist Username[/]",
"[green]Date (MM:DD:YYYY) and Time Completed[/]"
);

            int count = 0;
            if (Program.notifFinishedRequests.Count != 0 && Program.notifAbortedRequests.Count != 0)
            {
                isExist = true;
                
                for (int i = 0; i < Program.notifFinishedRequests.Count; i++)
                {
                    table.AddRow(
$"[yellow]{Program.notifFinishedRequests[i].ReqId}[/]",
$"[yellow]{Program.notifFinishedRequests[i].Username}[/]",
$"[yellow]{Program.notifFinishedRequests[i].Name}[/]",
$"[yellow]{Program.notifFinishedRequests[i].StkId}[/]",
$"[yellow]{Program.notifFinishedRequests[i].ItemRequest}[/]",
$"[yellow]{Program.notifFinishedRequests[i].Quantity}[/]",
$"[yellow]{Program.notifFinishedRequests[i].QuantityUnit}[/]",
$"[yellow]{Program.notifFinishedRequests[i].Room}[/]",
$"[yellow]{Program.notifFinishedRequests[i].TimeRequested}[/]",
$"[yellow]{(Program.notifFinishedRequests[i].IsAccepted ? "Approved" : "Rejected")}[/]",
$"[yellow]{Program.notifFinishedRequests[i].PharmaName}[/]",
$"[yellow]{Program.notifFinishedRequests[i].PharmaUsername}[/]",
$"[yellow]{Program.notifFinishedRequests[i].TimeCompleted}[/]"
);
                    if(Program.notifFinishedRequests[i].IsAccepted)
                    {
                        accpeted++;
                    }
                    else
                    {
                        rejected++;
                    }
                    count++;
                    if (count % 10 == 0 && count != 0)
                    {
                        AnsiConsole.Write(table); 
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Press any key to continue");
                        table.Rows.Clear();
                        Console.ReadKey();
                        Program.clearScreen();
                    }
                }
                for (int i = 0; i < Program.notifAbortedRequests.Count; i++)
                {
                    table.AddRow(
$"[yellow]{Program.notifAbortedRequests[i].ReqId}[/]",
$"[yellow]{Program.notifAbortedRequests[i].Username}[/]",
$"[yellow]{Program.notifAbortedRequests[i].Name}[/]",
$"[yellow]{Program.notifAbortedRequests[i].StkId}[/]",
$"[yellow]{Program.notifAbortedRequests[i].ItemRequest}[/]",
$"[yellow]{Program.notifAbortedRequests[i].Quantity}[/]",
$"[yellow]{Program.notifAbortedRequests[i].QuantityUnit}[/]",
$"[yellow]{Program.notifAbortedRequests[i].Room}[/]",
$"[yellow]{Program.notifAbortedRequests[i].TimeRequested}[/]",
$"[yellow]{(Program.notifFinishedRequests[i].IsAccepted ? "Approved" : "Rejected")}[/]",
$"[yellow]{Program.notifAbortedRequests[i].PharmaName}[/]",
$"[yellow]{Program.notifAbortedRequests[i].PharmaUsername}[/]",
$"[yellow]{Program.notifAbortedRequests[i].TimeCompleted}[/]"
);
                    if (Program.notifAbortedRequests[i].IsAccepted)
                    {
                        accpeted++;
                    }
                    else
                    {
                        rejected++;
                    }
                    count++;
                    if (count % 10 == 0 && count != 0)
                    {
                        AnsiConsole.Write(table);
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Press any key to continue");
                        table.Rows.Clear();
                        Console.ReadKey();
                        Program.clearScreen();
                    }
                }
            }
            using (var reader = new StreamReader(Program.finishedRequestsPath()))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                csv.Read();
                csv.ReadHeader();

                while (csv.Read())
                {
                    isExist = true;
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

                    table.AddRow(
$"[yellow]{reqId}[/]",
$"[yellow]{username}[/]",
$"[yellow]{name}[/]",
$"[yellow]{stkId}[/]",
$"[yellow]{itemRequest}[/]",
$"[yellow]{quantity}[/]",
$"[yellow]{quantityUnit}[/]",
$"[yellow]{room}[/]",
$"[yellow]{timeRequested}[/]",
$"[yellow]{(isAccepted ? "Approved" : "Rejected")}[/]",
$"[yellow]{pharmaUsername}[/]",
$"[yellow]{pharmaName}[/]",
$"[yellow]{timeCompleted}[/]"
);
                    if (isAccepted)
                    {
                        accpeted++;
                    }
                    else
                    {
                        rejected++;
                    }
                        count++;
                    if (count % 10 == 0 && count != 0)
                    {
                        AnsiConsole.Write(table);
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Press any key to continue");
                        table.Rows.Clear();
                        Console.ReadKey();
                        Program.clearScreen();
                    }

                }

            }
            if (table.Rows.Count != 0)
            {
                AnsiConsole.Write(table);
            }
            if(!isExist)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no finished request to display. Press any key to continue");
            }
            else
            {
                var chart = new BreakdownChart()
                .ShowPercentage()
                .AddItem("Accepted Requests", accpeted, Color.Green)
                .AddItem("Rejected Requests", rejected, Color.Red);
                AnsiConsole.Write(chart);
                AnsiConsole.MarkupLine($"[yellow]Total:[/] [white]{accpeted + rejected}[/] [HotPink]|[/] [yellow]Accepted:[/] [white]{accpeted}[/] [HotPink]|[/] [yellow]Rejected:[/] [white]{rejected}[/]");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Press any key to continue");
            }


            Console.ReadKey ();



;
        }

        internal void displayAllStocks()
        {
            if (Program.stocks.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no stocks to display. Press any key to continue");
            }
            else
            {
                Table table = new Table().BorderColor(Color.HotPink)
 .Title($"[green]All Items[/]").AddColumns("[green]Stock ID[/]", "[green]Item[/]", "[green]Quantity[/]", "[green]Unit[/]", "[green]Shelf[/]", "[green]Expiration (MM:DD:YYYY)[/]", "[green]Requires Prescription[/]");

                AnsiConsole.Status()
   .Start("[MediumTurquoise]Fetching stocks, please wait[/]", ctx =>
   {
       for (int i = 0; i < Program.stocks.Count; i++)
       {
           table.AddRow($"[yellow]{Program.stocks[i].StockId}[/]",
$"[yellow]{Program.stocks[i].Item}[/]",
$"[yellow]{Program.stocks[i].Quantity}[/]",
$"[yellow]{Program.stocks[i].Unit}[/]",
$"[yellow]{Program.stocks[i].Shelf}[/]",
$"[yellow]{(Program.stocks[i].HasExpiration? Program.stocks[i].Expiration : "None")}[/]",
$"[yellow]{(Program.stocks[i].ReqPrescription? "Yes" : "No")}[/]"


);
       }
    
   });
                AnsiConsole.Write(table);
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Press any key to continue");
            }
            Console.ReadKey();
        }

        internal void searchItem()
        {
            Console.ForegroundColor= ConsoleColor.Green;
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
                Table table = new Table();
                table.BorderColor(Color.HotPink);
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





        }


    }

    internal class MedicalStaff : Staff
    {
        internal MedicalStaff(string username, string name, string password)
        {
            this.username = username;
            this.name = name;
            this.password = password;
        }

        internal void sendRequest()
        {
            string tempReq, tempRoom;
            bool isExist = false;
            int itemIndex = 0;
            double tempQuantity = 0;
            if (Program.stocks.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no stocks available. Press any key to continue");
            }
            else
            {
                Program.customMessagePresent = true;
                Program.customMessage = "Sending a request";
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Sending a request\n");

                tempReq = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter stock ID:[/]"));

                
                    for (int i = 0; i < Program.stocks.Count; i++)
                    {
                        if (Program.stocks[i].verifyId(tempReq))
                        {
                            isExist = true;
                            itemIndex = i;
                            break;
                        }

                    }
                    if (isExist)
                    {
                    Program.clearScreen();


                    bool failOnce = false;
                    while (true)
                    {
                        if (failOnce)
                        {
                            AnsiConsole.MarkupLine($"[red]Invalid value, try again[/]");
                        }
                        else { Console.WriteLine(); }
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.Write("Enter item quantity:");
                        tempQuantity = Program.inputDouble(0, 0, 0);
                        Program.clearScreen();
                        if (tempQuantity == -1)
                        {
                            failOnce = true;
                        }
                        else
                        {
                            break;
                        }
                    }

                    tempRoom = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter room:[/]"));
                    Program.clearScreen();


                    AnsiConsole.Status()
.Start("[MediumTurquoise]Creating request in memory, please wait[/]", ctx =>
{
    Program.pendingRequests.Add(new Request($"req{Program.availableRequestNumber}", this.username, this.name, tempReq, Program.stocks[itemIndex].Item, tempQuantity, Program.stocks[itemIndex].Unit, tempRoom));
                        Program.availableRequestNumber++;
    
}); AnsiConsole.MarkupLine($"[MediumSpringGreen]Request Made[/]");

                    Program.updateAvailableNumbers();
                        Program.updateRequests();
                    Program.clearScreen();


                    Table table = new Table();
                    table.AddColumns("[green]Request ID[/]", "[green]Username[/]", "[green]Name[/]",
                        "[green]Stock ID[/]", "[green]Item[/]", "[green]Quantity[/]", "[green]Unit[/]", "[green]Room[/]"
                        ).BorderColor(Color.HotPink).Title("[green]Request Details[/]").AddRow(
$"[yellow]req{(Program.availableRequestNumber - 1)}[/]",
$"[yellow]{this.username}[/]",
$"[yellow]{this.name}[/]",
$"[yellow]{tempReq}[/]",
$"[yellow]{Program.stocks[itemIndex].Item}[/]",
$"[yellow]{tempQuantity}[/]",
$"[yellow]{Program.stocks[itemIndex].Unit}[/]",
$"[yellow]{tempRoom}[/]"
);


                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Request Made");
                    AnsiConsole.Write(table);
                    AnsiConsole.MarkupLine("[blue]Press any key to continue[/]");
                    Console.ReadKey();



                }
                    else
                    {
                    Program.clearScreen();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Item not found. Press any key to continue");
                    }



                
            }
            Console.ReadKey();
        }

        internal void notifFinishedAbortedRequest()
        {
            Table table = new Table().BorderColor(Color.HotPink).Title("[green]Recently Finished Requests[/]").AddColumns(
"[green]Request ID[/]",
"[green]Username[/]",
"[green]Name[/]",
"[green]Stock ID[/]",
"[green]Item[/]",
"[green]Quantity[/]",
"[green]Unit[/]",
"[green]Room[/]",
"[green]Date (MM:DD:YYYY) and Time Requested[/]",
"[green]Status[/]",
"[green]Pharmacist Name[/]",
"[green]Pharmacist Username[/]",
"[green]Date (MM:DD:YYYY) and Time Completed[/]"
);

            bool isExist1 = false;
            AnsiConsole.Status()
            .Start("[MediumTurquoise]Checking for finished requests, please wait[/]", ctx =>
            {
                for (int i = 0; i < Program.notifFinishedRequests.Count; i++)
                {
                    if (Program.notifFinishedRequests[i].verifyUser(this.Username))
                    {
                        isExist1 = true;
                        table.AddRow(
    $"[yellow]{Program.notifFinishedRequests[i].ReqId}[/]",
    $"[yellow]{Program.notifFinishedRequests[i].Username}[/]",
    $"[yellow]{Program.notifFinishedRequests[i].Name}[/]",
    $"[yellow]{Program.notifFinishedRequests[i].StkId}[/]",
    $"[yellow]{Program.notifFinishedRequests[i].ItemRequest}[/]",
    $"[yellow]{Program.notifFinishedRequests[i].Quantity}[/]",
    $"[yellow]{Program.notifFinishedRequests[i].QuantityUnit}[/]",
    $"[yellow]{Program.notifFinishedRequests[i].Room}[/]",
    $"[yellow]{Program.notifFinishedRequests[i].TimeRequested}[/]",
    $"[yellow]{(Program.notifFinishedRequests[i].IsAccepted ? "Approved" : "Rejected")}[/]",
    $"[yellow]{Program.notifFinishedRequests[i].PharmaName}[/]",
    $"[yellow]{Program.notifFinishedRequests[i].PharmaUsername}[/]",
    $"[yellow]{Program.notifFinishedRequests[i].TimeCompleted}[/]"
    );
                        Program.finishedRequests.Add(Program.notifFinishedRequests[i]);
                    }
                }
                Program.notifFinishedRequests.RemoveAll(obj => obj.verifyUser(this.Username));
            });
            if (table.Rows.Count != 0)
            {
                AnsiConsole.Write(table);
                AnsiConsole.MarkupLine("[blue]Press any key to continue[/]");
                Console.ReadKey();
                table.Rows.Clear();
                Program.clearScreen();
            }
            table.Title("[red]WARNING: Aborted Requests[/]");
            bool isExist2 = false;
            AnsiConsole.Status()
            .Start("[MediumTurquoise]Checking for aborted requests, please wait[/]", ctx =>
            {
                for (int i = 0; i < Program.notifAbortedRequests.Count; i++)
            {
                if (Program.notifAbortedRequests[i].verifyUser(this.Username))
                {
                    isExist2 = true;
                    table.AddRow(
$"[yellow]{Program.notifAbortedRequests[i].ReqId}[/]",
$"[yellow]{Program.notifAbortedRequests[i].Username}[/]",
$"[yellow]{Program.notifAbortedRequests[i].Name}[/]",
$"[yellow]{Program.notifAbortedRequests[i].StkId}[/]",
$"[yellow]{Program.notifAbortedRequests[i].ItemRequest}[/]",
$"[yellow]{Program.notifAbortedRequests[i].Quantity}[/]",
$"[yellow]{Program.notifAbortedRequests[i].QuantityUnit}[/]",
$"[yellow]{Program.notifAbortedRequests[i].Room}[/]",
$"[yellow]{Program.notifAbortedRequests[i].TimeRequested}[/]",
$"[yellow]{(Program.notifAbortedRequests[i].IsAccepted ? "Approved" : "Rejected")}[/]",
$"[yellow]{Program.notifAbortedRequests[i].PharmaName}[/]",
$"[yellow]{Program.notifAbortedRequests[i].PharmaUsername}[/]",
$"[yellow]{Program.notifAbortedRequests[i].TimeCompleted}[/]"
);
                    Program.finishedRequests.Add(Program.notifAbortedRequests[i]);

                }

            }
            Program.notifAbortedRequests.RemoveAll(obj => obj.verifyUser(this.Username));
        });
            if (table.Rows.Count != 0)
            {
                AnsiConsole.Write(table);
                AnsiConsole.MarkupLine("[blue]Press any key to continue[/]");
                Console.ReadKey();
                table.Rows.Clear();
                Program.clearScreen();
            }


            if (isExist1 || isExist2)
            {
                Program.updateRequests();
                Program.updateFinishedRequests();
            }
            Program.clearScreen();
        }

        internal override void searchPendingRequests()
        {

            // for medical staff, only display the request that belongs to them

            string tempReq;
            bool isExist1 = false;
            bool isExist = false;
            int reqIndex = 0;
            for (int i = 0; i < Program.pendingRequests.Count; i++)
            {
                if (Program.pendingRequests[i].verifyUser(this.username))
                {
                    isExist1 = true;
                    break;


                }
            }
            if (!isExist1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no pending request to display. Press any key to continue");
            }
            else
            {

                Program.customMessagePresent = true;
                Program.customMessage = "Searching a pending request";
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Searching a pending request\n");

                tempReq = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter request ID[/]:"));
                AnsiConsole.Status()
.Start("[MediumTurquoise]Searching pending request, please wait[/]", ctx =>
{
    for (int i = 0; i < Program.pendingRequests.Count; i++)
    {
        if (Program.pendingRequests[i].verifyId(tempReq))
        {
            if (Program.pendingRequests[i].verifyUser(this.username))
            {
                isExist = true;
                reqIndex = i;
                break;
            }

        }

    }
});
                    if (isExist)
                    {
                    Program.clearScreen();
                    Table table = new Table().AddColumns("[green]Request ID[/]", "[green]Username[/]", "[green]Name[/]", "[green]Stock ID[/]",
                        $"[green]Item[/]",
"[green]Quantity[/]",
"[green]Unit[/]",
"[green]Room[/]",
"[green]Date(MM:DD:YYYY) and Time Requested[/]"
                        ).BorderColor(Color.HotPink).Title("[green]Pending Request Details[/]");

                    table.AddRow(
$"[yellow]{Program.pendingRequests[reqIndex].ReqId}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].Username}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].Name}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].StkId}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].ItemRequest}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].Quantity}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].QuantityUnit}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].Room}[/]",
$"[yellow]{Program.pendingRequests[reqIndex].TimeRequested}[/]"
);
                    AnsiConsole.Write(table);
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Press any key to continue");


                }
                    else
                    {
                    Program.clearScreen();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Request not found. Press any key to continue");
                }



                
            }
            Console.ReadKey();
        }

        internal override void displayAllPendingRequests()
        {
            // for medical staff, only display the request that belongs to them
            bool isExist = false;

            for (int i = 0; i < Program.pendingRequests.Count; i++)
            {
                if (Program.pendingRequests[i].verifyUser(this.username))
                {
                    isExist = true;
                    break;
                }
            }
            if (!isExist)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no pending request to display. Press any key to continue");
            }
            else
            {
                Table table = new Table().BorderColor(Color.HotPink).Title($"[green]All Pending Requests of {this.username}[/]").AddColumns("[green]Request ID[/]", "[green]Username[/]", "[green]Name[/]", "[green]Stock ID[/]", "[green]Item[/]", "[green]Quantity[/]", "[green]Unit[/]", "[green]Room[/]", "[green]Date (MM:DD:YYYY) and Time Requested[/]");

                AnsiConsole.Status()
   .Start("[MediumTurquoise]Fetching pending requests, please wait[/]", ctx =>
   {
       for (int i = 0; i < Program.pendingRequests.Count; i++)
       {
           if (Program.pendingRequests[i].verifyUser(this.Username))
           {
               table.AddRow($"[yellow]{Program.pendingRequests[i].ReqId}[/]", $"[yellow]{Program.pendingRequests[i].Username}[/]", $"[yellow]{Program.pendingRequests[i].Name}[/]", $"[yellow]{Program.pendingRequests[i].StkId}[/]", $"[yellow]{Program.pendingRequests[i].ItemRequest}[/]", $"[yellow]{Program.pendingRequests[i].Quantity}[/]", $"[yellow]{Program.pendingRequests[i].QuantityUnit}[/]", $"[yellow]{Program.pendingRequests[i].Room}[/]", $"[yellow]{Program.pendingRequests[i].TimeRequested}[/]");

           }
       }
   });
                AnsiConsole.Write(table);
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Press any key to continue");

            }
            Console.ReadKey();

        }

        internal override void displayAllFinishedRequests()
        {
            // for medical staff, only display the request that belongs to them
            bool isExist = false;
            Table table = new Table().BorderColor(Color.HotPink).Title("[green]All Finished Requests[/]").AddColumns(
"[green]Request ID[/]",
"[green]Username[/]",
"[green]Name[/]",
"[green]Stock ID[/]",
"[green]Item[/]",
"[green]Quantity[/]",
"[green]Unit[/]",
"[green]Room[/]",
"[green]Date (MM:DD:YYYY) and Time Requested[/]",
"[green]Status[/]",
"[green]Pharmacist Name[/]",
"[green]Pharmacist Username[/]",
"[green]Date (MM:DD:YYYY) and Time Completed[/]"
);
            int count = 0;
            int accpeted = 0;
            int rejected = 0;

            using (var reader = new StreamReader(Program.finishedRequestsPath()))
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

                    if(string.Equals(username, this.username, StringComparison.Ordinal))
                    {
                        isExist = true;
                        table.AddRow(
$"[yellow]{reqId}[/]",
$"[yellow]{username}[/]",
$"[yellow]{name}[/]",
$"[yellow]{stkId}[/]",
$"[yellow]{itemRequest}[/]",
$"[yellow]{quantity}[/]",
$"[yellow]{quantityUnit}[/]",
$"[yellow]{room}[/]",
$"[yellow]{timeRequested}[/]",
$"[yellow]{(isAccepted ? "Approved" : "Rejected")}[/]",
$"[yellow]{pharmaUsername}[/]",
$"[yellow]{pharmaName}[/]",
$"[yellow]{timeCompleted}[/]"
);
                        if (isAccepted)
                        {
                            accpeted++;
                        }
                        else
                        {
                            rejected++;
                        }
                        count++;
                    }
                    if (count % 10 == 0 && count != 0)
                    {
                        AnsiConsole.Write(table);
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Press any key to continue");
                        table.Rows.Clear();
                        Console.ReadKey();
                        Program.clearScreen();
                    }

                }

            }

            if (table.Rows.Count != 0)
            {
                AnsiConsole.Write(table);
            }
            if (!isExist)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no finished request to display. Press any key to continue");
            }
            else
            {
                var chart = new BreakdownChart()
                .ShowPercentage()
                .AddItem("Accepted Requests", accpeted, Color.Green)
                .AddItem("Rejected Requests", rejected, Color.Red);
                AnsiConsole.Write(chart);
                AnsiConsole.MarkupLine($"[yellow]Total:[/] [white]{accpeted + rejected}[/] [HotPink]|[/] [yellow]Accepted:[/] [white]{accpeted}[/] [HotPink]|[/] [yellow]Rejected:[/] [white]{rejected}[/]");
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Press any key to continue");
            }

            Console.ReadKey();
        }

        internal void cancelRequest()
        {

            // for medical staff, only display the request that belongs to them

            string tempReq;
            bool isExist1 = false;
            bool isExist = false;
            int reqIndex = 0;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Cancel a Request\n");
            Program.customMessagePresent = true;
            Program.customMessage = "Cancel a Request";

            for (int i = 0; i < Program.pendingRequests.Count; i++)
            {
                if (Program.pendingRequests[i].verifyUser(this.username))
                {
                    isExist1 = true;
                    break;


                }
            }
            if (!isExist1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no pending request to cancel. Press any key to continue");
            }
            else
            {
                tempReq = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter request ID:[/]"));

                
                    Program.clearScreen();

                    for (int i = 0; i < Program.pendingRequests.Count; i++)
                    {
                        if (Program.pendingRequests[i].verifyId(tempReq))
                        {
                            if (Program.pendingRequests[i].verifyUser(this.username))
                            {
                                isExist = true;
                                reqIndex = i;
                                break;
                            }

                        }

                    }
                    if (isExist)
                    {
                    AnsiConsole.Status()
.Start("[MediumTurquoise]Removing request in memory, please wait[/]", ctx =>
{
    Program.pendingRequests[reqIndex].completeRequest(false, "Cancelled", "Medical Staff");
                        Program.finishedRequests.Add(Program.pendingRequests[reqIndex]);
                        Program.pendingRequests.RemoveAt(reqIndex);
});

                    AnsiConsole.MarkupLine($"[MediumSpringGreen]Request removed[/]");
                    Program.updateRequests();
                        Program.updateFinishedRequests();
                    Program.clearScreen();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Request cancelled. Press any key to continue");
                        

                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Request not found. Press any key to continue");
                    }



                
            }
            Console.ReadKey();
        }

    }

    internal class Pharmacists : Staff
    {
        internal Pharmacists(string username, string name, string password)
        {
            this.isPharmacist = true;
            this.username = username;
            this.name = name;
            this.password = password;
        }

        internal void approveRequest()
        {


            string tempReq;
            bool isExist = false;
            int reqIndex = 0;
            int stkIndex = 0;
            if (Program.pendingRequests.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no pending request to approve. Press any key to continue");
            }
            else
            {
                Program.customMessagePresent = true;
                Program.customMessage = "Finishing a Request";
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Finishing a Request\n");

                tempReq = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter request ID[/]:"));

                
                    for (int i = 0; i < Program.pendingRequests.Count; i++)
                    {
                        if (Program.pendingRequests[i].verifyId(tempReq))
                        {
                            isExist = true;
                            reqIndex = i;
                            break;
                        }

                    }
                    if (isExist)
                    {
                        for (int i = 0; i < Program.stocks.Count; i++)
                        {
                            if (Program.stocks[i].verifyId(Program.pendingRequests[reqIndex].StkId))
                            {
                                stkIndex = i;
                                break;
                            }

                        }

                    Program.customMessage = $"Finishing request [{Program.pendingRequests[reqIndex].ReqId}]";
                    Program.clearScreen();

                    var prompt = AnsiConsole.Prompt(
new SelectionPrompt<(string Label, int Key)>()
.Title("[blue]Select approval[/]")
.UseConverter(choice => choice.Label)
.AddChoices(
    ("Approve", 0),
    ("Reject", 1)
)
);
                    var (label, action) = prompt;
                        switch (action)
                        {
                            case 0:
                                if (Program.pendingRequests[reqIndex].Quantity <= Program.stocks[stkIndex].Quantity)
                                {
                                AnsiConsole.Status()
               .Start("[MediumTurquoise]Updating request in memory, please wait[/]", ctx =>
               {

                   Program.stocks[stkIndex].modifyQuantity(-(Program.pendingRequests[reqIndex].Quantity));
                                    Program.pendingRequests[reqIndex].completeRequest(true, this.username, this.name);
                                    Program.notifFinishedRequests.Add(Program.pendingRequests[reqIndex]);
                                    Program.pendingRequests.RemoveAt(reqIndex);
               });
                                AnsiConsole.MarkupLine("[MediumSpringGreen]Request updated[/]");


                                Program.updateRequests();
                                Program.updateFinishedRequests();
                                Program.updateInventory();
                                Program.clearScreen();
                                    Console.ForegroundColor = ConsoleColor.Green;
                                    Console.WriteLine("Request accepted. Press any key to continue");

                                }
                                else
                                {

                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Cannot approve due to exceeding quantity. Press any key to continue");
                                }

                                break;
                            case 1:
                            AnsiConsole.Status()
               .Start("[MediumTurquoise]Updating request in memory, please wait[/]", ctx =>
               {
                   Program.stocks[stkIndex].modifyQuantity(-(Program.pendingRequests[reqIndex].Quantity));
                                Program.pendingRequests[reqIndex].completeRequest(false, this.username, this.name);
                                Program.notifFinishedRequests.Add(Program.pendingRequests[reqIndex]);
                                Program.pendingRequests.RemoveAt(reqIndex);
               });
                            AnsiConsole.MarkupLine("[MediumSpringGreen]Request updated[/]");
                            Program.updateRequests();
                            Program.updateFinishedRequests();
                            Program.clearScreen();
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("Request rejected. Press any key to continue");
                                break;
                        }



                    }
                    else
                    {
                        Program.clearScreen();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Request not found, Press any key to continue");
                    }



                
            }
            Console.ReadKey();
        }

        internal void deleteStock()
        {
            bool isExist = false;
            string tempItem;
            int stockIndex = 0;
            if (Program.stocks.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no stocks to delete. Press any key to continue");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Removing an Item\n");

                tempItem = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter stock ID[/]:"));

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

                    Program.customMessagePresent = true;
                    Program.customMessage = $"Removing {Program.stocks[stockIndex].StockId}";
                    Program.clearScreen();

                    AnsiConsole.Status()
.Start("[MediumTurquoise]Removing stock requests from memory, please wait[/]", ctx =>
{
    //abort all requests
    for (int i = 0; i < Program.pendingRequests.Count; i++)
    {

        if (Program.pendingRequests[i].verifyStkId(Program.stocks[stockIndex].StockId))
        {
            Program.pendingRequests[i].completeRequest(false, "Request Aborted", "Item Removed from Inventory");
            Program.notifAbortedRequests.Add(Program.pendingRequests[i]);

        }
    }
    Program.pendingRequests.RemoveAll(obj => obj.verifyStkId(Program.stocks[stockIndex].StockId));
}); AnsiConsole.MarkupLine($"[MediumSpringGreen]Requests removed[/]");

                    Program.stocks.RemoveAt(stockIndex);
                        Program.updateInventory();
                        Program.updateRequests();
                    Program.updateFinishedRequests();
                    Program.clearScreen();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Item deleted");
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Press any key to continue");
                        


                    }
                    else
                    {
                    Program.clearScreen();
                    Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Item not found, press any key to continue");
                    }

                

            }
            Console.ReadKey();
        }

        internal void modifyStock()
        {
            bool isExist = false;
            int stockIndex = 0;
            

            string item, tempItem, tempUnit,tempShelf;
            double tempQuantity;
            if (Program.stocks.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no stocks to modify. Press any key to continue");
            }
            else
            {
                Program.customMessagePresent = true;
                Program.customMessage = "Modifying an Item";
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Modifying an Item\n");

                item = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter stock ID[/]:"));
                
                    for (int i = 0; i < Program.stocks.Count; i++)
                    {
                        if (Program.stocks[i].verifyId(item))
                        {
                            isExist = true;
                            stockIndex = i;
                            break;
                        }

                    }
                    if (isExist)
                    {
                    Program.customMessage = $"Modifying details for {Program.stocks[stockIndex].StockId}";
                    Program.clearScreen();

                    var prompt = AnsiConsole.Prompt(
    new SelectionPrompt<(string Label, int Key)>()
    .Title("[blue]Select which property to modify[/]")
    .UseConverter(choice => choice.Label)
    .AddChoices(
        ("Quantity", 0),
        ("Details", 1)
    )
);
                    var (label, action) = prompt;



                        switch (action)
                        {
                            case 0:
                            bool failOnce = false;
                                
                                while (true)
                                {
                                if(!failOnce)
                                {
                                    Console.WriteLine();
                                }
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.Write("Enter value that will be added to the current quantity:");
                                Console.ForegroundColor = ConsoleColor.White;
                                try
                                {
                                    tempQuantity = double.Parse(Console.ReadLine());
                                }
                                catch (Exception e)
                                {
                                    failOnce = true;
                                    Program.clearScreen();
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Invalid value, try again");
                                    continue;
                                }






                                if ((Program.stocks[stockIndex].Quantity + tempQuantity) >= 0)
                                    {
                                        break;
                                    }
                                Program.clearScreen();
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Cannot modify quantity (adding this value will result to a negative quantity), try again");
                                failOnce = true;
                                }
                                Program.stocks[stockIndex].modifyQuantity(tempQuantity);
                                break;
                            default:
                                //modifying Item
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.Write($"Enter new item name (leave blank to use current name):");
                                Console.ForegroundColor = ConsoleColor.White;
                                tempItem = Console.ReadLine();
                                if (!String.IsNullOrWhiteSpace(tempItem))
                                {
                                    Program.stocks[stockIndex].modifyItem(tempItem);
                                }
                            Program.clearScreen();
                                //modifying unit
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.Write($"Enter new unit (leave blank to use current unit):");
                                Console.ForegroundColor = ConsoleColor.White;
                                tempUnit = Console.ReadLine();
                                if (!String.IsNullOrWhiteSpace(tempUnit))
                                {
                                    Program.stocks[stockIndex].modifyUnit(tempUnit);
                                }
                            Program.clearScreen();
                            //modifying shelf
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.Write($"Enter new shelf (leave blank to use current unit):");
                            Console.ForegroundColor = ConsoleColor.White;
                            tempShelf = Console.ReadLine();
                            if (!String.IsNullOrWhiteSpace(tempShelf))
                            {
                                Program.stocks[stockIndex].modifyShelf(tempShelf);
                            }
                            Program.clearScreen();
                            break;
                        }

                    Table table = new Table();
                    table.AddColumns("[green]Stock ID[/]", "[green]Item[/]", "[green]Quantity[/]",
                        "[green]Unit[/]", "[green]Shelf[/]", "[green]Expiration (MM:DD:YYYY)[/]", "[green]Requires Prescription[/]"
                        ).BorderColor(Color.HotPink).Title("[green]New Item Details[/]");
                    table.AddRow($"[yellow]{Program.stocks[stockIndex].StockId}[/]",
$"[yellow]{Program.stocks[stockIndex].Item}[/]",
$"[yellow]{Program.stocks[stockIndex].Quantity}[/]",
$"[yellow]{Program.stocks[stockIndex].Unit}[/]",
$"[yellow]{Program.stocks[stockIndex].Shelf}[/]",
$"[yellow]{(Program.stocks[stockIndex].HasExpiration ? Program.stocks[stockIndex].Expiration : "None")}[/]",
$"[yellow]{(Program.stocks[stockIndex].ReqPrescription ? "Yes" : "No")}[/]");
                    Program.updateInventory();
                        Console.ForegroundColor = ConsoleColor.Green;

                    Program.clearScreen();
                        Console.WriteLine("Item modified");
                    AnsiConsole.Write(table);
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Press any key to continue");
                        


                    }
                    else
                    {
                    Program.clearScreen();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Item not found, press any key to continue");
                    }

                

            }
            Console.ReadKey();

        }

        internal void createItem()
        {
            string item, unit , shelf;
            double quantity;
            bool tempPrescription , exp;
            int expMonth = 0;
                int expYear = 0; 
                int expDay = 0;
            DateOnly expiration = DateOnly.Parse("2000-01-01");


            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Creating an Item\n");
            Program.customMessagePresent = true;
            Program.customMessage = "Creating an Item";

            item = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter name of the item:[/]"));
            Program.clearScreen();

            unit = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter quantity unit:[/]"));
            Program.clearScreen();

            bool failOnce = false;
            while(true)
            {
                if (failOnce)
                {
                    AnsiConsole.MarkupLine($"[red]Invalid value, try again[/]");
                }
                else { Console.WriteLine(); }
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.Write("Enter quantity:");
                quantity = Program.inputDouble(0, 0, 0);
                Program.clearScreen();
                if (quantity == -1)
                {
                    failOnce = true;
                }
                else
                {
                    break;
                }
            }

            shelf = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter shelf placement:[/]"));
            Program.clearScreen();


            var prompt = AnsiConsole.Prompt(
    new SelectionPrompt<(string Label, bool Key)>()
    .Title("[blue]Does the item require a prescription?[/]")
    .UseConverter(choice => choice.Label)
    .AddChoices(
        ("Yes", true),
        ("No",false)
    )
);
            var (label, action) = prompt;

            tempPrescription = action;
            


            var prompt2 = AnsiConsole.Prompt(
    new SelectionPrompt<(string Label, bool Key)>()
    .Title("[blue]Does the item contain an expiration date?[/]")
    .UseConverter(choice => choice.Label)
    .AddChoices(
        ("Yes", true),
        ("No", false)
    )
);
            var (label2, action2) = prompt2;
            exp = action2;

            if (exp)
            {
                while (true)
                {
                    try
                    {
                        failOnce = false;
                        while (true)
                        {
                            if (failOnce)
                            {
                                AnsiConsole.MarkupLine($"[red]Invalid value, try again[/]");
                            }
                            else { Console.WriteLine(); }
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.Write("Enter year of expiration:");
                            expYear = Program.inputInt(2000, 0, 0);
                            Program.clearScreen();
                            if (expYear == -1)
                            {
                                failOnce = true;
                            }
                            else
                            {
                                break;
                            }
                        }

                        failOnce = false;
                        while (true)
                        {
                            if (failOnce)
                            {
                                AnsiConsole.MarkupLine($"[red]Invalid value, try again[/]");
                            }
                            else { Console.WriteLine(); }
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.Write("Enter month of expiration (1-12):");
                            expMonth = Program.inputInt(1, 12, 2);
                            Program.clearScreen();
                            if (expMonth == -1)
                            {
                                failOnce = true;
                            }
                            else
                            {
                                break;
                            }
                        }

                        failOnce = false;
                        while (true)
                        {
                            if (failOnce)
                            {
                                AnsiConsole.MarkupLine($"[red]Invalid value, try again[/]");
                            }
                            else { Console.WriteLine(); }
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.Write("Enter day of expiration (1-31):");
                            expDay = Program.inputInt(1, 31, 2);
                            
                            Program.clearScreen();
                            if (expDay == -1)
                            {
                                failOnce = true;
                            }
                            else
                            {
                                break;
                            }
                        }

                        expiration = DateOnly.Parse($"{expYear}-{expMonth}-{expDay}");
                        if (expiration >= DateOnly.FromDateTime(DateTime.Today))
                        {
                         break;
                         }
                        else
                        {

                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Invalid Date (item already expired), press any key to try again");
                            
                        }
                            
                         
                    }
                    catch (Exception e)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid Date (date does not exist), press any key to try again");
                    }
                    Console.ReadKey();
                    Program.clearScreen();
                }
            }
            Program.clearScreen();
            Table table = new Table();
            table.AddColumns("[green]Stock ID[/]", "[green]Item[/]", "[green]Quantity[/]",
                "[green]Unit[/]", "[green]Shelf[/]", "[green]Expiration (MM:DD:YYYY)[/]", "[green]Requires Prescription[/]"
                ).BorderColor(Color.HotPink).Title("[green]Item Details[/]");
            AnsiConsole.Status()
.Start("[MediumTurquoise]Creating item in memory, please wait[/]", ctx =>
{
    Program.stocks.Add(new($"stk{Program.availableStockNumber}", item, quantity, unit, shelf, exp, (exp? expiration : DateOnly.FromDateTime(DateTime.Today)), tempPrescription));
    table.AddRow($"[yellow]stk{Program.availableStockNumber}[/]",
$"[yellow]{item}[/]",
$"[yellow]{quantity}[/]",
$"[yellow]{unit}[/]",
$"[yellow]{shelf}[/]",
$"[yellow]{(exp? expiration : "None")}[/]",
$"[yellow]{(tempPrescription? "Yes": "No")}[/]");

    Program.availableStockNumber++;
});

            AnsiConsole.MarkupLine($"[MediumSpringGreen]Item created[/]");
            Program.updateAvailableNumbers();
            Program.updateInventory();

            Program.clearScreen();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Item registered");
            AnsiConsole.Write(table);
            AnsiConsole.MarkupLine("[blue]Press any key to continue[/]");
            Console.ReadKey();
        }

        internal void searchOtherBranchStock()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Searching for an item in other branches\n");
            string tempItem2;
            List<string> similarItemsName = new List<string> { };
            List<double> similarItemsQuantity = new List<double> { };
            List<string> similarItemsBranch = new List<string> { };
            List<string> similarItemsUnit = new List<string> { };
            List<bool> similarItemsPres = new List<bool> { };

            tempItem2 = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter name of item:[/]"));

            Table table = new Table();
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
            Program.clearScreen();
            Program.currentBranchPath = Program.branchesPath[Program.currentBranchIndex];
        }

        internal void checkExpiration()
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            Table table = new Table();

            table.AddColumns("[green]Stock ID[/]", "[green]Item[/]", "[green]Quantity[/]",
                "[green]Unit[/]", "[green]Shelf[/]", "[green]Expiration (MM:DD:YYYY)[/]"
                ).BorderColor(Color.HotPink).Title("[red]WARNING: Almost Expired Items (within 7 days)[/]");


            AnsiConsole.Status()
            .Start("[MediumTurquoise]Checking for almost expired items, please wait[/]", ctx =>
{
    foreach (var stock in Program.stocks)
            {
                if (stock.Expiration <= today.AddDays(7) && stock.HasExpiration && stock.Expiration > today)
                {
                    table.AddRow(
$"[yellow]{stock.StockId}[/]",
$"[yellow]{stock.Item}[/]",
$"[yellow]{stock.Quantity}[/]",
$"[yellow]{stock.Unit}[/]",
$"[yellow]{stock.Shelf}[/]",
$"[yellow]{stock.Expiration}[/]");
                }

            }
        });


            if (table.Rows.Count != 0)
            {
                AnsiConsole.Write(table);
                AnsiConsole.MarkupLine("[blue]Press any key to continue[/]");
                Console.ReadKey();
                table.Rows.Clear();
                Program.clearScreen();
            }

            table.Title("[red]WARNING: Already Expired Items[/]");

            AnsiConsole.Status()
            .Start("[MediumTurquoise]Checking for expired items, please wait[/]", ctx =>
{
    foreach (var stock in Program.stocks)
    {


        if (stock.Expiration <= today && stock.HasExpiration)
        {
            table.AddRow(
$"[yellow]{stock.StockId}[/]",
$"[yellow]{stock.Item}[/]",
$"[yellow]{stock.Quantity}[/]",
$"[yellow]{stock.Unit}[/]",
$"[yellow]{stock.Shelf}[/]",
$"[yellow]{stock.Expiration}[/]");
        }

    }
});
            if (table.Rows.Count != 0)
            {
                AnsiConsole.Write(table);
                AnsiConsole.MarkupLine("[blue]Press any key to continue[/]");
                Console.ReadKey();
                table.Rows.Clear();
                Program.clearScreen();
            }


        }
    }
    
    internal class Administrator : Staff
    {
        internal Administrator(string username, string name, string password)
        {
            this.isAdmin = true;
            this.username = username;
            this.name = name;
            this.password = password;
        }

        internal void deleteUser()
        {
            bool isExist = false;
            string tempUsername;
            int userIndex = 0;
            if (Program.staffs.Count == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no users to delete. Press any key to continue");
            }
            else
            {
                
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Removing a user\n");

                tempUsername = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter username[/]:"));
                
                    for (int i = 1; i < Program.staffs.Count; i++)
                    {
                        if (Program.staffs[i].authenticateUsername(tempUsername))
                        {
                            isExist = true;
                            userIndex = i;
                            break;
                        }

                    }
                    if (isExist)
                    {
                    Program.customMessagePresent = true;
                    Program.customMessage = $"Removing {Program.staffs[userIndex].Username}";
                    Program.clearScreen();

                    AnsiConsole.Status()
.Start("[MediumTurquoise]Removing user's requests from memory, please wait[/]", ctx =>
{
    //remove pending requests


    Program.pendingRequests.RemoveAll(obj => obj.verifyUser(Program.staffs[userIndex].Username));

    //transfer completed notif
    for (int i = 0; i < Program.notifFinishedRequests.Count; i++)
    {
        if (Program.notifFinishedRequests[i].verifyUser(Program.staffs[userIndex].Username))
        {
            Program.finishedRequests.Add(Program.notifFinishedRequests[i]);

        }
    }
    Program.notifFinishedRequests.RemoveAll(obj => obj.verifyUser(Program.staffs[userIndex].Username));

    //transfer aborted notif
    for (int i = 0; i < Program.notifAbortedRequests.Count; i++)
    {
        if (Program.notifAbortedRequests[i].verifyUser(Program.staffs[userIndex].Username))
        {
            Program.finishedRequests.Add(Program.notifAbortedRequests[i]);

        }
    }

    Program.notifAbortedRequests.RemoveAll(obj => obj.verifyUser(Program.staffs[userIndex].Username));
}); AnsiConsole.MarkupLine($"[MediumSpringGreen]Requests removed[/]");
                    AnsiConsole.Status()
.Start("[MediumTurquoise]Removing user from memory, please wait[/]", ctx =>
{
    //remove user
    Program.staffs.RemoveAt(userIndex);
}); AnsiConsole.MarkupLine($"[MediumSpringGreen]User removed[/]");

                    Program.updateUserBase(true);
                    Program.clearScreen();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("User deleted");
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Press any key to continue");
                        


                    }
                    else
                    {
                    Program.clearScreen();
                    Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Username not found, press any key to continue");
                    }

                

            }
            Console.ReadKey();
        }

        internal void displayUsers()
        {
            if (Program.staffs.Count == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no users to display. Press any key to continue");
            }
            else
            {
                Table table = new Table().AddColumns("[green]Username[/]", "[green]Name[/]", "[green]Password[/]", "[green]Account Type[/]").BorderColor(Color.HotPink).Title("[green]All User Details[/]");
                AnsiConsole.Status()
.Start("[MediumTurquoise]Fetching users, please wait[/]", ctx =>
{
    for (int i = 1; i < Program.staffs.Count; i++)
                {
                    table.AddRow($"[yellow]{Program.staffs[i].Username}[/]", $"[yellow]{Program.staffs[i].Name}[/]", $"[yellow]{Program.staffs[i].requestPassword(true)}[/]", $"[yellow]{(Program.staffs[i].IsPharmacist ? "Pharmacist" : "Medical Staff")}[/]");

                }
            });
                AnsiConsole.Write(table);
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Press any key to continue");
            }
            Console.ReadKey();
        }

        internal void searchUser()
        {
            bool isExist = false;
            string tempUsername;
            int userIndex = 0;
            Table table = new Table().AddColumns("[green]Username[/]", "[green]Name[/]", "[green]Password[/]", "[green]Account Type[/]").BorderColor(Color.HotPink).Title("[green]Account Details[/]");
            if (Program.staffs.Count == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no users to display. Press any key to continue");
            }
            else
            {
                Program.customMessagePresent = true;
                Program.customMessage = "Searching a user";
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Searching a user\n");

                tempUsername = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter username[/]:"));
                AnsiConsole.Status()
.Start("[MediumTurquoise]Searching account, please wait[/]", ctx =>
{
    for (int i = 1; i < Program.staffs.Count; i++)
    {
        if (Program.staffs[i].authenticateUsername(tempUsername))
        {
            isExist = true;
            userIndex = i;
            break;
        }

    }
});
                    if (isExist)
                    {
                    Program.clearScreen();
                    table.AddRow($"[yellow]{Program.staffs[userIndex].Username}[/]", $"[yellow]{Program.staffs[userIndex].Name}[/]", $"[yellow]{Program.staffs[userIndex].requestPassword(true)}[/]", $"[yellow]{(Program.staffs[userIndex].IsPharmacist ? "Pharmacist" : "Medical Staff")}[/]");
                    AnsiConsole.Write(table);
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Press any key to continue");


                }
                    else
                    {
                    Program.clearScreen();
                    Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Username not found, press any key to continue");
                    }

                

            }
            Console.ReadKey();
        }

        internal void modifyUser()
        {
            bool isExist = false;
            string tempUsername, tempName, tempPassword;
            int userIndex = 0;
            if (Program.staffs.Count == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no users to modify. Press any key to continue");
            }
            else
            {
                Program.customMessagePresent = true;
                Program.customMessage = "Modifying a user";
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Modifying a user\n");

                tempUsername = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter username:[/]"));
                

                for (int i = 1; i < Program.staffs.Count; i++)
                {
                    if (Program.staffs[i].authenticateUsername(tempUsername))
                    {
                        isExist = true;
                        userIndex = i;
                        break;
                    }

                }
                if (isExist)
                {
                    Program.customMessage = $"Modifying details for {Program.staffs[userIndex].Username}";
                    Program.clearScreen();
                    

                    //modifying Name

                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write("Enter new name (leave blank to use current name):");
                    Console.ForegroundColor = ConsoleColor.White;
                    tempName = Console.ReadLine();
                    Program.clearScreen();

                    //modifying password
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write($"Enter new password (leave blank to use current password):");
                    Console.ForegroundColor = ConsoleColor.White;
                    tempPassword = Console.ReadLine();
                    Program.clearScreen();

                    AnsiConsole.Status()
.Start("[MediumTurquoise]Modifying account in memory, please wait[/]", ctx =>
{
    if (!String.IsNullOrWhiteSpace(tempPassword))
    {
        Program.staffs[userIndex].modifyPassword(Program.staffs[Program.authUserIndex].IsAdmin, tempPassword);
    }
    if (!String.IsNullOrWhiteSpace(tempName))
    {
        Program.staffs[userIndex].modifyName(Program.staffs[Program.authUserIndex].IsAdmin, tempName);
    }
}); AnsiConsole.MarkupLine($"[MediumSpringGreen]Account modified in memory[/]");
                    Table table = new Table().AddColumns("[green]Username[/]", "[green]Name[/]", "[green]Password[/]" , "[green]Account Type[/]").BorderColor(Color.HotPink).Title("[green]New Account Details[/]");
                    Program.updateUserBase(true);
                    table.AddRow($"[yellow]{Program.staffs[userIndex].Username}[/]", $"[yellow]{Program.staffs[userIndex].Name}[/]", $"[yellow]{Program.staffs[userIndex].requestPassword(true)}[/]", $"[yellow]{(Program.staffs[userIndex].IsPharmacist ? "Pharmacist" : "Medical Staff")}[/]");
                    Program.clearScreen() ;
                    AnsiConsole.MarkupLine($"[MediumSpringGreen]User modified[/]");
                    AnsiConsole.Write(table);
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Press any key to continue");
                }
                else
                {
                    Program.clearScreen();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Username not found, press any key to continue");
                }
                

            }
            Console.ReadKey();
        }

        internal void createUser()
        {
            string first_password, second_password, tempName;
            string tempUsername = "";

            Console.ForegroundColor= ConsoleColor.Green;
            Console.WriteLine("Creating a user\n");
            Program.customMessagePresent = true;
            Program.customMessage = "Creating a user";
            tempName = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter name of the user:[/]"));
            Program.clearScreen();

            while (true)
            {
                first_password = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter password of the user:[/]"));
                Program.clearScreen();
                second_password = AnsiConsole.Prompt(new TextPrompt<string>("[blue]Enter password of the user again:[/]"));
                Program.clearScreen();
                if (string.Equals(first_password, second_password, StringComparison.Ordinal))
                {
                    

                    var prompt = AnsiConsole.Prompt(
                new SelectionPrompt<(string Label, int Key)>()
                .Title("[blue]SELECT ACCOUNT TYPE[/]")
                .UseConverter(choice => choice.Label)
                .AddChoices(
                    ("Pharmacist", 0),
                    ("Medical staff", 1)
                )
            );
                    var (label, type) = prompt;


                    AnsiConsole.Status()
                .Start("[MediumTurquoise]Creating account in memory, please wait[/]", ctx =>
                {
                    tempUsername = $"usr{Program.availableUsernameNumber}";
                    Program.availableUsernameNumber++;
                    if (type == 0)
                    {
                        Program.staffs.Add(new Pharmacists(tempUsername, tempName, first_password));
                    }
                    else
                    {
                        Program.staffs.Add(new MedicalStaff(tempUsername, tempName, first_password));
                    }
                }); AnsiConsole.MarkupLine($"[MediumSpringGreen]Account modified in memory[/]");
                    Table table = new Table();
                    table.AddColumns("[green]Username[/]", "[green]Name[/]", "[green]Password[/]").BorderColor(Color.HotPink).Title("[green]Account Details[/]");

                    Program.updateAvailableNumbers();
                    Program.updateUserBase(true);
                    Program.clearScreen();
                    AnsiConsole.MarkupLine($"[MediumSpringGreen]{(Convert.ToBoolean(type) ? "Medical staff account created" : "Pharmacist account created")}[/]");
                   
                    table.AddRow($"[yellow]{tempUsername}[/]",$"[yellow]{tempName}[/]",$"[yellow]{first_password}[/]");
                    AnsiConsole.Write(table);
                    AnsiConsole.MarkupLine("[blue]Press any key to continue[/]");
                    Console.ReadKey();
                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Passwords does not match, please try again. Press any key to continue");
                    Console.ReadKey();
                    Program.clearScreen();
                }

            }
        }

    }

    internal class MainAdministrator : Administrator
    {
        internal MainAdministrator(string username, string name, string password) : base(username , name, password){}


        internal void modifyMainAdministrator()
        {
            string tempName, tempPassword;

            Program.customMessagePresent = true;
            Program.customMessage = "Modifying details for main administrator";
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Modifying details for main administrator\n");
            //modifying Name
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Enter new name (leave blank to use current name)");
            Console.Write("->");
            Console.ForegroundColor = ConsoleColor.White;
            tempName = Console.ReadLine();
            Program.clearScreen();
            

            //modifying password
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Enter new password (leave blank to use current password)");
            Console.Write("->");
            Console.ForegroundColor = ConsoleColor.White;
            tempPassword = Console.ReadLine();
            Program.clearScreen();

            AnsiConsole.Status()
                .Start("[MediumTurquoise]Updating Administrator, please wait[/]", ctx =>
                {
                    if (!String.IsNullOrWhiteSpace(tempName))
                    {
                        Program.staffs[0].modifyName(true, tempName);
                    }
                    if (!String.IsNullOrWhiteSpace(tempPassword))
                    {
                        Program.staffs[0].modifyPassword(true, tempPassword);
                    }
                    using (var writer = new StreamWriter(Program.mainAdministratorPath()))
                    using (var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture))
                    {
                        csvWriter.WriteField("UserName");
                        csvWriter.WriteField("Name");
                        csvWriter.WriteField("Password");
                        csvWriter.NextRecord();

                        csvWriter.WriteField(Program.staffs[0].Username);
                        csvWriter.WriteField(Program.staffs[0].Name);
                        csvWriter.WriteField(Program.staffs[0].requestPassword(true));
                        csvWriter.NextRecord();
                    }
                });
            AnsiConsole.MarkupLine("[MediumSpringGreen]Main Administrator Modified[/]");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

        internal void modifyAdministrator()
        {
            
            var branchItems = new List<(string Label, int Index)>();
            for (int i = 0; i < Program.branchesPath.Count; i++)
            {
                branchItems.Add((Program.branchesName[i], i));
            }
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Modifying details of an administrator\n");
            var prompt = AnsiConsole.Prompt(
                new SelectionPrompt<(string Label, int Key)>()
                .Title("[green]SELECT BRANCH[/]")
                .UseConverter(choice => choice.Label)
                .AddChoices(branchItems)
            );
            var (label, index) = prompt;

            
            Program.currentBranchIndex = index;
            Program.currentBranchPath = Program.branchesPath[Program.currentBranchIndex];

            
                string tempName, tempPassword; 
                Program.customMessagePresent = true;
                Program.customMessage = $"Modifying details for administrator [{Program.branchesName[Program.currentBranchIndex]}]";
                Program.clearScreen();
                
                //modifying Name
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"Enter new name (leave blank to use current name)");
                Console.Write("->");
            Console.ForegroundColor = ConsoleColor.White;
            tempName = Console.ReadLine();
                Program.clearScreen();

                //modifying password
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"Enter new password (leave blank to use current password)");
                Console.Write("->");
            Console.ForegroundColor = ConsoleColor.White;
            tempPassword = Console.ReadLine();
                Program.clearScreen();

            

            AnsiConsole.Status()
                .Start("[MediumTurquoise]Updating Administrator, please wait[/]", ctx =>
                {
                    if (!String.IsNullOrWhiteSpace(tempName))
                    {
                        Program.staffs[Program.currentBranchIndex + 1].modifyName(true, tempName);
                    }
                    if (!String.IsNullOrWhiteSpace(tempPassword))
                    {
                        Program.staffs[Program.currentBranchIndex + 1].modifyPassword(true, tempPassword);
                    }
                    using (var writer = new StreamWriter(Program.administratorPath()))
            using (var csvWriter = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csvWriter.WriteField("UserName");
                csvWriter.WriteField("Name");
                csvWriter.WriteField("Password");
                csvWriter.NextRecord();

                csvWriter.WriteField(Program.staffs[Program.currentBranchIndex + 1].Username);
                csvWriter.WriteField(Program.staffs[Program.currentBranchIndex + 1].Name);
                csvWriter.WriteField(Program.staffs[Program.currentBranchIndex + 1].requestPassword(true));
                csvWriter.NextRecord();
            }
                });
            AnsiConsole.MarkupLine("[MediumSpringGreen]Administrator Modified[/]");

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
            

        }

        internal void displayAllAdministratorDetails()
        {
            Table table = new Table();
            table.AddColumns("[green]Name[/]", "[green]Password[/]" , "[green]Branch[/]").BorderColor(Color.HotPink).Title("[green]All administrator details[/]");
            AnsiConsole.Status()
                .Start("[MediumTurquoise]Fetching administrator details, please wait[/]", ctx =>
                {
                    for (int i = 0; i<Program.branchesName.Count; i++)
            {
                table.AddRow($"[yellow]{Program.staffs[i+1].Name}[/]",$"[yellow]{Program.staffs[i+1].requestPassword(true)}[/]",$"[yellow]{Program.branchesName[i]}[/]");

            }
                });
            AnsiConsole.Write(table);
            AnsiConsole.MarkupLine("[blue]Press any key to continue[/]");
            Console.ReadKey();
        }

    }
}