namespace BasicFundamental
{
    partial class Program
    {
        class WorkDate
        {
          //var dateTime = new DateTime();

        }




        public static void WorkWithDate()
        {
            //to assign the year period of time 
            //var dateTime = new DateTime(2003, 10, 21);
            //get the current time
            var currentTime = DateTime.Now;
            Console.WriteLine(currentTime.Hour);
            Console.WriteLine(currentTime.Minute);
            Console.WriteLine(currentTime.Month);
            //to get today date
            //var today = DateTime.Today;

            //Console.WriteLine(today);


        }




    }
}