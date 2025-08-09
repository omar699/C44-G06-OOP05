using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ass_Interface.Question_03
{
    internal class PushNotificationService : INotificationService
    {


        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"Push To {recipient} | Message {message}");
        }
    }
}
