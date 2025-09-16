
namespace BioExercise
{
    //skapat en klass som heter Employe som ärver från User klassen och innehåller yttriligare 3 fält med information 
    //denna klass kommer även innehålla 6st metoder som är specifika för anställda
    public class Employe : User
    {
        public string Role;
        public int Age;
        public int PayRole;

        public void SellTickets()
        {
            Console.WriteLine("Arbetare kan sälja biljetter");
        }
        public void OpenAccounts()

        {
            Console.WriteLine("Arbetare är behöring att öpppna konto");
        }
        
        public void ProvideInfo()
        {
            Console.WriteLine("Arbetare kan ge information");
        }

        public void CloseAccounts()
        {
            Console.WriteLine("Arbetare kan stänga konto");
        }

        public void TakePeyment()
        {
            Console.WriteLine("Arbetare kan ta emot betalningar");
        }

        public void TakeCalls()
        {
            Console.WriteLine("Arbetare kan ta emot samtal");
        }

    }
}
