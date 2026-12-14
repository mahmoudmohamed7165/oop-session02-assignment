namespace OOPAssignment02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions

            #region  Question1
            //a) What is the difference between a class and a struct?
            // the class is a reference type , so it stored in the heap but struct is a value type ,
            // so it stored in the stack , also classes support inheritance but struct not .

            /*b) Why are classes more suitable than structs for large applications?
          * Classes support inheritance and polymorphism,and classes is a reference type that allow 
          * to many parts in the project edit or update in the object without copying it ,but the struct will copy
          * many data in the stack , then classes is good for large things and struct better in small things.
          */
            #endregion

            #region  Question2
            /*a) Which class is the parent class?
             * Shipment
             * b) Which class is the child class?
             * ExpressShipment
             * c) What members are inherited by ExpressShipment?
             * TrackingCode property from Shipment
             * d) Why is inheritance better than duplicating the same code in multiple classes?
             * inheritance reduces the amount of code and the time needed for coding,also makes maintenance easier,
             * because any change or  fix is made once in the parent class and automatically applies to all childs.
             * 
             */
            #endregion

            #endregion


            #region Practical

            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();
            DeliveryCenter center = new DeliveryCenter(centerName);
            Console.WriteLine("--- Standard Shipment ---");

            Console.Write("Tracking Code: ");
            string code1 = Console.ReadLine();

            Console.Write("Description: ");
            string desc1 = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight1;
            while (!decimal.TryParse(Console.ReadLine(), out weight1))
            {
                Console.Write("Enter a number: ");
            }

            Console.Write("Delivery Fee: ");
            decimal fee1;
            while (!decimal.TryParse(Console.ReadLine(), out fee1))
            {
                Console.Write("Enter a number: ");
            }

            Console.Write("City: ");
            string city1 = Console.ReadLine();

            Console.Write("Street: ");
            string street1 = Console.ReadLine();

            Console.Write("Building Number: ");
            int number1;
            while (!int.TryParse(Console.ReadLine(), out number1))
            {
                Console.Write("Enter a number: ");
            }

            DeliveryAddress address1 = new DeliveryAddress(city1, street1, number1);
            StandardShipment standard = new StandardShipment(code1, desc1, weight1, fee1, address1);

            Console.WriteLine("--- Express Shipment ---");

            Console.Write("Tracking Code: ");
            string code2 = Console.ReadLine();

            Console.Write("Description: ");
            string desc2 = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight2;
            while (!decimal.TryParse(Console.ReadLine(), out weight2))
            {
                Console.Write("Enter a number: ");
            }

            Console.Write("Delivery Fee: ");
            decimal fee2;
            while (!decimal.TryParse(Console.ReadLine(), out fee2))
            {
                Console.Write("Enter a number: ");
            }

            Console.Write("City: ");
            string city2 = Console.ReadLine();

            Console.Write("Street: ");
            string street2 = Console.ReadLine();

            Console.Write("Building Number: ");
            int number2;
            while (!int.TryParse(Console.ReadLine(), out number2))
            {
                Console.Write("Enter a number: ");
            }

            Console.Write("Extra Fee: ");
            decimal extraFee;
            while (!decimal.TryParse(Console.ReadLine(), out extraFee))
            {
                Console.Write("Enter a number: ");
            }

            DeliveryAddress address2 = new DeliveryAddress(city2, street2, number2);
            ExpressShipment express = new ExpressShipment(code2, desc2, weight2, fee2, address2, extraFee);

            Console.WriteLine("--- International Shipment ---");

            Console.Write("Tracking Code: ");
            string code3 = Console.ReadLine();

            Console.Write("Description: ");
            string desc3 = Console.ReadLine();

            Console.Write("Weight: ");
            decimal weight3;
            while (!decimal.TryParse(Console.ReadLine(), out weight3))
            {
                Console.Write("Enter a number: ");
            }

            Console.Write("Delivery Fee: ");
            decimal fee3;
            while (!decimal.TryParse(Console.ReadLine(), out fee3))
            {
                Console.Write("Enter a number: ");
            }

            Console.Write("City: ");
            string city3 = Console.ReadLine();

            Console.Write("Street: ");
            string street3 = Console.ReadLine();

            Console.Write("Building Number: ");
            int number3;
            while (!int.TryParse(Console.ReadLine(), out number3))
            {
                Console.Write("Enter a number: ");
            }

            Console.Write("Destination Country: ");
            string country = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee;
            while (!decimal.TryParse(Console.ReadLine(), out customsFee))
            {
                Console.Write("Enter a number: ");
            }
            DeliveryAddress address3 = new DeliveryAddress(city3, street3, number3);
            InternationalShipment international = new InternationalShipment(
                code3, desc3, weight3, fee3, address3, country, customsFee);

            if (center.AddShipment(standard))
                Console.WriteLine("Shipment Added Successfully.");

            if (center.AddShipment(express))
                Console.WriteLine("Shipment Added Successfully.");

            if (center.AddShipment(international))
                Console.WriteLine("Shipment Added Successfully.");


            Console.WriteLine("Delivery Center : " + centerName);
            center.PrintAllShipments();

            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();
            Shipment found = center[searchCode];

            if (found != null)
            {
                Console.WriteLine("Shipment found:");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.Write("Enter a tracking code to remove: ");
            string removeCode = Console.ReadLine();

            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment removed successfully.");
            else
                Console.WriteLine("Shipment not found, nothing removed.");


            center.PrintAllShipments();
            #endregion
        }
    }
}
