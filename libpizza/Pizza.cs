namespace libpizza
{
public class Pizza
{

		private string nom;

	public Pizza(string nom)

	{
		this.Nom = nom;
	}
	public string Nom
	{
		get { return nom; }
		set { nom = value; }


	}

	public string GetNomPizza()
	{ return nom; }
}
}

//using libpizza;
//Client moi = new Client("Nithusan","Ravimaran","rue victoire ","Aulnay","93240","123456789");
//Pizza reine = new Pizza("Reine");
//Pizza calzonz = new Pizza("Calzone");
//Console.WriteLine(reine.GetNomPizza());