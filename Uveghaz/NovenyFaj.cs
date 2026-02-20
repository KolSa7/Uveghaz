using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uveghaz
{
	internal class NovenyFaj
	{
		private int azonosito;
		private string nev;
		private int idealTalajnedvesseg;
		private int idealHomerseklet;
		private int minSuruseg;
		private int optimalisSuruseg;
		private int maxSuruseg;

		public NovenyFaj(int azonosito, string nev, int idealTalajnedvesseg, int idealHomerseklet, int minSuruseg, int optimalisSuruseg, int maxSuruseg)
		{
			this.Azonosito = azonosito;
			this.Nev = nev;
			this.IdealTalajnedvesseg = idealTalajnedvesseg;
			this.IdealHomerseklet = idealHomerseklet;
			this.MinSuruseg = minSuruseg;
			this.OptimalisSuruseg = optimalisSuruseg;
			this.MaxSuruseg = maxSuruseg;
		}

		public int Azonosito { get => azonosito; set => azonosito = value; }
		public string Nev { get => nev; set => nev = value; }
		public int IdealTalajnedvesseg { get => idealTalajnedvesseg; set => idealTalajnedvesseg = value; }
		public int IdealHomerseklet { get => idealHomerseklet; set => idealHomerseklet = value; }
		public int MinSuruseg { get => minSuruseg; set => minSuruseg = value; }
		public int OptimalisSuruseg { get => optimalisSuruseg; set => optimalisSuruseg = value; }
		public int MaxSuruseg { get => maxSuruseg; set => maxSuruseg = value; }
	}
}
