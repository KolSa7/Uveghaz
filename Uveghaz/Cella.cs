using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uveghaz
{
	internal class Cella
	{
		Pozicio pozicio;
		private NovenyFaj novenyFaj;
		private int egyedSzam;
		private List<Szenzor> szenzorok;
		private List<Riasztas> riasztasok;

		public Cella(int x, int y)
		{

			this.pozicio =new Pozicio(x,y);
			this.novenyFaj = null;
			this.egyedSzam = 0;
			this.szenzorok = new List<Szenzor>();
			this.riasztasok = new List<Riasztas>();

		}

		internal Pozicio Pozicio { get => pozicio; set => pozicio = value; }
		internal NovenyFaj NovenyFaj { get => novenyFaj; set => novenyFaj = value; }
		public int EgyedSzam { get => egyedSzam; set => egyedSzam = value; }
		public List<Szenzor> Szenzorok { get => szenzorok; set => szenzorok = value; }
		internal List<Riasztas> Riasztasok { get => riasztasok; set => riasztasok = value; }


		public bool Urese
		{
			get
			{
				return this.novenyFaj==null;
			}
		}
		public bool Telepit(NovenyFaj noveny, int mennyiseg)
		{
			bool sikeres=false;
			if (mennyiseg > 0 && Urese ) {
				this.novenyFaj = noveny;
				this.egyedSzam = mennyiseg;
				Console.WriteLine($"{novenyFaj.Nev} telepítése sikeres.");
				sikeres = true;
			}
			else if(mennyiseg>0&&noveny.Equals(this.novenyFaj))
			{
				Noveles(mennyiseg);
			}
			return sikeres;
		}
		public void Noveles(int egyedSzam)
		{
			this.egyedSzam += egyedSzam;
		}
		public void Csokkentes(int egyedSzam)
		{
			this.egyedSzam -= egyedSzam;
			if (this.egyedSzam < 0)
			{
				this.egyedSzam = 0;
				this.novenyFaj = null;
			}
		}
		public void Urit()
		{
			this.egyedSzam = 0;
			this.novenyFaj = null;
		}
		public override string ToString()
		{
			if (this.Urese)
			{
				return $"| {"Üres",8} |";
			}
			return $"| {this.novenyFaj.Azonosto,3} {this.egyedSzam,2}db |";
		}
	}
}
