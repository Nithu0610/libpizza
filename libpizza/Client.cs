namespace libpizza
{
    public class Client
    {
        private string adresse;
        private string codepostal;
        private string nom;
        private string prenom;
        private string telephone;
        private string ville;



        public Client(string Adresse, string Codepostal, string nom, string prenom, string telephone, string Ville)

        {
            this.adresse = Adresse;
            this.codepostal = Codepostal;
            this.nom = nom;
            this.prenom = prenom;
            this.telephone = telephone;
            this.ville = Ville;
        }

        public string Adresse {get;set;}

        public string Codepostal

        {
            get { return codepostal; }
            set { codepostal = value; }
        }

        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }


        public string Prenom
        {
            get { return prenom; }
            set { prenom = value; }
        }

        public string Telephone
        {
            get { return telephone; }
            set { telephone = value; }
        }


        public string Ville

        {
            get { return ville; }
            set { ville = value; }

        }


    }

}


