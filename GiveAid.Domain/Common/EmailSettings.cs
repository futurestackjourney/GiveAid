using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Domain.Common
{
    public class EmailSettings
    {
        public bool EnableAccountConfirmation { get; set; }
        public bool EnableForgotPassword { get; set; }
        public bool EnableInviteFriend { get; set; }
        public bool EnableFundingNotification { get; set; }

        public string SenderEmail { get; set; }
        public string SenderName { get; set; }
        public string Password { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
        public bool UseSSL { get; set; }


        //public string SenderEmail { get; set; }
        //public string SenderName { get; set; }
        //public string Password { get; set; }
        //public string Host { get; set; }
        //public int Port { get; set; }
    }
}
