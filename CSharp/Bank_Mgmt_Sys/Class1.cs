using System;


namespace Bank_Mgmt_Sys
{
    public class Management
    {
        private int _accountNo;
        private string _userName, _accType, _Location;
        private float _accBalance, _addBalance;

        public  Management(int accno, string name, string type, string loc, float balance, float addbal) 
        {
            _accountNo = accno;
            _userName = name;
            _accType = type;
            _accBalance = balance;
            _addBalance = addbal;
            _Location = loc;

            accono = _accountNo;
            this.name = _userName;
            this.type = _accType;
            this.balance = _accBalance;
            addbal = _addBalance;


        }

        public int accono { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public float balance { get; set; }
        public float addbal { get; set; }
        public string location { get; set; }


        public void showDetails()
        {

        }



    }
}
