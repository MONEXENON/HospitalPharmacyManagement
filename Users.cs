using CsvHelper;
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

        internal virtual void displayAllPendingRequests()
        {
            // for medical staff, only display the request that belongs to them

            if (Program.pendingRequests.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no pending request to display");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("All pending requests details\nRequest ID | Username | Name | Stock ID | Item | Quantity | Unit | Room | Date (MM:DD:YYYY) and Time Requested");
                Console.ForegroundColor = ConsoleColor.Yellow;
                for (int i = 0; i < Program.pendingRequests.Count; i++)
                {
                    Console.WriteLine($"{Program.pendingRequests[i].ReqId} | {Program.pendingRequests[i].Username} | {Program.pendingRequests[i].Name} | {Program.pendingRequests[i].StkId} | {Program.pendingRequests[i].ItemRequest} | {Program.pendingRequests[i].Quantity} | {Program.pendingRequests[i].QuantityUnit} | {Program.pendingRequests[i].Room} | {Program.pendingRequests[i].TimeRequested}");
                }
            }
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
                Console.WriteLine("There are no pending request to display");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Enter request ID");
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("->");
                    tempReq = Console.ReadLine();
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
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Pending request details\nRequest ID | Username | Name | Stock ID | Item | Quantity | Unit | Room | Date (MM:DD:YYYY) and Time Requested");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{Program.pendingRequests[reqIndex].ReqId} | {Program.pendingRequests[reqIndex].Username} | {Program.pendingRequests[reqIndex].Name} | {Program.pendingRequests[reqIndex].StkId} | {Program.pendingRequests[reqIndex].ItemRequest} | {Program.pendingRequests[reqIndex].Quantity} | {Program.pendingRequests[reqIndex].QuantityUnit} | {Program.pendingRequests[reqIndex].Room} | {Program.pendingRequests[reqIndex].TimeRequested}");

                        break;

                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Request not found, try again");
                    }



                }
            }
        }

        internal virtual void displayAllFinishedRequests()
        {
            // for medical staff, only display the request that belongs to them
            Program.loadFinishedRequests();

            if (Program.notifFinishedRequests.Count == 0 && Program.notifAbortedRequests.Count == 0 && Program.finishedRequests.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no finished request to display");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nAll finished request\nRequest ID | Username | Name | Item | Stock ID | Quantity | Unit | Room | Date (MM:DD:YYYY) and Time Requested | Status | Pharmacists Name | Date (MM:DD:YYYY) and Time Completed");

                Console.ForegroundColor = ConsoleColor.Yellow;
                for (int i = 0; i < Program.notifFinishedRequests.Count; i++)
                {
                    Console.WriteLine($"{Program.notifFinishedRequests[i].ReqId} | {Program.notifFinishedRequests[i].Username} | " +
                            $"{Program.notifFinishedRequests[i].Name} | {Program.notifFinishedRequests[i].StkId} | {Program.notifFinishedRequests[i].ItemRequest} " +
                            $"| {Program.notifFinishedRequests[i].Quantity} | {Program.notifFinishedRequests[i].QuantityUnit} | {Program.notifFinishedRequests[i].Room} " +
                            $"| {Program.notifFinishedRequests[i].TimeRequested} | {(Program.notifFinishedRequests[i].IsAccepted ? "Approved" : "Rejected")} | {Program.notifFinishedRequests[i].PharmaName} | " +
                            $"{Program.notifFinishedRequests[i].TimeCompleted}");
                }
                for (int i = 0; i < Program.notifAbortedRequests.Count; i++)
                {
                    Console.WriteLine($"{Program.notifAbortedRequests[i].ReqId} | {Program.notifAbortedRequests[i].Username} | " +
                            $"{Program.notifAbortedRequests[i].Name} | {Program.notifAbortedRequests[i].StkId} | {Program.notifAbortedRequests[i].ItemRequest} " +
                            $"| {Program.notifAbortedRequests[i].Quantity} | {Program.notifAbortedRequests[i].QuantityUnit} | {Program.notifAbortedRequests[i].Room} " +
                            $"| {Program.notifAbortedRequests[i].TimeRequested} | {(Program.notifAbortedRequests[i].IsAccepted ? "Approved" : "Rejected")} | {Program.notifAbortedRequests[i].PharmaName} | " +
                            $"{Program.notifAbortedRequests[i].TimeCompleted}");
                }
                for (int i = 0; i < Program.finishedRequests.Count; i++)
                {
                    Console.WriteLine($"{Program.finishedRequests[i].ReqId} | {Program.finishedRequests[i].Username} | " +
                             $"{Program.finishedRequests[i].Name} | {Program.finishedRequests[i].StkId} | {Program.finishedRequests[i].ItemRequest} " +
                             $"| {Program.finishedRequests[i].Quantity} | {Program.finishedRequests[i].QuantityUnit} | {Program.finishedRequests[i].Room} " +
                             $"| {Program.finishedRequests[i].TimeRequested} | {(Program.finishedRequests[i].IsAccepted ? "Approved" : "Rejected")} | {Program.finishedRequests[i].PharmaName} | " +
                             $"{Program.finishedRequests[i].TimeCompleted}");
                }
            }

            Program.finishedRequests.Clear();
        }

        internal virtual void searchFinishedRequests()
        {
            Program.loadFinishedRequests();
            // for medical staff, only display the request that belongs to them

            string tempReq;
            bool isExist1 = false;
            bool isExist2 = false;
            bool isExist3 = false;
            int reqIndex = 0;
            if (Program.notifFinishedRequests.Count == 0 && Program.notifAbortedRequests.Count == 0 && Program.finishedRequests.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no finished request to display");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Enter request ID");
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("->");
                    tempReq = Console.ReadLine();
                    for (int i = 0; i < Program.notifFinishedRequests.Count; i++)
                    {
                        if (Program.notifFinishedRequests[i].verifyId(tempReq))
                        {
                            isExist1 = true;
                            reqIndex = i;
                            break;
                        }

                    }
                    for (int i = 0; i < Program.notifAbortedRequests.Count; i++)
                    {
                        if (Program.notifAbortedRequests[i].verifyId(tempReq))
                        {
                            isExist2 = true;
                            reqIndex = i;
                            break;
                        }

                    }
                    for (int i = 0; i < Program.finishedRequests.Count; i++)
                    {
                        if (Program.finishedRequests[i].verifyId(tempReq))
                        {
                            isExist3 = true;
                            reqIndex = i;
                            break;
                        }

                    }
                    if (isExist1)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Finished request details\nRequest ID | Username | Name | Item | Stock ID | Quantity | Unit | Room | Date (MM:DD:YYYY) and Time Requested | Status | Pharmacists Name | Date (MM:DD:YYYY) and Time Completed");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{Program.notifFinishedRequests[reqIndex].ReqId} | {Program.notifFinishedRequests[reqIndex].Username} | " +
                                                    $"{Program.notifFinishedRequests[reqIndex].Name} | {Program.notifFinishedRequests[reqIndex].StkId} | {Program.notifFinishedRequests[reqIndex].ItemRequest} " +
                                                    $"| {Program.notifFinishedRequests[reqIndex].Quantity} | {Program.notifFinishedRequests[reqIndex].QuantityUnit} | {Program.notifFinishedRequests[reqIndex].Room} " +
                                                    $"| {Program.notifFinishedRequests[reqIndex].TimeRequested} | {(Program.notifFinishedRequests[reqIndex].IsAccepted ? "Approved" : "Rejected")} | {Program.notifFinishedRequests[reqIndex].PharmaName} | " +
                                                    $"{Program.notifFinishedRequests[reqIndex].TimeCompleted}");
                        break;

                    }
                    else if (isExist2)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Finished request details\nRequest ID | Username | Name | Item | Stock ID | Quantity | Unit | Room | Date (MM:DD:YYYY) and Time Requested | Status | Pharmacists Name | Date (MM:DD:YYYY) and Time Completed");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{Program.notifAbortedRequests[reqIndex].ReqId} | {Program.notifAbortedRequests[reqIndex].Username} | " +
                                                    $"{Program.notifAbortedRequests[reqIndex].Name} | {Program.notifAbortedRequests[reqIndex].StkId} | {Program.notifAbortedRequests[reqIndex].ItemRequest} " +
                                                    $"| {Program.notifAbortedRequests[reqIndex].Quantity} | {Program.notifAbortedRequests[reqIndex].QuantityUnit} | {Program.notifAbortedRequests[reqIndex].Room} " +
                                                    $"| {Program.notifAbortedRequests[reqIndex].TimeRequested} | {(Program.notifAbortedRequests[reqIndex].IsAccepted ? "Approved" : "Rejected")} | {Program.notifAbortedRequests[reqIndex].PharmaName} | " +
                                                    $"{Program.notifAbortedRequests[reqIndex].TimeCompleted}");
                        break;

                    }
                    else if (isExist3)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Finished request details\nRequest ID | Username | Name | Item | Stock ID | Quantity | Unit | Room | Date (MM:DD:YYYY) and Time Requested | Status | Pharmacists Name | Date (MM:DD:YYYY) and Time Completed");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{Program.finishedRequests[reqIndex].ReqId} | {Program.finishedRequests[reqIndex].Username} | " +
                                                    $"{Program.finishedRequests[reqIndex].Name} | {Program.finishedRequests[reqIndex].StkId} | {Program.finishedRequests[reqIndex].ItemRequest} " +
                                                    $"| {Program.finishedRequests[reqIndex].Quantity} | {Program.finishedRequests[reqIndex].QuantityUnit} | {Program.finishedRequests[reqIndex].Room} " +
                                                    $"| {Program.finishedRequests[reqIndex].TimeRequested} | {(Program.finishedRequests[reqIndex].IsAccepted ? "Approved" : "Rejected")} | {Program.finishedRequests[reqIndex].PharmaName} | " +
                                                    $"{Program.finishedRequests[reqIndex].TimeCompleted}");
                        break;

                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Request not found, try again");
                    }



                }
            }
            Program.finishedRequests.Clear();
        }

        internal void displayAllStocks()
        {
            if (Program.stocks.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no stocks to display");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("All stock details\nStock ID | Item | Quantity | Unit ");
                Console.ForegroundColor = ConsoleColor.Yellow;
                for (int i = 0; i < Program.stocks.Count; i++)
                {
                    Console.WriteLine($"{Program.stocks[i].StockId} | {Program.stocks[i].Item} | {Program.stocks[i].Quantity} | {Program.stocks[i].Unit}");
                }
            }
        }

        internal void searchItem()
        {
            string tempItem;
            bool isExist = false;
            int stockIndex = 0;
            if (Program.stocks.Count == 0)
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
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Stock details\nStock ID | Item | Quantity | Unit ");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{Program.stocks[stockIndex].StockId} | {Program.stocks[stockIndex].Item} | {Program.stocks[stockIndex].Quantity} | {Program.stocks[stockIndex].Unit}");
                        break;

                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Item not found, try again");
                    }

                }

            }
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
                Console.WriteLine("There are no stocks available");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Enter stock ID");
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("->");
                    tempReq = Console.ReadLine();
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
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Enter item quantity");
                        tempQuantity = Program.inputDouble(0, 0, 0);

                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Enter room");
                        tempRoom = Program.inputMandatoryText();

                        Program.pendingRequests.Add(new Request($"req{Program.availableRequestNumber}", this.username, this.name, tempReq, Program.stocks[itemIndex].Item, tempQuantity, Program.stocks[itemIndex].Unit, tempRoom));
                        Program.availableRequestNumber++;
                        Program.updateAvailableNumbers();

                        Program.updateRequests();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Request made\nRequest ID | Username | Name | Stock ID |Item | Quantity | Unit | Room");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"req{(Program.availableRequestNumber - 1)} | {this.username} | {this.name} | {tempReq} | {Program.stocks[itemIndex].Item} | {tempQuantity} | {Program.stocks[itemIndex].Unit} | {tempRoom}");


                        break;

                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Item not found, try again");
                    }



                }
            }
        }

        internal void notifFinishedAbortedRequest()
        {
            //finished requests
            bool isExist1 = false;
            for (int i = 0; i < Program.notifFinishedRequests.Count; i++)
            {
                if (Program.notifFinishedRequests[i].verifyUser(this.username))
                {
                    isExist1 = true;
                    break;
                }
            }
            if (isExist1)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nRecently finished request\nRequest ID | Username | Name | Item | Stock ID | Quantity | Unit | Room | Date (MM:DD:YYYY) and Time Requested | Status | Pharmacists Name | Date (MM:DD:YYYY) and Time Completed");
                Console.ForegroundColor = ConsoleColor.Yellow;
                for (int i = 0; i < Program.notifFinishedRequests.Count; i++)
                {
                    if (Program.notifFinishedRequests[i].verifyUser(this.Username))
                    {
                        Console.WriteLine($"{Program.notifFinishedRequests[i].ReqId} | {Program.notifFinishedRequests[i].Username} | " +
                            $"{Program.notifFinishedRequests[i].Name} | {Program.notifFinishedRequests[i].StkId} | {Program.notifFinishedRequests[i].ItemRequest} " +
                            $"| {Program.notifFinishedRequests[i].Quantity} | {Program.notifFinishedRequests[i].QuantityUnit} | {Program.notifFinishedRequests[i].Room} " +
                            $"| {Program.notifFinishedRequests[i].TimeRequested} | {(Program.notifFinishedRequests[i].IsAccepted ? "Approved" : "Rejected")} | {Program.notifFinishedRequests[i].PharmaName} | " +
                            $"{Program.notifFinishedRequests[i].TimeCompleted}");
                        Program.finishedRequests.Add(Program.notifFinishedRequests[i]);

                        Console.WriteLine("\n");
                    }
                }
                Program.notifFinishedRequests.RemoveAll(obj => obj.verifyUser(this.Username));

            }

            //aborted requests
            bool isExist2 = false;
            for (int i = 0; i < Program.notifAbortedRequests.Count; i++)
            {
                if (Program.notifAbortedRequests[i].verifyUser(this.username))
                {
                    isExist2 = true;
                    break;
                }
            }
            if (isExist2)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nRecently aborted request\nRequest ID | Username | Name | Item | Stock ID | Quantity | Unit | Room | Date (MM:DD:YYYY) and Time Requested | Status | Pharmacists Name | Date (MM:DD:YYYY) and Time Completed");
                Console.ForegroundColor = ConsoleColor.Yellow;
                for (int i = 0; i < Program.notifAbortedRequests.Count; i++)
                {
                    if (Program.notifAbortedRequests[i].verifyUser(this.Username))
                    {
                        Console.WriteLine($"{Program.notifAbortedRequests[i].ReqId} | {Program.notifAbortedRequests[i].Username} | " +
                            $"{Program.notifAbortedRequests[i].Name} | {Program.notifAbortedRequests[i].StkId} | {Program.notifAbortedRequests[i].ItemRequest} " +
                            $"| {Program.notifAbortedRequests[i].Quantity} | {Program.notifAbortedRequests[i].QuantityUnit} | {Program.notifAbortedRequests[i].Room} " +
                            $"| {Program.notifAbortedRequests[i].TimeRequested} | {(Program.notifAbortedRequests[i].IsAccepted ? "Approved" : "Rejected")} | {Program.notifAbortedRequests[i].PharmaName} | " +
                            $"{Program.notifAbortedRequests[i].TimeCompleted}");
                        Program.finishedRequests.Add(Program.notifAbortedRequests[i]);

                        Console.WriteLine("\n");
                    }

                }
                Program.notifAbortedRequests.RemoveAll(obj => obj.verifyUser(this.Username));
            }

            if (isExist1 || isExist2)
            {
                Program.updateRequests();
            }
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
                Console.WriteLine("There are no pending request to display");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Enter request ID");
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("->");
                    tempReq = Console.ReadLine();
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
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Pending request details\nRequest ID | Username | Name | Stock ID | Item | Quantity | Unit | Room | Date (MM:DD:YYYY) and Time Requested");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{Program.pendingRequests[reqIndex].ReqId} | {Program.pendingRequests[reqIndex].Username} | {Program.pendingRequests[reqIndex].Name} | {Program.pendingRequests[reqIndex].StkId} | {Program.pendingRequests[reqIndex].ItemRequest} | {Program.pendingRequests[reqIndex].Quantity} | {Program.pendingRequests[reqIndex].QuantityUnit} | {Program.pendingRequests[reqIndex].Room} | {Program.pendingRequests[reqIndex].TimeRequested}");

                        break;

                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Request not found, try again");
                    }



                }
            }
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
                Console.WriteLine("There are no pending request to display");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("All pending requests details\nRequest ID | Username | Name | Item | Stock ID | Quantity | Unit | Room | Date (MM:DD:YYYY) and Time Requested");
                Console.ForegroundColor = ConsoleColor.Yellow;
                for (int i = 0; i < Program.pendingRequests.Count; i++)
                {
                    if (Program.pendingRequests[i].verifyUser(this.Username))
                    {
                        Console.WriteLine($"{Program.pendingRequests[i].ReqId} | {Program.pendingRequests[i].Username} | {Program.pendingRequests[i].Name} | {Program.pendingRequests[i].StkId} | {Program.pendingRequests[i].ItemRequest} | {Program.pendingRequests[i].Quantity} | {Program.pendingRequests[i].QuantityUnit} | {Program.pendingRequests[i].Room} | {Program.pendingRequests[i].TimeRequested}");
                    }
                }

            }


        }

        internal override void searchFinishedRequests()
        {
            Program.loadFinishedRequests();

            // for medical staff, only display the request that belongs to them

            string tempReq;
            bool isExist1 = false;
            bool isExist = false;
            int reqIndex = 0;
            for (int i = 0; i < Program.finishedRequests.Count; i++)
            {
                if (Program.finishedRequests[i].verifyUser(this.username))
                {
                    isExist1 = true;
                    break;


                }
            }
            if (!isExist1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no finished request to display");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Enter request ID");
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("->");
                    tempReq = Console.ReadLine();
                    for (int i = 0; i < Program.finishedRequests.Count; i++)
                    {
                        if (Program.finishedRequests[i].verifyId(tempReq))
                        {
                            if (Program.finishedRequests[i].verifyUser(this.username))
                            {
                                isExist = true;
                                reqIndex = i;
                                break;
                            }

                        }

                    }
                    if (isExist)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Finished request details\nRequest ID | Username | Name | Item | Stock ID | Quantity | Unit | Room | Date (MM:DD:YYYY) and Time Requested | Status | Pharmacists Name | Date (MM:DD:YYYY) and Time Completed");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{Program.finishedRequests[reqIndex].ReqId} | {Program.finishedRequests[reqIndex].Username} | " +
                                                                            $"{Program.finishedRequests[reqIndex].Name} | {Program.finishedRequests[reqIndex].StkId} | {Program.finishedRequests[reqIndex].ItemRequest} " +
                                                                            $"| {Program.finishedRequests[reqIndex].Quantity} | {Program.finishedRequests[reqIndex].QuantityUnit} | {Program.finishedRequests[reqIndex].Room} " +
                                                                            $"| {Program.finishedRequests[reqIndex].TimeRequested} | {(Program.finishedRequests[reqIndex].IsAccepted ? "Approved" : "Rejected")} | {Program.finishedRequests[reqIndex].PharmaName} | " +
                                                                            $"{Program.finishedRequests[reqIndex].TimeCompleted}");
                        break;

                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Request not found, try again");
                    }



                }
            }

            Program.finishedRequests.Clear();
        }

        internal override void displayAllFinishedRequests()
        {
            Program.loadFinishedRequests();
        
            // for medical staff, only display the request that belongs to them
            bool isExist = false;

            for (int i = 0; i < Program.finishedRequests.Count; i++)
            {
                if (Program.finishedRequests[i].verifyUser(this.username))
                {
                    isExist = true;
                    break;
                }
            }
            if (!isExist)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no finished request to display");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Finished requests\nRequest ID | Username | Name | Item | Stock ID | Quantity | Unit | Room | Date (MM:DD:YYYY) and Time Requested | Status | Pharmacists Name | Date (MM:DD:YYYY) and Time Completed");
                Console.ForegroundColor = ConsoleColor.Yellow;
                for (int i = 0; i < Program.finishedRequests.Count; i++)
                {
                    if (Program.finishedRequests[i].verifyUser(this.Username))
                    {
                        Console.WriteLine($"{Program.finishedRequests[i].ReqId} | {Program.finishedRequests[i].Username} | " +
                                                    $"{Program.finishedRequests[i].Name} | {Program.finishedRequests[i].StkId} | {Program.finishedRequests[i].ItemRequest} " +
                                                    $"| {Program.finishedRequests[i].Quantity} | {Program.finishedRequests[i].QuantityUnit} | {Program.finishedRequests[i].Room} " +
                                                    $"| {Program.finishedRequests[i].TimeRequested} | {(Program.finishedRequests[i].IsAccepted ? "Approved" : "Rejected")} | {Program.finishedRequests[i].PharmaName} | " +
                                                    $"{Program.finishedRequests[i].TimeCompleted}");
                    }
                }

            }

            Program.finishedRequests.Clear();
        }

        internal void cancelRequest()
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
                Console.WriteLine("There are no pending request to cancel");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Enter request ID");
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("->");
                    tempReq = Console.ReadLine();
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

                        Program.pendingRequests[reqIndex].completeRequest(false, "Cancelled", "Medical Staff");
                        Program.finishedRequests.Add(Program.pendingRequests[reqIndex]);
                        Program.pendingRequests.RemoveAt(reqIndex);
                        Program.updateRequests();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Request cancelled");
                        break;

                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Request not found, try again");
                    }



                }
            }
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
            int action;
            if (Program.pendingRequests.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no pending request to approve");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Enter request ID");
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.Write("->");
                    tempReq = Console.ReadLine();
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
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Select approval\n[0]Approve\n[1]Reject");
                        action = Program.inputInt(0, 1, 2);
                        switch (action)
                        {
                            case 0:
                                if (Program.pendingRequests[reqIndex].Quantity <= Program.stocks[stkIndex].Quantity)
                                {
                                    Program.stocks[stkIndex].modifyQuantity(-(Program.pendingRequests[reqIndex].Quantity));
                                    Program.pendingRequests[reqIndex].completeRequest(true, this.username, this.name);
                                    Program.notifFinishedRequests.Add(Program.pendingRequests[reqIndex]);
                                    Program.pendingRequests.RemoveAt(reqIndex);
                                    Program.updateRequests();
                                    Program.updateInventory();
                                    Console.ForegroundColor = ConsoleColor.Green;
                                    Console.WriteLine("Request accepted");

                                }
                                else
                                {

                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Cannot approve due to exceeding quantity");
                                }

                                break;
                            case 1:
                                Program.stocks[stkIndex].modifyQuantity(-(Program.pendingRequests[reqIndex].Quantity));
                                Program.pendingRequests[reqIndex].completeRequest(false, this.username, this.name);
                                Program.notifFinishedRequests.Add(Program.pendingRequests[reqIndex]);
                                Program.pendingRequests.RemoveAt(reqIndex);
                                Program.updateRequests();
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("Request rejected");
                                break;
                        }


                        break;

                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Request not found, try again");
                    }



                }
            }
        }

        internal void deleteStock()
        {
            bool isExist = false;
            string tempItem;
            int stockIndex = 0;
            if (Program.stocks.Count == 0)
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


                        Program.stocks.RemoveAt(stockIndex);
                        Program.updateInventory();
                        Program.updateRequests();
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
        }

        internal void modifyStock()
        {
            bool isExist = false;
            int stockIndex = 0;
            int action;

            string item, tempItem, tempUnit;
            double tempQuantity;
            if (Program.stocks.Count == 0)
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
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Modifying details for {Program.stocks[stockIndex].Item}");
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Select which property to modify\n[0]Quantity\n[1]Details");
                        action = Program.inputInt(0, 1, 2);

                        switch (action)
                        {
                            case 0:
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine("Enter value that will be added to the current quantity");
                                while (true)
                                {
                                    tempQuantity = Program.inputDouble();
                                    if ((Program.stocks[stockIndex].Quantity + tempQuantity) >= 0)
                                    {
                                        break;
                                    }
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Cannot modify quantity (adding this value will result to a negative quantity)");
                                }
                                Program.stocks[stockIndex].modifyQuantity(tempQuantity);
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
                                    Program.stocks[stockIndex].modifyItem(tempItem);
                                }

                                //modifying unit
                                Console.ForegroundColor = ConsoleColor.Blue;
                                Console.WriteLine($"Enter new unit (leave blank to use current unit)");
                                Console.ForegroundColor = ConsoleColor.White;
                                Console.Write("->");
                                tempUnit = Console.ReadLine();
                                if (!String.IsNullOrWhiteSpace(tempUnit))
                                {
                                    Program.stocks[stockIndex].modifyUnit(tempUnit);
                                }

                                break;
                        }

                        Program.updateInventory();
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

        }

        internal void createItem()
        {
            string item, unit , shelf;
            double quantity;
            bool tempPrescription;
            int exp, expMonth, expYear, expDay , req;
            DateOnly expiration;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Enter name of the item");
            item = Program.inputMandatoryText();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Enter quantity unit");
            unit = Program.inputMandatoryText();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Enter quantity");
            quantity = Program.inputDouble(0, 0, 0);

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Enter shelf placement");
            shelf = Program.inputMandatoryText();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Does the item require a prescription?\n[0]Yes\n[1]No");
            req = Program.inputInt(0, 1, 2);

            switch(req)
            {
                case 0:
                    tempPrescription = true;
                    break;
                default:
                    tempPrescription = false;
                    break;
            }

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Does the item contain an expiration date?\n[0]Yes\n[1]No");
            exp = Program.inputInt(0,1,2);

            switch(exp)
            {
                case 0:
                    while (true)
                    {
                        try
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine("Enter year of expiration");
                            expYear = Program.inputInt(2000, 0, 0);

                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine("Enter month of expiration (1-12)");
                            expMonth = Program.inputInt(1, 12, 2);

                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine("Enter day of expiration");
                            expDay = Program.inputInt(1, 31, 2);

                            expiration = DateOnly.Parse($"{expYear}-{expMonth}-{expDay}");
                            if(expiration >= DateOnly.FromDateTime(DateTime.Today))
                            {
                                break;
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("Invalid Date (item already expired), try again");
                            }
                        }
                        catch (Exception e) 
                        {
                            Console.ForegroundColor= ConsoleColor.Red;
                            Console.WriteLine("Invalid Date, try again");
                        }
                        
                    }
                    

                    Program.stocks.Add(new($"stk{Program.availableStockNumber}", item, quantity, unit, shelf, true, expiration , tempPrescription));
                    break;
                default:
                    Program.stocks.Add(new($"stk{Program.availableStockNumber}", item, quantity, unit , shelf , false , DateOnly.FromDateTime(DateTime.Today), tempPrescription));
                    break;
            }



            

            Program.availableStockNumber++;
            Program.updateAvailableNumbers();
            Program.updateInventory();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Item registered");
            Console.WriteLine($"Stock ID: stk{(Program.availableStockNumber - 1)}\nItem: {item}\nQuantity: {quantity}\nUnit: {unit}\nShelf: {shelf}");

        }

        internal void searchOtherBranchStock()
        {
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
                if(Program.currentBranchIndex == i)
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
        }

        internal void checkExpiration()
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            bool isExist = false;
            bool isExist2 = false;

            foreach(var stock in Program.stocks)
            {
                if (stock.Expiration <= today && stock.HasExpiration)
                {
                    isExist = true;
                }
                else if (stock.Expiration <= today.AddDays(7) && stock.HasExpiration)
                {
                    isExist2 = true;
                }

                if(isExist && isExist2)
                {
                    break;
                }
            }

            if(isExist)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Already expired items\nStock ID | Item | Shelf | Quantity | Unit | Expiration Date (MM:DD:YYYY)");
                Console.ForegroundColor = ConsoleColor.Yellow;
                foreach (var stock in Program.stocks)
                {
                    if (stock.Expiration <= today && stock.HasExpiration)
                    {
                        Console.WriteLine($"{stock.StockId} | {stock.Item} | {stock.Shelf} | {stock.Quantity} | {stock.Unit} | {stock.Expiration}");
                    }
                }
            }

            if (isExist2)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nAlmost expired items (<= 7 days)\nStock ID | Item | Shelf | Quantity | Unit | Expiration Date (MM:DD:YYYY)");
                Console.ForegroundColor = ConsoleColor.Yellow;
                foreach (var stock in Program.stocks)
                {
                    if (stock.Expiration <= today.AddDays(7) && stock.HasExpiration)
                    {
                        Console.WriteLine($"{stock.StockId} | {stock.Item} | {stock.Shelf} | {stock.Quantity} | {stock.Unit} | {stock.Expiration}");
                    }
                }
            }
            Console.WriteLine();



            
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

                        //remove user
                        Program.staffs.RemoveAt(userIndex);
                        Program.updateUserBase(true);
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
        }

        internal void displayUsers()
        {
            if (Program.staffs.Count == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no users to display");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("All user details\nUsername | Name | Password | Type");
                Console.ForegroundColor = ConsoleColor.Yellow;
                for (int i = 1; i < Program.staffs.Count; i++)
                {
                    Console.WriteLine($"{Program.staffs[i].Username} | {Program.staffs[i].Name} | {Program.staffs[i].requestPassword(Program.staffs[Program.authUserIndex].IsAdmin)} | " +
                        $"{(Program.staffs[i].IsPharmacist ? "Pharmacist" : "Medical Staff")}");
                }
            }
        }

        internal void searchUser()
        {
            bool isExist = false;
            string tempUsername;
            int userIndex = 0;
            if (Program.staffs.Count == 1)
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
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("User details\nUsername | Name | Password | Type");
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{Program.staffs[userIndex].Username} | {Program.staffs[userIndex].Name} | " +
                            $"{Program.staffs[userIndex].requestPassword(Program.staffs[Program.authUserIndex].IsAdmin)} | {(Program.staffs[userIndex].IsPharmacist ? "Pharmacists" : "Medical Staff")}");

                        break;

                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Username not found, try again");
                    }

                }

            }
        }

        internal void modifyUser()
        {
            bool isExist = false;
            string tempUsername, tempName, tempPassword;
            int userIndex = 0;
            if (Program.staffs.Count == 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("There are no users to modify");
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
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"Modifying details for {Program.staffs[userIndex].Username}");

                        //modifying Name
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine($"Enter new name (leave blank to use current name)");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("->");
                        tempName = Console.ReadLine();
                        if (!String.IsNullOrWhiteSpace(tempName))
                        {
                            Program.changeRequestsUser(Program.staffs[Program.authUserIndex].IsAdmin, Program.staffs[userIndex].Username, tempName);
                            Program.staffs[userIndex].modifyName(Program.staffs[Program.authUserIndex].IsAdmin, tempName);
                        }

                        //modifying password
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine($"Enter new password (leave blank to use current password)");
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write("->");
                        tempPassword = Console.ReadLine();
                        if (!String.IsNullOrWhiteSpace(tempPassword))
                        {
                            Program.staffs[userIndex].modifyPassword(Program.staffs[Program.authUserIndex].IsAdmin, tempPassword);
                        }
                        Program.updateUserBase(true);
                        Console.ForegroundColor = ConsoleColor.Green;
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
        }

        internal void createUser()
        {
            string first_password, second_password, tempName, tempUsername;
            int type;
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Enter name of the user");
            tempName = Program.inputMandatoryText();
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Enter password of the user");
                first_password = Program.inputMandatoryText();

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Enter password of the user again");
                second_password = Program.inputMandatoryText();

                if (string.Equals(first_password, second_password, StringComparison.Ordinal))
                {
                    tempUsername = $"usr{Program.availableUsernameNumber}";
                    Program.availableUsernameNumber++;

                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine("Select account type\n[0]Pharmacist\n[1]Medical staff");
                    type = Program.inputInt(0, 1, 2);
                    Console.ForegroundColor = ConsoleColor.Green;


                    if (type == 0)
                    {
                        Program.staffs.Add(new Pharmacists(tempUsername, tempName, first_password));
                        Program.updateAvailableNumbers();
                        Program.updateUserBase(true);
                        Console.WriteLine("Pharmacist account created");
                    }
                    else
                    {
                        Program.staffs.Add(new MedicalStaff(tempUsername, tempName, first_password));
                        Program.updateAvailableNumbers();
                        Program.updateUserBase(true);
                        Console.WriteLine("Medical staff account created");
                    }

                    Console.WriteLine($"Username: {tempUsername}\nName: {tempName}\nPassword: {first_password}");
                    break;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Passowrds does not match, please try again");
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
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Modifying details for main administrator");

            //modifying Name
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Enter new name (leave blank to use current name)");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("->");
            tempName = Console.ReadLine();
            if (!String.IsNullOrWhiteSpace(tempName))
            {
                Program.staffs[0].modifyName(true, tempName);
            }

            //modifying password
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Enter new password (leave blank to use current password)");
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write("->");
            tempPassword = Console.ReadLine();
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


            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Main administrator Modified");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

        internal void modifyAdministrator()
        {

            Console.ForegroundColor= ConsoleColor.Blue;
            Console.WriteLine("Select branch");
            for (int i = 0; i < Program.branchesPath.Count; i++)
            {
                Console.WriteLine($"[{i}]{Program.branchesName[i]}");
            }
            Program.currentBranchIndex = Program.inputInt(0, (Program.branchesPath.Count - 1), 2);
            Program.currentBranchPath = Program.branchesPath[Program.currentBranchIndex];

            
                string tempName, tempPassword;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Modifying details for administrator [{Program.branchesName[Program.currentBranchIndex]}]");

                //modifying Name
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"Enter new name (leave blank to use current name)");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("->");
                tempName = Console.ReadLine();
                if (!String.IsNullOrWhiteSpace(tempName))
                {
                    Program.staffs[Program.currentBranchIndex+1].modifyName(true, tempName);
                }

                //modifying password
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine($"Enter new password (leave blank to use current password)");
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write("->");
                tempPassword = Console.ReadLine();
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





            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Administrator Modified");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();

        }

        internal void displayAllAdministratorDetails()
        {
            Console.ForegroundColor= ConsoleColor.Green;
            Console.WriteLine("Displaying all administrators");
            Console.WriteLine("Name | Password | Branch");
            Console.ForegroundColor = ConsoleColor.Yellow;
            for (int i = 0; i<Program.branchesName.Count; i++)
            {
                Console.WriteLine($"{Program.staffs[i+1].Name} | {Program.staffs[i+1].requestPassword(true)} | {Program.branchesName[i]}");

            }
        }

    }
}