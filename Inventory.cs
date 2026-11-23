namespace HospitalPharmacyManagement
{
    internal class Request //class for requests
    {
        private bool isAccepted = false; //check if rejected or accepted by pharmacists
        private bool isPending = true; //check if request still pending


        //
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
        stkId - stock ID
         */
        private string stkId, itemRequest, room, username, name, quantityUnit, pharmaUsername, pharmaName, reqId;
        private double quantity;

        private DateTime timeRequested;
        private DateTime timeCompleted;

        //for creating a request
        internal Request(string reqId, string username, string name, string stkId, string itemRequest, double quantity, string quantityUnit, string room)
        {
            this.reqId = reqId;
            this.itemRequest = itemRequest;
            this.room = room;
            this.username = username;
            this.quantityUnit = quantityUnit;
            this.quantity = quantity;
            this.name = name;
            this.timeRequested = DateTime.Now;
            this.stkId = stkId;

        }

        //for loading
        internal Request(string reqId, string username, string name, string stkId, string itemRequest, double quantity, string quantityUnit, string room, DateTime timeRequested)
        {
            this.reqId = reqId;
            this.itemRequest = itemRequest;
            this.room = room;
            this.username = username;
            this.quantityUnit = quantityUnit;
            this.quantity = quantity;
            this.name = name;
            this.timeRequested = timeRequested;
            this.stkId = stkId;

        }

        //for loading completed request
        internal Request(string reqId, string username, string name, string stkId, string itemRequest, double quantity, string quantityUnit, string room, DateTime timeRequested, bool isAccepted, string pharmaUsername, string pharmaName, DateTime timeCompleted)
        {
            this.reqId = reqId;
            this.itemRequest = itemRequest;
            this.room = room;
            this.username = username;
            this.quantityUnit = quantityUnit;
            this.quantity = quantity;
            this.name = name;
            this.timeRequested = timeRequested;
            this.stkId = stkId;
            this.isAccepted = isAccepted;
            this.pharmaUsername = pharmaUsername;
            this.pharmaName = pharmaName;
            this.timeCompleted = timeCompleted;

        }

        internal string StkId
        {
            get { return this.stkId; }
        }

        internal bool verifyId(string reqId)
        {
            return string.Equals(reqId, this.reqId, StringComparison.Ordinal);
        }

        internal bool verifyStkId(string stkId)
        {
            return string.Equals(stkId, this.stkId, StringComparison.Ordinal);
        }

        internal void completeRequest(bool isAccepted, string pharmaUsername, string pharmaName)
        {
            this.isAccepted = isAccepted;
            this.timeCompleted = DateTime.Now;
            this.pharmaUsername = pharmaUsername;
            this.pharmaName = pharmaName;
        }

        internal string PharmaUsername
        {
            get { return this.pharmaUsername; }
        }

        internal string PharmaName
        {
            get { return this.pharmaName; }
        }

        internal string ReqId
        {
            get { return this.reqId; }
        }

        internal string TimeCompleted
        {
            get { return this.timeCompleted.ToString(); }
        }

        internal string TimeRequested
        {
            get { return this.timeRequested.ToString(); }
        }

        internal string Name
        {
            get { return this.name; }
            set { this.name = value; }
        }

        internal string ItemRequest
        {
            get { return this.itemRequest; }
            set { this.itemRequest = value; }
        }
        internal string Room
        {
            get { return this.room; }
            set { this.room = value; }
        }
        internal string Username
        {
            get { return this.username; }
            set { this.username = value; }
        }
        internal string QuantityUnit
        {
            get { return this.quantityUnit; }
            set { this.quantityUnit = value; }
        }
        internal double Quantity
        {
            get { return this.quantity; }
            set { this.quantity = value; }
        }
        internal bool IsAccepted
        {
            get { return this.isAccepted; }
            set { this.isAccepted = value; }
        }
        internal bool IsPending
        {
            get { return this.isPending; }
            set { this.isPending = value; }
        }

        internal bool verifyUser(string username)
        {
            return string.Equals(username, this.username, StringComparison.Ordinal);
        }

    }

    internal class Stock
    {

        //shelf - where it is located
        private string unit, item, stockId , shelf;

        private DateOnly expiration;
        private double quantity;
        bool hasExpiration , reqPrescription;
        //reqPrescription - requires precription (for guest)


        internal Stock(string stockId, string item, double quantity, string unit, string shelf , bool hasExpiration ,DateOnly expiration, bool reqPrescription)
        {
            this.stockId = stockId;
            this.item = item;
            this.quantity = quantity;
            this.unit = unit;
            this.shelf = shelf;
            this.expiration = expiration;
            this.hasExpiration = hasExpiration;
            this.reqPrescription = reqPrescription;
        }

        internal bool ReqPrescription
        {
            get { return this.reqPrescription; }
        }

        internal DateOnly Expiration
        {
            get { return this.expiration; }
        }

        internal bool HasExpiration
        {
            get { return this.hasExpiration; }
        }

        internal string Shelf
        {
            get { return this.shelf; }
        }
        internal void modifyItem(string item)
        {
            this.item = item;
        }

        internal void modifyUnit(string unit)
        {

            this.unit = unit;
        }

        internal void modifyShelf(string shelf)
        {

            this.shelf = shelf;
        }
        internal void modifyQuantity(double modValue)
        {
            this.quantity += modValue;
        }
        internal bool verifyId(string stockId)
        {
            return string.Equals(stockId, this.stockId, StringComparison.Ordinal);
        }

        internal string StockId
        {
            get { return this.stockId; }
        }

        internal string Item
        {
            get { return this.item; }
        }

        internal string Unit
        {
            get { return this.unit; }
        }

        internal double Quantity
        {
            get { return this.quantity; }
        }



    }
}