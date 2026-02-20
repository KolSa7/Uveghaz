using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Uveghaz
{


	internal class Kezelo
	{
		public enum SzerepkorEnum
		{
			Kertesz, 
			Technikus, 
			Admin
		}
		private string nev;
		private int azonosito;
		private SzerepkorEnum Szerepkor;

		public Kezelo(string nev, int azonosito, SzerepkorEnum szerepkor = default)
		{
			this.Nev = nev;
			this.Azonosito = azonosito;
			Szerepkor1 = szerepkor;
		}

		public string Nev { get => nev; set => nev = value; }
		public int Azonosito { get => azonosito; set => azonosito = value; }
		internal SzerepkorEnum Szerepkor1 { get => Szerepkor; set => Szerepkor = value; }
	}
}
