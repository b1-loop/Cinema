
namespace BioExercise
{ //skapat en klass som heter Customer som ärver från User klassen
    //denna kommer ej få nya atributer då den redan ärvar det jag vill från Huvudklassen User men kommer få egna metoder
    public class Customer : User
    {
        public void BuyTickets()
        {
            Console.WriteLine("Kund kan köpa biljetter");
        }
        public void ApplyForAccount()
        {
            Console.WriteLine("Kund kan ansöka om konto");
        }

        public void ApplyForSubscription()
        {
            Console.WriteLine("Kund kan ansöka om prenumeration");
        }

    }


}
