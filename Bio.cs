

namespace BioExercise
{
    //skapat en klass som heter Cinema där den innehåller 4 fält med information och en metod som skriver ut informationen 
    public class Cinema   
    {
        public string Name;
        public string Adress;
        public string City;
        public int Contact;

        public void ShowInfo()
        {
            Console.WriteLine($"{Name} finns på {Adress} i {City} ring vid frågor {Contact}");
        }
    }
}
