namespace ModelsMH
{
    public class Products_Type
    {
        int Typeid;
        string Typename;
        string customerid;
        public Products_Type(int typeid, string typename)
        {
            this.Typeid = typeid;
            this.Typename = typename;
        }
        public int GetTypeid()
        { return Typeid; }
        public void SetTypeid(int typeid)
        { Typeid = typeid; }
        public string GetTypename()
        { return Typename; }
        public void SetTypename(string typename)
        { Typename = typename; }
        public string GetCustomerid()
        { return customerid; }
        public void SetCustomerid(string customerid)
        { this.customerid = customerid; }
    }
}
