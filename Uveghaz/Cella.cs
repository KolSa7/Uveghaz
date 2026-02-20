using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uveghaz
{
	internal class Cella
	{
		private int x;
		private int y;
		private NovenyFaj novenyFaj;
		private int egyedSzam;
		private Szenzor szenzor;
		private Riasztas riasztas;
		private List<Szenzor> szenzorok=new List<Szenzor>;
		private List<Riasztas> riasztasok=new List<Riasztas>;

		public Cella(int x, int y, NovenyFaj novenyFaj, int egyedSzam, Szenzor szenzor = null, Riasztas riasztas = null)
		{
			this.X = x;
			this.Y = y;
			this.NovenyFaj = novenyFaj;
			this.EgyedSzam = egyedSzam;
			this.Szenzor = szenzor;
			this.Riasztas = riasztas;
			this.szenzorok.Add(this.Szenzor);
			this.riasztasok.Add(this.Riasztas);
		}

		public int X { get => x; set => x = value; }
		public int Y { get => y; set => y = value; }
		public int EgyedSzam { get => egyedSzam; set => egyedSzam = value; }
		internal NovenyFaj NovenyFaj { get => novenyFaj; set => novenyFaj = value; }
		internal Szenzor Szenzor { get => szenzor; set => szenzor = value; }
		internal Riasztas Riasztas { get => riasztas; set => riasztas = value; }
	}
}
