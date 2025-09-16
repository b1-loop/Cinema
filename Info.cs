

namespace BioExercise
{
    //skapat en ny klass som heter Information som innehåller 4 fält med information om filmen och en metod som skriver ut informationen
    public class Information
    {
        public int Hour;
        public int Room;
        public int CostOfTicket;
        public int Seats;

        public void DisplayInfo()
        {
            Console.WriteLine($"Filmen börjar kl {Hour} i salong {Room} och kostar {CostOfTicket} kr du har stol {Seats}");
        }
    }
}
