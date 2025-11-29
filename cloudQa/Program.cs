using System.Text.RegularExpressions;

namespace cloudQa
{
    class formFeilds
    {
        private string email;
        private string phoneNumber;
        private string firstName;

            public string Email
            {
                set
                {
                    string pattern = @"^[A-Za-z0-9]+([._%+-]?[A-Za-z0-9]+)*@[A-Za-z0-9-]+(\.[A-Za-z]{2,})+$";
                    value = value.Trim();
                if (string.IsNullOrWhiteSpace(value))
                    {
                        Console.WriteLine("Please enter your Email Id");
                    }
                else if (!Regex.IsMatch(value, pattern))
                {
                        Console.WriteLine("Please enter a valid Email Id");
                }
                else if (value.Length > 254)
                {
                    Console.WriteLine("Email cannot exceed 254 characters");
                }
                else
                {
                    email  = value;
                }
            }
                get
                {
                    return email;
                }
            }

        public string PhoneNumber
        {
            set
            {
                string pattern =@"^(?:\+91|91)?[6-9]\d{9}$";

                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Please Enter Your Phone Number");
                }
                else if (!Regex.IsMatch(value, pattern))
                {
                    Console.WriteLine("Please Enter the valid Phone Number");
                }
                else
                {
                    phoneNumber = value;
                }
            }
            get
            {
                return phoneNumber;
            }
        }

        public string FirstName
        {
            set
            {
                string pattern = @"^[A-Za-z\s'-]+$";
                value = value.Trim();   
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Please Enter Your First Name");
                }
                else if (value.Length>3)
                {
                    Console.WriteLine("First Name must be at least 3 character");
                }
                else if (value.Length>50)
                {
                    Console.WriteLine("First name cannot exceed 50 characters.");
                }
                else if (!Regex.IsMatch(value, pattern))
                {
                    Console.WriteLine("Please Enter the valid First Name");
                }
                else
                {
                    firstName = value;
                }
            }
            get
            {
                return firstName;
            }
        }

        public bool SetEmail(string value)
        {
            string pattern = @"^[A-Za-z0-9]+([._%+-]?[A-Za-z0-9]+)*@[A-Za-z0-9-]+(\.[A-Za-z]{2,})+$";
            value = value.Trim();

            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Please enter your Email Id");
                return false;
            }
            else if (!Regex.IsMatch(value, pattern))
            {
                Console.WriteLine("Please enter a valid Email Id");
                return false;
            }
            else if (value.Length > 254)
            {
                Console.WriteLine("Email cannot exceed 254 characters");
                return false;
            }
            else
            {
                email = value;
                return true;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            formFeilds ff = new formFeilds();

            Console.Write("Enter Your First Name : ");
            string fName = Console.ReadLine();
            ff.FirstName = fName;


            Console.WriteLine("Enter Your Email Id : ");
            string femail = Console.ReadLine();
            ff.Email = femail;

            Console.WriteLine("Enter Your Phone Number : ");
            string fphone = Console.ReadLine();
            ff.PhoneNumber = fphone;

            Console.WriteLine($"Your name is{ff.FirstName} your email id is {ff.Email} and your phone number is {ff.PhoneNumber}");
        }
    }
}
