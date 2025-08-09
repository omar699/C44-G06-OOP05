using ass_Interface.Question_01;
using ass_Interface.Question_02;
using ass_Interface.Question_03;

namespace ass_Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Choose
            //1- a) To provide a way to implement multiple inheritance
            //2- a) private
            //3-b) No
            //4-b) Yes, interfaces can inherit from multiple interfaces
            //5-d) implements
            //6-a) Yes
            //7-b) No, all members are implicitly public
            //8-a) To hide the interface members from outside access
            //9-d) Only if the constructor is static
            //10-c) By separating interface names with commas




            #endregion
            #region Q1
            //ICircle circle = new Circle { radius = 2 };
            //circle.DisplayShapeInfo();

            //IRectangle rectangle = new Rectangle { width = 10, height = 15 };
            //rectangle.DisplayShapeInfo();
            #endregion

            #region Q2
            //IAuthenticationService authService = new BasicAuthenticationService { Username = "ahmed", Password = "11111", Role = "User" };
            //authService.AuthenticateUser();
            //authService.AuthorizeUser();
            //authService = new BasicAuthenticationService
            //{
            //    Username = "omar",
            //    Password = "123456",
            //    Role = "manager"
            //};
            //authService.AuthenticateUser();
            //authService.AuthorizeUser();

            #endregion

            #region Q3
            INotificationService email = new EmailNotificationService();
            INotificationService sms = new SmsNotificationService();
            INotificationService push = new PushNotificationService();

            email.SendNotification("user@example.com", "Welcome From Email");
            sms.SendNotification("+201000000000", "Welcome From SMS");
            push.SendNotification("device-A", "Welcome From  Push");

            #endregion
        }

    
}
}
