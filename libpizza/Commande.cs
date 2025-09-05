namespace libpizza
{
    public class Commande
    {
        private Client Monclient;
        private List<Pizza> MesPizzas;
        private DateTime DatedeCommande;
        private int numCommande;
        private bool AEmporter;
       
        public Commande(Client monclient, DateTime DateCommande, int numCommande, bool Aemporter)
        {
            this.Client = monclient;
            this.MesPizzas = new List<Pizza>();
            this.DatedeCommande = DateCommande;
            this.AEmporter = Aemporter;
            this.numCommande = numCommande;

        }

        public Client monclient
        { get; set; }

        public List<Pizza> mesPizzas
            { get; set; }

        public DateTime DateCommande
            { get; set; }

        public int NumCommande
        { get;set; }

        public bool Aemporter
            { get; set; }


    }

}

