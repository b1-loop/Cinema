namespace BioExercise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //skapat ett objekt och gett värde till fälten i klassen Cinema och anropar metoden ShowInfo som skriver ut informationen
            Cinema cinema = new Cinema();
            cinema.Name = "Filmstaden";
            cinema.Adress = "Storgatan 1";
            cinema.City = "Stockholm";
            cinema.Contact = 123456789;
            cinema.ShowInfo();

            //skapat ett objekt och gett värde till fälten i klassen Customer och anropar metoderna som skriver ut vad en kund kan göra
            Employe arbetare1 = new Employe();
            arbetare1.Name = "Anna";
            arbetare1.Surname = "Andersson";
            arbetare1.Email = "anna.andersson@gmail.com";
            arbetare1.Id = 1;
            arbetare1.Role = "Kassörska";
            arbetare1.Age = 25;
            arbetare1.PayRole = 25000;

          
            arbetare1.SellTickets();
            arbetare1.OpenAccounts();
            arbetare1.ProvideInfo();
            arbetare1.CloseAccounts();
            arbetare1.TakePeyment();
            arbetare1.TakeCalls();


            //skapat ett objekt och gett värde till fälten i klassen Customer och anropar metoderna som skriver ut vad en kund kan göra
            Customer kund1 = new Customer();
            kund1.Name = "Erik";
            kund1.Surname = "Eriksson";
            kund1.Email = "Erik.home@gmail.com";
            kund1.Id = 2;
            kund1.BuyTickets();
            kund1.ApplyForAccount();
            kund1.ApplyForSubscription();

            //skapat ett klass Account med objekt och anropar metoden som skriver ut när nya filmer släpps
            Account account1 = new Account();
            account1.GetNewMovieRealeasesDay();

            //skapat ett subklass från Account som heter subscription med objekt och anropar metoden som skriver ut att man får 10 % rabatt

            Subscription subscription1 = new Subscription();
            subscription1.GetNewMovieRealeasesDay();



            //skapat ett objekt och gett värde till fälten i klassen Information och anropar metoden som skriver ut informationen
            Information info = new Information();
            info.Hour = 18;
            info.Room = 5;
            info.CostOfTicket = 120;
            info.Seats = 12;
            info.DisplayInfo();


            //Skapat två objekt och gett värde till fälten i klassen Movie och anropar metoden jag vill ha från den klassen
            Movie movie1 = new Movie();
            movie1.Title = "Inception";
            movie1.Genre = "Sci-fi";
            movie1.Duration = 148;
            movie1.AgeLimit = 13;

           Movie movie2 = new Movie();
           movie2.Title = "The Last turn";
           movie2.Genre = "Horror";
           movie2.Duration = 98;
           movie2.AgeLimit = 16;



           movie1.DisplayMovieInfo();
           movie2.DisplayMovieInfo();




        }
    }
}
